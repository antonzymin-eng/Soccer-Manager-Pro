// File:     src/human-systems/MoraleState.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Personalities, Morale & Squad Dynamics #33; Code Standards #20
// Purpose:  Carries a player’s daily morale and internal equilibrium.

using System;

using static TacticalDirector.HumanSystems.HumanSystemsConstants;

namespace TacticalDirector.HumanSystems
{
    /// <summary>Per-player morale and the cursor for the last applied world day.</summary>
    public struct MoraleState
    {
        /// <summary>Current happiness on the 0–1000 scale.</summary>
        public int MoralePermille { get; internal set; }

        /// <summary>Store-local set-point toward which morale returns on neutral days.</summary>
        internal int EquilibriumPermille { get; set; }

        /// <summary>World day committed to this state, or the unadvanced sentinel.</summary>
        public uint LastAdvancedWorldDay { get; internal set; }

        /// <summary>Creates neutral state ready to advance on the first world day.</summary>
        public static MoraleState Create()
        {
            return new MoraleState
            {
                MoralePermille = MoraleNeutralPermille,
                EquilibriumPermille = MoraleNeutralPermille,
                LastAdvancedWorldDay = HS_NOT_ADVANCED_SENTINEL
            };
        }

        internal void Validate()
        {
            if ((uint)MoralePermille > PERMILLE_DENOM || (uint)EquilibriumPermille > PERMILLE_DENOM)
            {
                throw new ArgumentOutOfRangeException(nameof(MoraleState), "Morale and equilibrium must be in [0,1000].");
            }
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-23 | —      | Initial #33 T0 implementation. |
#endregion
