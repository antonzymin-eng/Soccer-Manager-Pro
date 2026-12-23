// File:     src/match-presentation/AgentPose.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Match Presentation Depth #48, Code Standards #20
// Purpose:  One agent's derived display pose on one tick.

using UnityEngine;

namespace TacticalDirector.MatchPresentation
{
    /// <summary>
    /// One agent's display pose. Carries the position it was derived from, so a frame is the whole
    /// history the next frame needs (#48 §3.3).
    /// </summary>
    public readonly struct AgentPose
    {
        /// <summary>Pitch position (m, corner origin).</summary>
        public readonly Vector2 Position;

        /// <summary>Unit facing, or zero while the agent has not yet moved.</summary>
        public readonly Vector2 Facing;

        /// <summary>Current gait.</summary>
        public readonly GaitState Gait;

        /// <summary>Tick the current gait began on, so a renderer can phase its clip.</summary>
        public readonly int GaitStartTick;

        /// <summary>Creates a pose.</summary>
        internal AgentPose(Vector2 position, Vector2 facing, GaitState gait, int gaitStartTick)
        {
            Position = position;
            Facing = facing;
            Gait = gait;
            GaitStartTick = gaitStartTick;
        }

        /// <summary>Whether <see cref="Facing"/> is known. It is unknown until the agent first moves:
        /// #48 reads no facing from the engine (FR-MP-019).</summary>
        public bool HasFacing => Facing.x != 0f || Facing.y != 0f;
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-12-23 | —      | Initial creation (#48 T0).                                     |
#endregion
