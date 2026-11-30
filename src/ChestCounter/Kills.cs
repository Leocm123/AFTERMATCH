namespace ChestCounter;

/// <summary>
/// The player's eliminations: counted from the replay's own figure (the match stats, the same as the game's) or, when
/// it is missing (the player did not record the replay, a match in progress), from the elimination events. The Kills
/// tab, the map's "Eliminations" layer and the overlay's kill figures all come from here.
/// </summary>
public static class Kills
{
    /// <summary>Eliminations in a match, or null when the replay does not tell (matches analyzed before version 1.15 without stats).</summary>
    public static int? Of(MatchRecord m) => m.Eliminations ?? (m.Events != null ? m.Events.Count(e => e.Kind == "elim") : null);

    /// <summary>Eliminations of a match in progress (its stats only come at the end).</summary>
    public static int Live(MatchRecord? live) => live?.Events?.Count(e => e.Kind == "elim") ?? 0;

    public static int Total(IEnumerable<MatchRecord> matches) => matches.Sum(m => Of(m) ?? 0);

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
        var sprites = elims.GroupBy(x => x.e.Sprite == null ? "" : Sprites.Parse(x.e.Sprite).Kind)
            .Select(g => new { name = g.Key.Length == 0 ? L.T("Sans esprit", "No sprite", "Sin espíritu", "Sem elemental") : Sprites.KindName(g.Key), img = g.Key.Length == 0 ? null : Sprites.Image(g.Key, "A"), n = g.Count() })
            .OrderByDescending(x => x.n).ToList();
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
        };
    }
}
