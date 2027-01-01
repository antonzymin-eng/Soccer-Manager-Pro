// File:     src/match-client-unity/S0ColumnRow.cs
// Created:  2026-12-31
// Modified: 2026-12-31
// Author:   —
// Spec:     Interactive Unity client design §5-P7 (owner request December 31, 2026), Code Standards #20
// Purpose:  Places the cells of one table row at the widths that its table shares with every row.

using UnityEngine;
using UnityEngine.UI;

namespace TacticalDirector.MatchClientUnity
{
    /// <summary>
    /// A heading or body row of an <see cref="S0ColumnTable"/>. Its active children are the shown columns in order. It
    /// reads the table's widths, so a changed width needs one layout pass and no change to any cell.
    /// </summary>
    internal sealed class S0ColumnRow : LayoutGroup
    {
        internal S0ColumnTable Table;
        /// <summary>How far each cell starts before its column, so that a heading's focus ring stays clear of its word.</summary>
        internal float Inset;

        /// <inheritdoc/>
        public override void CalculateLayoutInputHorizontal()
        {
            base.CalculateLayoutInputHorizontal();
            SetLayoutInputForAxis(0f, 0f, 1f, 0);
        }

        /// <inheritdoc/>
        public override void SetLayoutHorizontal()
        {
            float x = padding.left;
            for (int i = 0; i < rectChildren.Count && i < Table.Widths.Count; i++)
            {
                float width = Table.Widths[i], lead = Table.Lead(i);
                SetChildAlongAxis(rectChildren[i], 0, x + lead - Inset, width - lead + Inset);
                x += width + S0UiConstants.GAP;
            }
        }

        /// <inheritdoc/>
        public override void CalculateLayoutInputVertical()
        {
            float height = 0f;
            foreach (RectTransform cell in rectChildren)
                height = Mathf.Max(height, LayoutUtility.GetPreferredHeight(cell));
            SetLayoutInputForAxis(height + padding.vertical, height + padding.vertical, 0f, 1);
        }

        /// <inheritdoc/>
        public override void SetLayoutVertical()
        {
            foreach (RectTransform cell in rectChildren)
                SetChildAlongAxis(cell, 1, padding.top, rectTransform.rect.height - padding.vertical);
        }
    }
}
#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-31 | —      | Row of a table whose columns the player can arrange. |
#endregion
