// File:     src/match-presentation/CommentarySlots.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Match Presentation Depth #48, Code Standards #20
// Purpose:  The native values a commentary line carries for the localization boundary to format.

using System;

namespace TacticalDirector.MatchPresentation
{
    /// <summary>
    /// One line's values. Native only: no rendered text and no locale (FR-MP-011). Disjoint from every
    /// other text producer's slots by design (FR-LC-014).
    /// </summary>
    public readonly struct CommentarySlots
    {
        /// <summary>Agent the line is about, or <see cref="MatchPresentationConstants.MP_NO_SUBJECT"/>.</summary>
        public readonly int SubjectAgentId;

        /// <summary>Second agent involved, or <see cref="MatchPresentationConstants.MP_NO_SUBJECT"/>.</summary>
        public readonly int SecondaryAgentId;

        /// <summary>Home goals when the line was captured.</summary>
        public readonly int HomeScore;

        /// <summary>Away goals when the line was captured.</summary>
        public readonly int AwayScore;

        /// <summary>Match minute when the line was captured.</summary>
        public readonly int Minute;

        /// <summary>Creates one line's values.</summary>
        /// <exception cref="ArgumentOutOfRangeException">An agent id is outside the engine's id space, or
        /// a score or the minute is negative.</exception>
        public CommentarySlots(
            int subjectAgentId, int secondaryAgentId, int homeScore, int awayScore, int minute)
        {
            PresentationGate.RequireAgentOrNone(subjectAgentId);
            PresentationGate.RequireAgentOrNone(secondaryAgentId);
            if (homeScore < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(homeScore), homeScore, "The score is negative.");
            }

            if (awayScore < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(awayScore), awayScore, "The score is negative.");
            }

            if (minute < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(minute), minute, "The minute is negative.");
            }

            SubjectAgentId = subjectAgentId;
            SecondaryAgentId = secondaryAgentId;
            HomeScore = homeScore;
            AwayScore = awayScore;
            Minute = minute;
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-12-23 | —      | Initial creation (#48 T0).                                     |
#endregion
