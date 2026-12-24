using System.Text.RegularExpressions;

namespace ChestCounter;

/// <summary>
/// Which matches count: regular Battle Royale (build or zero build) on the map of the current season, where the chest
/// treasure hunt runs, and Reload, ranked Reload too (2.0.19, 2.0.25). Not counted: ranked Battle Royale, OG, Blitz and other limited-time modes, Creative / UEFN
/// islands, Lego, Festival, private (custom) matches.
/// Two facts from the replay: the map, written in the replay header (readable at once, even while the match is being
/// recorded), and the playlist (mode) sent by the server.
/// </summary>
public static class GameModes
{
    /// <summary>A season: its id (saved in config.json), when it started (UTC), its Battle Royale map and whether it had
    /// the chest treasure hunt (its collection and treasures are only shown for it).</summary>
    public sealed record Season(string Id, string Fr, string En, string Es, string Pt, DateTime StartUtc, string? Map, bool Hunt = false)
    {
        public string Name => L.T(Fr, En, Es, Pt);
    }

    /// <summary>
    /// The seasons, oldest first: what "this season" means everywhere (what the window shows, the Career tab's
    /// eliminations, the map to download again). Fortnite Infinite season 1 (chapter 8, v44.00): back online on
    /// December 5, 2026 at about 21:00 Brasília time.
    /// </summary>
    public static readonly Season[] Seasons =
    {
        new("th", "Chasseurs de trésors", "Treasure Hunters", "Cazadores de tesoros", "Caçadores de Tesouro", new DateTime(2026, 11, 1, 14, 0, 0, DateTimeKind.Utc), "/Delilah/Maps/Delilah_Terrain", Hunt: true),
        new("inf1", "Fortnite Infini S1", "Fortnite Infinite S1", "Fortnite Infinito T1", "Fortnite Infinito T1", new DateTime(2026, 12, 6, 0, 0, 0, DateTimeKind.Utc), "/Vega_Map/Maps/Vega_Terrain"),
    };

    /// <summary>Matches played before the first season listed.</summary>
    public static readonly Season Before = new("before", "Saisons précédentes", "Earlier seasons", "Temporadas anteriores", "Temporadas anteriores", DateTime.MinValue, null);

    /// <summary>The current season (the latest one already started).</summary>
    public static Season Current => Seasons.LastOrDefault(s => s.StartUtc <= DateTime.UtcNow) ?? Before;

    /// <summary>Start of the current season.</summary>
    public static DateTime SeasonStart => Current.StartUtc;

    /// <summary>The season a match was played in (by when it started).</summary>
    public static Season SeasonOf(MatchRecord m)
    {
        var start = m.MatchStartUtc ?? m.AnalyzedAtUtc;
        return Seasons.LastOrDefault(s => s.StartUtc <= start) ?? Before;
    }

    /// <summary>A season by its id (null when unknown).</summary>
    public static Season? SeasonById(string? id) => id == Before.Id ? Before : Seasons.FirstOrDefault(s => s.Id == id);

    /// <summary>
    /// Battle Royale maps already seen (the seasons' maps). A new season brings a new map: any map that is not known
    /// to belong to another mode counts too (<see cref="IsSeasonMap"/>), so that the matches of a season that just
    /// started are never lost.
    /// </summary>
    public static IEnumerable<string> SeasonMaps => Seasons.Where(s => s.Map != null).Select(s => s.Map!);

