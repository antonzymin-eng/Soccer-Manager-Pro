// File:     src/client-app/ColumnLayout.cs
// Created:  2026-12-31
// Modified: 2026-12-31
// Author:   —
// Spec:     Interactive Unity client §5-P7 (owner request December 31, 2026), Code Standards #20
// Purpose:  Which columns a table shows, in which order and how wide, with a saved form.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace TacticalDirector.ClientApp
{
    /// <summary>
    /// The player's arrangement of one table. A column has the table's own width until the player sets one; from then
    /// on it keeps that width and the others share what is left. Columns are named by their index in
    /// <see cref="Columns"/>, and places count the shown ones from the left.
    /// </summary>
    public sealed class ColumnLayout
    {
        private const string FORMAT = "1";
        private const char PART_SEPARATOR = '|';
        private const char COLUMN_SEPARATOR = ',';
        private const char WIDTH_SEPARATOR = ':';

        private readonly List<int> _shown = new List<int>();
        private readonly int?[] _widths;

        /// <summary>The default arrangement of <paramref name="columns"/>.</summary>
        public ColumnLayout(IReadOnlyList<TableColumn> columns)
        {
            Columns = columns ?? throw new ArgumentNullException(nameof(columns));
            _widths = new int?[columns.Count];
            Reset();
        }

        /// <summary>Every column the table offers.</summary>
        public IReadOnlyList<TableColumn> Columns { get; }

        /// <summary>The shown columns, left to right.</summary>
        public IReadOnlyList<int> Shown => _shown;

        /// <summary>Goes up with every change, so that a view can tell when to arrange itself again.</summary>
        public int Revision { get; private set; }

        /// <summary>Whether <paramref name="column"/> is shown.</summary>
        public bool IsShown(int column) => _shown.Contains(column);

        /// <summary>Whether the player set the width of <paramref name="column"/>.</summary>
        public bool HasOwnWidth(int column) => _widths[column].HasValue;

        /// <summary>The width that the player set, or the table's own.</summary>
        public int WidthOf(int column) => _widths[column] ?? Columns[column].Width;

        /// <summary>Adds <paramref name="column"/> at the right end; no change when it is already shown.</summary>
        public void Show(int column)
        {
            if (column < 0 || column >= Columns.Count) throw new ArgumentOutOfRangeException(nameof(column));
            if (IsShown(column)) return;
            _shown.Add(column);
            Revision++;
        }

        /// <summary>Removes <paramref name="column"/> and its width, unless it names the row.</summary>
        public void Hide(int column)
        {
            if (Columns[column].IsRequired || !_shown.Remove(column)) return;
            _widths[column] = null;
            Revision++;
        }

        /// <summary>Moves a shown column to <paramref name="place"/>, or to the nearest end when that is outside the table.</summary>
        public void MoveTo(int column, int place)
        {
            int from = _shown.IndexOf(column);
            if (from < 0) return;
            place = Math.Max(0, Math.Min(place, _shown.Count - 1));
            if (place == from) return;
            _shown.RemoveAt(from);
            _shown.Insert(place, column);
            Revision++;
        }

        /// <summary>Sets a column's width, within its smallest and <see cref="ClientAppConstants.COLUMN_MAX_WIDTH"/>.</summary>
        public void SetWidth(int column, float width)
        {
            int size = Clamp(column, width);
            if (_widths[column] == size) return;
            _widths[column] = size;
            Revision++;
        }

        /// <summary>
        /// Sets the widths of the shown columns up to and including <paramref name="column"/> to the ones on show, so
        /// that its right edge can follow a drag while only the columns after it give way.
        /// </summary>
        public void HoldThrough(int column, IReadOnlyList<float> widthsOnShow)
        {
            int last = _shown.IndexOf(column);
            for (int i = 0; i <= last; i++) SetWidth(_shown[i], widthsOnShow[i]);
        }

        /// <summary>Gives <paramref name="column"/> the table's own width again.</summary>
        public void ClearWidth(int column)
        {
            if (!_widths[column].HasValue) return;
            _widths[column] = null;
            Revision++;
        }

        /// <summary>Restores the table's own columns, order and widths.</summary>
        public void Reset()
        {
            _shown.Clear();
            for (int i = 0; i < Columns.Count; i++)
            {
                _widths[i] = null;
                if (Columns[i].IsDefault) _shown.Add(i);
            }

            Revision++;
        }

        /// <summary>
        /// Writes each shown column's width in a table with room for <paramref name="available"/>. Columns without a
        /// width of their own share spare room, or shrink towards their smallest width. When that is not enough, the
        /// widths add up to more than the room and the table has to scroll sideways.
        /// </summary>
        public void Fit(float available, List<float> widths)
        {
            float floor = 0f, wish = 0f, sharing = 0f;
            foreach (int column in _shown)
            {
                wish += WidthOf(column);
                floor += Floor(column);
                if (!HasOwnWidth(column)) sharing += WidthOf(column);
            }

            float growth = available > wish && sharing > 0f ? (available - wish) / sharing : 0f;
            float room = available >= wish ? 1f : available <= floor ? 0f : (available - floor) / (wish - floor);
            widths.Clear();
            foreach (int column in _shown)
            {
                float width = WidthOf(column), least = Floor(column);
                widths.Add(least + (width - least) * room + (HasOwnWidth(column) ? 0f : width * growth));
            }
        }

        /// <summary>The arrangement as one line of text for the player's settings.</summary>
        public string Save()
        {
            var text = new StringBuilder(FORMAT).Append(PART_SEPARATOR);
            for (int i = 0; i < _shown.Count; i++)
            {
                if (i > 0) text.Append(COLUMN_SEPARATOR);
                text.Append(Columns[_shown[i]].Key);
                if (_widths[_shown[i]] is int width)
                    text.Append(WIDTH_SEPARATOR).Append(width.ToString(CultureInfo.InvariantCulture));
            }

            return text.ToString();
        }

        /// <summary>
        /// Applies text written by <see cref="Save"/>. A column that this version does not offer is left out. Any other
        /// text that cannot be read, or that lacks a column naming the row, changes nothing and returns false.
        /// </summary>
        public bool TryLoad(string saved)
        {
            string[] parts = (saved ?? "").Split(PART_SEPARATOR);
            if (parts.Length != 2 || parts[0] != FORMAT) return false;
            var shown = new List<int>();
            var widths = new int?[Columns.Count];
            foreach (string item in parts[1].Split(COLUMN_SEPARATOR))
            {
                string[] fields = item.Split(WIDTH_SEPARATOR);
                int column = IndexOf(fields[0]), width = 0;
                if (fields.Length > 2 || (fields.Length == 2 &&
                    !int.TryParse(fields[1], NumberStyles.None, CultureInfo.InvariantCulture, out width)))
                    return false;
                if (column < 0) continue;
                if (shown.Contains(column)) return false;
                shown.Add(column);
                if (fields.Length == 2) widths[column] = Clamp(column, width);
            }

            for (int i = 0; i < Columns.Count; i++)
                if (Columns[i].IsRequired && !shown.Contains(i)) return false;
            if (shown.Count == 0) return false;
            _shown.Clear();
            _shown.AddRange(shown);
            widths.CopyTo(_widths, 0);
            Revision++;
            return true;
        }

        private float Floor(int column) => _widths[column] ?? Columns[column].MinimumWidth;

        private int Clamp(int column, float width) =>
            (int)Math.Round(Math.Max(Columns[column].MinimumWidth, Math.Min(width, ClientAppConstants.COLUMN_MAX_WIDTH)));

        private int IndexOf(string key)
        {
            for (int i = 0; i < Columns.Count; i++)
                if (Columns[i].Key == key) return i;
            return -1;
        }
    }
}

#region VersionHistory
// | Version | Date | Author | Notes |
// | 1.0 | 2026-12-31 | — | Shown columns, order and widths of one table, with a saved form. |
#endregion
