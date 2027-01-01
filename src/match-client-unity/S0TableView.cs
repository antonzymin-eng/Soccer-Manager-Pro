// File:     src/match-client-unity/S0TableView.cs
// Created:  2026-12-31
// Modified: 2026-12-31
// Author:   —
// Spec:     Interactive Unity client design §5-P7 (owner request December 31, 2026), Code Standards #20
// Purpose:  Holds a table's heading and rows together, and scrolls them sideways when the columns do not fit.

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TacticalDirector.MatchClientUnity
{
    /// <summary>
    /// The window onto one <see cref="S0ColumnTable"/>. Its only laid-out child is at least as wide as this window. A
    /// thumb along the bottom, a sideways wheel gesture, Shift with the wheel and the arrow keys move a wider one.
    /// </summary>
    internal sealed class S0TableView : LayoutGroup, IScrollHandler
    {
        internal S0ColumnTable Table;
        internal Scrollbar Bar;
        /// <summary>How far one wheel step moves the table, in client pixels.</summary>
        internal float WheelStep;
        private float _tableWidth, _offset;

        /// <summary>Whether part of the table is out of sight.</summary>
        internal bool IsWide => Hidden > 0f;

        // Less than a pixel cannot be seen.
        private float Hidden => _tableWidth - rectTransform.rect.width >= 1f ? _tableWidth - rectTransform.rect.width : 0f;

        private float BarRoom => IsWide ? S0UiConstants.SCROLLBAR_WIDTH + S0UiConstants.GAP / 2 : 0f;

        /// <inheritdoc/>
        public override void CalculateLayoutInputHorizontal()
        {
            base.CalculateLayoutInputHorizontal();
            SetLayoutInputForAxis(0f, 0f, 1f, 0);
        }

        /// <inheritdoc/>
        public override void SetLayoutHorizontal()
        {
            // A parent lays out before its children, so the rows below already read these widths.
            _tableWidth = Table.Fit(rectTransform.rect.width);
            _offset = Mathf.Clamp(_offset, 0f, Hidden);
            foreach (RectTransform child in rectChildren)
                SetChildAlongAxis(child, 0, -_offset, _tableWidth);
        }

        /// <inheritdoc/>
        public override void CalculateLayoutInputVertical()
        {
            float least = 0f, preferred = 0f, flexible = 0f;
            foreach (RectTransform child in rectChildren)
            {
                least = Mathf.Max(least, LayoutUtility.GetMinHeight(child));
                preferred = Mathf.Max(preferred, LayoutUtility.GetPreferredHeight(child));
                flexible = Mathf.Max(flexible, LayoutUtility.GetFlexibleHeight(child));
            }

            SetLayoutInputForAxis(least + BarRoom, preferred + BarRoom, flexible, 1);
        }

        /// <inheritdoc/>
        public override void SetLayoutVertical()
        {
            foreach (RectTransform child in rectChildren)
                SetChildAlongAxis(child, 1, 0f, rectTransform.rect.height - BarRoom);
        }

        /// <summary>Moves a wide table by <paramref name="distance"/> client pixels to the right, within its ends.</summary>
        internal void ScrollBy(float distance) => ScrollTo(_offset + distance);

        /// <summary>Moves a wide table so that <paramref name="item"/> is in sight.</summary>
        internal void Reveal(RectTransform item)
        {
            if (!IsWide)
                return;
            Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(rectTransform, item);
            Rect visible = rectTransform.rect;
            // A row is as wide as the table, so it is always partly in sight.
            if (bounds.size.x > visible.width)
                return;
            ScrollBy(Mathf.Max(0f, bounds.max.x - visible.xMax) - Mathf.Max(0f, visible.xMin - bounds.min.x));
        }

        /// <summary>Uses a sideways wheel gesture, or a plain one with Shift. Returns whether the gesture was used.</summary>
        internal bool TryScroll(PointerEventData data)
        {
            Vector2 wheel = data.scrollDelta;
            bool isSideways = Mathf.Abs(wheel.x) > Mathf.Abs(wheel.y);
            if (!IsWide || (!isSideways && !Input.GetKey(KeyCode.LeftShift) && !Input.GetKey(KeyCode.RightShift)))
                return false;
            ScrollBy((isSideways ? wheel.x : -wheel.y) * WheelStep);
            return true;
        }

        /// <inheritdoc/>
        public void OnScroll(PointerEventData data)
        {
            if (!TryScroll(data) && transform.parent != null)
                ExecuteEvents.ExecuteHierarchy(transform.parent.gameObject, data, ExecuteEvents.scrollHandler);
        }

        /// <summary>Moves the table to a share of its hidden width, from the thumb.</summary>
        internal void ScrollToShare(float share) => ScrollTo(share * Hidden);

        private void ScrollTo(float offset)
        {
            _offset = Mathf.Clamp(offset, 0f, Hidden);
            foreach (RectTransform child in rectChildren)
                child.anchoredPosition = new Vector2(child.pivot.x * child.rect.width - _offset, child.anchoredPosition.y);
        }

        // Outside the layout pass, which may not switch objects on or off.
        private void LateUpdate()
        {
            if (Bar.gameObject.activeSelf != IsWide)
                Bar.gameObject.SetActive(IsWide);
            if (!IsWide)
                return;
            Bar.size = rectTransform.rect.width / _tableWidth;
            Bar.SetValueWithoutNotify(_offset / Hidden);
        }
    }
}
#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-31 | —      | Sideways scrolling for tables with more columns than fit. |
#endregion
