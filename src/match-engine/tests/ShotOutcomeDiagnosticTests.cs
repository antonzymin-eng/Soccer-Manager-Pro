// File:     src/match-engine/tests/ShotOutcomeDiagnosticTests.cs
// Created:  2026-07-27
// Modified: 2026-07-28 (shot-speed pass: + woodworkStrikes report line)
// Modified: 2026-07-28 (shot-volume pass: + shot-distance distribution + possession-churn lines)
// Modified: 2026-07-28 (keeper-contact pass: strike-time sampling via TestOnly_LastShotStrike*)
// Modified: 2026-12-09 (v1.8: only a foul free kick precedes a same-tick strike; boundary restarts resolve the new shot)
// Modified: 2026-12-09 (v1.7: a restart on a new-strike tick resolves the previous episode, not the new shot)
// Modified: 2026-12-09 (v1.6: first restart closes the episode; fast contacts counted as events, credited before same-tick strikes)
// Modified: 2026-12-09 (v1.5 attribution repair: explicit shot episode replaces the overflowing int.MinValue sentinel; goals read from the engine's pre-reset score instead of the post-reset ball; + non-gated attribution locks)
// Author:   —
// Spec:     Shot-outcome distribution design (docs/tracking/shot-outcome-distribution-design.md) §4;
//           Match Engine design note §5.Z.17; path-to-playable roadmap A4a; Code Standards #20
// Purpose:  The MEASUREMENT half of the §5.Z.17 residual — the shot-outcome distribution.
//
//           §5.Z.17 recorded that a shot essentially cannot miss (aim 0.732 m inside the post, the
//           vertical half of the error model inert), there is no crossbar (every boundary test gated
//           on z < 0.22 m), and there are no blocked shots (the agent-ball deflection is an empty
//           TODO). In football roughly 30% of shots are blocked and 30% miss the target; here both
//           read ~0. No instrument in the tree reports any of those numbers — this driver closes
//           that gap, before and after the fixes, so the fixes' effect is attributable.
//
//           Per full 90-minute match it reports:
//             shots            — rising edges of each keeper's ShotDetectedTickMs (#11 is notified
//                                once per completed shot at the defended end)
//             goals            — score deltas (and goals per shot)
//             per-shot episode — v1.5: each genuine strike opens one episode that resolves to
//                                goal (attacking team's score delta), goal-kick exit, corner
//                                exit, or unresolved (10 s window expired / next strike)
//             fast contacts    — AGENT_BALL collision events at ball speed >= the KD-6 deflection
//                                gate while a shot episode is live (and the match total)
//             shot-speed range — min/mean/max ball speed measured on the shot tick (sanity: the
//                                KD-6 gate must sit below it)
//
//           Env-gated and assertion-free, for the reason every diagnostic in this project is:
//           pinning measured-but-wrong behaviour would turn a defect into a contract (the
//           ERR-030-014 lesson). The acceptance predicates live in the
//           match-engine-shot-outcomes scenario, not here.
//
//             TD_SHOT_DIAGNOSTIC=1 dotnet test -c Release --filter ShotOutcomeDiagnostic

using System;
using System.Globalization;
using System.Text;

using NUnit.Framework;

using TacticalDirector.CollisionSystem;
using TacticalDirector.DeterministicSim;
using TacticalDirector.PlayerDatabase;

namespace TacticalDirector.MatchEngine
{
    [TestFixture]
    internal class ShotOutcomeDiagnosticTests
    {
        /// <summary>A full 90-minute match — §5.Z.11's standing instruction: measure over a FULL match.</summary>
        private static readonly int TicksPerMatch = (int)MatchEngineConstants.MATCH_TICKS_TOTAL;

        /// <summary>Episode window after a shot inside which a restart / fast contact is attributed
        /// to that shot (10 s at 60 Hz — a shot's flight plus the immediate scramble).</summary>
        private const int ShotEpisodeTicks = 600;

        private static readonly ulong[] Seeds =
        {
            0x0F1E2D3C4B5A6978UL,
            0x00000000D1A6D05EUL,
            0x5EED000000000003UL,
        };

        private static readonly float GoalHalfWidthM =
            TacticalDirector.BallPhysics.BallPhysicsConstants.Pitch.GOAL_WIDTH * 0.5f;

        private static readonly float GoalHeightM =
            TacticalDirector.BallPhysics.BallPhysicsConstants.Pitch.GOAL_HEIGHT;

