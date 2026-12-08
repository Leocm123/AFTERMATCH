namespace ChestCounter;

/// <summary>Size and opacity choices of the overlay window (percent), offered in the settings.</summary>
public static class OverlayAppearance
{
    public static readonly int[] Sizes = { 70, 80, 90, 100, 115, 130, 150, 175 };

    /// <summary>Below 30 % the numbers can no longer be read.</summary>
    public static readonly int[] Opacities = { 100, 90, 80, 70, 60, 50, 40, 30 };

    public static int ClampSize(int percent) => Math.Clamp(percent, Sizes[0], Sizes[^1]);
    public static int ClampOpacity(int percent) => Math.Clamp(percent, Opacities[^1], 100);

    /// <summary>Next value of the list, back to the first one after the last (or for a value edited by hand).</summary>
    public static int Next(int[] values, int current) => values[(Array.IndexOf(values, current) + 1) % values.Length];
}

/// <summary>Builds what the overlays (window and OBS page) show from the saved matches and the match in progress.</summary>
public static class OverlayModel
{
    /// <summary>Caption of the right counter between two matches (also used to keep the overlay width stable).</summary>
    public static string LastMatchCaption => L.T("dernière partie", "last match", "última partida", "última partida");

    /// <summary>What the overlays count: "chests", "kills" or "both" (Overlay tab).</summary>
    public static volatile string Content = "chests";

    public static readonly string[] Contents = { "chests", "kills", "both" };

    /// <summary>Fortnite Infinite: the run's level as the last fact (Overlay tab, off by default).</summary>
    public static volatile bool ShowRun;

    /// <summary>Label of the run's level (wins in a row as an Infinite).</summary>
    public static string RunLabel => L.T("Série", "Run", "Racha", "Jornada");

    private static string Elims(int n) => L.Count(n, "élimination", "elimination", "eliminación", "abate");

    /// <param name="live">Figures of the match in progress, when the replay could be read (null otherwise).</param>
    /// <param name="inProgress">A match is being recorded (even if its figures are not readable yet).</param>
    public static OverlayView Build(TrackerData d, MatchRecord? live, bool inProgress, bool showSquad = true)
    {
        var view = BuildContent(d, live, inProgress, showSquad);
        return ShowRun && Infinite.HasData(d.Matches) ? view with { Run = L.N(Infinite.Level(d.Matches)) } : view;
    }

    private static OverlayView BuildContent(TrackerData d, MatchRecord? live, bool inProgress, bool showSquad)
    {
        if (Content == "kills")
        {
            return BuildKills(d, live, inProgress);
        }
        var view = BuildChests(d, live, inProgress, showSquad);
        if (Content != "both")
        {
            return view;
        }
        // Both totals side by side (chests, then eliminations), and each fact as "chests · eliminations", in the
        // same order as the totals.
        var liveKills = Kills.Live(live);
        var sessionKills = Kills.Total(d.Matches.Where(ReportWriter.IsThisSession)) + liveKills;
        var last = d.Matches.OrderByDescending(m => m.MatchStartUtc ?? m.AnalyzedAtUtc).FirstOrDefault();
        var lastKills = last != null ? Kills.Of(last) : null;
        var facts = new List<OverlayRow>
        {
            new(L.T("Dernière", "Last", "Última", "Última"), view.Last == null ? "—" : $"{view.Last} · {(lastKills is int lk ? L.N(lk) : "—")}"),
        };
        if (StreamLive.On)
        {
            // During a live: its chests and eliminations, and the squad's eliminations.
            var liveMatches = StreamLive.Matches(d.Matches);
            facts.Add(new(LiveLabel, $"{L.N(liveMatches.Sum(m => m.ChestsOpened) + (live?.ChestsOpened ?? 0))} · {L.N(StreamLive.MyKills(d.Matches, live))}"));
            facts.Add(new(LiveSquadLabel, L.N(StreamLive.SquadKills(d.Matches, live))));
        }
        else
        {
            facts.Add(new(L.T("Session", "Session", "Sesión", "Sessão"), $"{view.Session} · {L.N(sessionKills)}"));
            if (view.Squad != null)
            {
                facts.Add(new(SquadLabel, view.Squad));
            }
        }
        if (!TreasureCatalog.HuntOver)
        {
            facts.Add(new(L.T("Trésors", "Treasures", "Tesoros", "Tesouros"), view.Treasures, Treasure: true));
        }
        // The goals of both: chests, then eliminations.
        var goals = (view.Goals ?? []).Concat(KillGoals.Of(d.Matches, live)).ToList();
        return view with { Facts = facts, KillsTotal = L.N(Kills.Shown(d, liveKills)), Goals = goals };
    }

