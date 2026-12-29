// File:     src/match-client-unity/tests/S0ScrollRectTests.cs
// Created:  2026-12-29
// Modified: 2026-12-29
// Author:   —
// Spec:     docs/design/ux-shared-system.md (reflow), Code Standards #20
// Purpose:  Lock which view a wheel or trackpad gesture moves: the list under the pointer until its end, then the page.

using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TacticalDirector.MatchClientUnity.Tests
{
    /// <summary>A 100 px list with 300 px of rows inside a 200 px page with 600 px of content.</summary>
    public sealed class S0ScrollRectTests
    {
        /// <summary>[FIXED] Scroll offsets in pixels from the top.</summary>
        private const float TOP = 0f, MIDDLE = 100f, LIST_END = 200f;

        private GameObject _root;

        /// <summary>Removes the canvas built by a test.</summary>
        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_root);

        /// <summary>Unity turns a positive x and a negative y into downward movement and follows the larger of the two.</summary>
        [TestCase(0f, -1f, TOP, true, 1)]
        [TestCase(0f, -1f, LIST_END, false, 1)]
        [TestCase(0f, 1f, LIST_END, true, -1)]
        [TestCase(0f, 1f, TOP, false, -1)]
        [TestCase(3f, 1f, TOP, true, 1, TestName = "{m}(review case: diagonal, list at its top)")]
        [TestCase(3f, 1f, LIST_END, false, 1)]
        [TestCase(-3f, -1f, LIST_END, true, -1)]
        [TestCase(-3f, -1f, TOP, false, -1)]
        [TestCase(1f, 3f, TOP, false, -1)]
        [TestCase(1f, 3f, MIDDLE, true, -1)]
        [TestCase(1f, 1f, TOP, false, -1)]
        [TestCase(1f, -1f, LIST_END, false, 1)]
        public void GestureMovesTheListUntilItsEndAndThenThePage(float x, float y, float listAt, bool movesList, int direction)
        {
            _root = new GameObject("S0ScrollRect test", typeof(Canvas), typeof(EventSystem));
            ScrollRect page = View("Page", _root.transform, 200f, 600f, MIDDLE);
            ScrollRect list = View("List", page.content, 100f, 300f, listAt);

            ExecuteEvents.ExecuteHierarchy(list.content.gameObject,
                new PointerEventData(_root.GetComponent<EventSystem>()) { scrollDelta = new Vector2(x, y) }, ExecuteEvents.scrollHandler);

            Assert.That(System.Math.Sign(Mathf.Round(list.content.anchoredPosition.y - listAt)), Is.EqualTo(movesList ? direction : 0), "List");
            Assert.That(System.Math.Sign(Mathf.Round(page.content.anchoredPosition.y - MIDDLE)), Is.EqualTo(movesList ? 0 : direction), "Page");
        }

        private static ScrollRect View(string name, Transform parent, float height, float contentHeight, float offset)
        {
            RectTransform view = Box(name, parent, height);
            RectTransform content = Box(name + " content", view, contentHeight);
            content.anchoredPosition = new Vector2(0f, offset);
            var scroll = view.gameObject.AddComponent<S0ScrollRect>();
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 10f;
            scroll.viewport = view;
            scroll.content = content;
            return scroll;
        }

        private static RectTransform Box(string name, Transform parent, float height)
        {
            var box = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            box.SetParent(parent, false);
            box.anchorMin = box.anchorMax = box.pivot = new Vector2(0f, 1f);
            box.sizeDelta = new Vector2(100f, height);
            return box;
        }
    }
}
#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-29 | —      | Vertical, sideways and diagonal gestures at the top, middle and end of a list (PR #606 third review). |
#endregion
