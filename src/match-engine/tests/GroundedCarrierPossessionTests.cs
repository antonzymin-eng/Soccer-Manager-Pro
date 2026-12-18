// File:     src/match-engine/tests/GroundedCarrierPossessionTests.cs
// Created:  2026-12-18
// Modified: 2026-12-18
// Author:   —
// Spec:     Collision System #3 FR-05 (ERR-003-014, open); Agent Movement #2 §3.1.5;
//           Defensive AI #14 §3.6.5; Code Standards #20.
// Purpose:  Characterize what a collision knockdown does to possession. A carrier knocked into
//           GROUNDED by a real collision keeps authoritative possession, with the Controlled ball
//           pinned to his position, for the whole grounded spell (tackles suppressed; home/away mirrored).

using NUnit.Framework;
using UnityEngine;

using TacticalDirector.AgentMovement;
using TacticalDirector.BallPhysics;

namespace TacticalDirector.MatchEngine
{
    /// <summary>
    /// Characterization, not a requirement lock: no spec states whether a knockdown should cost the
    /// ball. These tests record current behaviour so a future possession-on-knockdown decision
    /// (ERR-003-014 follow-up) changes them deliberately.
    /// </summary>
    [TestFixture]
    public sealed class GroundedCarrierPossessionTests
    {
        private const ulong Seed = 0x0F1E2D3C4B5A6978UL;
        private const int MaxObservedTicks = 1200;      // 20 s at 60 Hz; far above any grounded dwell
        private const int SuppressedCooldownStrides = 100000;
        private const float PinToleranceM = 1e-3f;
        // A grounded carrier is stationary, so a ball that merely stopped where it was would also
        // pass the position check. Displacing the carrier mid-spell makes the check prove attachment.
        private const int DisplaceAtGroundedTick = 10;
        private const float DisplacementM = 1.0f;

        [TestCase(0)]
        [TestCase(1)]
        public void CollisionKnockdown_CarrierKeepsPossessionThroughoutGroundedSpell(int carrierTeam)
        {
            var engine = new MatchEngine(Seed);
            engine.RunTick(); // frame zero initializes the kickoff formation

            // Isolate the knockdown: no opponent may resolve a tackle during the observation.
            for (int i = 0; i < MatchEngineConstants.SQUAD_SIZE; i++)
            {
                if (engine.AgentTeamId(i) != carrierTeam)
                {
                    engine.TestOnly_SetTackleCooldown(i, SuppressedCooldownStrides);
                }
            }

            (int carrier, int opponent) = PlaceHeadOn(engine, carrierTeam, y: 60f);
            engine.TestOnly_SetPossession(carrier);
            Assert.AreEqual(carrier, engine.TestOnly_PossessingAgentId, "setup: carrier holds the ball");
            Assert.AreEqual(BallStateType.Controlled, engine.TestOnly_BallSnapshot.State, "setup: ball is Controlled");

            int groundedTicks = 0;
            bool recovered = false;
            bool displaced = false;
            Vector2 ballBeforeDisplacement = Vector2.zero;
            for (int t = 0; t < MaxObservedTicks; t++)
            {
                engine.RunTick();
                AgentState s = engine.TestOnly_AgentSnapshot(carrier);
                bool grounded = s.CurrentState == AgentMovementState.GROUNDED;

                if (!grounded)
                {
                    if (groundedTicks > 0)
                    {
                        recovered = true;
                        break;
                    }
                    // Before the knockdown lands, the carrier must not have released the ball some
                    // other way (a kick), or the case under test never arises.
                    Assert.AreEqual(carrier, engine.TestOnly_PossessingAgentId,
                        "setup: carrier still holds the ball before the knockdown, tick " + t);
                    continue;
                }

                groundedTicks++;
                BallState ball = engine.TestOnly_BallSnapshot;
                Assert.AreEqual(carrier, engine.TestOnly_PossessingAgentId,
                    "grounded carrier keeps authoritative possession, grounded tick " + groundedTicks);
                Assert.AreEqual(BallStateType.Controlled, ball.State,
                    "ball stays Controlled under a grounded carrier, grounded tick " + groundedTicks);
                Assert.AreEqual(s.Position.x, ball.Position.x, PinToleranceM, "ball x pinned to grounded carrier");
                Assert.AreEqual(s.Position.y, ball.Position.y, PinToleranceM, "ball y pinned to grounded carrier");

                if (displaced && groundedTicks == DisplaceAtGroundedTick + 1)
                {
                    float moved = (new Vector2(ball.Position.x, ball.Position.y) - ballBeforeDisplacement).magnitude;
                    Assert.AreEqual(DisplacementM, moved, PinToleranceM,
                        "the ball followed the displaced grounded carrier");
                }

                if (groundedTicks == DisplaceAtGroundedTick)
                {
                    // Move the grounded carrier 1 m across the pitch, away from the opponent on the
                    // x axis; state and timers are untouched, so the carrier stays GROUNDED.
                    ballBeforeDisplacement = new Vector2(ball.Position.x, ball.Position.y);
                    Vector2 shifted = s.Position + new Vector2(0f, -DisplacementM);
                    s.Position = shifted;
                    s.LastValidPosition = shifted;
                    engine.TestOnly_SetAgent(carrier, in s);
                    displaced = true;
                }
            }

            Assert.Greater(groundedTicks, DisplaceAtGroundedTick,
                "setup: the carrier must stay grounded past the displacement tick");
            Assert.IsTrue(recovered, "the carrier must leave GROUNDED within the observation window");
            Assert.AreEqual(carrier, engine.TestOnly_PossessingAgentId,
                "carrier still holds the ball on recovery");
            TestContext.WriteLine("carrierTeam=" + carrierTeam + " opponent=" + opponent
                + " groundedTicks=" + groundedTicks);
        }

