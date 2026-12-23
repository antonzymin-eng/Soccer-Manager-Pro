// File:     src/human-systems/HumanSystemsDayInput.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Personalities, Morale & Squad Dynamics #33; Code Standards #20
// Purpose:  Carries committed daily inputs as values from the season loop.

using System;

using static TacticalDirector.HumanSystems.HumanSystemsConstants;

namespace TacticalDirector.HumanSystems
{
    /// <summary>The committed facts used to advance one player’s morale by one world day.</summary>
    public readonly struct HumanSystemsDayInput
    {
        /// <summary>Club outcome on this world day.</summary>
        public MatchDayResult Result { get; }

        /// <summary>Committed minutes played on this world day.</summary>
        public int MinutesPlayed { get; }

        /// <summary>Signed target delta from the board, in per-mille.</summary>
        public int BoardObjectiveDeltaPermille { get; }

        /// <summary>Signed sum of other producers’ contributions, bounded by the composition root.</summary>
        public int ExternalDeltaPermille { get; }

        /// <summary>A day with no fixture and no routed deltas.</summary>
        public static HumanSystemsDayInput Neutral => default;

        /// <summary>Creates and validates the day’s outcome, minutes and routed deltas.</summary>
        public HumanSystemsDayInput(
            MatchDayResult result, int minutesPlayed, int boardObjectiveDeltaPermille, int externalDeltaPermille)
        {
            if (result > MatchDayResult.Loss)
            {
                throw new ArgumentOutOfRangeException(nameof(result));
            }

            if ((uint)minutesPlayed > MAX_MATCH_MINUTES || (result == MatchDayResult.None && minutesPlayed != 0))
            {
                throw new ArgumentOutOfRangeException(nameof(minutesPlayed));
            }

            if (boardObjectiveDeltaPermille < -PERMILLE_DENOM || boardObjectiveDeltaPermille > PERMILLE_DENOM)
            {
                throw new ArgumentOutOfRangeException(nameof(boardObjectiveDeltaPermille));
            }

            if (externalDeltaPermille < -PERMILLE_DENOM || externalDeltaPermille > PERMILLE_DENOM)
            {
                throw new ArgumentOutOfRangeException(nameof(externalDeltaPermille));
            }

            Result = result;
            MinutesPlayed = minutesPlayed;
            BoardObjectiveDeltaPermille = boardObjectiveDeltaPermille;
            ExternalDeltaPermille = externalDeltaPermille;
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-23 | —      | Initial #33 T0 implementation. |
#endregion
