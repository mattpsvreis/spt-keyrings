using System.Reflection;
using EFT.InventoryLogic;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine.UI;

namespace Dark.Keyrings.Client;

public class KeyringWindowWidthPatch : ModulePatch
{
    private const float WindowWidth = 1100f;

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.DeclaredMethod(typeof(InfoWindow), nameof(InfoWindow.Show));
    }

    [PatchPrefix]
    private static void PatchPrefix(InfoWindow __instance, ItemContext itemContext)
    {
        if (!ItemIds.IsSlotItem(itemContext?.Item?.StringTemplateId))
        {
            return;
        }

        var layout = __instance.GetComponent<LayoutElement>();
        if (layout != null)
        {
            layout.preferredWidth = WindowWidth;
        }
    }
}
