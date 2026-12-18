using System.Text.Json;
using System.Text.Json.Serialization;

namespace ChestCounter;

public sealed class ChestRecord
{
    /// <summary>Where the chest stands, in world units (centimeters); null for matches analyzed before version 1.8.</summary>
    public int? X { get; set; }
    public int? Y { get; set; }
    /// <summary>Opened outside the safe zone (in the storm); null when the replay has no storm data (or before version 1.11).</summary>
    public bool? InStorm { get; set; }
    public float TimeSeconds { get; set; }
    public string Kind { get; set; } = "";
    public string Blueprint { get; set; } = "";
    /// <summary>True when the chest was destroyed by the player instead of being opened.</summary>
    public bool Destroyed { get; set; }
    public List<string> Items { get; set; } = new();
    public List<string> TreasureItems { get; set; } = new();
    /// <summary>The sprite ("elemental") the player carried at that moment ("ESD_WhiteTigerSprite_Variant_Cursed"); null without one (or before version 1.14).</summary>
    public string? Sprite { get; set; }
    /// <summary>The vehicle the player sat in at that moment ("Valet_SportsCar_Vehicle"); null on foot (or before version 1.16).</summary>
    public string? Vehicle { get; set; }
}

/// <summary>A vehicle the player sat in (driver or passenger), from one moment of the match to another, and how far it went.</summary>
public sealed class VehicleSpan
{
    public float From { get; set; }
    public float To { get; set; }
    public string Id { get; set; } = "";
    public int Meters { get; set; }
}

/// <summary>Something that happened to the player during the match: "elim" (eliminated someone), "knock" (knocked someone
/// down), "downed" (was knocked down), "death" (was eliminated). T: seconds since the start of the replay.</summary>
public sealed class MatchEvent
{
    public float T { get; set; }
    public string Kind { get; set; } = "";
    /// <summary>Where the eliminated player was (world units, cm): the victim for "elim"/"knock", the player for "downed"/"death". Null before version 1.17.</summary>
    public int? X { get; set; }
    public int? Y { get; set; }
    /// <summary>Distance between the two players, in meters (null when the replay does not give the eliminator's place).</summary>
    public int? Dist { get; set; }
    /// <summary>The other player was a bot (the victim for "elim"/"knock", the one who got the player for "downed"/"death").</summary>
    public bool? Bot { get; set; }
    /// <summary>The other player was an Infinite then (Fortnite Infinite); null before version 1.26 or in a season without them.</summary>
    public bool? Infinite { get; set; }
    /// <summary>The sprite the player carried at that moment ("ESD_..."), if any.</summary>
    public string? Sprite { get; set; }
    /// <summary>The vehicle the player sat in at that moment (<see cref="Vehicles"/> kind), if any.</summary>
    public string? Vehicle { get; set; }
}

/// <summary>A sprite carried from one moment of the match to another (seconds since the start of the replay).</summary>
public sealed class SpriteSpan
{
    public float From { get; set; }
    public float To { get; set; }
    public string Id { get; set; } = "";
}

public sealed class TreasureFind
{
    /// <summary>Name to display (re-resolved at display time, in the current language).</summary>
    public string DisplayName => PrizeId != null ? TreasureNames.Friendly(PrizeId) : L.Name(Item);