        [Test]
        [Category("Calibration")]
        public void ShotOutcomeDiagnostic_ReportsDistribution()
        {
            RequireEnv();
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;

            var report = new StringBuilder();
            report.AppendLine("=== §5.Z.17 residual: the shot-outcome distribution ===");
            report.AppendLine(Inv($"ticksPerMatch={TicksPerMatch}  seeds={Seeds.Length}"));
            report.AppendLine("Football reference: ~2.7 goals/match, ~30% of shots blocked, ~30% off target.");
            report.AppendLine();

            foreach (ulong seed in Seeds)
            {
                RunMatch(report, seed);
            }

            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = false;
            TestContext.WriteLine(report.ToString());
            Assert.Pass("Diagnostic only — see the run output.");
        }

        private static void RunMatch(StringBuilder report, ulong seed)
        {
            var engine = new MatchEngine(seed);
            engine.ConfigureSquads(BuildSquad(seed, clubId: 1), BuildSquad(seed, clubId: 2));

            var observer = new FastBallContactObserver(engine);
            engine.TestOnly_SetCollisionObserver(observer);

            var m = new Tally();
            var episodes = new ShotEpisodeTally(engine.BallView.Position.x);
            int prevContacts = 0;
            int prevHome = 0, prevAway = 0;

            for (int tick = 0; tick < TicksPerMatch; tick++)
            {
                observer.CurrentBallSpeed = engine.BallView.Velocity.magnitude;
                engine.RunTick();

                // Genuine #6 strikes via TestOnly_ShotContacts, NOT ShotDetectedTickMs edges —
                // the gk-catch-parry-conversion pass (ERR-011-006) made the detection stamp also
                // seed at save-episode onset, so a stamp edge stopped meaning "a shot was struck".
                int contacts = engine.TestOnly_ShotContacts;
                int newStrikes = contacts - prevContacts;
                prevContacts = contacts;
                UnityEngine.Vector3 strikeVel = engine.TestOnly_LastShotStrikeVelocity;
                if (newStrikes > 0)
                {
                    m.Shots += newStrikes;

                    // Strike-TIME ball state via the TestOnly_LastShotStrike* seam, NOT the
                    // end-of-tick BallView: a same-tick Resolve step after the strike (a first
                    // touch by a nearby defender or keeper) can redirect or reverse the ball
                    // before end-of-tick observation, which both dilutes the speed sample and
                    // flips the x-velocity-sign goal attribution (measured under the
                    // keeper-contact pass: a 13 m strike read as 92.3 m). The seam is captured
                    // beside the _shotContacts increment — post-ApplyKick, pre-everything-else.
                    float speed = strikeVel.magnitude;
                    m.ShotSpeedSum += speed;
                    if (speed < m.ShotSpeedMin) m.ShotSpeedMin = speed;
                    if (speed > m.ShotSpeedMax) m.ShotSpeedMax = speed;

                    // Shot-volume dimension: distance from the strike point to the ATTACKED goal
                    // (the strike velocity's x-sign names the goal — the aim point sits on the
                    // attacked goal plane, so the sign is exact at strike time).
                    UnityEngine.Vector3 shotPos = engine.TestOnly_LastShotStrikePosition;
                    float goalX = strikeVel.x >= 0f ? MatchEngineConstants.PITCH_LENGTH_M : 0f;
                    float gy = MatchEngineConstants.PITCH_WIDTH_M * 0.5f;
                    float dist = (float)Math.Sqrt(
                        (shotPos.x - goalX) * (shotPos.x - goalX) + (shotPos.y - gy) * (shotPos.y - gy));
                    m.ShotDistSum += dist;
                    if (dist <= 11.5f) m.ShotsClose++;
                    else if (dist <= 16.5f) m.ShotsBox++;
                    else if (dist <= 22.0f) m.ShotsEdge++;
                    else m.ShotsLong++;
                }

                // Possession-churn dimension: holder changes + attacking-third entries.
                int holder = engine.PossessingAgentId;
                if (holder != m.PrevHolder)
                {
                    if (holder >= 0) m.PossessionSettles++;
                    m.PrevHolder = holder;
                }
                float bx = engine.BallView.Position.x;
                bool inThird = bx >= MatchEngineConstants.PITCH_LENGTH_M * (2f / 3f)
                               || bx <= MatchEngineConstants.PITCH_LENGTH_M / 3f;
                if (inThird && !m.WasInFinalThird) m.FinalThirdEntries++;
                m.WasInFinalThird = inThird;

                // v1.5 — per-shot attribution through an explicit episode (ShotEpisodeTally).
                int homeDelta = engine.HomeScore - prevHome;
                int awayDelta = engine.AwayScore - prevAway;
                prevHome = engine.HomeScore;
                prevAway = engine.AwayScore;
                m.Goals += homeDelta + awayDelta;
                episodes.Observe(tick, new TickObservation
                {
                    NewStrikes = newStrikes,
                    StrikeVelocity = strikeVel,
                    BallPosition = engine.BallView.Position,
                    Restart = engine.RestartAppliedThisTick,
                    HomeGoals = homeDelta,
                    AwayGoals = awayDelta,
                    FastContactEvents = observer.FastContactEventsThisTick,
                });
                observer.FastContactEventsThisTick = 0;
            }
            episodes.Finish();

            report.AppendLine(Inv($"seed 0x{seed:X16}   final {engine.HomeScore}-{engine.AwayScore}"));
            report.AppendLine(Inv($"  shots={m.Shots}  goals={m.Goals}  goals/shot={(m.Shots > 0 ? (float)m.Goals / m.Shots : 0f):F2}"));
            report.AppendLine(Inv($"  engine counters: score={engine.HomeScore}-{engine.AwayScore}  strikes={engine.TestOnly_ShotContacts}"));
            report.AppendLine(Inv($"  per-shot episodes: goal={episodes.GoalShots}  goalKickExit={episodes.GoalKickShots}  cornerExit={episodes.CornerShots}  otherStoppage={episodes.StoppageShots}  unresolved={episodes.UnresolvedShots}  (episodes={episodes.Episodes})"));
            report.AppendLine(Inv($"  goals outside any shot episode={m.Goals - episodes.GoalShots}  unscoredWholeBallCrossings={episodes.UnscoredWholeBallCrossings} (invariant: 0)"));
            report.AppendLine(Inv($"  fastContactEventsInShotEpisode={episodes.EpisodeFastContacts}  (allFastContactEvents={observer.TotalFastContacts})"));
            report.AppendLine(Inv($"  woodworkStrikes={engine.TestOnly_WoodworkStrikes}"));
            if (m.Shots > 0)
            {
                report.AppendLine(Inv($"  shot-tick ball speed: min={m.ShotSpeedMin:F1} mean={m.ShotSpeedSum / m.Shots:F1} max={m.ShotSpeedMax:F1} m/s ")
                                + Inv($"(deflection gate {TacticalDirector.BallPhysics.BallPhysicsConstants.AgentDeflection.MinBallSpeedMps:F1} m/s)"));
                report.AppendLine(Inv($"  shot distance: mean={m.ShotDistSum / m.Shots:F1} m  ")
                                + Inv($"<=11.5m={m.ShotsClose}  11.5-16.5m={m.ShotsBox}  16.5-22m={m.ShotsEdge}  >22m={m.ShotsLong}"));
            }
            report.AppendLine(Inv($"  possessionSettles={m.PossessionSettles}  finalThirdEntries={m.FinalThirdEntries}  ")
                            + Inv($"shots/thirdEntry={(m.FinalThirdEntries > 0 ? (float)m.Shots / m.FinalThirdEntries : 0f):F2}"));
            report.AppendLine();
        }

