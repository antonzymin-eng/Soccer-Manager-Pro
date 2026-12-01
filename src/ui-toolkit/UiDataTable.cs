// File:     src/ui-toolkit/UiDataTable.cs
// Created:  2026-11-30
// Modified: 2026-11-30
// Author:   —
// Spec:     UI / Client Framework #38 §7.2, UI Toolkit presentation design T1
// Purpose:  Show caller-formatted tabular data and repeat column names for the large-text layout.

using System;
using System.Collections.Generic;

using UnityEngine.UIElements;

namespace TacticalDirector.UiToolkit
{
    /// <summary>A read-only table with wrap-capable rows and a stacked 200% text layout.</summary>
    public sealed class UiDataTable : VisualElement
    {
        /// <summary>Creates a table from the supplied labels, rows and empty-state message.</summary>
        public UiDataTable(IReadOnlyList<string> columns, IReadOnlyList<IReadOnlyList<string>> rows, string emptyText)
        {
            if (columns.Count == 0)
                throw new ArgumentException("A data table needs at least one column.", nameof(columns));

            if (rows.Count == 0)
            {
                Add(UiComponents.Text(emptyText));
                return;
            }

            var header = new VisualElement();
            header.AddToClassList("ui-table-row");
            header.AddToClassList("ui-table-header");
            for (int i = 0; i < columns.Count; i++)
            {
                var label = UiComponents.Text(columns[i]);
                label.AddToClassList("ui-muted");
                AddCell(header, label, i);
            }

            Add(header);
            for (int rowIndex = 0; rowIndex < rows.Count; rowIndex++)
            {
                var values = rows[rowIndex];
                if (values.Count != columns.Count)
                    throw new ArgumentException("Each row must match the table's columns.", nameof(rows));

                var row = new VisualElement();
                row.AddToClassList("ui-table-row");
                row.EnableInClassList("ui-table-stripe", rowIndex % 2 == 1);
                UiComponents.SetReadingStop(row);
                for (int columnIndex = 0; columnIndex < columns.Count; columnIndex++)
                {
                    var field = UiComponents.Text(columns[columnIndex]);
                    field.AddToClassList("ui-table-field");
                    field.AddToClassList("ui-muted");
                    var cell = new VisualElement();
                    cell.Add(field);
                    cell.Add(UiComponents.Text(values[columnIndex]));
                    AddCell(row, cell, columnIndex);
                }

                Add(row);
            }
        }

        private static void AddCell(VisualElement row, VisualElement cell, int columnIndex)
        {
            cell.AddToClassList("ui-table-cell");
            cell.EnableInClassList("ui-table-leading", columnIndex == 0);
            row.Add(cell);
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                   |
// | 1.0     | 2026-11-30 | —      | Wrap and stack read-only table rows.                    |
// | 1.1     | 2026-11-30 | —      | Move to the Unity source tree.                          |
#endregion
