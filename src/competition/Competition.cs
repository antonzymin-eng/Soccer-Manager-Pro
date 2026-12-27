// File:     src/competition/Competition.cs
// Created:  2026-12-22
// Modified: 2026-12-23 (#43 T2 round-robin foundation)
// Prior-Modified: 2026-12-22
// Author:   —
// Spec:     Competition Structure #43 FR-CP-001/002/004/022/025; Code Standards #20
// Purpose:  Represents the league binding or an additional division.

namespace TacticalDirector.Competition
{
    /// <summary>
    /// Immutable competition registry entry. Instance 0 contains only an id and format.
    /// </summary>
    public sealed class Competition
    {
        /// <summary>The stable competition id assigned at genesis.</summary>
        public int CompetitionId { get; }

        /// <summary>The format of this competition.</summary>
        public CompetitionFormat Format { get; }

        /// <summary>The additional division, or null for the instance-0 binding.</summary>
        public RoundRobinDivision Division { get; }

        internal Competition(RoundRobinDivision division = null)
        {
            Division = division;
            CompetitionId = division?.CompetitionId ?? CompetitionConstants.LEAGUE_COMPETITION_ID;
            Format = CompetitionFormat.RoundRobin;
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                     |
// | 1.0     | 2026-12-22 | —      | Adds metadata for the singleton registry. |
// | 1.1     | 2026-12-23 | —      | Carries additional round-robin division state. |
#endregion
