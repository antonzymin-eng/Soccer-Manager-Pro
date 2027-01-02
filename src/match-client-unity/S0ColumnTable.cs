// File:     src/match-client-unity/S0ColumnTable.cs
// Created:  2026-12-31
// Modified: 2026-12-31
// Author:   —
// Spec:     Interactive Unity client design §5-P7 (owner request December 31, 2026), Code Standards #20
// Purpose:  A table whose columns the player can add, remove, move and resize, by mouse on its headings.

using System;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

using TacticalDirector.ClientApp;

namespace TacticalDirector.MatchClientUnity
{
    /// <summary>
    /// The heading, rows and mouse handling for one <see cref="ColumnLayout"/>. A cell is built the first time its
    /// column is shown, so columns that are never shown cost nothing. The owner fills the cells.
    /// </summary>
    internal sealed class S0ColumnTable
    {
        private sealed class Row
        {
            internal S0ColumnRow Group;
            internal Component[] Cells;
            internal int Revision;
        }

        private readonly S0UiFactory _ui;
        private readonly Func<int, UnityAction> _sort;
        private readonly Predicate<int> _isCentred;
        private readonly Action<int, int, Text> _onCell;
        private readonly List<Row> _rows = new List<Row>();
        private readonly List<Image> _bars = new List<Image>();
        private readonly List<Button> _headings = new List<Button>();
        private readonly Row _heading;
        private readonly RectTransform _marker;
        private float _dragStart, _widthStart;

        /// <summary>A table at the end of <paramref name="card"/>, still without rows.</summary>
        /// <param name="ui">Builds the controls.</param>
        /// <param name="layout">The player's arrangement.</param>
        /// <param name="card">The card that holds the table.</param>
        /// <param name="isCentred">Whether a column's heading and cells are centred.</param>
        /// <param name="onCell">Styles a new cell, given its row, column and label.</param>
        /// <param name="sort">The action of each column's heading, or null when the table cannot be sorted.</param>
        internal S0ColumnTable(S0UiFactory ui, ColumnLayout layout, RectTransform card, Predicate<int> isCentred,
            Action<int, int, Text> onCell, Func<int, UnityAction> sort = null)
        {
            _ui = ui;
            _sort = sort;
            _isCentred = isCentred;
            _onCell = onCell;
            Layout = layout;
            Body = ui.TableView(card, this, out S0TableView view, out S0ColumnRow heading);
            View = view;
            _heading = NewRow(heading);
            _marker = ui.Overlay("Drop marker", heading.transform);
            S0UiFactory.Fill(_marker, S0UiConstants.ACCENT_COLOR);
            _marker.anchorMin = Vector2.zero;
            _marker.anchorMax = new Vector2(0, 1);
            _marker.sizeDelta = new Vector2(S0UiConstants.ACCENT_BAR_WIDTH, 0);
            _marker.gameObject.SetActive(false);
        }

        /// <summary>The player's arrangement.</summary>
        internal ColumnLayout Layout { get; }

        /// <summary>The window onto the table.</summary>
        internal S0TableView View { get; }

        /// <summary>The column that holds the heading and, below it, whatever the owner adds.</summary>
        internal RectTransform Body { get; }

        /// <summary>The shown columns' widths on screen, left to right.</summary>
        internal List<float> Widths { get; } = new List<float>();

        /// <summary>The shown columns' heading buttons, left to right; empty when the table cannot be sorted.</summary>
        internal IReadOnlyList<Button> Headings => _headings;

        /// <summary>Called with a new heading button.</summary>
        internal Action<Button> OnHeading;

        /// <summary>Applies a change that the mouse made to the arrangement.</summary>
        internal Action<Action> OnArrange;

        /// <summary>Called with the column whose heading was right-clicked.</summary>
        internal Action<int> OnMenu;

        /// <summary>The room before the text in the shown column at <paramref name="place"/>.</summary>
        internal float Lead(int place) => _ui.Px(Layout.Columns[Layout.Shown[place]].Lead);

