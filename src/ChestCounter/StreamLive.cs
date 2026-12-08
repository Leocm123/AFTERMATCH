namespace ChestCounter;

/// <summary>
/// Elimination goals (Settings): per day, per week, during the live, and the squad's during the live. Shown on the
/// overlay (eliminations, or chests + eliminations) and in the Kills tab. The daily and weekly ones can be set by the
/// counter from the player's recent days and weeks, like the chest goals (<see cref="Goals.Auto"/>).
/// </summary>
public static class KillGoals
{
    public static int Daily { get; set; }
    public static int Weekly { get; set; }
    public static int Live { get; set; }
    public static int LiveSquad { get; set; }

    /// <summary>Daily and weekly goals set by the counter from the player's recent days and weeks (Settings), instead of fixed numbers.</summary>
    public static bool Auto { get; set; }

    /// <summary>
    /// Suggested daily goal: the average of the last 14 days played (today left out) plus 10 %, rounded up, at least 3;
    /// 0 without history. Only the matches whose replay tells the eliminations count.
    /// </summary>
    public static int SuggestedDaily(IReadOnlyList<MatchRecord> matches)
    {
        var today = Goals.Today;
        var days = matches.Where(m => Kills.Of(m) != null && Goals.When(m).Date < today && Goals.When(m).Date >= today.AddDays(-14))
            .GroupBy(m => Goals.When(m).Date).Select(g => Kills.Total(g)).ToList();
        return days.Count == 0 ? 0 : Math.Max(3, (int)Math.Ceiling(days.Average() * 1.1));
    }

    /// <summary>Suggested weekly goal: the average of the last 4 weeks played (this one left out) plus 10 %, rounded up to 5, at least 10.</summary>
    public static int SuggestedWeekly(IReadOnlyList<MatchRecord> matches)
    {
        var week = Goals.WeekStart(Goals.Today);
        var weeks = matches.Where(m => Kills.Of(m) != null && Goals.When(m).Date < week && Goals.When(m).Date >= week.AddDays(-28))
            .GroupBy(m => Goals.WeekStart(Goals.When(m).Date)).Select(g => Kills.Total(g)).ToList();
        return weeks.Count == 0 ? 0 : Math.Max(10, (int)Math.Ceiling(weeks.Average() * 1.1 / 5) * 5);
    }

    /// <summary>The daily and weekly goals in force: the suggested ones when automatic (the fixed ones while there is no history).</summary>
    public static (int Daily, int Weekly) Targets(IReadOnlyList<MatchRecord> matches)
    {
        if (!Auto) return (Daily, Weekly);
        var d = SuggestedDaily(matches);
        var w = SuggestedWeekly(matches);
        return (d > 0 ? d : Daily, w > 0 ? w : Weekly);
    }

    public static string DailyLabel => L.T("Éliminations du jour", "Eliminations today", "Eliminaciones del día", "Abates do dia");
    public static string WeeklyLabel => L.T("Éliminations de la semaine", "Eliminations this week", "Eliminaciones de la semana", "Abates da semana");
    public static string LiveLabel => L.T("Éliminations du live", "Live eliminations", "Eliminaciones del directo", "Abates na live");
    public static string LiveSquadLabel => L.T("Équipe pendant le live", "Squad during the live", "Equipo en el directo", "Squad na live");

    /// <param name="live">The match in progress (its eliminations count at once).</param>
    public static List<Goals.Progress> Of(IReadOnlyList<MatchRecord> matches, MatchRecord? live)
    {
        var list = new List<Goals.Progress>();
        var liveKills = Kills.Live(live);
        var (daily, weekly) = Targets(matches);
        if (daily > 0)
        {
            list.Add(new(DailyLabel, Kills.Total(matches.Where(m => Goals.When(m).Date == Goals.Today)) + liveKills, daily, L.T("Jour", "Day", "Día", "Dia")));
        }
        if (weekly > 0)
        {
            var from = Goals.WeekStart(Goals.Today);
            list.Add(new(WeeklyLabel, Kills.Total(matches.Where(m => Goals.When(m).Date >= from)) + liveKills, weekly, L.T("Semaine", "Week", "Semana", "Semana")));
        }
        if (StreamLive.On && Live > 0)
        {
            list.Add(new(LiveLabel, StreamLive.MyKills(matches, live), Live, "Live"));
        }
        if (StreamLive.On && LiveSquad > 0)
        {
            list.Add(new(LiveSquadLabel, StreamLive.SquadKills(matches, live), LiveSquad, "Squad"));
        }
        return list;
    }
}

/// <summary>
/// The live mode, for streamers who play with their viewers: from "Start the live" on, the player's and the squad's
/// eliminations, the viewers' ranking (everybody who played with the streamer since) and the MVP of the last match.
/// </summary>
public static class StreamLive
{
    /// <summary>When the live started (UTC); null = no live.</summary>
    public static DateTime? Since { get; set; }

    public static bool On => Since != null;

    public static bool InLive(MatchRecord m) => Since is { } s && (m.MatchStartUtc ?? m.AnalyzedAtUtc) >= s;

    /// <summary>The live's finished matches.</summary>
    public static List<MatchRecord> Matches(IEnumerable<MatchRecord> matches) => matches.Where(InLive).ToList();

