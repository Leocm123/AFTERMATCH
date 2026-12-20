namespace ChestCounter;

/// <summary>
/// Fortnite Infinite (season 1, December 2026): winning a match makes the player an Infinite and starts a run (an
/// "Infinite Run"): the next match is one already going, dropped into with the winning loadout. Each win in a row
/// raises the run's level; being eliminated ends it, unless the player's own Infinite Anchor was used (the next match
/// still starts as an Infinite; a teammate's anchor does that too, but only keeps the teammate's run).
/// Eliminating Infinites moves a reward track on (one reward every 10, up to 100).
/// Read from the replays: whether the player was an Infinite from the start (<see cref="MatchRecord.Infinite"/>), the
/// game's season best win streak, the Infinites who invaded the match, the victims who were Infinites.
/// </summary>
public static class Infinite
{
    /// <summary>A run: the matches from the win that started it to the match that ended it.</summary>
    public sealed class Run
    {
        public List<MatchRecord> Matches { get; } = new();
        public int Wins { get; set; }
        /// <summary>
        /// Already an Infinite in its first match: the win that started it is not in the replays, or it came with the
        /// party (a teammate's run). Only kept once the player wins in it.
        /// </summary>
        public bool Partial { get; set; }
        /// <summary>Still going: the last match was won (the next one will be as an Infinite).</summary>
        public bool Active { get; set; }
        /// <summary>Matches lost without losing the run (an Infinite Anchor: the next match still as an Infinite).</summary>
        public int Anchors { get; set; }
        /// <summary>The match the run ended in (null when still going, or when it ended in a match without replay).</summary>
        public MatchRecord? EndedIn { get; set; }
    }

    /// <summary>The runs of these matches, oldest first.</summary>
    public static List<Run> Runs(IEnumerable<MatchRecord> matches)
    {
        var runs = new List<Run>();
        Run? current = null;
        MatchRecord? lostIn = null; // the run's last match was lost: over, unless the next one still starts as an Infinite
        // Reload is another mode: a win there makes nobody an Infinite, and it does not end a run either.
        foreach (var m in matches.Where(m => !GameModes.IsReload(m)).OrderBy(Goals.When))
        {
            var won = m.Placement == 1;
            if (current != null && lostIn != null)
            {
                if (m.Infinite == true && OwnAnchor(lostIn))
                {
                    current.Anchors++;
                }
                else
                {
                    current.EndedIn = lostIn; // as an Infinite all the same: a teammate's anchor (their run, a new one here)
                    current = null;
                }
                lostIn = null;
            }
            else if (current != null && m.Infinite == false)
            {
                current = null; // lost in a match the counter did not see (no replay), or left
            }
            if (current == null && (m.Infinite == true || won))
            {
                current = new Run { Partial = m.Infinite == true };
                runs.Add(current);
            }
            if (current == null)
            {
                continue;
            }
            current.Matches.Add(m);
            if (won)
            {
                current.Wins++;
            }
            else
            {
                lostIn = m;
            }
        }
        if (current != null)
        {
            if (lostIn != null) current.EndedIn = lostIn; else current.Active = true;
        }
        // Already an Infinite at the start and never a win of the player's in it: not a run of theirs. In duos and squads
        // the game drops the whole party in as Infinites when a member is one (a teammate's run); a win of their own
        // missing from the replays reads the same and is unknown anyway. The matches still count "as an Infinite".
        runs.RemoveAll(r => r.Partial && r.Wins == 0);
        return runs;
    }

    /// <summary>
    /// The run lost in this match went on thanks to the player's own Infinite Anchor. A teammate's anchor also drops the
    /// player into the next match as an Infinite, but the player's run is over (as in the game). Matches analyzed before
    /// 2.0.20 do not tell whose anchor it was: in solo it can only be the player's; in a team, a teammate's is taken.
    /// </summary>
    private static bool OwnAnchor(MatchRecord lost) =>
        lost.RunSaver ?? (lost.Playlist?.Contains("Solo", StringComparison.OrdinalIgnoreCase) == true);

    /// <summary>The run going on now (the last match was won), or null.</summary>
    public static Run? ActiveRun(IEnumerable<MatchRecord> matches) => Runs(matches).LastOrDefault(r => r.Active);

    /// <summary>The level of the run going on now (wins in a row), 0 when none.</summary>
    public static int Level(IEnumerable<MatchRecord> matches) => ActiveRun(matches)?.Wins ?? 0;

