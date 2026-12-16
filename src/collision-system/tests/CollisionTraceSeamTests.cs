// File:     src/collision-system/tests/CollisionTraceSeamTests.cs
// Created:  2026-12-12
// Author:   —
// Spec:     Collision System #3 FR-07 (ERR-003-011), §3.3.2; Code Standards #20.
//           docs/tracking/collision-grounded-review-preregistration.md §8 acceptance criteria 2 and 5.
// Purpose:  Lock the Collision System half of the collision trace seam: recording is observation
//           only, a pair beyond a ceiling cut-off is unexamined (not apart), draws are reported as
//           they happened, and a still-overlapping pair re-emits an onset after a both-grounded skip.

using NUnit.Framework;
using UnityEngine;

using TacticalDirector.AgentMovement;
using TacticalDirector.BallPhysics;

namespace TacticalDirector.CollisionSystem.Tests
{
    [TestFixture]
    public sealed class CollisionTraceSeamTests
    {
        private const ulong Seed = 0x5EED0003UL;

        private sealed class EventCounter : ICollisionEventConsumer
        {
            public int AgentAgent;
            public void OnCollisionEvent(in CollisionEvent evt)
            {
                if (evt.Type == CollisionType.AGENT_AGENT) AgentAgent++;
            }
        }

        private sealed class Scene
        {
            public readonly AgentState[] Agents;
            public readonly PlayerAttributes[] Attrs;
            public readonly int[] Teams;
            public readonly bool[] Keepers;
            public readonly bool[] Knockdown;
            public readonly float[] Force;
            public readonly bool[] Stumble;
            public BallState Ball;

            public Scene(int n)
            {
                Agents = new AgentState[n];
                Attrs = new PlayerAttributes[n];
                Teams = new int[n];
                Keepers = new bool[n];
                Knockdown = new bool[n];
                Force = new float[n];
                Stumble = new bool[n];
                for (int i = 0; i < n; i++) Attrs[i] = PlayerAttributes.CreateDefault();
                Ball = new BallState { Position = new Vector3(5f, 5f, 0.11f), State = BallStateType.Stationary };
            }

            public void Place(int i, Vector2 position, Vector2 velocity, int team, bool grounded = false)
            {
                AgentState a = AgentState.CreateAtPosition(position, velocity.sqrMagnitude > 0f ? velocity.normalized : Vector2.right);
                a.Velocity = velocity;
                a.Speed = velocity.magnitude;
                a.CurrentState = grounded ? AgentMovementState.GROUNDED : AgentMovementState.IDLE;
                Agents[i] = a;
                Teams[i] = team;
            }

            public void Run(CollisionSystem system, int frame, ICollisionEventConsumer consumer)
            {
                system.UpdateCollisions(Agents, Attrs, Teams, Keepers, Knockdown, Force, Stumble,
                    ref Ball, Seed, frame, frame / 60f, consumer);
            }
        }

        // Two opposing agents closing head-on at 8 m/s each, 0.6 m apart: a guaranteed overlap.
        private static Scene HeadOn()
        {
            var s = new Scene(2);
            s.Place(0, new Vector2(52.0f, 20f), new Vector2(8f, 0f), team: 0);
            s.Place(1, new Vector2(52.6f, 20f), new Vector2(-8f, 0f), team: 1);
            return s;
        }

