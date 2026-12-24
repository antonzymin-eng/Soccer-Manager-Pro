// File:     src/human-systems/ResultExpectation.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Personalities, Morale & Squad Dynamics #33; Code Standards #20
// Purpose:  Names how a club was expected to do in a fixture.

namespace TacticalDirector.HumanSystems
{
    /// <summary>The club’s standing before a fixture, classified by the season loop (#30 §3.3.3).</summary>
    public enum ResultExpectation : byte
    {
        /// <summary>Not classified. Not a legal argument when recording a result (F8).</summary>
        None = 0,

        /// <summary>The opponent was clearly stronger.</summary>
        Underdog,

        /// <summary>Neither club was clearly stronger.</summary>
        Even,

        /// <summary>The club was clearly stronger.</summary>
        Favourite
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-23 | —      | Initial #33 T0b implementation (ERR-033-006). |
#endregion
