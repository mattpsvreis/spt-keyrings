namespace Dark.Keyrings;

internal static class ItemIds
{
    public const string MasterKeyCase = "676c0e01a11c0e7a4b000001";
    public const string MasterKeycardHolder = "676c0e01a11c0e7a4b000002";

    public const string FactoryRing = "676c0e01a11c0e7a4b000011";
    public const string CustomsRing = "676c0e01a11c0e7a4b000012";
    public const string WoodsRing = "676c0e01a11c0e7a4b000013";
    public const string ShorelineRing = "676c0e01a11c0e7a4b000014";
    public const string InterchangeRing = "676c0e01a11c0e7a4b000015";
    public const string ReserveRing = "676c0e01a11c0e7a4b000016";
    public const string LabsRing = "676c0e01a11c0e7a4b000017";
    public const string LighthouseRing = "676c0e01a11c0e7a4b000018";
    public const string StreetsRing = "676c0e01a11c0e7a4b000019";
    public const string GroundZeroRing = "676c0e01a11c0e7a4b00001a";
    public const string LabyrinthRing = "676c0e01a11c0e7a4b00001b";
    public const string OtherRing = "676c0e01a11c0e7a4b00001c";
    public const string TerminalRing = "676c0e01a11c0e7a4b00001d";

    public const string MasterCaseOffer = "676c0e01a11c0e7a4b000101";
    public const string HolderOffer = "676c0e01a11c0e7a4b000102";
    public const string RingOfferPrefix = "676c0e01a11c0e7a4b000";

    public const string KeyCase = "67d3ed3271c17ff82e0a5b0b";
    public const string KeyTool = "59fafd4b86f7745ca07e1232";
    public const string KeycardHolderCase = "619cbf9e0a7c3a1a2731940a";
    public const string RailMount = "5a9d6d00a2750c5c985b5305";

    public const string HandbookStorage = "5b5f6fa186f77409407a7eb7";
    public const string HandbookValuables = "5b47574386f77428ca22b2f1";
    public const string Roubles = "5449016a4bdc2d6f028b456f";
    public const string Dollars = "5696686a4bdc2da3298b456a";
    public const string Money = "543be5dd4bdc2deb348b4569";
    public const string Dogtags = "6aa0113024680d57d406b661";
    public const string SimpleWallet = "5783c43d2459774bbe137486";
    public const string UsecDogtag = "59f32c3b86f77472a31742f0";

    public static readonly string[] WalletGridIds =
    [
        "008f3272b7b39056c4efcde3",
        "c909820aba4736dbffa17366",
        "436293b40e34b4fde3cb70e1",
        "2f1f982fe0fe34cc0b884637"
    ];

    public static readonly string[] DogtagGridIds =
    [
        "da4ec9e80510289b8e9db01b",
        "127a64f81ed56d4d15f81de8",
        "6c75cee62e62ea8226d123cd"
    ];

    public static bool IsUtilityGrid(string gridId)
    {
        return IndexOfGrid(WalletGridIds, gridId) >= 0 || IndexOfGrid(DogtagGridIds, gridId) >= 0;
    }

    public static int UtilityGridOrder(string gridId)
    {
        var wallet = IndexOfGrid(WalletGridIds, gridId);
        if (wallet >= 0)
        {
            return wallet;
        }

        var dogtag = IndexOfGrid(DogtagGridIds, gridId);
        return dogtag >= 0 ? WalletGridIds.Length + dogtag : int.MaxValue;
    }

    private static int IndexOfGrid(string[] gridIds, string gridId)
    {
        if (string.IsNullOrEmpty(gridId))
        {
            return -1;
        }

        for (var i = 0; i < gridIds.Length; i++)
        {
            if (gridIds[i] == gridId)
            {
                return i;
            }
        }

        return -1;
    }

    public static readonly string[] Keyrings =
    [
        FactoryRing,
        CustomsRing,
        WoodsRing,
        ShorelineRing,
        InterchangeRing,
        ReserveRing,
        LabsRing,
        LighthouseRing,
        StreetsRing,
        GroundZeroRing,
        LabyrinthRing,
        TerminalRing,
        OtherRing
    ];

    public static readonly string[] SlotItems =
    [
        ..Keyrings,
        MasterKeycardHolder
    ];

    public static readonly string[] AllCustomItems =
    [
        MasterKeyCase,
        MasterKeycardHolder,
        ..Keyrings
    ];

    public static bool IsSlotItem(string templateId)
    {
        if (string.IsNullOrEmpty(templateId))
        {
            return false;
        }

        foreach (var id in SlotItems)
        {
            if (id == templateId)
            {
                return true;
            }
        }

        return false;
    }

    public static string RingOfferId(int index)
    {
        return $"{RingOfferPrefix}{0x110 + index:x3}";
    }
}
