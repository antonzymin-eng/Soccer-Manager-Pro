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

        /// <summary>[FIXED] Maximum minutes in the committed daily appearance input (§2.2).</summary>
        public const int MAX_MATCH_MINUTES = 120;

        #endregion

        #region Derived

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

        /// <summary>[GT] Positive target delta for a win and magnitude of the negative delta for a loss.</summary>
        public static readonly int MoraleTargetWinDeltaPermille =
            ReadBounded("MoraleTargetWinDeltaPermille", 40, 0, PERMILLE_DENOM);

        /// <summary>[GT] Target penalty when a player records zero minutes on a fixture day.</summary>
        public static readonly int MoraleTargetBenchedPenaltyPermille =
            ReadBounded("MoraleTargetBenchedPenaltyPermille", 20, 0, PERMILLE_DENOM);

        /// <summary>[GT] Maximum proportional damping of the target swing at the highest Temperament.</summary>
        public static readonly int MoraleTemperamentDampenMaxPermille =
            ReadBounded("MoraleTemperamentDampenMaxPermille", 300, 0, PERMILLE_DENOM);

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
#endregion
