namespace ChestCounter;

/// <summary>An Epic account that recorded replays on this PC. Stats are kept per profile.</summary>
public sealed record Profile(string Key, string Name, int Matches, int Chests, DateTime LastPlayed);

/// <summary>
/// Replays saved on a PC are normally those of its player, so the replay owner (the recording player) is tracked.
/// When several accounts recorded replays here, each one gets its own profile and the player picks the account
/// they play on: the overlay and the report only show that profile.
/// </summary>
public static class Profiles
{
    /// <summary>Stable key of a match's account: Epic id (survives a name change), else the display name.</summary>
    public static string Key(MatchRecord m) => !string.IsNullOrEmpty(m.EpicId) ? m.EpicId : m.PlayerName ?? "";

    /// <summary>Matches that count (Battle Royale of the season): those of other modes saved by older versions are left out.</summary>
    public static IEnumerable<MatchRecord> Counted(TrackerData d) => d.Matches.Where(GameModes.Counts);

    public static List<Profile> List(TrackerData d) => Counted(d)
        .GroupBy(Key)
        .Select(g =>
        {
            var latest = g.OrderByDescending(When).First();
            var name = g.OrderByDescending(When).Select(m => m.PlayerName).FirstOrDefault(n => !string.IsNullOrWhiteSpace(n));
            return new Profile(g.Key, name ?? L.T("Compte inconnu", "Unknown account", "Cuenta desconocida", "Conta desconhecida"), g.Count(), g.Sum(m => m.ChestsOpened), When(latest));
        })
        .OrderByDescending(p => p.LastPlayed)
        .ToList();

    private static DateTime When(MatchRecord m) => m.MatchStartUtc ?? m.AnalyzedAtUtc;

    /// <summary>The selected profile when it exists, else the most recently played one (null = no match yet).</summary>
    public static Profile? Current(TrackerData d, Config c)
    {
        var all = List(d);
        return all.FirstOrDefault(p => p.Key == c.Profile) ?? all.FirstOrDefault();
    }

    /// <summary>The season ids a view can hold: "current" is resolved to the current season's id, unknown ids too.</summary>
    public static string ResolveSeason(string? season) => season switch
    {
        "all" => "all",
        null or "" or "current" => GameModes.Current.Id,
        _ => GameModes.SeasonById(season)?.Id ?? GameModes.Current.Id,
    };

    /// <summary>
    /// The data of one profile and one season (same objects, filtered list). <paramref name="season"/>: null = the
    /// season chosen in the window (<see cref="Config.SeasonView"/>), "current" (the overlay, the live, the goals),
    /// a season's id, or "all" (achievements, missions' history). The chests added by hand (before the counter) only
    /// belong to "all"; the Career tab's eliminations only to the current season.
    /// </summary>
    public static TrackerData View(TrackerData d, Config c, string? season = null)
    {
        var current = Current(d, c);
        var seasonId = ResolveSeason(season ?? c.SeasonView);
        var all = seasonId == "all";
        var key = current?.Key ?? "";
        var mine = Counted(d).Where(m => current == null || Key(m) == current.Key).ToList();
        var matches = mine.Where(m => all || GameModes.SeasonOf(m).Id == seasonId).ToList();
        return new TrackerData
        {
            Version = d.Version,
            AnalyzerVersion = d.AnalyzerVersion,
            CreatedUtc = d.CreatedUtc,
            Matches = matches,
            ProcessedFiles = d.ProcessedFiles,
            ManualChests = d.ManualChests,
            ManualAdjust = all ? Manual(d, current?.Key) : 0,
            ManualEntries = all ? ManualHistory(d, c) : new(),
            Obtained = d.Obtained,
            ObtainedIds = current == null ? d.Obtained.GetValueOrDefault("") ?? new()
                : (d.Obtained.GetValueOrDefault(current.Key) ?? new()).Concat(d.Obtained.GetValueOrDefault("") ?? new()).Distinct().ToList(),
            SeasonKills = d.SeasonKills,
            SeasonKillsShown = seasonId == GameModes.Current.Id
                ? Kills.ThisSeason((current != null ? d.SeasonKills.GetValueOrDefault(current.Key) : null) ?? d.SeasonKills.GetValueOrDefault(""))
                : null,
            InfiniteKills = d.InfiniteKills,
            InfiniteKillsShown = seasonId == GameModes.Current.Id
                ? Kills.ThisSeason((current != null ? d.InfiniteKills.GetValueOrDefault(current.Key) : null) ?? d.InfiniteKills.GetValueOrDefault(""))
                : null,
            InfiniteWins = d.InfiniteWins,
            InfiniteWinsShown = seasonId == GameModes.Current.Id
                ? Kills.ThisSeason((current != null ? d.InfiniteWins.GetValueOrDefault(current.Key) : null) ?? d.InfiniteWins.GetValueOrDefault(""))
                : null,
            SpriteDeck = d.SpriteDeck,
            SpriteMarks = (current != null ? d.SpriteDeck.GetValueOrDefault(current.Key) : null) ?? d.SpriteDeck.GetValueOrDefault("") ?? new(),
            ProfileMatches = mine,
            MissionPlans = d.MissionPlans,
            ProfileKey = key,
            SeasonId = seasonId,
        };
    }

