// File:     src/competition/CompetitionFormat.cs
// Created:  2026-12-22
// Modified: 2026-12-22
// Author:   —
// Spec:     Competition Structure #43 FR-CP-001; Code Standards #20
// Purpose:  Defines the stable format ordinals for competition instances.

namespace TacticalDirector.Competition
{
    /// <summary>Format of a competition instance, with stable ordinals for persistence.</summary>
    public enum CompetitionFormat : byte
    {
        /// <summary>[FIXED] League format.</summary>
        RoundRobin = 0,

        /// <summary>[FIXED] Single-elimination format.</summary>
        Knockout = 1,

        /// <summary>[FIXED] Round-robin groups followed by knockout rounds.</summary>
        GroupThenKnockout = 2
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                    |
// | 1.0     | 2026-12-22 | —      | Adds the format ordinals. |
#endregion