        [Test]
        public void Recording_IsObservationOnly_AndReportsTheDrawsThatHappened()
        {
            Scene plain = HeadOn(), traced = HeadOn();
            var plainSystem = new CollisionSystem();
            var tracedSystem = new CollisionSystem();
            tracedSystem.SetContactRecording(true);
            var plainEvents = new EventCounter();
            var tracedEvents = new EventCounter();

            for (int frame = 1; frame <= 3; frame++)
            {
                plain.Run(plainSystem, frame, plainEvents);
                traced.Run(tracedSystem, frame, tracedEvents);
                for (int i = 0; i < 2; i++)
                {
                    Assert.AreEqual(plain.Agents[i].Position, traced.Agents[i].Position, $"position {i} frame {frame}");
                    Assert.AreEqual(plain.Agents[i].Velocity, traced.Agents[i].Velocity, $"velocity {i} frame {frame}");
                    Assert.AreEqual(plain.Knockdown[i], traced.Knockdown[i], $"knockdown {i} frame {frame}");
                    Assert.AreEqual(plain.Stumble[i], traced.Stumble[i], $"stumble {i} frame {frame}");
                    Assert.AreEqual(plain.Force[i], traced.Force[i], $"force {i} frame {frame}");
                }
                Assert.AreEqual(plainEvents.AgentAgent, tracedEvents.AgentAgent, $"events frame {frame}");
            }
            Assert.AreEqual(0, plainSystem.ContactRecordCount, "recording is off by default");

            // Frame 1 of a fresh traced scene: one processed onset whose draws match the outputs.
            Scene fresh = HeadOn();
            var system = new CollisionSystem();
            system.SetContactRecording(true);
            fresh.Run(system, 1, null);
            Assert.AreEqual(1, system.ContactRecordCount);
            AgentAgentContactRecord r = system.GetContactRecord(0);
            Assert.AreEqual(0, r.LowAgentId);
            Assert.AreEqual(1, r.HighAgentId);
            Assert.IsTrue(r.IsProcessed);
            Assert.IsTrue(r.IsOnset);
            Assert.IsFalse(r.IsSameTeam);
            Assert.Greater(r.ClosingSpeed, 0f, "head-on agents are closing");
            Assert.AreEqual(CollisionDrawZone.Fall, r.LowDrawZone, "opposing contact far above the fall threshold");
            Assert.AreEqual(CollisionDrawZone.Fall, r.HighDrawZone);
            Assert.AreEqual(fresh.Knockdown[0], r.LowFell);
            Assert.AreEqual(fresh.Knockdown[1], r.HighFell);
            Assert.AreEqual(fresh.Stumble[0], r.LowStumbled);
            Assert.AreEqual(fresh.Stumble[1], r.HighStumbled);
            Assert.IsFalse(system.LastPassTruncated);
        }

        [Test]
        public void TruncatedPass_LeavesOverlappingPairsUnexamined_NotApart()
        {
            // 22 agents packed into a 0.4 m square: every pair overlaps (231 pairs), far more than
            // the MaxCollisionPairs ceiling of confirmed contacts.
            var s = new Scene(SpatialHashConstants.AgentCapacity);
            for (int i = 0; i < SpatialHashConstants.AgentCapacity; i++)
            {
                float dx = (i % 5) * 0.1f, dy = (i / 5) * 0.1f;
                s.Place(i, new Vector2(30f + dx, 30f + dy), Vector2.zero, team: i % 2);
            }
            var system = new CollisionSystem();
            system.SetContactRecording(true);
            s.Run(system, 1, null);

            Assert.IsTrue(system.LastPassTruncated, "231 overlapping pairs must reach the ceiling");
            system.CaptureExaminedPairs(out ulong w0, out ulong w1, out ulong w2, out ulong w3);
            var examined = new CollisionPairBitfield();
            examined.RestoreWords(w0, w1, w2, w3);

            int unexamined = 0;
            for (int lo = 0; lo < SpatialHashConstants.AgentCapacity; lo++)
            {
                for (int hi = lo + 1; hi < SpatialHashConstants.AgentCapacity; hi++)
                {
                    if (examined.IsSet(lo, hi)) continue;
                    unexamined++;
                    for (int k = 0; k < system.ContactRecordCount; k++)
                    {
                        AgentAgentContactRecord r = system.GetContactRecord(k);
                        Assert.IsFalse(r.LowAgentId == lo && r.HighAgentId == hi,
                            "an unexamined pair has no record, so the analyzer must treat it as unknown");
                    }
                }
            }
            Assert.Greater(unexamined, 0,
                "some overlapping pairs are never reached: absence from the examined set is not separation");
            Assert.LessOrEqual(system.ContactRecordCount, SpatialHashConstants.MaxCollisionPairs);
        }

        // Tight clusters far apart: every broad-phase candidate is an overlapping pair inside a cluster.
        private static Scene Clusters(params int[] sizes)
        {
            var s = new Scene(SpatialHashConstants.AgentCapacity);
            int agent = 0;
            for (int c = 0; c < sizes.Length; c++)
            {
                for (int m = 0; m < sizes[c]; m++, agent++)
                {
                    float dx = (m % 4) * 0.05f, dy = (m / 4) * 0.05f;
                    s.Place(agent, new Vector2(15f + c * 15f + dx, 30f + dy), Vector2.zero, team: agent % 2);
                }
            }
            for (; agent < SpatialHashConstants.AgentCapacity; agent++)
            {
                s.Place(agent, new Vector2(10f + agent * 4f, 60f), Vector2.zero, team: agent % 2); // isolated
            }
            return s;
        }

