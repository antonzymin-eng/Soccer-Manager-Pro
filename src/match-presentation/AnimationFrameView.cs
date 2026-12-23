// File:     src/match-presentation/AnimationFrameView.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Match Presentation Depth #48, Code Standards #20
// Purpose:  The by-value animation frame a renderer consumes: one derived pose per on-pitch agent.

using System;

namespace TacticalDirector.MatchPresentation
{
    /// <summary>
    /// Every on-pitch agent's pose on one tick, held by value (FR-MP-028). Built only by
    /// <see cref="AnimationDeriver"/>.
    /// </summary>
    public readonly struct AnimationFrameView
    {
        // Inline storage, for the reasons given in CommentaryFeedView. The field count is locked to
        // AnimAgentCapacity by test.
        private readonly AgentPose _pose0;
        private readonly AgentPose _pose1;
        private readonly AgentPose _pose2;
        private readonly AgentPose _pose3;
        private readonly AgentPose _pose4;
        private readonly AgentPose _pose5;
        private readonly AgentPose _pose6;
        private readonly AgentPose _pose7;
        private readonly AgentPose _pose8;
        private readonly AgentPose _pose9;
        private readonly AgentPose _pose10;
        private readonly AgentPose _pose11;
        private readonly AgentPose _pose12;
        private readonly AgentPose _pose13;
        private readonly AgentPose _pose14;
        private readonly AgentPose _pose15;
        private readonly AgentPose _pose16;
        private readonly AgentPose _pose17;
        private readonly AgentPose _pose18;
        private readonly AgentPose _pose19;
        private readonly AgentPose _pose20;
        private readonly AgentPose _pose21;

        /// <summary>Physics tick this frame shows.</summary>
        public readonly int Tick;

        /// <summary>Whether this frame was derived. False only for the default value, which has no
        /// positions to derive from.</summary>
        public readonly bool IsSet;

        /// <summary>Copies exactly <see cref="MatchPresentationConstants.AnimAgentCapacity"/> poses.</summary>
        internal AnimationFrameView(int tick, ReadOnlySpan<AgentPose> poses)
        {
            if (poses.Length != MatchPresentationConstants.AnimAgentCapacity)
            {
                throw new ArgumentException("A frame needs one pose per on-pitch agent.", nameof(poses));
            }

            Tick = tick;
            IsSet = true;
            _pose0 = poses[0];
            _pose1 = poses[1];
            _pose2 = poses[2];
            _pose3 = poses[3];
            _pose4 = poses[4];
            _pose5 = poses[5];
            _pose6 = poses[6];
            _pose7 = poses[7];
            _pose8 = poses[8];
            _pose9 = poses[9];
            _pose10 = poses[10];
            _pose11 = poses[11];
            _pose12 = poses[12];
            _pose13 = poses[13];
            _pose14 = poses[14];
            _pose15 = poses[15];
            _pose16 = poses[16];
            _pose17 = poses[17];
            _pose18 = poses[18];
            _pose19 = poses[19];
            _pose20 = poses[20];
            _pose21 = poses[21];
        }

        /// <summary>Returns the pose of agent <paramref name="agentId"/>.</summary>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="agentId"/> is not an on-pitch
        /// slot.</exception>
        public AgentPose Pose(int agentId)
        {
            switch (agentId)
            {
                case 0: return _pose0;
                case 1: return _pose1;
                case 2: return _pose2;
                case 3: return _pose3;
                case 4: return _pose4;
                case 5: return _pose5;
                case 6: return _pose6;
                case 7: return _pose7;
                case 8: return _pose8;
                case 9: return _pose9;
                case 10: return _pose10;
                case 11: return _pose11;
                case 12: return _pose12;
                case 13: return _pose13;
                case 14: return _pose14;
                case 15: return _pose15;
                case 16: return _pose16;
                case 17: return _pose17;
                case 18: return _pose18;
                case 19: return _pose19;
                case 20: return _pose20;
                case 21: return _pose21;
                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(agentId), agentId, "The agent id is not an on-pitch slot.");
            }
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-12-23 | —      | Initial creation (#48 T0).                                     |
#endregion
