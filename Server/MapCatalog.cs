using Dark.Keyrings;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Enums;

namespace Dark.Keyrings.Server;

internal sealed record MapKeyring(
    string MapId,
    string ItemId,
    string GridName,
    string Name,
    string ShortName,
    string Description,
    MongoId TraderId);

internal static class MapCatalog
{
    public static readonly MapKeyring[] Maps =
    [
        new("factory", ItemIds.FactoryRing, "factory", "Factory Keyring", "Factory", "A dedicated Factory keyring. Each Factory key has its own unique slot.", Traders.PRAPOR),
        new("customs", ItemIds.CustomsRing, "customs", "Customs Keyring", "Customs", "A dedicated Customs keyring. Each Customs key has its own unique slot.", Traders.SKIER),
        new("woods", ItemIds.WoodsRing, "woods", "Woods Keyring", "Woods", "A dedicated Woods keyring. Each Woods key has its own unique slot.", Traders.JAEGER),
        new("shoreline", ItemIds.ShorelineRing, "shoreline", "Shoreline Keyring", "Shoreline", "A dedicated Shoreline keyring. Each Shoreline key has its own unique slot.", Traders.THERAPIST),
        new("interchange", ItemIds.InterchangeRing, "interchange", "Interchange Keyring", "Interchange", "A dedicated Interchange keyring. Each Interchange key has its own unique slot.", Traders.RAGMAN),
        new("reserve", ItemIds.ReserveRing, "reserve", "Reserve Keyring", "Reserve", "A dedicated Reserve keyring. Each Reserve key has its own unique slot.", Traders.PRAPOR),
        new("labs", ItemIds.LabsRing, "labs", "Labs Keyring", "Labs", "A dedicated Labs keyring. Each Labs mechanical key has its own unique slot.", Traders.MECHANIC),
        new("lighthouse", ItemIds.LighthouseRing, "lighthouse", "Lighthouse Keyring", "Lighthouse", "A dedicated Lighthouse keyring. Each Lighthouse key has its own unique slot.", Traders.PEACEKEEPER),
        new("streets", ItemIds.StreetsRing, "streets", "Streets Keyring", "Streets", "A dedicated Streets of Tarkov keyring. Each Streets key has its own unique slot.", Traders.SKIER),
        new("groundzero", ItemIds.GroundZeroRing, "groundzero", "Ground Zero Keyring", "Ground Zero", "A dedicated Ground Zero keyring. Each Ground Zero key has its own unique slot.", Traders.PRAPOR),
        new("labyrinth", ItemIds.LabyrinthRing, "labyrinth", "Labyrinth Keyring", "Labyrinth", "A dedicated Labyrinth keyring. Each Labyrinth key has its own unique slot.", Traders.JAEGER),
        new("terminal", ItemIds.TerminalRing, "terminal", "Terminal Keyring", "Terminal", "A dedicated Terminal keyring. Each Terminal key has its own unique slot.", Traders.PEACEKEEPER),
        new("other", ItemIds.OtherRing, "other", "Other Keyring", "Other", "A catch-all keyring for keys that are not tied to a single raid map.", Traders.MECHANIC)
    ];

    private static readonly (string MapId, string[] Needles)[] Rules =
    [
        ("labyrinth", ["labyrinth", "labrys", "knossos", "ariadne", "key 01", "key 02", "key 03", "key 04", "observation room", "torture room", "corpse room", "valve handwheel", "bbq-s43", "gas torch"]),
        ("terminal", ["pier door", "port area", "seaport", "port terminal"]),
        ("groundzero", ["unity credit bank", "underground parking", "horse restaurant", "negotiation", "relaxation room", "real estate agency", "rusted bloody", "tarkov city souvenir", "terragroup science office"]),
        ("labs", ["terragroup labs"]),
        ("reserve", ["rb-", "federal state reserve"]),
        ("lighthouse", ["lighthouse", "water treatment", "rogue usec", "usec cottage", "radar station", "hillside house", "convenience store", "cold storage", "police truck", "merin car", "conference room", "operating room", "shared bedroom", "leon's hideout"]),
        ("shoreline", ["health resort", "azure coast", "cottage", "weather station", "hep station", "village store", "smw car", "voron's hideout", "gas station safe"]),
        ("interchange", ["ultra", "oli ", "oli administration", "oli logistics", "oli outlet", "oli cash", "goshan", "idea cash", "kiba", "emercom", "necruspharm", "power substation", "missam forklift", "grumpy"]),
        ("streets", ["concordia", "chekannaya", "zmeisky", "primorsky", "pinewood", "car dealership", "lexos", "financial institution", "beluga", "tarbank", "x-ray", "aspect", "mvd academy", "stair landing", "city construction", "abandoned factory", "mysterious room", "school no. 30", "pe teacher", "housing office", "archive room", "supply department", "store manager", "backup hideout", "city key", "city offices", "city stores", "city mvd", "city's", "children's polyclinic", "cargo container mesh", "iron gate", "terragroup meeting", "terragroup security armory", "apartment locked room", "apartment key", "elektronik's key", "corporate apartment", "cardinal apartment", "cult victim"]),
        ("customs", ["dorm", "customs", "tarcone", "trailer park", "gas station office", "gas station storage", "portable cabin", "portable bunkhouse", "military checkpoint", "usec stash", "company director"]),
        ("woods", ["zb-014", "shturman", "shatun", "yotota", "old house", "priozersk"]),
        ("factory", ["factory emergency", "pumping station", "unknown key", "dead messenger"])
    ];

    public static string Classify(string name, string description)
    {
        var text = $"{name} {description}".ToLowerInvariant().Replace('\u0441', 'c');
        foreach (var (mapId, needles) in Rules)
        {
            if (needles.Any(needle => text.Contains(needle, StringComparison.Ordinal)))
            {
                return mapId;
            }
        }

        return "other";
    }
}
