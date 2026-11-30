using System.Text.RegularExpressions;

namespace ChestCounter;

/// <summary>
/// Vehicles the player sits in, read from the replay as their class ("Valet_SportsCar_Vehicle_C", "MeatballVehicle_L_C")
/// and kept as a short kind ("SportsCar", "Motorboat"). Names: the ones known in game, else the codename made readable
/// ("Immunity Carriage"), never an invented one. A licensed car (Mercedes, Lamborghini...) is a skin of one of these
/// classes: the replay does not tell it apart.
/// </summary>
public static class Vehicles
{
    private static readonly Regex Suffix = new(@"(_Vehicle)?(_Static)?(_C)?$", RegexOptions.Compiled);

    /// <summary>"Valet_SportsCar_Vehicle_C" -> "SportsCar"; the parked carriage ("_Static") is the same carriage.</summary>
    public static string Normalize(string label)
    {
        if (label.StartsWith("MeatballVehicle", StringComparison.Ordinal)) return "Motorboat";
        // The cannon players climb into and get fired from ("PurpleDrool_PushCannon_C").
        if (label.Contains("Cannon", StringComparison.Ordinal)) return "PirateCannon";
        var name = Suffix.Replace(label, "");
        return name.StartsWith("Valet_", StringComparison.Ordinal) ? name["Valet_".Length..] : name;
    }

    // Kind -> (French, English, Spanish, Portuguese).
    private static readonly Dictionary<string, (string Fr, string En, string Es, string Pt)> Known = new(StringComparer.OrdinalIgnoreCase)
    {
        ["SportsCar"] = ("Voiture de sport", "Sports Car", "Deportivo", "Carro Esportivo"),
        ["BasicSUV"] = ("SUV", "SUV", "SUV", "SUV"),
        ["BasicCar"] = ("Berline", "Sedan", "Sedán", "Sedã"),
        ["BasicTruck"] = ("Pick-up", "Pickup Truck", "Camioneta", "Caminhonete"),
        ["BigRig"] = ("Semi-remorque", "Big Rig", "Camión", "Caminhão"),
        ["Motorboat"] = ("Hors-bord", "Motorboat", "Lancha", "Lancha"),
        // "ImmunityCarriage" is the drivable Reboot Van (back in v43.00, Treasure Hunters): placed on the 18 Reboot Van
        // spawners, parked as "_Static" while booted (cannot be driven nor destroyed then). pt-BR name from Epic's notes.
        ["ImmunityCarriage"] = ("Camionnette de redéploiement", "Reboot Van", "Furgoneta de reinicio", "Van de Reinicialização"),
        ["PirateCannon"] = ("Canon pirate", "Pirate Cannon", "Cañón pirata", "Canhão Pirata"),
    };

    public static string Name(string kind)
    {
        if (kind is "?" or "") return L.T("Véhicule inconnu", "Unknown vehicle", "Vehículo desconocido", "Veículo desconhecido");
        if (Known.TryGetValue(kind, out var k)) return L.T(k.Fr, k.En, k.Es, k.Pt);
        return Regex.Replace(kind.Replace('_', ' '), "(?<=[a-z])(?=[A-Z])", " ");
    }

    /// <summary>Icon of the tab's cards: a boat for boats, a car for the rest.</summary>
    public static string Icon(string kind) => kind switch { "Motorboat" => "boat", "PirateCannon" => "burst", _ => "car" };

