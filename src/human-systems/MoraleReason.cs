// File:     src/human-systems/MoraleReason.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Personalities, Morale & Squad Dynamics #33; Code Standards #20
// Purpose:  Carries one remembered morale cause to a reader.

namespace TacticalDirector.HumanSystems
{
    /// <summary>One non-zero morale cause, copied for a reader (FR-HS-034).</summary>
    public readonly struct MoraleReason
    {
        /// <summary>Why morale is affected.</summary>
        public MoraleCause Cause { get; }

        /// <summary>Remembered strength before the player’s personality is applied, in signed per-mille.</summary>
        public int StrengthPermille { get; }

        /// <summary>Contribution to the morale target after personality, in signed per-mille.</summary>
        public int EffectPermille { get; }

        internal MoraleReason(MoraleCause cause, int strengthPermille, int effectPermille)
        {
            Cause = cause;
            StrengthPermille = strengthPermille;
            EffectPermille = effectPermille;
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-23 | —      | Initial #33 T0b implementation (ERR-033-006). |
#endregion
