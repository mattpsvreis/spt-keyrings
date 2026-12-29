using System;
using System.Reflection;
using EFT;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using SPTushonka.Reflection.Patching;

namespace Dark.Keyrings.Client;

public class LoggerBonePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.DeclaredMethod(
            typeof(ObjectsFactory.PoolLogger),
            nameof(ObjectsFactory.PoolLogger.Log),
            [typeof(Il2CppMicrosoft.Extensions.Logging.LogLevel), typeof(string), typeof(Il2CppReferenceArray<Il2CppSystem.Object>)]);
    }

    [PatchPrefix]
    private static bool PatchPrefix(string format)
    {
        return format == null || !format.StartsWith("bone mod_mount_", StringComparison.Ordinal);
    }
}
