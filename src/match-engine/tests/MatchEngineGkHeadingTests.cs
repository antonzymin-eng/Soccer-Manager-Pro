// File:     src/match-engine/tests/MatchEngineGkHeadingTests.cs
// Created:  2026-07-22
// Modified: 2026-12-08 (#441: full-match regression counts across the six frozen seeds)
// Modified: 2026-12-07 (ERR-010-007: mirrored forecast, contact, restore, and episode checks)
// Modified: 2026-12-07 (#441: full-match regression for a header committed outside proximity range)
// Modified: 2026-12-04 (#441: mirrored tactical-commit and physics-contact regressions)
// Modified: 2026-11-20 (ERR-010-005 review P2: KD-7 episode-latch locks, home/away)
// Modified: 2026-11-20 (ERR-010-005: composed header-trigger approach-condition regressions, home/away)
// Modified: 2026-09-22 (W3: Head-wins-Hand event provenance retains mixed-duel id)
// Modified: 2026-09-22 (W3: composed home/away Head-wins-Hand route through real #10 geometry)
// Modified: 2026-09-22 (W3: mirrored home/away claim lifecycle + composed real Hand-contact tests)
// Modified: 2026-07-23
// Author:   —
// Spec:     GK/Heading engine-integration design supplement
//           (docs/tracking/gk-heading-engine-integration-design.md) §7, Phase 1; Code Standards #20
// Purpose:  Phase-1 locks for the opt-in GK (#11) / Heading (#10) wiring: the projections are a LIVE
//           consumer (a save/header intent is committed seeded from ToGoalkeeper/ToHeading), a
//           flag-on engine is forward-deterministic, a flag-off engine ticks unchanged and commits
//           nothing, and the durable snapshot path fails loud while the flag is on (KD-11 / §6).

using System.Collections.Generic;

using NUnit.Framework;

using UnityEngine;

using TacticalDirector.DeterministicSim;
using TacticalDirector.CollisionSystem;
using TacticalDirector.BallPhysics;
using TacticalDirector.GoalkeeperMechanics;
using TacticalDirector.HeadingMechanics;
using TacticalDirector.EventSystem;
using TacticalDirector.AgentMovement;
using TacticalDirector.PlayerDatabase;

namespace TacticalDirector.MatchEngine
{
    /// <summary>Phase-1 integration locks for the GK/Heading opt-in wiring.</summary>
    [TestFixture]
    public sealed class MatchEngineGkHeadingTests
    {
        private const ulong MatchSeed = 0x0BADF00DDEADBEEFUL;
        private const int   TickCount = 120;

        private sealed class OrderedCollisionProbe : ICollisionEventConsumer
        {
            private readonly string _name;
            private readonly List<string> _order;

            internal OrderedCollisionProbe(string name, List<string> order)
            {
                _name = name;
                _order = order;
            }

            internal int Count { get; private set; }

            public void OnCollisionEvent(in CollisionEvent evt)
            {
                Count++;
                _order.Add(_name + ":" + evt.Entity2ID.ToString());
            }
        }

        private static int RequiredCount =>
            MatchEngineConstants.PLAYERS_PER_TEAM + MatchEngineConstants.SUBSTITUTES_PER_TEAM;

        private static PlayerPosition PosFor(int localIndex)
        {
            if (localIndex == 0)  return PlayerPosition.Goalkeeper;
            if (localIndex <= 4)  return PlayerPosition.Defender;
            if (localIndex <= 8)  return PlayerPosition.Midfielder;
            if (localIndex <= 10) return PlayerPosition.Forward;
            switch ((localIndex - 11) % 3)
            {
                case 0:  return PlayerPosition.Defender;
                case 1:  return PlayerPosition.Midfielder;
                default: return PlayerPosition.Forward;
            }
        }

        private static PlayerRecord[] CoherentPlayers(int clubId)
        {
            var players = new PlayerRecord[RequiredCount];
            for (int k = 0; k < players.Length; k++)
            {
                PlayerRecord p = PlayerRecord.CreateDefault(clubId * PlayerDatabaseConstants.CLUB_SQUAD_SIZE + k);
                p.Position = PosFor(k);
                players[k] = p;
            }
            return players;
        }

        private static Squad DefaultSquad(int clubId) => new Squad(clubId, CoherentPlayers(clubId));

        /// <summary>A squad whose GK (local index 0) carries a recognisably non-neutral Pace (19), so the
        /// committed save intent's projected Pace reveals whether the roster value flowed through.</summary>
        private static Squad SquadWithDistinctGoalkeeper(int clubId)
        {
            PlayerRecord[] players = CoherentPlayers(clubId);
            var gk = TacticalDirector.PlayerDatabase.PlayerAttributes.CreateDefault();
            gk.Pace = 19;   // ToGoalkeeper copies Pace → the committed attrs must carry 19f
            players[0].Attributes = gk;
            return new Squad(clubId, players);
        }

        private static Squad SquadWithHeadBeatsHandProfiles(int clubId)
        {
            PlayerRecord[] players = CoherentPlayers(clubId);

            var gk = TacticalDirector.PlayerDatabase.PlayerAttributes.CreateDefault();
            gk.Balance = 1;
            gk.Strength = 1;
            gk.Aerial = 1;
            players[0].Attributes = gk;

            var header = TacticalDirector.PlayerDatabase.PlayerAttributes.CreateDefault();
            header.Heading = 20;
            header.Balance = 20;
            header.Strength = 20;
            header.Aerial = 20;
            players[1].Attributes = header;

            return new Squad(clubId, players);
        }

        private static int FirstOutfieldAgent(MatchEngine engine)
        {
            for (int i = 0; i < MatchEngineConstants.SQUAD_SIZE; i++)
            {
                if (!engine.AgentIsGoalkeeper(i))
                {
                    return i;
                }
            }
            return -1;
        }

        private static int GoalkeeperForTeam(MatchEngine engine, int teamId)
        {
            int start = teamId * MatchEngineConstants.PLAYERS_PER_TEAM;
            int end = start + MatchEngineConstants.PLAYERS_PER_TEAM;
            for (int i = start; i < end; i++)
            {
                if (engine.AgentIsGoalkeeper(i))
                {
                    return i;
                }
            }
            return -1;
        }

        // ── W3 shared AGENT_BALL feed ───────────────────────────────────────────────

        [Test]
        public void W3_Fanout_ForwardsOnlyAgentBall_ExactlyOnce_InFixedConsumerOrder()
        {
            var order = new List<string>();
            var heading = new OrderedCollisionProbe("heading", order);
            var crossClaim = new OrderedCollisionProbe("cross", order);
            var fanout = new MatchEngine.AgentBallFanout(heading, crossClaim);

            var agentAgent = new CollisionEvent
            {
                Type = CollisionType.AGENT_AGENT,
                Entity1ID = 2,
                Entity2ID = 3
            };
            fanout.OnCollisionEvent(in agentAgent);

            var agentBall = new CollisionEvent
            {
                Type = CollisionType.AGENT_BALL,
                Entity1ID = SpatialHashConstants.BALL_ENTITY_ID,
                Entity2ID = 7
            };
            fanout.OnCollisionEvent(in agentBall);

            Assert.AreEqual(1, heading.Count);
            Assert.AreEqual(1, crossClaim.Count);
            CollectionAssert.AreEqual(
                new[] { "heading:7", "cross:7" },
                order,
                "W3 generic fan-out must deliver one AGENT_BALL candidate to each consumer exactly once "
                + "and preserve the fixed Heading-before-cross-claim consumer order.");
        }

        [Test]
        public void W3_CrossClaimCandidateCollector_ResetsEachFrame_AndFailsClosedOnOverflow()
        {
            var collector = new MatchEngine.CrossClaimCandidateCollector(capacity: 2);
            var evt = new CollisionEvent
            {
                Type = CollisionType.AGENT_BALL,
                Entity1ID = SpatialHashConstants.BALL_ENTITY_ID,
                Entity2ID = 1
            };

            collector.OnCollisionEvent(in evt);
            evt.Entity2ID = 2;
            collector.OnCollisionEvent(in evt);
            Assert.AreEqual(2, collector.Count);
            Assert.AreEqual(1, collector.EventAt(0).Entity2ID);
            Assert.AreEqual(2, collector.EventAt(1).Entity2ID);

            evt.Entity2ID = 3;
            Assert.Throws<System.InvalidOperationException>(() => collector.OnCollisionEvent(in evt),
                "W3 candidate overflow must fail closed rather than silently truncate.");

            collector.BeginFrame();
            Assert.AreEqual(0, collector.Count,
                "Cross-claim candidates are frame-local and must not survive into the next Physics pass.");
        }