    /// <summary>The season's best win streak: the game's figure (read from the replays) or the counter's longest run.</summary>
    public static int Best(IEnumerable<MatchRecord> matches)
    {
        var list = matches.ToList();
        return Math.Max(list.Select(m => m.GameBestStreak ?? 0).DefaultIfEmpty(0).Max(), Runs(list).Select(r => r.Wins).DefaultIfEmpty(0).Max());
    }

    /// <summary>
    /// The Infinites eliminated in these matches as the game's track counts them: the player's own and the ones they
    /// damaged before somebody else finished them (<see cref="MatchRecord.InfinitesBySquad"/>). Matches analyzed before
    /// 2.0.11 have only the player's own.
    /// </summary>
    public static int Eliminated(IEnumerable<MatchRecord> matches) =>
        matches.Sum(m => m.InfinitesBySquad ?? Own(m));

    /// <summary>The player's own eliminations of Infinites in these matches.</summary>
    public static int EliminatedOwn(IEnumerable<MatchRecord> matches) => matches.Sum(Own);

    private static int Own(MatchRecord m) => m.Events?.Count(e => e.Kind == "elim" && e.Infinite == true) ?? 0;

    public static int EliminatedThisSeason(IEnumerable<MatchRecord> matches) =>
        Eliminated(matches.Where(m => (m.MatchStartUtc ?? m.AnalyzedAtUtc) >= Kills.SeasonStart));

    /// <summary>
    /// The Infinites eliminated this season as the game's track counts them: the figure typed, plus what the counter
    /// counted since. Null when no figure was typed this season.
    /// </summary>
    public static int? GameEliminated(TrackerData d) => d.InfiniteKillsShown is { } s
        ? Math.Max(0, s.Game + EliminatedThisSeason(d.Matches) - s.CountedThen)
        : null;

    /// <summary>The track's figure: the game's when typed, else what the counter counted.</summary>
    public static int TrackShown(TrackerData d) => GameEliminated(d) ?? Eliminated(d.Matches);

    /// <summary>
    /// The "Win as an Infinite" track (pt-BR "Vença como Invasão", v44.10, December 17 2026): 10 steps, one per Infinite
    /// Level, the wins in a row of a run (the win that makes the player an Infinite is the first). A run reaching level N
    /// unlocks the steps up to N; eliminated without the player's own Infinite Anchor, the run starts again from 0. Only
    /// wins after the update count. Until 2.0.21 the counter counted wins one by one (wins as an Infinite, then not the
    /// Showdowns'): the game's figure stayed at 2 across wins at level 1 because the track already stood at 2. Its start:
    /// the update's downtime (09:00 UTC, no match was played from then until the servers came back with it).
    /// </summary>
    public static readonly DateTime WinTrackStart = new(2026, 12, 17, 9, 0, 0, DateTimeKind.Utc);

    public const int WinTrackSteps = 10;

    /// <summary>
    /// The highest Infinite Level reached by a win in these matches since the update (a run's wins before the update not
    /// counted), only from wins after <paramref name="after"/> when given. A run already going in the first match of
    /// the replays starts from the wins seen (the game's figure, typed, covers the rest).
    /// </summary>
    public static int TrackLevel(IEnumerable<MatchRecord> matches, DateTime? after = null)
    {
        var best = 0;
        foreach (var run in Runs(matches.Where(GameModes.Counts)))
        {
            var level = 0;
            foreach (var m in run.Matches.Where(m => m.Placement == 1))
            {
                var when = m.MatchStartUtc ?? m.AnalyzedAtUtc;
                if (when < WinTrackStart) continue;
                level++;
                if (after == null || when > after) best = Math.Max(best, level);
            }
        }
        return best;
    }

    /// <summary>
    /// The track as the game shows it: the step typed, or higher once a run of the matches played since reaches further
    /// (the game's figure holds every match played before). Null when no figure was typed this season.
    /// </summary>
    public static int? GameTrackLevel(TrackerData d) => d.InfiniteWinsShown is { } s
        ? Math.Max(Math.Max(0, s.Game), TrackLevel(d.Matches, s.SetUtc))
        : null;

