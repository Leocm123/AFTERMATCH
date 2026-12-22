namespace ChestCounter;

/// <summary>
/// The sprites of the season (the game's "Spritedeck"), for the collection book of the Elementals tab, look by look
/// like the game keeps them: collected (extracted at least once, in any season) and mastered (level 5, then extracted).
/// The replays show what was carried and the looks extracted by winning with them; the rest is marked by hand (the
/// levels are not in the replays, nor what was extracted before the counter).
/// </summary>
public static class SpriteCatalog
{
    /// <summary>
    /// One sprite: its codename in the replays ("ESD_KnightSprite_..." -> "Knight", the sprite's "Item ID" on the
    /// Fortnite wiki), from when it can be found, its rarity (rare, epic, legendary, mythic), where it comes from (new
    /// this season: "infinite"; back from the vault: "original" for the first sprites, "runners" for the Runners
    /// season's, "hunters" for the Treasure Hunters season's), its looks (the variant keys of <see cref="Sprites.Canon"/>, as the wiki lists them) and its ability.
    /// </summary>
    public sealed record Entry(string Kind, DateTime FromUtc, string Rarity, string Origin, string[] Looks, string Fr, string En, string Es, string Pt)
    {
        public string Ability => L.T(Fr, En, Es, Pt);
        public bool New => Origin == "infinite";
        /// <summary>When it leaves the game before the season's end (the calendar's "Leaving"), null when it stays.</summary>
        public DateTime? UntilUtc { get; init; }
        /// <summary>Looks out later than the sprite (a new look for all of them: Frozen on December 24).</summary>
        public IReadOnlyDictionary<string, DateTime>? LookFrom { get; init; }
        public DateTime LookFromUtc(string look) => LookFrom != null && LookFrom.TryGetValue(look, out var d) ? d : FromUtc;
    }

    /// <summary>The season these sprites belong to (<see cref="GameModes.Seasons"/>).</summary>
    public const string SeasonId = "inf1";

