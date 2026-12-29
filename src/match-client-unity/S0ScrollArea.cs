// File:     src/match-client-unity/S0ScrollArea.cs
// Created:  2026-12-27
// Modified: 2026-12-27
// Author:   —
// Spec:     docs/design/ui-mockups (career shell), docs/design/ux-shared-system.md (reflow), Code Standards #20
// Purpose:  The part of a card that scrolls on its own while the page shows columns, and simply shows all of
//           its content while the page stacks.

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TacticalDirector.MatchClientUnity
{
    /// <summary>
    /// Reports the height a card needs for its scrolling part. In a column it may shrink to
    /// <see cref="MinimumHeight"/> and grow into spare space; in a stacked page it is as tall as its content and its
    /// scroll view is off, so the wheel reaches the page.
    /// </summary>
    internal sealed class S0ScrollArea : UIBehaviour, ILayoutElement
    {
        internal S0PanelGrid Grid;
        internal ScrollRect Scroll;
        internal float MinimumHeight;
        /// <summary>Lets rows with a flexible height share a taller area instead of leaving it empty.</summary>
        internal bool FillsWithRows;
        private VerticalLayoutGroup _content;
        private LayoutElement _contentSize;
        private float _natural;

        private bool IsScrolling => Grid.IsColumns;

        internal void Bind(S0PanelGrid grid, ScrollRect scroll, float minimumHeight)
        {
            Grid = grid;
            Scroll = scroll;
            MinimumHeight = minimumHeight;
            _content = scroll.content.GetComponent<VerticalLayoutGroup>();
            _contentSize = scroll.content.gameObject.AddComponent<LayoutElement>();
        }

        /// <summary>
        /// Applies the current mode and content height. Called outside a layout rebuild, because UGUI rejects a
        /// component that is switched or marked dirty inside one. Returns whether anything changed.
        /// </summary>
        internal bool Sync()
        {
            bool changed = false;
            if (Scroll.enabled != IsScrolling)
            {
                Scroll.enabled = IsScrolling;
                if (!IsScrolling)
                {
                    Scroll.content.anchoredPosition = Vector2.zero;
                    Scroll.verticalScrollbar.gameObject.SetActive(false);
                }

                changed = true;
            }

            float fill = FillsWithRows && IsScrolling ? Mathf.Floor(Scroll.viewport.rect.height) : 0f;
            if (!Mathf.Approximately(_contentSize.minHeight, fill))
            {
                _contentSize.minHeight = fill;
                changed = true;
            }

            float natural = _content.preferredHeight;
            if (!Mathf.Approximately(natural, _natural))
            {
                _natural = natural;
                changed = true;
            }

            if (changed)
                LayoutRebuilder.MarkLayoutForRebuild((RectTransform)transform);
            return changed;
        }

        private void LateUpdate() => Sync();

        /// <inheritdoc/>
        public void CalculateLayoutInputHorizontal()
        {
        }

        /// <inheritdoc/>
        public void CalculateLayoutInputVertical()
        {
        }

        /// <inheritdoc/>
        public float minWidth => -1f;
        /// <inheritdoc/>
        public float preferredWidth => -1f;
        /// <inheritdoc/>
        public float flexibleWidth => 1f;
        /// <inheritdoc/>
        public float minHeight => IsScrolling ? Mathf.Min(MinimumHeight, _natural) : _natural;
        /// <inheritdoc/>
        public float preferredHeight => _natural;
        /// <inheritdoc/>
        public float flexibleHeight => IsScrolling ? 1f : 0f;
        /// <inheritdoc/>
        public int layoutPriority => 1;
    }
}
#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-27 | —      | Card scroll area that follows the page's columns/stacked mode. |
#endregion
