// File:     src/human-systems/HumanSystemsConstants.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Personalities, Morale & Squad Dynamics #33; Code Standards #20
// Purpose:  Defines the integer bounds and configurable defaults for #33.

using System;

using TacticalDirector.PlayerDatabase;

using static TacticalDirector.ProjectConstants.GameplayConfigHolder;

namespace TacticalDirector.HumanSystems
{
    /// <summary>Integer scales and tuning for the minimal human-systems model (Appendix A).</summary>
    public static class HumanSystemsConstants
    {
        #region Fixed

        /// <summary>[FIXED] Units in a whole on the per-mille scale.</summary>
        public const int PERMILLE_DENOM = 1000;

        /// <summary>[FIXED] Reserved world-day cursor for state that has never advanced (F6).</summary>
        public const uint HS_NOT_ADVANCED_SENTINEL = uint.MaxValue;

        /// <summary>[FIXED] Largest magnitude of one event delta, standing value or stored strength (F1/F2/F8).</summary>
        public const int MORALE_REASON_LIMIT_PERMILLE = 1000;

        #endregion

        #region Derived

        /// <summary>[DERIVED] Length of an array indexed by <see cref="MoraleCause"/>: the highest cause plus one.</summary>
        public const int MORALE_CAUSE_SLOT_COUNT = (int)MoraleCause.LongInjury + 1;

        /// <summary>[DERIVED] Vol. 2 §2.1 mutual clique threshold, rescaled as six tenths of PERMILLE_DENOM.</summary>
        public static readonly int CliqueThresholdPermille = PERMILLE_DENOM * 6 / 10;

        #endregion

        #region GT

        /// <summary>[GT] Initial morale and equilibrium for a new player.</summary>
        public static readonly int MoraleNeutralPermille = ReadBounded("MoraleNeutralPermille", 500, 0, PERMILLE_DENOM);

        /// <summary>[GT] Initial value of every personality trait.</summary>
        public static readonly byte TraitNeutral = (byte)ReadBounded(
            "TraitNeutral", 10, PlayerDatabaseConstants.ATTRIBUTE_MIN, PlayerDatabaseConstants.ATTRIBUTE_MAX);

        /// <summary>[GT] Initial strength for an ordered relationship and the chemistry of a store with no edges.</summary>
        public static readonly int RelationshipNeutralPermille =
            ReadBounded("RelationshipNeutralPermille", 500, 0, CliqueThresholdPermille);

        /// <summary>[GT] Maximum movement toward the morale target per world day.</summary>
        public static readonly int MoraleDriftStepPermille = ReadBounded("MoraleDriftStepPermille", 20, 1, PERMILLE_DENOM);

        /// <summary>[GT] Results reason recorded for a win as the favourite.</summary>
        public static readonly int MoraleResultWinFavouritePermille =
            ReadBounded("MoraleResultWinFavouritePermille", 20, -MORALE_REASON_LIMIT_PERMILLE, MORALE_REASON_LIMIT_PERMILLE);

        /// <summary>[GT] Results reason recorded for a win in an even match.</summary>
        public static readonly int MoraleResultWinEvenPermille =
            ReadBounded("MoraleResultWinEvenPermille", 40, -MORALE_REASON_LIMIT_PERMILLE, MORALE_REASON_LIMIT_PERMILLE);

        /// <summary>[GT] Results reason recorded for a win as the underdog.</summary>
        public static readonly int MoraleResultWinUnderdogPermille =
            ReadBounded("MoraleResultWinUnderdogPermille", 60, -MORALE_REASON_LIMIT_PERMILLE, MORALE_REASON_LIMIT_PERMILLE);

        /// <summary>[GT] Results reason recorded for a draw as the favourite.</summary>
        public static readonly int MoraleResultDrawFavouritePermille =
            ReadBounded("MoraleResultDrawFavouritePermille", -20, -MORALE_REASON_LIMIT_PERMILLE, MORALE_REASON_LIMIT_PERMILLE);

        /// <summary>[GT] Results reason recorded for a draw in an even match.</summary>
        public static readonly int MoraleResultDrawEvenPermille =
            ReadBounded("MoraleResultDrawEvenPermille", 0, -MORALE_REASON_LIMIT_PERMILLE, MORALE_REASON_LIMIT_PERMILLE);