    public string Item { get; set; } = "";
    public string RawItem { get; set; } = "";
    /// <summary>Prize id sent by the server with the golden chest, e.g. "DelilahPrize:dpid_item4".</summary>
    public string? PrizeId { get; set; }
    /// <summary>True when detected from the golden treasure chest itself.</summary>
    public bool FromGoldenChest { get; set; }
    /// <summary>True when detected only from the prize handler (exact time, item unknown unless sent at that moment).</summary>
    public bool FromPrizeHandler { get; set; }
    /// <summary>True when the time is exact (golden chest or prize handler), false when estimated.</summary>
    public bool TimeExact { get; set; }
    /// <summary>True when the source chest was destroyed rather than opened.</summary>
    public bool SourceDestroyed { get; set; }
    public string SourceLabel => SourceDestroyed ? $"{L.Name(SourceKind)} ({L.T("détruit", "destroyed", "destruido", "destruído")})" : L.Name(SourceKind);
    /// <summary>When it was obtained (replay seconds). Exact for golden chests, estimated otherwise.</summary>
    public float? ObtainedAtSeconds { get; set; }
    /// <summary>Kind of container / interaction it came from (Coffre, Canon à butin...).</summary>
    public string SourceKind { get; set; } = "";
    public string SourceBlueprint { get; set; } = "";
    public bool SourceIsChest { get; set; } = true;
    /// <summary>True when the source is known for sure (golden chest), false when it is the last interaction before use.</summary>
    public bool SourceCertain { get; set; }
    /// <summary>For estimated sources: other (non-chest) interactions between the source and the first use.</summary>
    public List<string> AlsoPossible { get; set; } = new();
    /// <summary>Team treasure: name of the teammate whose chest gave it ("" when the teammate was out of sight).</summary>
    public string? Teammate { get; set; }
}

/// <summary>One addition made by hand to the number of chests (negative: chests removed).</summary>
public sealed class ManualEntry
{
    /// <summary>Typed in the pencil's box.</summary>
    public const string Hand = "hand";

    /// <summary>From the matches of Fortnite's Career tab: a new estimate replaces the previous one.</summary>
    public const string Estimate = "estimate";

    /// <summary>What was added before the history existed (or by an older version): one entry, id "earlier".</summary>
    public const string Earlier = "earlier";

    public string Id { get; set; } = "";
    public int Chests { get; set; }
    public DateTime? AddedUtc { get; set; }
    public string Kind { get; set; } = Hand;

    /// <summary>Matches of the Career tab the estimate was made from.</summary>
    public int? CareerMatches { get; set; }

    /// <summary>
    /// Start of the treasure week the player said these chests were opened in ("Opened this week"): they count in that
    /// week's chances too, at the normal odds. Null = no week (season only).
    /// </summary>
    public DateTime? WeekFromUtc { get; set; }
}

/// <summary>Chests of one teammate in a match, as recorded in the player's own replay.</summary>
public sealed class TeamChestCount
{
    public string Name { get; set; } = "";
    public string? EpicId { get; set; }
    public bool IsBot { get; set; }
    public int Chests { get; set; }
    public int Destroyed { get; set; }
    /// <summary>The teammate's eliminations in the match; null before version 1.17 (or when the replay does not tell).</summary>
    public int? Kills { get; set; }
    /// <summary>Players the teammate knocked down in the match; null before version 1.18.</summary>
    public int? Knocks { get; set; }
}

/// <summary>A treasure seen in a match, from a golden chest opened by another player.</summary>
public sealed class SeenPrize
{
    public string Player { get; set; } = "";
    public string PrizeId { get; set; } = "";
    public float TimeSeconds { get; set; }
}

public sealed class MatchRecord
{
    public string SessionId { get; set; } = "";
    public string ReplayFile { get; set; } = "";
    public DateTime AnalyzedAtUtc { get; set; }
    public DateTime? MatchStartUtc { get; set; }
    public int? DurationSeconds { get; set; }
    public string? Playlist { get; set; }
    public string? GameVersion { get; set; }
    public string? PlayerName { get; set; }
    public string? EpicId { get; set; }
    public bool TrackedByUsername { get; set; }
    /// <summary>Set when none of the configured names played this match (name of the replay owner).</summary>
    public string? NotTrackedOwner { get; set; }
    public bool IsReplayOwner { get; set; }
    public int? Placement { get; set; }
    public int? TotalPlayers { get; set; }
    public int? Eliminations { get; set; }
    public int ChestsOpened { get; set; }
    public int AmmoBoxesOpened { get; set; }
    public int OtherContainersOpened { get; set; }
    /// <summary>Non-chest interactions by kind (loot cannons, ammo boxes, food boxes...).</summary>
    public Dictionary<string, int> OtherInteractions { get; set; } = new();
    public int AnalyzerVersion { get; set; } = 1;
    /// <summary>What the replay said about the storm (diagnosis only): players with storm flags / times in the storm, safe zone phases, server clock.</summary>
    public string? StormData { get; set; }
    /// <summary>The sprites carried during the match, in order; null for matches analyzed before version 1.14.</summary>
    public List<SpriteSpan>? Sprites { get; set; }
    /// <summary>Eliminations, knocks and death of the player, in order; null for matches analyzed before version 1.15.</summary>
    public List<MatchEvent>? Events { get; set; }
    /// <summary>The vehicles the player sat in, in order; null for matches analyzed before version 1.16.</summary>
    public List<VehicleSpan>? Vehicles { get; set; }
    /// <summary>Kept for the files of older versions; what counts is decided by <see cref="GameModes.Counts"/>.</summary>
    public bool IsBattleRoyale { get; set; } = true;

