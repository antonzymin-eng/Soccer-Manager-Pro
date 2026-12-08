// File:     src/match-engine/GkHeadingIntentSource.cs
// Modified: 2026-12-08 (#441)
// Created:  2026-07-22
// Modified: 2026-09-22 (W3 comment sync: GkRushMaxBallHeightM is the W1 rush ceiling, not a claim-height contract; W3 is live)
// Modified: 2026-08-04 (wiring backlog W1: + RushArmed / TrySolveRushIntercept — the keeper rush trigger geometry. See docs/tracking/gk-rush-trigger-design.md)
// Modified: 2026-08-04 (ERR-011-010 + AR-1: goal-side cover replaces the rejected last-man test; + the minimum-run guard that stops a completed sweep re-arming. See docs/tracking/gk-rush-trigger-design.md)
// Modified: 2026-08-09 (ERR-010-002: + HeaderAimTarget (§4.2a) — the situational header aim, clear wide
//           when deep / aim at goal when advanced. See docs/tracking/gk-heading-engine-integration-design.md §4.2a)
// Modified: 2026-08-09 (AR pass 2 H-1, comment-only: the XML doc's flat-45° description of the §3.5.1
//           out-of-range branch corrected to the dz-dependent maximum-range angle)
// Author:   —
// Spec:     GK/Heading engine-integration design supplement
//           (docs/tracking/gk-heading-engine-integration-design.md) §4; Code Standards #20
// Purpose:  Pure Stage-0 world-state trigger predicates for the GK (#11) / Heading (#10) wiring —
//           the "when does a save/header happen" heuristic, extracted out of MatchEngine so it is a
//           pure, unit-testable function (the MatchFlowCollisionConsumer heuristic-foul precedent).
//           The engine owns the per-episode latch, the ToGoalkeeper/ToHeading projection, and the
//           orchestrator commit; this class owns only the geometry decision.

using System;

using UnityEngine;

using TacticalDirector.AgentMovement;
using TacticalDirector.BallPhysics;
using TacticalDirector.DeterministicSim;
using TacticalDirector.HeadingMechanics;

namespace TacticalDirector.MatchEngine
{
    /// <summary>Pure Stage-0 GK/Heading trigger heuristics (§4). Stateless — every method is a pure
    /// function of the world snapshot it is handed, so it is unit-testable without a booted engine, and
    /// the engine's commit sites read only as producers of an intent decision (KD-8 live consumer).</summary>
    internal static class GkHeadingIntentSource
    {
        /// <summary>§4.1: true when a loose ball is driving fast enough toward the goal team
        /// <paramref name="keeperTeam"/> defends, within save range of the goal line. Team 0 defends
        /// x = 0; team 1 defends x = PITCH_LENGTH_M. Pure geometry — the caller owns the possession /
        /// per-episode latch.</summary>
        public static bool SaveArmed(int keeperTeam, in Vector3 ballPosition, in Vector3 ballVelocity, bool ballLoose)
        {
            if (!ballLoose)
            {
                return false;
            }

            float goalX = keeperTeam == 0 ? 0f : MatchEngineConstants.PITCH_LENGTH_M;
            float distToGoalLine = Mathf.Abs(ballPosition.x - goalX);
            float towardGoal = (goalX - ballPosition.x) * ballVelocity.x;   // > 0 ⇒ moving toward the goal line
            float speed = new Vector2(ballVelocity.x, ballVelocity.y).magnitude;

            return distToGoalLine <= MatchEngineConstants.GkSaveTriggerRangeM
                   && towardGoal > 0f
                   && speed >= MatchEngineConstants.GkSaveTriggerMinBallSpeedMps;
        }

        /// <summary>
        /// W3 / ERR-011-012 cross/aerial claim trigger. A loose ball inside #11's existing cross-claim
        /// contest radius may arm a ClaimIntent at any height. There is deliberately no vertical gate:
        /// the 2.5 m <c>GkRushMaxBallHeightM</c> remains a rush-only routing guard, while #11's physical
        /// hand-reach envelope is the sole authority on whether a claim can actually contact the ball.
        /// This method selects WHEN to commit only; it does not define a hand position or decide contact.
        /// </summary>
        public static bool ClaimArmed(in Vector3 gkPosition, in Vector3 ballPosition, bool ballLoose)
        {
            if (!ballLoose)
            {
                return false;
            }

            float dx = ballPosition.x - gkPosition.x;
            float dy = ballPosition.y - gkPosition.y;
            float radius =
                TacticalDirector.GoalkeeperMechanics.GoalkeeperConstants.CrossClaimVolumeRadiusM;
            return dx * dx + dy * dy <= radius * radius;
        }

