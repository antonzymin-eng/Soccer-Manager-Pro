// File:     src/match-presentation/tests/AnimationDeriverTests.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Match Presentation Depth #48 §5, Code Standards #20
// Purpose:  FM-MP-03: gait thresholds, derived and held facing, purity, mirrored directions and
//           fail-loud input.

using System;

using NUnit.Framework;

using UnityEngine;

namespace TacticalDirector.MatchPresentation.Tests
{
    [TestFixture]
    internal sealed class AnimationDeriverTests
    {
        private const float Tolerance = 1e-3f;
        private const int Agents = MatchPresentationConstants.AnimAgentCapacity;
        private const float Dt = 1f / MatchPresentationConstants.PhysicsTickHz;

        [Test]
        public void Begin_HasNoFacing_BecauseNothingHasMoved()
        {
            AnimationFrameView frame = AnimationDeriver.Begin(100, Grid());
            Assert.IsTrue(frame.IsSet);
            Assert.AreEqual(100, frame.Tick);
            for (int i = 0; i < Agents; i++)
            {
                Assert.IsFalse(frame.Pose(i).HasFacing);
                Assert.AreEqual(GaitState.Walk, frame.Pose(i).Gait);
                Assert.AreEqual(Grid()[i].x, frame.Pose(i).Position.x);
                Assert.AreEqual(Grid()[i].y, frame.Pose(i).Position.y);
            }
        }

        // One tick at each speed, in m/s. The metre-per-tick conversion is what this pins: a wrong tick
        // rate mis-scales every row.
        [TestCase(0.0f, GaitState.Walk)]
        [TestCase(1.5f, GaitState.Walk)]
        [TestCase(2.5f, GaitState.Jog)]
        [TestCase(4.5f, GaitState.Jog)]
        [TestCase(5.5f, GaitState.Sprint)]
        [TestCase(9.0f, GaitState.Sprint)]
        public void Gait_FollowsTheDerivedSpeed(float speed, GaitState expected)
        {
            Assert.AreEqual(expected, StepAll(new Vector2(speed, 0f)).Pose(0).Gait);
        }

        [Test]
        public void Gait_ThresholdsBelongToTheFasterGait()
        {
            Assert.AreEqual(GaitState.Jog, AnimationDeriver.Classify(MatchPresentationConstants.WalkMaxSpeed));
            Assert.AreEqual(GaitState.Sprint, AnimationDeriver.Classify(MatchPresentationConstants.JogMaxSpeed));
        }

        // Both goal directions and both touchline directions, so a sign error cannot hide behind one team.
        [TestCase(1f, 0f)]
        [TestCase(-1f, 0f)]
        [TestCase(0f, 1f)]
        [TestCase(0f, -1f)]
        public void Facing_IsTheDirectionOfTravel(float x, float y)
        {
            AgentPose pose = StepAll(new Vector2(x * 4f, y * 4f)).Pose(Agents - 1);
            Assert.IsTrue(pose.HasFacing);
            Assert.AreEqual(x, pose.Facing.x, Tolerance);
            Assert.AreEqual(y, pose.Facing.y, Tolerance);
        }

        // T-MP-U-001.
        [Test]
        public void StoppedAgent_HoldsItsLastFacing()
        {
            Vector2[] positions = Grid();
            AnimationFrameView moving = Step(AnimationDeriver.Begin(0, positions), positions, new Vector2(0f, -4f));
            AnimationFrameView stopped = AnimationDeriver.Derive(moving, 2, positions);
            Assert.AreEqual(-1f, stopped.Pose(3).Facing.y, Tolerance);

            // A drift below the facing threshold must not turn him either.
            AnimationFrameView drifting = Step(stopped, positions, new Vector2(0.1f, 0f));
            Assert.AreEqual(-1f, drifting.Pose(3).Facing.y, Tolerance);
            Assert.AreEqual(0f, drifting.Pose(3).Facing.x, Tolerance);
        }

        [Test]
        public void GaitStartTick_MovesOnlyWhenTheGaitChanges()
        {
            Vector2[] positions = Grid();
            AnimationFrameView frame = AnimationDeriver.Begin(10, positions);
            frame = Step(frame, positions, new Vector2(1f, 0f));
            Assert.AreEqual(10, frame.Pose(0).GaitStartTick);
            frame = Step(frame, positions, new Vector2(8f, 0f));
            Assert.AreEqual(12, frame.Pose(0).GaitStartTick);
            frame = Step(frame, positions, new Vector2(8f, 0f));
            Assert.AreEqual(12, frame.Pose(0).GaitStartTick);
        }

