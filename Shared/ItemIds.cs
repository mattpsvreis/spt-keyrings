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
    public const string Roubles = "5449016a4bdc2d6f028b456f";
    public const string Dollars = "5696686a4bdc2da3298b456a";
    public const string Dogtags = "6aa0113024680d57d406b661";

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