        /// <summary>
        /// §4.4 (gk-rush-trigger-design.md): true when this keeper should leave his line, and the
        /// world-space point he should be committed to. Pure geometry — the caller owns the latch, the
        /// projection, the save-priority exclusion and the commit.
        ///
        /// <para>The football judgement is <b>condition 3</b>: is anyone already between the ball and
        /// the goal? A keeper comes out to <b>reduce the shooting angle</b>, and the only thing that
        /// makes that unnecessary is a team-mate who is <i>goal-side</i> — already in the shot's path.
        /// A defender chasing the carrier down, or trying to muscle him off the ball, is emphatically
        /// <b>not</b> a reason to stay: the carrier still has a clear sight of goal, and closing the
        /// angle is the keeper's job whether or not someone is snapping at the man's heels.</para>
        ///
        /// <para>For a loose ball the target is the solved meeting point, not the ball's current
        /// position. The target is LOCKED at commit (KD-15 / FR-GK-018), so aiming at where the ball is
        /// now sends the keeper to where it was a second ago. The intercept solve doubles as the range
        /// guard: a ball moving away faster than the keeper runs has no positive root, so a clearance
        /// cannot drag him out of his goal.</para>
        /// </summary>
        /// <param name="keeperTeam">Keeper index == team id (KD-1). Team 0 defends x = 0.</param>
        /// <param name="gkPosition">Keeper's current world position.</param>
        /// <param name="ballPosition">Current ball position.</param>
        /// <param name="ballVelocity">Current ball velocity.</param>
        /// <param name="ballLoose">True when no agent possesses the ball.</param>
        /// <param name="ballHeldByKeeperTeam">True when the possessor is on the keeper's own team.</param>
        /// <param name="hasGoalSideCover">True when a team-mate of the keeper is already between the ball
        /// and the goal, inside the shot corridor — see <see cref="HasGoalSideCover"/>.</param>
        /// <param name="rushCommitDistanceM">How far from his own goal THIS keeper comes out, from
        /// <c>GoalkeeperRushDispatch.ComputeRushCommitDistanceM</c> (§3.7.0). The trigger's "when" is the
        /// keeper's own attributes; this predicate only applies it geometrically.</param>
        /// <param name="rushSpeedMps">The keeper's rush speed from <c>ComputeRushLaunchMps</c> — the solve
        /// must race at the speed the keeper will actually run at, not a nominal one.</param>
        /// <param name="rushTarget">The point to lock into the <c>RushIntent</c>. Written on every path;
        /// meaningful only when the method returns true.</param>
        public static bool RushArmed(
            int keeperTeam,
            in Vector3 gkPosition,
            in Vector3 ballPosition,
            in Vector3 ballVelocity,
            bool ballLoose,
            bool ballHeldByKeeperTeam,
            bool hasGoalSideCover,
            float rushCommitDistanceM,
            float rushSpeedMps,
            out Vector3 rushTarget)
        {
            rushTarget = new Vector3(ballPosition.x, ballPosition.y, 0f);

            // 1. Our own player has it. Nothing to come for.
            if (!ballLoose && ballHeldByKeeperTeam)
            {
                return false;
            }

            // 2. W1 owns only the low-ball rush route. Above its 2.5 m rush ceiling the keeper
            //    must not commit a sweep; W3's independently armed ClaimIntent + #11 live Hand reach
            //    decides whether a real claim contact ever exists. This is NOT a claim-height floor.
            if (ballPosition.z > MatchEngineConstants.GkRushMaxBallHeightM)
            {
                return false;
            }

            // 3. Somebody is already in the shot's path. A goal-side team-mate is narrowing the angle
            //    the keeper would be coming out to narrow, and two bodies converging on the same line
            //    is how a keeper gets rounded. A CHASING defender is not this: the carrier still has a
            //    clear sight of goal, and the keeper comes anyway.
            if (hasGoalSideCover)
            {
                return false;
            }

            // 4. Loose ball: it is a race, and the solve decides whether it is winnable.
            if (ballLoose)
            {
                if (!TrySolveRushIntercept(
                        in gkPosition, in ballPosition, in ballVelocity, rushSpeedMps,
                        out _, out Vector3 meetingPoint))
                {
                    return false;
                }
                rushTarget = meetingPoint;
            }

            // 5. One rule for how long a run the keeper will commit to, applied to BOTH branches. For
            //    the loose ball this is exactly the intercept cap — the solve puts the meeting point at
            //    rushSpeed × t by construction, so distance ≤ rushSpeed × cap ⟺ t ≤ cap — and for a
            //    carrier it is the same budget expressed the only way it can be, since there is no race
            //    to solve. Without it the possessed branch would let a keeper on his line commit to a
            //    22 m sprint with no time bound at all.
            float runDx = rushTarget.x - gkPosition.x;
            float runDy = rushTarget.y - gkPosition.y;
            float runBudgetM = rushSpeedMps * MatchEngineConstants.GkRushMaxInterceptS;
            if (runDx * runDx + runDy * runDy > runBudgetM * runBudgetM)
            {
                return false;
            }

            // 6. A run the keeper has already finished is not a run. Without this the trigger re-arms
            //    on the ball he is standing over — and that is the ORDINARY end state of a successful
            //    sweep, not an edge case, because §5.Z.15/16 bars the keeper from collecting the loose
            //    ball he ran to. He would then commit a zero-length rush every third tactical tick
            //    (Set → commit → Anticipate → Rushing → target reached → Recovering → Set), pinned to a
            //    dead ball, publishing a RushPhase.Reached every cycle and never holding Anticipate long
            //    enough for the §3.3.6 dive gate. ERR-011-009 ended the stall; this stops it becoming a
            //    churn. Reuses #11's arrival radius rather than minting a twelfth [GT]: the commit test
            //    and the arrival test MUST agree, and a pair has two places that must agree where a
            //    mirror has one (§5.Z.12). The compare is `<=`, the exact complement of
            //    RushTargetReached's own `<=`, so "he has arrived ⇒ he cannot re-arm" holds by
            //    construction and not merely for almost every landing distance.
            // Fully qualified, no `using`: this assembly already has a documented CS0104 history
            // (five TacticTranslation types in match-engine scope, MatchEngine.cs v1.17/v1.19).
            float reachedR =
                TacticalDirector.GoalkeeperMechanics.GoalkeeperConstants.RushTargetReachedRadiusM;
            if (runDx * runDx + runDy * runDy <= reachedR * reachedR)
            {
                return false;
            }

            // 7. THE trigger condition: is the ball inside the distance from his own goal at which THIS
            //    keeper comes out? That distance is §3.7.0's attribute-driven answer — an aggressive,
            //    composed sweeper-keeper commits from the edge of the area, a timid or spent one barely
            //    leaves his line. Applied to the TARGET rather than the ball, so a race solved to a
            //    meeting point out by the halfway line is refused even when the ball is currently close.
            float goalX = keeperTeam == 0 ? 0f : MatchEngineConstants.PITCH_LENGTH_M;
            return Mathf.Abs(rushTarget.x - goalX) <= rushCommitDistanceM;
        }