        [Test]
        public void EachAgent_IsDerivedFromItsOwnPosition()
        {
            Vector2[] positions = Grid();
            AnimationFrameView start = AnimationDeriver.Begin(0, positions);
            const int mover = 13;
            positions[mover] += new Vector2(8f * Dt, 0f);
            AnimationFrameView frame = AnimationDeriver.Derive(start, 1, positions);
            for (int i = 0; i < Agents; i++)
            {
                Assert.AreEqual(i == mover ? GaitState.Sprint : GaitState.Walk, frame.Pose(i).Gait);
                Assert.AreEqual(i == mover, frame.Pose(i).HasFacing);
            }
        }

        // T-MP-U-002 and T-MP-BOUND-005 at T0 scope.
        [Test]
        public void Derivation_IsPure_AndLeavesItsInputsAlone()
        {
            Vector2[] positions = Grid();
            AnimationFrameView start = AnimationDeriver.Begin(0, positions);
            positions[0] += new Vector2(6f * Dt, 0f);
            var before = (Vector2[])positions.Clone();

            AnimationFrameView first = AnimationDeriver.Derive(start, 1, positions);
            AnimationFrameView second = AnimationDeriver.Derive(start, 1, positions);

            CollectionAssert.AreEqual(before, positions);
            Assert.AreEqual(first, second);

            positions[0] = Vector2.zero;
            Assert.AreEqual(before[0].x, first.Pose(0).Position.x, "a frame must not alias its input");
        }

        // T-MP-FAIL-003.
        [TestCase(float.NaN)]
        [TestCase(float.PositiveInfinity)]
        [TestCase(float.NegativeInfinity)]
        public void NonFinitePosition_IsRefused_OnEitherAxis(float bad)
        {
            AnimationFrameView start = AnimationDeriver.Begin(0, Grid());
            Vector2[] badX = Grid();
            badX[Agents - 1].x = bad;
            Vector2[] badY = Grid();
            badY[Agents - 1].y = bad;
            Assert.Throws<ArgumentOutOfRangeException>(() => AnimationDeriver.Begin(0, badX));
            Assert.Throws<ArgumentOutOfRangeException>(() => AnimationDeriver.Begin(0, badY));
            Assert.Throws<ArgumentOutOfRangeException>(() => AnimationDeriver.Derive(start, 1, badX));
            Assert.Throws<ArgumentOutOfRangeException>(() => AnimationDeriver.Derive(start, 1, badY));
        }

        [Test]
        public void FinitePositions_WithANonFiniteSpeed_AreRefused()
        {
            AnimationFrameView start = AnimationDeriver.Begin(0, Grid());
            Vector2[] far = Grid();
            far[0] = new Vector2(float.MaxValue, 0f);
            Assert.Throws<ArgumentOutOfRangeException>(() => AnimationDeriver.Derive(start, 1, far));
        }

        [Test]
        public void HistoryGap_WrongLengthOrUnsetFrame_IsRefused()
        {
            AnimationFrameView start = AnimationDeriver.Begin(5, Grid());
            Assert.Throws<ArgumentException>(() => AnimationDeriver.Derive(start, 5, Grid()));
            Assert.Throws<ArgumentException>(() => AnimationDeriver.Derive(start, 7, Grid()));
            Assert.Throws<ArgumentException>(() => AnimationDeriver.Derive(default, 1, Grid()));
            Assert.Throws<ArgumentException>(() => AnimationDeriver.Derive(start, 6, new Vector2[Agents - 1]));
            Assert.Throws<ArgumentException>(() => AnimationDeriver.Begin(0, new Vector2[Agents + 1]));
            Assert.Throws<ArgumentOutOfRangeException>(() => AnimationDeriver.Begin(-1, Grid()));
        }

        [Test]
        public void Pose_RefusesAnOffPitchId()
        {
            AnimationFrameView frame = AnimationDeriver.Begin(0, Grid());
            Assert.Throws<ArgumentOutOfRangeException>(() => frame.Pose(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => frame.Pose(Agents));
        }

        // Small coordinates keep the one-tick delta well above float rounding.
        private static Vector2[] Grid()
        {
            var positions = new Vector2[Agents];
            for (int i = 0; i < Agents; i++)
            {
                positions[i] = new Vector2(1f + (0.25f * i), 2f);
            }

            return positions;
        }

        private static AnimationFrameView StepAll(Vector2 velocity)
        {
            Vector2[] positions = Grid();
            return Step(AnimationDeriver.Begin(0, positions), positions, velocity);
        }

        private static AnimationFrameView Step(
            in AnimationFrameView previous, Vector2[] positions, Vector2 velocity)
        {
            for (int i = 0; i < positions.Length; i++)
            {
                positions[i] += velocity * Dt;
            }

            return AnimationDeriver.Derive(previous, previous.Tick + 1, positions);
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-12-23 | —      | Initial creation (#48 T0).                                     |
#endregion