    /// <summary>
    /// The rewards of the "Win as an Infinite" track, step by step (the Fortnite Wiki's list, as the season's guides
    /// give it): three Infinite Anchors, the Infinite Warden spray, the Glitter emote, the Night Rose Lime wrap and the
    /// Frostbloom and Starbloom styles of the Night Rose set (the "Eliminate Infinites" track's outfit, back bling and
    /// pickaxe).
    /// </summary>
    private static readonly (int At, string Type, string? En, string? Pt)[] WinRewards =
    {
        (1, "anchor", null, null),
        (2, "spray", "Infinite Warden", null),
        (3, "style", "Infinite Starbloom (Broken Demon's Chains)", "Infinite Starbloom (Correntes Demoníacas Quebradas)"),
        (4, "anchor", null, null),
        (5, "style", "Infinite Frostbloom (Rebloomed Night Rose)", "Infinite Frostbloom (Rosa da Noite Renascida)"),
        (6, "wrap", "Night Rose Lime", null),
        (7, "anchor", null, null),
        (8, "emote", "Infinite Glitter", null),
        (9, "style", "Infinite Starbloom (Radiant Thorns)", "Infinite Starbloom (Espinhos Radiantes)"),
        (10, "style", "Infinite Starbloom (Rebloomed Night Rose)", "Infinite Starbloom (Rosa da Noite Renascida)"),
    };

    /// <summary>
    /// An Infinite Showdown (v44.10, December 2026): a match of Infinites only, up to 30 dropping in together. Its replay
    /// is a Battle Royale one like any other; it shows as the player an Infinite with many other Infinites in the match
    /// (29 in the first one seen, at most 8 in the ordinary matches of the season's replays).
    /// </summary>
    public static bool IsShowdown(MatchRecord m) => m.Infinite == true && m.InfinitesInMatch >= 12;

    /// <summary>The matches of these that the replays tell about (analyzed with version 1.26 on, in a season with Infinites).</summary>
    public static bool HasData(IEnumerable<MatchRecord> matches) => matches.Any(m => m.Infinite != null);

    /// <summary>
    /// The rewards of the "Eliminate Infinites" track: every 10 eliminations, up to 100. The cosmetics' names: the
    /// game's, in English and in Portuguese (Fortnite-API: Character_RoseScour and its "Infinite Bloom" style,
    /// Backpack_RoseScour, Pickaxe_RoseScour).
    /// </summary>
    public static readonly (int At, string Type, string? En, string? Pt)[] Rewards =
    {
        (10, "anchor", null, null),
        (20, "loading", null, null),
        (30, "anchor", null, null),
        (40, "outfit", "Rebloomed Night Rose", "Rosa da Noite Renascida"),
        (50, "anchor", null, null),
        (60, "backbling", "Broken Demon's Chains", "Correntes Demoníacas Quebradas"),
        (70, "anchor", null, null),
        (80, "style", "Infinite Bloom", "Desabrochar Infinito"),
        (90, "anchor", null, null),
        (100, "pickaxe", "Radiant Thorns", "Espinhos Radiantes"),
    };

    private static string? RewardName((int At, string Type, string? En, string? Pt) r) => L.Pt ? r.Pt ?? r.En : r.En;

    public static string RewardType(string type) => type switch
    {
        "anchor" => L.T("Ancre de l'Infini", "Infinite Anchor", "Ancla del Infinito", "Âncora do Infinito"),
        "loading" => L.T("Écran de chargement", "Loading Screen", "Pantalla de carga", "Tela de Carregamento"),
        "outfit" => L.T("Tenue", "Outfit", "Traje", "Traje"),
        "backbling" => L.T("Accessoire de dos", "Back Bling", "Mochila", "Acessório para as Costas"),
        "style" => L.T("Style", "Style", "Estilo", "Estilo"),
        "pickaxe" => L.T("Pioche", "Pickaxe", "Pico", "Picareta"),
        "emote" => L.T("Emote", "Emote", "Gesto", "Gesto"),
        "spray" => L.T("Graffiti", "Spray", "Grafiti", "Spray"),
        "wrap" => L.T("Revêtement", "Wrap", "Envoltorio", "Envelopamento"),
        _ => type,
    };