    /// <summary>
    /// Sets the Infinites eliminated this season as the game's reward track shows them (null or negative removes it).
    /// What the counter has counted this season is kept with it, like <see cref="SetSeasonKills"/>.
    /// </summary>
    public static void SetInfiniteKills(TrackerData d, Config c, int? game)
    {
        var key = Current(d, c)?.Key ?? "";
        d.InfiniteKills.Remove("");
        if (game is not int n || n < 0)
        {
            d.InfiniteKills.Remove(key);
            return;
        }
        d.InfiniteKills[key] = new SeasonKills
        {
            Game = n,
            CountedThen = Infinite.EliminatedThisSeason(View(d, c, "current").Matches),
            SetUtc = DateTime.UtcNow,
            SeasonStartUtc = Kills.SeasonStart,
        };
    }

    /// <summary>
    /// Sets the steps of the "Win as an Invader" track as the game shows them (null or negative removes it), with what
    /// the counter has counted, like <see cref="SetInfiniteKills"/>.
    /// </summary>
    public static void SetInfiniteWins(TrackerData d, Config c, int? game)
    {
        var key = Current(d, c)?.Key ?? "";
        d.InfiniteWins.Remove("");
        if (game is not int n || n < 0)
        {
            d.InfiniteWins.Remove(key);
            return;
        }
        d.InfiniteWins[key] = new SeasonKills
        {
            Game = n,
            CountedThen = Infinite.TrackLevel(View(d, c, "current").Matches),
            SetUtc = DateTime.UtcNow,
            SeasonStartUtc = Kills.SeasonStart,
        };
    }

    /// <summary>
    /// Marks (or unmarks) the collection of the profile shown: a look of a sprite "collected" or "mastered" (look "*" =
    /// every look of the sprite out now), or the sprite "wish". Mastering collects too; uncollecting unmasters.
    /// </summary>
    public static void SetSpriteMark(TrackerData d, Config c, string kind, string mark, bool on, string? look = null)
    {
        var key = Current(d, c)?.Key ?? "";
        if (!d.SpriteDeck.TryGetValue(key, out var marks))
        {
            d.SpriteDeck[key] = marks = d.SpriteDeck.GetValueOrDefault("") ?? new Dictionary<string, SpriteMark>(StringComparer.OrdinalIgnoreCase);
            if (key.Length > 0) d.SpriteDeck.Remove("");
        }
        if (!marks.TryGetValue(kind, out var m))
        {
            // Marked with 1.26.0, under the sprite's name (Fin, Dirk) before its codename was known: moved to it.
            if (SpriteCatalog.OldKind(kind) is { } old && marks.Remove(old, out var before)) m = before;
            marks[kind] = m ??= new SpriteMark();
        }
        var looks = look == "*" ? SpriteCatalog.LooksOutNow(kind, d.Matches) : look is { Length: > 0 } ? new[] { Sprites.Canon(look) } : Array.Empty<string>();
        foreach (var l in looks)
        {
            switch (mark, on)
            {
                case ("collected", true): m.Collected.Add(l); m.Unticked.Remove(l); break;
                // Also a look a Victory Royale ticked by itself (the game did not give it): it stays unticked until the next one.
                case ("collected", false): m.Collected.Remove(l); m.Masters.Remove(l); m.Unticked[l] = DateTime.UtcNow; break;
                case ("mastered", true): m.Masters.Add(l); m.Collected.Add(l); m.Unticked.Remove(l); break;
                case ("mastered", false): m.Masters.Remove(l); break;
            }
        }
        if (mark == "wish") m.Wish = on;
        if (m.Empty)
        {
            marks.Remove(kind);
        }
    }