    /// <summary>Map of the match, from the replay header (e.g. /Delilah/Maps/Delilah_Terrain). Null before version 1.5.</summary>
    public string? Map { get; set; }

    /// <summary>Private match (custom matchmaking key).</summary>
    public bool IsCustomMatch { get; set; }
    public List<ChestRecord> Chests { get; set; } = new();
    public List<TreasureFind> TreasureFinds { get; set; } = new();
    /// <summary>Treasures found by teammates (shared with the whole team). Not counted in the player's own totals.</summary>
    public List<TreasureFind> TeamTreasureFinds { get; set; } = new();

    /// <summary>
    /// Golden chests opened by other players (not the player, not a teammate) within reach of the replay (about 150 m):
    /// who got what, and when.
    /// </summary>
    public List<SeenPrize> SeenPrizes { get; set; } = new();

    /// <summary>Chests opened or destroyed by each teammate (random teammates included). Not in the player's own total.</summary>
    public List<TeamChestCount> TeamChests { get; set; } = new();
    public int TeamChestsOpened { get; set; }

    /// <summary>Time and distance spent in vehicles (driver or passenger).</summary>
    public int VehicleSeconds { get; set; }
    public int VehicleMeters { get; set; }

    /// <summary>
    /// Loot piles left along the player's drives with no recorded chest to explain them: Fortnite did not record
    /// what the vehicle destroyed in this replay, so chests are missing from the count (see GitHub issue 8).
    /// </summary>
    public int UnrecordedVehicleLoot { get; set; }

    /// <summary>From this many unexplained piles on, the match is flagged (one or two can be somebody else's loot).</summary>
    [JsonIgnore] public bool VehicleChestsMissing => UnrecordedVehicleLoot >= 3;

    /// <summary>
    /// Fortnite Infinite: the player was an Infinite from the start, on a run (dropped into a match already going).
    /// Null before version 1.26 or in a season without Infinites.
    /// </summary>
    public bool? Infinite { get; set; }

    /// <summary>
    /// The game's best win streak of the season ("Personal Best" of the Infinite runs), as the game sent it during the
    /// match (after a win it is sent again, already counting it).
    /// </summary>
    public int? GameBestStreak { get; set; }

    /// <summary>
    /// Fortnite Infinite: the player's own Infinite Anchor covered their run in this match
    /// (BP_PSC_BrightCalm_C.bRunSaverCoversStreak on their player state): lost, the run goes on. A teammate's anchor
    /// drops the whole party in as Infinites next match, but only keeps the teammate's run. Null for matches analyzed
    /// before 2.0.20.
    /// </summary>
    public bool? RunSaver { get; set; }

    /// <summary>The player's Victory Crowns, as the game shows them.</summary>
    public int? Crowns { get; set; }

    /// <summary>Other players who were Infinites in the match (who invaded it); null before version 1.26.</summary>
    public int? InfinitesInMatch { get; set; }

