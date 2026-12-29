using System;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.UI.Ragfair;

namespace Dark.Keyrings.Client;

internal static class KeyringItems
{
    public static string ResolveUniqueSlotTemplate(string parentTpl, string slotId)
    {
        var factory = Singleton<ItemFactory>.Instance;
        if (factory?.ItemTemplates == null)
        {
            return null;
        }

        if (!factory.ItemTemplates.TryGetValue(parentTpl, out var template))
        {
            return null;
        }

        var compoundTemplate = template.TryCast<CompoundItemTemplate>();
        if (compoundTemplate?.Slots == null)
        {
            return null;
        }

        foreach (var slot in compoundTemplate.Slots)
        {
            if (slot == null)
            {
                continue;
            }

            if (!string.Equals(slot.ID, slotId, StringComparison.Ordinal) &&
                !string.Equals(slot.Name, slotId, StringComparison.Ordinal))
            {
                continue;
            }

            return GetUniqueFilterTemplate(slot);
        }

        return null;
    }

    private static string GetUniqueFilterTemplate(Slot slot)
    {
        if (slot.Filters == null || slot.Filters.Length == 0)
        {
            return null;
        }

        string uniqueTpl = null;
        foreach (var filter in slot.Filters)
        {
            if (filter?.Filter == null)
            {
                continue;
            }

            foreach (var allowed in filter.Filter)
            {
                var tpl = allowed.ToString();
                if (string.IsNullOrEmpty(tpl))
                {
                    continue;
                }

                if (uniqueTpl == null)
                {
                    uniqueTpl = tpl;
                    continue;
                }

                if (!string.Equals(uniqueTpl, tpl, StringComparison.Ordinal))
                {
                    return null;
                }
            }
        }

        return uniqueTpl;
    }

    public static void RewriteSlotSearch(ref RagfairSearch ragfairSearch)
    {
        if (ragfairSearch == null || ragfairSearch.Type != EFilterType.LinkedSearch)
        {
            return;
        }

        var searchValue = ragfairSearch.StringValue;
        if (string.IsNullOrEmpty(searchValue))
        {
            return;
        }

        var separator = searchValue.IndexOf(':');
        if (separator <= 0 || separator == searchValue.Length - 1)
        {
            return;
        }

        var parentTpl = searchValue.Substring(0, separator);
        var slotId = searchValue.Substring(separator + 1);
        if (!ItemIds.IsSlotItem(parentTpl))
        {
            return;
        }

        var keyTpl = ResolveUniqueSlotTemplate(parentTpl, slotId);
        if (string.IsNullOrEmpty(keyTpl))
        {
            return;
        }

        ragfairSearch = new RagfairSearch(EFilterType.FilterSearch, keyTpl, ragfairSearch.Add);
    }
}
