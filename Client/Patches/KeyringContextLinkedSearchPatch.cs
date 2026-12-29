using System.Reflection;
using EFT.UI;
using EFT.UI.Ragfair;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace Dark.Keyrings.Client;

public class KeyringContextLinkedSearchPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.DeclaredMethod(typeof(BaseItemContextInteractions), nameof(BaseItemContextInteractions.Search));
    }

    [PatchPrefix]
    private static void PatchPrefix(ref RagfairSearch ragfairSearch)
    {
        KeyringItems.RewriteSlotSearch(ref ragfairSearch);
    }
}