        // ── Helpers ─────────────────────────────────────────────────────────────────────────────

        /// <summary>Counts AGENT_BALL collision events whose pre-tick ball speed clears the KD-6
        /// deflection gate — pre-fix these are pass-throughs, post-fix they are deflections.</summary>
        private sealed class FastBallContactObserver : ICollisionEventConsumer
        {
            private readonly MatchEngine _engine;

            public float CurrentBallSpeed;
            public int FastContactEventsThisTick;
            public int TotalFastContacts;

            public FastBallContactObserver(MatchEngine engine)
            {
                _engine = engine;
            }

            public void OnCollisionEvent(in CollisionEvent evt)
            {
                if (evt.Type != CollisionType.AGENT_BALL)
                {
                    return;
                }

                // Ball speed sampled before the tick ran: the collision fires mid-tick, and a
                // post-deflection read would under-report the incoming speed.
                if (CurrentBallSpeed
                    >= TacticalDirector.BallPhysics.BallPhysicsConstants.AgentDeflection.MinBallSpeedMps)
                {
                    FastContactEventsThisTick++;
                    TotalFastContacts++;
                }
            }
        }

        /// <summary>One tick's observations, sampled AFTER <c>RunTick</c>. Goal deltas and the
        /// restart cue are the engine's own pre-reset adjudication; <see cref="BallPosition"/> is the
        /// end-of-tick ball, which a goal has already reset to the kickoff spot.</summary>
        internal struct TickObservation
        {
            public int NewStrikes;
            public UnityEngine.Vector3 StrikeVelocity;
            public UnityEngine.Vector3 BallPosition;
            public RestartCue Restart;
            public int HomeGoals;
            public int AwayGoals;
            /// <summary>Fast AGENT_BALL collision EVENTS this tick (not ticks). Collisions run in Resolve
            /// BEFORE the shot executors, so they precede any strike counted on the same tick.</summary>
            public int FastContactEvents;
        }

