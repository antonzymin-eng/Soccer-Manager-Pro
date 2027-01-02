// File:     src/match-client-unity/S0TextTable.cs
// Created:  2026-12-27
// Modified: 2026-12-31 (league table parts move to S0ColumnTable)
// Modified (prior): 2026-12-30 (rows coloured by what a place leads to)
// Modified (prior): 2026-12-27
// Author:   —
// Spec:     docs/design/ui-mockups (career tables), Code Standards #20
// Purpose:  Reused text rows whose cells line up with a heading row, for every career table and list.

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace TacticalDirector.MatchClientUnity
{
    /// <summary>Rows are created once and hidden when a later refresh needs fewer of them.</summary>
    internal sealed class S0TextTable
    {
        private readonly S0UiFactory _ui;
        private readonly float[] _shares;
        private readonly string _rowName;
        private readonly int _rowHeight;
        private readonly List<Text[]> _rows = new List<Text[]>();

        internal S0TextTable(S0UiFactory ui, RectTransform content, string rowName, int rowHeight, float[] shares)
        {
            _ui = ui;
            Content = content;
            _rowName = rowName;
            _rowHeight = rowHeight;
            _shares = shares;
        }

        /// <summary>The scroll content that holds the rows.</summary>
        internal RectTransform Content { get; }

        /// <summary>A quiet heading row in the same column shares as the body rows below it.</summary>
        internal static Text[] Heading(S0UiFactory ui, Transform card, float[] shares)
        {
            RectTransform row = ui.ListRow("Column headings", card, S0UiConstants.TABLE_ROW_HEIGHT + S0UiConstants.GAP);
            row.GetComponent<Image>().color = S0UiConstants.BAR_COLOR;
            return ui.Cells(row, shares, S0UiFactory.TextStyle.Small);
        }

        /// <summary>The cells of row <paramref name="index"/>, created on first use and shown.</summary>
        internal Text[] Row(int index)
        {
            while (_rows.Count <= index)
                _rows.Add(_ui.Cells(_ui.ListRow(_rowName, Content, _rowHeight), _shares, S0UiFactory.TextStyle.Body));
            RowRoot(index).gameObject.SetActive(true);
            return _rows[index];
        }

        /// <summary>Hides every row from <paramref name="count"/> on.</summary>
        internal void Trim(int count)
        {
            for (int i = count; i < _rows.Count; i++)
                RowRoot(i).gameObject.SetActive(false);
        }

        /// <summary>Tints the managed club's row; the row also says so in words.</summary>
        internal void Highlight(int index, bool isHighlighted) =>
            RowRoot(index).GetComponent<Image>().color = isHighlighted ? Own(S0UiConstants.SURFACE_COLOR) : S0UiConstants.SURFACE_COLOR;

        /// <summary>The lighter fill of the managed club's row.</summary>
        internal static Color Own(Color fill) => Color.Lerp(fill, Color.white, S0UiConstants.OWN_ROW_SHARE);

        internal RectTransform RowRoot(int index) => (RectTransform)_rows[index][0].transform.parent;
    }
}
#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-27 | —      | Pooled table rows with shared column widths. |
// | 1.1 | 2026-12-30 | — | `Mark`: a row's fill and left bar; the managed club's row is lighter instead of gold. |
// | 1.2 | 2026-12-31 | — | `Mark` and stretching rows move to `S0ColumnTable` with the league table, their only user. |
#endregion
