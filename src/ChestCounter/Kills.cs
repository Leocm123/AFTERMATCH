namespace ChestCounter;

/// <summary>
/// The player's eliminations: the replay's end-of-match stats (the game's end screen), else the player's score as the
/// server keeps it (sent for every player of the match, whatever the distance), else the elimination events. The
/// teammates' come from their score the same way. The details (distance, place, sprite...) come from the events, whose
/// credit can differ by one now and then from the score (who finished a knocked player). The Kills
/// tab, the map's "Eliminations" layer and the overlay's kill figures all come from here.
/// </summary>
public static class Kills
{
    /// <summary>Eliminations in a match, or null when the replay does not tell (matches analyzed before version 1.15 without stats).</summary>
    public static int? Of(MatchRecord m) => m.Eliminations ?? (m.Events != null ? m.Events.Count(e => e.Kind == "elim") : null);

    /// <summary>
    /// Eliminations of a match in progress: the player's score as the server keeps it (the end-of-match stats only
    /// come at the end), else the elimination events.
    /// </summary>
    public static int Live(MatchRecord? live) => live?.Eliminations ?? live?.Events?.Count(e => e.Kind == "elim") ?? 0;

    public static int Total(IEnumerable<MatchRecord> matches) => matches.Sum(m => Of(m) ?? 0);

    // ---- The Career tab's figure (typed by the player) ---------------------------------------------------------

    /// <summary>Start of the current season: the treasure hunt's first week (content.json).</summary>
    public static DateTime SeasonStart => TreasureCatalog.HuntStart;

    private static bool InSeason(MatchRecord m) => (m.MatchStartUtc ?? m.AnalyzedAtUtc) >= SeasonStart;

    /// <summary>The season's eliminations counted in the replays.</summary>
    public static int CountedThisSeason(IEnumerable<MatchRecord> matches) => Total(matches.Where(InSeason));

    /// <summary>The typed figure when it belongs to the current season, null otherwise.</summary>
    public static SeasonKills? ThisSeason(SeasonKills? s) => s != null && s.SeasonStartUtc == SeasonStart ? s : null;

    /// <summary>
    /// The season's eliminations as the game counts them: the Career figure typed, plus what the counter counted since.
    /// Null when no figure was typed this season. <paramref name="live"/>: eliminations of the match in progress.
    /// </summary>
    public static int? GameSeason(TrackerData d, int live = 0) => d.SeasonKillsShown is { } s
        ? Math.Max(0, s.Game + CountedThisSeason(d.Matches) - s.CountedThen) + live
        : null;

    /// <summary>The total the overlay and the tab show: the game's season figure when typed, else everything counted.</summary>
    public static int Shown(TrackerData d, int live = 0) => GameSeason(d, live) ?? Total(d.Matches) + live;

    /// <summary>The player was eliminated in this match (null when the replay does not tell).</summary>
    private static bool? Died(MatchRecord m) => m.Events != null ? m.Events.Any(e => e.Kind == "death") : m.Placement is int p ? p > 1 : null;

    /// <summary>Minutes alive: until the player's elimination, else the whole match.</summary>
    private static double MinutesAlive(MatchRecord m)
    {
        var death = m.Events?.FirstOrDefault(e => e.Kind == "death")?.T;
        var end = death ?? m.DurationSeconds ?? m.Events?.Select(e => e.T).DefaultIfEmpty(0).Max() ?? 0;
        return Math.Max(0, end) / 60.0;
    }

    private static string Pct(int n, int of) => of == 0 ? "0" : Math.Round(100.0 * n / of).ToString("0", L.Culture);

