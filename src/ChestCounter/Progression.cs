namespace ChestCounter;

/// <summary>Daily / weekly chest goals (Settings), shown on the overlay, the home tab and in Discord.</summary>
public static class Goals
{
    /// <summary>Chests to open today (0 = no goal). Counted matches only: the chests added by hand have no date.</summary>
    public static int Daily { get; set; }

    /// <summary>Chests to open this week, from Monday (0 = no goal).</summary>
    public static int Weekly { get; set; }

    /// <summary>Goals set by the counter from the player's recent days and weeks (Settings), instead of fixed numbers.</summary>
    public static bool Auto { get; set; }

    /// <summary>
    /// Suggested daily goal: the average of the last 14 days played (today left out) plus 10 %, rounded up to 5, at
    /// least 10; 0 without history.
    /// </summary>
    public static int SuggestedDaily(IReadOnlyList<MatchRecord> matches)
    {
        var today = Today;
        var days = matches.Where(m => When(m).Date < today && When(m).Date >= today.AddDays(-14))
            .GroupBy(m => When(m).Date).Select(g => g.Sum(m => m.ChestsOpened)).ToList();
        return days.Count == 0 ? 0 : Math.Max(10, (int)Math.Ceiling(days.Average() * 1.1 / 5) * 5);
    }

    /// <summary>Suggested weekly goal: the average of the last 4 weeks played (this one left out) plus 10 %, rounded up to 10, at least 30.</summary>
    public static int SuggestedWeekly(IReadOnlyList<MatchRecord> matches)
    {
        var week = WeekStart(Today);
        var weeks = matches.Where(m => When(m).Date < week && When(m).Date >= week.AddDays(-28))
            .GroupBy(m => WeekStart(When(m).Date)).Select(g => g.Sum(m => m.ChestsOpened)).ToList();
        return weeks.Count == 0 ? 0 : Math.Max(30, (int)Math.Ceiling(weeks.Average() * 1.1 / 10) * 10);
    }

    /// <summary>The goals in force: the suggested ones when automatic (the fixed ones while there is no history).</summary>
    public static (int Daily, int Weekly) Targets(IReadOnlyList<MatchRecord> matches)
    {
        if (!Auto) return (Daily, Weekly);
        var d = SuggestedDaily(matches);
        var w = SuggestedWeekly(matches);
        return (d > 0 ? d : Daily, w > 0 ? w : Weekly);
    }

    /// <param name="ShortLabel">The label of the overlay's goal bars when it is not "Day" / "Week" (eliminations goals).</param>
    public sealed record Progress(string Label, int Value, int Target, string? ShortLabel = null)
    {
        public bool Done => Value >= Target;
        public string Text => $"{L.N(Value)}/{L.N(Target)}{(Done ? " ✓" : "")}";
        public int Percent => Target <= 0 ? 0 : Math.Min(100, (int)Math.Round(100.0 * Value / Target));
        /// <summary>"Day" / "Week": the label of the overlay's goal bars.</summary>
        public string Short => ShortLabel ?? (Label == DailyLabel ? L.T("Jour", "Day", "Día", "Dia") : L.T("Semaine", "Week", "Semana", "Semana"));
        /// <summary>"44/30", without the check mark (the overlay's bars show a goal reached in green).</summary>
        public string Numbers => $"{L.N(Value)}/{L.N(Target)}";
    }

    public static DateTime Today => L.Shown(DateTime.UtcNow).Date;
    public static DateTime WeekStart(DateTime day) => day.AddDays(-(((int)day.DayOfWeek + 6) % 7));
    public static DateTime When(MatchRecord m) => L.Shown(m.MatchStartUtc ?? m.AnalyzedAtUtc);

    public static int ChestsToday(IEnumerable<MatchRecord> matches) => matches.Where(m => When(m).Date == Today).Sum(m => m.ChestsOpened);

    public static int ChestsThisWeek(IEnumerable<MatchRecord> matches)
    {
        var from = WeekStart(Today);
        return matches.Where(m => When(m).Date >= from).Sum(m => m.ChestsOpened);
    }

    public static string DailyLabel => L.T("Objectif du jour", "Daily goal", "Meta del día", "Meta do dia");
    public static string WeeklyLabel => L.T("Objectif de la semaine", "Weekly goal", "Meta de la semana", "Meta da semana");

