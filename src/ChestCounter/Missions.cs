namespace ChestCounter;

/// <summary>
/// Weekly missions: three challenges drawn each Monday from what the player usually does (buried chests, storm,
/// destroyed, rare, sprite chests, treasures, favourite sprite, best match), each target a little above their average
/// of the 4 weeks before. Same missions all week (drawn from the week's date), progress from this week's matches.
/// </summary>
public static class Missions
{
    public sealed record Mission(string Id, string Icon, string Title, int Value, int Target, string? Image = null)
    {
        public bool Done => Value >= Target;
        public int Percent => Target <= 0 ? 0 : Math.Min(100, (int)Math.Round(100.0 * Value / Target));
    }

    private static int Metric(string id, IEnumerable<MatchRecord> matches, string? sprite) => id switch
    {
        "buried" => matches.Sum(m => m.Chests.Count(c => ChestKinds.Canonical(c.Kind) == ChestKinds.Buried)),
        "storm" => matches.Sum(m => m.Chests.Count(c => c.InStorm == true)),
        "destroyed" => matches.Sum(m => m.Chests.Count(c => c.Destroyed)),
        "rare" => matches.Sum(m => m.Chests.Count(c => ChestKinds.Canonical(c.Kind) == ChestKinds.Rare)),
        "spirit" => matches.Sum(m => m.Chests.Count(c => ChestKinds.Canonical(c.Kind) == ChestKinds.Extraction)),
        "treasure" => matches.Sum(m => m.TreasureFinds.Count),
        "sprite" => matches.Sum(m => m.Chests.Count(c => c.Sprite != null && Sprites.Parse(c.Sprite).Kind == sprite)),
        "best" => matches.Select(m => m.ChestsOpened).DefaultIfEmpty(0).Max(),
        // Eliminations (the events of matches analyzed since version 1.17; the match figure for the totals).
        "kills" => Kills.Total(matches),
        "bestkills" => matches.Select(m => Kills.Of(m) ?? 0).DefaultIfEmpty(0).Max(),
        "killsprite" => Elims(matches).Count(e => e.Sprite != null && Sprites.Parse(e.Sprite).Kind == sprite),
        "longkill" => Elims(matches).Count(e => e.Dist >= 50),
        "vehiclekill" => Elims(matches).Count(e => e.Vehicle != null),
        "earlykill" => matches.Sum(m => (m.Events ?? []).Count(e => e.Kind == "elim" && (m.Chests.Count == 0 || e.T < m.Chests.Min(c => c.TimeSeconds)))),
        "squadall" => matches.Count(m => (Kills.Of(m) ?? 0) > 0 && m.TeamChests.Any(t => !t.IsBot && t.Kills != null) && m.TeamChests.Where(t => !t.IsBot).All(t => t.Kills > 0)),
        _ => 0,
    };

    private static IEnumerable<MatchEvent> Elims(IEnumerable<MatchRecord> matches) => matches.SelectMany(m => (m.Events ?? []).Where(e => e.Kind == "elim"));

