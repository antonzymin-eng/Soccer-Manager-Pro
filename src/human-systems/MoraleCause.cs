// File:     src/human-systems/MoraleCause.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Personalities, Morale & Squad Dynamics #33; Code Standards #20
// Purpose:  Names the remembered reasons behind a player’s morale.

namespace TacticalDirector.HumanSystems
{
    /// <summary>
    /// Why a player is happy or unhappy (KD-9). The values are serialized: append only, never reuse one, and
    /// never change one between event and standing (FR-HS-030). A new cause also needs a case in every
    /// <see cref="MoraleReasonRules"/> switch and a new <see cref="HumanSystemsConstants.MORALE_CAUSE_SLOT_COUNT"/>.
    /// </summary>
    public enum MoraleCause : byte
    {
        /// <summary>No cause. Never stored.</summary>
        None = 0,

        /// <summary>Event: the club’s results compared with expectation (FR-HS-031).</summary>
        RecentResults = 1,

        /// <summary>Event: the player joined by transfer (FR-HS-033).</summary>
        SettlingIn = 2,

        /// <summary>Standing: a long recovery remains.</summary>
        LongInjury = 3
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-23 | —      | Initial #33 T0b implementation (ERR-033-006). |
#endregion
