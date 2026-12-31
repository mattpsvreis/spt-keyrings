using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using UnityEngine;
using UnityEngine.UI;

namespace Dark.Keyrings.Client;

internal static class MasterCaseSlotIcons
{
    private static readonly Dictionary<string, Item> DummyItems = new();
    private static readonly Dictionary<string, ItemIcon> Icons = new();
    private static bool _loggedFailure;

    public static void Apply(List<GridView> pockets, List<GridView> wallets, List<GridView> dogtags)
    {
        foreach (var pocket in pockets)
        {
            Attach(pocket, UniqueTemplate(pocket?.Grid));
        }

        foreach (var wallet in wallets)
        {
            Attach(wallet, ItemIds.SimpleWallet);
        }

        foreach (var dogtag in dogtags)
        {
            Attach(dogtag, ItemIds.UsecDogtag);
        }
    }

    private static void Attach(GridView gridView, string templateId)
    {
        if (gridView == null || string.IsNullOrEmpty(templateId))
        {
            return;
        }

        var existing = gridView.GetComponentInChildren<MasterCaseSlotIcon>(true);
        if (existing != null)
        {
            existing.Bind(gridView, templateId);
            return;
        }

        var overlay = new GameObject("KeyringsSlotIcon");
        overlay.transform.SetParent(gridView.transform, false);

        var rect = overlay.AddComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(8f, 8f);
        rect.offsetMax = new Vector2(-8f, -8f);
        rect.SetAsFirstSibling();

        var image = overlay.AddComponent<Image>();
        image.raycastTarget = false;
        image.preserveAspect = true;
        image.color = new Color(1f, 1f, 1f, 0.34f);

        var icon = overlay.AddComponent<MasterCaseSlotIcon>();
        icon.Bind(gridView, templateId);
    }

    internal static Sprite ResolveSprite(string templateId)
    {
        if (string.IsNullOrEmpty(templateId))
        {
            return null;
        }

        if (!Icons.TryGetValue(templateId, out var icon) || icon == null)
        {
            var item = DummyItem(templateId);
            if (item == null)
            {
                return null;
            }

            icon = ItemViewFactory.LoadItemIcon(item);
            Icons[templateId] = icon;
        }

        return icon?.Sprite;
    }

    private static Item DummyItem(string templateId)
    {
        if (DummyItems.TryGetValue(templateId, out var cached) && cached != null)
        {
            return cached;
        }

        try
        {
            var factory = Singleton<ItemFactory>.Instance;
            if (factory == null)
            {
                return null;
            }

            var item = factory.CreateItem(MongoID.Generate().ToString(), templateId, null);
            DummyItems[templateId] = item;
            return item;
        }
        catch (Exception exception)
        {
            if (!_loggedFailure)
            {
                _loggedFailure = true;
                Plugin.Logger.LogWarning($"Could not create a slot icon for {templateId}: {exception.Message}");
            }

            return null;
        }
    }

    private static string UniqueTemplate(EFT.InventoryLogic.Grid grid)
    {
        var filters = grid?.Filters;
        if (filters == null)
        {
            return null;
        }

        foreach (var filter in filters)
        {
            var allowedItems = filter?.Filter;
            if (allowedItems == null)
            {
                continue;
            }

            foreach (var allowed in allowedItems)
            {
                var templateId = allowed.ToString();
                if (ItemIds.IsSlotItem(templateId))
                {
                    return templateId;
                }
            }
        }

        return null;
    }
}

public class MasterCaseSlotIcon : MonoBehaviour
{
    private GridView _gridView;
    private Image _image;
    private string _templateId;

    public MasterCaseSlotIcon(IntPtr pointer) : base(pointer)
    {
    }

    internal void Bind(GridView gridView, string templateId)
    {
        _gridView = gridView;
        _templateId = templateId;
        _image = GetComponent<Image>();
        Refresh();
    }

    private void Update()
    {
        Refresh();
    }

    private void Refresh()
    {
        if (_image == null)
        {
            _image = GetComponent<Image>();
        }

        if (_image == null)
        {
            return;
        }

        var sprite = IsOccupied(_gridView) ? null : MasterCaseSlotIcons.ResolveSprite(_templateId);
        var visible = sprite != null;
        if (visible && _image.sprite != sprite)
        {
            _image.sprite = sprite;
        }

        if (_image.enabled != visible)
        {
            _image.enabled = visible;
        }

        if (visible)
        {
            var current = transform;
            if (current.GetSiblingIndex() != 0)
            {
                current.SetAsFirstSibling();
            }
        }
    }

    private static bool IsOccupied(GridView gridView)
    {
        var contained = gridView?.Grid?.ContainedItems;
        return contained != null && contained.Count > 0;
    }
}
