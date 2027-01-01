// File:     src/match-client-unity/S0ScrollRect.cs
// Created:  2026-12-29
// Modified: 2026-12-31 (sideways gesture in wide tables)
// Modified (prior): 2026-12-29 (sideways input counts as Unity counts it)
// Modified (prior): 2026-12-29
// Author:   —
// Spec:     docs/design/ux-shared-system.md (reflow), Code Standards #20
// Purpose:  A scroll view inside a scrolling page: at its end it hands the mouse wheel to the page.

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TacticalDirector.MatchClientUnity
{
    /// <summary>
    /// A vertical, top-anchored scroll view that does not hold the wheel at its limits. A plain
    /// <see cref="ScrollRect"/> uses up every wheel event, so a page in a short window would stop moving under a list.
    /// </summary>
    internal sealed class S0ScrollRect : ScrollRect
    {
        /// <summary>[FIXED] Hidden content under half a pixel cannot be seen, so the view counts as at its limit.</summary>
        private const float LIMIT_TOLERANCE_PX = 0.5f;

        /// <summary>The table that holds this list, when it can also move sideways; else null.</summary>
        internal S0TableView Table;

        /// <inheritdoc/>
        public override void OnScroll(PointerEventData data)
        {
            if (Table != null && Table.TryScroll(data))
                return;
            // The base class moves a vertical view by the sideways part of a gesture when that part is larger.
            Vector2 wheel = data.scrollDelta;
            float down = Mathf.Abs(wheel.x) > Mathf.Abs(wheel.y) ? wheel.x : -wheel.y;
            float above = content.anchoredPosition.y;
            float below = content.rect.height - viewport.rect.height - above;
            bool isAtLimit = down > 0f ? below <= LIMIT_TOLERANCE_PX : down < 0f && above <= LIMIT_TOLERANCE_PX;
            if (isAtLimit && transform.parent != null)
                ExecuteEvents.ExecuteHierarchy(transform.parent.gameObject, data, ExecuteEvents.scrollHandler);
            else
                base.OnScroll(data);
        }
    }
}
#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-29 | —      | PR #606 second review: the wheel reaches the page when a card's list is at its end. |
// | 1.1     | 2026-12-29 | —      | PR #606 third review: a diagonal gesture is judged by the direction the view would move in. |
// | 1.2     | 2026-12-31 | —      | A sideways gesture moves a table with more columns than fit. |
#endregion
