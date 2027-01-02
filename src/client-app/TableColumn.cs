// File:     src/client-app/TableColumn.cs
// Created:  2026-12-31
// Modified: 2026-12-31
// Author:   —
// Spec:     Interactive Unity client §5-P7, Code Standards #20
// Purpose:  What a table offers as one column: its saved name, its labels and its usual width.

using System;

namespace TacticalDirector.ClientApp
{
    /// <summary>One column that a table can show. Widths are client pixels at 100% text.</summary>
    public sealed class TableColumn
    {
        /// <summary>The name in the player's settings, so it may not change once released.</summary>
        public string Key { get; }

        /// <summary>The label role of the short heading in the table.</summary>
        public string HeadingRole { get; }

        /// <summary>The label role of the full name in the list of columns.</summary>
        public string NameRole { get; }

        /// <summary>The label role of the group in the list of columns.</summary>
        public string GroupRole { get; }

        /// <summary>The usual width. A wider table shares its spare room in proportion to it.</summary>
        public int Width { get; }

        /// <summary>The width that a crowded table may reduce the column to, and the smallest one the player can choose.</summary>
        public int MinimumWidth { get; }

        /// <summary>Room in front of the text, for a club's badge. It is part of the width.</summary>
        public int Lead { get; }

        /// <summary>Whether the table shows the column until the player changes it.</summary>
        public bool IsDefault { get; }

        /// <summary>Whether the column names the row and so cannot be removed.</summary>
        public bool IsRequired { get; }

        /// <summary>Describes one column; see the properties for what each value means.</summary>
        public TableColumn(string key, string headingRole, string nameRole, string groupRole, int width, int minimumWidth,
            bool isDefault = true, bool isRequired = false, int lead = 0)
        {
            if (minimumWidth <= lead || width < minimumWidth)
                throw new ArgumentOutOfRangeException(nameof(width), key);
            Key = key;
            HeadingRole = headingRole;
            NameRole = nameRole;
            GroupRole = groupRole;
            Width = width;
            MinimumWidth = minimumWidth;
            Lead = lead;
            IsDefault = isDefault || isRequired;
            IsRequired = isRequired;
        }
    }
}

#region VersionHistory
// | Version | Date | Author | Notes |
// | 1.0 | 2026-12-31 | — | Column description for tables that the player can arrange. |
#endregion
