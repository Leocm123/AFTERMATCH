using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace ChestCounter;

/// <summary>
/// Optional: posts to a Discord channel through a webhook the player pasted in Settings (off by default). One message
/// per match, and only when one of the alerts the player turned on happens (or "every match"): the highlights on top
/// (victory, many eliminations or chests, the Infinite run, goals, records), the match's figures below. Plus the
/// session's summary when Fortnite closes. Only what is shown here is sent, and the match's replay file if the player
/// chose to attach it (<see cref="Config.DiscordReplay"/>): nothing else leaves the PC.
/// </summary>
public static class DiscordNotify
{
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(10) };
    /// <summary>The replay upload: a few MB, on a home connection.</summary>
    private static readonly HttpClient Upload = new() { Timeout = TimeSpan.FromMinutes(3) };
    /// <summary>The most a Discord server takes (boost level 3); a server without boosts takes 10 MB.</summary>
    private const long MaxUpload = 100L << 20, FreeUpload = 10L << 20;

    /// <summary>Attaching the match's replay: "off", "wins" (only victories) or "all" (every match message).</summary>
    public static readonly string[] ReplayModes = { "off", "wins", "all" };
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
            Post(config, payload, ReplayOf(config, m), (ReplayName(m), ReplayName(m, light: true)), note => MatchPayload(config, m, allMatches, goalsReached, records, always: true, note: note)!);
        }
    }

    /// <summary>
    /// The attached replay's name: "AFTERMATCH_2026-12-07_09h41_top3.replay" (the match's start in the time shown, its
    /// placement), "…_leve.replay" for the light one. Plain letters: Discord changes the others.
    /// </summary>
    public static string ReplayName(MatchRecord m, bool light = false) =>
        $"AFTERMATCH_{Goals.When(m):yyyy-MM-dd_HH}h{Goals.When(m):mm}" + (m.Placement is int p && p > 0 ? $"_top{p}" : "")
        + (light ? "_" + L.T("allege", "light", "ligero", "leve") : "") + ".replay";

    /// <summary>The match's replay file to attach, or null (not chosen, or Fortnite deleted it).</summary>
    private static string? ReplayOf(Config config, MatchRecord m)
    {
        if (config.DiscordReplay == "off" || (config.DiscordReplay == "wins" && m.Placement != 1) || m.ReplayFile.Length == 0)
        {
            return null;
        }
        var path = Path.Combine(config.DemosFolder, m.ReplayFile);
        return File.Exists(path) ? path : null;
    }

    /// <summary>The message for a match, or null when none of the alerts on happened (<paramref name="always"/>: even then).</summary>
    /// <param name="note">A last line (the replay could not go with it).</param>
    public static object? MatchPayload(Config config, MatchRecord m, IReadOnlyList<MatchRecord> allMatches,
        IReadOnlyList<Goals.Progress> goalsReached, IReadOnlyList<Insights.Record> records, bool always = false, string? content = null, string? note = null)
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
        if (note != null)
        {
            highlights.Add($"*{note}*");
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

    /// <param name="replay">A file to attach (the match's replay), or null.</param>
    /// <param name="without">The message again, with a last line about the replay (light version, or why it is not attached).</param>
    /// <param name="fileName">The name it goes with (<see cref="ReplayName"/>); the light one's ends in "_leve".</param>
    private static void Post(Config config, object payload, string? replay = null, (string Full, string Light)? fileName = null, Func<string, object>? without = null)
    {
        var url = config.DiscordWebhook!.Trim();
        _ = Task.Run(async () =>
        {
            try
            {
                if (replay != null && await SendReplayAsync(url, payload, replay, fileName ?? (Path.GetFileName(replay), Path.GetFileNameWithoutExtension(replay) + "_leve.replay"), without) is { } fallback)
                {
                    payload = fallback;
                }
                else if (replay != null)
                {
                    return;
                }
                using var _ = await Http.PostAsJsonAsync(url, payload, Json);
            }
            catch { /* offline: the next one will try again */ }
        });
    }

    /// <summary>The smallest file this server refused (too big): bigger ones are not tried again until the app restarts.</summary>
    private static long refusedFrom = long.MaxValue;

    /// <summary>
    /// The message with the replay: the whole file first; if the server refuses it (its size limit), the light version
    /// (<see cref="WithoutCheckpoints"/>) with a line saying so. Null when one of them went; otherwise the message to send
    /// without the file, with the reason.
    /// </summary>
    private static async Task<object?> SendReplayAsync(string url, object payload, string path, (string Full, string Light) names, Func<string, object>? without)
    {
        byte[] bytes;
        try
        {
            // Fortnite may still hold the file: read it without locking it.
            await using var file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            bytes = new byte[file.Length];
            await file.ReadExactlyAsync(bytes);
        }
        catch
        {
            return payload; // deleted meanwhile: the message alone
        }
        var size = (long)bytes.Length;
        if (size <= MaxUpload && size < refusedFrom && await UploadAsync(url, payload, bytes, names.Full))
        {
            return null;
        }
        if (WithoutCheckpoints(bytes) is { } light && light.Length < size)
        {
            size = light.Length;
            var lightNote = L.T("Replay allégé (sans les checkpoints) pour tenir dans la limite du serveur : quelques détails, comme les armes, peuvent s'afficher moins bien.",
                "Light replay (without checkpoints) to fit the server's limit: a few details, like weapons, may look worse.",
                "Replay ligero (sin los checkpoints) para caber en el límite del servidor: algunos detalles, como las armas, pueden verse peor.",
                "Replay leve (sem os checkpoints) para caber no limite do servidor: alguns detalhes, como as armas, podem aparecer pior.");
            if (size <= MaxUpload && size < refusedFrom && await UploadAsync(url, without?.Invoke(lightNote) ?? payload, light, names.Light))
            {
                return null;
            }
        }
        return without?.Invoke(size > FreeUpload
            ? L.T($"Replay trop lourd pour ce serveur Discord ({MB(size)}).", $"Replay too big for this Discord server ({MB(size)}).",
                $"Replay demasiado grande para este servidor de Discord ({MB(size)}).", $"Replay grande demais para este servidor do Discord ({MB(size)}).")
            : L.T("Le replay n'a pas pu être envoyé.", "The replay could not be sent.", "No se pudo enviar el replay.", "Não deu para enviar o replay.")) ?? payload;
    }

    private static string MB(long bytes) => $"{L.N((int)Math.Ceiling(bytes / 1048576.0))} MB";

    /// <summary>The message with the file attached (Discord's multipart form). False when Discord refused it or it failed.</summary>
    private static async Task<bool> UploadAsync(string url, object payload, byte[] bytes, string fileName)
    {
        try
        {
            using var form = new MultipartFormDataContent();
            form.Add(new StringContent(ToJson(payload), Encoding.UTF8, "application/json"), "payload_json");
            var part = new ByteArrayContent(bytes);
            part.Headers.ContentType = new("application/octet-stream");
            form.Add(part, "files[0]", fileName);
            using var response = await Upload.PostAsync(url, form);
            if (response.StatusCode == System.Net.HttpStatusCode.RequestEntityTooLarge)
            {
                refusedFrom = Math.Min(refusedFrom, bytes.Length);
            }
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// The replay without its checkpoints: the full snapshots of the world Fortnite saves along the match to jump in the
    /// timeline (half the file or more). The match itself (the network stream from start to end) and the events stay, so
    /// it plays and reads the same, only jumping ahead is slower. Null when the file is not laid out as expected.
    /// </summary>
    public static byte[]? WithoutCheckpoints(byte[] b)
    {
        try
        {
            if (BitConverter.ToUInt32(b, 0) != 0x1CA2E27F)
            {
                return null;
            }
            var version = BitConverter.ToUInt32(b, 4);
            var o = 8;
            if (version >= 7)
            {
                o += 4 + BitConverter.ToInt32(b, o) * 20; // custom versions: a GUID and a number each
            }
            o += 12; // length, network version, changelist
            var nameLength = BitConverter.ToInt32(b, o);
            o += 4 + (nameLength < 0 ? -nameLength * 2 : nameLength) + 4; // the replay's name, live or not
            if (version >= 3) o += 8; // date
            if (version >= 2) o += 4; // compressed
            if (version >= 6) o += 4 + 4 + BitConverter.ToInt32(b, o + 4); // encrypted, key
            using var light = new MemoryStream(b.Length);
            light.Write(b, 0, o);
            var dropped = false;
            while (o + 8 <= b.Length)
            {
                var type = BitConverter.ToUInt32(b, o);
                var size = BitConverter.ToInt32(b, o + 4);
                if (size < 0 || o + 8L + size > b.Length)
                {
                    return null;
                }
                if (type == 2) dropped = true; // checkpoint
                else light.Write(b, o, 8 + size);
                o += 8 + size;
            }
            return dropped && o == b.Length ? light.ToArray() : null;
        }
        catch
        {
            return null;
        }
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