        /// <summary>
        /// v1.5 — per-shot outcome attribution through an EXPLICIT episode. Replaces the v1.0–v1.4
        /// <c>int.MinValue</c> "no shot" sentinel, whose <c>tick - lastShotTick</c> window test
        /// overflowed to a large negative value and passed whenever no shot was live (before the
        /// first shot, and after every goal-kick/corner exit), and the end-of-tick goal-line
        /// crossing test, which read the ball AFTER a goal had reset it to the kickoff spot.
        /// An episode opens on a genuine #6 strike and resolves to exactly one of goal (the
        /// attacking team's score delta), goal-kick exit, corner exit, other stoppage (the first
        /// restart of any other kind), or unresolved (window expired or superseded by the next
        /// strike). Fast contacts are counted as collision EVENTS, credited only to an episode
        /// already live before the tick's strike.
        /// </summary>
        internal sealed class ShotEpisodeTally
        {
            private bool _active;
            private int _startTick;
            private int _attackingTeam;
            private float _prevBallX;

            public int Episodes;
            public int GoalShots;
            public int GoalKickShots;
            public int CornerShots;
            public int StoppageShots;
            public int UnresolvedShots;
            public int EpisodeFastContacts;
            public int UnscoredWholeBallCrossings;

            public ShotEpisodeTally(float initialBallX)
            {
                _prevBallX = initialBallX;
            }

            public void Observe(int tick, in TickObservation o)
            {
                // Per-tick engine order: Resolve's collisions, then the shot executors (the strike),
                // then goal / restart adjudication. Contacts are therefore credited to the episode
                // live BEFORE this tick's strike, never to a shot opened on the same tick.
                if (_active) EpisodeFastContacts += o.FastContactEvents;

                int goalsThisTick = o.HomeGoals + o.AwayGoals;

                // Restart order relative to a strike on the same tick (MatchEngine.RunResolvePhase):
                // a FOUL free kick is applied before the shot executors run, so the fouled player can
                // complete a pending strike on that tick and the free kick resolves the PREVIOUS
                // episode. Boundary restarts (throw-in, goal kick, corner, kickoff) are adjudicated
                // after the executors, so they resolve the NEW shot. (An offside free kick is also
                // awarded after the executors, in first touch; it would need the ball received
                // offside on the very tick it is struck, and is read here as preceding.)
                bool restartPrecedesStrike = o.NewStrikes > 0 && o.Restart == RestartCue.FreeKick && goalsThisTick == 0;
                if (restartPrecedesStrike && _active)
                {
                    ResolveByRestart(o.Restart);
                }

                if (o.NewStrikes > 0)
                {
                    if (_active) UnresolvedShots++;     // superseded before it resolved
                    Episodes += o.NewStrikes;
                    UnresolvedShots += o.NewStrikes - 1; // >1 strike in one tick: only the last is traced
                    _active = true;
                    _startTick = tick;
                    _attackingTeam = o.StrikeVelocity.x >= 0f ? 0 : 1; // team 0 attacks x = PITCH_LENGTH
                }

                // Engine-consistency invariant (expected 0): the whole ball beyond a goal line
                // inside the mouth at end of tick with no goal and no restart. Law 10 needs the
                // WHOLE ball over the line, so the centre must clear it by the ball radius; a
                // centre-only test (v1.0–v1.4) counted goals one to five ticks early and balls
                // resting on the line. Skipped on restart ticks, where the ball has been placed.
                if (goalsThisTick == 0 && o.Restart == RestartCue.None)
                {
                    float r = TacticalDirector.BallPhysics.BallPhysicsConstants.Ball.RADIUS;
                    bool overHome = _prevBallX > -r && o.BallPosition.x <= -r;
                    bool overAway = _prevBallX < MatchEngineConstants.PITCH_LENGTH_M + r
                                    && o.BallPosition.x >= MatchEngineConstants.PITCH_LENGTH_M + r;
                    if ((overHome || overAway) && InGoalMouth(o.BallPosition)) UnscoredWholeBallCrossings++;
                }
                _prevBallX = o.BallPosition.x;

                if (!_active) return;

                int scoredByAttacker = _attackingTeam == 0 ? o.HomeGoals : o.AwayGoals;
                if (scoredByAttacker > 0)
                {
                    GoalShots++;
                    _active = false;
                }
                else if (o.Restart != RestartCue.None && !restartPrecedesStrike)
                {
                    ResolveByRestart(o.Restart);
                }
                else if (tick - _startTick >= ShotEpisodeTicks)
                {
                    UnresolvedShots++;
                    _active = false;
                }
            }

