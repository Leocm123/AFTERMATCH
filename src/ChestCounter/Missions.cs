namespace ChestCounter;

/// <summary>A mission drawn for a period ("w:2026-11-30" = that week, "d:2026-12-03" = that day): kept in data.json,
/// so that it never changes until the period is over, whatever the matches that come in.</summary>
public sealed class MissionPlan
{
    public string Period { get; set; } = "";
    public string Id { get; set; } = "";
    public int Target { get; set; }
    /// <summary>The sprite of the "with your sprite" missions (kind, "WhiteTiger").</summary>
    public string? Sprite { get; set; }
}

/// <summary>
/// Missions: three a week (from Monday) and two a day, drawn from what the player usually does (buried chests, storm,
/// destroyed, rare, sprite chests, treasures, eliminations...), each target a little above their average of the
/// periods before. Once drawn, a period's missions are kept (<see cref="MissionPlan"/>): they do not change during the
/// period, done or not. With eliminations in the history, the eliminations challenges come first (two a week, one a day).
/// </summary>
public static class Missions
{
    public sealed record Mission(string Id, string Icon, string Title, int Value, int Target, string? Image = null)
    {
        public bool Done => Value >= Target;
        public int Percent => Target <= 0 ? 0 : Math.Min(100, (int)Math.Round(100.0 * Value / Target));
    }

    /// <summary>A period's missions were drawn and must be saved (data.json).</summary>
    public static volatile bool Dirty;

    private static IEnumerable<MatchEvent> Elims(IEnumerable<MatchRecord> matches) => matches.SelectMany(m => (m.Events ?? []).Where(e => e.Kind == "elim"));

    private static int Metric(string id, IEnumerable<MatchRecord> matches, string? sprite) => id switch
    {
        "buried" => matches.Sum(m => m.Chests.Count(c => ChestKinds.Canonical(c.Kind) == ChestKinds.Buried)),
        "storm" => matches.Sum(m => m.Chests.Count(c => c.InStorm == true)),
        "destroyed" => matches.Sum(m => m.Chests.Count(c => c.Destroyed)),
        "rare" => matches.Sum(m => m.Chests.Count(c => ChestKinds.Canonical(c.Kind) == ChestKinds.Rare)),
        "spirit" => matches.Sum(m => m.Chests.Count(c => ChestKinds.Canonical(c.Kind) == ChestKinds.Extraction)),
        "treasure" => matches.Sum(m => m.TreasureFinds.Count),
        "chests" => matches.Sum(m => m.ChestsOpened),
        "sprite" => matches.Sum(m => m.Chests.Count(c => c.Sprite != null && Sprites.Parse(c.Sprite).Kind == sprite)),
        "best" => matches.Select(m => m.ChestsOpened).DefaultIfEmpty(0).Max(),
        "kills" => Kills.Total(matches),
        "bestkills" => matches.Select(m => Kills.Of(m) ?? 0).DefaultIfEmpty(0).Max(),
        "killsprite" => Elims(matches).Count(e => e.Sprite != null && Sprites.Parse(e.Sprite).Kind == sprite),
        "longkill" => Elims(matches).Count(e => e.Dist >= 50),
        "vehiclekill" => Elims(matches).Count(e => e.Vehicle != null),
        "earlykill" => matches.Sum(m => (m.Events ?? []).Count(e => e.Kind == "elim" && (m.Chests.Count == 0 || e.T < m.Chests.Min(c => c.TimeSeconds)))),
        "squadall" => matches.Count(m => (Kills.Of(m) ?? 0) > 0 && m.TeamChests.Any(t => !t.IsBot && t.Kills != null) && m.TeamChests.Where(t => !t.IsBot).All(t => t.Kills > 0)),
        // Fortnite Infinite: a Victory Royale, an Infinite eliminated, eliminations while an Infinite.
        "win" => matches.Count(m => m.Placement == 1),
        "infkill" => Elims(matches).Count(e => e.Infinite == true),
        "killsinf" => Kills.Total(matches.Where(m => m.Infinite == true)),
        _ => 0,
    };

    private static readonly HashSet<string> KillIds = new() { "kills", "bestkills", "killsprite", "longkill", "vehiclekill", "earlykill", "squadall", "infkill", "killsinf" };

    private static string Icon(string id) => id switch
    {
        "buried" => "anchor", "storm" => "storm", "destroyed" => "hammer", "rare" => "gem", "spirit" or "sprite" or "killsprite" => "spirit",
        "treasure" => "star", "chests" => "chest", "best" => "bolt", "kills" => "crosshair", "bestkills" => "trophy", "longkill" => "target",
        "vehiclekill" => "car", "earlykill" => "flame", "squadall" => "team", "win" => "crown", "infkill" or "killsinf" => "infinity", _ => "flag",
    };

