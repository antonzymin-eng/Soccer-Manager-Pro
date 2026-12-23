// File:     src/human-systems/HumanSystemsDay.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Personalities, Morale & Squad Dynamics #33; Code Standards #20
// Purpose:  Projects morale from remembered reasons and advances the relationship hold policy.

using System;

using static TacticalDirector.HumanSystems.HumanSystemsConstants;

namespace TacticalDirector.HumanSystems
{
    /// <summary>Draw-free integer projections at world-day cadence (§3.1).</summary>
    public static class HumanSystemsDay
    {
        /// <summary>
        /// Updates the player’s reasons, then moves morale once toward the baseline plus their total effect.
        /// <paramref name="strengths"/> is indexed by <see cref="MoraleCause"/>.
        /// </summary>
        public static void AdvanceHumanSystemsDay(
            ref MoraleState morale, Span<int> strengths, int playerId, in PersonalityProfile personality,
            in HumanSystemsDayInput input, uint worldDay)
        {
            if (playerId < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(playerId));
            }

            personality.Validate();
            morale.Validate();
            ValidateStrengths(strengths);
            if (!ShouldAdvance(morale.LastAdvancedWorldDay, worldDay))
            {
                return;
            }

            int target = morale.EquilibriumPermille;
            for (int i = (int)MoraleCause.None + 1; i < strengths.Length; i++)
            {
                var cause = (MoraleCause)i;
                int current = MoraleReasonRules.IsStanding(cause)
                    ? input.StandingOf(cause)
                    : MoraleReasonRules.Fade(cause, strengths[i]);
                strengths[i] = MoraleReasonRules.ClampToCap(cause, current);
                target += MoraleReasonRules.EffectPermille(cause, strengths[i], in personality);
            }

            target = Math.Clamp(target, 0, PERMILLE_DENOM);
            morale.MoralePermille += Math.Clamp(
                target - morale.MoralePermille, -MoraleDriftStepPermille, MoraleDriftStepPermille);
            morale.LastAdvancedWorldDay = worldDay;
        }

        /// <summary>Advances the club relationship cursor using the minimal hold policy.</summary>
        public static void AdvanceRelationshipDay(PairwiseRelationshipStore relationships, uint worldDay)
        {
            if (relationships == null)
            {
                throw new ArgumentNullException(nameof(relationships));
            }

            if (ShouldAdvance(relationships.LastAdvancedWorldDay, worldDay))
            {
                relationships.LastAdvancedWorldDay = worldDay;
            }
        }

        private static void ValidateStrengths(ReadOnlySpan<int> strengths)
        {
            if (strengths.Length != MORALE_CAUSE_SLOT_COUNT)
            {
                throw new ArgumentException("The strengths need one slot per morale cause.", nameof(strengths));
            }

            if (strengths[(int)MoraleCause.None] != 0)
            {
                throw new ArgumentException("A strength needs a cause.", nameof(strengths));
            }

            for (int i = 0; i < strengths.Length; i++)
            {
                if (!MoraleReasonRules.IsWithinReasonLimit(strengths[i]))
                {
                    throw new ArgumentOutOfRangeException(nameof(strengths));
                }
            }
        }

        internal static bool ShouldAdvance(uint lastAdvancedWorldDay, uint worldDay)
        {
            if (worldDay == HS_NOT_ADVANCED_SENTINEL)
            {
                throw new ArgumentOutOfRangeException(nameof(worldDay), "The unadvanced sentinel is not a world day.");
            }

            if (lastAdvancedWorldDay == HS_NOT_ADVANCED_SENTINEL)
            {
                return true;
            }

            if (worldDay == lastAdvancedWorldDay)
            {
                return false;
            }

            if (worldDay != lastAdvancedWorldDay + 1)
            {
                throw new ArgumentException("The world day must follow the last advanced day.", nameof(worldDay));
            }

            return true;
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-23 | —      | Initial #33 T0 implementation. |
// | 1.1     | 2026-12-23 | —      | T0b: morale follows remembered reasons instead of the day’s inputs alone (ERR-033-006). |
#endregion