    public static List<Mission> Of(IReadOnlyList<MatchRecord> matches)
    {
        var week = Goals.WeekStart(Goals.Today);
        var thisWeek = matches.Where(m => Goals.When(m).Date >= week).ToList();
        var history = matches.Where(m => Goals.When(m).Date < week && Goals.When(m).Date >= week.AddDays(-28)).ToList();
        if (history.Count == 0)
        {
            history = matches.Where(m => Goals.When(m).Date < week).ToList();
        }
        var weeks = Math.Max(1, history.Select(m => Goals.WeekStart(Goals.When(m).Date)).Distinct().Count());
        var favorite = matches.SelectMany(m => m.Chests).Where(c => c.Sprite != null)
            .GroupBy(c => Sprites.Parse(c.Sprite!).Kind).OrderByDescending(g => g.Count()).Select(g => g.Key).FirstOrDefault();

        // Target: the weekly average of the 4 weeks before plus 20 %, at least the minimum.
        int Target(string id, int min) => Math.Max(min, (int)Math.Ceiling(Metric(id, history, favorite) / (double)weeks * 1.2));
        var candidates = new List<(string Id, string Icon, int Target, Func<int, string> Title, bool Ok)>
        {
            ("buried", "anchor", Target("buried", 3), n => L.T($"Ouvre {n} coffres enterrés", $"Open {n} buried chests", $"Abre {n} cofres enterrados", $"Abra {n} baús enterrados"), true),
            ("storm", "storm", Target("storm", 3), n => L.T($"Ouvre {n} coffres dans la tempête", $"Open {n} chests in the storm", $"Abre {n} cofres en la tormenta", $"Abra {n} baús na tempestade"), true),
            ("destroyed", "hammer", Target("destroyed", 10), n => L.T($"Détruis {n} coffres", $"Destroy {n} chests", $"Destruye {n} cofres", $"Destrua {n} baús"), true),
            ("rare", "gem", Target("rare", 3), n => L.T($"Ouvre {n} coffres rares", $"Open {n} rare chests", $"Abre {n} cofres raros", $"Abra {n} baús raros"), Metric("rare", history, null) > 0),
            ("spirit", "spirit", Target("spirit", 2), n => L.T($"Ouvre {n} coffres d'esprit", $"Open {n} sprite chests", $"Abre {n} cofres de espíritu", $"Abra {n} baús de Elemental"), Metric("spirit", history, null) > 0),
            ("treasure", "star", Target("treasure", 1), n => L.T($"Trouve {n} trésors", $"Find {n} treasures", $"Encuentra {n} tesoros", $"Encontre {n} tesouros"), Metric("treasure", history, null) > 0),
            ("best", "bolt", Math.Max(8, (int)Math.Ceiling((history.Count > 0 ? history.Average(m => m.ChestsOpened) : 6) * 1.5)),
                n => L.T($"Ouvre {n} coffres en une partie", $"Open {n} chests in one match", $"Abre {n} cofres en una partida", $"Abra {n} baús numa partida"), true),
        };
        if (favorite != null)
        {
            var name = Sprites.KindName(favorite);
            candidates.Add(("sprite", "spirit", Target("sprite", 10), n => L.T($"Ouvre {n} coffres avec {name}", $"Open {n} chests with {name}", $"Abre {n} cofres con {name}", $"Abra {n} baús com {name}"), true));
        }

        // Eliminations challenges, for players whose matches tell them (since version 1.17).
        var killHistory = history.Where(m => m.Events != null).ToList();
        var killWeeks = Math.Max(1, killHistory.Select(m => Goals.WeekStart(Goals.When(m).Date)).Distinct().Count());
        var favoriteKill = Elims(matches).Where(e => e.Sprite != null).GroupBy(e => Sprites.Parse(e.Sprite!).Kind).OrderByDescending(g => g.Count()).Select(g => g.Key).FirstOrDefault();
        int KillTarget(string id, int min) => Math.Max(min, (int)Math.Ceiling(Metric(id, killHistory, favoriteKill) / (double)killWeeks * 1.2));
        var kills = new List<(string Id, string Icon, int Target, Func<int, string> Title, bool Ok)>();
        if (killHistory.Count > 0)
        {
            kills.Add(("kills", "crosshair", KillTarget("kills", 5), n => L.T($"Fais {n} éliminations", $"Get {n} eliminations", $"Consigue {n} eliminaciones", $"Faça {n} abates"), true));
            kills.Add(("bestkills", "trophy", Math.Max(3, (int)Math.Ceiling(killHistory.Average(m => Kills.Of(m) ?? 0) * 1.5)),
                n => L.T($"Fais {n} éliminations en une partie", $"Get {n} eliminations in one match", $"Consigue {n} eliminaciones en una partida", $"Faça {n} abates numa partida"), true));
            kills.Add(("longkill", "target", KillTarget("longkill", 1), n => L.T($"Fais {n} éliminations à plus de 50 m", $"Get {n} eliminations from over 50 m", $"Consigue {n} eliminaciones a más de 50 m", $"Faça {n} abates a mais de 50 m"), true));
            kills.Add(("earlykill", "flame", KillTarget("earlykill", 2), n => L.T($"Fais {n} éliminations avant ton premier coffre", $"Get {n} eliminations before your first chest", $"Consigue {n} eliminaciones antes de tu primer cofre", $"Faça {n} abates antes do seu primeiro baú"), true));
            kills.Add(("vehiclekill", "car", 1, n => L.T($"Fais {n} élimination depuis un véhicule", $"Get {n} elimination from a vehicle", $"Consigue {n} eliminación desde un vehículo", $"Faça {n} abate de dentro de um veículo"), Metric("vehiclekill", killHistory, null) > 0));
            kills.Add(("squadall", "team", 1, n => L.T($"Gagne {n} partie où toute l'équipe élimine quelqu'un", $"Play {n} match where the whole squad gets an elimination", $"Juega {n} partida en la que todo el equipo elimine a alguien", $"Jogue {n} partida em que o squad todo faz abate"), killHistory.Any(m => m.TeamChests.Any(t => !t.IsBot && t.Kills != null))));
            if (favoriteKill != null)
            {
                var kname = Sprites.KindName(favoriteKill);
                kills.Add(("killsprite", "spirit", KillTarget("killsprite", 3), n => L.T($"Fais {n} éliminations avec {kname}", $"Get {n} eliminations with {kname}", $"Consigue {n} eliminaciones con {kname}", $"Faça {n} abates com {kname}"), true));
            }
        }

        // Three of them, the same all week: shuffled with the week's date as the seed. With eliminations: two chest
        // missions and one eliminations challenge.
        var rng = new Random(week.Year * 1000 + week.DayOfYear);
        var chestPick = candidates.Where(c => c.Ok).OrderBy(_ => rng.Next()).Take(kills.Any(k => k.Ok) ? 2 : 3);
        var killPick = kills.Where(k => k.Ok).OrderBy(_ => rng.Next()).Take(1);
        string? Image(string id) => id == "sprite" && favorite != null ? Sprites.Image(favorite, "A") : id == "killsprite" && favoriteKill != null ? Sprites.Image(favoriteKill, "A") : null;
        return chestPick.Concat(killPick)
            .Select(c => new Mission(c.Id, c.Icon, c.Title(c.Target), Math.Min(Metric(c.Id, thisWeek, c.Id == "killsprite" ? favoriteKill : favorite), int.MaxValue), c.Target, Image(c.Id)))
            .ToList();
    }
}
