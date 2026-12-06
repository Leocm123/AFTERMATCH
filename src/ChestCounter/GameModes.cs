using System.Text.RegularExpressions;

namespace ChestCounter;

/// <summary>
/// Which matches count: regular Battle Royale (build or zero build) on the map of the current season, where the chest
/// treasure hunt runs. Not counted: ranked, OG, Reload, Blitz and other limited-time modes, Creative / UEFN islands,
/// Lego, Festival, private (custom) matches.
/// Two facts from the replay: the map, written in the replay header (readable at once, even while the match is being
/// recorded), and the playlist (mode) sent by the server.
/// </summary>
public static class GameModes
{
    /// <summary>
    /// Battle Royale maps already seen (Chapter 7 Treasure Hunters: "Delilah"). A new season brings a new map: any map
    /// that is not known to belong to another mode counts too (<see cref="IsSeasonMap"/>), so that the matches of a
    /// season that just started are never lost.
    /// </summary>
    public static readonly string[] SeasonMaps = { "/Delilah/Maps/Delilah_Terrain", "/Vega_Map/Maps/Vega_Terrain" };

    /// <summary>
    /// The seasons, with when they started (UTC): what "this season" means (the Career tab's eliminations, the map to
    /// download again). Fortnite Infinite season 1 (chapter 8, v44.00): back online on December 5, 2026 at about 21:00
    /// Brasília time.
    /// </summary>
    public static readonly (string Name, DateTime StartUtc)[] Seasons =
    {
        ("Treasure Hunters", new DateTime(2026, 11, 1, 14, 0, 0, DateTimeKind.Utc)),
        ("Fortnite Infinite S1", new DateTime(2026, 12, 6, 0, 0, 0, DateTimeKind.Utc)),
    };

    /// <summary>Start of the current season (the latest one already started).</summary>
    public static DateTime SeasonStart => Seasons.Where(s => s.StartUtc <= DateTime.UtcNow).Select(s => s.StartUtc).DefaultIfEmpty(DateTime.MinValue).Max();

    /// <summary>Maps of other modes, recognized by their path: Creative / UEFN islands, LEGO, Festival, Rocket Racing, OG, Reload, Blitz.</summary>
    private static readonly Regex OtherModeMap = new(
        @"Creative|Playground|PlaygroundV2|Juno|Lego|Pilgrim|Festival|DelMar|RocketRacing|Figment|Punchberry|Reload|Blitz|Sunflower|Habanero|Valkyrie|/Plugins/|[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    /// <summary>
    /// Battle Royale playlists: Playlist_DefaultSolo / Duo / Trio / Squad (build), Playlist_Trios, Playlist_NoBuildBR_*
    /// (zero build), Playlist_BrotherBouquet_* (Fortnite Infinite's first-person Battle Royale, same map, also its
    /// "Infinite Run" matches). Anything else is left out, even on the season map: ranked ("Habanero", Epic's code
    /// name), OG ("Figment"), Reload, Blitz, LTMs...
    /// </summary>
    private static readonly Regex BattleRoyalePlaylist = new(
        @"^Playlist_(Default(Solo|Duo|Duos|Trio|Trios|Squad|Squads)|Trios|NoBuildBR_(Solo|Duo|Duos|Trio|Trios|Squad|Squads)|BrotherBouquet_(NoBuild_)?(Solo|Duo|Duos|Trio|Trios|Squad|Squads))$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    /// <summary>A Battle Royale map: one already seen, or any other that is not known to belong to another mode.</summary>
    public static bool IsSeasonMap(string? map) => map != null && (SeasonMaps.Any(m => map.Equals(m, StringComparison.OrdinalIgnoreCase)) || !OtherModeMap.IsMatch(map));

    public static bool IsBattleRoyalePlaylist(string? playlist) => playlist != null && BattleRoyalePlaylist.IsMatch(playlist);

    /// <summary>
    /// True when the match counts. Matches saved by versions before 1.5 have no map: their playlist decides (they were
    /// all played this season, the tool did not exist before).
    /// </summary>
    public static bool Counts(MatchRecord m) => !m.IsCustomMatch && IsBattleRoyalePlaylist(m.Playlist) && (m.Map == null || IsSeasonMap(m.Map));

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
