// File:     src/competition/RoundRobinFixtureRecord.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Competition Structure #43 §§2–5 and Appendix B; Code Standards #20
// Purpose:  Carries a fixture across the season composition boundary.


namespace TacticalDirector.Competition
{
    /// <summary>A scheduled fixture in the enclosing round-robin competition.</summary>
    public readonly struct RoundRobinFixtureRecord
    {
        /// <summary>Stable id of the enclosing competition.</summary>
        public int CompetitionId { get; }
        /// <summary>Zero-based round in scheduler order.</summary>
        public int RoundIndex { get; }
        /// <summary>Stable home club id.</summary>
        public int HomeClubId { get; }
        /// <summary>Stable away club id.</summary>
        public int AwayClubId { get; }
        /// <summary>Whether the result has been included in the standings.</summary>
        public bool Played { get; }

        /// <summary>Copies a fixture's values. The division validates them against its entrants.</summary>
        public RoundRobinFixtureRecord(int competitionId, int roundIndex, int homeClubId, int awayClubId, bool played)
        {
            CompetitionId = competitionId;
            RoundIndex = roundIndex;
            HomeClubId = homeClubId;
            AwayClubId = awayClubId;
            Played = played;
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-23 | —      | Initial T2 implementation. |
#endregion
