using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.DragAndDrop;
using UnityEngine;
using UnityEngine.UI;

namespace Dark.Keyrings.Client;

internal static class MasterCaseLayout
{
    private static bool _logged;
    private static bool _applying;

    public static void Apply(GridWindow window)
    {
        if (_applying || window?._item == null || window._containedGrids == null || !IsMasterCase(window._item))
        {
            return;
        }

        var gridViews = window._containedGrids.GetComponentsInChildren<GridView>(true);
        if (gridViews == null || gridViews.Length == 0)
        {
            gridViews = window._containedGrids.GridViews;
        }

        if (gridViews == null || gridViews.Length == 0)
        {
            LogOnce("Master case window opened with no grid views.");
            return;
        }

        var pockets = new List<GridView>();
        var wallets = new List<GridView>();
        var dogtags = new List<GridView>();
        GridView overflow = null;
        foreach (var gridView in gridViews)
        {
            if (gridView?.Grid == null)
            {
                continue;
            }

            if (gridView.Grid.GridWidth == 1 && gridView.Grid.GridHeight == 1)
            {
                if (GridAllows(gridView.Grid, ItemIds.Roubles) || GridAllows(gridView.Grid, ItemIds.Money))
                {
                    wallets.Add(gridView);
                }
                else if (GridAllows(gridView.Grid, ItemIds.Dogtags))
                {
                    dogtags.Add(gridView);
                }
                else
                {
                    pockets.Add(gridView);
                }
            }
            else if (overflow == null)
            {
                overflow = gridView;
            }
        }

        var utility = new List<GridView>(wallets.Count + dogtags.Count);
        utility.AddRange(wallets);
        utility.AddRange(dogtags);

        if (pockets.Count == 0 || overflow == null)
        {
            LogOnce($"Master case grids were not split: pockets {pockets.Count}, overflow {(overflow == null ? "missing" : "found")}.");
            return;
        }

        _applying = true;
        try
        {
            FreezeLayoutsExceptItemViews(window._containedGrids.transform);

            var columns = (pockets.Count + 1) / 2;
            var firstPocket = RootRect(pockets[0], window._containedGrids.transform);
            var pocketWidth = firstPocket.rect.width > 1f ? firstPocket.rect.width : CellSize();
            var pocketHeight = firstPocket.rect.height > 1f ? firstPocket.rect.height : CellSize() + 18f;
            const float gap = 8f;

            for (var i = 0; i < pockets.Count; i++)
            {
                var column = i % columns;
                var row = i / columns;
                Place(RootRect(pockets[i], window._containedGrids.transform), column * (pocketWidth + gap), row * (pocketHeight + gap));
            }

            var rows = (pockets.Count + columns - 1) / columns;
            var nextY = rows * (pocketHeight + gap);
            if (utility.Count > 0)
            {
                for (var i = 0; i < utility.Count; i++)
                {
                    Place(RootRect(utility[i], window._containedGrids.transform), i * (pocketWidth + gap), nextY);
                }

                nextY += pocketHeight + gap;
            }

            var overflowRect = RootRect(overflow, window._containedGrids.transform);
            var overflowY = nextY + 4f;
            Place(overflowRect, 0f, overflowY);

            var pocketRowWidth = columns * pocketWidth + Math.Max(0, columns - 1) * gap;
            var utilityRowWidth = utility.Count > 0
                ? utility.Count * pocketWidth + Math.Max(0, utility.Count - 1) * gap
                : 0f;
            var contentWidth = Math.Max(Math.Max(pocketRowWidth, utilityRowWidth), overflowRect.rect.width);
            var contentHeight = overflowY + Math.Max(overflowRect.rect.height, CellSize() * 4f);
            FitWindow(window, contentWidth, contentHeight);

            MasterCaseSlotIcons.Apply(pockets, wallets, dogtags);

            var windowRect = window.RectTransform;
            LogOnce($"Master case laid out as {columns} columns by {rows} pocket rows, {utility.Count} wallet and dogtag slots, then the overflow grid. Window {windowRect.rect.width:0}x{windowRect.rect.height:0}.");
        }
        finally
        {
            _applying = false;
        }
    }

