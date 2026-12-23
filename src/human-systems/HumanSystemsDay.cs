// File:     src/human-systems/HumanSystemsDay.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Personalities, Morale & Squad Dynamics #33; Code Standards #20
// Purpose:  Projects morale from committed inputs and advances the relationship hold policy.

using System;

using TacticalDirector.PlayerDatabase;

using static TacticalDirector.HumanSystems.HumanSystemsConstants;

namespace TacticalDirector.HumanSystems
{
    /// <summary>Draw-free integer projections at world-day cadence (§3.1).</summary>
    public static class HumanSystemsDay
    {
        /// <summary>Advances morale once toward the target derived from the day’s committed inputs.</summary>
        public static void AdvanceHumanSystemsDay(
            ref MoraleState morale, int playerId, in PersonalityProfile personality,
            in HumanSystemsDayInput input, uint worldDay)
        {
            if (playerId < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(playerId));
            }

            personality.Validate();
            morale.Validate();
            if (!ShouldAdvance(morale.LastAdvancedWorldDay, worldDay))
            {
                return;
            }

            int resultDelta = input.Result switch
            {
                MatchDayResult.Win => MoraleTargetWinDeltaPermille,
                MatchDayResult.Loss => -MoraleTargetWinDeltaPermille,
                _ => 0
            };
            if (input.Result != MatchDayResult.None && input.MinutesPlayed == 0)
            {
                resultDelta -= MoraleTargetBenchedPenaltyPermille;
            }

            int totalDelta = resultDelta + input.BoardObjectiveDeltaPermille + input.ExternalDeltaPermille;
            int temperamentDamping = MoraleTemperamentDampenMaxPermille
                * (personality.Temperament - PlayerDatabaseConstants.ATTRIBUTE_MIN)
                / (PlayerDatabaseConstants.ATTRIBUTE_MAX - PlayerDatabaseConstants.ATTRIBUTE_MIN);
            int dampedDelta = totalDelta * (PERMILLE_DENOM - temperamentDamping) / PERMILLE_DENOM;
            int target = Math.Clamp(morale.EquilibriumPermille + dampedDelta, 0, PERMILLE_DENOM);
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
#endregion
