// File:     src/match-client-unity/tests/S0ColumnTableTests.cs
// Created:  2026-12-31
// Modified: 2026-12-31
// Author:   —
// Spec:     Interactive Unity client design §5-P7, Code Standards #20
// Purpose:  Headings and rows share one arrangement: dragging, hidden columns, and tables wider than their window.

using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

using TacticalDirector.ClientApp;

namespace TacticalDirector.MatchClientUnity.Tests
{
    /// <summary>Builds a small table whose rows sit in a scroll view, as every career table's do.</summary>
    public sealed class S0ColumnTableTests
    {
        private const int A = 0, NAME = 1, B = 2, EXTRA = 3, ROWS = 2;
        private const float ROOM = 400f;

        private GameObject _root;
        private S0ColumnTable _table;
        private int _sorted;

        /// <summary>One table with three of its four columns on show.</summary>
        [SetUp]
        public void SetUp()
        {
            _sorted = -1;
            _root = new GameObject("Root", typeof(RectTransform), typeof(Canvas));
            var ui = new S0UiFactory(Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"), 1f);
            RectTransform card = ui.Column("Card", _root.transform, 0);
            card.anchorMin = card.anchorMax = new Vector2(0.5f, 0.5f);
            card.sizeDelta = new Vector2(ROOM + S0UiConstants.PADDING * 2 + S0UiConstants.GAP * 2, 300f);
            var layout = new ColumnLayout(new[]
            {
                new TableColumn("a", "", "", "", 100, 50), new TableColumn("name", "", "", "", 200, 100, isRequired: true),
                new TableColumn("b", "", "", "", 100, 50), new TableColumn("extra", "", "", "", 100, 90, false)
            });
            _table = new S0ColumnTable(ui, layout, card, _ => false, (_, __, ___) => { }, column => () => _sorted = column)
            {
                OnArrange = change => change()
            };
            ui.ScrollArea(_table.Body, ui.Grid("Page", _root.transform, out _), out RectTransform rows);
            for (int i = 0; i < ROWS; i++)
                _table.AddRow(ui.ColumnListRow("Row", rows, _table, 20));
            Settle();
        }

        /// <summary>Removes the table.</summary>
        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_root);

        /// <summary>The first arrangement, and a cell that is built only when its column is shown.</summary>
        [Test]
        public void RowsLineUpWithTheHeadings()
        {
            AssertAligned(100, 200, 100);
            Assert.IsNull(_table.Cell(0, EXTRA));
            _table.Layout.Show(EXTRA);
            _table.Layout.Hide(A);
            _table.Layout.MoveTo(EXTRA, 0);
            Settle();
            Assert.IsNotNull(_table.Cell(0, EXTRA));
            Assert.IsFalse(_table.Cell(0, A).gameObject.activeSelf);
            AssertAligned(100, 200, 100);
        }

        /// <summary>
        /// A dragged edge resizes the cells below it, and the columns before it keep their widths. Outside play mode the
        /// editor lays out every group under a changed one, so this cannot show whether the table marks its rows itself.
        /// </summary>
        [Test]
        public void DraggingAnEdgeResizesTheColumnInEveryRow()
        {
            S0DragHandle edge = Heading(NAME).transform.Find("Column edge").GetComponent<S0DragHandle>();
            Drag(edge, 30f, () => AssertAligned(100, 230, 70));
            AssertAligned(100, 230, 70);
            Drag(edge, -80f, () => AssertAligned(100, 150, 150));
            AssertAligned(100, 150, 150);
            edge.DoubleClicked();
            Settle();
            Assert.IsFalse(_table.Layout.HasOwnWidth(NAME));
            Assert.IsTrue(_table.Layout.HasOwnWidth(A));
        }

