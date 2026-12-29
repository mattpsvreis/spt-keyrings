namespace Dark.Keyrings.Server;

internal sealed record BarterItem(string Template, int Count);

internal static class Barters
{
    // BetterFlea last prices from price-history.bin, 2026-12-29.
    public static readonly BarterItem[] MasterCase =
    [
        new("59fafd4b86f7745ca07e1232", 1), // Key tool 1,712,100
        new("5c0126f40db834002a125382", 1), // Red Rebel ice pick 1,287,878
        new("57347ca924597744596b4e71", 1), // Graphics card 1,163,250
        new("5c0530ee86f774697952d952", 1), // LEDX 672,210
        new("5c12613b86f7743bbe2c3f76", 1)  // Intelligence folder 166,618
    ]; // 5,002,056

    public static readonly BarterItem[] KeycardHolder =
    [
        new("5c1d0dc586f7744baf2e7b79", 1), // Labs Green 1,040,204
        new("6389c8c5dbfd5e4b95197e6b", 1), // Blue Folders 481,943
        new("5c1d0d6d86f7744bb2683e1f", 1), // Labs Yellow 246,053
        new("5c12613b86f7743bbe2c3f76", 1), // Intelligence folder 166,618
        new("5c94bbff86f7747ee735c08f", 1)  // Labs access 91,488
    ]; // 2,026,306