    /// <summary>Everything the Kills tab shows.</summary>
    public static object Stats(TrackerData data)
    {
        var all = Profiles.Counted(data).ToList();
        var matches = all.Where(m => Of(m) != null).ToList();
        var detailed = matches.Where(m => m.Events != null).ToList();
        var elims = detailed.SelectMany(m => m.Events!.Where(e => e.Kind == "elim").Select(e => (m, e))).ToList();
        var knocks = detailed.Sum(m => m.Events!.Count(e => e.Kind == "knock"));
        var total = Total(matches);
        var deaths = matches.Count(m => Died(m) == true);
        var minutes = matches.Sum(MinutesAlive);
        var best = matches.OrderByDescending(m => Of(m)).ThenBy(Goals.When).FirstOrDefault();
        var longest = elims.Where(x => x.e.Dist != null).OrderByDescending(x => x.e.Dist).FirstOrDefault();
        string MatchLabel(MatchRecord m) => $"{L.DateTimeShort(Goals.When(m))} · {Pretty.Playlist(m.Playlist)} · {Pretty.Placement(m)}";

        // Distance of each elimination (the player and the victim both in the replay).
        var withDist = elims.Where(x => x.e.Dist != null).ToList();
        var ranges = new[]
        {
            (L.T("Corps à corps (< 10 m)", "Close (< 10 m)", "Cerca (< 10 m)", "Curta (< 10 m)"), 0, 10),
            (L.T("Moyenne (10–50 m)", "Mid (10–50 m)", "Media (10–50 m)", "Média (10–50 m)"), 10, 50),
            (L.T("Longue (50–150 m)", "Long (50–150 m)", "Larga (50–150 m)", "Longa (50–150 m)"), 50, 150),
            (L.T("Très longue (150 m +)", "Very long (150 m +)", "Muy larga (150 m +)", "Muito longa (150 m +)"), 150, int.MaxValue),
        };
        var distance = ranges.Select(r => new { name = r.Item1, n = withDist.Count(x => x.e.Dist >= r.Item2 && x.e.Dist < r.Item3) }).ToList();

        // Bots or players.
        var bots = elims.Count(x => x.e.Bot == true);
        var people = elims.Count(x => x.e.Bot == false);

        // By mode and by placement: average eliminations per match.
        var modes = matches.GroupBy(m => Pretty.Playlist(m.Playlist)).Select(g => new { name = g.Key, matches = g.Count(), kills = g.Sum(m => Of(m) ?? 0), avg = Math.Round(g.Average(m => Of(m) ?? 0), 2) })
            .OrderByDescending(x => x.matches).ToList();
        var placements = new[]
        {
            (L.T("Victoire", "Victory", "Victoria", "Vitória"), 1, 1),
            (L.T("Top 10", "Top 10", "Top 10", "Top 10"), 2, 10),
            (L.T("Top 11–25", "Top 11–25", "Top 11–25", "Top 11–25"), 11, 25),
            (L.T("Au-delà", "Beyond", "Más allá", "Abaixo do 25º"), 26, int.MaxValue),
        }.Select(p => (p.Item1, list: matches.Where(m => m.Placement is int x && x >= p.Item2 && x <= p.Item3).ToList()))
            .Where(p => p.list.Count > 0)
            .Select(p => new { name = p.Item1, matches = p.list.Count, avg = Math.Round(p.list.Average(m => Of(m) ?? 0), 2) }).ToList();

        // The last 8 weeks (Monday to Sunday).
        var thisWeek = Goals.WeekStart(Goals.Today);
        var weeks = Enumerable.Range(0, 8).Select(i => thisWeek.AddDays(-7 * (7 - i))).Select(w =>
        {
            var list = matches.Where(m => Goals.When(m).Date >= w && Goals.When(m).Date < w.AddDays(7)).ToList();
            return new { label = w.ToString("dd/MM", L.Culture), kills = list.Sum(m => Of(m) ?? 0), matches = list.Count };
        }).ToList();

