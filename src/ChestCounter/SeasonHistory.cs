namespace ChestCounter;

/// <summary>
/// The "Seasons" tab: one summary card per season played (the current one first, even with no match yet). Every match
/// stays in data.json; a season is only the matches played between its start and the next one's.
/// </summary>
public static class SeasonHistory
{
    /// <param name="career">The profile's matches of all seasons (<see cref="Profiles.View"/> with "all").</param>
    /// <param name="currentKills">The current season's eliminations as shown everywhere (the Career figure when typed).</param>
    /// <param name="viewing">The season the window shows ("all" or a season's id).</param>
    public static List<object> Summary(TrackerData career, int? currentKills, string viewing)
    {
        var bySeason = career.Matches.GroupBy(m => GameModes.SeasonOf(m).Id).ToDictionary(g => g.Key, g => g.ToList());
        var seasons = GameModes.Seasons.Where(s => s.StartUtc <= DateTime.UtcNow)
            .Prepend(GameModes.Before)
            .Where(s => s.Id == GameModes.Current.Id || bySeason.ContainsKey(s.Id))
            .Reverse();
        return seasons.Select(s => Card(s, bySeason.GetValueOrDefault(s.Id) ?? new List<MatchRecord>(), s.Id == GameModes.Current.Id ? currentKills : null, viewing)).ToList();
    }

    private static object Card(GameModes.Season s, List<MatchRecord> matches, int? shownKills, string viewing)
    {
        var current = s.Id == GameModes.Current.Id;
        var next = GameModes.Seasons.FirstOrDefault(x => x.StartUtc > s.StartUtc && x.StartUtc <= DateTime.UtcNow);
        string Day(DateTime utc) => L.Shown(utc).ToString("dd/MM/yyyy", L.Culture);
        var from = s == GameModes.Before ? (matches.Count > 0 ? Day(matches.Min(Goals.When)) : "") : Day(s.StartUtc);
        var to = current ? L.T("aujourd'hui", "today", "hoy", "hoje") : next != null ? Day(next.StartUtc.AddMinutes(-1)) : "";

        var withKills = matches.Where(m => Kills.Of(m) != null).ToList();
        var counted = Kills.Total(withKills);
        var kills = shownKills ?? counted;
        var deaths = withKills.Count(m => Kills.Died(m) == true);
        var bestKills = withKills.Select(m => Kills.Of(m) ?? 0).DefaultIfEmpty(0).Max();
        var chests = matches.Sum(m => m.ChestsOpened);
        var treasures = matches.Sum(m => m.TreasureFinds.Count);
        var sprite = matches.SelectMany(m => m.Chests).Where(c => c.Sprite != null).GroupBy(c => Sprites.Parse(c.Sprite!).Kind)
            .OrderByDescending(g => g.Count()).FirstOrDefault();
        string Avg(double n, int of) => of == 0 ? "0" : (n / of).ToString("0.0", L.Culture);
        return new
        {
            id = s.Id,
            name = s.Name,
            current,
            viewing = viewing == s.Id,
            period = to.Length > 0 ? $"{from} – {to}" : from,
            matches = L.N(matches.Count),
            n = matches.Count,
            wins = L.N(matches.Count(m => m.Placement == 1)),
            kills = L.N(kills),
            game = shownKills != null && shownKills != counted,
            kd = deaths == 0 ? (counted > 0 ? L.N(counted) : "—") : ((double)counted / deaths).ToString("0.00", L.Culture),
            killsPer = Avg(counted, withKills.Count),
            bestKills = L.N(bestKills),
            chests = L.N(chests),
            chestsPer = Avg(chests, matches.Count),
            bestChests = L.N(matches.Select(m => m.ChestsOpened).DefaultIfEmpty(0).Max()),
            treasures = treasures > 0 ? L.N(treasures) : null,
            sprite = sprite == null ? null : Sprites.KindName(sprite.Key),
            spriteImg = sprite == null ? null : Sprites.Image(sprite.Key, sprite.GroupBy(c => Sprites.Parse(c.Sprite!).Variant).OrderByDescending(g => g.Count()).First().Key),
        };
    }
}