            /// <summary>Closes the live episode by a restart: goal kick and corner are shot outcomes;
            /// any other stoppage (throw-in, free kick, kickoff after the OTHER team scores) ends the
            /// episode so later restarts or goals belong to new play.</summary>
            private void ResolveByRestart(RestartCue cue)
            {
                if (cue == RestartCue.GoalKick) GoalKickShots++;
                else if (cue == RestartCue.Corner) CornerShots++;
                else StoppageShots++;
                _active = false;
            }

            public void Finish()
            {
                if (_active) UnresolvedShots++;
                _active = false;
            }
        }

        // ── v1.5 attribution locks (NOT env-gated: pure, fast, assertion-bearing) ──────────────

        [Test]
        public void EpisodeTally_RestartWithNoShotLive_IsNotAttributed()
        {
            // The v1.0–v1.4 sentinel: at tick 0/1 with no shot ever struck, tick - int.MinValue
            // overflowed and a goal kick or fast contact was attributed to a shot.
            var t = new ShotEpisodeTally(52.5f);
            t.Observe(1, new TickObservation { BallPosition = new UnityEngine.Vector3(5.5f, 30f, 0.11f), Restart = RestartCue.GoalKick, FastContactEvents = 1 });
            Assert.AreEqual(0, t.GoalKickShots);
            Assert.AreEqual(0, t.EpisodeFastContacts);
            Assert.AreEqual(0, t.Episodes);
        }

        [Test]
        public void EpisodeTally_AfterExitResolves_LaterRestartsAreNotAttributed()
        {
            var t = new ShotEpisodeTally(80f);
            t.Observe(10, new TickObservation { NewStrikes = 1, StrikeVelocity = new UnityEngine.Vector3(20f, 0f, 2f), BallPosition = new UnityEngine.Vector3(81f, 34f, 0.3f) });
            t.Observe(70, new TickObservation { BallPosition = new UnityEngine.Vector3(99.5f, 30f, 0.11f), Restart = RestartCue.GoalKick });
            t.Observe(200, new TickObservation { BallPosition = new UnityEngine.Vector3(99.5f, 30f, 0.11f), Restart = RestartCue.GoalKick, FastContactEvents = 1 });
            Assert.AreEqual(1, t.GoalKickShots);
            Assert.AreEqual(0, t.EpisodeFastContacts);
        }

        [Test]
        public void EpisodeTally_ThrowInOnStrikeTick_ResolvesTheNewShot()
        {
            var t = new ShotEpisodeTally(80f);
            t.Observe(10, new TickObservation { NewStrikes = 1, StrikeVelocity = new UnityEngine.Vector3(20f, 0f, 2f), BallPosition = new UnityEngine.Vector3(81f, 34f, 0.3f) });
            // A new strike from near the touchline leaves play on its own first tick: the throw-in
            // is adjudicated AFTER the shot executors, so it resolves the new shot.
            t.Observe(40, new TickObservation { NewStrikes = 1, StrikeVelocity = new UnityEngine.Vector3(10f, -20f, 1f), BallPosition = new UnityEngine.Vector3(88f, 0f, 0.11f), Restart = RestartCue.ThrowIn });
            Assert.AreEqual(1, t.UnresolvedShots, "the first episode was superseded by the new strike");
            Assert.AreEqual(1, t.StoppageShots, "the throw-in resolves the new shot");
            t.Observe(100, new TickObservation { BallPosition = new UnityEngine.Vector3(105f, 0f, 0.11f), Restart = RestartCue.Corner });
            t.Finish();
            Assert.AreEqual(0, t.CornerShots, "no episode is left live for a later corner");
            Assert.AreEqual(2, t.Episodes);
        }