        /// <summary>
        /// Sets <see cref="Widths"/> for a window of <paramref name="room"/> client pixels and returns the table's width,
        /// which is larger when the columns do not fit.
        /// </summary>
        internal float Fit(float room)
        {
            float around = S0UiConstants.PADDING * 2 + S0UiConstants.GAP * (Layout.Shown.Count - 1);
            Layout.Fit((room - around) / _ui.Scale, Widths);
            float exact = 0f;
            int used = 0;
            for (int i = 0; i < Widths.Count; i++)
            {
                // Rounding the edges and not the widths keeps the total exact.
                exact += Widths[i] * _ui.Scale;
                int edge = Mathf.RoundToInt(exact);
                Widths[i] = edge - used;
                used = edge;
            }

            return Mathf.Max(room, used + around);
        }

        /// <summary>The width of a shown column in client pixels at 100% text.</summary>
        internal float WidthOnShow(int column)
        {
            int place = PlaceOf(column);
            return place < 0 || place >= Widths.Count ? Layout.WidthOf(column) : Widths[place] / _ui.Scale;
        }

        /// <summary>Adds a row built with <see cref="S0UiFactory.ColumnListRow"/> or <see cref="S0UiFactory.ColumnRowButton"/>.</summary>
        internal void AddRow(S0ColumnRow row) => _rows.Add(NewRow(row));

        /// <summary>The number of rows.</summary>
        internal int RowCount => _rows.Count;

        /// <summary>The object that holds the cells of row <paramref name="index"/>.</summary>
        internal RectTransform RowRoot(int index) => (RectTransform)_rows[index].Group.transform;

        /// <summary>
        /// Colours a row with <paramref name="fill"/> and, unless it is clear, a bar of <paramref name="bar"/> on its left
        /// edge. The managed club's row is lighter but keeps its group's colour. It has no outline, because a line across
        /// the table would read as a division between places.
        /// </summary>
        internal void Mark(int index, Color fill, Color bar, bool isOwn)
        {
            // The bar comes after the cells and outside the layout.
            while (_bars.Count <= index)
                _bars.Add(_ui.Strip(RowRoot(_bars.Count), 1, S0UiConstants.ACCENT_BAR_WIDTH, bar));
            RowRoot(index).GetComponent<Image>().color = isOwn ? S0TextTable.Own(fill) : fill;
            _bars[index].color = bar;
        }

        /// <summary>Writes a shown column's cell; a hidden column is left out.</summary>
        internal void Set(int row, int column, string text)
        {
            if (Layout.IsShown(column))
                S0UiFactory.Set(Cell(row, column), text);
        }

        /// <summary>The label of a shown column's cell.</summary>
        internal Text Cell(int row, int column) => (Text)_rows[row].Cells[column];

        /// <summary>Gives the heading and the first <paramref name="rows"/> rows the arrangement's columns and order.</summary>
        internal void Arrange(int rows)
        {
            if (_heading.Revision != Layout.Revision)
            {
                Arrange(_heading, -1);
                _headings.Clear();
                foreach (int column in Layout.Shown)
                    if (_heading.Cells[column] is Button button)
                        _headings.Add(button);
                Relayout();
            }

            for (int i = 0; i < rows; i++)
                if (_rows[i].Revision != Layout.Revision)
                    Arrange(_rows[i], i);
        }

        /// <summary>Writes a shown column's heading and marks the sorted one.</summary>
        internal void SetHeading(int column, string text, bool isSorted = false)
        {
            if (_heading.Cells[column] is Button button)
            {
                _ui.SetButton(button, text);
                _ui.SetSelected(button, isSorted);
            }
            else
                S0UiFactory.Set((Text)_heading.Cells[column], text);
        }

        private Row NewRow(S0ColumnRow group) => new Row { Group = group, Cells = new Component[Layout.Columns.Count], Revision = -1 };

        private void Arrange(Row row, int index)
        {
            for (int i = 0; i < row.Cells.Length; i++)
                if (row.Cells[i] != null && !Layout.IsShown(i))
                    Box(row.Cells[i]).gameObject.SetActive(false);
            for (int place = 0; place < Layout.Shown.Count; place++)
            {
                int column = Layout.Shown[place];
                if (row.Cells[column] == null)
                    row.Cells[column] = index < 0 ? NewHeading(column) : NewCell(row, index, column);
                Transform cell = Box(row.Cells[column]);
                cell.gameObject.SetActive(true);
                cell.SetSiblingIndex(place);
            }

            row.Revision = Layout.Revision;
        }

