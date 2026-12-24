// File:     src/season-save/CompetitionBlock.cs
// Created:  2026-12-22
// Modified: 2026-12-22
// Author:   —
// Spec:     Competition Structure #43 FR-CP-012; Season & Competition Loop #30 Appendix B; Code Standards #20
// Purpose:  Identifies the opaque competition bytes at the season save boundary.

using System;

namespace TacticalDirector.SeasonSave
{
    /// <summary>The encoded competition block in the season save frame.</summary>
    public readonly struct CompetitionBlock
    {
        /// <summary>The competition codec's bytes.</summary>
        public readonly byte[] Bytes;

        /// <summary>Wraps the competition bytes for framing.</summary>
        public CompetitionBlock(byte[] bytes)
        {
            Bytes = bytes ?? throw new ArgumentNullException(nameof(bytes));
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                           |
// | 1.0     | 2026-12-22 | —      | Adds the typed frame argument. |
#endregion
