// File:     src/match-engine/MatchEngine.KeeperHandlingLaw.cs
// Modified: 2026-12-12 (collision trace seam: record a post-collision knockdown-flag clear; observation only)
// Modified: 2026-11-18 (A′ / ERR-014-011: fenced keeper makes no hand contact)
// Modified: 2026-11-06 (W8 C / ERR-011-021)
// Created:  2026-10-16
// Modified: 2026-10-18
// Author:   —
// Spec:     Goalkeeper Mechanics #11 §§3.1.3–3.1.4; match-flow §§5.1–5.2; IFAB Laws 12 / 13.
// Purpose:  Enforce own-release re-handling and outside-area hand contacts or continuous carries.

using System;

using UnityEngine;

using TacticalDirector.BallPhysics;
using TacticalDirector.DeterministicSim;
using TacticalDirector.EventSystem;
using TacticalDirector.GoalkeeperMechanics;

namespace TacticalDirector.MatchEngine
{
    public sealed partial class MatchEngine
    {
        // Canonical v27 state. A keeper's OWN foot/body touches do not discharge the restriction.
        private int _releasedHandKeeper = MatchEngineConstants.NO_POSSESSION;
        private int _pendingHandlingOffender = MatchEngineConstants.NO_POSSESSION;
        private Vector3 _pendingHandlingPosition;
        private int _indirectKickTaker = MatchEngineConstants.NO_POSSESSION;

        private void RecordPlayerBallTouch(int agentId)
        {
            if (_pendingHandlingOffender >= 0 || agentId < 0 || agentId >= MatchEngineConstants.SQUAD_SIZE) return;
            if (_releasedHandKeeper != agentId) _releasedHandKeeper = MatchEngineConstants.NO_POSSESSION;
            if (_indirectKickTaker != agentId) _indirectKickTaker = MatchEngineConstants.NO_POSSESSION;
        }

        private void RecordHandRelease(int agentId)
        {
            if (!_gkHeadingEnabled || agentId < 0 || !_isGoalkeeper[agentId]) return;
            int team = _teamIds[agentId];
            GoalkeeperState state = _goalkeeper.GetState(team);
            if (_gkAgentIds[team] == agentId &&
                (state == GoalkeeperState.HandsOnBall || state == GoalkeeperState.Distributing))
                _releasedHandKeeper = agentId;
        }

        // Actual #11 catch/parry/deflection/spill contacts and continuous carries share this gate.
        // Queue the offence; ball mutation and its Tier A restart occur only in Resolve.
        private bool TryKeeperHandContact(int agentId, Vector3 position)
        {
            if (_pendingHandlingOffender >= 0) return false;
            // A′ (ERR-014-011): a keeper dispossessed by a BallLoose challenge this frame makes no hand
            // contact with the knocked ball. Refused before any law state is touched, so no offence.
            if (IsBallLooseFenced(agentId)) return false;
            bool restricted = _releasedHandKeeper == agentId;
            if (restricted || !IsInsideOwnPenaltyArea(_teamIds[agentId], position))
            {
                if (restricted) ObserveW8(W8StageAKind.RestrictedHandContact, agentId);
                // Once the whole ball has left play, the existing boundary restart takes priority.
                if (BallCollision.CheckBoundaries(_ball, _prevTickBallPosition, _teamIds[agentId]).isOut)
                    return false;
                _pendingHandlingOffender = agentId;
                _pendingHandlingPosition = position;
                return false;
            }
            RecordPlayerBallTouch(agentId);
            return true;
        }

        private static bool IsInsideOwnPenaltyArea(int team, Vector3 position) =>
            DistanceOutsideOwnPenaltyArea(team, position) == 0f;

        // Metres from the ball centre to the keeper's own (inclusive) penalty area; 0 inside.
        // A ball still in play can overhang its own goal line by up to one radius; that line
        // belongs to the area, so the overhang is on the line rather than behind the area.
        private static float DistanceOutsideOwnPenaltyArea(int team, Vector3 position)
        {
            float signedDepth = (position.x - OwnGoalX(team)) * AttackDirectionX(team);
            float lateral = Mathf.Abs(position.y - MatchEngineConstants.PITCH_WIDTH_M * 0.5f);
            float dx = Mathf.Max(0f, Mathf.Max(signedDepth - GoalkeeperConstants.PenaltyAreaDepthM,
                -BallPhysicsConstants.Ball.RADIUS - signedDepth));
            float dy = Mathf.Max(0f, lateral -
                (GoalkeeperConstants.PenaltyAreaDepthM + BallPhysicsConstants.Pitch.GOAL_WIDTH * 0.5f));
            return Mathf.Sqrt(dx * dx + dy * dy);
        }