        // Places the first outfielder of the carrier's team and of the other team head-on, 0.6 m
        // apart, closing at 16 m/s: far above every fall threshold, so each draws a fall with
        // probability 1 (same geometry as MatchEngineCollisionTraceTests.PlaceHeadOn). The carrier
        // runs toward +x for team 0 and toward -x for team 1, mirroring the geometry.
        private static (int, int) PlaceHeadOn(MatchEngine engine, int carrierTeam, float y)
        {
            int carrier = -1, opponent = -1;
            for (int i = 0; i < MatchEngineConstants.SQUAD_SIZE; i++)
            {
                if (engine.TestOnly_IsGoalkeeper(i)) continue;
                int team = engine.AgentTeamId(i);
                if (team == carrierTeam && carrier < 0) carrier = i;
                if (team != carrierTeam && opponent < 0) opponent = i;
            }

            float dir = carrierTeam == 0 ? 1f : -1f;
            float x = carrierTeam == 0 ? 52f : 53f;
            Set(engine, carrier, new Vector2(x, y), new Vector2(8f * dir, 0f));
            Set(engine, opponent, new Vector2(x + 0.6f * dir, y), new Vector2(-8f * dir, 0f));
            return (carrier, opponent);
        }

        private static void Set(MatchEngine engine, int agent, Vector2 position, Vector2 velocity)
        {
            AgentState s = engine.TestOnly_AgentSnapshot(agent);
            s.Position = position;
            s.LastValidPosition = position;
            s.Velocity = velocity;
            s.Speed = velocity.magnitude;
            s.CurrentState = AgentMovementState.SPRINTING;
            engine.TestOnly_SetAgent(agent, in s);
            MovementCommand run = MovementCommand.SprintUrgent(position + velocity.normalized * 30f);
            engine.TestOnly_SetCommand(agent, in run);
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-18 | —      | Initial characterization: a collision-knocked-down carrier keeps possession and the pinned Controlled ball for the whole GROUNDED spell (tackles suppressed), home/away mirrored. |
// | 1.1     | 2026-12-18 | —      | Codex review of 855819f (P2): the position check could not detect a missing attachment, because a grounded carrier is stationary. The carrier is now moved 1 m at grounded tick 10, and the ball must follow it. |
#endregion
