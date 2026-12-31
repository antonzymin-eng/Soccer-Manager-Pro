// File:     src/client-app/CareerFixtureView.cs
// Created:  2026-11-19
// Modified: 2026-12-31 (past seasons, league places and headlines on Fixtures)
// Modified (prior): 2026-12-30 (the result of a played match)
// Modified (prior): 2026-11-19
// Author:   —
// Spec:     Season & Competition Loop #30 §2.2, UI / Client Framework #38 §3.1, Code Standards #20
// Purpose:  One dated match in the managed club's fixture list and calendar.

using TacticalDirector.SeasonSave;

namespace TacticalDirector.ClientApp
{
    /// <summary>A scheduled match from the managed club's perspective.</summary>
    public readonly struct CareerFixtureView
    {
        /// <summary>The fixture's zero-based league round.</summary>
        public readonly int RoundIndex;

        /// <summary>The scheduled day on the career's world calendar.</summary>
        public readonly uint WorldDay;

        /// <summary>The opposing club's id.</summary>
        public readonly int OpponentId;

        /// <summary>The opposing club's display name.</summary>
        public readonly string OpponentName;

        /// <summary>True when the managed club is at home.</summary>
        public readonly bool IsHome;

        /// <summary>True when the fixture has been resolved.</summary>
        public readonly bool IsPlayed;

        /// <summary>The full-time result (valid when <see cref="IsPlayed"/>).</summary>
        public readonly MatchResult Result;

        /// <summary>The managed club's 1-based league place after this round; 0 until the match is played.</summary>
        public readonly int PlaceAfter;

        /// <summary>The opponent's 1-based league place after this round; 0 until the match is played.</summary>
        public readonly int OpponentPlaceAfter;

        internal CareerFixtureView(
            int roundIndex, uint worldDay, int opponentId, string opponentName, bool isHome, bool isPlayed,
            in MatchResult result, int placeAfter, int opponentPlaceAfter)
        {
            RoundIndex = roundIndex;
            WorldDay = worldDay;
            OpponentId = opponentId;
            OpponentName = opponentName;
            IsHome = isHome;
            IsPlayed = isPlayed;
            Result = result;
            PlaceAfter = placeAfter;
            OpponentPlaceAfter = opponentPlaceAfter;
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                          |
// | 1.0     | 2026-11-19 | —      | Initial managed-club fixture projection.        |
// | 1.1     | 2026-12-30 | —      | A played match carries its result.              |
// | 1.2     | 2026-12-31 | —      | The managed club's league place after the match. |
// | 1.3     | 2026-12-31 | —      | PR #607 review: the opponent's place after the match. |
#endregion
