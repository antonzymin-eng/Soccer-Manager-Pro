// File:     src/human-systems/MatchDayResult.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Personalities, Morale & Squad Dynamics #33; Code Standards #20
// Purpose:  Names the committed club result recorded as a morale reason.

namespace TacticalDirector.HumanSystems
{
    /// <summary>A fixture outcome, relative to the player’s club.</summary>
    public enum MatchDayResult : byte
    {
        /// <summary>No result. Not a legal argument when recording a result (F8).</summary>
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
// | 1.1     | 2026-12-23 | —      | T0b: describes a recorded fixture, not a day input (ERR-033-006). |
#endregion