    /// <summary>
    /// Infinites the game's "Eliminate Infinites" track counts for the player: from 2.0.13 on, eliminated by the player
    /// or damaged by them before anybody finished them; in 2.0.11 and 2.0.12, eliminated by the player's squad or
    /// knocked by it before somebody else finished them. Null for matches analyzed before version 2.0.11 (the player's
    /// own eliminations of Infinites stand for them then).
    /// </summary>
    public int? InfinitesBySquad { get; set; }
}

public sealed class Config
{
    /// <summary>"fr", "en", "es" or "pt" (asked on first launch).</summary>
    public string? Language { get; set; }

    /// <summary>Color theme of the window, the report and the overlay (<see cref="Themes"/>).</summary>
    public string Theme { get; set; } = "infinito";

    /// <summary>The move from the old default theme (Pirate) to Infinito was done (1.28.0): done once only.</summary>
    public bool ThemeMigrated { get; set; }

    /// <summary>World area of the map picture, to adjust it if a new season moves the island (null = built-in, see <see cref="MapData"/>).</summary>
    public double? MapMinX { get; set; }
    public double? MapMinY { get; set; }
    public double? MapSpan { get; set; }

    /// <summary>Windows notifications for a record, a treasure, a goal reached or an achievement (and the session summary).</summary>
    public bool WindowsNotifications { get; set; } = true;

    /// <summary>Lighter counter for low-end PCs (see <see cref="Performance"/>).</summary>
    public bool PerformanceMode { get; set; }

    /// <summary>Chests to open per day / per week (0 = no goal), see <see cref="Goals"/>.</summary>
    public int DailyGoal { get; set; }
    public int WeeklyGoal { get; set; }
    /// <summary>Goals suggested by the counter from the recent days and weeks (the numbers above are used while there is no history).</summary>
    public bool AutoGoals { get; set; }

    /// <summary>Elimination goals (0 = none): per day, per week, during the live, and the squad's during the live (see <see cref="KillGoals"/>).</summary>
    public int KillDailyGoal { get; set; }
    public int KillWeeklyGoal { get; set; }
    public int LiveKillGoal { get; set; }
    public int LiveSquadKillGoal { get; set; }
    /// <summary>Elimination goals per day and per week suggested by the counter from the recent days and weeks (the numbers above are used while there is no history).</summary>
    public bool AutoKillGoals { get; set; }

    /// <summary>The season the window shows: "current" (default), a season's id (<see cref="GameModes.Seasons"/>) or "all".</summary>
    public string SeasonView { get; set; } = "current";

    /// <summary>When the live (stream) started; null = no live going on (see <see cref="StreamLive"/>).</summary>
    public DateTime? LiveSinceUtc { get; set; }

    /// <summary>
    /// The live's OBS page leaves the streamer out: no row in the ranking, no "yours", no personal goal, the MVP among
    /// the viewers. So that nobody watching compares themselves with the streamer (off by default).
    /// </summary>
    public bool LiveHideMe { get; set; }

    /// <summary>Discord webhook the alerts are posted to (null = off), see <see cref="DiscordNotify"/>.</summary>
    public string? DiscordWebhook { get; set; }
    /// <summary>Before 2.0.5: "match" (every match) or "treasure" (only notable ones). Kept: it sets the alerts until one is changed.</summary>
    public string DiscordMode { get; set; } = "match";
    /// <summary>The Discord alerts on (<see cref="DiscordNotify.Alerts"/>); null = never changed (they follow <see cref="DiscordMode"/>).</summary>
    public List<string>? DiscordAlerts { get; set; }
    /// <summary>The "many eliminations" and "many chests" alerts: from how many in a match.</summary>
    public int DiscordKills { get; set; } = 5;
    public int DiscordChests { get; set; } = 20;
    /// <summary>Attach the match's replay file to its Discord message: "off", "wins" or "all" (see <see cref="DiscordNotify.ReplayModes"/>).</summary>
    public string DiscordReplay { get; set; } = "off";