    /// <summary>Maps of other modes, recognized by their path: Creative / UEFN islands, LEGO, Festival, Rocket Racing, OG, Reload, Blitz.</summary>
    private static readonly Regex OtherModeMap = new(
        @"Creative|Playground|PlaygroundV2|Juno|Lego|Pilgrim|Festival|DelMar|RocketRacing|Figment|Punchberry|Reload|Blitz|Sunflower|Habanero|Valkyrie|/Plugins/|[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    /// <summary>
    /// Battle Royale playlists: Playlist_DefaultSolo / Duo / Trio / Squad (build), Playlist_Trios, Playlist_NoBuildBR_*
    /// (zero build), Playlist_BrotherBouquet_* (Fortnite Infinite's first-person Battle Royale, same map, also its
    /// "Infinite Run" matches). Anything else is left out, even on the season map: ranked ("Habanero", Epic's code
    /// name), OG ("Figment"), Blitz, LTMs... (Reload counts on its own: <see cref="ReloadPlaylist"/>)
    /// </summary>
    private static readonly Regex BattleRoyalePlaylist = new(
        @"^Playlist_(Default(Solo|Duo|Duos|Trio|Trios|Squad|Squads)|Trios|NoBuildBR_(Solo|Duo|Duos|Trio|Trios|Squad|Squads)|BrotherBouquet_(NoBuild_)?(Solo|Duo|Duos|Trio|Trios|Squad|Squads))$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    /// <summary>A Battle Royale map: one already seen, or any other that is not known to belong to another mode.</summary>
    public static bool IsSeasonMap(string? map) => map != null && (SeasonMaps.Any(m => map.Equals(m, StringComparison.OrdinalIgnoreCase)) || !OtherModeMap.IsMatch(map));

    public static bool IsBattleRoyalePlaylist(string? playlist) => playlist != null && BattleRoyalePlaylist.IsMatch(playlist);

    /// <summary>
    /// Reload playlists (counted from 2.0.19, with the Battle Royale, its own mode in the stats), ranked Reload too (from
    /// 2.0.25). Each Reload island has its codename: "Punchberry" for the first ones, "OmegaEntrust" for Doomsday Island
    /// (December 18, 2026: Playlist_OmegaEntrustNoBuildSolo, its replays on the map "/Game/Athena/Maps/Athena_Empty",
    /// where the season's map and its places do not apply)... The casual ones are "Playlist_{Island}[NoBuild]{Team}"
    /// (also "Playlist_NoBuild_SunflowerVKPlay..."), the ranked ones "Playlist_Habanero_[NoBuild_]{Island}_{Team}"
    /// ("Habanero" is ranked; Playlist_Habanero_OmegaEntrust_Duos). The islands: every playlist that fortnite-api.com
    /// names "Reload" or "Ranked Reload" (December 2026). Not the tournaments (Showdown...), nor ranked OG ("Figment").
    /// </summary>
    private static readonly Regex ReloadPlaylist = new(
        @"^Playlist_(Habanero_)?(NoBuild_)?(Punchberry|OmegaEntrust|BlastBerry|BlendHeaded|CakePen|DashBerry|JumpBear|MatchMist|PiperBoot|RopeSmile|SourSpawn|SquareClub|Sunflower|TimberStake|RusticPepper|TigerRanch)",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public static bool IsReloadPlaylist(string? playlist) => playlist != null && ReloadPlaylist.IsMatch(playlist);

    /// <summary>A Reload match: counted, but left out of what is the Battle Royale's only (the Infinite runs and tracks).</summary>
    public static bool IsReload(MatchRecord m) => IsReloadPlaylist(m.Playlist);

    /// <summary>
    /// True when the match counts: Battle Royale on the season's map, or Reload (on its own island). Matches saved by
    /// versions before 1.5 have no map: their playlist decides (they were all played this season, the tool did not
    /// exist before).
    /// </summary>
    public static bool Counts(MatchRecord m) => !m.IsCustomMatch
        && (IsBattleRoyalePlaylist(m.Playlist) && (m.Map == null || IsSeasonMap(m.Map)) || IsReloadPlaylist(m.Playlist));

    /// <summary>Why a match does not count, for the console ("Fortnite OG (Playlist_Figment...)"), or null when it counts.</summary>
    public static string? WhyNot(MatchRecord m)
    {
        if (Counts(m))
        {
            return null;
        }
        var mode = string.IsNullOrEmpty(m.Playlist) ? L.T("mode inconnu", "unknown mode", "modo desconocido", "modo desconhecido") : m.Playlist;
        if (m.IsCustomMatch)
        {
            return L.T($"partie personnalisée ({mode})", $"custom match ({mode})", $"partida personalizada ({mode})", $"partida personalizada ({mode})");
        }
        if (m.Map != null && !IsSeasonMap(m.Map))
        {
            return L.T($"pas sur la carte de la saison ({mode}, carte {m.Map})", $"not on the season's map ({mode}, map {m.Map})", $"no es el mapa de la temporada ({mode}, mapa {m.Map})", $"fora do mapa da temporada ({mode}, mapa {m.Map})");
        }
        return L.T($"pas le Battle Royale classique ({mode})", $"not the regular Battle Royale ({mode})", $"no es el Battle Royale normal ({mode})", $"não é o Battle Royale normal ({mode})");
    }
}