    /// <summary>"Mark all" / "Master all": every look out now of every sprite of the season.</summary>
    public static void SetSpriteMarkAll(TrackerData d, Config c, string mark, bool on)
    {
        foreach (var e in SpriteCatalog.Season.Where(e => e.FromUtc <= DateTime.UtcNow).Concat(SpriteCatalog.Revealed(d.Matches)))
        {
            SetSpriteMark(d, c, e.Kind, mark, on, "*");
        }
    }

    /// <summary>
    /// Sets the Career tab's season eliminations of the profile shown (null or a negative figure removes it). What the
    /// counter has counted this season is kept with it, so that the matches counted afterwards add to it.
    /// </summary>
    public static void SetSeasonKills(TrackerData d, Config c, int? game)
    {
        var key = Current(d, c)?.Key ?? "";
        d.SeasonKills.Remove("");
        if (game is not int n || n < 0)
        {
            d.SeasonKills.Remove(key);
            return;
        }
        d.SeasonKills[key] = new SeasonKills
        {
            Game = n,
            CountedThen = Kills.CountedThisSeason(View(d, c, "current").Matches),
            SetUtc = DateTime.UtcNow,
            SeasonStartUtc = Kills.SeasonStart,
        };
    }

    /// <summary>
    /// Chests added by hand for a profile. An adjustment made before the first match (no profile yet, key "") follows
    /// the profile shown.
    /// </summary>
    public static int Manual(TrackerData d, string? profileKey) =>
        d.ManualChests.GetValueOrDefault("") + (string.IsNullOrEmpty(profileKey) ? 0 : d.ManualChests.GetValueOrDefault(profileKey));

    /// <summary>Ticks (or unticks) a treasure of the collection for the profile shown.</summary>
    public static void SetObtained(TrackerData d, Config c, string prizeId, bool on)
    {
        var key = Current(d, c)?.Key ?? "";
        if (!d.Obtained.TryGetValue(key, out var list))
        {
            d.Obtained[key] = list = new List<string>();
        }
        list.Remove(prizeId);
        if (on)
        {
            list.Add(prizeId);
        }
        if (key.Length > 0 && d.Obtained.TryGetValue("", out var early))
        {
            early.Remove(prizeId); // ticked before the first match: now the profile's
        }
    }

    /// <summary>Sets the manual adjustment of the profile shown (0 removes it).</summary>
    public static void SetManual(TrackerData d, Config c, int chests)
    {
        var key = Current(d, c)?.Key ?? "";
        d.ManualChests.Remove("");
        d.ManualHistory.Remove("");
        d.ManualHistory.Remove(key); // a total typed as a whole: the history restarts from it ("earlier" entry)
        if (chests == 0)
        {
            d.ManualChests.Remove(key);
        }
        else
        {
            d.ManualChests[key] = chests;
        }
    }

    // ---- History of what was added by hand (issue #27): each number typed is added, and can be removed again ---------

