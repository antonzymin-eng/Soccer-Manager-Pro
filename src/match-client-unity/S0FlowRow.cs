// File:     src/match-client-unity/S0FlowRow.cs
// Created:  2026-12-27
// Modified: 2026-12-31 (space between lines)
// Modified (prior): 2026-12-27
// Author:   —
// Spec:     docs/design/ui-mockups (top bar, action bar), docs/design/ux-shared-system.md (reflow),
//           Code Standards #20
// Purpose:  The mockups' single-line bars, which wrap onto more lines instead of clipping at 200% text.

using UnityEngine;
using UnityEngine.UI;

namespace TacticalDirector.MatchClientUnity
{
    /// <summary>
    /// Places children left to right at their preferred widths and starts a new line when the next one does not
    /// fit. <see cref="RightGroup"/> and every child after it on its line sit against the right edge.
    /// </summary>
    internal sealed class S0FlowRow : LayoutGroup
    {
        internal float Gap;
        /// <summary>Height of each line, unless one of its children is taller.</summary>
        internal float MinimumHeight;
        /// <summary>Space between two lines; none by default, because a bar's lines already have a minimum height.</summary>
        internal float LineGap;
        internal RectTransform RightGroup;

        /// <inheritdoc/>
        public override void CalculateLayoutInputHorizontal()
        {
            base.CalculateLayoutInputHorizontal();
            float preferred = padding.horizontal;
            for (int i = 0; i < rectChildren.Count; i++)
                preferred += LayoutUtility.GetPreferredWidth(rectChildren[i]) + (i == 0 ? 0f : Gap);
            SetLayoutInputForAxis(0f, preferred, 1f, 0);
        }

        /// <inheritdoc/>
        public override void SetLayoutHorizontal()
        {
            int first = 0;
            while (first < rectChildren.Count)
            {
                int end = LineEnd(first, out float used);
                float x = padding.left;
                float spare = Mathf.Max(0f, Width - used);
                for (int i = first; i < end; i++)
                {
                    if (rectChildren[i] == RightGroup)
                        x += spare;
                    float width = ChildWidth(i);
                    SetChildAlongAxis(rectChildren[i], 0, x, width);
                    x += width + Gap;
                }

                first = end;
            }
        }

        /// <inheritdoc/>
        public override void CalculateLayoutInputVertical()
        {
            float height = padding.vertical;
            for (int first = 0; first < rectChildren.Count; first = LineEnd(first, out _))
                height += LineHeight(first, LineEnd(first, out _)) + (first == 0 ? 0f : LineGap);
            SetLayoutInputForAxis(height, height, 0f, 1);
        }

        /// <inheritdoc/>
        public override void SetLayoutVertical()
        {
            float y = padding.top;
            for (int first = 0; first < rectChildren.Count;)
            {
                int end = LineEnd(first, out _);
                float line = LineHeight(first, end);
                for (int i = first; i < end; i++)
                {
                    float height = LayoutUtility.GetPreferredHeight(rectChildren[i]);
                    SetChildAlongAxis(rectChildren[i], 1, y + (line - height) * 0.5f, height);
                }

                y += line + LineGap;
                first = end;
            }
        }

        private float Width => rectTransform.rect.width - padding.horizontal;

        // Rounded up: a label laid out a fraction narrower than its text would wrap.
        private float ChildWidth(int index) =>
            Mathf.Min(Mathf.Ceil(LayoutUtility.GetPreferredWidth(rectChildren[index])), Width);

        private int LineEnd(int first, out float used)
        {
            used = ChildWidth(first);
            int end = first + 1;
            while (end < rectChildren.Count && used + Gap + ChildWidth(end) <= Width && !MovesGroupDown(end, used))
                used += Gap + ChildWidth(end++);
            return end;
        }

        // The right-hand group stays together: it takes the next line when it fits there whole but not here.
        private bool MovesGroupDown(int index, float used)
        {
            if (rectChildren[index] != RightGroup)
                return false;
            float group = -Gap;
            for (int i = index; i < rectChildren.Count; i++)
                group += Gap + ChildWidth(i);
            return group <= Width && used + Gap + group > Width;
        }

        private float LineHeight(int first, int end)
        {
            float height = MinimumHeight;
            for (int i = first; i < end; i++)
                height = Mathf.Max(height, LayoutUtility.GetPreferredHeight(rectChildren[i]));
            return height;
        }
    }
}
#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-27 | —      | Wrapping bar with a right-aligned group. |
// | 1.1     | 2026-12-31 | —      | Space between the lines of a wrapped group of controls. |
#endregion