    /// <summary>"Live": the facts of the live (its own word in every language, as streamers say it).</summary>
    private static string LiveLabel => "Live";

    /// <summary>The squad's eliminations during the live.</summary>
    private static string LiveSquadLabel => "Squad";

    /// <summary>
    /// The eliminations overlay: the total, the match in progress, and as facts the last match, the session and the
    /// record (most in one match), or during a live its own figures; the eliminations goals.
    /// </summary>
    private static OverlayView BuildKills(TrackerData d, MatchRecord? live, bool inProgress)
    {
        var liveKills = Kills.Live(live);
        var total = Kills.Shown(d, liveKills); // the Career season figure when typed
        var session = d.Matches.Where(ReportWriter.IsThisSession).ToList();
        var sessionKills = Kills.Total(session) + liveKills;
        var last = d.Matches.OrderByDescending(m => m.MatchStartUtc ?? m.AnalyzedAtUtc).FirstOrDefault();
        var lastKills = last != null ? Kills.Of(last) : null;
        var record = Math.Max(d.Matches.Select(m => Kills.Of(m) ?? 0).DefaultIfEmpty(0).Max(), liveKills);
        // During a live: the player's and the squad's eliminations since it started, instead of the session's.
        var facts = StreamLive.On
            ? new List<OverlayRow>
            {
                new(L.T("Dernière", "Last", "Última", "Última"), lastKills is int lk0 ? L.N(lk0) : "—"),
                new(LiveLabel, L.N(StreamLive.MyKills(d.Matches, live))),
                new(LiveSquadLabel, L.N(StreamLive.SquadKills(d.Matches, live))),
            }
            : new List<OverlayRow>
            {
                new(L.T("Dernière", "Last", "Última", "Última"), lastKills is int lk ? L.N(lk) : "—"),
                new(L.T("Session", "Session", "Sesión", "Sessão"), L.N(sessionKills)),
                new(L.T("Record", "Best", "Récord", "Recorde"), L.N(record)),
            };
        var goals = KillGoals.Of(d.Matches, live);
        var rows = new List<OverlayRow>
        {
            new(L.T("Session", "Session", "Sesión", "Sessão"), Elims(sessionKills)),
            new(L.T("Dernière", "Last", "Última", "Última"), lastKills is int l2 ? Elims(l2) : "—"),
            new(L.T("Record", "Best", "Récord", "Recorde"), Elims(record)),
        };
        if (live != null)
        {
            return new OverlayView(L.N(total), L.N(liveKills), L.T("partie en cours", "current match", "partida actual", "partida atual"), true, L.T("● EN DIRECT", "● LIVE", "● EN DIRECTO", "● AO VIVO"), rows, Session: L.N(sessionKills), Last: lastKills is int a ? L.N(a) : null, Goals: goals, Kills: true, Facts: facts);
        }
        if (inProgress)
        {
            return new OverlayView(L.N(total), "…", L.T("en cours", "in progress", "en curso", "em andamento"), true, L.T("● PARTIE EN COURS", "● MATCH IN PROGRESS", "● PARTIDA EN CURSO", "● PARTIDA EM ANDAMENTO"), rows, Session: L.N(sessionKills), Last: lastKills is int b ? L.N(b) : null, Goals: goals, Kills: true, Facts: facts);
        }
        return new OverlayView(L.N(total), lastKills is int c ? L.N(c) : null, LastMatchCaption, false, null, rows, Session: L.N(sessionKills), Last: lastKills is int e ? L.N(e) : null, Goals: goals, Kills: true, Facts: facts);
    }