    /// <summary>Applies the goals to <see cref="Goals"/> (overlay, home tab, report).</summary>
    public void ApplyGoals()
    {
        DailyGoal = Math.Clamp(DailyGoal, 0, 100_000);
        WeeklyGoal = Math.Clamp(WeeklyGoal, 0, 1_000_000);
        Goals.Daily = DailyGoal;
        Goals.Weekly = WeeklyGoal;
        Goals.Auto = AutoGoals;
        KillDailyGoal = Math.Clamp(KillDailyGoal, 0, 100_000);
        KillWeeklyGoal = Math.Clamp(KillWeeklyGoal, 0, 1_000_000);
        LiveKillGoal = Math.Clamp(LiveKillGoal, 0, 100_000);
        LiveSquadKillGoal = Math.Clamp(LiveSquadKillGoal, 0, 100_000);
        KillGoals.Daily = KillDailyGoal;
        KillGoals.Weekly = KillWeeklyGoal;
        KillGoals.Live = LiveKillGoal;
        KillGoals.LiveSquad = LiveSquadKillGoal;
        KillGoals.Auto = AutoKillGoals;
        StreamLive.Since = LiveSinceUtc;
    }

    /// <summary>Selected profile (Epic id or name of the account the player plays on); null = most recent one.</summary>
    public string? Profile { get; set; }
    public string DemosFolder { get; set; } = "";

    /// <summary>Open the tool automatically when Fortnite starts (invisible standby process started with Windows).</summary>
    public bool StartWithFortnite { get; set; }

    public bool ShowOverlay { get; set; } = true;

    /// <summary>Minimizing the window sends the counter to the notification area (system tray) instead of the taskbar.</summary>
    public bool MinimizeToTray { get; set; }

    /// <summary>"prompt" (offer new versions), "auto" (install them) or "off" (never check GitHub).</summary>
    public string UpdateMode { get; set; } = "prompt";

    /// <summary>Times shown in "local" time (the PC's time zone) or in "utc".</summary>
    public string TimeZone { get; set; } = "local";

    /// <summary>Clock of the times shown: "auto" (the Windows setting), "12" (10:54 PM) or "24" (22:54).</summary>
    public string ClockFormat { get; set; } = "auto";

    /// <summary>Applies the time settings to every time shown (<see cref="L.Shown"/>, <see cref="L.Clock"/>).</summary>
    public void ApplyTimeSettings()
    {
        TimeZone = TimeZone == "utc" ? "utc" : "local";
        ClockFormat = ClockFormat is "12" or "24" ? ClockFormat : "auto";
        L.UtcTimes = TimeZone == "utc";
        L.ClockFormat = ClockFormat;
    }

    /// <summary>Notices of content.json the player closed (by id), so that they do not come back.</summary>
    public List<string> DismissedNotices { get; set; } = new();

    /// <summary>Version of the tool the player last used: what's new is shown once after an update.</summary>
    public string? LastVersion { get; set; }

    /// <summary>Look of the overlay: "hud" (figures only, like the game's HUD) or "classic" (dark card).</summary>
    public string OverlayStyle { get; set; } = "hud";
    /// <summary>What the overlay counts: "chests", "kills" (eliminations) or "both" (chests, with the eliminations as facts).</summary>
    public string OverlayContent { get; set; } = "chests";
    /// <summary>Fortnite Infinite: the run's level (wins in a row) as the overlay's last fact. Off by default.</summary>
    public bool OverlayInfinite { get; set; }
    public int? OverlayX { get; set; }
    public int? OverlayY { get; set; }
    /// <summary>Locked overlay = click-through, cannot be moved (Ctrl+Shift+L to toggle).</summary>
    public bool OverlayLocked { get; set; }

    /// <summary>Size of the overlay in percent (100 = normal), on top of the Windows display scaling.</summary>
    public int OverlaySize { get; set; } = 100;

    /// <summary>Opacity of the overlay in percent (100 = opaque).</summary>
    public int OverlayOpacity { get; set; } = 100;

    /// <summary>Count the chests of the match in progress (re-reads the replay being recorded).</summary>
    public bool LiveUpdate { get; set; } = true;

