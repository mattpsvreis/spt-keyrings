using System;
using System.Reflection;
using EFT.InventoryLogic;
using EFT.Settings.Game;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace Dark.Keyrings.Client;

public class MasterCaseWindowPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.DeclaredMethod(typeof(GridWindow), nameof(GridWindow.Show), [
            typeof(CompoundItem),
            typeof(ItemContext),
            typeof(ItemController),
            typeof(ItemUiContext),
            typeof(GameSettingsGroup.EPriorityWindowMode)
        ]);
    }

    [PatchPostfix]
    [HarmonyPriority(Priority.Last)]
    private static void PatchPostfix(GridWindow __instance)
    {
        MasterCaseLayout.Apply(__instance);
    }
}