    /// <param name="liveChests">Chests of the match in progress (already in today's figures on the overlay).</param>
    public static List<Progress> Of(IReadOnlyList<MatchRecord> matches, int liveChests = 0)
    {
        var list = new List<Progress>();
        var (daily, weekly) = Targets(matches);
        if (daily > 0)
        {
            list.Add(new Progress(DailyLabel, ChestsToday(matches) + liveChests, daily));
        }
        if (weekly > 0)
        {
            list.Add(new Progress(WeeklyLabel, ChestsThisWeek(matches) + liveChests, weekly));
        }
        return list;
    }
}

/// <summary>Figures the achievements are checked against.</summary>
public sealed class ProgressStats
{
    public int Total, Matches, BestMatch, BestDay, MostMatchesDay, BestStreak, Wins, LootedWins, Treasures, Golden, Rare, Destroyed, Fastest, Storm;
    /// <summary>Fortnite Infinite: matches won or played as an Infinite, the longest run, the Infinites eliminated.</summary>
    public int Infinite, BestRun, InfiniteKills;

    public static ProgressStats From(IReadOnlyList<MatchRecord> matches, int manual)
    {
        var s = new ProgressStats
        {
            Total = Math.Max(0, matches.Sum(m => m.ChestsOpened) + manual),
            Matches = matches.Count,
            BestMatch = matches.Count > 0 ? matches.Max(m => m.ChestsOpened) : 0,
            Wins = matches.Count(m => m.Placement == 1),
            LootedWins = matches.Count(m => m.Placement == 1 && m.ChestsOpened >= 10),
            Treasures = matches.Sum(m => m.TreasureFinds.Count),
            Golden = matches.Sum(m => m.TreasureFinds.Count(f => f.FromGoldenChest)),
            Rare = matches.Sum(m => m.Chests.Count(c => ChestKinds.Canonical(c.Kind) == ChestKinds.Rare)),
            Destroyed = matches.Sum(m => m.Chests.Count(c => c.Destroyed)),
            Fastest = matches.Count > 0 ? matches.Max(m => MostInWindow(m, 60)) : 0,
            Storm = matches.Sum(m => m.Chests.Count(c => c.InStorm == true)),
            Infinite = matches.Count(m => m.Infinite == true || (m.Infinite != null && m.Placement == 1)),
            BestRun = ChestCounter.Infinite.Best(matches),
            InfiniteKills = ChestCounter.Infinite.Eliminated(matches),
        };
        var byDay = matches.GroupBy(m => Goals.When(m).Date).ToList();
        s.BestDay = byDay.Count > 0 ? byDay.Max(g => g.Sum(m => m.ChestsOpened)) : 0;
        s.MostMatchesDay = byDay.Count > 0 ? byDay.Max(g => g.Count()) : 0;
        s.BestStreak = Streaks(matches).Best;
        return s;
    }

    /// <summary>Most chests opened within any window of that many seconds of one match.</summary>
    public static int MostInWindow(MatchRecord m, float seconds)
    {
        var t = m.Chests.Select(c => c.TimeSeconds).OrderBy(x => x).ToList();
        int best = 0, start = 0;
        for (var end = 0; end < t.Count; end++)
        {
            while (t[end] - t[start] > seconds)
            {
                start++;
            }
            best = Math.Max(best, end - start + 1);
        }
        return best;
    }

    /// <summary>Days in a row with a counted match: the current run (today, or up to yesterday) and the longest.</summary>
    public static (int Current, int Best) Streaks(IEnumerable<MatchRecord> matches)
    {
        var days = matches.Select(m => Goals.When(m).Date).ToHashSet();
        var today = Goals.Today;
        var current = 0;
        for (var d = days.Contains(today) ? today : today.AddDays(-1); days.Contains(d); d = d.AddDays(-1))
        {
            current++;
        }
        int best = 0, run = 0;
        DateTime? previous = null;
        foreach (var d in days.OrderBy(x => x))
        {
            run = previous == d.AddDays(-1) ? run + 1 : 1;
            best = Math.Max(best, run);
            previous = d;
        }
        return (current, best);
    }
}

/// <param name="Icon">Name of its icon (<see cref="Icons"/>).</param>
public sealed record Achievement(string Id, string Icon, string Fr, string En, string Es, string Pt,
    string DescFr, string DescEn, string DescEs, string DescPt, Func<ProgressStats, int> Value, int Target)
{
    public string Name => L.T(Fr, En, Es, Pt);
    public string Description => L.T(DescFr, DescEn, DescEs, DescPt);
    public bool Unlocked(ProgressStats s) => Value(s) >= Target;
}

