// File:     src/competition/Competition.cs
// Created:  2026-12-22
// Modified: 2026-12-22
// Author:   —
// Spec:     Competition Structure #43 FR-CP-001/002/004/022/025; Code Standards #20
// Purpose:  Represents the league binding as competition metadata.

namespace TacticalDirector.Competition
{
    /// <summary>
    /// Immutable competition metadata. The league binding contains only an id and format.
    /// </summary>
    public sealed class Competition
    {
        /// <summary>The stable competition id assigned at genesis.</summary>
        public int CompetitionId { get; }

        /// <summary>The format of this competition.</summary>
        public CompetitionFormat Format { get; }

        internal Competition(int competitionId, CompetitionFormat format)
        {
            CompetitionId = competitionId;
            Format = format;
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                     |
// | 1.0     | 2026-12-22 | —      | Adds metadata for the singleton registry. |
#endregion