    /// <summary>Minimum delay between two readings of the replay in progress (seconds, 10 minimum).</summary>
    public int LiveIntervalSeconds { get; set; } = 30;

    /// <summary>Show the squad total (the player's chests + those of all teammates) on the overlay and the home screen.</summary>
    public bool ShowSquadTotal { get; set; }

    /// <summary>Show the squad total in the report too (tile and column of the latest matches). Off by default, like the overlay's.</summary>
    public bool ShowSquadInReport { get; set; }

    /// <summary>Show the treasures found by teammates in the report (estimate). Off by default.</summary>
    public bool ShowTeamTreasuresInReport { get; set; }
}

/// <summary>
/// The season's eliminations as Fortnite's Career tab shows them, typed by the player. The counter keeps what it had
/// counted in the replays at that moment: the difference (eliminations before the counter, in other modes, in replays
/// that are gone) is added to what it counts from then on, until the next season.
/// </summary>
public sealed class SeasonKills
{
    /// <summary>The figure typed (the Career tab's season eliminations).</summary>
    public int Game { get; set; }
    /// <summary>The season's eliminations the counter had counted in the replays when it was typed.</summary>
    public int CountedThen { get; set; }
    public DateTime SetUtc { get; set; }
    /// <summary>Start of the season it belongs to: a figure of another season is not used.</summary>
    public DateTime SeasonStartUtc { get; set; }
}

/// <summary>
/// What the player marked by hand for one sprite of the collection, look by look as the game's Spritedeck keeps them
/// (the replays do not show the levels, nor what was extracted before the counter).
/// </summary>
public sealed class SpriteMark
{
    /// <summary>The looks collected (extracted at least once, in any season), by key of <see cref="Sprites.Canon"/>.</summary>
    public HashSet<string> Collected { get; set; } = new();

    /// <summary>The looks mastered (level 5, then extracted).</summary>
    public HashSet<string> Masters { get; set; } = new();

    public bool Wish { get; set; }

    /// <summary>
    /// Looks unticked by hand, and when (UTC), although a Victory Royale with them was seen: the game did not give it (a
    /// bug of the game). The Victory Royales up to then no longer tick it; a later one does again.
    /// </summary>
    public Dictionary<string, DateTime> Unticked { get; set; } = new();

    /// <summary>1.26 marked the whole sprite: read as its plain look, never written again.</summary>
    [JsonPropertyName("Extracted")]
    public bool? OldExtracted { get => null; set { if (value == true) Collected.Add("A"); } }

    [JsonPropertyName("Mastered")]
    public bool? OldMastered { get => null; set { if (value == true) { Collected.Add("A"); Masters.Add("A"); } } }

    [JsonIgnore] public bool Empty => Collected.Count == 0 && Masters.Count == 0 && Unticked.Count == 0 && !Wish;
}

public sealed class TrackerData
{
    public int Version { get; set; } = 1;
    public int AnalyzerVersion { get; set; } = 1;
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    public List<MatchRecord> Matches { get; set; } = new();

    /// <summary>Key = file name|size|last write ticks. Value = session id, "skipped" or "error: ...".</summary>
    public Dictionary<string, string> ProcessedFiles { get; set; } = new();

    /// <summary>
    /// Chests added (or removed, when negative) by hand, per profile key: what the player had opened before using
    /// the tool. "" = set before the first match gave the profile its key.
    /// </summary>
    public Dictionary<string, int> ManualChests { get; set; } = new();

    /// <summary>
    /// What was added by hand, entry by entry, per profile key (the pencil of "Chests in total"). Its sum is
    /// <see cref="ManualChests"/>, which stays the figure used everywhere (and the one older versions read).
    /// </summary>
    public Dictionary<string, List<ManualEntry>> ManualHistory { get; set; } = new();

    /// <summary>Treasures ticked as obtained in the collection, per profile key (saved by the graphical window).</summary>
    public Dictionary<string, List<string>> Obtained { get; set; } = new();

