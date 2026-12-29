using System;
using System.Reflection;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace Dark.Keyrings.Client;

public class MissingSlotViewPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.DeclaredMethod(typeof(ContainerCollectionView), nameof(ContainerCollectionView.GetViewForSlot));
    }

    [PatchPrefix]
    private static bool PatchPrefix(ContainerCollectionView __instance, IContainer container, ref ContainerCollectionView.SlotView __result)
    {
        if (container == null || __instance.ContainerBones.ContainsKey(container))
        {
            return true;
        }

        if (container.ID?.StartsWith("mod_mount_", StringComparison.Ordinal) != true)
        {
            return true;
        }

        __result = null;
        return false;
    }
}