        /// <summary>A dragged heading moves its column and does not sort; a click sorts.</summary>
        [Test]
        public void DraggingAHeadingMovesTheColumn()
        {
            Assert.IsFalse(Drag(Heading(A).GetComponent<S0DragHandle>(), 250f).eligibleForClick);
            CollectionAssert.AreEqual(new[] { NAME, A, B }, _table.Layout.Shown);
            AssertAligned(200, 100, 100);
            Drag(Heading(B).GetComponent<S0DragHandle>(), -900f);
            CollectionAssert.AreEqual(new[] { B, NAME, A }, _table.Layout.Shown);
            Drag(Heading(NAME).GetComponent<S0DragHandle>(), 5f);
            CollectionAssert.AreEqual(new[] { B, NAME, A }, _table.Layout.Shown, "A short drag leaves the column in place.");
            Assert.AreEqual(-1, _sorted);
            Heading(NAME).onClick.Invoke();
            Assert.AreEqual(NAME, _sorted);
            Assert.AreEqual(3, _table.Headings.Count);
            Assert.AreSame(Heading(B), _table.Headings[0]);
        }

        /// <summary>More columns than fit: the table moves sideways between its ends and shows a focused heading.</summary>
        [Test]
        public void AWideTableScrollsSideways()
        {
            Assert.IsFalse(_table.View.IsWide);
            _table.View.ScrollBy(50f);
            Assert.AreEqual(0f, Left(), 0.01f);
            _table.Layout.SetWidth(NAME, 500);
            Settle();
            Assert.IsTrue(_table.View.IsWide);
            AssertAligned(50, 500, 50);
            const float HIDDEN = 600f - ROOM;
            _table.View.Reveal((RectTransform)Heading(B).transform);
            Assert.That(Left(), Is.LessThan(-S0UiConstants.GAP));
            _table.View.ScrollBy(9999f);
            Assert.AreEqual(-HIDDEN, Left(), 0.01f);
            Settle();
            Assert.AreEqual(-HIDDEN, Left(), 0.01f, "A new layout keeps the place.");
            _table.View.Reveal((RectTransform)Heading(A).transform);
            Assert.That(Left(), Is.GreaterThan(-HIDDEN));
            _table.View.ScrollToShare(1f);
            _table.Layout.ClearWidth(NAME);
            Settle();
            Assert.IsFalse(_table.View.IsWide);
            Assert.AreEqual(0f, Left(), 0.01f);
        }

        private void Settle()
        {
            _table.Arrange(ROWS);
            Canvas.ForceUpdateCanvases();
        }

        private float Left() => _table.Body.offsetMin.x;

        private Button Heading(int column)
        {
            for (int i = 0; i < _table.Layout.Shown.Count; i++)
                if (_table.Layout.Shown[i] == column)
                    return _table.Headings[i];
            return null;
        }

        private PointerEventData Drag(S0DragHandle handle, float distance, System.Action beforeEnd = null)
        {
            // An overlay canvas places its nodes in screen pixels.
            var data = new PointerEventData(null) { position = handle.transform.position, eligibleForClick = true };
            handle.OnBeginDrag(data);
            data.position += new Vector2(distance, 0f);
            handle.OnDrag(data);
            Canvas.ForceUpdateCanvases();
            beforeEnd?.Invoke();
            handle.OnEndDrag(data);
            Settle();
            return data;
        }

        private void AssertAligned(params float[] widths)
        {
            Assert.That(_table.Widths, Is.EqualTo(widths).Within(1f));
            for (int row = 0; row < ROWS; row++)
            {
                float x = S0UiConstants.PADDING;
                for (int place = 0; place < widths.Length; place++)
                {
                    var cell = (RectTransform)_table.Cell(row, _table.Layout.Shown[place]).transform;
                    float heading = ((RectTransform)_table.Headings[place].transform).offsetMin.x + S0UiConstants.GAP / 2;
                    Assert.AreEqual(x, cell.offsetMin.x, 1.5f, "row " + row + " place " + place);
                    Assert.AreEqual(widths[place], cell.rect.width, 1f, "row " + row + " place " + place);
                    Assert.AreEqual(heading, cell.offsetMin.x, 0.01f, "heading " + place);
                    x += widths[place] + S0UiConstants.GAP;
                }
            }
        }
    }
}
#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-31 | —      | Alignment, dragging, hidden columns and sideways scrolling. |
#endregion
