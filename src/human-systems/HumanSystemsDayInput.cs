// File:     src/human-systems/HumanSystemsDayInput.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Personalities, Morale & Squad Dynamics #33; Code Standards #20
// Purpose:  Carries the day’s standing morale values from the season loop.

using System;

using static TacticalDirector.HumanSystems.HumanSystemsConstants;

namespace TacticalDirector.HumanSystems
{
    /// <summary>
    /// One player’s standing morale values for one world day. Transient, never saved. The default instance reads 0 for
    /// every cause.
    /// </summary>
    public readonly ref struct HumanSystemsDayInput
    {
        /// <summary>
        /// The day’s value for each standing cause, indexed by <see cref="MoraleCause"/>. Empty when every value is 0.
        /// </summary>
        public ReadOnlySpan<int> StandingPermille { get; }

        /// <summary>A day on which no standing cause applies.</summary>
        public static HumanSystemsDayInput Neutral => default;

        /// <summary>
        /// Wraps the caller’s buffer, which must hold one slot per cause and stay unchanged until the day step returns.
        /// Only standing causes may be non-zero; an event is recorded through <see cref="HumanSystemsState"/> (F8).
        /// </summary>
        public HumanSystemsDayInput(ReadOnlySpan<int> standingPermille)
        {
            if (standingPermille.Length != MORALE_CAUSE_SLOT_COUNT)
            {
                throw new ArgumentException("The standing values need one slot per morale cause.", nameof(standingPermille));
            }

            for (int i = 0; i < standingPermille.Length; i++)
            {
                bool isStanding = i != (int)MoraleCause.None && MoraleReasonRules.IsStanding((MoraleCause)i);
                if (!MoraleReasonRules.IsWithinReasonLimit(standingPermille[i]) || (!isStanding && standingPermille[i] != 0))
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(standingPermille), "Only standing causes may carry a value, within the reason limit.");
                }
            }

            StandingPermille = standingPermille;
        }

        internal int StandingOf(MoraleCause cause)
        {
            return StandingPermille.IsEmpty ? 0 : StandingPermille[(int)cause];
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-23 | —      | Initial #33 T0 implementation. |
// | 1.1     | 2026-12-23 | —      | T0b: standing values replace the result, minutes, board and external fields (ERR-033-006/-007). |
#endregion