        [Test]
        public void W3_PhysicsPrefeed_ReachesBothConsumers_WithoutReplacingResolveCollision()
        {
            var engine = new MatchEngine(MatchSeed);
            engine.EnableGkHeading();

            int target = FirstOutfieldAgent(engine);
            Assert.GreaterOrEqual(target, 0);
            var ballXY = new Vector2(52f, 34f);

            for (int i = 0; i < MatchEngineConstants.SQUAD_SIZE; i++)
            {
                Vector2 p = i == target
                    ? ballXY
                    : new Vector2(5f + (i % 10) * 9f, 8f + (i / 10) * 20f);
                if (i != target && Vector2.Distance(p, ballXY) < 2f)
                {
                    p.y = 60f;
                }

                engine.TestOnly_SetAgent(i, AgentState.CreateAtPosition(p, Vector2.right));
                engine.TestOnly_SetCommand(i, MovementCommand.Stop(p));
            }

            Vector3 stagedBallPosition = new Vector3(ballXY.x, ballXY.y, 0.6f);
            Vector3 stagedBallVelocity = new Vector3(0.25f, -0.5f, 0.75f);
            engine.TestOnly_ForceBallLoose(stagedBallPosition, stagedBallVelocity);
            Vector2 agentBefore = engine.AgentView(target).Position;
            BallState ballBefore = engine.BallView;

            engine.TestOnly_PublishAgentBallContactsOnly();

            Assert.AreEqual(1, engine.TestOnly_CrossClaimCandidateCount,
                "The read-only Physics prefeed should identify only the staged target.");
            Assert.AreEqual(1, engine.TestOnly_HeadingCollisionCandidateCount,
                "The same candidate must reach Heading in the same Physics frame.");
            Assert.AreEqual(agentBefore, engine.AgentView(target).Position,
                "Read-only publication must not displace the staged target.");
            Assert.AreEqual(ballBefore.Position, engine.BallView.Position,
                "Read-only publication must not move the ball.");
            Assert.AreEqual(ballBefore.Velocity, engine.BallView.Velocity,
                "Read-only publication must not apply a collision impulse; full response remains Resolve-owned.");
        }

        [TestCase(0)]
        [TestCase(1)]
        public void W3_ClaimProducer_CommitsSerializedIntent_AndExposesOwnedReachEnvelope(int teamId)
        {
            var engine = new MatchEngine(MatchSeed);
            engine.EnableGkHeading();

            int keeper = GoalkeeperForTeam(engine, teamId);
            Assert.GreaterOrEqual(keeper, 0);

            Vector2 gkXY = engine.AgentView(keeper).Position;
            Vector3 ball = new Vector3(
                gkXY.x,
                gkXY.y + 0.5f,
                MatchEngineConstants.GkRushMaxBallHeightM + 0.1f);

            engine.TestOnly_ForceBallLoose(ball, Vector3.zero);
            engine.TestOnly_DriveGkHeadingTactical();

            var state = engine.TestOnly_GoalkeeperState;
            Assert.IsTrue(state.ClaimIntentActive[teamId],
                "The W3 high-ball producer must arm #11's own serialized claim latch for either team.");
            Assert.AreEqual(ball.x, state.ClaimIntents[teamId].TargetContactPoint.x, 1e-6f);
            Assert.AreEqual(ball.y, state.ClaimIntents[teamId].TargetContactPoint.y, 1e-6f);
            Assert.AreEqual(ball.z, state.ClaimIntents[teamId].TargetContactPoint.z, 1e-6f);
            Assert.AreEqual(state.Attrs[teamId].HandlingNorm, state.ClaimIntents[teamId].ClutchFirmness, 1e-6f,
                "Claim handling input should reuse the keeper's normalized Handling, not add a W3 tuning dial.");
            Assert.AreEqual(1f, state.ClaimIntents[teamId].ReachDirectionLateral, 0f,
                "The +Y reach side must lock at commit; it must not be recomputed from the keeper's later live position.");

            Assert.IsTrue(engine.TestOnly_TryGetGoalkeeperHandReachEnvelope(
                    teamId, out Vector3 reachCenter, out float reachRadius),
                "An active production ClaimIntent must expose #11's live hand/reach envelope.");
            Assert.Greater(reachRadius, 0f);
            Assert.AreEqual(
                TacticalDirector.GoalkeeperMechanics.GoalkeeperDiveKinematics.ComputeReachRadius(
                    state.Attrs[teamId]),
                reachRadius, 1e-6f,
                "W3 must consume #11's existing reach-radius formula rather than inventing hand geometry.");
            Assert.AreNotEqual(ball, reachCenter,
                "The tactical target must not be returned verbatim as a synthetic hand collider.");
        }

        [TestCase(0)]
        [TestCase(1)]
        public void W3_ActiveClaim_SurvivesTriggerLapse_WhileBallDescendsIntoHandHeight(int teamId)
        {
            var engine = new MatchEngine(MatchSeed);
            engine.EnableGkHeading();

            int keeper = GoalkeeperForTeam(engine, teamId);
            Assert.GreaterOrEqual(keeper, 0);
            Vector2 gkXY = engine.AgentView(keeper).Position;

            // Arm above the W1 rush ceiling, then re-run the 10 Hz producer after the same loose ball
            // has dropped into a physically reachable cross height. ERR-011-012 requires the original
            // claim episode to remain active instead of being cancelled by a re-evaluated height gate.
            engine.TestOnly_ForceBallLoose(
                new Vector3(gkXY.x, gkXY.y + 0.5f, MatchEngineConstants.GkRushMaxBallHeightM + 0.1f),
                Vector3.zero);
            engine.TestOnly_DriveGkHeadingTactical();
            ClaimIntent committed = engine.TestOnly_GoalkeeperState.ClaimIntents[teamId];
            Assert.IsTrue(engine.TestOnly_GoalkeeperState.ClaimIntentActive[teamId]);

            engine.TestOnly_ForceBallLoose(new Vector3(gkXY.x, gkXY.y + 0.5f, 1.8f), Vector3.zero);
            engine.TestOnly_DriveGkHeadingTactical();

            var state = engine.TestOnly_GoalkeeperState;
            Assert.IsTrue(state.ClaimIntentActive[teamId],
                "A descending loose cross must keep the bounded claim episode alive for either team.");
            Assert.AreEqual(committed.TargetContactPoint, state.ClaimIntents[teamId].TargetContactPoint,
                "The claim target stays locked for the episode; a later tactical stride must not retarget it.");
            Assert.AreEqual(committed.ReachDirectionLateral, state.ClaimIntents[teamId].ReachDirectionLateral, 0f,
                "The reach side stays locked for the episode.");
        }

