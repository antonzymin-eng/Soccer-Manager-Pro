// File:     src/human-systems/MoraleReasonRules.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Personalities, Morale & Squad Dynamics #33; Code Standards #20
// Purpose:  Defines how each morale cause is earned, limited, faded and scaled.

using System;

using static TacticalDirector.HumanSystems.HumanSystemsConstants;

namespace TacticalDirector.HumanSystems
{
    /// <summary>The per-cause rules behind §3.1 and §3.1.1. Pure integer functions.</summary>
    public static class MoraleReasonRules
    {
        /// <summary>
        /// True for a cause that is replaced every day while its condition holds; false for an event, which adds to
        /// a strength that fades.
        /// </summary>
        public static bool IsStanding(MoraleCause cause)
        {
            return cause switch
            {
                MoraleCause.RecentResults => false,
                MoraleCause.SettlingIn => false,
                MoraleCause.LongInjury => true,
                _ => throw UndefinedCause(cause)
            };
        }

        /// <summary>Morale delta recorded for one fixture, from the club’s result and expectation.</summary>
        public static int ResultDeltaPermille(MatchDayResult result, ResultExpectation expectation)
        {
            return (result, expectation) switch
            {
                (MatchDayResult.Win, ResultExpectation.Favourite) => MoraleResultWinFavouritePermille,
                (MatchDayResult.Win, ResultExpectation.Even) => MoraleResultWinEvenPermille,
                (MatchDayResult.Win, ResultExpectation.Underdog) => MoraleResultWinUnderdogPermille,
                (MatchDayResult.Draw, ResultExpectation.Favourite) => MoraleResultDrawFavouritePermille,
                (MatchDayResult.Draw, ResultExpectation.Even) => MoraleResultDrawEvenPermille,
                (MatchDayResult.Draw, ResultExpectation.Underdog) => MoraleResultDrawUnderdogPermille,
                (MatchDayResult.Loss, ResultExpectation.Favourite) => MoraleResultLossFavouritePermille,
                (MatchDayResult.Loss, ResultExpectation.Even) => MoraleResultLossEvenPermille,
                (MatchDayResult.Loss, ResultExpectation.Underdog) => MoraleResultLossUnderdogPermille,
                _ => throw new ArgumentOutOfRangeException(
                    nameof(result), "A recorded fixture needs a defined result and expectation.")
            };
        }

        /// <summary>The day’s <see cref="MoraleCause.LongInjury"/> value for a player’s remaining recovery days.</summary>
        public static int LongInjuryStandingPermille(int recoveryDaysRemaining)
        {
            if (recoveryDaysRemaining < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(recoveryDaysRemaining));
            }

            return recoveryDaysRemaining >= MoraleLongInjuryMinDays ? MoraleLongInjuryPermille : 0;
        }

        /// <summary>Contribution of a remembered strength to the morale target after personality.</summary>
        internal static int EffectPermille(MoraleCause cause, int strengthPermille, in PersonalityProfile personality)
        {
            return strengthPermille * SensitivityPermille(cause, in personality) / PERMILLE_DENOM;
        }

        /// <summary>Strength left after one day of fading. Truncation toward zero makes every fade end at 0.</summary>
        internal static int Fade(MoraleCause cause, int strengthPermille)
        {
            int keptPermille = cause switch
            {
                MoraleCause.RecentResults => MoraleFadeRecentResultsPermille,
                MoraleCause.SettlingIn => MoraleFadeSettlingInPermille,
                _ => throw UndefinedCause(cause)
            };
            return strengthPermille * keptPermille / PERMILLE_DENOM;
        }

        /// <summary>Limits a strength to the cause’s own cap.</summary>
        internal static int ClampToCap(MoraleCause cause, int strengthPermille)
        {
            int cap = cause switch
            {
                MoraleCause.RecentResults => MoraleCapRecentResultsPermille,
                MoraleCause.SettlingIn => MoraleCapSettlingInPermille,
                MoraleCause.LongInjury => MoraleCapLongInjuryPermille,
                _ => throw UndefinedCause(cause)
            };
            return Math.Clamp(strengthPermille, -cap, cap);
        }

        internal static bool IsWithinReasonLimit(int permille)
        {
            return permille >= -MORALE_REASON_LIMIT_PERMILLE && permille <= MORALE_REASON_LIMIT_PERMILLE;
        }

        private static int SensitivityPermille(MoraleCause cause, in PersonalityProfile personality)
        {
            return cause switch
            {
                MoraleCause.RecentResults =>
                    PERMILLE_DENOM - (MoraleTraitSensitivityStepPermille * (personality.Temperament - TraitNeutral)),
                MoraleCause.SettlingIn => PERMILLE_DENOM,
                MoraleCause.LongInjury => PERMILLE_DENOM,
                _ => throw UndefinedCause(cause)
            };
        }

        private static ArgumentOutOfRangeException UndefinedCause(MoraleCause cause)
        {
            return new ArgumentOutOfRangeException(nameof(cause), cause, "The morale cause has no rule here.");
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-23 | —      | Initial #33 T0b implementation (ERR-033-006). |
#endregion