        /// <summary>[GT] Results reason recorded for a draw as the underdog.</summary>
        public static readonly int MoraleResultDrawUnderdogPermille =
            ReadBounded("MoraleResultDrawUnderdogPermille", 20, -MORALE_REASON_LIMIT_PERMILLE, MORALE_REASON_LIMIT_PERMILLE);

        /// <summary>[GT] Results reason recorded for a loss as the favourite.</summary>
        public static readonly int MoraleResultLossFavouritePermille =
            ReadBounded("MoraleResultLossFavouritePermille", -60, -MORALE_REASON_LIMIT_PERMILLE, MORALE_REASON_LIMIT_PERMILLE);

        /// <summary>[GT] Results reason recorded for a loss in an even match.</summary>
        public static readonly int MoraleResultLossEvenPermille =
            ReadBounded("MoraleResultLossEvenPermille", -40, -MORALE_REASON_LIMIT_PERMILLE, MORALE_REASON_LIMIT_PERMILLE);

        /// <summary>[GT] Results reason recorded for a loss as the underdog.</summary>
        public static readonly int MoraleResultLossUnderdogPermille =
            ReadBounded("MoraleResultLossUnderdogPermille", -20, -MORALE_REASON_LIMIT_PERMILLE, MORALE_REASON_LIMIT_PERMILLE);

        /// <summary>[GT] Share of the results reason kept each day. Below 1000, so it always ends.</summary>
        public static readonly int MoraleFadeRecentResultsPermille =
            ReadBounded("MoraleFadeRecentResultsPermille", 950, 0, PERMILLE_DENOM - 1);

        /// <summary>[GT] Largest magnitude of the results reason.</summary>
        public static readonly int MoraleCapRecentResultsPermille =
            ReadBounded("MoraleCapRecentResultsPermille", 150, 0, MORALE_REASON_LIMIT_PERMILLE);

        /// <summary>[GT] Settling-in reason recorded when a player joins a club by transfer.</summary>
        public static readonly int MoraleSettlingInPermille =
            ReadBounded("MoraleSettlingInPermille", -60, -MORALE_REASON_LIMIT_PERMILLE, 0);

        /// <summary>[GT] Share of the settling-in reason kept each day. Below 1000, so it always ends.</summary>
        public static readonly int MoraleFadeSettlingInPermille =
            ReadBounded("MoraleFadeSettlingInPermille", 985, 0, PERMILLE_DENOM - 1);

        /// <summary>[GT] Largest magnitude of the settling-in reason.</summary>
        public static readonly int MoraleCapSettlingInPermille =
            ReadBounded("MoraleCapSettlingInPermille", 100, 0, MORALE_REASON_LIMIT_PERMILLE);

        /// <summary>[GT] Standing value while a long recovery remains.</summary>
        public static readonly int MoraleLongInjuryPermille =
            ReadBounded("MoraleLongInjuryPermille", -60, -MORALE_REASON_LIMIT_PERMILLE, 0);

        /// <summary>[GT] Fewest remaining recovery days that count as a long injury.</summary>
        public static readonly int MoraleLongInjuryMinDays =
            ReadBounded("MoraleLongInjuryMinDays", 28, 1, int.MaxValue);

        /// <summary>[GT] Largest magnitude of the long-injury reason.</summary>
        public static readonly int MoraleCapLongInjuryPermille =
            ReadBounded("MoraleCapLongInjuryPermille", 100, 0, MORALE_REASON_LIMIT_PERMILLE);

        /// <summary>[GT] Change in a cause’s effect per trait point away from TraitNeutral. The bound keeps every effect’s sign.</summary>
        public static readonly int MoraleTraitSensitivityStepPermille =
            ReadBounded("MoraleTraitSensitivityStepPermille", 30, 0, 52);

        #endregion

        private static int ReadBounded(string key, int fallback, int min, int max)
        {
            int value = Config.GetInt("human-systems", key, fallback);
            if (value < min || value > max)
            {
                throw new InvalidOperationException($"[human-systems] {key} must be between {min} and {max}.");
            }

            return value;
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-23 | —      | Initial #33 T0 implementation. |
// | 1.1     | 2026-12-23 | —      | T0b: morale-reason constants replace the win delta, benching penalty, damping and minutes bound (ERR-033-006/-007). |
#endregion