    private static string Title(string id, int n, string? sprite)
    {
        var s = sprite != null ? Sprites.KindName(sprite) : "";
        return id switch
        {
            "buried" => L.T($"Ouvre {n} coffres enterrés", $"Open {n} buried chests", $"Abre {n} cofres enterrados", $"Abra {n} baús enterrados"),
            "storm" => L.T($"Ouvre {n} coffres dans la tempête", $"Open {n} chests in the storm", $"Abre {n} cofres en la tormenta", $"Abra {n} baús na tempestade"),
            "destroyed" => L.T($"Détruis {n} coffres", $"Destroy {n} chests", $"Destruye {n} cofres", $"Destrua {n} baús"),
            "rare" => L.T($"Ouvre {n} coffres rares", $"Open {n} rare chests", $"Abre {n} cofres raros", $"Abra {n} baús raros"),
            "spirit" => L.T($"Ouvre {n} coffres d'esprit", $"Open {n} sprite chests", $"Abre {n} cofres de espíritu", $"Abra {n} baús de Elemental"),
            "treasure" => L.T($"Trouve {n} trésors", $"Find {n} treasures", $"Encuentra {n} tesoros", $"Encontre {n} tesouros"),
            "chests" => L.T($"Ouvre {n} coffres", $"Open {n} chests", $"Abre {n} cofres", $"Abra {n} baús"),
            "best" => L.T($"Ouvre {n} coffres en une partie", $"Open {n} chests in one match", $"Abre {n} cofres en una partida", $"Abra {n} baús numa partida"),
            "sprite" => L.T($"Ouvre {n} coffres avec {s}", $"Open {n} chests with {s}", $"Abre {n} cofres con {s}", $"Abra {n} baús com {s}"),
            "kills" => L.T($"Fais {n} éliminations", $"Get {n} eliminations", $"Consigue {n} eliminaciones", $"Faça {n} abates"),
            "bestkills" => L.T($"Fais {n} éliminations en une partie", $"Get {n} eliminations in one match", $"Consigue {n} eliminaciones en una partida", $"Faça {n} abates numa partida"),
            "longkill" => L.T($"Fais {n} éliminations à plus de 50 m", $"Get {n} eliminations from over 50 m", $"Consigue {n} eliminaciones a más de 50 m", $"Faça {n} abates a mais de 50 m"),
            "earlykill" => L.T($"Fais {n} éliminations avant ton premier coffre", $"Get {n} eliminations before your first chest", $"Consigue {n} eliminaciones antes de tu primer cofre", $"Faça {n} abates antes do seu primeiro baú"),
            "vehiclekill" => L.T($"Fais {n} élimination depuis un véhicule", $"Get {n} elimination from a vehicle", $"Consigue {n} eliminación desde un vehículo", $"Faça {n} abate de dentro de um veículo"),
            "squadall" => L.T($"Joue {n} partie où toute l'équipe élimine quelqu'un", $"Play {n} match where the whole squad gets an elimination", $"Juega {n} partida en la que todo el equipo elimine a alguien", $"Jogue {n} partida em que o squad todo faz abate"),
            "killsprite" => L.T($"Fais {n} éliminations avec {s}", $"Get {n} eliminations with {s}", $"Consigue {n} eliminaciones con {s}", $"Faça {n} abates com {s}"),
            "win" => n == 1 ? L.T("Gagne une partie", "Win a match", "Gana una partida", "Vença uma partida")
                : L.T($"Gagne {n} parties", $"Win {n} matches", $"Gana {n} partidas", $"Vença {n} partidas"),
            "infkill" => n == 1 ? L.T("Élimine un Infini", "Eliminate an Infinite", "Elimina a un Infinito", "Elimine um Infinito")
                : L.T($"Élimine {n} Infinis", $"Eliminate {n} Infinites", $"Elimina a {n} Infinitos", $"Elimine {n} Infinitos"),
            "killsinf" => L.T($"Fais {n} éliminations en Infini", $"Get {n} eliminations as an Infinite", $"Consigue {n} eliminaciones como Infinito", $"Faça {n} abates como Infinito"),
            _ => id,
        };
    }

    private static string WeekKey(DateTime week) => "w:" + week.ToString("yyyy-MM-dd");
    private static string DayKey(DateTime day) => "d:" + day.ToString("yyyy-MM-dd");

