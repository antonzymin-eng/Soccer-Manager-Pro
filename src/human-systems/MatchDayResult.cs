// File:     src/human-systems/MatchDayResult.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Personalities, Morale & Squad Dynamics #33; Code Standards #20
// Purpose:  Names the committed club result consumed by the morale projection.

namespace TacticalDirector.HumanSystems
{
    /// <summary>The day’s fixture outcome, relative to the player’s club.</summary>
    public enum MatchDayResult : byte
    {
        /// <summary>The club had no fixture.</summary>
        None = 0,

        /// <summary>The club won.</summary>
        Win,

        /// <summary>The club drew.</summary>
        Draw,

        /// <summary>The club lost.</summary>
        Loss
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-23 | —      | Initial #33 T0 implementation. |
#endregion