        // The contact gate adjudicates catches/parries at the ball. A held ball is then modelled at
        // the keeper's XY, so the acquisition snap is not a carry: whistle only when a later move
        // (locomotion or Resolve collision correction) takes the held ball out of, or farther from,
        // the area than its previous attached position.
        private void CheckKeeperHandCarry(Vector3 previousBallPosition)
        {
            int holder = _possessingAgentId;
            if (holder < 0 || _ball.State != BallStateType.Controlled || !HasGoalkeeperHandControl(holder))
                return;
            int team = _teamIds[holder];
            if (DistanceOutsideOwnPenaltyArea(team, _ball.Position) >
                DistanceOutsideOwnPenaltyArea(team, previousBallPosition))
                TryKeeperHandContact(holder, _ball.Position);
        }

        private bool ApplyPendingKeeperHandlingOffence()
        {
            if (_pendingHandlingOffender < 0) return false;
            int offender = _pendingHandlingOffender;
            Vector3 contact = _pendingHandlingPosition;
            int team = _teamIds[offender];
            float ownX = OwnGoalX(team);
            float depth = Mathf.Abs(contact.x - ownX);
            float lateral = Mathf.Abs(contact.y - MatchEngineConstants.PITCH_WIDTH_M * 0.5f);
            float halfGoal = BallPhysicsConstants.Pitch.GOAL_WIDTH * 0.5f;
            bool inside = IsInsideOwnPenaltyArea(team, contact);
            // A ball overhanging a boundary line is still in play on that line: restart on the pitch.
            Vector2 spot = new Vector2(
                Mathf.Clamp(contact.x, 0f, MatchEngineConstants.PITCH_LENGTH_M),
                Mathf.Clamp(contact.y, 0f, MatchEngineConstants.PITCH_WIDTH_M));
            // Law 13: an attacking IFK inside the goal area is taken on its parallel boundary.
            if (inside && depth < MatchEngineConstants.GOAL_AREA_DEPTH_M &&
                lateral <= MatchEngineConstants.GOAL_AREA_DEPTH_M + halfGoal)
                spot.x = ownX + AttackDirectionX(team) * MatchEngineConstants.GOAL_AREA_DEPTH_M;

            return FinishKeeperWhistle(spot, 1 - team, RestartCue.FreeKick,
                inside ? RestartAwardedEvent.INDIRECT_FREE_KICK : RestartAwardedEvent.DIRECT_FREE_KICK,
                recordIndirectTaker: inside);
        }

        // Both keeper offences end Resolve through this exact order (#11 §3.8.5).
        private bool FinishKeeperWhistle(Vector2 spot, int awardedTeam, RestartCue cue,
            byte restartKind, bool recordIndirectTaker)
        {
            RecordKeeperWhistleForTests();
            _foulCandidateFound = false;
            _foulCandidateIsDecided = false;
            ApplyRestart(spot, awardedTeam, cue);
            _gkHoldTicks = 0;
            _gkReleasedAgentId = MatchEngineConstants.NO_POSSESSION;
            _gkReleaseCooldownRemaining = 0;
            if (recordIndirectTaker) _indirectKickTaker = _possessingAgentId;
            var evt = new RestartAwardedEvent(
                restartKind, (byte)awardedTeam, new Vector3(spot.x, spot.y, MatchEngineConstants.BALL_REST_HEIGHT_M));
            EventBus.Publish(in evt);
            // Both Physics carries and Resolve collision corrections must end the frame before
            // any stale executor can release the ball or another captured foul can act.
            if (_collisionTrace != null) TraceKeeperWhistleClear();
            Array.Clear(_isCollisionKnockdown, 0, _isCollisionKnockdown.Length);
            Array.Clear(_collisionForces, 0, _collisionForces.Length);
            Array.Clear(_stumbleScratch, 0, _stumbleScratch.Length);
            UpdateMatchContext();
            if (_possessingAgentId >= 0) _lastHolderAgentId = _possessingAgentId;
            PublishPossessionChangeIfChanged();
            return true;
        }

