// File:     src/audio/DuckingTable.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Audio & Sound Design #51, Code Standards #20
// Purpose:  The immutable set of mix rules, refused if its rules can hold each other down.

using System;

namespace TacticalDirector.Audio
{
    /// <summary>
    /// The mix rules, validated as a set (FR-AU-017). An empty table is valid and ducks nothing.
    /// Computing a gain from the rules is T1's.
    /// </summary>
    public sealed class DuckingTable
    {
        private readonly DuckingRow[] _rows;

        /// <summary>Copies <paramref name="rows"/> into a table.</summary>
        /// <exception cref="ArgumentException">A row is the default value, or the rules form a cycle. A
        /// mix that ducks itself into silence reports no error at run time, so it is refused
        /// here.</exception>
        public DuckingTable(ReadOnlySpan<DuckingRow> rows)
        {
            _rows = rows.ToArray();
            for (int i = 0; i < _rows.Length; i++)
            {
                if (!_rows[i].IsDeclared)
                {
                    throw new ArgumentException("A ducking row was never constructed.", nameof(rows));
                }
            }

            if (HasCycle(_rows))
            {
                throw new ArgumentException("The ducking rules form a cycle.", nameof(rows));
            }
        }

        /// <summary>Number of rules.</summary>
        public int Count => _rows.Length;

        /// <summary>Returns rule <paramref name="index"/>, in authored order.</summary>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is outside
        /// <c>[0, Count)</c>.</exception>
        public DuckingRow RowAt(int index)
        {
            if (index < 0 || index >= _rows.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(index), index, "No such ducking rule.");
            }

            return _rows[index];
        }

        /// <summary>
        /// Repeatedly retires every bus that no remaining rule ducks. If a pass retires nothing while
        /// rules remain, those rules form a cycle.
        /// </summary>
        private static bool HasCycle(DuckingRow[] rows)
        {
            var isRetired = new bool[AudioConstants.AudioBusCount];
            bool hasProgress = true;
            while (hasProgress)
            {
                hasProgress = false;
                for (int bus = 0; bus < isRetired.Length; bus++)
                {
                    if (!isRetired[bus] && !IsDucked(rows, isRetired, bus))
                    {
                        isRetired[bus] = true;
                        hasProgress = true;
                    }
                }
            }

            return Array.IndexOf(isRetired, false) >= 0;
        }

        /// <summary>Whether any rule with an unretired trigger ducks <paramref name="bus"/>.</summary>
        private static bool IsDucked(DuckingRow[] rows, bool[] isRetired, int bus)
        {
            for (int i = 0; i < rows.Length; i++)
            {
                if ((int)rows[i].Ducked == bus && !isRetired[(int)rows[i].Trigger])
                {
                    return true;
                }
            }

            return false;
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-12-23 | —      | Initial creation (#51 T0).                                     |
#endregion