        /// <summary>
        /// §4.4: true when a team-mate of keeper <paramref name="keeperTeam"/> is <b>goal-side</b> of the
        /// ball and inside the shot corridor — already standing in the path the keeper would be coming
        /// out to block.
        ///
        /// <para>Two conditions, and the first is the one that matters. <b>Goal-side</b> means nearer the
        /// defended goal line than the ball is, by <c>GkRushCoverGoalSideMarginM</c>. A defender level
        /// with the carrier, or chasing him from behind, is therefore NOT cover — which is the point: a
        /// recovering defender does not narrow the shooting angle, so the keeper still comes. Only a body
        /// that is genuinely in front of the ball does.</para>
        ///
        /// <para><b>Inside the corridor</b> means within <c>GkRushCoverCorridorHalfWidthM</c> of the
        /// segment from the ball to the centre of the defended goal — the line the shot would take. A
        /// full-back stranded on the far touchline is goal-side of a ball in the centre and blocks
        /// nothing; measuring perpendicular distance to the shot line rather than a plain Y band keeps
        /// that honest for a ball out wide, where the two differ most.</para>
        ///
        /// <para>Goalkeepers and sent-off agents are excluded — the keeper is not his own cover, and a
        /// frozen red-carded agent blocks nothing (the participation rule every scan in this engine
        /// carries).</para>
        /// </summary>
        public static bool HasGoalSideCover(
            int keeperTeam,
            in Vector3 ballPosition,
            AgentState[] agents, int[] teamIds, bool[] isGoalkeeper, bool[] isSentOff, int count)
        {
            float goalX = keeperTeam == 0 ? 0f : MatchEngineConstants.PITCH_LENGTH_M;
            float goalY = MatchEngineConstants.PITCH_WIDTH_M * 0.5f;

            float ballToGoalM = Mathf.Abs(ballPosition.x - goalX);

            // The shot line: ball → goal centre. Degenerate when the ball is on the goal line itself,
            // in which case nobody can be goal-side of it by a margin anyway.
            float lineDx = goalX - ballPosition.x;
            float lineDy = goalY - ballPosition.y;
            float lineLenSq = lineDx * lineDx + lineDy * lineDy;
            if (lineLenSq < MatchEngineConstants.GK_RUSH_DEGENERACY_EPSILON)
            {
                return false;
            }
            float lineLen = Mathf.Sqrt(lineLenSq);

            float corridor = MatchEngineConstants.GkRushCoverCorridorHalfWidthM;

            for (int i = 0; i < count; i++)
            {
                if (teamIds[i] != keeperTeam || isGoalkeeper[i] || isSentOff[i])
                {
                    continue;
                }

                Vector2 p = agents[i].Position;

                // Goal-side by a margin — strictly in FRONT of the ball, not level with it.
                if (Mathf.Abs(p.x - goalX) > ballToGoalM - MatchEngineConstants.GkRushCoverGoalSideMarginM)
                {
                    continue;
                }

                // Perpendicular distance to the ball → goal-centre line (the 2-D cross product over the
                // segment length). The goal-side test above already bounds the along-line position, so
                // the infinite-line distance is the right measure here.
                float relX = p.x - ballPosition.x;
                float relY = p.y - ballPosition.y;
                float perpM = Mathf.Abs(relX * lineDy - relY * lineDx) / lineLen;

                if (perpM <= corridor)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Solves the keeper-vs-ball intercept in the XY plane: the earliest time t ≥ 0 at which a
        /// keeper running from <paramref name="gkPosition"/> at <paramref name="rushSpeedMps"/> can
        /// reach the ball's straight-line extrapolation. Returns false when no such time exists (the
        /// ball outruns the keeper), which is the guard that keeps a keeper from chasing a clearance.
        ///
        /// <para>|b + v·t − g|² = (s·t)² expands to (v·v − s²)t² + 2(b−g)·v·t + (b−g)·(b−g) = 0. With
        /// s &gt; |v| the quadratic coefficient is negative and the constant term non-negative, so the
        /// roots straddle zero and exactly one is positive — a faster keeper always has a solution.
        /// Straight-line extrapolation only: no drag, no bounce. The
        /// <see cref="MatchEngineConstants.GkRushMaxInterceptS"/> cap at the call site is what keeps
        /// that approximation inside the regime where it is credible, the same bound
        /// <c>DivePredictionHorizonS</c> puts on the §3.3.4 dive prediction.</para>
        /// </summary>
        public static bool TrySolveRushIntercept(
            in Vector3 gkPosition,
            in Vector3 ballPosition,
            in Vector3 ballVelocity,
            float rushSpeedMps,
            out float interceptS,
            out Vector3 meetingPoint)
        {
            interceptS = 0f;
            meetingPoint = new Vector3(ballPosition.x, ballPosition.y, 0f);

            if (rushSpeedMps <= 0f)
            {
                return false;
            }

            float rx = ballPosition.x - gkPosition.x;
            float ry = ballPosition.y - gkPosition.y;
            float vx = ballVelocity.x;
            float vy = ballVelocity.y;

            float a = vx * vx + vy * vy - rushSpeedMps * rushSpeedMps;
            float b = 2f * (rx * vx + ry * vy);
            float c = rx * rx + ry * ry;

            float t;
            if (Mathf.Abs(a) < MatchEngineConstants.GK_RUSH_DEGENERACY_EPSILON)
            {
                // Ball speed equals rush speed: the quadratic degenerates to b·t + c = 0.
                if (Mathf.Abs(b) < MatchEngineConstants.GK_RUSH_DEGENERACY_EPSILON)
                {
                    return false;
                }
                t = -c / b;
            }
            else
            {
                float disc = b * b - 4f * a * c;
                if (disc < 0f)
                {
                    return false;
                }
                float root = Mathf.Sqrt(disc);
                float t1 = (-b - root) / (2f * a);
                float t2 = (-b + root) / (2f * a);

                // Earliest non-negative root. Both may be negative (ball receding, keeper slower),
                // which is the no-solution case.
                float lo = Mathf.Min(t1, t2);
                float hi = Mathf.Max(t1, t2);
                t = lo >= 0f ? lo : hi;
            }

            if (t < 0f)
            {
                return false;
            }

            interceptS = t;
            meetingPoint = new Vector3(ballPosition.x + vx * t, ballPosition.y + vy * t, 0f);
            return true;
        }

        /// <summary>
        /// §4.2a (ERR-010-002): where this header should be sent — the <c>TargetIntent</c> a header
        /// taker at <paramref name="headerPosition"/> aims at.
        ///
        /// <para>The engine is the producer of every <c>HeaderIntent</c> in the game, so the situational
        /// half of the aim is its decision, exactly as W1 made the keeper's rush trigger the engine's
        /// decision while #11 §3.7.0 kept the attribute-driven distance. #10 §3.5.1 owns realizing an
        /// aim; this owns choosing one. Heading Mechanics #10 §3.5 previously delegated the whole thing
        /// to Decision Tree #8, which cannot emit a header at all (W9 — <c>ActionType</c> ordinal 8
        /// overflows the 3-bit composure-noise field), so the aim was a fixed point: the opponent's goal
        /// centre, from anywhere on the pitch, for every header by either side.</para>
        ///
        /// <para>The football is one sentence: <b>the deeper you are, the wider you clear; the further
        /// forward you are, the more you aim at the goal.</b> Realized as a continuous lerp in the
        /// taker's advancement up his own attacking direction — never a zone switch, per the
        /// football-judgment doctrine's P1 (continuous, never a cliff). At his own goal line the target
        /// is the far corner on the nearer touchline, which the §3.5.1 ballistic solve turns into a
        /// maximum-range launch because that point is out of ballistic range — a clearance, long and
        /// wide. That launch angle is <b>not</b> a flat 45°: it is the dz-dependent maximum-range angle
        /// <c>tanθ = v / sqrt(v² − 2·g·dz)</c>, which equals 45° only when the target sits at contact
        /// height, and a header contacts near 2.3 m aiming at the ground. In the opponent's box the
        /// target is the goal itself, at short range, which the same solve turns into a downward header
        /// on target.</para>
        ///
        /// <para>Pure, and constant-free: the only inputs are the taker's position, his team, and
        /// <c>[FIXED]</c> pitch geometry. No <c>[GT]</c> is proposed, so this stays inside the KD-W1
        /// freeze while heading remains unwired.</para>
        ///
        /// <para>Deliberately NOT modelled here, and recorded rather than guessed: the target ignores
        /// the goalkeeper's position (an attacking header aims at the goal centre, i.e. at the keeper)
        /// and ignores team-mates entirely (a knock-down or a flick to a runner is a #8 decision that
        /// arrives with W9). Both are aim REFINEMENTS on top of an aim that now exists.</para>
        /// </summary>
        /// <param name="headerPosition">World position of the header taker (m), corner-origin.</param>
        /// <param name="teamId">Taker's team: 0 attacks +X, 1 attacks −X.</param>
        /// <returns>World-space intended destination (m), on the pitch surface.</returns>
        public static Vector3 HeaderAimTarget(in Vector2 headerPosition, int teamId)
        {
            float pitchLength = MatchEngineConstants.PITCH_LENGTH_M;
            float pitchWidth  = MatchEngineConstants.PITCH_WIDTH_M;

            // Opponent goal: team 0 attacks +X (goal at PITCH_LENGTH_M), team 1 attacks −X (goal at 0).
            float oppGoalX = teamId == 0 ? pitchLength : 0f;

            // Advancement: 0 on his own goal line, 1 on the opponent's, measured along his own
            // attacking direction so the away side mirrors by construction (ERR-008-002 class).
            float advancement = teamId == 0
                ? headerPosition.x / pitchLength
                : (pitchLength - headerPosition.x) / pitchLength;
            advancement = Mathf.Clamp01(advancement);

            // The touchline he is nearer — the side a clearance goes out towards. The exact centre is a
            // tie; it resolves to the +Y touchline, which is arbitrary but deterministic and mirrors
            // identically for both teams (the choice is ball-side, not team-side).
            // 0.5f matches this file's own existing pitch-centre form at ComputeRushTarget (goalY).
            float nearerTouchlineY = headerPosition.y < pitchWidth * 0.5f ? 0f : pitchWidth;

            float goalCentreY = pitchWidth * 0.5f;
            float targetY = nearerTouchlineY + (goalCentreY - nearerTouchlineY) * advancement;

            return new Vector3(oppGoalX, targetY, 0f);
        }

        /// <summary>Steps a copy of an airborne ball until it bounces, leaves play or fills the buffer.
        /// Sample zero is the Physics phase immediately following this tactical decision.</summary>
        public static int ForecastHeaderFlight(BallState ball, Span<BallState> forecast)
        {
            for (int i = 0; i < forecast.Length; i++)
            {
                BallPhysicsCore.UpdateBallPhysics(ref ball, DeterministicSimConstants.FrameSeconds,
                    SurfaceType.GrassDry, Vector3.zero, logger: null, matchTime: 0f, out bool hitGoalFrame);
                if (hitGoalFrame || ball.State != BallStateType.Airborne)
                {
                    return i;
                }
                forecast[i] = ball;
            }
            return forecast.Length;
        }

        /// <summary>Finds a descending point worth moving toward using #10's jump height band and
        /// an optimistic travel bound.</summary>
        public static int FindHeaderArrival(
            ReadOnlySpan<BallState> forecast, in AgentState agent, float jumpReach,
            float topSpeed, int firstContactOffset, int lastContactOffset)
        {
            float radius = HeadingMechanicsConstants.HeadContactVolumeRadiusM;
            float heightMargin = Mathf.Min(radius, HeadingMechanicsConstants.HeadContactVolumeHeightM);
            float minHeadZ = Mathf.Min(
                HeadingJumpKinematics.ComputeHeadZ(0, jumpReach, firstContactOffset),
                HeadingJumpKinematics.ComputeHeadZ(0, jumpReach, lastContactOffset));
            float minArrivalZ = Mathf.Max(MatchEngineConstants.HeaderTriggerMinBallHeightM, minHeadZ - heightMargin);
            float maxArrivalZ = jumpReach + heightMargin;

            for (int i = firstContactOffset; i < forecast.Length; i++)
            {
                ref readonly BallState ball = ref forecast[i];
                Vector3 position = ball.Position;
                if (ball.Velocity.z >= 0f || position.z < minArrivalZ || position.z > maxArrivalZ)
                {
                    continue;
                }

                float travelM = topSpeed * ((i + 1) * DeterministicSimConstants.FrameSeconds) + radius;
                Vector2 offset = new Vector2(position.x, position.y) - agent.Position;
                if (offset.sqrMagnitude <= travelM * travelM)
                {
                    return i;
                }
            }
            return -1;
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                            |
// | 1.0     | 2026-07-22 | —      | Initial — pure §4 save/header trigger heuristics extracted from  |
// |         |            |        | MatchEngine.TryCommitSaveIntents / TryCommitHeaderIntents so the |
// |         |            |        | "when" decision is unit-testable (cleaner-architecture pass).    |
// | 1.1     | 2026-08-04 | —      | Wiring backlog W1: + RushArmed (§4.4) and TrySolveRushIntercept. |
// |         |            |        | The trigger GoalkeeperMechanics.CommitRushIntent never had.      |
// |         |            |        | SUPERSEDED THE SAME DAY by v1.2 — this row's football judgement  |
// |         |            |        | ("no team-mate is nearer the ball than the keeper", a last-man   |
// |         |            |        | test) was REJECTED at owner review and no longer exists in this  |
// |         |            |        | file. Read v1.2 for the model the code implements. What survives |
// |         |            |        | from this row: the intercept solve, which exists because KD-15   |
// |         |            |        | locks the target at commit, so aiming at the ball's CURRENT      |
// |         |            |        | position sends the keeper to where it was; it also self-guards,  |
// |         |            |        | since a ball outrunning the keeper has no positive root and a    |
// |         |            |        | clearance therefore cannot pull him out.                         |
// | 1.2     | 2026-08-04 | —      | ERR-011-010 — the trigger model corrected at owner review, and   |
// |         |            |        | the AR-1 fixes on top. A keeper comes out to REDUCE THE SHOOTING |
// |         |            |        | ANGLE, so the last-man test above is wrong in exactly the        |
// |         |            |        | situation he exists for: a defender CHASING the carrier narrows  |
// |         |            |        | no angle and must not keep him home. + HasGoalSideCover — only a |
// |         |            |        | team-mate already between the ball and the goal, inside the shot |
// |         |            |        | corridor, is cover. The WHEN moved out of this file entirely to  |
// |         |            |        | #11 §3.7.0 (ComputeRushCommitDistanceM), because how far a       |
// |         |            |        | keeper comes is a property of the keeper; RushArmed now only     |
// |         |            |        | applies that distance geometrically. AR-1 H-1: + the minimum-run |
// |         |            |        | guard (condition 6) — without it the predicate re-armed on the   |
// |         |            |        | ball the keeper was standing over, which is the ordinary end     |
// |         |            |        | state of a sweep, giving a 3-tick rush/recover churn. AR-1 L:    |
// |         |            |        | GK_RUSH_SOLVE_EPSILON renamed GK_RUSH_DEGENERACY_EPSILON — one   |
// |         |            |        | constant guarding three dimensionally different quantities.      |
// | 1.3     | 2026-08-09 | —      | ERR-010-002: + HeaderAimTarget (§4.2a) — the engine's half of the |
// |         |            |        | header aim (the situational target), realized by #10 §3.5.1's    |
// |         |            |        | new HeadingAim.cs. Replaces the previous fixed-point target      |
// |         |            |        | (opponent goal centre from anywhere) with a continuous lerp on   |
// |         |            |        | the taker's own advancement. Retroactive version-history row     |
// |         |            |        | (adversarial review of the landing, Finding 4) — no further      |
// |         |            |        | logic change from this row itself.                                |
// | 1.4     | 2026-08-09 | —      | AR pass 2 H-1 (comment-only): HeaderAimTarget's XML doc described |
// |         |            |        | the §3.5.1 out-of-range branch as a flat 45° maximum-range launch. |
// |         |            |        | Commit d93e0c8 had already replaced that with the dz-dependent    |
// |         |            |        | angle tan(theta) = v / sqrt(v^2 - 2*g*dz); 45° holds only at      |
// |         |            |        | dz = 0, which a header never sees. No logic change.                |
// | 1.5     | 2026-09-22 | —      | W3 / ERR-011-012: ClaimArmed no longer reuses the 2.5 m rush max as a claim floor. Loose + inside #11's contest radius arms; #11 reach geometry alone decides contact height. |
// | 1.6     | 2026-09-22 | —      | Comment-only W3 sync: RushArmed's 2.5 m gate is explicitly the W1 rush ceiling, not a claim-height threshold; removes stale text saying W3 was still unwired. |
// | 1.7 | 2026-12-08 | — | #441: forecast the loose flight and find a descending arrival inside the player's existing jump height and travel bounds. |
#endregion
