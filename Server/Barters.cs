namespace Dark.Keyrings.Server;

internal sealed record BarterItem(string Template, int Count);

internal static class Barters
{
    // BetterFlea last prices from price-history.bin, 2026-12-29.
    // Every requirement is a handbook barter item. Task items, keys, weapons, and provisions are left out.
    public static readonly BarterItem[] MasterCase =
    [
        new("57347ca924597744596b4e71", 1), // Graphics card 1,163,250
        new("5c0530ee86f774697952d952", 1), // LEDX 672,210
        new("5c12613b86f7743bbe2c3f76", 1)  // Intelligence folder 166,618
    ]; // 2,002,078

    public static readonly BarterItem[] KeycardHolder =
    [
        new("6389c8c5dbfd5e4b95197e6b", 1), // Blue Folders 481,943
        new("5c12613b86f7743bbe2c3f76", 1), // Intelligence folder 166,618
        new("5c12620d86f7743f8b198b72", 1), // Tetriz 109,793
        new("590c37d286f77443be3d7827", 1)  // SAS drive 67,993
    ]; // 826,347

    public static readonly Dictionary<string, BarterItem[]> Keyrings = new()
    {
        ["factory"] =
        [
            new("5d1b36a186f7742523398433", 1), // Metal fuel tank 252,737
            new("5d1b371186f774253763a656", 2), // Expeditionary fuel tank 281,250
            new("5d03794386f77420415576f5", 1), // 6-STEN battery 203,280
            new("5b43575a86f77424f443fe62", 2)  // Fuel conditioner 81,606
        ], // 818,873
        ["customs"] =
        [
            new("6389c8c5dbfd5e4b95197e6b", 1), // Blue Folders 481,943
            new("5c12613b86f7743bbe2c3f76", 2)  // Intelligence folder 333,236
        ], // 815,179
        ["woods"] =
        [
            new("5d1b36a186f7742523398433", 1), // Metal fuel tank 252,737
            new("5d03794386f77420415576f5", 1), // 6-STEN battery 203,280
            new("5e2aedd986f7746d404f3aa4", 1), // GreenBat 151,277
            new("5d1b371186f774253763a656", 1), // Expeditionary fuel tank 140,625
            new("62a0a124de7ac81993580542", 1)  // Topographic survey maps 48,348
        ], // 796,267
        ["shoreline"] =
        [
            new("5c0530ee86f774697952d952", 1), // LEDX 672,210
            new("5af0534a86f7743b6f354284", 1), // Ophthalmoscope 86,097
            new("59e3606886f77417674759a5", 1)  // Saline solution 50,244
        ], // 808,551
        ["interchange"] =
        [
            new("5d03775b86f774203e7e0c4b", 1), // Phased array element 147,628
            new("5c12613b86f7743bbe2c3f76", 1), // Intelligence folder 166,618
            new("5e2aedd986f7746d404f3aa4", 1), // GreenBat 151,277
            new("5c05300686f7746dce784e5d", 1), // VPX 131,304
            new("5c12620d86f7743f8b198b72", 1), // Tetriz 109,793
            new("590c37d286f77443be3d7827", 1), // SAS drive 67,993
            new("590c392f86f77444754deb29", 1)  // SSD drive 56,720
        ], // 831,333
        ["reserve"] =
        [
            new("5d03794386f77420415576f5", 2), // 6-STEN battery 406,560
            new("5d03775b86f774203e7e0c4b", 1), // Phased array element 147,628
            new("5c052f6886f7746b1e3db148", 1), // Military COFDM 104,228
            new("5d0378d486f77420421a5ff4", 1), // Military power filter 87,983
            new("5d0377ce86f774186372f689", 1)  // Iridium 60,750
        ], // 807,149
        ["labs"] =
        [
            new("6389c8c5dbfd5e4b95197e6b", 1), // Blue Folders 481,943
            new("5c12613b86f7743bbe2c3f76", 1), // Intelligence folder 166,618
            new("62a0a16d0b9d3c46de5b6e97", 1), // Military flash drive 108,618
            new("590c37d286f77443be3d7827", 1)  // SAS drive 67,993
        ], // 825,172
        ["lighthouse"] =
        [
            new("5d1b36a186f7742523398433", 1), // Metal fuel tank 252,737
            new("5d03794386f77420415576f5", 1), // 6-STEN battery 203,280
            new("5c052f6886f7746b1e3db148", 1), // Military COFDM 104,228
            new("5d1b385e86f774252167b98a", 1), // Water filter 95,925
            new("5d0377ce86f774186372f689", 1), // Iridium 60,750
            new("5672cb724bdc2dc2088b456b", 1), // Geiger counter 58,397
            new("5d0375ff86f774186372f685", 1)  // Military cable 35,712
        ], // 811,029
        ["streets"] =
        [
            new("6389c8c5dbfd5e4b95197e6b", 1), // Blue Folders 481,943
            new("5c12613b86f7743bbe2c3f76", 1), // Intelligence folder 166,618
            new("59e3639286f7741777737013", 1), // Bronze lion 105,138
            new("590c37d286f77443be3d7827", 1)  // SAS drive 67,993
        ], // 821,692
        ["groundzero"] =
        [
            new("5d1b36a186f7742523398433", 1), // Metal fuel tank 252,737
            new("5d1b371186f774253763a656", 1), // Expeditionary fuel tank 140,625
            new("5e2aedd986f7746d404f3aa4", 1), // GreenBat 151,277
            new("59e35de086f7741778269d84", 1), // Electric drill 66,344
            new("5d1b317c86f7742523398392", 1), // Hand drill 63,838
            new("5d1b2fa286f77425227d1674", 1), // Electric motor 60,040
            new("590c2e1186f77425357b6124", 1), // Toolset 46,526
            new("57347c2e24597744902c94a1", 1)  // Power supply unit 39,755
        ], // 821,142
        ["labyrinth"] =
        [
            new("5d1b2f3f86f774252167a52c", 1), // FP-100 filter absorber 266,444
            new("5d1b36a186f7742523398433", 1), // Metal fuel tank 252,737
            new("5d1b371186f774253763a656", 1), // Expeditionary fuel tank 140,625
            new("5d1b385e86f774252167b98a", 1), // Water filter 95,925
            new("62a0a124de7ac81993580542", 1)  // Topographic survey maps 48,348
        ], // 804,079
        ["terminal"] =
        [
            new("5d1b36a186f7742523398433", 2), // Metal fuel tank 505,474
            new("67586bee39b1b82b0d0f9d06", 1), // Special 40-degree fuel 192,956
            new("5d1b385e86f774252167b98a", 1)  // Water filter 95,925
        ], // 794,355
        ["other"] =
        [
            new("6389c8c5dbfd5e4b95197e6b", 1), // Blue Folders 481,943
            new("5c05300686f7746dce784e5d", 1), // VPX 131,304
            new("5c12620d86f7743f8b198b72", 1), // Tetriz 109,793
            new("590c37d286f77443be3d7827", 1)  // SAS drive 67,993
        ] // 791,033
    };
}