        // A heading without a button is a label inside its own box.
        private Transform Box(Component cell) => cell is Text && cell.transform.parent != null &&
            cell.transform.parent.GetComponent<S0DragHandle>() != null ? cell.transform.parent : cell.transform;

        private Text NewCell(Row row, int index, int column)
        {
            Text cell = _ui.Label(row.Group.transform, "", S0UiFactory.TextStyle.Body);
            cell.alignment = _isCentred(column) ? TextAnchor.MiddleCenter : TextAnchor.MiddleLeft;
            _onCell(index, column, cell);
            return cell;
        }

        private Component NewHeading(int column)
        {
            Component heading = _ui.ColumnHeading(_heading.Group.transform, _sort?.Invoke(column), _isCentred(column),
                out S0DragHandle mover, out S0DragHandle edge);
            mover.Began = _ => _marker.gameObject.SetActive(true);
            mover.Moved = data => _marker.anchoredPosition = new Vector2(EdgeBefore(DropGap(data)), 0);
            mover.Ended = data =>
            {
                _marker.gameObject.SetActive(false);
                int gap = DropGap(data), from = PlaceOf(column);
                OnArrange(() => Layout.MoveTo(column, gap > from ? gap - 1 : gap));
            };
            mover.RightClicked = () => OnMenu(column);
            edge.Began = data =>
            {
                Layout.HoldThrough(column, OnShow());
                _dragStart = Local(View.transform, data).x;
                _widthStart = Layout.WidthOf(column);
            };
            edge.Moved = data =>
            {
                Layout.SetWidth(column, _widthStart + (Local(View.transform, data).x - _dragStart) / _ui.Scale);
                Relayout();
            };
            edge.Ended = _ => OnArrange(() => { });
            edge.RightClicked = () => OnMenu(column);
            edge.DoubleClicked = () => OnArrange(() => Layout.ClearWidth(column));
            if (heading is Button button)
                OnHeading?.Invoke(button);
            return heading;
        }

        // A scrolling list does not pass a layout change on to its rows, so they are marked too. Unity lays out the view
        // first, because it is further up, and the rows then read the new widths in the same frame.
        private void Relayout()
        {
            LayoutRebuilder.MarkLayoutForRebuild((RectTransform)View.transform);
            foreach (Row row in _rows)
                if (row.Group.isActiveAndEnabled)
                    LayoutRebuilder.MarkLayoutForRebuild((RectTransform)row.Group.transform);
        }

        private float[] OnShow()
        {
            var widths = new float[Widths.Count];
            for (int i = 0; i < widths.Length; i++)
                widths[i] = Widths[i] / _ui.Scale;
            return widths;
        }

        private int PlaceOf(int column)
        {
            for (int i = 0; i < Layout.Shown.Count; i++)
                if (Layout.Shown[i] == column)
                    return i;
            return -1;
        }

        // The gap between columns nearest to the pointer: 0 is before the first column.
        private int DropGap(PointerEventData data)
        {
            float pointer = Local(_heading.Group.transform, data).x;
            int gap = 0;
            while (gap < Widths.Count && pointer > EdgeBefore(gap) + (Widths[gap] + S0UiConstants.GAP) * 0.5f)
                gap++;
            return gap;
        }

        private float EdgeBefore(int gap)
        {
            float x = S0UiConstants.PADDING - S0UiConstants.GAP * 0.5f;
            for (int i = 0; i < gap; i++)
                x += Widths[i] + S0UiConstants.GAP;
            return x;
        }

        // From the left edge of the node, whatever its pivot.
        private static Vector2 Local(Transform node, PointerEventData data)
        {
            var area = (RectTransform)node;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(area, data.position, data.pressEventCamera, out Vector2 point);
            return point - area.rect.min;
        }
    }
}
#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-31 | —      | Table with columns that can be added, removed, moved and resized. |
#endregion