        [Test]
        public void CeilingReachedOnTheLastCandidate_IsNotATruncation()
        {
            // 10 + 3 + 2 + 2 agents: 45 + 3 + 1 + 1 = exactly MaxCollisionPairs (50) overlapping pairs,
            // and no other broad-phase candidate. The 50th confirmed contact is the last candidate.
            Assume.That(SpatialHashConstants.MaxCollisionPairs == 50, "fixture sized for the shipped ceiling");
            Scene s = Clusters(10, 3, 2, 2);
            var system = new CollisionSystem();
            system.SetContactRecording(true);
            s.Run(system, 1, null);
            Assert.AreEqual(50, system.ContactRecordCount, "setup: every pair overlaps and is processed");
            Assert.IsFalse(system.LastPassTruncated,
                "no candidate was left unexamined, so the analyzer must not mark other pairs unknown");

            // One more overlapping pair beyond the ceiling (10 + 3 + 3 + 2 = 52 pairs): truncated.
            Scene t = Clusters(10, 3, 3, 2);
            var system2 = new CollisionSystem();
            system2.SetContactRecording(true);
            t.Run(system2, 1, null);
            Assert.IsTrue(system2.LastPassTruncated, "an overlapping pair beyond the ceiling stays unexamined");
        }

        [Test]
        public void StillOverlappingPair_ReEmitsOnset_AfterBothGroundedSkip()
        {
            var system = new CollisionSystem();
            system.SetContactRecording(true);
            var events = new EventCounter();
            var s = new Scene(2);

            // Frame 1: both standing, overlapping, at rest. One onset event.
            s.Place(0, new Vector2(40.0f, 40f), Vector2.zero, team: 0);
            s.Place(1, new Vector2(40.5f, 40f), Vector2.zero, team: 1);
            s.Run(system, 1, events);
            Assert.AreEqual(1, events.AgentAgent);
            Assert.IsTrue(system.GetContactRecord(0).IsOnset);

            // Frame 2: same overlap, both grounded. Skipped: recorded, not processed, no event.
            s.Place(0, new Vector2(40.0f, 40f), Vector2.zero, team: 0, grounded: true);
            s.Place(1, new Vector2(40.5f, 40f), Vector2.zero, team: 1, grounded: true);
            s.Run(system, 2, events);
            Assert.AreEqual(1, events.AgentAgent, "a both-grounded pair emits nothing");
            Assert.AreEqual(1, system.ContactRecordCount);
            AgentAgentContactRecord skipped = system.GetContactRecord(0);
            Assert.IsFalse(skipped.IsProcessed);
            Assert.IsTrue(skipped.LowWasGrounded && skipped.HighWasGrounded);
            Assert.AreEqual(CollisionDrawZone.None, skipped.LowDrawZone);
            Assert.AreEqual(CollisionDrawZone.None, skipped.HighDrawZone);

            // Frame 3: same overlap, one agent standing. The pair was not recorded on the previous
            // executed pass, so it emits a new onset although it never separated (FR-07, ERR-003-011).
            s.Place(0, new Vector2(40.0f, 40f), Vector2.zero, team: 0);
            s.Place(1, new Vector2(40.5f, 40f), Vector2.zero, team: 1, grounded: true);
            s.Run(system, 3, events);
            Assert.AreEqual(2, events.AgentAgent, "re-emitted onset while still overlapping");
            AgentAgentContactRecord resumed = system.GetContactRecord(0);
            Assert.IsTrue(resumed.IsProcessed);
            Assert.IsTrue(resumed.IsOnset);
            Assert.IsTrue(resumed.HighWasGrounded);
            Assert.AreEqual(CollisionDrawZone.None, resumed.HighDrawZone,
                "a grounded participant is inactive and never receives a draw");

            // Frame 4: unchanged overlap. Recorded on the previous executed pass, so no new event.
            s.Place(0, new Vector2(40.0f, 40f), Vector2.zero, team: 0);
            s.Place(1, new Vector2(40.5f, 40f), Vector2.zero, team: 1, grounded: true);
            s.Run(system, 4, events);
            Assert.AreEqual(2, events.AgentAgent);
            Assert.IsFalse(system.GetContactRecord(0).IsOnset);
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                                        |
// | 1.0     | 2026-12-12 | —      | Collision trace seam locks: observation only, truncation, re-emitted onset. |
// | 1.1     | 2026-12-14 | —      | Codex re-review: reaching the ceiling on the last candidate is not a truncation (exact-50 and 52-pair cases). |
#endregion