        [Test]
        public void EpisodeTally_FreeKickOnStrikeTick_ClosesPreviousEpisodeNotTheNewShot()
        {
            var t = new ShotEpisodeTally(80f);
            t.Observe(10, new TickObservation { NewStrikes = 1, StrikeVelocity = new UnityEngine.Vector3(20f, 0f, 2f), BallPosition = new UnityEngine.Vector3(81f, 34f, 0.3f) });
            // A foul is awarded and the fouled player completes a pending strike on the same tick.
            t.Observe(40, new TickObservation { NewStrikes = 1, StrikeVelocity = new UnityEngine.Vector3(20f, 0f, 1f), BallPosition = new UnityEngine.Vector3(84f, 30f, 0.3f), Restart = RestartCue.FreeKick });
            Assert.AreEqual(1, t.StoppageShots, "the free kick resolves the previous episode");
            Assert.AreEqual(0, t.UnresolvedShots, "the previous episode is not 'superseded'");
            t.Observe(90, new TickObservation { BallPosition = new UnityEngine.Vector3(52.5f, 34f, 0.11f), Restart = RestartCue.KickOff, HomeGoals = 1 });
            t.Finish();
            Assert.AreEqual(1, t.GoalShots, "the new shot is still live and scores");
            Assert.AreEqual(2, t.Episodes);
        }

        [Test]
        public void EpisodeTally_ThrowInClosesEpisode_LaterCornerIsNotAttributed()
        {
            var t = new ShotEpisodeTally(80f);
            t.Observe(10, new TickObservation { NewStrikes = 1, StrikeVelocity = new UnityEngine.Vector3(20f, 0f, 2f), BallPosition = new UnityEngine.Vector3(81f, 34f, 0.3f) });
            t.Observe(70, new TickObservation { BallPosition = new UnityEngine.Vector3(90f, 0f, 0.11f), Restart = RestartCue.ThrowIn });
            t.Observe(130, new TickObservation { BallPosition = new UnityEngine.Vector3(105f, 0f, 0.11f), Restart = RestartCue.Corner });
            t.Finish();
            Assert.AreEqual(1, t.StoppageShots);
            Assert.AreEqual(0, t.CornerShots);
            Assert.AreEqual(0, t.UnresolvedShots);
        }

        [Test]
        public void EpisodeTally_FastContacts_CountEventsAndPrecedeSameTickStrike()
        {
            var t = new ShotEpisodeTally(80f);
            // Contacts on the strike tick happened BEFORE the strike (Resolve order): not credited.
            t.Observe(10, new TickObservation { NewStrikes = 1, StrikeVelocity = new UnityEngine.Vector3(20f, 0f, 2f), BallPosition = new UnityEngine.Vector3(81f, 34f, 0.3f), FastContactEvents = 2 });
            Assert.AreEqual(0, t.EpisodeFastContacts);
            // Three events in one later tick count as three, not one.
            t.Observe(20, new TickObservation { BallPosition = new UnityEngine.Vector3(84f, 34f, 0.3f), FastContactEvents = 3 });
            Assert.AreEqual(3, t.EpisodeFastContacts);
            // A new strike on a tick with contacts: the contacts belong to the episode live before it.
            t.Observe(30, new TickObservation { NewStrikes = 1, StrikeVelocity = new UnityEngine.Vector3(20f, 0f, 2f), BallPosition = new UnityEngine.Vector3(85f, 34f, 0.3f), FastContactEvents = 1 });
            Assert.AreEqual(4, t.EpisodeFastContacts);
            Assert.AreEqual(1, t.UnresolvedShots, "the first episode was superseded");
        }

        [TestCase(0)]
        [TestCase(1)]
        public void EpisodeTally_GoalWithKickoffReset_IsAttributedToTheShot(int attackingTeam)
        {
            float vx = attackingTeam == 0 ? 20f : -20f;
            float startX = attackingTeam == 0 ? 90f : 15f;
            var t = new ShotEpisodeTally(startX);
            t.Observe(5, new TickObservation { NewStrikes = 1, StrikeVelocity = new UnityEngine.Vector3(vx, 0f, 1f), BallPosition = new UnityEngine.Vector3(startX, 34f, 0.3f) });
            // The goal tick: the end-of-tick ball is ALREADY on the kickoff spot.
            t.Observe(50, new TickObservation
            {
                BallPosition = new UnityEngine.Vector3(52.5f, 34f, 0.11f),
                Restart = RestartCue.KickOff,
                HomeGoals = attackingTeam == 0 ? 1 : 0,
                AwayGoals = attackingTeam == 1 ? 1 : 0,
            });
            t.Finish();
            Assert.AreEqual(1, t.GoalShots);
            Assert.AreEqual(0, t.UnresolvedShots);
            Assert.AreEqual(0, t.UnscoredWholeBallCrossings);
        }