    /// <summary>The season's eliminations typed from Fortnite's Career tab, per profile key (see <see cref="SeasonKills"/>).</summary>
    public Dictionary<string, SeasonKills> SeasonKills { get; set; } = new();

    /// <summary>The Career figure of the profile shown, when typed this season (set by <see cref="Profiles.View"/>).</summary>
    [JsonIgnore] public SeasonKills? SeasonKillsShown { get; set; }

    /// <summary>
    /// Fortnite Infinite: the Infinites eliminated this season as the game's reward track shows them, typed by the
    /// player, per profile key (same bookkeeping as <see cref="SeasonKills"/>: what the counter had counted then).
    /// </summary>
    public Dictionary<string, SeasonKills> InfiniteKills { get; set; } = new();

    /// <summary>The track figure of the profile shown, when typed this season (set by <see cref="Profiles.View"/>).</summary>
    [JsonIgnore] public SeasonKills? InfiniteKillsShown { get; set; }

    /// <summary>
    /// Fortnite Infinite: the steps of the "Win as an Invader" track (v44.10) as the game shows them, typed by the
    /// player, per profile key (same bookkeeping as <see cref="SeasonKills"/>: what the counter had counted then).
    /// </summary>
    public Dictionary<string, SeasonKills> InfiniteWins { get; set; } = new();

    /// <summary>The "Win as an Invader" figure of the profile shown, when typed this season (set by <see cref="Profiles.View"/>).</summary>
    [JsonIgnore] public SeasonKills? InfiniteWinsShown { get; set; }

    /// <summary>The sprite collection marked by hand (extracted, mastered, wished), per profile key, then per sprite kind.</summary>
    public Dictionary<string, Dictionary<string, SpriteMark>> SpriteDeck { get; set; } = new();

    /// <summary>The marks of the profile shown (set by <see cref="Profiles.View"/>).</summary>
    [JsonIgnore] public Dictionary<string, SpriteMark> SpriteMarks { get; set; } = new();

    /// <summary>
    /// The counted matches of the profile shown, every season (set by <see cref="Profiles.View"/>): the sprites that
    /// come back keep what was extracted in earlier seasons.
    /// </summary>
    [JsonIgnore] public List<MatchRecord> ProfileMatches { get; set; } = new();

    /// <summary>The missions drawn for this week and today, per profile key: kept so that they never change during their period.</summary>
    public Dictionary<string, List<MissionPlan>> MissionPlans { get; set; } = new();

    /// <summary>Key of the profile shown ("" before the first match), set by <see cref="Profiles.View"/>.</summary>
    [JsonIgnore] public string? ProfileKey { get; set; }

    /// <summary>The season this view holds ("all" = every season), set by <see cref="Profiles.View"/>.</summary>
    [JsonIgnore] public string SeasonId { get; set; } = "all";

    /// <summary>The view holds the current season only.</summary>
    [JsonIgnore] public bool IsCurrentSeason => SeasonId == GameModes.Current.Id;

    /// <summary>Treasures ticked for the profile shown (filled by <see cref="Profiles.View"/>, not saved).</summary>
    [JsonIgnore] public List<string> ObtainedIds { get; set; } = new();

    /// <summary>Manual adjustment of the profile shown (filled by <see cref="Profiles.View"/>, not saved).</summary>
    [JsonIgnore] public int ManualAdjust { get; set; }

    /// <summary>The additions by hand of the profile shown, entry by entry (set by <see cref="Profiles.View"/>).</summary>
    [JsonIgnore] public List<ManualEntry> ManualEntries { get; set; } = new();

    /// <summary>Chests counted in the replays (what averages and treasure odds are based on).</summary>
    [JsonIgnore] public int CountedChests => Matches.Sum(m => m.ChestsOpened);

    /// <summary>The player's total: counted chests + the manual adjustment (never below zero).</summary>
    [JsonIgnore] public int TotalChests => Math.Max(0, CountedChests + ManualAdjust);

    /// <summary>Chests of all teammates, in all matches.</summary>
    [JsonIgnore] public int TeamChests => Matches.Sum(m => m.TeamChestsOpened);

