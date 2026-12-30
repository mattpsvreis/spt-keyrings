using Dark.Keyrings;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers.Items;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Services.Locales;
using SPTarkov.Server.Core.Services.Modding.Custom;

namespace Dark.Keyrings.Server;

[Injectable(TypePriority = OnLoadOrder.Preload + 1)]
public class KeyringsLoader(
    ISptLogger<KeyringsLoader> logger,
    CustomItemService customItemService,
    TemplateTable templateTable,
    TradersTable tradersTable,
    ItemHelper itemHelper,
    LocaleService localeService,
    RagfairConfig ragfairConfig) : IOnLoad
{
    private const string SlotPrototype = "55d30c4c4bdc2db4468b457e";
    private const string GridPrototype = "55d329c24bdc2d892f8b4567";

    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var locales = localeService.GetLocaleDb("en");
        var keysByMap = CollectMechanicalKeys(locales);
        var keycards = CollectKeycards(locales);
        var dogtags = CollectDogtags();
        var coins = CollectCoins(locales);
        var wallets = CollectNamedItems(locales, "wallet");
        var dogtagCases = CollectNamedItems(locales, "dogtag case");
        var valuables = CollectValuables();

        foreach (var map in MapCatalog.Maps)
        {
            var keys = keysByMap.GetValueOrDefault(map.MapId) ?? [];
            CreateSlotItem(
                id: map.ItemId,
                internalName: $"keyring_{map.MapId}",
                name: map.Name,
                shortName: map.ShortName,
                description: $"{map.Description} Empty slots are the keys you still need.",
                prefabPath: "keyring.bundle",
                sound: "keys",
                slotTpls: keys,
                fleaPrice: Prices.Keyring);
            logger.Info($"Keyrings: {map.Name} has {keys.Count} unique key slots.");
        }

        CreateSlotItem(
            id: ItemIds.MasterKeycardHolder,
            internalName: "master_keycard_holder",
            name: "Master Keycard Holder",
            shortName: "Keycards",
            description: "A master holder with a unique slot for every keycard. Empty slots are the cards you still need.",
            prefabPath: "assets/content/items/barter/item_container_cardholder/item_container_cardholder.bundle",
            sound: "smallmetal",
            slotTpls: keycards,
            fleaPrice: Prices.KeycardHolder);
        logger.Info($"Keyrings: Master Keycard Holder has {keycards.Count} unique keycard slots.");

        CreateMasterCase(dogtags, coins, wallets, dogtagCases, valuables);
        AllowCustomItemsInContainers();
        BanFromFlea();
        AddTraderOffers();

        logger.Success($"Keyrings loaded: master case, {MapCatalog.Maps.Length} map keyrings, and a master keycard holder. Wallet slots accept money and {wallets.Count} wallets. Dogtag slots accept {dogtags.Count} dogtag types and {dogtagCases.Count} dogtag cases. Overflow accepts keys, money, {coins.Count} coin types, {dogtags.Count} dogtag types, and {valuables.Count} valuables.");
        return Task.CompletedTask;
    }

    private Dictionary<string, List<MongoId>> CollectMechanicalKeys(Dictionary<string, string> locales)
    {
        var keysByMap = MapCatalog.Maps.ToDictionary(map => map.MapId, _ => new List<(string Name, MongoId Id)>());

        foreach (var (id, item) in templateTable.Items)
        {
            if (item.Type != "Item" || item.Properties is null)
            {
                continue;
            }

            if (!itemHelper.IsOfBaseclass(id, BaseClasses.KEY_MECHANICAL))
            {
                continue;
            }

            var name = locales.GetValueOrDefault($"{id} Name", item.Name ?? id);
            var description = locales.GetValueOrDefault($"{id} Description", string.Empty);
            var mapId = MapCatalog.Classify(name, description);
            keysByMap[mapId].Add((name, id));
        }

        return keysByMap.ToDictionary(
            pair => pair.Key,
            pair => pair.Value.OrderBy(entry => entry.Name, StringComparer.OrdinalIgnoreCase).Select(entry => entry.Id).ToList());
    }

    private List<MongoId> CollectKeycards(Dictionary<string, string> locales)
    {
        var cards = new List<(string Name, MongoId Id)>();

        foreach (var (id, item) in templateTable.Items)
        {
            if (item.Type != "Item" || item.Properties is null)
            {
                continue;
            }

            if (!itemHelper.IsOfBaseclass(id, BaseClasses.KEYCARD))
            {
                continue;
            }

            var name = locales.GetValueOrDefault($"{id} Name", item.Name ?? id);
            cards.Add((name, id));
        }

        return cards.OrderBy(entry => entry.Name, StringComparer.OrdinalIgnoreCase).Select(entry => entry.Id).ToList();
    }

    private List<MongoId> CollectDogtags()
    {
        var dogtags = new List<MongoId>();

        foreach (var (id, item) in templateTable.Items)
        {
            if (item.Type != "Item")
            {
                continue;
            }

            if (itemHelper.IsOfBaseclass(id, ItemIds.Dogtags))
            {
                dogtags.Add(id);
            }
        }

        return dogtags;
    }

    private List<MongoId> CollectCoins(Dictionary<string, string> locales)
    {
        return CollectNamedItems(locales, "coin", "bitcoin");
    }

    private List<MongoId> CollectValuables()
    {
        var valuables = new List<MongoId>();

        foreach (var item in templateTable.Handbook.Items)
        {
            if (item.ParentId != ItemIds.HandbookValuables)
            {
                continue;
            }

            if (!templateTable.Items.TryGetValue(item.Id, out var template) || template.Type != "Item")
            {
                continue;
            }

            valuables.Add(item.Id);
        }

        return valuables;
    }

    private List<MongoId> CollectNamedItems(Dictionary<string, string> locales, params string[] needles)
    {
        var matches = new List<MongoId>();

        foreach (var (id, item) in templateTable.Items)
        {
            if (item.Type != "Item")
            {
                continue;
            }

            var name = locales.GetValueOrDefault($"{id} Name", item.Name ?? string.Empty);
            foreach (var needle in needles)
            {
                if (name.Contains(needle, StringComparison.OrdinalIgnoreCase))
                {
                    matches.Add(id);
                    break;
                }
            }
        }

        return matches;
    }

    private void CreateSlotItem(
        string id,
        string internalName,
        string name,
        string shortName,
        string description,
        string prefabPath,
        string sound,
        List<MongoId> slotTpls,
        double fleaPrice)
    {
        var clone = new NewItemFromCloneDetails
        {
            ItemTplToClone = ItemIds.RailMount,
            ParentId = BaseClasses.MOUNT,
            NewId = id,
            NewItemName = internalName,
            HandbookParentId = ItemIds.HandbookStorage,
            FleaPriceRoubles = fleaPrice,
            HandbookPriceRoubles = fleaPrice,
            Locales = EnglishLocale(name, shortName, description),
            OverrideProperties = new TemplateItemProperties
            {
                Name = internalName,
                Width = 1,
                Height = 1,
                Weight = 0.2,
                ItemSound = sound,
                BackgroundColor = "blue",
                MergesWithChildren = false,
                HideEntrails = false,
                DiscardLimit = -1,
                CanSellOnRagfair = false,
                ExaminedByDefault = true,
                Grids = [],
                Slots = CreateUniqueSlots(id, slotTpls),
                Prefab = new Prefab
                {
                    Path = prefabPath,
                    Rcid = string.Empty
                }
            }
        };

        EnsureCreated(customItemService.CreateItemFromClone(clone), name);
    }

    private void CreateMasterCase(List<MongoId> dogtags, List<MongoId> coins, List<MongoId> wallets, List<MongoId> dogtagCases, List<MongoId> valuables)
    {
        var keyCase = templateTable.Items[ItemIds.KeyCase];
        var width = keyCase.Properties?.Width ?? 3;
        var height = keyCase.Properties?.Height ?? 2;

        var grids = new List<Grid>();
        foreach (var map in MapCatalog.Maps)
        {
            grids.Add(CreateUniqueGrid(ItemIds.MasterKeyCase, map.GridName, map.ItemId));
        }

        grids.Add(CreateUniqueGrid(ItemIds.MasterKeyCase, "keycards", ItemIds.MasterKeycardHolder));

        var walletFilter = new HashSet<MongoId> { BaseClasses.MONEY };
        foreach (var wallet in wallets)
        {
            walletFilter.Add(wallet);
        }

        var dogtagFilter = new HashSet<MongoId> { ItemIds.Dogtags };
        foreach (var dogtagCase in dogtagCases)
        {
            dogtagFilter.Add(dogtagCase);
        }

        for (var i = 0; i < ItemIds.WalletGridIds.Length; i++)
        {
            grids.Add(CreateFilteredGrid($"wallet_{i}", walletFilter));
        }

        for (var i = 0; i < ItemIds.DogtagGridIds.Length; i++)
        {
            grids.Add(CreateFilteredGrid($"dogtag_{i}", dogtagFilter));
        }

        grids.Add(CreateOverflowGrid(dogtags, coins, valuables));

        var clone = new NewItemFromCloneDetails
        {
            ItemTplToClone = ItemIds.KeyCase,
            ParentId = BaseClasses.SIMPLE_CONTAINER,
            NewId = ItemIds.MasterKeyCase,
            NewItemName = "master_key_case",
            HandbookParentId = ItemIds.HandbookStorage,
            FleaPriceRoubles = Prices.MasterCase,
            HandbookPriceRoubles = Prices.MasterCase,
            Locales = EnglishLocale(
                "Master Keyrings Case",
                "Master Keyrings Case",
                "A master keyrings case with a dedicated pocket for every map keyring and the master keycard holder, four wallet and currency pockets, three dogtag pockets, and an overflow grid for spare keys, modded keys, keycards, money, coins, dogtags, and valuables."),
            OverrideProperties = new TemplateItemProperties
            {
                Name = "master_key_case",
                Width = width,
                Height = height,
                BackgroundColor = "blue",
                CanSellOnRagfair = false,
                ExaminedByDefault = true,
                DiscardLimit = -1,
                Grids = grids,
                Slots = [],
                Prefab = keyCase.Properties?.Prefab
            }
        };

        EnsureCreated(customItemService.CreateItemFromClone(clone), "Master Keyrings Case");
    }

    private static List<Slot> CreateUniqueSlots(string parentId, List<MongoId> slotTpls)
    {
        var slots = new List<Slot>(slotTpls.Count);
        for (var i = 0; i < slotTpls.Count; i++)
        {
            slots.Add(new Slot
            {
                Id = StableIds.For($"{parentId}.slot.{i}.{slotTpls[i]}"),
                Name = $"mod_mount_{i}",
                Parent = parentId,
                MergeSlotWithChildren = false,
                Required = false,
                Prototype = SlotPrototype,
                Properties = new SlotProperties
                {
                    Filters =
                    [
                        new SlotFilter
                        {
                            Filter = [slotTpls[i]]
                        }
                    ]
                }
            });
        }

        return slots;
    }

    private static Grid CreateUniqueGrid(string parentId, string name, string allowedTpl)
    {
        return new Grid
        {
            Id = StableIds.For($"{parentId}.grid.{name}"),
            Name = name,
            Parent = parentId,
            Prototype = GridPrototype,
            Properties = new GridProperties
            {
                CellsH = 1,
                CellsV = 1,
                MinCount = 0,
                MaxCount = 0,
                MaxWeight = 0,
                IsSortingTable = false,
                Filters =
                [
                    new GridFilter
                    {
                        Filter = [allowedTpl],
                        ExcludedFilter = []
                    }
                ]
            }
        };
    }

    private static Grid CreateFilteredGrid(string name, IEnumerable<MongoId> allowed)
    {
        return new Grid
        {
            Id = StableIds.For($"{ItemIds.MasterKeyCase}.grid.{name}"),
            Name = name,
            Parent = ItemIds.MasterKeyCase,
            Prototype = GridPrototype,
            Properties = new GridProperties
            {
                CellsH = 1,
                CellsV = 1,
                MinCount = 0,
                MaxCount = 0,
                MaxWeight = 0,
                IsSortingTable = false,
                Filters =
                [
                    new GridFilter
                    {
                        Filter = allowed.ToHashSet(),
                        ExcludedFilter = []
                    }
                ]
            }
        };
    }

    private static Grid CreateOverflowGrid(List<MongoId> dogtags, List<MongoId> coins, List<MongoId> valuables)
    {
        var filter = new HashSet<MongoId>
        {
            BaseClasses.KEY,
            BaseClasses.MONEY
        };

        foreach (var dogtag in dogtags)
        {
            filter.Add(dogtag);
        }

        foreach (var coin in coins)
        {
            filter.Add(coin);
        }

        foreach (var valuable in valuables)
        {
            filter.Add(valuable);
        }

        var pocketCount = MapCatalog.Maps.Length + 1;
        var columns = (pocketCount + 1) / 2;
        return new Grid
        {
            Id = StableIds.For($"{ItemIds.MasterKeyCase}.grid.overflow"),
            Name = "overflow",
            Parent = ItemIds.MasterKeyCase,
            Prototype = GridPrototype,
            Properties = new GridProperties
            {
                CellsH = columns + 1,
                CellsV = 4,
                MinCount = 0,
                MaxCount = 0,
                MaxWeight = 0,
                IsSortingTable = false,
                Filters =
                [
                    new GridFilter
                    {
                        Filter = filter,
                        ExcludedFilter = []
                    }
                ]
            }
        };
    }

    private void AllowCustomItemsInContainers()
    {
        var customContainers = ItemIds.AllCustomItems.Select(id => (MongoId)id).ToHashSet();
        var acceptedParents = new HashSet<MongoId>
        {
            BaseClasses.SIMPLE_CONTAINER,
            BaseClasses.BARTER_ITEM,
            ItemIds.KeyCase,
            ItemIds.KeyTool,
            ItemIds.KeycardHolderCase
        };

        foreach (var (_, item) in templateTable.Items)
        {
            if (item.Type != "Item" || item.Properties?.Grids is null)
            {
                continue;
            }

            if (customContainers.Contains(item.Id))
            {
                continue;
            }

            foreach (var grid in item.Properties.Grids)
            {
                var filters = grid.Properties?.Filters?.ToList();
                if (filters is null || filters.Count == 0)
                {
                    continue;
                }

                foreach (var filter in filters)
                {
                    filter.Filter ??= [];
                    if (filter.Filter.Count == 0)
                    {
                        continue;
                    }

                    // SPT bot loot treats a filter of only ITEM as allow-all. Adding extra IDs
                    // makes that check fail, so generated rig and pocket loot is discarded.
                    if (filter.Filter.Contains(BaseClasses.ITEM))
                    {
                        continue;
                    }

                    if (!filter.Filter.Overlaps(acceptedParents) && !filter.Filter.Contains(BaseClasses.KEY))
                    {
                        continue;
                    }

                    foreach (var customId in ItemIds.AllCustomItems)
                    {
                        filter.Filter.Add(customId);
                    }
                }
            }
        }
    }

    private void BanFromFlea()
    {
        foreach (var id in ItemIds.AllCustomItems)
        {
            ragfairConfig.Dynamic.Blacklist.Custom.Add(id);
            if (templateTable.Items.TryGetValue(id, out var item) && item.Properties is not null)
            {
                item.Properties.CanSellOnRagfair = false;
            }
        }
    }

    private void AddTraderOffers()
    {
        AddOffer(Traders.JAEGER, ItemIds.MasterCaseOffer, ItemIds.MasterKeyCase, Barters.MasterCase);
        AddOffer(Traders.PEACEKEEPER, ItemIds.HolderOffer, ItemIds.MasterKeycardHolder, Barters.KeycardHolder);

        for (var i = 0; i < MapCatalog.Maps.Length; i++)
        {
            var map = MapCatalog.Maps[i];
            AddOffer(map.TraderId, ItemIds.RingOfferId(i), map.ItemId, Barters.Keyrings[map.MapId]);
        }
    }

    private void AddOffer(MongoId traderId, string assortId, string tpl, BarterItem[] barter)
    {
        var trader = tradersTable.GetTrader(traderId)
            ?? throw new InvalidOperationException($"Trader {traderId} was not found.");

        trader.Assort.Items.Add(new Item
        {
            Id = assortId,
            Template = tpl,
            ParentId = "hideout",
            SlotId = "hideout",
            Upd = new Upd
            {
                UnlimitedCount = true,
                StackObjectsCount = 999
            }
        });

        trader.Assort.BarterScheme[assortId] =
        [
            barter.Select(item => new BarterScheme
            {
                Count = item.Count,
                Template = item.Template
            }).ToList()
        ];
        trader.Assort.LoyalLevelItems[assortId] = 1;
    }

    private static Dictionary<string, LocaleDetails> EnglishLocale(string name, string shortName, string description)
    {
        return new Dictionary<string, LocaleDetails>
        {
            ["en"] = new()
            {
                Name = name,
                ShortName = shortName,
                Description = description
            }
        };
    }

    private static void EnsureCreated(CreateItemResult result, string name)
    {
        if (result.Success)
        {
            return;
        }

        throw new InvalidOperationException($"Failed to create {name}: {string.Join("; ", result.Errors)}");
    }
}