/// <summary>
/// Achievements, computed from the counted matches (nothing is saved): an achievement is announced when the matches
/// just counted unlock it, by comparing the figures before and after them.
/// </summary>
public static class Achievements
{
    public static readonly Achievement[] All =
    {
        new("first", "key", "Premier coffre", "First chest", "Primer cofre", "Primeiro baú",
            "Ouvre ton premier coffre.", "Open your first chest.", "Abre tu primer cofre.", "Abra seu primeiro baú.", s => s.Total, 1),
        new("c100", "chest", "Chasseur de coffres", "Chest hunter", "Cazador de cofres", "Caçador de baús",
            "100 coffres au total.", "100 chests in total.", "100 cofres en total.", "100 baús no total.", s => s.Total, 100),
        new("c1000", "coins", "Mille coffres", "A thousand chests", "Mil cofres", "Mil baús",
            "1 000 coffres au total.", "1,000 chests in total.", "1000 cofres en total.", "1.000 baús no total.", s => s.Total, 1000),
        new("c5000", "crown", "Légende des coffres", "Chest legend", "Leyenda de los cofres", "Lenda dos baús",
            "5 000 coffres au total.", "5,000 chests in total.", "5000 cofres en total.", "5.000 baús no total.", s => s.Total, 5000),
        new("c10000", "flag", "Roi des pirates", "Pirate king", "Rey de los piratas", "Rei dos piratas",
            "10 000 coffres au total.", "10,000 chests in total.", "10 000 cofres en total.", "10.000 baús no total.", s => s.Total, 10000),
        new("m10", "bolt", "Pilleur", "Looter", "Saqueador", "Saqueador",
            "10 coffres en une partie.", "10 chests in one match.", "10 cofres en una partida.", "10 baús numa partida.", s => s.BestMatch, 10),
        new("m15", "flame", "Pilleur vorace", "Greedy looter", "Saqueador voraz", "Saqueador voraz",
            "15 coffres en une partie.", "15 chests in one match.", "15 cofres en una partida.", "15 baús numa partida.", s => s.BestMatch, 15),
        new("m20", "burst", "Rien ne reste fermé", "Nothing stays closed", "Nada se queda cerrado", "Nada fica fechado",
            "20 coffres en une partie.", "20 chests in one match.", "20 cofres en una partida.", "20 baús numa partida.", s => s.BestMatch, 20),
        new("fast", "stopwatch", "Main rapide", "Quick hands", "Manos rápidas", "Mão rápida",
            "3 coffres en moins d'une minute.", "3 chests within one minute.", "3 cofres en menos de un minuto.", "3 baús em menos de um minuto.", s => s.Fastest, 3),
        new("day50", "calendar", "Journée productive", "Productive day", "Día productivo", "Dia produtivo",
            "50 coffres dans la même journée.", "50 chests in one day.", "50 cofres en un mismo día.", "50 baús no mesmo dia.", s => s.BestDay, 50),
        new("marathon", "route", "Marathon", "Marathon", "Maratón", "Maratona",
            "10 parties dans la même journée.", "10 matches in one day.", "10 partidas en un mismo día.", "10 partidas no mesmo dia.", s => s.MostMatchesDay, 10),
        new("streak3", "repeat", "Régulier", "Regular", "Constante", "Constância",
            "Joue 3 jours de suite.", "Play 3 days in a row.", "Juega 3 días seguidos.", "Jogue 3 dias seguidos.", s => s.BestStreak, 3),
        new("streak7", "calendar-check", "Semaine parfaite", "Perfect week", "Semana perfecta", "Semana perfeita",
            "Joue 7 jours de suite.", "Play 7 days in a row.", "Juega 7 días seguidos.", "Jogue 7 dias seguidos.", s => s.BestStreak, 7),
        new("streak14", "anchor", "Accro", "Hooked", "Enganchado", "Viciado",
            "Joue 14 jours de suite.", "Play 14 days in a row.", "Juega 14 días seguidos.", "Jogue 14 dias seguidos.", s => s.BestStreak, 14),
        new("win", "trophy", "Top 1", "Victory Royale", "Victoria magistral", "Vitória Royale",
            "Gagne une partie.", "Win a match.", "Gana una partida.", "Vença uma partida.", s => s.Wins, 1),
        new("lootwin", "target", "Top 1 bien équipé", "Well-looted win", "Victoria bien saqueada", "Vitória com saque",
            "Gagne une partie avec 10 coffres ou plus.", "Win a match with 10 or more chests.", "Gana una partida con 10 cofres o más.", "Vença uma partida com 10 baús ou mais.", s => s.LootedWins, 1),
        new("treasure", "star", "Premier trésor", "First treasure", "Primer tesoro", "Primeiro tesouro",
            "Trouve un trésor dans un de tes coffres.", "Find a treasure in one of your chests.", "Encuentra un tesoro en uno de tus cofres.", "Encontre um tesouro num dos seus baús.", s => s.Treasures, 1),
        new("golden", "sparkle", "Coffre doré", "Golden chest", "Cofre dorado", "Baú dourado",
            "Obtiens un trésor d'un coffre doré.", "Get a treasure from a golden chest.", "Consigue un tesoro de un cofre dorado.", "Ganhe um tesouro de um baú dourado.", s => s.Golden, 1),
        new("rare50", "gem", "Collectionneur de rares", "Rare collector", "Coleccionista de raros", "Colecionador de raros",
            "50 coffres rares.", "50 rare chests.", "50 cofres raros.", "50 baús raros.", s => s.Rare, 50),
        new("destroy25", "hammer", "Démolisseur", "Wrecker", "Demoledor", "Destruidor",
            "Casse 25 coffres au lieu de les ouvrir.", "Break 25 chests instead of opening them.", "Rompe 25 cofres en lugar de abrirlos.", "Quebre 25 baús em vez de abrir.", s => s.Destroyed, 25),
        new("storm10", "storm", "Chasseur dans la tempête", "Storm hunter", "Cazador en la tormenta", "Caçador na tempestade",
            "Ouvre 10 coffres dans la tempête.", "Open 10 chests in the storm.", "Abre 10 cofres en la tormenta.", "Abra 10 baús dentro da tempestade.", s => s.Storm, 10),
        new("veteran", "controller", "Vétéran", "Veteran", "Veterano", "Veterano",
            "100 parties comptées.", "100 counted matches.", "100 partidas contadas.", "100 partidas contadas.", s => s.Matches, 100),
        // Fortnite Infinite: becoming one, runs of wins in a row, Infinites eliminated (the game's track goes up to 100).
        new("infinite", "infinity", "Devenu Infini", "Gone Infinite", "Volverse Infinito", "Virou Infinito",
            "Gagne une partie et deviens Infini.", "Win a match and become an Infinite.", "Gana una partida y vuélvete Infinito.", "Vença uma partida e vire Infinito.", s => s.Infinite, 1),
        new("run3", "repeat", "En série", "On a run", "En racha", "Em sequência",
            "Gagne 3 parties d'affilée.", "Win 3 matches in a row.", "Gana 3 partidas seguidas.", "Vença 3 partidas seguidas.", s => s.BestRun, 3),
        new("run5", "flame", "Inarrêtable", "Unstoppable", "Imparable", "Imparável",
            "Gagne 5 parties d'affilée.", "Win 5 matches in a row.", "Gana 5 partidas seguidas.", "Vença 5 partidas seguidas.", s => s.BestRun, 5),
        new("run10", "crown", "Infini pour de vrai", "Truly Infinite", "Infinito de verdad", "Infinito de verdade",
            "Gagne 10 parties d'affilée.", "Win 10 matches in a row.", "Gana 10 partidas seguidas.", "Vença 10 partidas seguidas.", s => s.BestRun, 10),
        new("inf10", "crosshair", "Chasseur d'Infinis", "Infinite hunter", "Cazador de Infinitos", "Caçador de Infinitos",
            "Élimine 10 Infinis.", "Eliminate 10 Infinites.", "Elimina a 10 Infinitos.", "Elimine 10 Infinitos.", s => s.InfiniteKills, 10),
        new("inf50", "target", "Fléau des Infinis", "Bane of Infinites", "Azote de los Infinitos", "Pesadelo dos Infinitos",
            "Élimine 50 Infinis.", "Eliminate 50 Infinites.", "Elimina a 50 Infinitos.", "Elimine 50 Infinitos.", s => s.InfiniteKills, 50),
        new("inf100", "trophy", "La fin de l'Infini", "End of the Infinite", "El fin del Infinito", "O fim do Infinito",
            "Élimine 100 Infinis.", "Eliminate 100 Infinites.", "Elimina a 100 Infinitos.", "Elimine 100 Infinitos.", s => s.InfiniteKills, 100),
    };

    public static List<Achievement> Unlocked(ProgressStats s) => All.Where(a => a.Unlocked(s)).ToList();
}