    /// <summary>This week's missions (drawn and kept the first time they are asked for).</summary>
    public static List<Mission> Weekly(TrackerData view) => Weekly(view, view.Matches);

    /// <summary>Today's missions (drawn and kept the first time they are asked for).</summary>
    public static List<Mission> Daily(TrackerData view) => Daily(view, view.Matches);

    /// <summary>This week's missions, with their progress over <paramref name="matches"/> (a subset, to compare before / after a match).</summary>
    public static List<Mission> Weekly(TrackerData view, IReadOnlyList<MatchRecord> matches)
    {
        var week = Goals.WeekStart(Goals.Today);
        var plans = Plans(view, WeekKey(week), () => Draw(view.Matches, week, daily: false));
        return Progress(plans, matches.Where(m => Goals.When(m).Date >= week));
    }

    public static List<Mission> Daily(TrackerData view, IReadOnlyList<MatchRecord> matches)
    {
        var today = Goals.Today;
        var plans = Plans(view, DayKey(today), () => Draw(view.Matches, today, daily: true));
        return Progress(plans, matches.Where(m => Goals.When(m).Date == today));
    }

    /// <summary>Both, for the activity log ("mission complete").</summary>
    public static List<Mission> All(TrackerData view, IReadOnlyList<MatchRecord> matches) =>
        Weekly(view, matches).Select(m => m with { Id = "w:" + m.Id }).Concat(Daily(view, matches).Select(m => m with { Id = "d:" + m.Id })).ToList();

    private static List<Mission> Progress(List<MissionPlan> plans, IEnumerable<MatchRecord> matches)
    {
        var list = matches.ToList();
        return plans.Select(p => new Mission(p.Id, Icon(p.Id), Title(p.Id, p.Target, p.Sprite), Metric(p.Id, list, p.Sprite), p.Target,
            p.Sprite != null ? Sprites.Image(p.Sprite, "A") : null)).ToList();
    }

    /// <summary>The period's missions of the profile shown: the kept ones, else drawn now and kept (old periods dropped).</summary>
    private static List<MissionPlan> Plans(TrackerData view, string period, Func<List<MissionPlan>> draw)
    {
        lock (view.MissionPlans)
        {
            var key = view.ProfileKey ?? "";
            if (!view.MissionPlans.TryGetValue(key, out var all))
            {
                view.MissionPlans[key] = all = new List<MissionPlan>();
            }
            var mine = all.Where(p => p.Period == period).ToList();
            if (mine.Count > 0)
            {
                return mine;
            }
            mine = draw();
            foreach (var p in mine) p.Period = period;
            // Only this week's and today's are kept: older periods go.
            var current = new[] { WeekKey(Goals.WeekStart(Goals.Today)), DayKey(Goals.Today) };
            all.RemoveAll(p => !current.Contains(p.Period));
            all.AddRange(mine);
            Dirty = true;
            return mine;
        }
    }

