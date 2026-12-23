// File:     src/competition/RoundRobinStandingRecord.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Competition Structure #43 §§2–5 and Appendix B; Code Standards #20
// Purpose:  Carries one standings row without a SeasonSave reference.


namespace TacticalDirector.Competition
{
    /// <summary>A copy of the standings totals for a club in the enclosing competition.</summary>
    public readonly struct RoundRobinStandingRecord
    {
        /// <summary>Stable club id.</summary>
        public int ClubId { get; }
        /// <summary>Number of completed fixtures.</summary>
        public int Played { get; }
        /// <summary>Number of wins.</summary>
        public int Won { get; }
        /// <summary>Number of draws.</summary>
        public int Drawn { get; }
        /// <summary>Number of losses.</summary>
        public int Lost { get; }
        /// <summary>Goals scored.</summary>
        public int GoalsFor { get; }
        /// <summary>Goals conceded.</summary>
        public int GoalsAgainst { get; }
        /// <summary>Goal difference computed by the table owner.</summary>
        public int GoalDifference { get; }
        /// <summary>Points computed by the table owner.</summary>
        public int Points { get; }

        /// <summary>Copies all standings columns in canonical field order.</summary>
        public RoundRobinStandingRecord(
            int clubId, int played, int won, int drawn, int lost,
            int goalsFor, int goalsAgainst, int goalDifference, int points)
        {
            ClubId = clubId;
            Played = played;
            Won = won;
            Drawn = drawn;
            Lost = lost;
            GoalsFor = goalsFor;
            GoalsAgainst = goalsAgainst;
            GoalDifference = goalDifference;
            Points = points;
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-23 | —      | Initial T2 implementation. |
#endregion