        [Test]
        public void EpisodeTally_RealEngineGoal_IsCountedFromPreResetAdjudication()
        {
            // The real engine seam the v1.4 crossing test missed: a ball inside the mouth beyond
            // the line is adjudicated a goal and reset within the same RunTick.
            var engine = new MatchEngine(0x5EED000000000003UL);
            float startX = MatchEngineConstants.PITCH_LENGTH_M - 0.05f;
            var t = new ShotEpisodeTally(startX);
            t.Observe(0, new TickObservation { NewStrikes = 1, StrikeVelocity = new UnityEngine.Vector3(20f, 0f, 0f), BallPosition = new UnityEngine.Vector3(startX, 34f, 1.0f) });
            engine.TestOnly_SetBall(TacticalDirector.BallPhysics.BallState.CreateAtPosition(new UnityEngine.Vector3(
                MatchEngineConstants.PITCH_LENGTH_M + 0.5f, MatchEngineConstants.PITCH_WIDTH_M * 0.5f, 1.0f)));
            engine.RunTick();
            Assert.AreEqual(1, engine.HomeScore, "fixture precondition: the engine scores the crossing");
            Assert.Less(engine.BallView.Position.x, MatchEngineConstants.PITCH_LENGTH_M,
                "fixture precondition: the end-of-tick ball has been reset off the goal line");
            t.Observe(1, new TickObservation
            {
                BallPosition = engine.BallView.Position,
                Restart = engine.RestartAppliedThisTick,
                HomeGoals = engine.HomeScore,
                AwayGoals = engine.AwayScore,
            });
            Assert.AreEqual(1, t.GoalShots);
        }

        private static bool InGoalMouth(UnityEngine.Vector3 p)
        {
            float centreY = MatchEngineConstants.PITCH_WIDTH_M * 0.5f;
            return Math.Abs(p.y - centreY) <= GoalHalfWidthM && p.z <= GoalHeightM;
        }

