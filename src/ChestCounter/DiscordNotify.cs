using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace ChestCounter;

/// <summary>
/// Optional: posts to a Discord channel through a webhook the player pasted in Settings (off by default). One message
/// per match, and only when one of the alerts the player turned on happens (or "every match"): the highlights on top
/// (victory, many eliminations or chests, the Infinite run, goals, records), the match's figures below. Plus the
/// session's summary when Fortnite closes. Only what is shown here is sent: nothing else leaves the PC.
/// </summary>
public static class DiscordNotify
{
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(10) };
    private static readonly JsonSerializerOptions Json = new() { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };

    /// <summary>Only Discord's own webhook addresses are accepted.</summary>
    private static readonly Regex WebhookUrl = new(@"^https://(?:(?:ptb|canary)\.)?discord(?:app)?\.com/api/webhooks/\d+/[\w-]+$", RegexOptions.Compiled);

    public static bool IsValid(string? url) => url != null && WebhookUrl.IsMatch(url.Trim());

    /// <summary>
    /// The alerts (Settings): "win" (Victory Royale), "kills" / "chests" (at least <see cref="Config.DiscordKills"/> /
    /// <see cref="Config.DiscordChests"/> in a match), "match" (every match, even without a highlight), "runUp" (each win
    /// in a row as an Infinite), "runEnd" (the run is over: how many wins it lasted, where it ended), "goals" (a chest or
    /// elimination goal reached), "records" (a new record), "session" (the summary when Fortnite closes).
    /// </summary>
    public static readonly string[] Alerts = { "win", "kills", "chests", "match", "runUp", "runEnd", "goals", "records", "session" };

    /// <summary>
    /// The alerts on. Until the player changes one, they follow the old setting (before 2.0.5): "match" (every match) =
    /// all of them; "treasure" (only notable matches) = the highlights without "every match" nor the many kills/chests.
    /// </summary>
    public static List<string> On(Config config) => config.DiscordAlerts?.Where(a => Alerts.Contains(a)).Distinct().ToList()
        ?? (config.DiscordMode == "treasure" ? ["win", "runUp", "runEnd", "goals", "records", "session"] : [.. Alerts]);

    /// <summary>Turns one alert on or off (the first change keeps the others as they were).</summary>
    public static void Set(Config config, string alert, bool on)
    {
        if (!Alerts.Contains(alert))
        {
            return;
        }
        var list = On(config);
        list.Remove(alert);
        if (on)
        {
            list.Add(alert);
        }
        config.DiscordAlerts = Alerts.Where(list.Contains).ToList();
    }

    private static int Color => Themes.Current.Accent is var (r, g, b) ? (r << 16) | (g << 8) | b : 0xC9A24F;
    private const int Gold = 0xF5C542;

    /// <summary>"12º / 98" (the match's field; the victory itself is a highlight).</summary>
    private static string Place(MatchRecord m) => m.Placement is int p && p > 0
        ? (m.TotalPlayers is int t && t > 0 ? $"{L.Ordinal(p)} / {t}" : L.Ordinal(p)) : "—";

    /// <summary>Discord reads the time as ISO 8601: the dates read back from data.json have no kind, they are UTC.</summary>
    private static string Utc(DateTime d) => (d.Kind == DateTimeKind.Local ? d.ToUniversalTime() : DateTime.SpecifyKind(d, DateTimeKind.Utc)).ToString("o");

    private static string Colon => L.T(" : ", ": ", ": ", ": ");
    private static string Elims(int n) => L.Count(n, "élimination", "éliminations", "elimination", "eliminations", "eliminación", "eliminaciones", "abate", "abates");
    private static string Wins(int n) => L.Count(n, "victoire", "victoires", "win", "wins", "victoria", "victorias", "vitória", "vitórias");

    /// <summary>A just-counted match. Returns at once: the post is sent in the background (failures are ignored).</summary>
    /// <param name="allMatches">This season's matches, the new one included.</param>
    /// <param name="goalsReached">Chest and elimination goals this match reached.</param>
    public static void MatchCounted(Config config, MatchRecord m, IReadOnlyList<MatchRecord> allMatches,
        IReadOnlyList<Goals.Progress> goalsReached, IReadOnlyList<Insights.Record> records)
    {
        if (IsValid(config.DiscordWebhook) && MatchPayload(config, m, allMatches, goalsReached, records) is { } payload)
        {
            Post(config, payload);
        }
    }

    /// <summary>The message for a match, or null when none of the alerts on happened (<paramref name="always"/>: even then).</summary>
    public static object? MatchPayload(Config config, MatchRecord m, IReadOnlyList<MatchRecord> allMatches,
        IReadOnlyList<Goals.Progress> goalsReached, IReadOnlyList<Insights.Record> records, bool always = false, string? content = null)
    {
        var on = On(config);
        var won = m.Placement == 1;
        var kills = Kills.Of(m);
        var highlights = new List<string>();

        if (won && on.Contains("win"))
        {
            highlights.Add($"**{L.T("Top 1 !", "Victory Royale!", "¡Victoria magistral!", "Vitória Royale!")}**");
        }
        // The Infinite run, as it stood with this match (later matches left out).
        var upTo = allMatches.Where(x => Goals.When(x) <= Goals.When(m)).ToList();
        if (!upTo.Contains(m))
        {
            upTo.Add(m);
        }
        var run = Infinite.Runs(upTo).LastOrDefault(r => r.Matches.Contains(m));
        if (run != null && won && m.Infinite == true && run.Wins >= 2 && on.Contains("runUp"))
        {
            highlights.Add($"**{L.T("Série Infini", "Infinite Run", "Racha Infinita", "Jornada do Infinito")}{Colon}{Wins(run.Wins)} {L.T("d'affilée", "in a row", "seguidas", "seguidas")}**");
        }
        if (run != null && !won && run.EndedIn == m && run.Wins > 0 && on.Contains("runEnd"))
        {
            highlights.Add($"**{L.T("Fin de la série", "Run over", "Fin de la racha", "Fim da jornada")}{Colon}{(run.Partial ? L.T("au moins ", "at least ", "al menos ", "pelo menos ") : "")}{Wins(run.Wins)}** · "
                + $"{L.T("fini", "ended in", "terminó en", "terminou em")} {Pretty.Placement(m)}");
        }
        if (kills is int k && k >= config.DiscordKills && on.Contains("kills"))
        {
            highlights.Add($"**{Elims(k)}**");
        }
        if (m.ChestsOpened >= config.DiscordChests && on.Contains("chests"))
        {
            highlights.Add($"**{L.Count(m.ChestsOpened, "coffre", "chest", "cofre", "baú")}**");
        }
        if (on.Contains("goals"))
        {
            highlights.AddRange(goalsReached.Select(g => $"{L.T("Objectif atteint", "Goal reached", "Meta cumplida", "Meta batida")}{Colon}**{g.Label}** ({g.Text.Replace(" ✓", "")})"));
        }
        if (on.Contains("records"))
        {
            highlights.AddRange(records.Select(r => $"{L.T("Nouveau record", "New record", "Nuevo récord", "Novo recorde")}{Colon}**{r.Name}** — {r.ValueText}"));
        }
        if (highlights.Count == 0 && !on.Contains("match") && !always)
        {
            return null;
        }

        // The match's figures, then the day's.
        var day = Goals.When(m).Date;
        var today = allMatches.Where(x => Goals.When(x).Date == day).ToList();
        var fields = new List<object>
        {
            new { name = L.T("Classement", "Placement", "Puesto", "Colocação"), value = Place(m), inline = true },
            new { name = L.T("Éliminations", "Eliminations", "Eliminaciones", "Abates"), value = kills is int n ? L.N(n) : "—", inline = true },
            new { name = L.T("Coffres", "Chests", "Cofres", "Baús"), value = L.N(m.ChestsOpened), inline = true },
            new
            {
                name = day == Goals.Today ? L.T("Aujourd'hui", "Today", "Hoy", "Hoje") : L.T("Ce jour-là", "That day", "Ese día", "Nesse dia"),
                value = string.Join(" · ", new[]
                {
                    L.Count(today.Count, "partie", "parties", "match", "matches", "partida", "partidas", "partida", "partidas"),
                    today.Count(x => x.Placement == 1) is var w and > 0 ? Wins(w) : null,
                    Elims(Kills.Total(today)),
                    L.Count(today.Sum(x => x.ChestsOpened), "coffre", "chest", "cofre", "baú"),
                }.OfType<string>()),
                inline = false,
            },
        };

        return new
        {
            username = "AFTERMATCH",
            content,
            embeds = new[]
            {
                new
                {
                    author = m.PlayerName is { Length: > 0 } p ? new { name = p } : null,
                    title = Pretty.Playlist(m.Playlist),
                    description = highlights.Count > 0 ? string.Join("\n", highlights) : null,
                    color = won ? Gold : Color,
                    fields,
                    timestamp = Utc(m.MatchStartUtc ?? m.AnalyzedAtUtc),
                },
            },
        };
    }

    /// <summary>The summary of a play session, when Fortnite closes (one message per session, if the alert is on).</summary>
    public static void SessionOver(Config config, Insights.Session s)
    {
        if (IsValid(config.DiscordWebhook) && On(config).Contains("session"))
        {
            Post(config, SessionPayload(s));
        }
    }

    public static object SessionPayload(Insights.Session s)
    {
        var fields = new List<object>
        {
            new { name = L.T("Parties", "Matches", "Partidas", "Partidas"), value = L.N(s.Matches), inline = true },
            new { name = L.T("Victoires", "Wins", "Victorias", "Vitórias"), value = L.N(s.Wins), inline = true },
            new { name = L.T("Éliminations", "Eliminations", "Eliminaciones", "Abates"), value = L.N(s.Kills), inline = true },
            new { name = L.T("Coffres", "Chests", "Cofres", "Baús"), value = L.N(s.Chests), inline = true },
            new { name = L.T("Meilleure partie", "Best match", "Mejor partida", "Melhor partida"), value = L.Count(s.BestMatch, "coffre", "chest", "cofre", "baú"), inline = true },
        };
        if (s.AvgPlacement > 0)
        {
            fields.Add(new { name = L.T("Classement moyen", "Average placement", "Puesto medio", "Colocação média"), value = L.Ordinal((int)Math.Round(s.AvgPlacement)), inline = true });
        }
        var records = s.Records.Select(r => $"{L.T("Nouveau record", "New record", "Nuevo récord", "Novo recorde")}{Colon}{r}").ToList();
        return new
        {
            username = "AFTERMATCH",
            embeds = new[]
            {
                new
                {
                    title = $"{L.T("Session terminée", "Session over", "Sesión terminada", "Sessão encerrada")} · {L.Count(s.Matches, "partie", "parties", "match", "matches", "partida", "partidas", "partida", "partidas")}",
                    description = records.Count > 0 ? string.Join("\n", records) : null,
                    color = s.Wins > 0 ? Gold : Color,
                    fields,
                    timestamp = Utc(s.To),
                },
            },
        };
    }

    /// <summary>The JSON sent to Discord (null fields left out).</summary>
    public static string ToJson(object payload) => JsonSerializer.Serialize(payload, Json);

    private static void Post(Config config, object payload)
    {
        var url = config.DiscordWebhook!.Trim();
        _ = Task.Run(async () =>
        {
            try { using var _ = await Http.PostAsJsonAsync(url, payload, Json); }
            catch { /* offline: the next one will try again */ }
        });
    }

    /// <summary>
    /// The "Test" button: a short message, with what the last match's message looks like (even when none of the alerts
    /// on happened in it), and the error to show if it failed (null = sent).
    /// </summary>
    public static async Task<string?> TestAsync(string? url, Config config, IReadOnlyList<MatchRecord> matches)
    {
        if (!IsValid(url))
        {
            return L.T("Adresse de webhook Discord invalide.", "Not a valid Discord webhook address.", "Dirección de webhook de Discord no válida.", "Endereço de webhook do Discord inválido.");
        }
        try
        {
            var connected = L.T("AFTERMATCH est connecté à ce salon.", "AFTERMATCH is connected to this channel.",
                "AFTERMATCH está conectado a este canal.", "O AFTERMATCH está conectado a este canal.");
            var last = matches.OrderBy(Goals.When).LastOrDefault();
            var payload = last == null ? (object)new { username = "AFTERMATCH", content = connected }
                : MatchPayload(config, last, matches, [], [], always: true, content: connected + " " + L.T("Exemple avec ta dernière partie :",
                    "Example with your last match:", "Ejemplo con tu última partida:", "Exemplo com a sua última partida:"))!;
            using var response = await Http.PostAsJsonAsync(url!.Trim(), payload, Json);
            return response.IsSuccessStatusCode ? null : $"Discord: {(int)response.StatusCode} {response.ReasonPhrase}";
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
    }
}