    /// <summary>The squad's eliminations in a match: the player's and every teammate's.</summary>
    private static int Squad(MatchRecord m, bool inProgress) =>
        (inProgress ? Kills.Live(m) : Kills.Of(m) ?? 0) + m.TeamChests.Sum(t => t.Kills ?? 0);

    public static int MyKills(IEnumerable<MatchRecord> matches, MatchRecord? live) =>
        On ? Kills.Total(Matches(matches)) + Kills.Live(live) : 0;

    public static int SquadKills(IEnumerable<MatchRecord> matches, MatchRecord? live) =>
        On ? Matches(matches).Sum(m => Squad(m, false)) + (live != null ? Squad(live, true) : 0) : 0;

    /// <summary>
    /// Everything the live shows (Kills tab, OBS page): its start, the player's and the squad's eliminations, the
    /// ranking of everybody who played in it, and the MVP of its last finished match. Null when no live is going on.
    /// </summary>
    public static Board? BoardOf(TrackerData d, MatchRecord? live)
    {
        if (!On)
        {
            return null;
        }
        var you = d.Matches.Select(m => m.PlayerName).FirstOrDefault(n => !string.IsNullOrEmpty(n)) ?? L.T("toi", "you", "tú", "você");
        var matches = Matches(d.Matches).OrderBy(Goals.When).ToList();
        var rows = new Dictionary<string, BoardRow>();
        void Add(string key, string name, bool isYou, int kills, int knocks)
        {
            if (!rows.TryGetValue(key, out var r))
            {
                rows[key] = r = new BoardRow { Name = name, You = isYou };
            }
            r.Name = name;
            r.Kills += kills;
            r.Knocks += knocks;
            r.Matches++;
            r.Best = Math.Max(r.Best, kills);
        }
        void AddMatch(MatchRecord m, bool inProgress)
        {
            Add("", you, true, inProgress ? Kills.Live(m) : Kills.Of(m) ?? 0, m.Events?.Count(e => e.Kind == "knock") ?? 0);
            foreach (var t in m.TeamChests.Where(t => !t.IsBot))
            {
                Add(t.EpicId ?? t.Name, t.Name, false, t.Kills ?? 0, t.Knocks ?? 0);
            }
        }
        matches.ForEach(m => AddMatch(m, false));
        if (live != null)
        {
            AddMatch(live, true);
        }

        // The MVP of the last finished match: who of the squad eliminated the most (the player first on a tie), and the
        // best of the teammates alone (for the OBS page when the streamer leaves themselves out).
        BoardRow? mvp = null, mvpViewers = null;
        if (matches.LastOrDefault() is { } last)
        {
            var mates = last.TeamChests.Where(t => !t.IsBot).Select(t => (Name: t.Name, Kills: t.Kills ?? 0)).ToList();
            var squad = new List<(string Name, int Kills)> { (you, Kills.Of(last) ?? 0) };
            squad.AddRange(mates);
            var top = squad.OrderByDescending(x => x.Kills).First();
            if (top.Kills > 0)
            {
                mvp = new BoardRow { Name = top.Name, Kills = top.Kills, You = top.Name == you };
            }
            if (mates.Count > 0 && mates.OrderByDescending(x => x.Kills).First() is { Kills: > 0 } best)
            {
                mvpViewers = new BoardRow { Name = best.Name, Kills = best.Kills };
            }
        }
        return new Board
        {
            Since = Since!.Value,
            Matches = matches.Count + (live != null ? 1 : 0),
            MyKills = MyKills(d.Matches, live),
            SquadKills = SquadKills(d.Matches, live),
            Rows = rows.Values.OrderByDescending(r => r.Kills).ThenByDescending(r => r.You).ThenBy(r => r.Name).ToList(),
            Mvp = mvp,
            MvpViewers = mvpViewers,
            Goals = KillGoals.Of(d.Matches, live).Where(g => g.Label == KillGoals.LiveLabel || g.Label == KillGoals.LiveSquadLabel).ToList(),
        };
    }

    public sealed class BoardRow
    {
        public string Name { get; set; } = "";
        public bool You { get; set; }
        public int Kills { get; set; }
        public int Knocks { get; set; }
        public int Matches { get; set; }
        public int Best { get; set; }
    }

    public sealed class Board
    {
        public DateTime Since { get; set; }
        public int Matches { get; set; }
        public int MyKills { get; set; }
        public int SquadKills { get; set; }
        public List<BoardRow> Rows { get; set; } = new();
        public BoardRow? Mvp { get; set; }
        /// <summary>The MVP among the teammates only (the streamer left out).</summary>
        public BoardRow? MvpViewers { get; set; }
        public List<Goals.Progress> Goals { get; set; } = new();

        /// <summary>
        /// The board as the OBS page shows it when the streamer leaves themselves out: the viewers' ranking only, their
        /// MVP, the squad's goal (not the personal one), and no "yours".
        /// </summary>
        public Board WithoutMe() => new()
        {
            Since = Since,
            Matches = Matches,
            MyKills = -1,
            SquadKills = SquadKills,
            Rows = Rows.Where(r => !r.You).ToList(),
            Mvp = MvpViewers,
            MvpViewers = MvpViewers,
            Goals = Goals.Where(g => g.Label != KillGoals.LiveLabel).ToList(),
        };
    }
}