    /// <summary>Everything the Infinite tab shows, for a view (a season).</summary>
    public static object Stats(TrackerData data)
    {
        var all = Profiles.Counted(data).Where(m => !GameModes.IsReload(m)).OrderBy(Goals.When).ToList(); // the Battle Royale's only
        var runs = Runs(all);
        var active = runs.LastOrDefault(r => r.Active);
        var asInfinite = all.Where(m => m.Infinite == true).ToList();
        var computedBest = runs.Select(r => r.Wins).DefaultIfEmpty(0).Max();
        var gameBest = all.Select(m => m.GameBestStreak).Where(v => v != null).Select(v => v!.Value).DefaultIfEmpty(-1).Max();
        var counted = Eliminated(all);
        var game = data.IsCurrentSeason ? GameEliminated(data) : null;
        var track = game ?? counted;
        var next = Rewards.FirstOrDefault(r => r.At > track);
        var winsCounted = TrackLevel(all);
        var winsGame = data.IsCurrentSeason ? GameTrackLevel(data) : null;
        var winsTrack = winsGame ?? winsCounted;
        string Place(MatchRecord m) => Pretty.Placement(m);
        return new
        {
            hasData = HasData(all),
            matches = all.Count,
            wins = all.Count(m => m.Placement == 1),
            level = active?.Wins ?? 0,
            levelPartial = active?.Partial == true,
            active = active != null,
            activeSince = active == null ? null : L.DateTimeShort(Goals.When(active.Matches[0])),
            best = Math.Max(computedBest, Math.Max(0, gameBest)),
            gameBest = gameBest >= 0 ? gameBest : (int?)null,
            computedBest,
            runs = runs.AsEnumerable().Reverse().Take(30).Select(r => new
            {
                from = L.DateTimeShort(Goals.When(r.Matches[0])),
                to = L.DateTimeShort(Goals.When(r.Matches[^1])),
                wins = r.Wins,
                partial = r.Partial,
                active = r.Active,
                anchors = r.Anchors,
                matches = r.Matches.Count,
                kills = Kills.Total(r.Matches),
                chests = r.Matches.Sum(m => m.ChestsOpened),
                infinites = Eliminated(r.Matches),
                end = r.EndedIn is { } e ? Place(e) : null,
                games = r.Matches.Select(m => new
                {
                    id = m.SessionId,
                    when = L.DateTimeShort(Goals.When(m)),
                    place = Place(m),
                    win = m.Placement == 1,
                    kills = Kills.Of(m) ?? 0,
                    infinite = m.Infinite == true,
                    showdown = IsShowdown(m),
                }).ToList(),
            }).ToList(),
            asInfinite = new
            {
                matches = asInfinite.Count,
                wins = asInfinite.Count(m => m.Placement == 1),
                kills = Kills.Total(asInfinite),
                avgKills = asInfinite.Count == 0 ? 0 : Math.Round((double)Kills.Total(asInfinite) / asInfinite.Count, 2),
                avgPlace = asInfinite.Any(m => m.Placement != null) ? Math.Round(asInfinite.Where(m => m.Placement != null).Average(m => m.Placement!.Value), 1) : (double?)null,
                chests = asInfinite.Sum(m => m.ChestsOpened),
            },
            // Infinites dropping into an ordinary match; the Infinite Showdowns (Infinites only) on their own.
            invaded = all.Count(m => m.InfinitesInMatch > 0 && !IsShowdown(m)),
            invaders = all.Where(m => !IsShowdown(m)).Sum(m => m.InfinitesInMatch ?? 0),
            showdowns = all.Count(IsShowdown),
            showdownWins = all.Count(m => IsShowdown(m) && m.Placement == 1),
            showdownInfinites = all.Where(IsShowdown).Sum(m => m.InfinitesInMatch ?? 0),
            track = new
            {
                n = track,
                counted,
                own = EliminatedOwn(all),
                game,
                gameSet = data.IsCurrentSeason && data.InfiniteKillsShown is { } s ? L.DateTimeShort(L.Shown(s.SetUtc)) : null,
                editable = data.IsCurrentSeason,
                max = Rewards[^1].At,
                next = next.At == 0 ? null : new { at = next.At, type = RewardType(next.Type), name = RewardName(next), left = next.At - track },
                rewards = Rewards.Select(r => new { at = r.At, type = RewardType(r.Type), name = RewardName(r), done = track >= r.At }).ToList(),
            },
            // "Win as an Invader" (v44.10): shown once the update is out, with the game's figure when typed.
            winTrack = DateTime.UtcNow < WinTrackStart || (!data.IsCurrentSeason && winsCounted == 0) ? null : new
            {
                n = Math.Min(winsTrack, WinTrackSteps),
                counted = winsCounted,
                game = winsGame,
                gameSet = data.IsCurrentSeason && data.InfiniteWinsShown is { } w ? L.DateTimeShort(L.Shown(w.SetUtc)) : null,
                editable = data.IsCurrentSeason,
                max = WinTrackSteps,
                since = L.Shown(WinTrackStart).ToString(L.En ? "d MMM" : "dd/MM", L.Culture),
                rewards = WinRewards.Select(r => new { at = r.At, type = RewardType(r.Type), name = RewardName(r), done = winsTrack >= r.At }).ToList(),
            },
            // In the December replays every player's crowns read 0, even right after a win: shown only once a match
            // tells more than 0.
            crowns = all.Any(m => m.Crowns > 0) ? all.Where(m => m.Crowns != null).Select(m => m.Crowns).LastOrDefault() : null,
        };
    }
}