    public static readonly Dictionary<string, BarterItem[]> Keyrings = new()
    {
        ["factory"] =
        [
            new("57347ca924597744596b4e71", 1), // Graphics card 1,163,250
            new("5d1b36a186f7742523398433", 1), // Metal fuel tank 252,737
            new("5d1b371186f774253763a656", 2), // Expeditionary fuel tank 281,250
            new("5d03794386f77420415576f5", 1), // 6-STEN battery 203,280
            new("5b43575a86f77424f443fe62", 2)  // Fuel conditioner 81,606
        ], // 1,982,123
        ["customs"] =
        [
            new("57347ca924597744596b4e71", 1), // Graphics card 1,163,250
            new("5c12613b86f7743bbe2c3f76", 2), // Intelligence folder 333,236
            new("699f0b4c10d277852b0177e9", 1), // Folder of reports for Skier 218,445
            new("5d1b376e86f774252519444e", 1), // Moonshine 194,697
            new("590c651286f7741e566b6461", 2)  // Slim diary 76,538
        ], // 1,986,166
        ["woods"] =
        [
            new("5c0126f40db834002a125382", 1), // Red Rebel 1,287,878
            new("5d1b376e86f774252519444e", 2), // Moonshine 389,394
            new("5d1b371186f774253763a656", 2), // Expeditionary fuel tank 281,250
            new("62a0a124de7ac81993580542", 1)  // Topographic survey maps 48,348
        ], // 2,006,870
        ["shoreline"] =
        [
            new("5c0530ee86f774697952d952", 2), // LEDX 1,344,420
            new("5c052e6986f7746b207bc3c9", 1), // Portable defibrillator 167,629
            new("5af0548586f7743a532b7e99", 1), // Ibuprofen 129,176
            new("5d02797c86f774203f38e30a", 1), // Surv12 94,320
            new("5af0534a86f7743b6f354284", 1), // Ophthalmoscope 86,097
            new("590c657e86f77412b013051d", 1), // Grizzly 79,883
            new("5d02778e86f774203e7dedbe", 1)  // CMS 67,911
        ], // 1,969,436
        ["interchange"] =
        [
            new("57347ca924597744596b4e71", 1), // Graphics card 1,163,250
            new("69bb41c03b5fb75517065960", 1), // Ultralink 382,103
            new("5c05300686f7746dce784e5d", 1), // VPX 131,304
            new("5c12620d86f7743f8b198b72", 1), // Tetriz 109,793
            new("590c37d286f77443be3d7827", 1), // SAS drive 67,993
            new("590c392f86f77444754deb29", 1), // SSD drive 56,720
            new("5c1265fc86f7743f896a21c2", 1), // Broken GPhone 37,263
            new("5af0561e86f7745f5f3ad6ac", 1)  // Powerbank 36,256
        ], // 1,984,682
        ["reserve"] =
        [
            new("57347ca924597744596b4e71", 1), // Graphics card 1,163,250
            new("5d03794386f77420415576f5", 2), // 6-STEN battery 406,560
            new("5d03775b86f774203e7e0c4b", 1), // Phased array element 147,628
            new("5c052f6886f7746b1e3db148", 1), // Military COFDM 104,228
            new("5d0378d486f77420421a5ff4", 1), // Military power filter 87,983
            new("5d0377ce86f774186372f689", 1), // Iridium 60,750
            new("5d0375ff86f774186372f685", 1)  // Military cable 35,712
        ], // 2,006,111
        ["labs"] =
        [
            new("5c1d0c5f86f7744bb2683cf0", 1), // Labs Blue 703,154
            new("6389c8c5dbfd5e4b95197e6b", 1), // Blue Folders 481,943
            new("67c0497068e50a07b10d2576", 1), // SSD with TerraGroup evidence 208,732
            new("5c05300686f7746dce784e5d", 1), // VPX 131,304
            new("5c12620d86f7743f8b198b72", 1), // Tetriz 109,793
            new("62a0a16d0b9d3c46de5b6e97", 1), // Military flash drive 108,618
            new("5c05308086f7746b2101e90b", 1), // Virtex 81,612
            new("5c052fb986f7746b2101e909", 1), // UHF RFID Reader 74,855
            new("590c37d286f77443be3d7827", 1), // SAS drive 67,993
            new("590c621186f774138d11ea29", 1)  // Secure Flash drive 21,642
        ], // 1,989,646
        ["lighthouse"] =
        [
            new("57347ca924597744596b4e71", 1), // Graphics card 1,163,250
            new("69bb41c03b5fb75517065960", 1), // Ultralink 382,103
            new("5d1b33a686f7742523398398", 1), // Purified water 109,437
            new("5c052f6886f7746b1e3db148", 1), // Military COFDM 104,228
            new("5d1b385e86f774252167b98a", 1), // Water filter 95,925
            new("5d0377ce86f774186372f689", 1), // Iridium 60,750
            new("5672cb724bdc2dc2088b456b", 1), // Geiger counter 58,397
            new("5d0375ff86f774186372f685", 1)  // Military cable 35,712
        ], // 2,009,802
        ["streets"] =
        [
            new("57347ca924597744596b4e71", 1), // Graphics card 1,163,250
            new("6389c8c5dbfd5e4b95197e6b", 1), // Blue Folders 481,943
            new("5c12613b86f7743bbe2c3f76", 1), // Intelligence folder 166,618
            new("59e3639286f7741777737013", 1), // Bronze lion 105,138
            new("5c1267ee86f77416ec610f72", 1)  // Prokill medallion 94,625
        ], // 2,011,574
        ["groundzero"] =
        [
            new("57347ca924597744596b4e71", 1), // Graphics card 1,163,250
            new("5d1b36a186f7742523398433", 1), // Metal fuel tank 252,737
            new("5d1b376e86f774252519444e", 1), // Moonshine 194,697
            new("5d1b371186f774253763a656", 1), // Expeditionary fuel tank 140,625
            new("5d1b317c86f7742523398392", 1), // Hand drill 63,838
            new("5d1b2fa286f77425227d1674", 1), // Electric motor 60,040
            new("590c2e1186f77425357b6124", 1), // Toolset 46,526
            new("57347c2e24597744902c94a1", 1), // Power supply unit 39,755
            new("5733279d245977289b77ec24", 1)  // Car battery 37,923
        ], // 1,999,391
        ["labyrinth"] =
        [
            new("5c0126f40db834002a125382", 1), // Red Rebel 1,287,878
            new("601948682627df266209af05", 1), // Taiga-1 570,425
            new("5d1b371186f774253763a656", 1)  // Expeditionary fuel tank 140,625
        ], // 1,998,928
        ["terminal"] =
        [
            new("57347ca924597744596b4e71", 1), // Graphics card 1,163,250
            new("5d1b36a186f7742523398433", 2), // Metal fuel tank 505,474
            new("67586bee39b1b82b0d0f9d06", 1), // Special 40-degree fuel 192,956
            new("5d1b371186f774253763a656", 1)  // Expeditionary fuel tank 140,625
        ], // 2,002,305
        ["other"] =
        [
            new("57347ca924597744596b4e71", 1), // Graphics card 1,163,250
            new("619cbf9e0a7c3a1a2731940a", 1), // Keycard holder case 637,250
            new("5c12620d86f7743f8b198b72", 1), // Tetriz 109,793
            new("590c37d286f77443be3d7827", 1)  // SAS drive 67,993
        ] // 1,978,286
    };
}