    /// <summary>The squad total: the player's total + the chests of every teammate.</summary>
    [JsonIgnore] public int SquadChests => TotalChests + TeamChests;
}

/// <summary>Reads/writes JSON files atomically in the data folder.</summary>
public sealed class Store
{
    private static readonly JsonSerializerOptions Json = new()
    {
        WriteIndented = true,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    public string Folder { get; }

    /// <summary>
    /// %APPDATA%\ChestCounter. The tool was called ChestTracker before version 1.1: its folder is moved
    /// (history, settings and treasure names are kept).
    /// </summary>
    public static string DefaultFolder()
    {
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        var folder = Path.Combine(appData, "ChestCounter");
        var old = Path.Combine(appData, "ChestTracker");
        try
        {
            if (!Directory.Exists(folder) && File.Exists(Path.Combine(old, "data.json")))
            {
                Directory.Move(old, folder);
            }
        }
        catch
        {
            // the old folder is in use (old version still running): start fresh, nothing is lost
        }
        return folder;
    }

    public string ConfigPath => Path.Combine(Folder, "config.json");

    public string DataPath => Path.Combine(Folder, "data.json");
    public string ReportPath => Path.Combine(Folder, "report.html");
    public string OverlayPath => Path.Combine(Folder, "overlay.html");
    /// <summary>The live's OBS page: the squad's eliminations, the viewers' ranking and the last match's MVP.</summary>
    public string LivePagePath => Path.Combine(Folder, "live.html");
    public string CsvPath => Path.Combine(Folder, "matches.csv");
    public string ErrorLogPath => Path.Combine(Folder, "errors.log");

    public Store(string folder)
    {
        Folder = folder;
        Directory.CreateDirectory(folder);
        MigrateFileNames();
    }

    /// <summary>Versions before 1.1 used French file names: drop the old generated pages.</summary>
    private void MigrateFileNames()
    {
        try
        {
            foreach (var generated in new[] { "rapport.html", "parties.csv" })
            {
                var path = Path.Combine(Folder, generated);
                if (File.Exists(path))
                {
                    File.Delete(path); // regenerated as report.html / matches.csv
                }
            }
        }
        catch
        {
            // not critical: the old files simply stay there
        }
    }

    public Config? LoadConfig() => Load<Config>(ConfigPath);
    public void SaveConfig(Config config) => Save(ConfigPath, config);
    /// <summary>A new history starts at the current analysis version (nothing to re-analyze).</summary>
    public TrackerData LoadData()
    {
        var data = Load<TrackerData>(DataPath);
        if (data == null)
        {
            return new TrackerData { AnalyzerVersion = ReplayAnalyzer.CurrentVersion };
        }
        // Starts read from the replay header as UTC before 2.0.13 (Infinite Showdown matches): set right, kept as is otherwise.
        ReplayAnalyzer.FixHeaderStarts(data.Matches);
        return data;
    }
    public void SaveData(TrackerData data) => Save(DataPath, data);

    private static T? Load<T>(string path) where T : class
    {
        if (!File.Exists(path))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<T>(File.ReadAllText(path), Json);
        }
        catch (Exception ex)
        {
            // Keep a copy of the unreadable file rather than silently losing the history.
            var backup = path + $".corrupt-{DateTime.Now:yyyyMMdd-HHmmss}";
            File.Copy(path, backup, overwrite: true);
            Console.WriteLine(L.T($"Fichier illisible ({ex.Message}), copie de sauvegarde : {backup}", $"Unreadable file ({ex.Message}), backup copy: {backup}", $"Archivo ilegible ({ex.Message}), copia de seguridad: {backup}", $"Arquivo ilegível ({ex.Message}), cópia de backup: {backup}"));

            return null;
        }
    }

    private static void Save<T>(string path, T value)
    {
        var tmp = path + ".tmp";
        File.WriteAllText(tmp, JsonSerializer.Serialize(value, Json));
        File.Move(tmp, path, overwrite: true);
    }
}