        [TestCase(0)]
        [TestCase(1)]
        public void W3_PossessionHardCancelsClaim_BeforeNextTacticalPass(int teamId)
        {
            var engine = new MatchEngine(MatchSeed);
            engine.EnableGkHeading();

            int keeper = GoalkeeperForTeam(engine, teamId);
            int possessor = teamId * MatchEngineConstants.PLAYERS_PER_TEAM + 1;
            Assert.GreaterOrEqual(keeper, 0);
            Assert.IsFalse(engine.AgentIsGoalkeeper(possessor));

            Vector2 gkXY = engine.AgentView(keeper).Position;
            engine.TestOnly_ForceBallLoose(
                new Vector3(gkXY.x, gkXY.y + 0.5f, MatchEngineConstants.GkRushMaxBallHeightM + 0.1f),
                Vector3.zero);
            engine.TestOnly_DriveGkHeadingTactical();
            Assert.IsTrue(engine.TestOnly_GoalkeeperState.ClaimIntentActive[teamId]);
            Assert.IsTrue(engine.TestOnly_TryGetGoalkeeperHandReachEnvelope(
                teamId, out Vector3 reachCenter, out float reachRadius));
            Assert.Greater(reachRadius, 0f);

            engine.TestOnly_SetPossession(possessor);
            Assert.IsFalse(engine.TestOnly_GoalkeeperState.ClaimIntentActive[teamId]);

            engine.TestOnly_ForceBallLoose(reachCenter, new Vector3(0f, 0f, -1f));
            EventBus.BeginTick((uint)engine.TestOnly_CurrentPhysicsFrame);
            EventBus.BeginPhase(PhaseId.Physics);
            engine.TestOnly_DriveGkHeadingPhysics();

            Assert.AreEqual(0, engine.TestOnly_W3LastParticipantCount,
                "A claim cancelled by possession must not revive before the next 10 Hz producer pass.");
            Assert.IsFalse(engine.TestOnly_GoalkeeperState.ClaimIntentActive[teamId]);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void W3_ComposedCross_ProducesRealHandContact_ForEitherTeam(int teamId)
        {
            var engine = new MatchEngine(MatchSeed);
            engine.EnableGkHeading();

            int keeper = GoalkeeperForTeam(engine, teamId);
            Assert.GreaterOrEqual(keeper, 0);
            Vector2 gkXY = engine.AgentView(keeper).Position;

            // First create the production ClaimIntent episode from a high loose cross.
            engine.TestOnly_ForceBallLoose(
                new Vector3(gkXY.x, gkXY.y + 0.5f, MatchEngineConstants.GkRushMaxBallHeightM + 0.1f),
                Vector3.zero);
            engine.TestOnly_DriveGkHeadingTactical();
            Assert.IsTrue(engine.TestOnly_GoalkeeperState.ClaimIntentActive[teamId]);

            // Then place the same loose cross at #11's actual live reach centre and run the production
            // 60 Hz composition boundary. The arbiter must classify Hand from geometry, not from intent
            // or the coarse Collision #3 feed.
            Assert.IsTrue(engine.TestOnly_TryGetGoalkeeperHandReachEnvelope(
                teamId, out Vector3 reachCenter, out float reachRadius));
            Assert.Greater(reachRadius, 0f);
            engine.TestOnly_ForceBallLoose(reachCenter, new Vector3(0f, 0f, -1f));

            EventBus.BeginTick(0);
            EventBus.BeginPhase(PhaseId.Physics);
            engine.TestOnly_DriveGkHeadingPhysics();

            var state = engine.TestOnly_GoalkeeperState;
            Assert.AreEqual(1, engine.TestOnly_W3LastParticipantCount,
                "An uncontested real Hand contact is still a one-participant W3 resolution.");
            Assert.AreEqual(keeper, engine.TestOnly_W3LastWinnerAgentId);
            Assert.AreEqual(BodyPartEnum.Hand, engine.TestOnly_W3LastWinnerBodyPart);
            Assert.IsFalse(state.ClaimIntentActive[teamId],
                "The Hand terminal route must consume the bounded ClaimIntent episode.");
            Assert.GreaterOrEqual(state.ContactStates[teamId].ActualContactFrame, 0,
                "The composed route must record a real #11 contact frame.");
            Assert.That(
                state.States[teamId],
                Is.EqualTo(GoalkeeperState.HandsOnBall).Or.EqualTo(GoalkeeperState.Recovering),
                "A real Hand contact must terminate through #11 handling, not leave the keeper in Set/Anticipate.");
        }

        [TestCase(0)]
        [TestCase(1)]
        public void W3_ComposedContest_HeadWinnerRoutesHeading_AndGoalkeeperDoesNotClaim(int teamId)
        {
            var engine = new MatchEngine(MatchSeed);
            if (teamId == 0)
            {
                engine.ConfigureSquads(SquadWithHeadBeatsHandProfiles(21), DefaultSquad(22));
            }
            else
            {
                engine.ConfigureSquads(DefaultSquad(21), SquadWithHeadBeatsHandProfiles(22));
            }

            engine.DisableGkHeading();
            engine.TestOnly_SetPhysicsFrame(36);
            engine.EnableGkHeading();

            int keeper = GoalkeeperForTeam(engine, teamId);
            int header = teamId * MatchEngineConstants.PLAYERS_PER_TEAM + 1;
            Assert.GreaterOrEqual(keeper, 0);
            Assert.IsFalse(engine.AgentIsGoalkeeper(header),
                "The W3 Head participant must be an outfielder; no outfielder may route through ToGoalkeeper.");

            bool sawWinningHeader = false;
            HeaderExecutedEvent winningHeader = default;
            EventBus.Subscribe<HeaderExecutedEvent>(
                (in HeaderExecutedEvent evt) =>
                {
                    if (evt.AgentId == header)
                    {
                        sawWinningHeader = true;
                        winningHeader = evt;
                    }
                });

            Vector2 shared = teamId == 0 ? new Vector2(2f, 34f) : new Vector2(103f, 34f);
            Vector2 facing = teamId == 0 ? Vector2.right : Vector2.left;

            AgentState keeperState = AgentState.CreateAtPosition(shared, facing);
            AgentState headerState = AgentState.CreateAtPosition(shared, facing);
            headerState.CurrentState = AgentMovementState.JOGGING;
            engine.TestOnly_SetAgent(keeper, keeperState);
            engine.TestOnly_SetAgent(header, headerState);

            Vector3 headCenter = engine.TestOnly_StageHeadingApexAtCurrentFrame(header);

            int frame = engine.TestOnly_CurrentPhysicsFrame;
            int claimHalfDuration = GoalkeeperDiveKinematics.ComputeDiveDurationFrames() / 2;
            int claimCommitTick = System.Math.Max(
                0, (frame - claimHalfDuration) / GoalkeeperConstants.FramesPerTacticalTick);
            var claim = new ClaimIntent
            {
                TargetContactPoint = headCenter,
                ClutchFirmness = 0.5f,
                ReachDirectionLateral = 0.0f,
                AttemptCommittedTick = claimCommitTick,
            };
            engine.TestOnly_CommitGoalkeeperClaimIntent(teamId, claim);

            Assert.IsTrue(engine.TestOnly_TryGetGoalkeeperHandReachEnvelope(
                teamId, out Vector3 handCenter, out float handRadius));
            Assert.LessOrEqual(
                (headCenter - handCenter).sqrMagnitude,
                handRadius * handRadius,
                "Fixture must present the same live ball to both #10 Head geometry and #11 Hand reach.");

            Vector3 incomingVelocity = new Vector3(0f, 0f, -1f);
            engine.TestOnly_ForceBallLoose(headCenter, incomingVelocity);
            EventBus.BeginTick((uint)frame);
            EventBus.BeginPhase(PhaseId.Physics);

            engine.TestOnly_DriveGkHeadingPhysics();
            EventBus.BeginPhase(PhaseId.Events);
            EventBus.DrainTick();

            HeadingTickState headingState = engine.TestOnly_HeadingState;
            GoalkeeperTickState goalkeeperState = engine.TestOnly_GoalkeeperState;

            Assert.AreEqual(2, engine.TestOnly_W3LastParticipantCount,
                "The composed fixture must resolve one Hand and one real #10 Head participant.");
            Assert.AreEqual(header, engine.TestOnly_W3LastWinnerAgentId,
                "The deliberately stronger outfielder must win the mixed Balance/Strength/Aerial score.");
            Assert.AreEqual(BodyPartEnum.Head, engine.TestOnly_W3LastWinnerBodyPart);
            Assert.IsTrue(sawWinningHeader,
                "The W3 Head winner must publish through Heading #10.");
            Assert.AreEqual(frame, winningHeader.ContestedDuelId,
                "A Head that wins a mixed W3 contest must not be mislabeled as an uncontested header.");
            Assert.IsFalse(goalkeeperState.ClaimIntentActive[teamId],
                "A goalkeeper who loses to Head must consume the claim as DisturbedInDuel.");
            Assert.AreEqual(GoalkeeperState.Recovering, goalkeeperState.States[teamId]);
            Assert.AreEqual(MatchEngineConstants.NO_POSSESSION, engine.TestOnly_PossessingAgentId,
                "A Head winner must not create goalkeeper possession / BallClaimed state.");
            Assert.AreEqual(frame, headingState.ContactStates[header].ActualContactFrame,
                "The winning route must be a real current-frame #10 contact.");
            Assert.IsFalse(headingState.IntentActive[header],
                "The winning header intent must resolve through #10 Pass 2.");
            Assert.AreNotEqual(incomingVelocity, engine.BallView.Velocity,
                "A Head winner must route through Heading #10's ApplyKick path.");
        }

        // ── flag semantics ──────────────────────────────────────────────────────────

        [Test]
        public void EnableGkHeading_SetsTheFlag()
        {
            // §5.Z.15: the default flipped OFF → ON. Goalkeeper Mechanics #11 was built, wired,
            // snapshot-safe and switched off, so every match was played without a keeper who could
            // attempt a save — a large part of a goal rate ~10x football's. Both toggles are locked
            // here so a silent revert of the default fails.
            var engine = new MatchEngine(MatchSeed);
            Assert.IsTrue(engine.TestOnly_GkHeadingEnabled, "#11/#10 are ON by default since §5.Z.15.");
            engine.DisableGkHeading();
            Assert.IsFalse(engine.TestOnly_GkHeadingEnabled);
            engine.EnableGkHeading();
            Assert.IsTrue(engine.TestOnly_GkHeadingEnabled);
        }

        // ── flag OFF: byte-identical default, commits nothing ─────────────────────────

        [Test]
        public void FlagOff_TicksDeterministically_AndCommitsNoIntent()
        {
            // The two runs are SEQUENTIAL, not interleaved. The EventBus is a process-static singleton
            // (#17 §3.2.1 KD-4/KD-8) reset per match by Boot's ResetForNewMatch, so exactly one engine may
            // be ticking at a time: interleaved ticks share one ledger and one tick/phase cursor. That was
            // invisible until §5.Z Phase H, because before it no production event was ever published (no
            // possession ever changed, and no goal was ever scored) — so an interleaved loop silently
            // worked. It now diverges on tick 1, which is a property of the shared bus, not of the engine.
            // §5.Z.15 flipped the default to ON, so a test named FlagOff must now say so explicitly —
            // otherwise it silently becomes a second flag-ON determinism test and its no-commit
            // assertions stop meaning what they claim.
            var a = new MatchEngine(MatchSeed);
            a.DisableGkHeading();
            var chainA = new byte[TickCount][];
            for (int i = 0; i < TickCount; i++)
            {
                a.RunTick();
                chainA[i] = (byte[])a.CurrentSnapshotDigest.Clone();
            }

            var b = new MatchEngine(MatchSeed);
            b.DisableGkHeading();
            for (int i = 0; i < TickCount; i++)
            {
                b.RunTick();
                CollectionAssert.AreEqual(chainA[i], b.CurrentSnapshotDigest,
                    $"A flag-off engine must stay deterministic — diverged at tick {i + 1}.");
            }
            Assert.IsFalse(a.TestOnly_LastCommittedSaveAttrs.HasValue,
                "A flag-off engine must never commit a save intent.");
            Assert.IsFalse(a.TestOnly_LastCommittedHeaderAttrs.HasValue,
                "A flag-off engine must never commit a header intent.");
        }

        // ── flag ON: the projections are a LIVE consumer ──────────────────────────────

        /// <summary>Team 0's keeper defends x = 0: a loose ball 5 m out driving at the goal at 10 m/s.</summary>
        private static readonly Vector3 SaveBallPos = new Vector3(5f, 34f, 0.11f);
        private static readonly Vector3 SaveBallVel = new Vector3(-10f, 0f, 0f);

        /// <summary>ERR-008-013: the save is now a DT-emitted action, committed inside the AI phase of a
        /// natural <see cref="MatchEngine.RunTick"/> (RunMechanicsAI sets SaveAvailable → the keeper's
        /// DecisionTree emits SAVE → HostSaveDispatch commits). Re-force the loose ball each tick (physics
        /// integrates it / first-touch could claim it otherwise) and tick until the commit lands or a bound
        /// of two AI strides elapses — guaranteeing a stride tick runs RunAiPhase. Returns true if committed.</summary>
        private static bool DriveUntilSaveCommitted(MatchEngine engine)
        {
            for (int i = 0; i < 2 * DeterministicSimConstants.AI_PHASE_STRIDE; i++)
            {
                engine.TestOnly_ForceBallLoose(SaveBallPos, SaveBallVel);
                engine.RunTick();
                if (engine.TestOnly_LastCommittedSaveAttrs.HasValue)
                {
                    return true;
                }
            }
            return false;
        }

        [Test]
        public void SaveTrigger_CommitsGoalkeeperProjection()
        {
            var engine = new MatchEngine(MatchSeed);
            engine.EnableGkHeading();

            Assert.IsTrue(DriveUntilSaveCommitted(engine),
                "The keeper's DT must emit SAVE and commit a SaveIntent seeded from ToGoalkeeper (the live consumer).");
            TacticalDirector.GoalkeeperMechanics.GoalkeeperAgentAttributes committed =
                engine.TestOnly_LastCommittedSaveAttrs.Value;
            TacticalDirector.GoalkeeperMechanics.GoalkeeperAgentAttributes expected =
                PlayerAttributeProjection.ToGoalkeeper(
                    in NeutralCanonical, teamId: 0, fatigue: 0f);
            Assert.AreEqual(expected.Reflexes, committed.Reflexes, 0f);
            Assert.AreEqual(expected.Handling, committed.Handling, 0f);
            Assert.AreEqual(expected.Kicking,  committed.Kicking,  0f);
            Assert.AreEqual(0, committed.TeamId, "Team 0's keeper committed the save.");
        }

        /// <summary>A ball parked deep in the keeper's ATTACKING half (far from the x = 0 goal team 0
        /// defends), loose and stationary — <see cref="GkHeadingIntentSource.SaveArmed"/> returns false, so
        /// <c>RunMechanicsAI</c> clears the per-episode latch. Re-forced each tick so physics / first-touch
        /// cannot re-develop an armed geometry.</summary>
        private static readonly Vector3 DisarmBallPos = new Vector3(95f, 34f, 0.11f);

        /// <summary>Ticks with the ball held in a not-save-armed geometry until the per-episode latch clears
        /// (RunMechanicsAI runs on the AI stride), bounded by two AI strides. Returns true if it cleared.</summary>
        private static bool DriveUntilLatchClears(MatchEngine engine)
        {
            for (int i = 0; i < 2 * DeterministicSimConstants.AI_PHASE_STRIDE; i++)
            {
                engine.TestOnly_ForceBallLoose(DisarmBallPos, Vector3.zero);
                engine.RunTick();
                if (!engine.TestOnly_SaveCommittedForGk(0))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>Ticks with the save-armed geometry until the team-0 per-episode latch is SET, bounded by
        /// two AI strides. The latch is set ONLY inside <c>HostSaveDispatch.CommitSave</c> after its
        /// latch-is-clear check, so a false → true transition is a genuine commit (unlike the sticky
        /// <see cref="MatchEngine.TestOnly_LastCommittedSaveAttrs"/>, which never resets between episodes).</summary>
        private static bool DriveUntilLatchSet(MatchEngine engine)
        {
            for (int i = 0; i < 2 * DeterministicSimConstants.AI_PHASE_STRIDE; i++)
            {
                engine.TestOnly_ForceBallLoose(SaveBallPos, SaveBallVel);
                engine.RunTick();
                if (engine.TestOnly_SaveCommittedForGk(0))
                {
                    return true;
                }
            }
            return false;
        }

        [Test]
        public void SaveEpisode_ReArmsAfterBallResolves_CommitsAgain()
        {
            // Regression lock for the latch-clear → re-commit path (the `if (!armed) _saveCommittedForGk[t]
            // = false;` line in RunMechanicsAI): SAVE is a CONTINUOUS DT action, so the per-episode latch is
            // the sole guard against a re-commit. A keeper must save a first shot, then — once that ball
            // resolves (no longer armed) and a second shot arrives — save AGAIN. Without the latch clear the
            // keeper would commit once and never again. The commit signal is the latch false → true edge (set
            // only inside CommitSave); TestOnly_LastCommittedSaveAttrs is sticky and cannot distinguish a
            // second commit from the first.
            var engine = new MatchEngine(MatchSeed);
            engine.EnableGkHeading();

            // Episode 1: shot arrives, keeper commits, latch set (from the boot-clear false).
            Assert.IsTrue(DriveUntilLatchSet(engine), "First shot must commit a save (latch set).");
            Assert.IsTrue(engine.TestOnly_LastCommittedSaveAttrs.HasValue,
                "The first commit must have projected and stored the GK attrs.");

            // Ball resolves (moves out of the armed geometry): RunMechanicsAI must clear the latch.
            Assert.IsTrue(DriveUntilLatchClears(engine),
                "Once the ball is no longer save-armed, RunMechanicsAI must clear the per-episode latch.");

            // Episode 2: a fresh shot arrives — the keeper must re-arm and commit a SECOND save (latch set
            // again, which can only happen through a fresh CommitSave now that the latch was cleared).
            Assert.IsTrue(DriveUntilLatchSet(engine),
                "A second shot after the latch cleared must commit again — the keeper saves more than once.");
        }

        [Test]
        public void SaveDecision_SurvivesAdversarialTactic()
        {
            // AR-4 regression lock (integration level): SAVE is the SOLE off-ball option when available,
            // so it is selected regardless of a non-identity per-agent tactic. A BallWinningMid role
            // weights INTERCEPT high (RoleWeightModifiers up to 2.0) — exactly the input that, under the
            // rejected scoring-dominance approach, would have lifted INTERCEPT to the clamp ceiling and
            // won the lower-ordinal tiebreak (a missed save). The keeper must still commit the save.
            var engine = new MatchEngine(MatchSeed);
            engine.EnableGkHeading();
            int homeKeeper = HomeGoalkeeper(engine);
            Assert.GreaterOrEqual(homeKeeper, 0);
            engine.SetPlayerTactic(homeKeeper, TacticalDirector.TacticalInstructions.PlayerTactic.Default(
                TacticalDirector.TacticalInstructions.PlayerRole.BallWinningMid));

            Assert.IsTrue(DriveUntilSaveCommitted(engine),
                "SAVE (sole off-ball option) must win regardless of tactic — no missed save under an INTERCEPT-weighted role.");
        }

        private static int HomeGoalkeeper(MatchEngine engine)
        {
            for (int i = 0; i < MatchEngineConstants.SQUAD_SIZE; i++)
            {
                if (engine.AgentIsGoalkeeper(i) && engine.AgentTeamId(i) == 0)
                {
                    return i;
                }
            }
            return -1;
        }

        [TestCase(0)]
        [TestCase(1)]
        public void HeaderTrigger_TacticalCommitSurvivesEarlyForecast(int team)
        {
            var engine = new MatchEngine(MatchSeed);
            int receiver = FirstOutfieldAgentOfTeam(engine, team);
            var executed = new List<int>();
            EventBus.Subscribe<HeaderExecutedEvent>((in HeaderExecutedEvent evt) =>
            {
                if (evt.AgentId == receiver) executed.Add((int)engine.CurrentTick);
            });

            int startFrame = DeterministicSimConstants.AI_PHASE_STRIDE;
            while (engine.CurrentTick + 1 < (ulong)startFrame)
            {
                engine.RunTick();
            }

            StageOnly(engine, (receiver, PasserSpot));
            float dir = team == 0 ? 1f : -1f;
            // Inside the tactical trigger range before integration. The descending flight
            // crosses the head volume just before the legal window opens.
            const float triggerMarginM = 0.01f;
            float launchDistanceM = MatchEngineConstants.HeaderTriggerRangeM - triggerMarginM;
            engine.TestOnly_ForceBallLoose(
                new Vector3(PasserSpot.x - launchDistanceM * dir, PasserSpot.y, 2.04f),
                new Vector3(8.2f * dir, 0f, 0f));

            var commits = new List<int>();
            var prepared = new List<int>();
            bool sawEarlyForecast = false;
            engine.TestOnly_Heading.TestOnly_ReachabilityObserver = sample =>
            {
                if (sample.AgentId != receiver) return;
                if (sample.Kind == HeadingReachabilityKind.Commit) commits.Add(sample.Frame);
                if (sample.Kind == HeadingReachabilityKind.Prepared) prepared.Add(sample.Frame);
                if (sample.Eligibility.MistimedDirection == MistimedDirection.Early) sawEarlyForecast = true;
            };
            int firstLegalFrame = HeadingJumpKinematics.ComputeApexFrame(startFrame)
                                  - HeadingMechanicsConstants.FramesEarlyTolerance;
            for (int frame = startFrame; frame <= firstLegalFrame; frame++)
            {
                // Hold only the receiver's horizontal starting position. The actual match phases
                // integrate the ball, select the receiver, and resolve and publish the contact.
                var player = AgentState.CreateAtPosition(PasserSpot, new Vector2(dir, 0f));
                engine.TestOnly_SetAgent(receiver, in player);
                engine.TestOnly_SetCommand(receiver, MovementCommand.Stop(PasserSpot));
                engine.RunTick();
            }

            CollectionAssert.AreEqual(new[] { startFrame }, commits,
                "The in-range arrival must commit once on the tactical stride.");
            Assert.IsTrue(sawEarlyForecast, "The staged flight must initially predict an early contact.");
            CollectionAssert.AreEqual(new[] { firstLegalFrame }, prepared);
            CollectionAssert.AreEqual(new[] { firstLegalFrame }, executed);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void HeaderForecast_PicksReachableReceiverOverNearerPlayer_AndExecutesAfterRestore(int team)
        {
            var engine = new MatchEngine(MatchSeed);
            int receiver = FirstOutfieldAgentOfTeam(engine, team);
            int nearer = SecondOutfieldAgentOfTeam(engine, team, receiver);
            int commitFrame = DeterministicSimConstants.AI_PHASE_STRIDE;
            const int waitFrames = 2;
            int takeoffFrame = commitFrame + waitFrames;
            int contactAge = HeadingJumpKinematics.ComputeApexFrame(0) - 3;
            int contactFrame = takeoffFrame + contactAge;

            while (engine.CurrentTick + 1 < (ulong)commitFrame)
            {
                engine.RunTick();
            }

            // Cross the receiver near the apex, above the body-collision envelope. At
            // this speed the ball crosses just one physics sample of the head sphere.
            float dir = team == 0 ? 1f : -1f;
            var launch = new Vector3(PasserSpot.x, PasserSpot.y, 2.5f);
            var velocity = new Vector3(25f * dir, 0f, 0f);
            engine.TestOnly_ForceBallLoose(launch, velocity);
            BallState forecast = engine.BallView;
            for (int frame = commitFrame; frame <= contactFrame; frame++)
            {
                BallPhysicsCore.UpdateBallPhysics(ref forecast, DeterministicSimConstants.FrameSeconds,
                    SurfaceType.GrassDry, Vector3.zero, logger: null, matchTime: 0f, out _);
            }

            Vector2 target = new Vector2(forecast.Position.x, forecast.Position.y);
            var attrs = PlayerAttributeProjection.ToHeading(in NeutralCanonical, team, fatigue: 0f);
            float contactHeight = HeadingJumpKinematics.ComputeHeadZ(0,
                HeadingJumpKinematics.ComputeJumpReach(attrs), contactAge);
            Assert.That(contactHeight, Is.GreaterThan(CollisionPhysicsConstants.AgentReachHeight));
            launch.z += contactHeight - forecast.Position.z;
            var near = new Vector2(launch.x + 0.5f * dir, launch.y + 0.9f);
            Assert.That((target - new Vector2(launch.x, launch.y)).magnitude,
                Is.GreaterThan(MatchEngineConstants.HeaderTriggerRangeM));
            Assert.That((near - new Vector2(launch.x, launch.y)).magnitude,
                Is.LessThan(MatchEngineConstants.HeaderTriggerRangeM));
            StageOnly(engine, (receiver, target), (nearer, near));
            var commits = ObserveCommits(engine);

            engine.TestOnly_ForceBallLoose(launch, velocity);
            engine.RunTick();

            CollectionAssert.AreEqual(new[] { receiver }, commits);
            HeadingTickState state = engine.TestOnly_HeadingState;
            Assert.That(state.ContactStates[receiver].JumpStartFrame, Is.EqualTo(-1));
            Assert.That(state.ContactStates[receiver].IdealContactFrame,
                Is.EqualTo(HeadingJumpKinematics.ComputeApexFrame(takeoffFrame)));

            var header = engine.CaptureDurableHeader();
            var payload = engine.CaptureDurablePayload();
            var referenceDigests = new List<byte[]>();
            var originalContacts = new List<int>();
            AdvanceScheduledHeader(engine, receiver, target, takeoffFrame, contactFrame, originalContacts,
                frame => referenceDigests.Add(engine.CurrentSnapshotDigest));

            // The EventBus is process-static. Restore and run only after the original has finished.
            MatchEngine restored = MatchEngine.RestoreFromSnapshot(header, payload, MatchSeed);
            Assert.That(restored.TestOnly_HeadingState.ContactStates[receiver].JumpStartFrame, Is.EqualTo(-1));
            var restoredContacts = new List<int>();
            AdvanceScheduledHeader(restored, receiver, target, takeoffFrame, contactFrame, restoredContacts,
                frame => CollectionAssert.AreEqual(referenceDigests[frame - commitFrame - 1],
                    restored.CurrentSnapshotDigest, "Replay digest at frame " + frame));
            CollectionAssert.AreEqual(new[] { contactFrame }, originalContacts);
            CollectionAssert.AreEqual(originalContacts, restoredContacts);
        }

        private static void AdvanceScheduledHeader(MatchEngine engine, int receiver, Vector2 target,
            int takeoffFrame, int contactFrame, List<int> contacts, System.Action<int> afterTick)
        {
            engine.TestOnly_Heading.TestOnly_ReachabilityObserver = sample =>
            {
                if (sample.AgentId == receiver && sample.Kind == HeadingReachabilityKind.Executed)
                {
                    contacts.Add(sample.Frame);
                }
            };
            while (engine.CurrentTick < (ulong)contactFrame)
            {
                // Fix the receiver horizontally. The ball, decision, jump and contact still go
                // through the engine phases. Stage the same input on the original and restored run.
                AgentState player = engine.AgentView(receiver);
                player.Position = target;
                player.Velocity = Vector2.zero;
                player.Speed = 0f;
                engine.TestOnly_SetAgent(receiver, in player);
                engine.TestOnly_SetCommand(receiver, MovementCommand.Stop(target));
                engine.RunTick();
                int frame = (int)engine.CurrentTick;
                if (frame <= takeoffFrame)
                {
                    Assert.That(engine.TestOnly_HeadingState.ContactStates[receiver].JumpStartFrame,
                        Is.EqualTo(frame == takeoffFrame ? takeoffFrame : -1));
                }
                afterTick(frame);
            }
        }

        // The six frozen #441 seeds, in their frozen order.
        private static readonly ulong[] FrozenFullMatchSeeds =
        {
            0x0F1E2D3C4B5A6978UL, 0xD1A6D05EUL, 0x1UL, 0xABCDEF12UL, 0x99887766UL, 0x5A5A5A5AUL,
        };

        [Test]
        [Timeout(6 * 20 * 60 * 1000)]
        public void sim_match_engine_header_trigger_reaches_contact_in_full_match()
        {
            // Unity Mono and the .NET shim play different matches from the same seed, so no single
            // seed is evidence on both runtimes: a header committed outside proximity range is a rare
            // event, and the pinned host found it on other seeds than the shim (#441 receipt
            // host-err010007-35f4cc93-20261207). Play the frozen seeds from kickoff to full time in
            // order and stop after the first match that prepares and executes one.
            int prepared = 0;
            int executed = 0;
            var counts = new System.Text.StringBuilder();
            foreach (ulong seed in FrozenFullMatchSeeds)
            {
                int seedPrepared;
                int seedExecuted;
                PlayFullMatchCountingOutsideRangeHeaders(seed, out seedPrepared, out seedExecuted);
                prepared += seedPrepared;
                executed += seedExecuted;
                counts.Append($" 0x{seed:X16}: {seedPrepared} prepared / {seedExecuted} executed;");
                if (seedPrepared > 0 && seedExecuted > 0)
                {
                    break;
                }
            }

            string summary = "Headers committed outside the proximity range, per full match:" + counts;
            TestContext.WriteLine(summary);
            Assert.That(prepared, Is.GreaterThan(0), summary);
            Assert.That(executed, Is.GreaterThan(0), summary);
        }

        private static void PlayFullMatchCountingOutsideRangeHeaders(ulong seed, out int prepared, out int executed)
        {
            var engine = new MatchEngine(seed);
            engine.EnableGkHeading();
            float proximityRange = MatchEngineConstants.HeaderTriggerRangeM;
            var committedOutsideRange = new bool[MatchEngineConstants.SQUAD_SIZE];
            var preparedFrame = new int[MatchEngineConstants.SQUAD_SIZE];
            int preparedCount = 0;
            int executedCount = 0;
            engine.TestOnly_Heading.TestOnly_ReachabilityObserver = sample =>
            {
                if (sample.Kind == HeadingReachabilityKind.Commit)
                {
                    Vector2 player = engine.AgentView(sample.AgentId).Position;
                    float dx = player.x - sample.Ball.Position.x;
                    float dy = player.y - sample.Ball.Position.y;
                    committedOutsideRange[sample.AgentId] = dx * dx + dy * dy > proximityRange * proximityRange;
                }
                if (sample.Kind == HeadingReachabilityKind.Prepared && committedOutsideRange[sample.AgentId])
                {
                    preparedCount++;
                    preparedFrame[sample.AgentId] = sample.Frame;
                }
            };
            // The constructor reset the bus for this match, so this handler sees only this engine.
            EventBus.Subscribe<HeaderExecutedEvent>((in HeaderExecutedEvent evt) =>
            {
                if (preparedFrame[evt.AgentId] == (int)evt.tick)
                {
                    executedCount++;
                }
            });

            for (long tick = 0; tick < MatchEngineConstants.MATCH_TICKS_TOTAL; tick++)
            {
                engine.RunTick();
            }

            Assert.That(engine.MatchEnded, Is.True, $"Seed 0x{seed:X16} must reach full time.");
            prepared = preparedCount;
            executed = executedCount;
        }

        [Test]
        public void HeaderTrigger_CommitsHeadingProjection()
        {
            var engine = new MatchEngine(MatchSeed);
            engine.EnableGkHeading();

            int agent = FirstOutfieldAgent(engine);
            Assert.GreaterOrEqual(agent, 0);
            Vector2 pos = engine.AgentView(agent).Position;
            int team = engine.AgentTeamId(agent);

            // Loose airborne ball at the agent's feet-plus-head: within head range, above control height.
            engine.TestOnly_ForceBallLoose(new Vector3(pos.x, pos.y, 1.0f), Vector3.zero);
            engine.TestOnly_DriveGkHeadingTactical();

            Assert.IsTrue(engine.TestOnly_LastCommittedHeaderAttrs.HasValue,
                "The header trigger must commit a HeaderIntent seeded from ToHeading (the live consumer).");
            TacticalDirector.HeadingMechanics.HeadingAgentAttributes committed =
                engine.TestOnly_LastCommittedHeaderAttrs.Value;
            TacticalDirector.HeadingMechanics.HeadingAgentAttributes expected =
                PlayerAttributeProjection.ToHeading(in NeutralCanonical, team, fatigue: 0f);
            Assert.AreEqual(expected.Heading,  committed.Heading);
            Assert.AreEqual(expected.Strength, committed.Strength);
            Assert.AreEqual(expected.Balance,  committed.Balance);
            Assert.AreEqual(team, committed.TeamId, "The committed header carries the heading agent's team.");
        }

        // ── ERR-010-005: §4.2 approach condition (the ball must not be moving away) ────────
        //
        // #441 §6.7: 1,600 of 1,702 pass-attributed header commits were by the passer, a median nine
        // frames after the kick, because the trigger ignored §4.2's "moving toward them". These run the
        // real tactical drive (TryCommitHeaderIntents) and observe Heading #10's own Commit sample, for a
        // home and an away passer, each with its attack direction mirrored.

        private static readonly Vector2 PasserSpot = new Vector2(52.5f, 34f);

        private static int FirstOutfieldAgentOfTeam(MatchEngine engine, int team)
        {
            for (int i = 0; i < MatchEngineConstants.SQUAD_SIZE; i++)
            {
                if (!engine.AgentIsGoalkeeper(i) && engine.AgentTeamId(i) == team)
                {
                    return i;
                }
            }
            return -1;
        }

        private static int SecondOutfieldAgentOfTeam(MatchEngine engine, int team, int first)
        {
            for (int i = 0; i < MatchEngineConstants.SQUAD_SIZE; i++)
            {
                if (i != first && !engine.AgentIsGoalkeeper(i) && engine.AgentTeamId(i) == team)
                {
                    return i;
                }
            }
            return -1;
        }

        /// <summary>Stages a loose airborne ball and the listed agents, parks everyone else 20+ m away,
        /// runs one real tactical drive and returns the agents Heading #10 recorded a Commit for.</summary>
        private static List<int> CommitsAfterStagedFlight(
            MatchEngine engine, Vector3 ballPosition, Vector3 ballVelocity, params (int agent, Vector2 at)[] staged)
        {
            for (int i = 0; i < MatchEngineConstants.SQUAD_SIZE; i++)
            {
                var far = AgentState.CreateAtPosition(new Vector2(10f + i, 5f), Vector2.right);
                engine.TestOnly_SetAgent(i, in far);
            }
            foreach ((int agent, Vector2 at) in staged)
            {
                var placed = AgentState.CreateAtPosition(at, Vector2.right);
                engine.TestOnly_SetAgent(agent, in placed);
            }

            var commits = new List<int>();
            engine.TestOnly_Heading.TestOnly_ReachabilityObserver = sample =>
            {
                if (sample.Kind == HeadingReachabilityKind.Commit)
                {
                    commits.Add(sample.AgentId);
                }
            };
            engine.TestOnly_ForceBallLoose(ballPosition, ballVelocity);
            engine.TestOnly_DriveGkHeadingTactical();
            engine.TestOnly_Heading.TestOnly_ReachabilityObserver = null;
            return commits;
        }

        [TestCase(0)]
        [TestCase(1)]
        public void HeaderTrigger_BallMovingAwayFromPasser_DoesNotCommitPasser(int team)
        {
            var engine = new MatchEngine(MatchSeed);
            engine.EnableGkHeading();
            int passer = FirstOutfieldAgentOfTeam(engine, team);
            Assert.GreaterOrEqual(passer, 0);

            // Nine frames after a pass struck in the passer's attack direction (+x home, −x away): the
            // ball is 0.4 m ahead at 0.8 m, travelling away at 15 m/s and still rising. Pre-fix this
            // committed the passer, the #441 §6.7 pattern.
            float dir = team == 0 ? 1f : -1f;
            var ball = new Vector3(PasserSpot.x + 0.4f * dir, PasserSpot.y, 0.8f);
            var velocity = new Vector3(15f * dir, 0f, 3f);

            List<int> commits = CommitsAfterStagedFlight(engine, ball, velocity, (passer, PasserSpot));

            CollectionAssert.DoesNotContain(commits, passer,
                "A ball travelling away from the passer must not commit the passer to a header (ERR-010-005).");
            Assert.AreEqual(0, commits.Count, "No other agent is within head range, so nothing commits.");
        }

        [TestCase(0)]
        [TestCase(1)]
        public void HeaderTrigger_BallApproachingAgent_StillCommits(int team)
        {
            // Control for the test above: the same geometry with the flight reversed is a ball arriving
            // at the agent, which §4.2 must still commit. Guards against a fix that disables the trigger.
            var engine = new MatchEngine(MatchSeed);
            engine.EnableGkHeading();
            int agent = FirstOutfieldAgentOfTeam(engine, team);
            Assert.GreaterOrEqual(agent, 0);

            float dir = team == 0 ? 1f : -1f;
            var ball = new Vector3(PasserSpot.x + 0.4f * dir, PasserSpot.y, 0.8f);
            var velocity = new Vector3(-15f * dir, 0f, 3f);

            List<int> commits = CommitsAfterStagedFlight(engine, ball, velocity, (agent, PasserSpot));

            CollectionAssert.AreEqual(new[] { agent }, commits,
                "A ball arriving at the only agent in head range must commit that agent.");
        }

        [TestCase(0)]
        [TestCase(1)]
        public void HeaderTrigger_PasserNearer_ApproachedTeammateCommits(int team)
        {
            // The passer is nearer the ball (0.5 m) than the teammate it is travelling toward (1.0 m).
            // Pre-fix the nearest-only rule chose the passer; the approached teammate is the candidate.
            var engine = new MatchEngine(MatchSeed);
            engine.EnableGkHeading();
            int passer = FirstOutfieldAgentOfTeam(engine, team);
            int receiver = SecondOutfieldAgentOfTeam(engine, team, passer);
            Assert.GreaterOrEqual(passer, 0);
            Assert.GreaterOrEqual(receiver, 0);

            float dir = team == 0 ? 1f : -1f;
            var ball = new Vector3(PasserSpot.x + 0.5f * dir, PasserSpot.y, 1.0f);
            var velocity = new Vector3(10f * dir, 0f, 0f);
            var receiverSpot = new Vector2(PasserSpot.x + 1.5f * dir, PasserSpot.y);

            List<int> commits = CommitsAfterStagedFlight(
                engine, ball, velocity, (passer, PasserSpot), (receiver, receiverSpot));

            CollectionAssert.AreEqual(new[] { receiver }, commits,
                "The approached teammate, not the nearer passer, must receive the header commit.");
        }

        // ── KD-7 latch under the ERR-010-005 approach condition (PR #559 review P2) ──────────
        //
        // Direction selects the candidate; it must not end the episode. KD-7 clears an agent's latch only
        // when the ball is possessed, stops being airborne, or leaves that agent's head range. Each case
        // drives the real tactical trigger several times with the ball restaged between drives.

        private static List<int> ObserveCommits(MatchEngine engine)
        {
            var commits = new List<int>();
            engine.TestOnly_Heading.TestOnly_ReachabilityObserver = sample =>
            {
                if (sample.Kind == HeadingReachabilityKind.Commit)
                {
                    commits.Add(sample.AgentId);
                }
            };
            return commits;
        }

        private static void StageOnly(MatchEngine engine, params (int agent, Vector2 at)[] staged)
        {
            for (int i = 0; i < MatchEngineConstants.SQUAD_SIZE; i++)
            {
                var far = AgentState.CreateAtPosition(new Vector2(10f + i, 5f), Vector2.right);
                engine.TestOnly_SetAgent(i, in far);
            }
            foreach ((int agent, Vector2 at) in staged)
            {
                var placed = AgentState.CreateAtPosition(at, Vector2.right);
                engine.TestOnly_SetAgent(agent, in placed);
            }
        }

        private static void DriveWithBall(MatchEngine engine, Vector3 position, Vector3 velocity)
        {
            engine.TestOnly_ForceBallLoose(position, velocity);
            engine.TestOnly_DriveGkHeadingTactical();
        }

        [TestCase(0)]
        [TestCase(1)]
        public void HeaderTrigger_BallReversesInRange_SameAgentCommitsOnce(int team)
        {
            var engine = new MatchEngine(MatchSeed);
            engine.EnableGkHeading();
            int agent = FirstOutfieldAgentOfTeam(engine, team);
            StageOnly(engine, (agent, PasserSpot));
            List<int> commits = ObserveCommits(engine);

            float dir = team == 0 ? 1f : -1f;
            var ball = new Vector3(PasserSpot.x + 0.4f * dir, PasserSpot.y, 1.0f);
            DriveWithBall(engine, ball, new Vector3(-8f * dir, 0f, 0f));   // approaching: commits
            DriveWithBall(engine, ball, new Vector3(8f * dir, 0f, 0f));    // moving away, still in range
            DriveWithBall(engine, ball, new Vector3(-8f * dir, 0f, 0f));   // approaching again, same episode

            CollectionAssert.AreEqual(new[] { agent }, commits,
                "KD-7: one commit per agent per airborne episode; a direction change in range is not a new episode.");
        }

        [TestCase(0)]
        [TestCase(1)]
        public void HeaderTrigger_BallReturnsInNewEpisode_WaitsForLiveAttemptToEnd(int team)
        {
            // Guard for the latch fix: leaving head range does end the episode.
            var engine = new MatchEngine(MatchSeed);
            engine.EnableGkHeading();
            int agent = FirstOutfieldAgentOfTeam(engine, team);
            StageOnly(engine, (agent, PasserSpot));
            List<int> commits = ObserveCommits(engine);

            float dir = team == 0 ? 1f : -1f;
            var near = new Vector3(PasserSpot.x + 0.4f * dir, PasserSpot.y, 1.0f);
            var far = new Vector3(PasserSpot.x + 5f * dir, PasserSpot.y, 1.0f);
            var toward = new Vector3(-8f * dir, 0f, 0f);
            int jumpStart = DeterministicSimConstants.AI_PHASE_STRIDE;
            engine.TestOnly_SetPhysicsFrame(jumpStart);
            DriveWithBall(engine, near, toward);
            engine.TestOnly_DriveGkHeadingPhysics();
            Assert.That(engine.TestOnly_HeadingState.ContactStates[agent].JumpStartFrame, Is.EqualTo(jumpStart));

            engine.TestOnly_SetPhysicsFrame(jumpStart + DeterministicSimConstants.AI_PHASE_STRIDE);
            DriveWithBall(engine, far, toward);
            DriveWithBall(engine, near, toward);
            CollectionAssert.AreEqual(new[] { agent }, commits,
                "Returning during a live jump must preserve the original attempt.");
            Assert.That(engine.TestOnly_HeadingState.ContactStates[agent].JumpStartFrame, Is.EqualTo(jumpStart));

            engine.TestOnly_Heading.CancelIntent(agent);
            DriveWithBall(engine, near, toward);
            CollectionAssert.AreEqual(new[] { agent, agent }, commits,
                "A new episode can commit once the previous attempt has ended.");
        }

        [TestCase(0)]
        [TestCase(1)]
        public void HeaderForecast_LatchSurvivesAnApproachingFlightOutsideRange(int team)
        {
            var engine = new MatchEngine(MatchSeed);
            int agent = FirstOutfieldAgentOfTeam(engine, team);
            StageOnly(engine, (agent, PasserSpot));
            var commits = ObserveCommits(engine);

            float dir = team == 0 ? 1f : -1f;
            float range = MatchEngineConstants.HeaderTriggerRangeM;
            var nearby = new Vector3(PasserSpot.x - 0.5f * range * dir, PasserSpot.y, 1f);
            var outside = new Vector3(PasserSpot.x - 2f * range * dir, PasserSpot.y, 1f);
            var approaching = new Vector3(10f * dir, 0f, 0f);
            DriveWithBall(engine, nearby, approaching);
            engine.TestOnly_Heading.CancelIntent(agent);

            DriveWithBall(engine, outside, approaching);
            DriveWithBall(engine, nearby, approaching);
            CollectionAssert.AreEqual(new[] { agent }, commits,
                "The forecast keeps the episode latched while an outside ball is approaching.");

            DriveWithBall(engine, outside, -approaching);
            DriveWithBall(engine, nearby, approaching);
            CollectionAssert.AreEqual(new[] { agent, agent }, commits,
                "An outside flight that stays outside range ends the episode.");
        }

        [TestCase(0)]
        [TestCase(1)]
        public void HeaderTrigger_NearerAgentInterrupts_FirstAgentKeepsLatch(int team)
        {
            // A commits; B becomes the nearer approached candidate and commits; A is nearest again while the
            // ball never left A's range. KD-7 forbids A's second commit (the base loop cleared it whenever A
            // was not the nearest candidate).
            var engine = new MatchEngine(MatchSeed);
            engine.EnableGkHeading();
            int a = FirstOutfieldAgentOfTeam(engine, team);
            int b = SecondOutfieldAgentOfTeam(engine, team, a);
            float dir = team == 0 ? 1f : -1f;
            var spotB = new Vector2(PasserSpot.x + 1.2f * dir, PasserSpot.y);
            StageOnly(engine, (a, PasserSpot), (b, spotB));
            List<int> commits = ObserveCommits(engine);

            var nearA = new Vector3(PasserSpot.x + 0.3f * dir, PasserSpot.y, 1.0f);   // A 0.3 m, B 0.9 m
            var nearB = new Vector3(PasserSpot.x + 0.9f * dir, PasserSpot.y, 1.0f);   // A 0.9 m, B 0.3 m
            DriveWithBall(engine, nearA, new Vector3(-6f * dir, 0f, 0f));            // toward A (and away from B)
            DriveWithBall(engine, nearB, new Vector3(6f * dir, 0f, 0f));             // toward B, away from A
            DriveWithBall(engine, nearA, new Vector3(-6f * dir, 0f, 0f));            // toward A again

            CollectionAssert.AreEqual(new[] { a, b }, commits,
                "Each agent commits once in the episode; A's latch survives B's interruption while in range.");
        }

        [Test]
        public void DistinctSquad_SaveCommitsRosterGoalkeeperAttrs()
        {
            var engine = new MatchEngine(MatchSeed);
            engine.ConfigureSquads(SquadWithDistinctGoalkeeper(7), DefaultSquad(8));   // home GK Pace = 19
            engine.EnableGkHeading();

            Assert.IsTrue(DriveUntilSaveCommitted(engine));
            TacticalDirector.GoalkeeperMechanics.GoalkeeperAgentAttributes committed =
                engine.TestOnly_LastCommittedSaveAttrs.Value;
            Assert.AreEqual(19f, committed.Pace, 0f,
                "The roster GK's real Pace (19) must flow through ToGoalkeeper into the committed intent.");
            Assert.AreEqual(10f, committed.Reflexes, 0f,
                "Fields the roster left at neutral stay neutral (no accidental cross-field swap).");
        }

        // ── flag ON: forward determinism ──────────────────────────────────────────────

        [Test]
        public void FlagOn_TwoRuns_AreForwardDeterministic()
        {
            List<byte[]> a = RunFlagOnChain();
            List<byte[]> b = RunFlagOnChain();
            for (int i = 0; i < TickCount; i++)
            {
                CollectionAssert.AreEqual(a[i], b[i],
                    $"A flag-on engine must be forward-deterministic — diverged at tick {i + 1}.");
            }
        }

        private static List<byte[]> RunFlagOnChain()
        {
            var engine = new MatchEngine(MatchSeed);
            engine.EnableGkHeading();
            var chain = new List<byte[]>(TickCount);
            for (int i = 0; i < TickCount; i++)
            {
                engine.RunTick();
                chain.Add(engine.CurrentSnapshotDigest);
            }
            return chain;
        }

        // ── flag ON: durable snapshot is now supported (Phase 2 — the guard is removed) ─

        [Test]
        public void FlagOn_DurableCapture_Succeeds()
        {
            // Phase 2 (v18): the GK/Heading cross-tick state is serialized, so a flag-on engine is
            // snapshot-safe — the durable-capture seams no longer fail loud (the KD-11 Phase-1 guard is gone).
            var engine = new MatchEngine(MatchSeed);
            engine.EnableGkHeading();
            engine.RunTick();
            Assert.DoesNotThrow(() => engine.CaptureDurableHeader(),
                "A flag-on engine must support the durable header capture at Phase 2.");
            Assert.DoesNotThrow(() => engine.CaptureDurablePayload(),
                "A flag-on engine must support the durable payload capture at Phase 2.");
        }

        [Test]
        public void FlagOff_DurableCapture_Succeeds()
        {
            var engine = new MatchEngine(MatchSeed);
            engine.DisableGkHeading();   // §5.Z.15 — default is now ON; this test is about the OFF path.
            engine.RunTick();
            Assert.DoesNotThrow(() => engine.CaptureDurableHeader(),
                "A flag-off engine must still support the durable capture path.");
            Assert.DoesNotThrow(() => engine.CaptureDurablePayload());
        }

        // ── §5.Z.15 six-second rule (Laws of the Game, Law 12) ────────────────────────

        [Test]
        public void GoalkeeperHoldingTheBall_IsForcedToReleaseAtSixSeconds()
        {
            // The regression this locks is a MATCH STALL, not a rules detail. Making the keeper a live,
            // mobile agent let it win possession, and nothing could make it give the ball up — measured,
            // a keeper held the ball for 33.5% of one second half.
            var engine = new MatchEngine(MatchSeed);
            int keeper = FirstGoalkeeperAgent(engine);
            Assert.GreaterOrEqual(keeper, 0, "fixture needs a goalkeeper");

            // Possession is re-asserted at the TOP of every tick so ordinary play cannot take the ball
            // away and leave the test measuring nothing — the release must come from the rule. The
            // observation is made after RunTick and before the next re-assert, so the tick on which the
            // rule fires is visible. Two things are locked, and the first is what makes it non-vacuous:
            // the release must actually happen, and it must NOT happen before six seconds.
            // The rule is a STALL BACKSTOP, and measured, healthy play never reaches it: a keeper
            // distributes after ~54 ticks, well inside Law 12's 360. So this locks BOTH halves.
            //
            // (1) The release branch, driven directly through its own seam — otherwise the branch that
            //     exists solely to break the stall would itself be untested.
            engine.RunTick();
            engine.TestOnly_SetPossession(keeper);

            for (int i = 0; i < MatchEngineConstants.GkMaxHoldTicks - 1; i++)
            {
                engine.TestOnly_RunGoalkeeperReleaseRule();
            }
            Assert.AreEqual(keeper, engine.TestOnly_PossessingAgentId,
                "the keeper must still hold the ball before Law 12's six seconds elapse.");
            Assert.AreEqual(0, engine.TestOnly_GkReleaseCooldownRemaining);

            engine.TestOnly_RunGoalkeeperReleaseRule();
            Assert.AreNotEqual(keeper, engine.TestOnly_PossessingAgentId,
                "the keeper must be forced to release the ball at six seconds (Law 12).");
            Assert.Greater(engine.TestOnly_GkReleaseCooldownRemaining, 0,
                "the re-collect cooldown must arm on release, or the keeper picks the ball straight back up.");
        }

        [Test]
        public void GoalkeeperHold_NeverExceedsTheLawLimit_InComposedPlay()
        {
            // (2) The invariant over composed play — the counter running unbounded IS the stall that was
            //     measured at 33.5% of a second half. Non-vacuous: the run is asserted to have actually
            //     put the ball in a keeper's hands at some point.
            var engine = new MatchEngine(MatchSeed);
            int keeper = FirstGoalkeeperAgent(engine);
            int maxHold = 0;

            for (int i = 0; i < 4 * MatchEngineConstants.GkMaxHoldTicks; i++)
            {
                engine.TestOnly_SetPossession(keeper);
                engine.RunTick();
                if (engine.TestOnly_GkHoldTicks > maxHold)
                {
                    maxHold = engine.TestOnly_GkHoldTicks;
                }
                Assert.LessOrEqual(engine.TestOnly_GkHoldTicks, MatchEngineConstants.GkMaxHoldTicks,
                    "a goalkeeper held the ball past Law 12's six seconds — the §5.Z.15 stall is back.");
            }

            Assert.Greater(maxHold, 0, "the run never had a keeper holding the ball — assertion was vacuous.");
        }

        private static int FirstGoalkeeperAgent(MatchEngine engine)
        {
            for (int i = 0; i < MatchEngineConstants.SQUAD_SIZE; i++)
            {
                if (engine.AgentIsGoalkeeper(i))
                {
                    return i;
                }
            }
            return -1;
        }

        private static readonly TacticalDirector.PlayerDatabase.PlayerAttributes NeutralCanonical =
            TacticalDirector.PlayerDatabase.PlayerAttributes.CreateDefault();
        /// <summary>
        /// §5.Z.17 / ERR-011-002 coupling lock. The engine keys keeper index directly on team id, but
        /// `MaxGkAgents` is a `[GT]` config read while `TEAM_COUNT` is `[FIXED]` — nothing structural
        /// keeps them equal. If a future config or default breaks the identity, a keeper defends the
        /// wrong end of the pitch (the exact ERR-011-002 defect), so the boot gate must fire.
        /// </summary>
        [Test]
        public void KeeperIndexIsTeamId_CouplingHolds()
        {
            Assert.AreEqual(
                MatchEngineConstants.TEAM_COUNT,
                GoalkeeperMechanics.GoalkeeperConstants.MaxGkAgents,
                "Keeper index == team id underpins NotifyKeeperOfShot, HostSaveDispatch and #11's "
                + "own-goal derivation; MatchEngine's boot gate refuses a mismatch.");
        }

    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-07-22 | —      | Initial — Phase-1 GK/Heading opt-in wiring integration locks.  |
// | 1.1     | 2026-07-23 | —      | Phase 2 (v18): the durable-capture-fails-loud lock replaced by |
// |         |            |        | FlagOn_DurableCapture_Succeeds (the guard is removed; a flag-  |
// |         |            |        | on engine is now snapshot-safe). Round-trip determinism is     |
// |         |            |        | locked in MatchEngineSnapshotRestoreTests.                      |
// | 1.2     | 2026-07-23 | —      | ERR-008-013: the save is now a DT-emitted SAVE action. The two |
// |         |            |        | save-commit tests drive through the natural RunTick DT path    |
// |         |            |        | (DriveUntilSaveCommitted); + SaveDecision_SurvivesAdversarial-  |
// |         |            |        | Tactic (the AR-4 sole-option missed-save regression lock).     |
// | 1.3     | 2026-07-23 | —      | + SaveEpisode_ReArmsAfterBallResolves_CommitsAgain (AR follow- |
// |         |            |        | up): locks the per-episode latch clear → re-commit path (SAVE  |
// |         |            |        | is continuous, so the latch is the sole re-commit guard). Uses |
// |         |            |        | the new TestOnly_SaveCommittedForGk latch seam via the false → |
// |         |            |        | true edge (the sticky LastCommittedSaveAttrs cannot distinguish|
// |         |            |        | a second commit).                                              |
// | 1.4     | 2026-09-22 | —      | W3: shared AGENT_BALL fan-out exact-once/order; frame-local cross- |
// |         |            |        | claim collector reset/overflow; read-only publication reaches both |
// |         |            |        | consumers without changing agent or ball position/velocity.       |
// | 1.5     | 2026-09-22 | —      | W3 / ERR-011-012: claim reach side locks at commit; a descending  |
// |         |            |        | loose cross keeps the bounded claim episode alive across a later   |
// |         |            |        | tactical producer pass instead of cancelling on the old height gate.| 
// | 1.6     | 2026-09-22 | —      | W3: claim producer/lifetime locks now run for both teams; added a composed production-path Hand contact for each keeper using #11's live reach envelope and W3 winner observation. |
// | 1.7     | 2026-09-22 | —      | W3: mirrored composed Head-wins-Hand test stages only elapsed jump history, then requires #10's real current-frame contact geometry to qualify the Head; winner mutates through Heading while the GK claim terminates DisturbedInDuel with no possession. |
// | 1.8     | 2026-09-22 | —      | W3 event provenance: the mirrored mixed contest drains HeaderExecutedEvent and requires ContestedDuelId == W3 duel/frame id, preventing winner suppression from falsely reporting an uncontested header. |
// | 1.9     | 2026-09-23 | —      | ERR-011-014: possession hard-cancels an active claim immediately; a pre-tactical loose ball cannot revive the stale Hand participant. |
// | 1.10    | 2026-11-20 | —      | ERR-010-005: composed regressions through the real tactical drive and #10's Commit sample, home and away: a ball moving away from the passer commits nobody (failed pre-fix), the approached teammate beats a nearer passer (failed pre-fix), and a reversed flight still commits (control). |
// | 1.11    | 2026-11-20 | —      | ERR-010-005 review P2: KD-7 latch locks through the real tactical drive, home and away: a ball reversing in range commits the agent once (failed at e6e2255), a nearer agent's interruption does not re-arm the first (failed at e6e2255 and 420c0730), and leaving head range starts a new episode. |
// | 1.12    | 2026-12-04 | —      | #441: tactical commits for both sides survive an early forecast and execute on the first legal frame. |
// | 1.13    | 2026-12-04 | —      | PR #574 review: derive the staged ball's starting distance from the configured trigger range. |
// | 1.14    | 2026-12-07 | —      | #441: a frozen full match must prepare and execute a header committed outside proximity range. |
// | 1.15    | 2026-12-07 | —      | ERR-010-007: mirrored candidate, contact, snapshot and episode regressions. |
// | 1.16    | 2026-12-08 | —      | #441 pinned-host follow-up: the full-match regression plays the six frozen seeds in order until one prepares and executes a header committed outside proximity range; seed 0x0F1E2D3C4B5A6978 alone has none under Unity Mono. |
#endregion