    private static void FitWindow(GridWindow window, float contentWidth, float contentHeight)
    {
        const float pad = 10f;
        var caption = CaptionRect(window);
        var captionHeight = caption != null && caption.rect.height > 1f ? caption.rect.height : 28f;
        var windowWidth = contentWidth + pad * 2f;
        var windowHeight = captionHeight + contentHeight + pad * 2f;

        LockWindowSize(window);
        SetWindowSize(window, windowWidth, windowHeight);
        RestoreCaption(window, caption, windowWidth);
        SetWindowSize(window, windowWidth, windowHeight);
        StretchFrame(window);

        var gridsRect = window._containedGrids.transform as RectTransform;
        if (gridsRect == null)
        {
            return;
        }

        gridsRect.anchorMin = new Vector2(0f, 1f);
        gridsRect.anchorMax = new Vector2(0f, 1f);
        gridsRect.pivot = new Vector2(0f, 1f);
        gridsRect.anchoredPosition = new Vector2(pad, -(captionHeight + 4f));
        gridsRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, contentWidth);
        gridsRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, contentHeight);
        SetWindowSize(window, windowWidth, windowHeight);
    }

    private static RectTransform CaptionRect(GridWindow window)
    {
        if (window._captionPanel != null)
        {
            return window._captionPanel.GetComponent<RectTransform>();
        }

        return window.transform.Find("Caption Panel") as RectTransform;
    }

    private static void LockWindowSize(GridWindow window)
    {
        DisableRootSizing(window.RectTransform);
        DisableRootSizing(window._windowTransform);
        var caption = CaptionRect(window);
        if (caption != null)
        {
            foreach (var fitter in caption.GetComponents<ContentSizeFitter>())
            {
                fitter.enabled = false;
            }
        }
    }

    private static void DisableRootSizing(RectTransform rect)
    {
        if (rect == null)
        {
            return;
        }

        foreach (var layout in rect.GetComponents<LayoutGroup>())
        {
            layout.enabled = false;
        }

        foreach (var fitter in rect.GetComponents<ContentSizeFitter>())
        {
            fitter.enabled = false;
        }
    }

    private static void FreezeLayoutsExceptItemViews(Transform root)
    {
        if (root == null)
        {
            return;
        }

        if (root.GetComponent<ItemView>() != null)
        {
            RestoreItemViewLayouts(root);
            return;
        }

        foreach (var layout in root.GetComponents<LayoutGroup>())
        {
            layout.enabled = false;
        }

        foreach (var fitter in root.GetComponents<ContentSizeFitter>())
        {
            fitter.enabled = false;
        }

        for (var i = 0; i < root.childCount; i++)
        {
            FreezeLayoutsExceptItemViews(root.GetChild(i));
        }
    }

    private static void RestoreItemViewLayouts(Transform itemView)
    {
        foreach (var layout in itemView.GetComponentsInChildren<LayoutGroup>(true))
        {
            layout.enabled = true;
        }

        foreach (var fitter in itemView.GetComponentsInChildren<ContentSizeFitter>(true))
        {
            fitter.enabled = true;
        }
    }

    private static void SetWindowSize(GridWindow window, float windowWidth, float windowHeight)
    {
        SizeRect(window.RectTransform, windowWidth, windowHeight);
        if (window._windowTransform != null && window._windowTransform != window.RectTransform)
        {
            SizeRect(window._windowTransform, windowWidth, windowHeight);
        }
    }

    private static void SizeRect(RectTransform rect, float width, float height)
    {
        if (rect == null)
        {
            return;
        }

        rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
        rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
    }

    private static void StretchFrame(GridWindow window)
    {
        if (window._selectBorder == null)
        {
            return;
        }

        var border = window._selectBorder.rectTransform;
        border.anchorMin = Vector2.zero;
        border.anchorMax = Vector2.one;
        border.offsetMin = Vector2.zero;
        border.offsetMax = Vector2.zero;
    }

    private static void RestoreCaption(GridWindow window, RectTransform caption, float windowWidth)
    {
        if (caption == null)
        {
            return;
        }

        caption.anchorMin = new Vector2(0f, 1f);
        caption.anchorMax = new Vector2(0f, 1f);
        caption.pivot = new Vector2(0f, 1f);
        caption.anchoredPosition = Vector2.zero;
        caption.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, windowWidth);

        if (window._headerBackground != null)
        {
            var header = window._headerBackground.rectTransform;
            header.anchorMin = new Vector2(0f, 1f);
            header.anchorMax = new Vector2(0f, 1f);
            header.pivot = new Vector2(0f, 1f);
            header.anchoredPosition = Vector2.zero;
            header.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, windowWidth);
        }

        foreach (var layout in caption.GetComponents<LayoutGroup>())
        {
            layout.enabled = true;
        }

        PlaceCaptionControls(window, caption, windowWidth);
    }

    private static void PlaceCaptionControls(GridWindow window, RectTransform caption, float windowWidth)
    {
        var close = window._closeButton != null
            ? window._closeButton.transform as RectTransform
            : caption.Find("Close Button") as RectTransform;
        var sort = caption.Find("Sort Button") as RectTransform;
        var right = close != null ? close.rect.width : 24f;
        var y = close != null ? close.anchoredPosition.y : 0f;

        if (close != null)
        {
            close.anchorMin = new Vector2(1f, 0.5f);
            close.anchorMax = new Vector2(1f, 0.5f);
            close.pivot = new Vector2(1f, 0.5f);
            close.anchoredPosition = new Vector2(-4f, y);
            right += 8f;
        }

        if (sort != null)
        {
            sort.anchorMin = new Vector2(1f, 0.5f);
            sort.anchorMax = new Vector2(1f, 0.5f);
            sort.pivot = new Vector2(1f, 0.5f);
            sort.anchoredPosition = new Vector2(-right, sort.anchoredPosition.y);
            right += sort.rect.width + 4f;
        }

        for (var i = 0; i < caption.childCount; i++)
        {
            var child = caption.GetChild(i) as RectTransform;
            if (child == null || child == close || child == sort)
            {
                continue;
            }

            if (child.name.IndexOf("Button", StringComparison.OrdinalIgnoreCase) < 0)
            {
                continue;
            }

            child.anchorMin = new Vector2(1f, 0.5f);
            child.anchorMax = new Vector2(1f, 0.5f);
            child.pivot = new Vector2(1f, 0.5f);
            child.anchoredPosition = new Vector2(-right, child.anchoredPosition.y);
            right += child.rect.width + 4f;
        }

        var title = window._caption != null ? window._caption.rectTransform : null;
        if (title != null)
        {
            title.anchorMin = new Vector2(0f, 0.5f);
            title.anchorMax = new Vector2(0f, 0.5f);
            title.pivot = new Vector2(0f, 0.5f);
            title.anchoredPosition = new Vector2(28f, title.anchoredPosition.y);
            title.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, Math.Max(80f, windowWidth - right - 36f));
        }
    }

    private static bool IsMasterCase(CompoundItem item)
    {
        return item.StringTemplateId == ItemIds.MasterKeyCase || item.TemplateId == ItemIds.MasterKeyCase;
    }

    private static bool GridAllows(EFT.InventoryLogic.Grid grid, string templateId)
    {
        if (grid?.Filters == null || string.IsNullOrEmpty(templateId))
        {
            return false;
        }

        foreach (var filter in grid.Filters)
        {
            if (filter?.Filter == null)
            {
                continue;
            }

            foreach (var allowed in filter.Filter)
            {
                if (allowed.ToString() == templateId)
                {
                    return true;
                }
            }
        }

        return false;
    }

    private static RectTransform RootRect(GridView gridView, Transform gridsRoot)
    {
        var current = gridView.transform;
        while (current.parent != null && current.parent != gridsRoot)
        {
            var gridsUnderParent = current.parent.GetComponentsInChildren<GridView>(true);
            if (gridsUnderParent != null && gridsUnderParent.Length > 1)
            {
                break;
            }

            current = current.parent;
        }

        return current as RectTransform ?? gridView.GetComponent<RectTransform>();
    }

    private static void Place(RectTransform rect, float x, float y)
    {
        if (rect == null)
        {
            return;
        }

        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(x, -y);
    }

    private static float CellSize()
    {
        return GridView.CELL_SIZE > 0 ? GridView.CELL_SIZE : 63f;
    }

    private static void LogOnce(string message)
    {
        if (_logged)
        {
            return;
        }

        _logged = true;
        Plugin.Logger.LogInfo(message);
    }
}