    /// <summary>
    /// The additions of the profile shown, newest first. What the history does not explain (added before it existed,
    /// or by an older version of the counter) is one "earlier" entry, so that the entries always add up to the total.
    /// </summary>
    public static List<ManualEntry> ManualHistory(TrackerData d, Config c)
    {
        var key = Current(d, c)?.Key ?? "";
        // Copies: the "earlier" entry is adjusted for the display only.
        var list = (d.ManualHistory.GetValueOrDefault(key) ?? new List<ManualEntry>())
            .Select(e => new ManualEntry { Id = e.Id, Chests = e.Chests, AddedUtc = e.AddedUtc, Kind = e.Kind, CareerMatches = e.CareerMatches, WeekFromUtc = e.WeekFromUtc })
            .ToList();
        Explain(list, Manual(d, key));
        return list.OrderBy(e => e.Kind == ManualEntry.Earlier).ThenByDescending(e => e.AddedUtc).ToList();
    }

    /// <summary>
    /// Adds chests by hand (a negative number removes some). An estimate replaces the previous estimate.
    /// <paramref name="weekFromUtc"/>: start of the treasure week they were opened in ("Opened this week").
    /// </summary>
    public static void AddManual(TrackerData d, Config c, int chests, int? careerMatches = null, DateTime? weekFromUtc = null)
    {
        var (key, list) = Settle(d, c);
        if (careerMatches != null)
        {
            list.RemoveAll(e => e.Kind == ManualEntry.Estimate);
        }
        list.Add(new ManualEntry
        {
            Id = Guid.NewGuid().ToString("N")[..8],
            Chests = chests,
            AddedUtc = DateTime.UtcNow,
            Kind = careerMatches != null ? ManualEntry.Estimate : ManualEntry.Hand,
            CareerMatches = careerMatches,
            WeekFromUtc = careerMatches == null ? weekFromUtc : null,
        });
        Keep(d, key, list);
    }

    /// <summary>Removes one entry of the history (its chests leave the total). False when it does not exist.</summary>
    public static bool RemoveManual(TrackerData d, Config c, string id)
    {
        var (key, list) = Settle(d, c);
        var removed = list.RemoveAll(e => e.Id == id) > 0;
        Keep(d, key, list);
        return removed;
    }

    /// <summary>The history of the profile shown, made to add up to its total (the "" adjustment moves into it).</summary>
    private static (string Key, List<ManualEntry> List) Settle(TrackerData d, Config c)
    {
        var key = Current(d, c)?.Key ?? "";
        var total = Manual(d, key);
        var list = d.ManualHistory.GetValueOrDefault(key) ?? new List<ManualEntry>();
        if (key.Length > 0)
        {
            d.ManualChests.Remove("");
            d.ManualHistory.Remove("");
        }
        Explain(list, total);
        return (key, list);
    }

    /// <summary>Adds the part of <paramref name="total"/> the entries do not explain to the "earlier" entry.</summary>
    private static void Explain(List<ManualEntry> list, int total)
    {
        var missing = total - list.Sum(e => e.Chests);
        if (missing == 0)
        {
            return;
        }
        var earlier = list.FirstOrDefault(e => e.Kind == ManualEntry.Earlier);
        if (earlier == null)
        {
            list.Add(new ManualEntry { Id = ManualEntry.Earlier, Chests = missing, Kind = ManualEntry.Earlier });
        }
        else if ((earlier.Chests += missing) == 0)
        {
            list.Remove(earlier);
        }
    }

    private static void Keep(TrackerData d, string key, List<ManualEntry> list)
    {
        var total = list.Sum(e => e.Chests);
        if (total == 0) d.ManualChests.Remove(key); else d.ManualChests[key] = total;
        if (list.Count == 0) d.ManualHistory.Remove(key); else d.ManualHistory[key] = list;
    }

    public static string Describe(Profile p) =>
        $"{p.Name}  ({L.Count(p.Matches, "partie", "parties", "match", "matches", "partida", "partidas", "partida", "partidas")}, {L.Count(p.Chests, "coffre", "chest", "cofre", "baú")})";
}