    private static readonly DateTime Launch = new(2026, 12, 6, 0, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime Dec12 = new(2026, 12, 12, 14, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime Dec17 = new(2026, 12, 17, 12, 0, 0, DateTimeKind.Utc);
    // The game's sprite calendar (the Spritedeck's, December 2026): the days its changes come, at the 14:00 UTC update.
    private static readonly DateTime Dec24 = new(2026, 12, 24, 14, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime Jan8 = new(2027, 1, 8, 14, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime Jan9 = new(2027, 1, 9, 14, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime Jan14 = new(2027, 1, 14, 14, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime Jan21 = new(2027, 1, 21, 14, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime Feb4 = new(2027, 2, 4, 14, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime Feb11 = new(2027, 2, 11, 14, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime Feb18 = new(2027, 2, 18, 14, 0, 0, DateTimeKind.Utc);
    /// <summary>The season's end, when every sprite leaves (the calendar's last day).</summary>
    public static readonly DateTime SeasonEnd = new(2027, 3, 4, 14, 0, 0, DateTimeKind.Utc);
    /// <summary>Coming back this season, date not announced yet: shown "coming soon" without a date, out of the totals.</summary>
    private static readonly DateTime Unannounced = DateTime.MaxValue;

    // The looks: the new sprites' plain, Infinite and Frozen ones (Frozen out on December 24, Nox's first); the returning
    // ones' Gold, Gummy, Galaxy and Holofoil.
    private static readonly string[] NewLooks = { "A", "I", "Frozen" };
    private static readonly IReadOnlyDictionary<string, DateTime> FrozenLater = new Dictionary<string, DateTime> { ["Frozen"] = Dec24 };
    private static readonly string[] ClassicLooks = { "A", "Gold", "Candy", "Galaxy", "Holofoil" };
    // The Treasure Hunters sprites' looks: plain, Gold ("LiquidGold" in the replays), Fortune ("Jeweled") and Cursed.
    private static readonly string[] HunterLooks = { "A", "LiquidGold", "Jeweled", "Cursed" };
    // The Override season's (C7T4) looks: plain, Gold, Cheat Master, Loot Hacker, Bounty Hunter ("Reaper" on Sprite
    // Trading) and Trick or Treat.
    private static readonly string[] OverrideLooks = { "A", "Gold", "Cheatmaster", "LootHacker", "Reaper", "TrickTreat" };

    /// <summary>
    /// What the calendar shows that the catalog does not hold yet: new sprites still secret (how many, their looks each)
    /// and a new look for every sprite, its name not given.
    /// </summary>
    private static readonly (DateTime At, int NewSprites, int Looks, bool NewLook)[] Secret =
    {
        (Jan8, 3, 3, false),
        (Jan14, 0, 0, true),
        (Jan21, 2, 4, false),
        (Feb11, 0, 0, true),
        (Feb18, 1, 5, false),
    };

    /// <summary>The rarities, in the game's order, with their colors.</summary>
    public static readonly (string Id, string Color)[] Rarities =
    {
        ("rare", "#3d8fe0"), ("epic", "#a14ee0"), ("legendary", "#e8921e"), ("mythic", "#d8b02c"),
    };

    public static string RarityName(string rarity) => rarity switch
    {
        "rare" => L.T("Rare", "Rare", "Raro", "Raro"),
        "epic" => L.T("Épique", "Epic", "Épico", "Épico"),
        "legendary" => L.T("Légendaire", "Legendary", "Legendario", "Lendário"),
        "secret" => L.T("Secret", "Secret", "Secreto", "Secreto"),
        _ => L.T("Mythique", "Mythic", "Mítico", "Mítico"),
    };

    /// <summary>The tags of where a sprite comes from, as the game's Spritedeck and fortniteking.com show them.</summary>
    public static string OriginName(string origin) => origin switch
    {
        "infinite" => L.T("Fortnite Infini", "Fortnite Infinite", "Fortnite: Infinito", "Fortnite Infinito"),
        "secret" => L.T("Vu dans tes replays", "Seen in your replays", "Visto en tus repeticiones", "Visto nos seus replays"),
        _ => L.T("Retour du coffre", "Unvaulted", "Regresan", "Direto do cofre"),
    };

    public static string? OriginSeason(string origin) => origin switch
    {
        "original" => L.T("Esprits originaux", "Original Sprites", "Espíritus originales", "Elementais originais"),
        "runners" => L.T("Runners", "Runners", "Fugitivos", "No Corre"),
        "hunters" => L.T("Chasseurs de trésors", "Treasure Hunters", "Cazadores de tesoros", "Caçadores de Tesouro"),
        "override" => L.T("Override", "Override", "Override", "Assuma o Controle"),
        _ => null,
    };

    /// <summary>
    /// Fortnite Infinite season 1: the new sprites (10 at launch, 4 more at Winterfest) and the ones back from earlier seasons, with when they come back
    /// (the season's release calendar), in the order of the game's Spritedeck (by rarity). The rarities and the origins
    /// are the ones of fortniteking.com's collection book; the abilities are summed up from the season's guides.
    /// </summary>
    private static readonly Entry[] Listed =
    {
        new("Water", Launch, "rare", "original", new[] { "A", "Gold", "Candy", "Galaxy", "Holofoil", "Quack", "Gem" },
            "Recharge le bouclier dans l'eau, pour vous et l'équipe proche.",
            "Refills shield in water, for you and your squad nearby.",
            "Recarga el escudo en el agua, para ti y tu equipo cercano.",
            "Recupera escudo na água, para você e o esquadrão perto.") { UntilUtc = Jan8 },
        new("Bookwyrm", Launch, "rare", "infinite", NewLooks,
            "Les autres esprits de l'inventaire gagnent une part de votre XP.",
            "Your other sprites get a share of the sprite XP you earn.",
            "Tus otros espíritus ganan parte de tu PX de espíritu.",
            "Os outros elementais do inventário ganham parte do EXP que você ganha."),
        new("Triage", Launch, "rare", "infinite", NewLooks,
            "Les soins rendent plus de santé et de bouclier.",
            "Healing items restore more health and shield.",
            "Las curas restauran más salud y escudo.",
            "Itens de cura restauram mais vida e escudo."),
        new("Motorhead", Launch, "rare", "infinite", NewLooks,
            "Véhicules plus résistants, qui consomment moins de carburant.",
            "Vehicles get more health and use fuel more slowly.",
            "Vehículos con más vida que gastan menos combustible.",
            "Veículos com mais vida, gastando menos combustível."),
        new("Ghost", Launch, "epic", "runners", ClassicLooks,
            "Camouflage après un rechargement.",
            "Cloaks you after you reload.",
            "Te camufla después de recargar.",
            "Fica camuflado depois de recarregar.") { UntilUtc = Jan8 },
        new("Burdee", Launch, "epic", "infinite", NewLooks,
            "Les alliés proches reçoivent une part des soins que vous utilisez.",
            "Nearby allies get a share of the healing items you use.",
            "Los aliados cercanos reciben parte de las curas que usas.",
            "Aliados perto recebem parte das curas que você usa."),
        new("Knight", Launch, "epic", "infinite", NewLooks,
            "Quand le bouclier casse, une mini bulle de bouclier apparaît.",
            "When your shield breaks, a small Shield Bubble spawns on you.",
            "Cuando se rompe el escudo, aparece una mini burbuja de escudo.",
            "Quando o escudo quebra, surge uma mini bolha de escudo em você."),
        new("Forageable", Launch, "epic", "infinite", NewLooks,
            "De la nourriture dans les conteneurs fouillés ; elle soigne plus.",
            "Food turns up in looted containers, and food heals more.",
            "Aparece comida en los contenedores saqueados y cura más.",
            "Comida aparece nos contêineres saqueados, e a comida cura mais."),
        new("Commando", Launch, "legendary", "infinite", NewLooks,
            "Des munitions à chaque niveau ; au max, chaque élimination en donne.",
            "Ammo at each level-up; at max level, every elimination gives ammo.",
            "Munición en cada nivel; al máximo, cada eliminación da munición.",
            "Munição a cada nível; no máximo, cada eliminação dá munição."),
        new("Assassin", Launch, "legendary", "infinite", NewLooks,
            "Accroupi quelques secondes : camouflage, plus long à chaque niveau.",
            "Crouch for a few seconds to cloak, longer at each level.",
            "Agáchate unos segundos para camuflarte, más tiempo en cada nivel.",
            "Agache por alguns segundos para ficar camuflado, por mais tempo a cada nível."),
        // Frozen Nox: a reward of the Sprite Mastery track (12 sprites mastered), out since Winterfest (v44.10), before
        // the other sprites' Frozen looks (December 24). Picture: Sprite Trading's (2.0.21).
        new("Nox", Launch, "legendary", "infinite", new[] { "A", "I", "Special", "Frozen" },
            "Réduit les temps de recharge, un peu plus à chaque niveau.",
            "Shortens cooldowns and recharge times, more at each level.",
            "Reduce los tiempos de recarga, más en cada nivel.",
            "Diminui o tempo de recarga das habilidades, mais a cada nível."),
        new("Peely", Launch, "legendary", "runners", ClassicLooks,
            "Repère les joueurs proches qui ont des esprits rares, mais vous révèle à eux.",
            "Pings nearby players carrying rare sprites, but shows you to them too.",
            "Marca a jugadores cercanos con espíritus raros, pero te revela a ellos.",
            "Marca jogadores perto com elementais raros, mas também revela você a eles.") { UntilUtc = Jan8 },
        new("Infinity", Launch, "mythic", "infinite", NewLooks,
            "Au niveau max, en tant qu'Infini : deux objets de rareté Infini. Éliminer un Infini le monte au max et l'extrait.",
            "At max level, as an Infinite: carry two Infinite-rarity items. Eliminating an Infinite maxes it and extracts it.",
            "Al nivel máximo, como Infinito: dos objetos de rareza Infinito. Eliminar a un Infinito lo sube al máximo y lo extrae.",
            "No nível máximo, como Infinito: carrega dois itens de raridade Infinito. Eliminar um Infinito o leva ao máximo e o extrai."),
        new("Air", Dec12, "rare", "original", ClassicLooks,
            "Sprint plus rapide, sauts plus hauts, pas de dégâts de chute.",
            "Faster sprint, higher jumps, no fall damage.",
            "Sprint más rápido, saltos más altos, sin daño por caída.",
            "Corrida mais rápida, pulos mais altos, sem dano de queda.") { UntilUtc = Jan8 },
        new("Drifter", Dec12, "epic", "runners", new[] { "A", "Gold", "Candy", "Galaxy", "Gem" },
            "Une charge de Shock Rock après assez de dégâts infligés (il en faut moins à chaque niveau).",
            "A Shock Rock charge after dealing enough damage to enemies (less damage needed at each level).",
            "Una carga de Shock Rock al causar suficiente daño (hace falta menos en cada nivel).",
            "Ganha uma carga de Pedra de Choque ao causar dano suficiente a inimigos (menos dano a cada nível).") { UntilUtc = Jan8 },
        new("Seven", Dec12, "legendary", "runners", ClassicLooks,
            "Montre les pas des ennemis à toute l'équipe.",
            "Shows enemy footsteps to your whole squad.",
            "Muestra los pasos de los enemigos a todo tu equipo.",
            "Mostra os passos dos inimigos para o esquadrão todo.") { UntilUtc = Jan8 },
        new("ZeroPoint", Dec12, "mythic", "runners", new[] { "A", "Gold", "Candy", "Galaxy", "Holofoil", "Gem", "Quack", "Cube" },
            "Une mini bulle de bouclier quand vous vous soignez, plus longue à chaque niveau.",
            "A small Shield Bubble spawns when you heal yourself, longer at each level.",
            "Una mini burbuja de escudo al curarte, más larga en cada nivel.",
            "Gera uma Minibolha de Proteção quando você usa cura em si mesmo, por mais tempo a cada nível.") { UntilUtc = Jan8 },
        // Winterfest (v44.10): 4 new sprites, plain and Infinite (their Frozen looks come on December 24). Codenames from
        // a replay with Snowbud, Chiri and Pepp; Glitch's is its English name (Sprite Trading's codenames, December 20).
        // Rarities: the colors of Epic's Winterfest picture (Pepp rare, Chiri epic, Snowbud legendary, Glitch mythic), as
        // Game Rant, fortnite.gg and Sprite Checklist also give them. Pictures: Sprite Checklist's (2.0.18; the first ones
        // came from Game Rant and Epic's Winterfest art); the Frozen ones Sprite Trading's (2.0.23).
        new("Habanero", Dec17, "rare", "infinite", NewLooks,
            "Sprinter donne l'effet du Piment pendant quelques secondes ; recharge plus courte à chaque niveau.",
            "Sprinting gives you the Spicy Pepper effect for a few seconds; shorter cooldown at each level.",
            "Esprintar te da el efecto del Pimiento unos segundos; menos recarga en cada nivel.",
            "Correr dá o efeito da Pimenta por alguns segundos; recarga menor a cada nível."),
        new("Cheer", Dec17, "epic", "infinite", NewLooks,
            "Réanimations plus rapides, des alliés comme de vous, plus à chaque niveau.",
            "Faster revives, of your teammates and of you, faster at each level.",
            "Reanimaciones más rápidas, de tus aliados y tuyas, más en cada nivel.",
            "Reanima aliados mais rápido e é reanimado mais rápido, mais a cada nível."),
        new("Glitch", Dec17, "mythic", "infinite", NewLooks,
            "Améliore un objet au hasard de l'inventaire à chaque niveau.",
            "Upgrades a random item in your inventory at each level-up.",
            "Mejora un objeto al azar del inventario en cada nivel.",
            "Melhora um item aleatório do inventário a cada nível."),
        new("Snowman", Dec17, "legendary", "infinite", NewLooks,
            "De la glace aux pieds : glissades plus rapides, encore plus à chaque niveau.",
            "Ice on your feet: faster slides, faster at each level.",
            "Hielo en los pies: te deslizas más rápido, más en cada nivel.",
            "Gelo nos pés: desliza mais rápido, e mais a cada nível."),
        // Coming back from the Treasure Hunters season (C7T7 in the game's calendar): 6 sprites, with their looks of then
        // (Gold, Fortune, Cursed; Sweet Dreams and Zee plain only), 5 on February 4 and Zee on February 18, as the game's
        // sprite calendar shows them. Rarities and abilities: Sprite Checklist and the guides of that season.
        new("PeelyBone", Feb4, "rare", "hunters", HunterLooks,
            "Marque les éliminations sur la carte ; portée plus grande à chaque niveau.",
            "Marks eliminations on the map; wider range at each level.",
            "Marca las eliminaciones en el mapa; más alcance en cada nivel.",
            "Marca as eliminações no mapa; alcance maior a cada nível."),
        new("BarrelOfFish", Feb4, "rare", "hunters", HunterLooks,
            "Sprinter dans l'eau use moins d'endurance ; la Gifle au niveau max.",
            "Sprinting in water drains less stamina; Slap at max level.",
            "Esprintar en el agua gasta menos aguante; Bofetada en el nivel máximo.",
            "Correr na água gasta menos fôlego; ganha o efeito Slap no nível máximo."),
        new("TreasureChest", Feb4, "epic", "hunters", HunterLooks,
            "Plus de chances de meilleur butin dans les coffres à chaque niveau ; pas de dégâts de chute.",
            "More chance of better loot from chests at each level; no fall damage.",
            "Más probabilidad de mejor botín en los cofres en cada nivel; sin daño por caída.",
            "Mais chance de itens melhores nos baús a cada nível; sem dano de queda."),
        new("Squibbly", Feb4, "epic", "hunters", HunterLooks,
            "Sauter dans un point de pêche attrape un poisson et donne du butin en plus, meilleur à chaque niveau.",
            "Jumping into a fishing hole catches a fish and gives extra loot, better at each level.",
            "Saltar a un punto de pesca atrapa un pez y da botín extra, mejor en cada nivel.",
            "Pular num ponto de pesca pega um peixe e dá itens extras, melhores a cada nível."),
        new("StarLight", Feb4, "mythic", "hunters", new[] { "A" },
            "Un objet au hasard à chaque niveau ; une gerbe de butin mythique au niveau max.",
            "A random item at each level; a burst of Mythic loot at max level.",
            "Un objeto al azar en cada nivel; una lluvia de botín mítico en el nivel máximo.",
            "Um item aleatório a cada nível; uma chuva de itens míticos no nível máximo."),
        new("YortMelee", Feb18, "mythic", "hunters", new[] { "A" },
            "Des charges de ruée du Point Zéro qui se rechargent ; plus de charges et recharge plus courte à chaque niveau.",
            "Recharging Zero Point dash charges; more charges and faster recharge at each level.",
            "Cargas de impulso del Punto Cero que se recargan; más cargas y menos recarga en cada nivel.",
            "Cargas de avanço do Ponto Zero que recarregam; mais cargas e recarga menor a cada nível."),
        // Coming back from the Override season (C7T4) on January 9, leaving on February 4: 7 sprites, as the game's sprite
        // calendar shows them. Codenames, rarities and pictures: Sprite Trading's (its "winnera"... are Epic's codenames,
        // as its "infinity", "habanero"... are); names and abilities: fortniteking.com's.
        new("Klombo", Jan9, "mythic", "override", new[] { "A", "Gold", "Cheatmaster", "LootHacker", "Reaper", "TrickTreat", "Quack" },
            "Donne des objets au hasard à chaque niveau, et ne monte qu'en consommant des objets ; meilleurs objets à chaque niveau.",
            "Gives random items at each level, and only levels up by consuming items; better items at each level.",
            "Da objetos al azar en cada nivel, y solo sube consumiendo objetos; mejores objetos en cada nivel.",
            "Dá itens aleatórios a cada nível, e só sobe de nível consumindo itens; itens melhores a cada nível.") { UntilUtc = Feb4 },
        new("Jackrabbit", Jan9, "legendary", "override", OverrideLooks,
            "Un saut de plus en l'air ; recharge plus courte à chaque niveau.",
            "An extra jump in the air; shorter cooldown at each level.",
            "Un salto extra en el aire; menos recarga en cada nivel.",
            "Um pulo extra no ar; recarga menor a cada nível.") { UntilUtc = Feb4 },
        new("WinnerB", Jan9, "legendary", "override", OverrideLooks,
            "Marque régulièrement les ennemis autour de toi, plus souvent et plus loin à chaque niveau.",
            "Marks the enemies around you every so often, more often and wider at each level.",
            "Marca cada cierto tiempo a los enemigos cercanos, más a menudo y más lejos en cada nivel.",
            "Marca de tempos em tempos os inimigos ao seu redor, com mais frequência e alcance a cada nível.") { UntilUtc = Feb4 },
        new("WinnerA", Jan9, "epic", "override", OverrideLooks,
            "Saute juste après l'atterrissage pour un Super Saut, s'il reste des charges.",
            "Jump right after landing for a Super Jump, while charges are left.",
            "Salta justo después de aterrizar para un Súper Salto, si quedan cargas.",
            "Pule logo depois de aterrissar para dar um Super Pulo, se ainda houver cargas.") { UntilUtc = Feb4 },
        new("WinnerE", Jan9, "epic", "override", OverrideLooks,
            "Une chance de lâcher des abeilles là où touchent tes tirs à longue portée.",
            "A chance to release bees where your long-range shots hit.",
            "Probabilidad de soltar abejas donde aciertan tus disparos de largo alcance.",
            "Chance de soltar abelhas onde seus tiros de longo alcance acertam.") { UntilUtc = Feb4 },
        new("8Bit", Jan9, "rare", "override", OverrideLooks,
            "Place un Fusil à pompe 8-Bit dans ton premier coffre, avec un multiplicateur de score.",
            "Puts an 8-Bit Shotgun in your first chest, with a score multiplier.",
            "Pone una Escopeta 8-Bit en tu primer cofre, con multiplicador de puntuación.",
            "Coloca uma Escopeta 8-Bit no seu primeiro baú, com multiplicador de pontuação.") { UntilUtc = Feb4 },
        new("WinnerC", Jan9, "rare", "override", OverrideLooks,
            "Surcharge après un consommable, plus longue à chaque niveau.",
            "Overdrive after using a consumable, longer at each level.",
            "Sobrecarga tras usar un consumible, más larga en cada nivel.",
            "Sobrecarga depois de usar um consumível, por mais tempo a cada nível.") { UntilUtc = Feb4 },
    };

    /// <summary>The season's sprites: the list above, the new ones' Frozen look out on December 24 (Nox's since Winterfest).</summary>
    public static readonly Entry[] Season = Listed.Select(e => ReferenceEquals(e.Looks, NewLooks) ? e with { LookFrom = FrozenLater } : e).ToArray();

    /// <summary>The key 1.26.0 gave a sprite whose codename was not known yet (its name), for the marks made then.</summary>
    public static string? OldKind(string kind) => kind switch
    {
        "Infinity" => "Fin",
        "Assassin" => "Dirk",
        _ => null,
    };

    /// <summary>
    /// The looks of a sprite that can be collected now (none before it comes back, nor a look out later); for a secret
    /// sprite seen in the replays (<see cref="Revealed"/>), the looks seen.
    /// </summary>
    public static string[] LooksOutNow(string kind, IEnumerable<MatchRecord>? matches = null) =>
        Season.FirstOrDefault(e => e.Kind.Equals(kind, StringComparison.OrdinalIgnoreCase)) is { } e
            ? e.FromUtc <= DateTime.UtcNow ? e.Looks.Where(l => e.LookFromUtc(l) <= DateTime.UtcNow).ToArray() : Array.Empty<string>()
            : matches != null && Revealed(matches).FirstOrDefault(r => r.Kind.Equals(kind, StringComparison.OrdinalIgnoreCase)) is { } r ? r.Looks : Array.Empty<string>();

    /// <summary>
    /// The calendar's secret sprites seen in the replays: a sprite the catalog does not know, carried in a match after
    /// the first secret one came out, as an entry of its own (its codename, its looks seen, the day of the secret slot it
    /// fills, in the order they were first seen), until the next version names it. No more than the slots out so far.
    /// </summary>
    public static List<Entry> Revealed(IEnumerable<MatchRecord> matches, DateTime? at = null)
    {
        var now = at ?? DateTime.UtcNow;
        var slots = Secret.Where(s => s.NewSprites > 0 && s.At <= now).SelectMany(s => Enumerable.Repeat(s.At, s.NewSprites)).ToList();
        if (slots.Count == 0) return new();
        var seen = new Dictionary<string, (DateTime First, List<string> Looks)>(StringComparer.OrdinalIgnoreCase);
        foreach (var m in matches)
        {
            var when = m.MatchStartUtc ?? m.AnalyzedAtUtc;
            if (m.Sprites is not { Count: > 0 } || when < slots[0]) continue;
            foreach (var s in m.Sprites)
            {
                var (kind, look) = Sprites.Parse(s.Id);
                if (Season.Any(e => e.Kind.Equals(kind, StringComparison.OrdinalIgnoreCase)) || Sprites.Named(kind)) continue;
                if (!seen.TryGetValue(kind, out var v)) seen[kind] = v = (when, new());
                else if (when < v.First) seen[kind] = v = (when, v.Looks);
                if (!v.Looks.Contains(look)) v.Looks.Add(look);
            }
        }
        return seen.OrderBy(x => x.Value.First).Take(slots.Count).Select((x, i) => new Entry(x.Key, slots[i], "secret", "secret",
                x.Value.Looks.OrderBy(l => l == "A" ? 0 : 1).ThenBy(l => l, StringComparer.Ordinal).ToArray(),
                "Esprit secret du calendrier, vu dans tes replays : son nom et son pouvoir arrivent dans la prochaine version.",
                "The calendar's secret sprite, seen in your replays: its name and ability come in the next version.",
                "Espíritu secreto del calendario, visto en tus repeticiones: su nombre y habilidad llegan en la próxima versión.",
                "Elemental secreto do calendário, visto nos seus replays: o nome e a habilidade chegam na próxima versão."))
            .ToList();
    }

    /// <summary>The collection book for a view, or null when the view does not hold this season (an earlier season).</summary>
    public static object? Collection(TrackerData data, DateTime? at = null)
    {
        if (data.SeasonId != "all" && data.SeasonId != SeasonId)
        {
            return null;
        }
        // Every season of the profile: a sprite back from the vault keeps the looks extracted when it was out before.
        var matches = data.ProfileMatches.Where(m => m.Sprites is { Count: > 0 }).ToList();
        var now = at ?? DateTime.UtcNow;
        var revealed = Revealed(matches, now);
        var cards = Season.Concat(revealed).Select(e =>
        {
            var carried = new Dictionary<string, HashSet<string>>(); // look -> matches
            var won = new Dictionary<string, DateTime>(); // look -> first Victory Royale with it at the end
            var lastWon = new Dictionary<string, DateTime>(); // look -> latest one
            var inMatches = new HashSet<string>();
            var seconds = 0.0;
            foreach (var m in matches)
            {
                var spans = m.Sprites!.Select(s => (Span: s, Id: Sprites.Parse(s.Id)))
                    .Where(s => s.Id.Kind.Equals(e.Kind, StringComparison.OrdinalIgnoreCase)).ToList();
                if (spans.Count == 0) continue;
                inMatches.Add(m.SessionId);
                // A Victory Royale extracts the sprite carried at the end.
                var end = m.DurationSeconds ?? m.Sprites!.Max(s => s.To);
                foreach (var (s, id) in spans)
                {
                    (carried.TryGetValue(id.Variant, out var set) ? set : carried[id.Variant] = new()).Add(m.SessionId);
                    seconds += Math.Max(0, s.To - s.From);
                    var when = m.MatchStartUtc ?? m.AnalyzedAtUtc;
                    if (m.Placement == 1 && s.To >= end - 3)
                    {
                        if (!won.TryGetValue(id.Variant, out var first) || when < first) won[id.Variant] = when;
                        if (!lastWon.TryGetValue(id.Variant, out var last) || when > last) lastWon[id.Variant] = when;
                    }
                }
            }
            var mark = data.SpriteMarks.GetValueOrDefault(e.Kind) ?? (OldKind(e.Kind) is { } old ? data.SpriteMarks.GetValueOrDefault(old) : null);
            var available = e.FromUtc <= now;
            // Every look of the sprite (the plain one, Infinite, Gold...); a look the list does not have (one more of
            // the game) is added once seen.
            var looks = e.Looks.Concat(carried.Keys.Where(k => !e.Looks.Contains(k))).Select(k =>
            {
                // Ticked by a Victory Royale, unless unticked by hand after it (the game did not give it).
                var auto = won.TryGetValue(k, out var date)
                    && !(mark?.Unticked.TryGetValue(k, out var unticked) == true && lastWon[k] <= unticked);
                var collected = auto || mark?.Collected.Contains(k) == true || mark?.Masters.Contains(k) == true;
                // A look out later than the sprite (Frozen on December 24): locked until then, out of the totals.
                var lookFrom = e.Looks.Contains(k) ? e.LookFromUtc(k) : e.FromUtc;
                var soon = available && lookFrom > now;
                return new
                {
                    key = k,
                    soon,
                    from = soon ? L.Shown(lookFrom).ToString("dd/MM", L.Culture) : null,
                    // Where the look shows in "Coming soon", by date.
                    fromLong = soon ? L.Shown(lookFrom).ToString("d", L.Culture) : null,
                    fromKey = soon ? lookFrom.ToString("yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture) : null,
                    name = Sprites.LookName(k, e.Kind),
                    img = Sprites.Image(e.Kind, k),
                    collected,
                    auto,
                    autoDate = auto ? L.Shown(date).ToString("dd/MM", L.Culture) : null,
                    mastered = mark?.Masters.Contains(k) == true,
                    carried = carried.GetValueOrDefault(k)?.Count ?? 0,
                };
            }).ToList();
            var best = looks.FirstOrDefault(l => l.mastered) ?? looks.FirstOrDefault(l => l.collected);
            return new
            {
                kind = e.Kind,
                name = Sprites.KindName(e.Kind),
                img = Sprites.Image(e.Kind, best?.key ?? "A"),
                ability = e.Ability,
                rarity = e.Rarity,
                rarityName = RarityName(e.Rarity),
                origin = e.Origin,
                originName = OriginName(e.Origin),
                originSeason = OriginSeason(e.Origin),
                isNew = e.New,
                available,
                from = e.FromUtc == Unannounced ? null : L.Shown(e.FromUtc).ToString("dd/MM", L.Culture),
                fromLong = e.FromUtc == Unannounced ? null : L.Shown(e.FromUtc).ToString("d", L.Culture),
                fromKey = e.FromUtc == Unannounced ? null : e.FromUtc.ToString("yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture),
                // Leaving before the season ends (the calendar's "Leaving"): until then, or gone since.
                until = e.UntilUtc is { } until ? L.Shown(until).ToString("dd/MM", L.Culture) : null,
                gone = e.UntilUtc <= now,
                matches = inMatches.Count,
                minutes = Math.Round(seconds / 60, 1),
                looks,
                outLooks = looks.Count(l => !l.soon),
                collected = looks.Count(l => l.collected && !l.soon),
                mastered = looks.Count(l => l.mastered && !l.soon),
                wish = mark?.Wish == true,
            };
        }).ToList();
        var outNow = cards.Where(c => c.available).ToList();
        var forms = outNow.Sum(c => c.outLooks);
        var collectedForms = outNow.Sum(c => c.collected);
        return new
        {
            cards,
            forms,
            collected = collectedForms,
            mastered = outNow.Sum(c => c.mastered),
            percent = forms == 0 ? 0 : (int)Math.Floor(100.0 * collectedForms / forms),
            sprites = outNow.Count,
            wishes = cards.Count(c => c.wish),
            rarities = Rarities.Select(r => new
            {
                id = r.Id,
                name = RarityName(r.Id),
                color = r.Color,
                collected = outNow.Where(c => c.rarity == r.Id).Sum(c => c.collected),
                forms = outNow.Where(c => c.rarity == r.Id).Sum(c => c.outLooks),
            }).ToList(),
            upcoming = Upcoming(matches, revealed.Count, now),
            calendar = Calendar(now),
        };
    }

    /// <summary>
    /// What "Coming soon" shows besides the sprites: a look out later for several sprites (Frozen on December 24, one
    /// card with them all, as the game shows it), the secret sprites (one "?" card each, with its looks) and the secret
    /// looks for every sprite. Once out, a secret stays until the replays show it: a sprite seen fills its slot
    /// (<see cref="Revealed"/>), a look seen goes on the card of its sprite by itself.
    /// </summary>
    private static List<object> Upcoming(List<MatchRecord> matches, int revealed, DateTime now)
    {
        string Long(DateTime d) => L.Shown(d).ToString("d", L.Culture);
        string Key(DateTime d) => d.ToString("yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture);
        var list = new List<object>();
        foreach (var g in Season.Where(e => e.FromUtc <= now).SelectMany(e => e.Looks.Where(l => e.LookFromUtc(l) > now).Select(l => (e, l, At: e.LookFromUtc(l))))
            .GroupBy(x => (x.At, x.l)))
        {
            list.Add(new
            {
                type = "look", fromLong = Long(g.Key.At), fromKey = Key(g.Key.At), @out = false, forms = 0,
                name = Sprites.LookName(g.Key.l),
                tiles = g.Select(x => new { name = Sprites.KindName(x.e.Kind), img = Sprites.Image(x.e.Kind, x.l), rarity = x.e.Rarity }).ToList(),
            });
        }
        var slot = 0;
        foreach (var s in Secret)
        {
            for (var i = 0; i < s.NewSprites; i++, slot++)
            {
                if (s.At <= now && slot < revealed) continue;
                list.Add(new { type = "sprite", fromLong = Long(s.At), fromKey = Key(s.At), @out = s.At <= now, forms = s.Looks });
            }
            // A secret look out: seen once a sprite of the catalog shows a look it does not list, in a match since.
            if (s.NewLook && !(s.At <= now && matches.Any(m => (m.MatchStartUtc ?? m.AnalyzedAtUtc) >= s.At && m.Sprites!.Any(sp => NewLookSeen(sp.Id)))))
            {
                list.Add(new { type = "secretLook", fromLong = Long(s.At), fromKey = Key(s.At), @out = s.At <= now, forms = 0 });
            }
        }
        return list;
    }

    // Only the season's own sprites, whose looks the replays already showed (the returning ones' look names in the
    // replays are not all known), and not their Frozen look (its name in the replays not seen yet either).
    private static bool NewLookSeen(string id)
    {
        var (kind, look) = Sprites.Parse(id);
        return Season.FirstOrDefault(e => e.Kind.Equals(kind, StringComparison.OrdinalIgnoreCase)) is { New: true } e
            && !e.Looks.Contains(look) && look != "Special" && !look.Contains("frozen", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// The season's sprite calendar, as the game shows it, day by day: the sprites coming in (the ones back from the
    /// vault at launch, then everyone), the looks out later, the sprites leaving, what is still secret and the end.
    /// </summary>
    private static List<object> Calendar(DateTime now)
    {
        var days = new SortedDictionary<DateTime, List<(string Label, string Text)>>();
        void Add(DateTime at, string label, string text) =>
            (days.TryGetValue(at, out var list) ? list : days[at] = new()).Add((label, text));
        string Names(IEnumerable<Entry> es) => string.Join(", ", es.Select(e => Sprites.KindName(e.Kind)));
        var inLabel = L.T("Arrivent", "In", "Llegan", "Entram");
        foreach (var g in Season.Where(e => e.FromUtc != Unannounced && !(e.New && e.FromUtc == Launch)).GroupBy(e => e.FromUtc))
        {
            var forms = g.Sum(e => e.Looks.Count(l => e.LookFromUtc(l) == e.FromUtc));
            Add(g.Key, inLabel, Names(g) + " · " + string.Format(forms == 1 ? L.T("{0} forme", "{0} form", "{0} forma", "{0} forma") : L.T("{0} formes", "{0} forms", "{0} formas", "{0} formas"), forms));
        }
        var lookLabel = L.T("Nouvelle forme", "New look", "Nueva forma", "Nova variante");
        foreach (var g in Season.SelectMany(e => e.Looks.Where(l => e.LookFromUtc(l) > e.FromUtc).Select(l => (e, l, At: e.LookFromUtc(l)))).GroupBy(x => (x.At, x.l)))
        {
            var n = g.Count();
            Add(g.Key.At, lookLabel, Sprites.LookName(g.Key.l) + " · " + string.Format(n == 1 ? L.T("{0} esprit", "{0} sprite", "{0} espíritu", "{0} elemental") : L.T("{0} esprits", "{0} sprites", "{0} espíritus", "{0} elementais"), n));
        }
        foreach (var g in Season.Where(e => e.UntilUtc != null).GroupBy(e => e.UntilUtc!.Value))
        {
            Add(g.Key, L.T("Partent", "Out", "Salen", "Saem"), Names(g));
        }
        foreach (var s in Secret)
        {
            if (s.NewSprites > 0)
            {
                Add(s.At, L.T("Nouveaux", "New", "Nuevos", "Novos"), string.Format(s.NewSprites == 1
                    ? L.T("{0} esprit secret, {1} formes", "{0} secret sprite, {1} looks", "{0} espíritu secreto, {1} formas", "{0} elemental secreto, {1} formas")
                    : L.T("{0} esprits secrets, {1} formes chacun", "{0} secret sprites, {1} looks each", "{0} espíritus secretos, {1} formas cada uno", "{0} elementais secretos, {1} formas cada"), s.NewSprites, s.Looks));
            }
            if (s.NewLook)
            {
                Add(s.At, lookLabel, L.T("pour tous les esprits, encore secrète", "for every sprite, still secret", "para todos los espíritus, aún secreta", "para todos os elementais, ainda secreta"));
            }
        }
        Add(SeasonEnd, L.T("Fin de saison", "Season ends", "Fin de temporada", "Fim da temporada"), L.T("tous les esprits partent", "every sprite leaves", "salen todos los espíritus", "saem todos os elementais"));
        return days.Select(d => (object)new
        {
            date = L.Shown(d.Key).ToString("dd/MM", L.Culture),
            launch = d.Key == Launch,
            soon = d.Key > now,
            parts = d.Value.Select(p => new { label = p.Label, text = p.Text }).ToList(),
        }).ToList();
    }
}