        // With the rest of the counter: sprite carried, vehicle, chests.
        var sprites = SpriteCards(detailed);
        var inVehicle = elims.Count(x => x.e.Vehicle != null);
        var chestBuckets = new[] { (0, 4, "0–4"), (5, 9, "5–9"), (10, 14, "10–14"), (15, 19, "15–19"), (20, int.MaxValue, "20+") }
            .Select(b => (b.Item3, list: matches.Where(m => m.ChestsOpened >= b.Item1 && m.ChestsOpened <= b.Item2).ToList()))
            .Where(b => b.list.Count > 0)
            .Select(b => new { name = b.Item1, matches = b.list.Count, avg = Math.Round(b.list.Average(m => Of(m) ?? 0), 2) }).ToList();
        // Eliminations before the player's first chest (fighting off the drop) and after it.
        var beforeFirstChest = elims.Count(x => x.m.Chests.Count == 0 || x.e.T < x.m.Chests.Min(c => c.TimeSeconds));
        var firstKill = detailed.Select(m => m.Events!.FirstOrDefault(e => e.Kind == "elim")?.T).Where(t => t != null).Select(t => (double)t!.Value).ToList();

        return new
        {
            matches = matches.Count,
            skipped = all.Count - matches.Count,
            detailed = detailed.Count,
            total,
            knocks,
            deaths,
            avg = matches.Count == 0 ? 0 : Math.Round((double)total / matches.Count, 2),
            kd = deaths == 0 ? (double?)null : Math.Round((double)total / deaths, 2),
            perMin = minutes < 1 ? (double?)null : Math.Round(total / minutes, 2),
            noKill = matches.Count(m => Of(m) == 0),
            best = best == null || Of(best) is not > 0 ? null : new { n = Of(best), label = MatchLabel(best) },
            longest = longest.m == null ? null : new { n = longest.e.Dist, label = MatchLabel(longest.m) },
            firstKill = firstKill.Count == 0 ? null : Pretty.Clock((float)firstKill.Average()),
            withDist = withDist.Count,
            distance,
            bots,
            people,
            botsPct = Pct(bots, bots + people),
            modes,
            placements,
            weeks,
            sprites,
            inVehicle,
            vehicles = elims.Where(x => x.e.Vehicle != null).GroupBy(x => x.e.Vehicle!).Select(g => new { name = Vehicles.Name(g.Key), n = g.Count() }).OrderByDescending(x => x.n).ToList(),
            chestBuckets,
            beforeFirstChest,
            afterFirstChest = elims.Count - beforeFirstChest,
            detailedKills = elims.Count,
            ranking = Ranking(all),
            periods = Periods(matches),
            perDay = PerDay(matches),
            goals = KillGoals.Of(all, null).Select(g => new { label = g.Label, text = g.Text, pct = g.Percent, done = g.Done }),
            recent = Recent(matches),
            // The Career tab's season figure, when typed: the total shown, and what it is made of.
            game = GameSeason(data),
            seasonCounted = CountedThisSeason(all),
            gameSet = data.SeasonKillsShown is { } s ? L.DateTimeShort(L.Shown(s.SetUtc)) : null,
        };
    }

    /// <summary>
    /// Today, this week (against the week before), the best day and week, and the streaks of matches with at least
    /// one elimination (the current one, the best one).
    /// </summary>
    private static object Periods(List<MatchRecord> matches)
    {
        var today = Goals.Today;
        var week = Goals.WeekStart(today);
        var todayList = matches.Where(m => Goals.When(m).Date == today).ToList();
        var weekList = matches.Where(m => Goals.When(m).Date >= week).ToList();
        var lastWeek = matches.Where(m => Goals.When(m).Date >= week.AddDays(-7) && Goals.When(m).Date < week).ToList();
        var byDay = matches.GroupBy(m => Goals.When(m).Date).Select(g => (Day: g.Key, Kills: Total(g))).OrderByDescending(x => x.Kills).ThenByDescending(x => x.Day).FirstOrDefault();
        var byWeek = matches.GroupBy(m => Goals.WeekStart(Goals.When(m).Date)).Select(g => (Week: g.Key, Kills: Total(g))).OrderByDescending(x => x.Kills).ThenByDescending(x => x.Week).FirstOrDefault();
        // Streaks: matches in a row (oldest to newest) with at least one elimination.
        int current = 0, best = 0, run = 0;
        foreach (var m in matches.OrderBy(Goals.When))
        {
            run = (Of(m) ?? 0) > 0 ? run + 1 : 0;
            best = Math.Max(best, run);
        }
        current = run;
        return new
        {
            today = Total(todayList),
            todayMatches = todayList.Count,
            week = Total(weekList),
            weekMatches = weekList.Count,
            lastWeek = Total(lastWeek),
            bestDay = byDay.Kills > 0 ? new { n = byDay.Kills, label = byDay.Day.ToString("dd/MM", L.Culture) } : null,
            bestWeek = byWeek.Kills > 0 ? new { n = byWeek.Kills, label = byWeek.Week.ToString("dd/MM", L.Culture) } : null,
            streak = current,
            bestStreak = best,
        };
    }

