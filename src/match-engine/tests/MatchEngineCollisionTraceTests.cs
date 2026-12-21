// File:     src/match-engine/tests/MatchEngineCollisionTraceTests.cs
// Created:  2026-12-12
// Modified: 2026-12-17 [v1.2] (ERR-003-012: mirrored pending-whistle handoff regression)
// Author:   —
// Spec:     Collision System #3 FR-07 (ERR-003-011); Agent Movement #2 §3.1.5; #11 §3.8.5; ERR-003-012;
//           Deterministic Simulation #16 (snapshot digest). Code Standards #20.
//           docs/tracking/collision-grounded-review-preregistration.md §8 acceptance criteria 1, 3, 4.
// Purpose:  Lock the engine half of the collision trace seam: arming it leaves every per-tick
//           snapshot digest unchanged (home and away mirrored); every collision knockdown links to
//           a recorded fall and a delivered flag; keeper whistles and full time clear or suppress
//           delivery as specified.

using System;

using NUnit.Framework;
using UnityEngine;

using TacticalDirector.AgentMovement;
using TacticalDirector.BallPhysics;
using TacticalDirector.CollisionSystem;
using TacticalDirector.GoalkeeperMechanics;
using TacticalDirector.TacticalInstructions;

namespace TacticalDirector.MatchEngine
{
    [TestFixture]
    public sealed class MatchEngineCollisionTraceTests
    {
        private const ulong Seed = 0x0F1E2D3C4B5A6978UL;
        private const int ShortTicks = 3600; // one match minute

        // ── Criterion 1: digest neutrality + integrity, home and away mirrored ──────────────

