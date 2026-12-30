using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using Il2CppInterop.Runtime.Injection;
using SPTushonka.Reflection.Patching;

namespace Dark.Keyrings.Client;

[BepInPlugin("com.dark.keyrings", "Keyrings", "1.2.1")]
[BepInDependency("com.sptushonka.core")]
public class Plugin : BasePlugin
{
    internal static ManualLogSource Logger;

    public override void Load()
    {
        Logger = Log;
        ClassInjector.RegisterTypeInIl2Cpp<MasterCaseSlotIcon>();
        new LoggerBonePatch().Enable();
        new MissingSlotViewPatch().Enable();
        new KeyringWindowWidthPatch().Enable();
        new MasterCaseWindowPatch().Enable();
        new KeyringSlotLinkedSearchPatch().Enable();
        new KeyringContextLinkedSearchPatch().Enable();
        ModulePatch.Summarise("Keyrings");
        Log.LogInfo("Keyrings client loaded.");
    }
}
