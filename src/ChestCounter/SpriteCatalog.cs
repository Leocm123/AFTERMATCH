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
    }

    /// <summary>The season these sprites belong to (<see cref="GameModes.Seasons"/>).</summary>
    public const string SeasonId = "inf1";

    private static readonly DateTime Launch = new(2026, 12, 6, 0, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime Dec12 = new(2026, 12, 12, 14, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime Dec17 = new(2026, 12, 17, 12, 0, 0, DateTimeKind.Utc);
    /// <summary>Coming back this season, date not announced yet: shown "coming soon" without a date, out of the totals.</summary>
    private static readonly DateTime Unannounced = DateTime.MaxValue;

    // The looks: the new sprites' plain and Infinite ones; the returning ones' Gold, Gummy, Galaxy and Holofoil.
    private static readonly string[] NewLooks = { "A", "I" };
    private static readonly string[] ClassicLooks = { "A", "Gold", "Candy", "Galaxy", "Holofoil" };
    // The Treasure Hunters sprites' looks: plain, Gold ("LiquidGold" in the replays), Fortune ("Jeweled") and Cursed.
    private static readonly string[] HunterLooks = { "A", "LiquidGold", "Jeweled", "Cursed" };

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
        _ => L.T("Mythique", "Mythic", "Mítico", "Mítico"),
    };

    /// <summary>The tags of where a sprite comes from, as the game's Spritedeck and fortniteking.com show them.</summary>
    public static string OriginName(string origin) => origin == "infinite"
        ? L.T("Fortnite Infini", "Fortnite Infinite", "Fortnite: Infinito", "Fortnite Infinito")
        : L.T("Retour du coffre", "Unvaulted", "Regresan", "Direto do cofre");

    public static string? OriginSeason(string origin) => origin switch
    {
        "original" => L.T("Esprits originaux", "Original Sprites", "Espíritus originales", "Elementais originais"),
        "runners" => L.T("Runners", "Runners", "Fugitivos", "No Corre"),
        "hunters" => L.T("Chasseurs de trésors", "Treasure Hunters", "Cazadores de tesoros", "Caçadores de Tesouro"),
        _ => null,
    };

    /// <summary>
    /// Fortnite Infinite season 1: the new sprites (10 at launch, 4 more at Winterfest) and the ones back from earlier seasons, with when they come back
    /// (the season's release calendar), in the order of the game's Spritedeck (by rarity). The rarities and the origins
    /// are the ones of fortniteking.com's collection book; the abilities are summed up from the season's guides.
    /// </summary>
    public static readonly Entry[] Season =
    {
        new("Water", Launch, "rare", "original", new[] { "A", "Gold", "Candy", "Galaxy", "Holofoil", "Quack", "Gem" },
            "Recharge le bouclier dans l'eau, pour vous et l'équipe proche.",
            "Refills shield in water, for you and your squad nearby.",
            "Recarga el escudo en el agua, para ti y tu equipo cercano.",
            "Recupera escudo na água, para você e o esquadrão perto."),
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
            "Fica camuflado depois de recarregar."),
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
            "Marca jogadores perto com elementais raros, mas também revela você a eles."),
        new("Infinity", Launch, "mythic", "infinite", NewLooks,
            "Au niveau max, en tant qu'Infini : deux objets de rareté Infini. Éliminer un Infini le monte au max et l'extrait.",
            "At max level, as an Infinite: carry two Infinite-rarity items. Eliminating an Infinite maxes it and extracts it.",
            "Al nivel máximo, como Infinito: dos objetos de rareza Infinito. Eliminar a un Infinito lo sube al máximo y lo extrae.",
            "No nível máximo, como Infinito: carrega dois itens de raridade Infinito. Eliminar um Infinito o leva ao máximo e o extrai."),
        new("Air", Dec12, "rare", "original", ClassicLooks,
            "Sprint plus rapide, sauts plus hauts, pas de dégâts de chute.",
            "Faster sprint, higher jumps, no fall damage.",
            "Sprint más rápido, saltos más altos, sin daño por caída.",
            "Corrida mais rápida, pulos mais altos, sem dano de queda."),
        new("Drifter", Dec12, "epic", "runners", new[] { "A", "Gold", "Candy", "Galaxy", "Gem" },
            "Une charge de Shock Rock après assez de dégâts infligés (il en faut moins à chaque niveau).",
            "A Shock Rock charge after dealing enough damage to enemies (less damage needed at each level).",
            "Una carga de Shock Rock al causar suficiente daño (hace falta menos en cada nivel).",
            "Ganha uma carga de Pedra de Choque ao causar dano suficiente a inimigos (menos dano a cada nível)."),
        new("Seven", Dec12, "legendary", "runners", ClassicLooks,
            "Montre les pas des ennemis à toute l'équipe.",
            "Shows enemy footsteps to your whole squad.",
            "Muestra los pasos de los enemigos a todo tu equipo.",
            "Mostra os passos dos inimigos para o esquadrão todo."),
        new("ZeroPoint", Dec12, "mythic", "runners", new[] { "A", "Gold", "Candy", "Galaxy", "Holofoil", "Gem", "Quack", "Cube" },
            "Une mini bulle de bouclier quand vous vous soignez, plus longue à chaque niveau.",
            "A small Shield Bubble spawns when you heal yourself, longer at each level.",
            "Una mini burbuja de escudo al curarte, más larga en cada nivel.",
            "Gera uma Minibolha de Proteção quando você usa cura em si mesmo, por mais tempo a cada nível."),
        // Winterfest (v44.10): 4 new sprites, plain and Infinite (their Frozen looks come on December 24). Codenames from
        // a replay with Snowbud, Chiri and Pepp; Glitch's is not known yet: its English name stands for it until then
        // (OldKind then keeps the marks). Rarities: the colors of Epic's Winterfest picture (Pepp rare, Chiri epic,
        // Snowbud legendary, Glitch mythic), as Game Rant, fortnite.gg and Sprite Checklist also give them. Pictures:
        // Sprite Checklist's (2.0.18; the first ones came from Game Rant and Epic's Winterfest art).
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
        // Coming back from the Treasure Hunters season: 6 sprites, with their looks of then (Gold, Fortune, Cursed; Sweet
        // Dreams and Zee plain only). Sprite Checklist counts them in the season already (27 sprites, 87 looks: the book's
        // 21 and 69 plus these), but they were not in the game yet on December 18: "coming soon" until they are (then
        // their date here). Rarities and abilities: Sprite Checklist and the guides of that season.
        new("PeelyBone", Unannounced, "rare", "hunters", HunterLooks,
            "Marque les éliminations sur la carte ; portée plus grande à chaque niveau.",
            "Marks eliminations on the map; wider range at each level.",
            "Marca las eliminaciones en el mapa; más alcance en cada nivel.",
            "Marca as eliminações no mapa; alcance maior a cada nível."),
        new("BarrelOfFish", Unannounced, "rare", "hunters", HunterLooks,
            "Sprinter dans l'eau use moins d'endurance ; la Gifle au niveau max.",
            "Sprinting in water drains less stamina; Slap at max level.",
            "Esprintar en el agua gasta menos aguante; Bofetada en el nivel máximo.",
            "Correr na água gasta menos fôlego; ganha o efeito Slap no nível máximo."),
        new("TreasureChest", Unannounced, "epic", "hunters", HunterLooks,
            "Plus de chances de meilleur butin dans les coffres à chaque niveau ; pas de dégâts de chute.",
            "More chance of better loot from chests at each level; no fall damage.",
            "Más probabilidad de mejor botín en los cofres en cada nivel; sin daño por caída.",
            "Mais chance de itens melhores nos baús a cada nível; sem dano de queda."),
        new("Squibbly", Unannounced, "epic", "hunters", HunterLooks,
            "Sauter dans un point de pêche attrape un poisson et donne du butin en plus, meilleur à chaque niveau.",
            "Jumping into a fishing hole catches a fish and gives extra loot, better at each level.",
            "Saltar a un punto de pesca atrapa un pez y da botín extra, mejor en cada nivel.",
            "Pular num ponto de pesca pega um peixe e dá itens extras, melhores a cada nível."),
        new("StarLight", Unannounced, "mythic", "hunters", new[] { "A" },
            "Un objet au hasard à chaque niveau ; une gerbe de butin mythique au niveau max.",
            "A random item at each level; a burst of Mythic loot at max level.",
            "Un objeto al azar en cada nivel; una lluvia de botín mítico en el nivel máximo.",
            "Um item aleatório a cada nível; uma chuva de itens míticos no nível máximo."),
        new("YortMelee", Unannounced, "mythic", "hunters", new[] { "A" },
            "Des charges de ruée du Point Zéro qui se rechargent ; plus de charges et recharge plus courte à chaque niveau.",
            "Recharging Zero Point dash charges; more charges and faster recharge at each level.",
            "Cargas de impulso del Punto Cero que se recargan; más cargas y menos recarga en cada nivel.",
            "Cargas de avanço do Ponto Zero que recarregam; mais cargas e recarga menor a cada nível."),
    };

    /// <summary>The key 1.26.0 gave a sprite whose codename was not known yet (its name), for the marks made then.</summary>
    public static string? OldKind(string kind) => kind switch
    {
        "Infinity" => "Fin",
        "Assassin" => "Dirk",
        _ => null,
    };

    /// <summary>The looks of a sprite that can be collected now (none before it comes back).</summary>
    public static string[] LooksOutNow(string kind) =>
        Season.FirstOrDefault(e => e.Kind.Equals(kind, StringComparison.OrdinalIgnoreCase)) is { } e && e.FromUtc <= DateTime.UtcNow ? e.Looks : Array.Empty<string>();

    /// <summary>The collection book for a view, or null when the view does not hold this season (an earlier season).</summary>
    public static object? Collection(TrackerData data)
    {
        if (data.SeasonId != "all" && data.SeasonId != SeasonId)
        {
            return null;
        }
        // Every season of the profile: a sprite back from the vault keeps the looks extracted when it was out before.
        var matches = data.ProfileMatches.Where(m => m.Sprites is { Count: > 0 }).ToList();
        var now = DateTime.UtcNow;
        var cards = Season.Select(e =>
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
                return new
                {
                    key = k,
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
                matches = inMatches.Count,
                minutes = Math.Round(seconds / 60, 1),
                looks,
                collected = looks.Count(l => l.collected),
                mastered = looks.Count(l => l.mastered),
                wish = mark?.Wish == true,
            };
        }).ToList();
        var outNow = cards.Where(c => c.available).ToList();
        var forms = outNow.Sum(c => c.looks.Count);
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
                forms = outNow.Where(c => c.rarity == r.Id).Sum(c => c.looks.Count),
            }).ToList(),
            // The release calendar of the sprites back from the vault: at launch, then each later date.
            calendar = Season.Where(e => !e.New).GroupBy(e => e.FromUtc).OrderBy(g => g.Key).Select(g => new
            {
                date = g.Key == Unannounced ? null : L.Shown(g.Key).ToString("dd/MM", L.Culture),
                launch = g.Key == Launch,
                soon = g.Key > now,
                names = g.Select(e => Sprites.KindName(e.Kind)).ToList(),
                forms = g.Sum(e => e.Looks.Length),
            }).ToList(),
        };
    }
}