    /// <summary>
    /// The Vehicles tab: per vehicle, the chests counted while sitting in it (destroyed by driving into them, mostly),
    /// the treasures they gave, time and distance driven, chests per minute and per kilometer. Then the chests destroyed
    /// on foot, to compare. Matches analyzed before vehicles were read are left out.
    /// </summary>
    public static object Stats(TrackerData data)
    {
        var view = Profiles.Counted(data).ToList();
        var matches = view.Where(m => m.Vehicles != null).ToList();
        var groups = new Dictionary<string, Acc>();
        Acc Get(string key) => groups.TryGetValue(key, out var a) ? a : groups[key] = new Acc();
        var unrecorded = 0;
        var unrecordedMatches = 0;
        foreach (var m in matches)
        {
            var used = new HashSet<string>();
            foreach (var s in m.Vehicles!)
            {
                var a = Get(s.Id);
                a.Seconds += Math.Max(0, s.To - s.From);
                a.Meters += s.Meters;
                a.Rides++;
                used.Add(s.Id);
            }
            foreach (var id in used) Get(id).Matches++;
            if (m.UnrecordedVehicleLoot > 0)
            {
                unrecorded += m.UnrecordedVehicleLoot;
                unrecordedMatches++;
            }
            foreach (var f in m.TreasureFinds)
            {
                if (f.ObtainedAtSeconds is not float t) continue;
                // Same margin as a destroyed chest (ReplayAnalyzer.VehicleAt): a treasure from a vehicle is from a chest it broke.
                var span = m.Vehicles!.FirstOrDefault(s => t >= s.From - 0.25f && t <= s.To + 2.5f);
                Get(span?.Id ?? "").Treasures++;
            }
            foreach (var c in m.Chests)
            {
                var a = Get(c.Vehicle ?? "");
                a.Chests++;
                if (c.Destroyed) a.Destroyed++;
                var k = ChestKinds.Canonical(c.Kind);
                a.Kinds[k] = a.Kinds.GetValueOrDefault(k) + 1;
            }
        }

        var foot = groups.GetValueOrDefault("") ?? new Acc();
        var inVehicles = groups.Where(g => g.Key.Length > 0).Sum(g => g.Value.Chests);
        var destroyedAll = groups.Values.Sum(a => a.Destroyed);
        var rows = groups.Where(g => g.Key.Length > 0 && (g.Value.Chests > 0 || g.Value.Seconds > 0))
            .OrderByDescending(g => g.Value.Chests).ThenByDescending(g => g.Value.Seconds)
            .Select(g => Row(g.Key, g.Value, inVehicles))
            .ToList();
        return new
        {
            matches = matches.Count,
            skipped = view.Count - matches.Count,
            total = inVehicles,
            destroyedAll,
            destroyedInVehicles = groups.Where(g => g.Key.Length > 0).Sum(g => g.Value.Destroyed),
            minutes = Math.Round(groups.Where(g => g.Key.Length > 0).Sum(g => g.Value.Seconds) / 60.0, 1),
            km = Math.Round(groups.Where(g => g.Key.Length > 0).Sum(g => g.Value.Meters) / 1000.0, 1),
            unrecorded,
            unrecordedMatches,
            rows,
            foot = new { chests = foot.Chests, destroyed = foot.Destroyed, opened = foot.Chests - foot.Destroyed, treasures = foot.Treasures },
        };
    }

    private static object Row(string id, Acc a, int total) => new
    {
        id,
        name = Name(id),
        icon = Icon(id),
        chests = a.Chests,
        destroyed = a.Destroyed,
        opened = a.Chests - a.Destroyed,
        treasures = a.Treasures,
        matches = a.Matches,
        rides = a.Rides,
        minutes = Math.Round(a.Seconds / 60.0, 1),
        km = Math.Round(a.Meters / 1000.0, 1),
        perMin = a.Seconds >= 60 ? Math.Round(a.Chests / (a.Seconds / 60.0), 2) : (double?)null,
        perKm = a.Meters >= 500 ? Math.Round(a.Chests / (a.Meters / 1000.0), 2) : (double?)null,
        share = total == 0 ? 0 : (int)Math.Round(100.0 * a.Chests / total),
        kinds = a.Kinds.OrderByDescending(k => k.Value).Select(k => new { name = L.Name(k.Key), key = k.Key, n = k.Value }),
    };

    private sealed class Acc
    {
        public int Chests, Destroyed, Treasures, Matches, Rides;
        public double Seconds, Meters;
        public Dictionary<string, int> Kinds = new();
    }
}