    /// <summary>Eliminations per day over the last 30 days (oldest first), for the chart.</summary>
    private static object PerDay(List<MatchRecord> matches)
    {
        var today = Goals.Today;
        return Enumerable.Range(0, 30).Select(i => today.AddDays(i - 29)).Select(d =>
        {
            var list = matches.Where(m => Goals.When(m).Date == d).ToList();
            return new { label = d.ToString("dd/MM", L.Culture), day = d.ToString("ddd dd/MM", L.Culture), kills = Total(list), matches = list.Count };
        }).ToList();
    }

    /// <summary>The latest matches (newest first, 60 at most): eliminations, knocks, the squad's, placement, longest elimination.</summary>
    private static object Recent(List<MatchRecord> matches) =>
        matches.OrderByDescending(Goals.When).Take(60).Select(m => new
        {
            id = m.SessionId,
            when = L.DateTimeShort(Goals.When(m)),
            mode = Pretty.Playlist(m.Playlist),
            place = Pretty.Placement(m),
            win = m.Placement == 1,
            kills = Of(m) ?? 0,
            knocks = m.Events?.Count(e => e.Kind == "knock"),
            squad = m.TeamChests.Any(t => !t.IsBot && t.Kills != null) ? (Of(m) ?? 0) + m.TeamChests.Sum(t => t.Kills ?? 0) : (int?)null,
            longest = m.Events?.Where(e => e.Kind == "elim" && e.Dist != null).Select(e => e.Dist).Max(),
            died = m.Events?.Any(e => e.Kind == "death"),
        }).ToList();

    /// <summary>
    /// One card per sprite: eliminations and knocks while carrying it, how long it was carried (until the player's
    /// elimination), eliminations per minute carried, and its most used look. "No sprite" last.
    /// </summary>
    private static List<object> SpriteCards(List<MatchRecord> detailed)
    {
        var acc = new Dictionary<string, (int Kills, int Knocks, double Seconds, HashSet<string> Matches, Dictionary<string, double> Looks)>();
        (int Kills, int Knocks, double Seconds, HashSet<string> Matches, Dictionary<string, double> Looks) Get(string k) =>
            acc.TryGetValue(k, out var a) ? a : acc[k] = (0, 0, 0, new HashSet<string>(), new Dictionary<string, double>());
        foreach (var m in detailed)
        {
            var end = m.Events!.FirstOrDefault(e => e.Kind == "death")?.T ?? m.DurationSeconds ?? float.MaxValue;
            foreach (var s in m.Sprites ?? [])
            {
                var secs = Math.Max(0, Math.Min(s.To, end) - s.From);
                if (secs <= 0) continue;
                var (kind, variant) = Sprites.Parse(s.Id);
                var a = Get(kind);
                a.Seconds += secs;
                a.Matches.Add(m.SessionId);
                a.Looks[variant] = a.Looks.GetValueOrDefault(variant) + secs;
                acc[kind] = a;
            }
            foreach (var e in m.Events!.Where(e => e.Kind is "elim" or "knock"))
            {
                var kind = e.Sprite == null ? "" : Sprites.Parse(e.Sprite).Kind;
                var a = Get(kind);
                if (e.Kind == "elim") a.Kills++; else a.Knocks++;
                a.Matches.Add(m.SessionId);
                acc[kind] = a;
            }
        }
        var total = acc.Values.Sum(a => a.Kills);
        return acc.Where(x => x.Value.Kills > 0 || x.Value.Knocks > 0 || x.Value.Seconds >= 60)
            .OrderBy(x => x.Key.Length == 0).ThenByDescending(x => x.Value.Kills).ThenByDescending(x => x.Value.Seconds)
            .Select(x => (object)new
            {
                name = x.Key.Length == 0 ? L.T("Sans esprit", "No sprite", "Sin espíritu", "Sem elemental") : Sprites.KindName(x.Key),
                none = x.Key.Length == 0,
                img = x.Key.Length == 0 ? null : Sprites.Image(x.Key, x.Value.Looks.OrderByDescending(l => l.Value).Select(l => l.Key).FirstOrDefault() ?? "A"),
                kills = x.Value.Kills,
                knocks = x.Value.Knocks,
                share = total == 0 ? 0 : (int)Math.Round(100.0 * x.Value.Kills / total),
                matches = x.Value.Matches.Count,
                minutes = Math.Round(x.Value.Seconds / 60, 1),
                perMin = x.Value.Seconds >= 60 ? Math.Round(x.Value.Kills / (x.Value.Seconds / 60), 2) : (double?)null,
            }).ToList();
    }