        [TestCase(0)]
        [TestCase(1)]
        public void ArmedTrace_LeavesEveryDigestUnchanged_AndLinksEveryKnockdown(int kickoffTeam)
        {
            RunNeutralityAndIntegrity(kickoffTeam, ShortTicks);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void ArmedTrace_FullMatch_LeavesEveryDigestUnchanged(int kickoffTeam)
        {
            if (Environment.GetEnvironmentVariable("TD_COLLISION_TRACE_FULL") != "1")
            {
                Assert.Ignore("Set TD_COLLISION_TRACE_FULL=1 to run the full-match neutrality check.");
            }
            RunNeutralityAndIntegrity(kickoffTeam, (int)MatchEngineConstants.MATCH_TICKS_TOTAL);
        }

        private static void RunNeutralityAndIntegrity(int kickoffTeam, int ticks)
        {
            var kickoff = new Vector2(52.5f, 34f);
            var plain = new MatchEngine(Seed);
            plain.TestOnly_ApplyRestart(kickoff, kickoffTeam);
            var expected = new byte[ticks][];
            for (int i = 0; i < ticks; i++)
            {
                plain.RunTick();
                expected[i] = plain.CurrentSnapshotDigest;
            }

            var engine = new MatchEngine(Seed);
            CollisionTraceRecorder trace = engine.TestOnly_ArmCollisionTrace();
            engine.TestOnly_ApplyRestart(kickoff, kickoffTeam);

            int n = MatchEngineConstants.SQUAD_SIZE;
            var wasGrounded = new bool[n];
            uint pendingAfterResolve = 0u;     // flags left set by the previous Resolve
            int collisionEntries = 0, deliveredFalls = 0, recordedFalls = 0;
            int deadTicks = 0, heldTicks = 0;

            for (int i = 0; i < ticks; i++)
            {
                engine.RunTick();
                CollectionAssert.AreEqual(expected[i], engine.CurrentSnapshotDigest, "frame " + (i + 1));

                long tick = (long)engine.CurrentTick;
                if (!engine.TestOnly_MatchEnded)
                {
                    // Physics of this tick read exactly the flags the previous Resolve left set.
                    Assert.AreEqual(tick, trace.PhysicsTick);
                    Assert.IsTrue(trace.MovementRan, "movement runs on every active tick");
                    Assert.AreEqual(pendingAfterResolve, trace.DeliveredKnockdownMask, "delivery at tick " + tick);
                }
                deliveredFalls += Bits(trace.DeliveredKnockdownMask);

                // Every collision knockdown entry this tick was a delivered flag.
                for (int a = 0; a < n; a++)
                {
                    AgentState s = engine.TestOnly_AgentSnapshot(a);
                    bool grounded = s.CurrentState == AgentMovementState.GROUNDED;
                    if (grounded && !wasGrounded[a] && s.GroundedReason == GroundedReason.COLLISION)
                    {
                        collisionEntries++;
                        Assert.AreNotEqual(0u, trace.DeliveredKnockdownMask & (1u << a),
                            $"collision entry for agent {a} at tick {tick} has no delivered flag");
                    }
                    if ((trace.DeliveredKnockdownMask & (1u << a)) != 0u)
                    {
                        // Preregistration §3: a delivered flag must produce a NEW entry tagged COLLISION.
                        // Merely ending the tick grounded would also pass for an agent already down,
                        // or grounded for another reason.
                        Assert.IsTrue(grounded && !wasGrounded[a] && s.GroundedReason == GroundedReason.COLLISION,
                            $"delivered flag for agent {a} at tick {tick} did not produce a new COLLISION entry " +
                            $"(grounded={grounded}, wasGrounded={wasGrounded[a]}, reason={s.GroundedReason})");
                    }
                    wasGrounded[a] = grounded;
                }

                // This tick's Resolve: the flags set equal the falls the records report.
                Assert.AreEqual(tick, trace.ResolveTick);
                if (trace.PassExecuted)
                {
                    CollisionBallContext context = trace.BallContextAtCollision();
                    if (context == CollisionBallContext.Dead) deadTicks++;
                    if (context == CollisionBallContext.Held) heldTicks++;
                    uint fellMask = 0u;
                    for (int k = 0; k < engine.TestOnly_CollisionContactRecordCount; k++)
                    {
                        AgentAgentContactRecord r = engine.TestOnly_CollisionContactRecord(k);
                        if (r.LowFell) fellMask |= 1u << r.LowAgentId;
                        if (r.HighFell) fellMask |= 1u << r.HighAgentId;
                        Assert.IsFalse(r.LowFell && r.LowWasGrounded, "a grounded participant gets no draw");
                        Assert.IsFalse(r.HighFell && r.HighWasGrounded, "a grounded participant gets no draw");
                    }
                    Assert.AreEqual(fellMask, trace.KnockdownMaskAfterPass, "recorded falls vs flags at tick " + tick);
                    recordedFalls += Bits(fellMask);
                    pendingAfterResolve = trace.KnockdownMaskAfterPass & ~trace.CancelledKnockdownMask;
                }
                else
                {
                    pendingAfterResolve = 0u;
                }
            }

            // Non-vacuity: the window must contain real knockdowns, or the locks above prove nothing.
            Assert.Greater(recordedFalls, 0, "no fall recorded in the window");
            Assert.Greater(deliveredFalls, 0, "no knockdown delivered in the window");
            Assert.Greater(collisionEntries, 0, "no collision GROUNDED entry in the window");
            Assert.AreEqual(collisionEntries, deliveredFalls,
                "every delivered flag is exactly one new COLLISION entry, and vice versa");
            Assert.Greater(deadTicks, 0, "the kick-off restart must classify as Dead at the collision step");
            Assert.Greater(heldTicks, 0, "live play must classify a Controlled carrier as Held");
        }

        // ── Restart classification: a placed restart is Dead before Held is considered ─────

        [TestCase(0)]
        [TestCase(1)]
        public void PlacedRestart_DesignatedTaker_ClassifiesAsDead_NotAsCarrier(int awardedTeam)
        {
            var engine = new MatchEngine(Seed);
            CollisionTraceRecorder trace = engine.TestOnly_ArmCollisionTrace();
            engine.RunTick(); // frame zero initializes the kickoff formation
            var spot = new Vector2(awardedTeam == 0 ? 30f : 75f, 20f);
            engine.TestOnly_ApplyRestart(spot, awardedTeam);
            int taker = engine.PossessingAgentId;
            Assert.GreaterOrEqual(taker, 0, "setup: the restart designates a taker");
            Assert.AreEqual(awardedTeam, engine.AgentTeamId(taker));

            // Put an opponent into contact with the taker, so a collision involving the possessor
            // happens while the restart ball is still placed: the case a possessor-only rule calls C.
            int opponent = -1;
            for (int i = 0; i < MatchEngineConstants.SQUAD_SIZE; i++)
            {
                if (engine.AgentTeamId(i) != awardedTeam && !engine.TestOnly_IsGoalkeeper(i)) { opponent = i; break; }
            }
            Vector2 takerPos = engine.TestOnly_AgentSnapshot(taker).Position;
            AgentState o = engine.TestOnly_AgentSnapshot(opponent);
            o.Position = takerPos + new Vector2(0.4f, 0f);
            o.LastValidPosition = o.Position;
            o.Velocity = Vector2.zero;
            o.Speed = 0f;
            engine.TestOnly_SetAgent(opponent, in o);
            MovementCommand stop = MovementCommand.Stop(o.Position);
            engine.TestOnly_SetCommand(opponent, in stop);

            engine.RunTick();
            Assert.IsTrue(trace.PassExecuted);
            Assert.IsTrue(trace.BallAtCollision.State == BallStateType.Stationary
                && trace.PossessingAgentIdAtCollision == taker,
                "the restart ball must still be placed at the collision step for this case to apply");
            bool takerInContact = false;
            for (int k = 0; k < engine.TestOnly_CollisionContactRecordCount; k++)
            {
                AgentAgentContactRecord r = engine.TestOnly_CollisionContactRecord(k);
                if (r.LowAgentId == taker || r.HighAgentId == taker) takerInContact = true;
            }
            Assert.IsTrue(takerInContact, "setup: a contact involving the designated taker was recorded");
            Assert.AreEqual(CollisionBallContext.Dead, trace.BallContextAtCollision(),
                "a designated taker over a placed ball is a dead ball, not a carrier (C) or third-party holder (T)");
        }

        // ── Criterion 3: post-collision keeper whistle cancels delivery ───────────────────────

        [TestCase(0)]
        [TestCase(1)]
        public void PostCollisionKeeperWhistle_IsRecordedAsCancelledDelivery(int team)
        {
            // W8 C fixture: the keeper holds the ball; the hand-control offence fires after the
            // collision step at Claim + 481 (ApplyKeeperHandControlOffence → FinishKeeperWhistle).
            MatchEngine engine = W8BDistributionTests.Fixture(GkDistributionPolicy.SlowDown, team, false);
            GoalkeeperTickState state = engine.TestOnly_GoalkeeperState;
            state.ReleaseTickEarliest[team] = int.MaxValue;
            engine.TestOnly_RestoreGoalkeeperState(in state);
            CollisionTraceRecorder trace = engine.TestOnly_ArmCollisionTrace();

            (int a, int b) = PlaceHeadOn(engine, x: 52f, y: 60f);
            engine.TestOnly_SetPhysicsFrame(ClaimFrame + 480);
            int whistles = engine.TestOnly_KeeperWhistleFinishCount;
            engine.RunTick();

            Assert.AreEqual(whistles + 1, engine.TestOnly_KeeperWhistleFinishCount, "the corner whistle fired");
            Assert.IsTrue(trace.PassExecuted, "the collision pass ran before the whistle");
            uint pair = (1u << a) | (1u << b);
            Assert.AreNotEqual(0u, trace.KnockdownMaskAfterPass & pair, "setup: the head-on contact must knock someone down");
            Assert.AreEqual(trace.KnockdownMaskAfterPass, trace.CancelledKnockdownMask,
                "every flag the pass set was cleared by the whistle and is recorded as cancelled");

            engine.RunTick();
            Assert.IsTrue(trace.MovementRan);
            Assert.AreEqual(0u, trace.DeliveredKnockdownMask, "a cancelled flag is never delivered");
            Assert.AreNotEqual(AgentMovementState.GROUNDED, engine.TestOnly_AgentSnapshot(a).CurrentState);
            Assert.AreNotEqual(AgentMovementState.GROUNDED, engine.TestOnly_AgentSnapshot(b).CurrentState);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void PendingKeeperWhistle_SkipsCollisionPassWithoutRedeliveringKnockdown(int team)
        {
            var engine = new MatchEngine(Seed);
            CollisionTraceRecorder trace = engine.TestOnly_ArmCollisionTrace();
            engine.RunTick(); // Initialize kickoff formation before placing the collision pair.

            float x = team == 0 ? 20f : MatchEngineConstants.PITCH_LENGTH_M - 20f;
            float y = team == 0 ? 60f : MatchEngineConstants.PITCH_WIDTH_M - 60f;
            // This contact can knock an outfielder down while producing a force below the normalization cap.
            float speed = team == 0 ? 2.4f : -2.4f;
            (int a, int b) = PlaceHeadOn(engine, x, y, speed);
            int target = team == 0 ? a : b;
            uint targetBit = 1u << target;

            engine.RunTick();
            long contactTick = trace.ResolveTick;
            Assert.AreEqual(CollisionPassStatus.Ran, trace.PassStatus);
            Assert.AreEqual(targetBit, trace.KnockdownMaskAfterPass & targetBit,
                "the contact must produce a knockdown for the selected outfielder");

            // Check the force carried over from the real pair response. A saturated example
            // would also pass if the handoff sent 1 for every knockdown.
            float expectedForce = 0f;
            for (int i = 0; i < engine.TestOnly_CollisionContactRecordCount; i++)
            {
                AgentAgentContactRecord contact = engine.TestOnly_CollisionContactRecord(i);
                if (contact.LowAgentId == Math.Min(a, b) && contact.HighAgentId == Math.Max(a, b))
                {
                    expectedForce = contact.ImpactForce / CollisionPhysicsConstants.MaxCollisionForceRef;
                    break;
                }
            }
            Assert.That(expectedForce, Is.GreaterThan(0f).And.LessThan(1f),
                "the fixture requires an unsaturated contact force");

            var illegalContact = new Vector3(x, MatchEngineConstants.PITCH_WIDTH_M * 0.5f,
                MatchEngineConstants.BALL_REST_HEIGHT_M);
            engine.TestOnly_ForceBallLoose(illegalContact, Vector3.zero);
            int keeper = team * (MatchEngineConstants.SQUAD_SIZE / 2);
            Assert.IsFalse(engine.TestOnly_TryKeeperHandContact(keeper, illegalContact));

            engine.RunTick();
            Assert.AreEqual(contactTick + 1, trace.PhysicsTick);
            Assert.AreEqual(targetBit, trace.DeliveredKnockdownMask & targetBit);
            Assert.AreEqual(CollisionPassStatus.SkippedPendingWhistle, trace.PassStatus);
            AgentState entry = engine.TestOnly_AgentSnapshot(target);
            Assert.AreEqual(AgentMovementState.GROUNDED, entry.CurrentState);
            Assert.AreEqual(GroundedReason.COLLISION, entry.GroundedReason);
            Assert.AreEqual(expectedForce, entry.CollisionForce, 1e-6f);

            engine.RunTick();
            Assert.AreEqual(contactTick + 2, trace.PhysicsTick);
            Assert.IsTrue(trace.MovementRan);
            Assert.AreEqual(0u, trace.DeliveredKnockdownMask, "the whistle clears the prior delivery");
            AgentState recovery = engine.TestOnly_AgentSnapshot(target);
            Assert.AreEqual(AgentMovementState.GROUNDED, recovery.CurrentState);
            Assert.AreEqual(entry.CollisionForce, recovery.CollisionForce);
            Assert.Greater(recovery.TimeInState, entry.TimeInState, "grounded dwell continues after the whistle");
        }

        // ── Criterion 4: a fall on the last active tick is never read by movement ─────────────

        [TestCase(20f)]
        [TestCase(85f)]
        public void FallOnLastActiveTick_IsRecordedAsFullTimeNonDelivery(float x)
        {
            var engine = new MatchEngine(Seed);
            CollisionTraceRecorder trace = engine.TestOnly_ArmCollisionTrace();
            long last = MatchEngineConstants.MATCH_TICKS_TOTAL - 1;

            engine.RunTick(); // frame zero initializes the kickoff formation before any clock jump
            // Process last - 1 first so the half-time transition (and its restart) is behind us.
            engine.TestOnly_SetPhysicsFrame((int)(last - 2));
            engine.RunTick();
            Assert.IsFalse(engine.TestOnly_MatchEnded);

            (int a, int b) = PlaceHeadOn(engine, x, y: 60f);
            engine.RunTick();
            Assert.AreEqual(last, (long)engine.CurrentTick);
            Assert.IsTrue(trace.PassExecuted);
            uint pair = (1u << a) | (1u << b);
            uint pending = trace.KnockdownMaskAfterPass & ~trace.CancelledKnockdownMask;
            Assert.AreNotEqual(0u, pending & pair, "setup: the head-on contact must knock someone down");

            engine.RunTick();
            Assert.IsTrue(engine.TestOnly_MatchEnded);
            Assert.AreEqual((long)MatchEngineConstants.MATCH_TICKS_TOTAL, trace.PhysicsTick);
            Assert.IsFalse(trace.MovementRan, "Physics returns at full time; the pending flag is never read");
            Assert.AreEqual(0u, trace.DeliveredKnockdownMask);
            Assert.AreEqual(CollisionPassStatus.SkippedMatchEnded, trace.PassStatus);
            Assert.AreNotEqual(AgentMovementState.GROUNDED, engine.TestOnly_AgentSnapshot(a).CurrentState);
            Assert.AreNotEqual(AgentMovementState.GROUNDED, engine.TestOnly_AgentSnapshot(b).CurrentState);
        }

        private const int ClaimFrame = 1001; // W8BDistributionTests.Fixture's claim frame.

        // Places the first outfielder of each team head-on. The default closing speed of
        // 16 m/s saturates the fall probability. A negative speed mirrors the contact direction.
        private static (int, int) PlaceHeadOn(MatchEngine engine, float x, float y, float speed = 8f)
        {
            int a = -1, b = -1;
            for (int i = 0; i < MatchEngineConstants.SQUAD_SIZE; i++)
            {
                if (engine.TestOnly_IsGoalkeeper(i)) continue;
                if (engine.AgentTeamId(i) == 0 && a < 0) a = i;
                if (engine.AgentTeamId(i) == 1 && b < 0) b = i;
            }
            Set(engine, a, new Vector2(x, y), new Vector2(speed, 0f));
            Set(engine, b, new Vector2(x + Math.Sign(speed) * 0.6f, y), new Vector2(-speed, 0f));
            return (a, b);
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

        private static int Bits(uint mask)
        {
            int count = 0;
            for (; mask != 0u; mask &= mask - 1u) count++;
            return count;
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                                                   |
// | 1.0     | 2026-12-12 | —      | Collision trace seam: digest neutrality (mirrored), integrity, whistle and full time. |
// | 1.1     | 2026-12-12 | —      | Codex review: a delivered flag must be a NEW COLLISION entry (and entries = deliveries); Dead/Held non-vacuity; mirrored placed-restart test (Dead before C/T). |
// | 1.2     | 2026-12-17 | —      | ERR-003-012: mirrored pending keeper whistle lock for one-time delivery, normalized force, and uninterrupted recovery. |
#endregion