        private static void RequireEnv()
        {
            if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("TD_SHOT_DIAGNOSTIC")))
            {
                Assert.Ignore("Set TD_SHOT_DIAGNOSTIC=1 to run the shot-outcome-distribution characterisation.");
            }
        }

        /// <summary>Position-coherent squad on the ConfigureSquads path — the GkSaveDiagnosticTests
        /// recipe (a position template so LineupSelector can field a back four).</summary>
        private static Squad BuildSquad(ulong seed, int clubId)
        {
            var rng = new DeterministicRngService(seed ^ (ulong)clubId);
            int stream = rng.RegisterStream(
                "diagnostic.roster", SubsystemOrdinals.PlayerDatabase, entityId: clubId, streamVersion: 1);

            var template = new PlayerPosition[PlayerDatabaseConstants.CLUB_SQUAD_SIZE];
            int i = 0;
            for (int k = 0; k < 3; k++) template[i++] = PlayerPosition.Goalkeeper;
            for (int k = 0; k < 8; k++) template[i++] = PlayerPosition.Defender;
            for (int k = 0; k < 8; k++) template[i++] = PlayerPosition.Midfielder;
            while (i < template.Length) template[i++] = PlayerPosition.Forward;

            return RosterGenerator.Generate(rng, stream, clubId, template);
        }

        private sealed class Tally
        {
            public int Shots;
            public int Goals;
            public float ShotSpeedSum;
            public float ShotSpeedMin = float.MaxValue;
            public float ShotSpeedMax;

            // Shot-volume dimension (v1.3): distance distribution + possession churn.
            public float ShotDistSum;
            public int ShotsClose;   // <= 11.5 m of goal centre
            public int ShotsBox;     // 11.5–16.5 m (rest of the box depth)
            public int ShotsEdge;    // 16.5–22 m
            public int ShotsLong;    // > 22 m
            public int PossessionSettles;
            public int PrevHolder = -1;
            public int FinalThirdEntries;
            public bool WasInFinalThird;
        }

        private static string Inv(FormattableString s) => s.ToString(CultureInfo.InvariantCulture);
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                              |
// | 1.0     | 2026-07-27 | —      | Initial. The measurement gap the shot-outcome pass opens with: no  |
// |         |            |        | instrument reported shots, on/off-target shares or blocked         |
// |         |            |        | contacts. Reports the full distribution per match, before and      |
// |         |            |        | after the KD-1..KD-7 fixes. Asserts nothing (ERR-030-014 lesson).  |
// | 1.1     | 2026-07-28 | —      | Shot-speed pass: + woodworkStrikes report line (TestOnly_WoodworkStrikes — |
// |         |            |        | the KD-6 diagnostic counter).                                              |
// | 1.2     | 2026-07-28 | —      | gk-catch-parry-conversion: shots counted via TestOnly_ShotContacts         |
// |         |            |        | (genuine #6 strikes) instead of ShotDetectedTickMs edges — the ERR-011-006 |
// |         |            |        | arming stamps also fire for slow threat episodes, which would have         |
// |         |            |        | inflated the shot count and polluted the speed distribution.               |
// | 1.3     | 2026-07-28 | —      | Shot-volume pass: per-shot distance-to-attacked-goal distribution          |
// |         |            |        | (attacked goal named by the contact-tick vx sign) + possession settles +   |
// |         |            |        | final-third entries + shots per third entry — the two dimensions the       |
// |         |            |        | volume question turns on (selection eagerness vs possession churn).        |
// | 1.4     | 2026-07-28 | —      | Keeper-contact pass: shot speed + distance sampled from the                |
// |         |            |        | TestOnly_LastShotStrike* seam (strike-TIME ball state) instead of the      |
// |         |            |        | end-of-tick BallView — a same-tick touch after the strike (common once the |
// |         |            |        | keeper actually contacts) redirected the sampled velocity, diluting the    |
// |         |            |        | speed distribution and flipping the vx-sign goal attribution (measured: a  |
// |         |            |        | 13 m strike read as 92.3 m).                                               |
// | 1.5     | 2026-12-09 | —      | Attribution repair (review pilot, Codex finding 2). The int.MinValue |
// |         |            |        | "no shot" sentinel made `tick - lastShotTick` overflow and pass, so  |
// |         |            |        | off-target exits and fast contacts were attributed to shots before  |
// |         |            |        | the first strike and after every exit; the on-target crossing read  |
// |         |            |        | the ball after a goal had reset it to the kickoff spot. Replaced by  |
// |         |            |        | ShotEpisodeTally: an explicit episode per genuine strike, resolved  |
// |         |            |        | to goal / goal kick / corner / unresolved, goals from the engine's   |
// |         |            |        | score delta. Report lines renamed accordingly; v1.0–v1.4 counts of  |
// |         |            |        | onTargetCrossings/offTargetExits/fastBallContacts are not comparable.|
// |         |            |        | + 5 non-gated attribution locks (home/away mirrored, real-engine goal).|
// |         |            |        | The old onTargetCrossings tested the ball CENTRE against the line:   |
// |         |            |        | measured, it counted goals 1–5 ticks before Law 10 adjudication and  |
// |         |            |        | balls resting on the line. Replaced by unscoredWholeBallCrossings,  |
// |         |            |        | an engine-consistency invariant (expected 0).                        |
// | 1.6     | 2026-12-09 | —      | Codex cross-review: (1) the first restart of any kind closes the     |
// |         |            |        | episode (otherStoppage), so a throw-in or free kick can no longer   |
// |         |            |        | leave it live for an unrelated corner or goal; (2) fast contacts are |
// |         |            |        | counted as collision EVENTS (the match total already was) and are  |
// |         |            |        | credited only to an episode live before the tick's strike, since   |
// |         |            |        | Resolve runs collisions before the shot executors. + 2 locks.        |
// | 1.7     | 2026-12-09 | —      | Codex review of 31c58b2: a free kick awarded in Resolve before the   |
// |         |            |        | shot executors could close the NEW shot struck on the same tick and  |
// |         |            |        | mark the previous one unresolved. A restart on a strike tick with no |
// |         |            |        | goal now resolves the previous episode first. + 1 lock.              |
// | 1.8     | 2026-12-09 | —      | Codex review of e4d369e: v1.7 treated every same-tick restart as     |
// |         |            |        | preceding the strike, so a throw-in after a new strike left it live. |
// |         |            |        | Only a free kick precedes (fouls apply before the shot executors);   |
// |         |            |        | boundary restarts resolve the new shot. + 1 lock.                    |
#endregion
