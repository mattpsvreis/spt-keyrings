using System.Reflection;
using EFT.UI;
using EFT.UI.Ragfair;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace Dark.Keyrings.Client;

public class KeyringSlotLinkedSearchPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.DeclaredMethod(typeof(ItemUiContext), nameof(ItemUiContext.ExternalRagfairSearch));
    }

    [PatchPrefix]
    private static void PatchPrefix(ref RagfairSearch ragfairSearch)
    {
        KeyringItems.RewriteSlotSearch(ref ragfairSearch);
    }
}