    /// <summary>
    /// The squad's eliminations ranking, per period (all, this month, this week): rows [name, you, matches together,
    /// eliminations, per match, best match, knocks], over the matches whose teammates' figures are known (since 1.17).
    /// </summary>
    private static object Ranking(List<MatchRecord> all)
    {
        var you = all.Select(m => m.PlayerName).FirstOrDefault(n => !string.IsNullOrEmpty(n)) ?? L.T("toi", "you", "tú", "você");
        var squadMatches = all.Where(m => Of(m) != null && m.TeamChests.Any(t => !t.IsBot && t.Kills != null)).ToList();
        List<object[]> Rows(List<MatchRecord> list)
        {
            var rows = list.SelectMany(m => m.TeamChests.Where(t => !t.IsBot && t.Kills != null).Select(t => (m, t)))
                .GroupBy(x => x.t.EpicId ?? x.t.Name)
                .Select(g =>
                {
                    var byMatch = g.GroupBy(x => x.m.SessionId).Select(mg => (Kills: mg.Sum(x => x.t.Kills ?? 0), Knocks: mg.Sum(x => x.t.Knocks ?? 0))).ToList();
                    return new object[]
                    {
                        g.OrderByDescending(x => Goals.When(x.m)).First().t.Name, 0, byMatch.Count, byMatch.Sum(x => x.Kills),
                        Math.Round((double)byMatch.Sum(x => x.Kills) / byMatch.Count, 2), byMatch.Max(x => x.Kills), byMatch.Sum(x => x.Knocks),
                    };
                }).OrderByDescending(r => (int)r[2]).Take(60).ToList();
            if (list.Count > 0)
            {
                rows.Add(new object[]
                {
                    you, 1, list.Count, list.Sum(m => Of(m)!.Value), Math.Round((double)list.Sum(m => Of(m)!.Value) / list.Count, 2),
                    list.Max(m => Of(m)!.Value), list.Sum(m => m.Events?.Count(e => e.Kind == "knock") ?? 0),
                });
            }
            return rows;
        }
        var weekStart = Goals.WeekStart(Goals.Today);
        var monthStart = new DateTime(Goals.Today.Year, Goals.Today.Month, 1);
        return new
        {
            all = Rows(squadMatches),
            month = Rows(squadMatches.Where(m => Goals.When(m).Date >= monthStart).ToList()),
            week = Rows(squadMatches.Where(m => Goals.When(m).Date >= weekStart).ToList()),
            medals = new[] { Icons.Medal(1), Icons.Medal(2), Icons.Medal(3) },
        };
    }
}
