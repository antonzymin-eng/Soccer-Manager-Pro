// File:     src/match-presentation/AnimationDeriver.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Match Presentation Depth #48, Code Standards #20
// Purpose:  FM-MP-03: derives gait and facing from the position history. Reads no engine velocity
//           or facing.

using System;

using UnityEngine;

namespace TacticalDirector.MatchPresentation
{
    /// <summary>
    /// Derives display poses from agent positions alone (FR-MP-019). Pure and allocation-free: the
    /// previous frame is the only history, and the caller holds it.
    /// </summary>
    public static class AnimationDeriver
    {
        /// <summary>
        /// Builds the first frame of a run, or the first after a jump in the tick (a scrub). With no
        /// earlier position every agent is walking and has no known facing.
        /// </summary>
        /// <param name="tick">Physics tick the positions belong to.</param>
        /// <param name="positions">One pitch position (m) per on-pitch agent, indexed by agent id.</param>
        /// <exception cref="ArgumentException"><paramref name="positions"/> has the wrong length.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="tick"/> is negative or a position
        /// is not finite.</exception>
        public static AnimationFrameView Begin(int tick, ReadOnlySpan<Vector2> positions)
        {
            RequireInput(tick, positions);
            Span<AgentPose> poses = stackalloc AgentPose[MatchPresentationConstants.AnimAgentCapacity];
            for (int i = 0; i < poses.Length; i++)
            {
                poses[i] = new AgentPose(positions[i], Vector2.zero, GaitState.Walk, tick);
            }

            return new AnimationFrameView(tick, poses);
        }

        /// <summary>
        /// Derives the frame one tick after <paramref name="previous"/>.
        /// </summary>
        /// <param name="previous">The frame for <paramref name="tick"/> − 1.</param>
        /// <param name="tick">Physics tick the positions belong to.</param>
        /// <param name="positions">One pitch position (m) per on-pitch agent, indexed by agent id.</param>
        /// <exception cref="ArgumentException"><paramref name="previous"/> is unset or not the preceding
        /// tick, or <paramref name="positions"/> has the wrong length. A gap is refused because the
        /// one-tick velocity would be overstated; use <see cref="Begin"/> after one.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="tick"/> is negative, or a
        /// position or derived speed is not finite.</exception>
        public static AnimationFrameView Derive(
            in AnimationFrameView previous, int tick, ReadOnlySpan<Vector2> positions)
        {
            RequireInput(tick, positions);
            if (!previous.IsSet || previous.Tick != tick - 1)
            {
                throw new ArgumentException("The previous frame is not the preceding tick.", nameof(previous));
            }

            Span<AgentPose> poses = stackalloc AgentPose[MatchPresentationConstants.AnimAgentCapacity];
            for (int i = 0; i < poses.Length; i++)
            {
                poses[i] = Advance(previous.Pose(i), positions[i], tick);
            }

            return new AnimationFrameView(tick, poses);
        }

        /// <summary>The gait for a derived speed (m/s).</summary>
        internal static GaitState Classify(float speed)
        {
            if (speed < MatchPresentationConstants.WalkMaxSpeed)
            {
                return GaitState.Walk;
            }

            return speed < MatchPresentationConstants.JogMaxSpeed ? GaitState.Jog : GaitState.Sprint;
        }

        private static AgentPose Advance(in AgentPose previous, Vector2 position, int tick)
        {
            Vector2 velocity = (position - previous.Position) * MatchPresentationConstants.PhysicsTickHz;
            float speed = velocity.magnitude;
            PresentationGate.RequireFinite(speed);

            GaitState gait = Classify(speed);
            // A stopped agent faces the way it last moved; a near-zero velocity's direction is noise.
            Vector2 facing = speed > MatchPresentationConstants.FacingMinSpeed
                ? velocity / speed
                : previous.Facing;
            int gaitStartTick = gait == previous.Gait ? previous.GaitStartTick : tick;
            return new AgentPose(position, facing, gait, gaitStartTick);
        }

        private static void RequireInput(int tick, ReadOnlySpan<Vector2> positions)
        {
            PresentationGate.RequireTick(tick);
            if (positions.Length != MatchPresentationConstants.AnimAgentCapacity)
            {
                throw new ArgumentException("One position per on-pitch agent is required.", nameof(positions));
            }

            for (int i = 0; i < positions.Length; i++)
            {
                PresentationGate.RequireFinite(positions[i]);
            }
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-12-23 | —      | Initial creation (#48 T0).                                     |
#endregion