        private void ClearHandlingLawAtRestart()
        {
            _releasedHandKeeper = MatchEngineConstants.NO_POSSESSION;
            _pendingHandlingOffender = MatchEngineConstants.NO_POSSESSION;
            _pendingHandlingPosition = Vector3.zero;
            _indirectKickTaker = MatchEngineConstants.NO_POSSESSION;
        }

        private void WriteHandlingLawState(byte[] buffer, ref int offset)
        {
            CanonicalSerializer.WriteI32(buffer, ref offset, _releasedHandKeeper);
            CanonicalSerializer.WriteI32(buffer, ref offset, _pendingHandlingOffender);
            CanonicalSerializer.WriteF32(buffer, ref offset, _pendingHandlingPosition.x);
            CanonicalSerializer.WriteF32(buffer, ref offset, _pendingHandlingPosition.y);
            CanonicalSerializer.WriteF32(buffer, ref offset, _pendingHandlingPosition.z);
            CanonicalSerializer.WriteI32(buffer, ref offset, _indirectKickTaker);
        }

        private void ReadHandlingLawState(byte[] buffer, ref int offset)
        {
            _releasedHandKeeper = CanonicalSerializer.ReadI32(buffer, ref offset);
            _pendingHandlingOffender = CanonicalSerializer.ReadI32(buffer, ref offset);
            _pendingHandlingPosition = new Vector3(CanonicalSerializer.ReadF32(buffer, ref offset),
                CanonicalSerializer.ReadF32(buffer, ref offset), CanonicalSerializer.ReadF32(buffer, ref offset));
            _indirectKickTaker = CanonicalSerializer.ReadI32(buffer, ref offset);
            if (!IsLawAgentId(_releasedHandKeeper) || !IsLawAgentId(_pendingHandlingOffender) ||
                !IsLawAgentId(_indirectKickTaker) || !IsFiniteLawPosition(_pendingHandlingPosition) ||
                (_pendingHandlingOffender >= 0 &&
                    (!_isGoalkeeper[_pendingHandlingOffender] ||
                        (_pendingHandlingOffender != _releasedHandKeeper &&
                            IsInsideOwnPenaltyArea(_teamIds[_pendingHandlingOffender], _pendingHandlingPosition)))) ||
                (_pendingHandlingOffender < 0 && (_pendingHandlingPosition.x != 0f ||
                    _pendingHandlingPosition.y != 0f || _pendingHandlingPosition.z != 0f)))
                throw new InvalidOperationException("Corrupt goalkeeper handling-law state.");
        }

        private static bool IsLawAgentId(int id) => id >= MatchEngineConstants.NO_POSSESSION &&
            id < MatchEngineConstants.SQUAD_SIZE;

        private static bool IsFiniteLawPosition(Vector3 p) =>
            !float.IsNaN(p.x) && !float.IsInfinity(p.x) &&
            !float.IsNaN(p.y) && !float.IsInfinity(p.y) &&
            !float.IsNaN(p.z) && !float.IsInfinity(p.z);

        internal int TestOnly_ReleasedHandKeeper => _releasedHandKeeper;
        internal int TestOnly_IndirectKickTaker => _indirectKickTaker;
        internal bool TestOnly_TryKeeperHandContact(int agentId, Vector3 position) => TryKeeperHandContact(agentId, position);
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0 | 2026-10-16 | — | Separate own-release re-handling law; canonical history and IFK restart. |
// | 1.1 | 2026-10-16 | — | ERR-011-020: feet-only avoidance, contact/miss and foul-order regression coverage; observational law census. |
// | 1.2 | 2026-10-18 | — | D-07 option A: general outside-area contacts/carries, shared geometry and pending-state validation. |
// | 1.3 | 2026-10-18 | — | D-07 review: goal-line overhang is on the line; restart spot clamped to the pitch; carries compare against the previous attached position. |
// | 1.4 | 2026-11-06 | — | ERR-011-021: exact 60 Hz hand-control deadline, schema v28, law/feet split and regression coverage. |
// | 1.5 | 2026-11-06 | — | PR #542 review: omit the fixture-only whistle counter call from release execution. |
// | 1.6 | 2026-11-18 | — | A′ / ERR-014-011: a keeper fenced by this frame's BallLoose outcome makes no hand contact (refused before law state). |
// | 1.7 | 2026-12-12 | — | Collision trace seam: FinishKeeperWhistle records a post-collision knockdown-flag clear when the trace is armed (observation only). |
#endregion