    /// <summary>
    /// Draws a period's missions from the periods before (the 4 weeks, or the 14 days): weekly three (two eliminations
    /// challenges + one chests when the player has eliminations), daily two (one + one). Targets: the average per period
    /// played plus 20 %, at least a minimum. The chests targets only come from the current season (a new season changes
    /// the loot: the minimums until it has matches), the eliminations ones too once it has some. The missions tied to a
    /// season (buried, rare, sprite chests, sprites, treasures) are only drawn when the current season has them.
    /// </summary>
    private static List<MissionPlan> Draw(IReadOnlyList<MatchRecord> matches, DateTime start, bool daily)
    {
        var history = daily
            ? matches.Where(m => Goals.When(m).Date < start && Goals.When(m).Date >= start.AddDays(-14)).ToList()
            : matches.Where(m => Goals.When(m).Date < start && Goals.When(m).Date >= start.AddDays(-28)).ToList();
        if (history.Count == 0)
        {
            history = matches.Where(m => Goals.When(m).Date < start).ToList();
        }
        bool ThisSeason(MatchRecord m) => GameModes.SeasonOf(m).Id == GameModes.Current.Id;
        // Eliminations: this season's when it has some (they change less from one season to the next).
        var killHistory = (history.Any(ThisSeason) ? history.Where(ThisSeason) : history).Where(m => m.Events != null).ToList();
        history = history.Where(ThisSeason).ToList();
        // What the current season has (all its matches): the missions that only exist in some seasons.
        var season = matches.Where(ThisSeason).ToList();
        bool Seen(string id) => Metric(id, season, null) > 0;
        DateTime PeriodOf(MatchRecord m) => daily ? Goals.When(m).Date : Goals.WeekStart(Goals.When(m).Date);
        var periods = Math.Max(1, history.Select(PeriodOf).Distinct().Count());
        var killPeriods = Math.Max(1, killHistory.Select(PeriodOf).Distinct().Count());
        var favorite = history.SelectMany(m => m.Chests).Where(c => c.Sprite != null)
            .GroupBy(c => Sprites.Parse(c.Sprite!).Kind).OrderByDescending(g => g.Count()).Select(g => g.Key).FirstOrDefault();
        var favoriteKill = Elims(killHistory.Where(ThisSeason)).Where(e => e.Sprite != null)
            .GroupBy(e => Sprites.Parse(e.Sprite!).Kind).OrderByDescending(g => g.Count()).Select(g => g.Key).FirstOrDefault();

        int Target(string id, int weeklyMin, int dailyMin, string? sprite = null)
        {
            var source = KillIds.Contains(id) ? killHistory : history;
            var per = KillIds.Contains(id) ? killPeriods : periods;
            return Math.Max(daily ? dailyMin : weeklyMin, (int)Math.Ceiling(Metric(id, source, sprite) / (double)per * 1.2));
        }
        var chests = new List<MissionPlan>
        {
            new() { Id = "storm", Target = Target("storm", 3, 1) },
            new() { Id = "destroyed", Target = Target("destroyed", 10, 3) },
            new() { Id = "best", Target = Math.Max(daily ? 6 : 8, (int)Math.Ceiling((history.Count > 0 ? history.Average(m => m.ChestsOpened) : 6) * 1.5)) },
        };
        if (daily)
        {
            chests.Add(new() { Id = "chests", Target = Target("chests", 30, 15) });
        }
        if (Seen("buried")) chests.Add(new() { Id = "buried", Target = Target("buried", 3, 1) });
        if (Seen("rare")) chests.Add(new() { Id = "rare", Target = Target("rare", 3, 1) });
        if (Seen("spirit")) chests.Add(new() { Id = "spirit", Target = Target("spirit", 2, 1) });
        if (!daily && !TreasureCatalog.HuntOver && Seen("treasure")) chests.Add(new() { Id = "treasure", Target = Target("treasure", 1, 1) });
        if (favorite != null) chests.Add(new() { Id = "sprite", Target = Target("sprite", 10, 4, favorite), Sprite = favorite });

        var kills = new List<MissionPlan>();
        if (killHistory.Count > 0)
        {
            kills.Add(new() { Id = "kills", Target = Target("kills", 5, 2) });
            kills.Add(new() { Id = "bestkills", Target = Math.Max(daily ? 2 : 3, (int)Math.Ceiling(killHistory.Average(m => Kills.Of(m) ?? 0) * 1.5)) });
            kills.Add(new() { Id = "longkill", Target = Target("longkill", 1, 1) });
            kills.Add(new() { Id = "earlykill", Target = Target("earlykill", 2, 1) });
            if (Metric("vehiclekill", killHistory, null) > 0) kills.Add(new() { Id = "vehiclekill", Target = 1 });
            if (killHistory.Any(m => m.TeamChests.Any(t => !t.IsBot && t.Kills != null))) kills.Add(new() { Id = "squadall", Target = 1 });
            if (favoriteKill != null) kills.Add(new() { Id = "killsprite", Target = Target("killsprite", 3, 1, favoriteKill), Sprite = favoriteKill });
            // Fortnite Infinite: a win for the week once the season has one; an Infinite to eliminate for the week once
            // Infinites came into the player's matches; eliminations as an Infinite once the player was one.
            if (!daily && Metric("win", season, null) > 0) kills.Add(new() { Id = "win", Target = 1 });
            if (!daily && season.Any(m => m.InfinitesInMatch > 0)) kills.Add(new() { Id = "infkill", Target = 1 });
            if (season.Any(m => m.Infinite == true)) kills.Add(new() { Id = "killsinf", Target = Target("killsinf", 3, 2) });
        }

        // Shuffled with the period's date as the seed (the same draw if it ever had to be made again).
        var rng = new Random(start.Year * 1000 + start.DayOfYear + (daily ? 500_000 : 0));
        // Eliminations first: the week has two of them (one a day), the chests fill the rest.
        var total = daily ? 2 : 3;
        var killCount = Math.Min(kills.Count, daily ? 1 : 2);
        return kills.OrderBy(_ => rng.Next()).Take(killCount).Concat(chests.OrderBy(_ => rng.Next()).Take(total - killCount)).ToList();
    }
}