    private static OverlayView BuildChests(TrackerData d, MatchRecord? live, bool inProgress, bool showSquad)
    {
        var liveChests = live?.ChestsOpened ?? 0;
        var liveTreasures = live?.TreasureFinds.Count ?? 0;

        var total = d.TotalChests + liveChests;
        // Squad total: only once a teammate's chest has been counted (never for a solo player).
        var team = d.TeamChests + (live?.TeamChestsOpened ?? 0);
        var squad = showSquad && team > 0 ? L.N(total + team) : null;
        var session = d.Matches.Where(ReportWriter.IsThisSession).ToList();
        var rows = new List<OverlayRow>();

        // Session: chests, then small grey "n parties · moy. x" (finished matches of this session).
        string? sessionDetail = null;
        if (session.Count > 0)
        {
            var avg = (double)session.Sum(m => m.ChestsOpened) / session.Count;
            var avgText = Math.Round(avg, MidpointRounding.AwayFromZero).ToString("0", L.Culture);
            sessionDetail = $"{L.Count(session.Count, "partie", "parties", "match", "matches", "partida", "partidas", "partida", "partidas")} · {L.T("moy.", "avg.", "media", "méd.")} {avgText}";
        }
        rows.Add(new OverlayRow(L.T("Session", "Session", "Sesión", "Sessão"), L.Count(session.Sum(m => m.ChestsOpened) + liveChests, "coffre", "chest", "cofre", "baú"), Detail: sessionDetail));

        var last = d.Matches.OrderByDescending(m => m.MatchStartUtc ?? m.AnalyzedAtUtc).FirstOrDefault();
        if (last != null)
        {
            rows.Add(new OverlayRow(L.T("Dernière", "Last", "Última", "Última"), L.Count(last.ChestsOpened, "coffre", "chest", "cofre", "baú")));
        }

        var treasures = d.Matches.Sum(m => m.TreasureFinds.Count) + liveTreasures;
        if (squad != null)
        {
            rows.Add(new OverlayRow(SquadLabel, L.Count(total + team, "coffre", "chest", "cofre", "baú")));
        }
        // Goals of the day / week (Settings): "32/50", "50/50 ✓" once reached.
        var goals = Goals.Of(d.Matches, liveChests);
        rows.AddRange(goals.Select(g => new OverlayRow(g.Label, g.Text)));
        rows.Add(new OverlayRow(L.T("Trésors", "Treasures", "Tesoros", "Tesouros"), $"★ {L.N(treasures)}", Treasure: true));

        // Right counter: the match in progress when readable, "…" while it cannot be read yet, else the last match.
        if (live != null)
        {
            return new OverlayView(L.N(total), L.N(live.ChestsOpened), L.T("partie en cours", "current match", "partida actual", "partida atual"), true, L.T("● EN DIRECT", "● LIVE", "● EN DIRECTO", "● AO VIVO"), rows, L.N(treasures), L.N(session.Sum(m => m.ChestsOpened) + liveChests), last != null ? L.N(last.ChestsOpened) : null, squad, goals);
        }
        if (inProgress)
        {
            return new OverlayView(L.N(total), "…", L.T("en cours", "in progress", "en curso", "em andamento"), true, L.T("● PARTIE EN COURS", "● MATCH IN PROGRESS", "● PARTIDA EN CURSO", "● PARTIDA EM ANDAMENTO"), rows, L.N(treasures), L.N(session.Sum(m => m.ChestsOpened) + liveChests), last != null ? L.N(last.ChestsOpened) : null, squad, goals);
        }
        return new OverlayView(L.N(total), last != null ? L.N(last.ChestsOpened) : null, LastMatchCaption, false, null, rows, L.N(treasures), L.N(session.Sum(m => m.ChestsOpened) + liveChests), last != null ? L.N(last.ChestsOpened) : null, squad, goals);
    }

    /// <summary>Label of the squad total (the player + every teammate, duo, trio or squad).</summary>
    public static string SquadLabel => L.T("Équipe", "Squad", "Equipo", "Esquadrão");

    /// <summary>Small titles above the totals on the Panel.</summary>
    public static string ChestsTitle => L.T("Coffres", "Chests", "Cofres", "Baús");

    public static string KillsTitle => L.T("Éliminations", "Eliminations", "Eliminaciones", "Abates");

    /// <summary>Tag of the Panel while a match is in progress: its chests are counted once it is over (the replay can be read
    /// only then).</summary>
    public static string InMatchLabel => L.T("En partie", "In a match", "En partida", "Em partida");
}
