// File:     src/match-client-unity/S0PanelGrid.cs
// Created:  2026-12-27
// Modified: 2026-12-27
// Author:   —
// Spec:     docs/design/ui-mockups (career shell), docs/design/ux-shared-system.md (reflow), Code Standards #20
// Purpose:  The mockups' card columns: side by side at full window height where they fit, stacked where they do not.

using UnityEngine;
using UnityEngine.UI;

namespace TacticalDirector.MatchClientUnity
{
    /// <summary>
    /// Content of a page's scroll view. Each child is a column whose LayoutElement gives its minimum width and its
    /// share of the spare width. While every minimum fits, the columns fill the viewport and the cards inside them
    /// scroll on their own; otherwise (narrow window, 200% text) they stack at full height and the page scrolls.
    /// </summary>
    internal sealed class S0PanelGrid : LayoutGroup
    {
        internal RectTransform Viewport;
        internal float Gap;
        private float _viewportHeight = -1f;

        /// <summary>Whether the columns are side by side. Only width decides this, so it cannot oscillate with height.</summary>
        internal bool IsColumns { get; private set; } = true;

        /// <inheritdoc/>
        public override void CalculateLayoutInputHorizontal()
        {
            base.CalculateLayoutInputHorizontal();
            SetLayoutInputForAxis(0f, 0f, 1f, 0);
        }

        /// <inheritdoc/>
        public override void SetLayoutHorizontal()
        {
            float width = rectTransform.rect.width - padding.horizontal;
            float spare = width - Gap * Mathf.Max(0, rectChildren.Count - 1);
            float shares = 0f;
            for (int i = 0; i < rectChildren.Count; i++)
            {
                spare -= LayoutUtility.GetMinWidth(rectChildren[i]);
                shares += LayoutUtility.GetFlexibleWidth(rectChildren[i]);
            }

            IsColumns = spare >= 0f;
            float x = padding.left;
            for (int i = 0; i < rectChildren.Count; i++)
            {
                RectTransform child = rectChildren[i];
                if (!IsColumns)
                {
                    SetChildAlongAxis(child, 0, padding.left, width);
                    continue;
                }

                float share = shares > 0f ? spare * LayoutUtility.GetFlexibleWidth(child) / shares : 0f;
                float column = Mathf.Floor(LayoutUtility.GetMinWidth(child) + share);
                SetChildAlongAxis(child, 0, x, column);
                x += column + Gap;
            }
        }

        /// <inheritdoc/>
        public override void CalculateLayoutInputVertical()
        {
            float height = 0f;
            for (int i = 0; i < rectChildren.Count; i++)
            {
                height = IsColumns
                    ? Mathf.Max(height, LayoutUtility.GetMinHeight(rectChildren[i]))
                    : height + LayoutUtility.GetPreferredHeight(rectChildren[i]) + (i == 0 ? 0f : Gap);
            }

            _viewportHeight = Viewport.rect.height;
            height += padding.vertical;
            if (IsColumns)
                height = Mathf.Max(height, _viewportHeight);
            SetLayoutInputForAxis(height, height, 0f, 1);
        }

        /// <inheritdoc/>
        public override void SetLayoutVertical()
        {
            float y = padding.top;
            for (int i = 0; i < rectChildren.Count; i++)
            {
                float height = IsColumns
                    ? rectTransform.rect.height - padding.vertical
                    : LayoutUtility.GetPreferredHeight(rectChildren[i]);
                SetChildAlongAxis(rectChildren[i], 1, y, height);
                if (!IsColumns)
                    y += height + Gap;
            }
        }

        // The grid is its own layout root, so a viewport that only changes height does not dirty it.
        private void LateUpdate()
        {
            if (!Mathf.Approximately(Viewport.rect.height, _viewportHeight))
                SetDirty();
        }
    }
}
#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-27 | —      | Weighted card columns that fill the window, or stack when their minimum widths do not fit. |
#endregion
