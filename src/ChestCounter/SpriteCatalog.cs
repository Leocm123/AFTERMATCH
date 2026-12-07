namespace ChestCounter;

/// <summary>
/// The sprites of the season (the game's "Spritedeck"), for the collection of the Elementals tab: what the replays
/// show (carried, extracted by winning with it, its looks) and what the player marks by hand (extracted, mastered:
/// level 5 then extracted, wished). The levels are not in the replays.
/// </summary>
public static class SpriteCatalog
{
    /// <summary>
    /// One sprite: its codename in the replays ("ESD_KnightSprite_..." -> "Knight", the sprite's "Item ID" on the
    /// Fortnite wiki), from when it can be found, new this season or back from an earlier one, its looks (the variant
    /// keys of <see cref="Sprites.Canon"/>, as the wiki lists them) and its ability.
    /// </summary>
    public sealed record Entry(string Kind, DateTime FromUtc, bool New, string[] Looks, string Fr, string En, string Es, string Pt)
    {
        public string Ability => L.T(Fr, En, Es, Pt);
    }

    /// <summary>The season these sprites belong to (<see cref="GameModes.Seasons"/>).</summary>
    public const string SeasonId = "inf1";

    private static readonly DateTime Launch = new(2026, 12, 6, 0, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime Dec12 = new(2026, 12, 12, 14, 0, 0, DateTimeKind.Utc);

    // The looks: the new sprites' plain and Infinite ones; the returning ones' Gold, Gummy, Galaxy and Holofoil.
    private static readonly string[] NewLooks = { "A", "I" };
    private static readonly string[] ClassicLooks = { "A", "Gold", "Candy", "Galaxy", "Holofoil" };

    /// <summary>
    /// Fortnite Infinite season 1: the 10 new sprites, then the ones back from earlier seasons with when they come back
    /// (the season's release calendar). The abilities are summed up from the season's guides.
    /// </summary>
    public static readonly Entry[] Season =
    {
        new("Infinity", Launch, true, NewLooks,
            "Au niveau max, en tant qu'Infini : deux objets de rareté Infini. Éliminer un Infini le monte au max et l'extrait.",
            "At max level, as an Infinite: carry two Infinite-rarity items. Eliminating an Infinite maxes it and extracts it.",
            "Al nivel máximo, como Infinito: dos objetos de rareza Infinito. Eliminar a un Infinito lo sube al máximo y lo extrae.",
            "No nível máximo, como Infinito: carrega dois itens de raridade Infinito. Eliminar um Infinito o leva ao máximo e o extrai."),
        new("Nox", Launch, true, new[] { "A", "I", "Special" },
            "Réduit les temps de recharge, un peu plus à chaque niveau.",
            "Shortens cooldowns and recharge times, more at each level.",
            "Reduce los tiempos de recarga, más en cada nivel.",
            "Diminui o tempo de recarga das habilidades, mais a cada nível."),
        new("Assassin", Launch, true, NewLooks,
            "Accroupi quelques secondes : camouflage, plus long à chaque niveau.",
            "Crouch for a few seconds to cloak, longer at each level.",
            "Agáchate unos segundos para camuflarte, más tiempo en cada nivel.",
            "Agache por alguns segundos para ficar camuflado, por mais tempo a cada nível."),
        new("Commando", Launch, true, NewLooks,
            "Des munitions à chaque niveau ; au max, chaque élimination en donne.",
            "Ammo at each level-up; at max level, every elimination gives ammo.",
            "Munición en cada nivel; al máximo, cada eliminación da munición.",
            "Munição a cada nível; no máximo, cada eliminação dá munição."),
        new("Knight", Launch, true, NewLooks,
            "Quand le bouclier casse, une mini bulle de bouclier apparaît.",
            "When your shield breaks, a small Shield Bubble spawns on you.",
            "Cuando se rompe el escudo, aparece una mini burbuja de escudo.",
            "Quando o escudo quebra, surge uma mini bolha de escudo em você."),
        new("Burdee", Launch, true, NewLooks,
            "Les alliés proches reçoivent une part des soins que vous utilisez.",
            "Nearby allies get a share of the healing items you use.",
            "Los aliados cercanos reciben parte de las curas que usas.",
            "Aliados perto recebem parte das curas que você usa."),
        new("Forageable", Launch, true, NewLooks,
            "De la nourriture dans les conteneurs fouillés ; elle soigne plus.",
            "Food turns up in looted containers, and food heals more.",
            "Aparece comida en los contenedores saqueados y cura más.",
            "Comida aparece nos contêineres saqueados, e a comida cura mais."),
        new("Triage", Launch, true, NewLooks,
            "Les soins rendent plus de santé et de bouclier.",
            "Healing items restore more health and shield.",
            "Las curas restauran más salud y escudo.",
            "Itens de cura restauram mais vida e escudo."),
        new("Motorhead", Launch, true, NewLooks,
            "Véhicules plus résistants, qui consomment moins de carburant.",
            "Vehicles get more health and use fuel more slowly.",
            "Vehículos con más vida que gastan menos combustible.",
            "Veículos com mais vida, gastando menos combustível."),
        new("Bookwyrm", Launch, true, NewLooks,
            "Les autres esprits de l'inventaire gagnent une part de votre XP.",
            "Your other sprites get a share of the sprite XP you earn.",
            "Tus otros espíritus ganan parte de tu PX de espíritu.",
            "Os outros elementais do inventário ganham parte do EXP que você ganha."),
        new("Water", Launch, false, new[] { "A", "Gold", "Candy", "Galaxy", "Holofoil", "Quack", "Gem" },
            "Recharge le bouclier dans l'eau, pour vous et l'équipe proche.",
            "Refills shield in water, for you and your squad nearby.",
            "Recarga el escudo en el agua, para ti y tu equipo cercano.",
            "Recupera escudo na água, para você e o esquadrão perto."),
        new("Ghost", Launch, false, ClassicLooks,
            "Camouflage après un rechargement.",
            "Cloaks you after you reload.",
            "Te camufla después de recargar.",
            "Fica camuflado depois de recarregar."),
        new("Peely", Launch, false, ClassicLooks,
            "Repère les joueurs proches qui ont des esprits rares, mais vous révèle à eux.",
            "Pings nearby players carrying rare sprites, but shows you to them too.",
            "Marca a jugadores cercanos con espíritus raros, pero te revela a ellos.",
            "Marca jogadores perto com elementais raros, mas também revela você a eles."),
        new("Air", Dec12, false, ClassicLooks,
            "Sprint plus rapide, sauts plus hauts, pas de dégâts de chute.",
            "Faster sprint, higher jumps, no fall damage.",
            "Sprint más rápido, saltos más altos, sin daño por caída.",
            "Corrida mais rápida, pulos mais altos, sem dano de queda."),
        new("Seven", Dec12, false, ClassicLooks,
            "Montre les pas des ennemis à toute l'équipe.",
            "Shows enemy footsteps to your whole squad.",
            "Muestra los pasos de los enemigos a todo tu equipo.",
            "Mostra os passos dos inimigos para o esquadrão todo."),
        new("Drifter", Dec12, false, new[] { "A", "Gold", "Candy", "Galaxy", "Gem" },
            "Une charge de Shock Rock après assez de dégâts infligés (il en faut moins à chaque niveau).",
            "A Shock Rock charge after dealing enough damage to enemies (less damage needed at each level).",
            "Una carga de Shock Rock al causar suficiente daño (hace falta menos en cada nivel).",
            "Ganha uma carga de Pedra de Choque ao causar dano suficiente a inimigos (menos dano a cada nível)."),
        new("ZeroPoint", Dec12, false, new[] { "A", "Gold", "Candy", "Galaxy", "Holofoil", "Gem", "Quack", "Cube" },
            "Une mini bulle de bouclier quand vous vous soignez, plus longue à chaque niveau.",
            "A small Shield Bubble spawns when you heal yourself, longer at each level.",
            "Una mini burbuja de escudo al curarte, más larga en cada nivel.",
            "Gera uma Minibolha de Proteção quando você usa cura em si mesmo, por mais tempo a cada nível."),
    };

    /// <summary>The key 1.26.0 gave a sprite whose codename was not known yet (its name), for the marks made then.</summary>
    public static string? OldKind(string kind) => kind switch
    {
        "Infinity" => "Fin",
        "Assassin" => "Dirk",
        _ => null,
    };

    /// <summary>The collection for a view, or null when the view does not hold this season (an earlier season).</summary>
    public static object? Collection(TrackerData data)
    {
        if (data.SeasonId != "all" && data.SeasonId != SeasonId)
        {
            return null;
        }
        var matches = Profiles.Counted(data).Where(m => m.Sprites != null && GameModes.SeasonOf(m).Id == SeasonId).ToList();
        var now = DateTime.UtcNow;
        var cards = Season.Select(e =>
        {
            var carried = new HashSet<string>();
            var looks = new Dictionary<string, double>();
            var seconds = 0.0;
            var won = 0;
            foreach (var m in matches)
            {
                var spans = m.Sprites!.Where(s => Sprites.Parse(s.Id).Kind.Equals(e.Kind, StringComparison.OrdinalIgnoreCase)).ToList();
                if (spans.Count == 0) continue;
                carried.Add(m.SessionId);
                foreach (var s in spans)
                {
                    var v = Sprites.Parse(s.Id).Variant;
                    looks[v] = looks.GetValueOrDefault(v) + Math.Max(0, s.To - s.From);
                    seconds += Math.Max(0, s.To - s.From);
                }
                // A Victory Royale extracts the sprite carried at the end.
                var end = m.DurationSeconds ?? m.Sprites!.Max(s => s.To);
                if (m.Placement == 1 && spans.Any(s => s.To >= end - 3)) won++;
            }
            var mark = data.SpriteMarks.GetValueOrDefault(e.Kind) ?? (OldKind(e.Kind) is { } old ? data.SpriteMarks.GetValueOrDefault(old) : null);
            var available = e.FromUtc <= now;
            var extracted = won > 0 || mark?.Extracted == true || mark?.Mastered == true;
            var status = mark?.Mastered == true ? "mastered" : extracted ? "extracted" : carried.Count > 0 ? "found" : available ? "missing" : "soon";
            return new
            {
                kind = e.Kind,
                name = Sprites.KindName(e.Kind),
                img = Sprites.Image(e.Kind, looks.OrderByDescending(l => l.Value).Select(l => l.Key).FirstOrDefault() ?? "A"),
                ability = e.Ability,
                isNew = e.New,
                available,
                from = L.Shown(e.FromUtc).ToString("dd/MM", L.Culture),
                status,
                matches = carried.Count,
                minutes = Math.Round(seconds / 60, 1),
                wonWith = won,
                // Every look of the sprite (the plain one, Infinite, Gold...), the ones carried marked; a look the list
                // does not have (one more of the game) is added once seen.
                looks = e.Looks.Concat(looks.Keys.Where(k => !e.Looks.Contains(k))).Select(k => new
                {
                    key = k,
                    name = Sprites.LookName(k, e.Kind),
                    img = Sprites.Image(e.Kind, k),
                    seen = looks.ContainsKey(k),
                }).ToList(),
                markExtracted = mark?.Extracted == true,
                autoExtracted = won > 0,
                mastered = mark?.Mastered == true,
                wish = mark?.Wish == true,
            };
        }).ToList();
        var soon = cards.Where(c => !c.available).ToList();
        return new
        {
            cards,
            total = cards.Count(c => c.available),
            found = cards.Count(c => c.status != "missing" && c.status != "soon"),
            extracted = cards.Count(c => c.status is "extracted" or "mastered"),
            mastered = cards.Count(c => c.mastered),
            wishes = cards.Count(c => c.wish),
            soon = soon.Count == 0 ? null : new { date = soon[0].from, names = soon.Select(c => c.name).ToList() },
        };
    }
}
