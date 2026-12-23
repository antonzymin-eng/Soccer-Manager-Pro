// File:     src/match-presentation/MatchPresentationConstants.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Match Presentation Depth #48, Code Standards #20
// Purpose:  The #48 Appendix A constant catalogue, limited to the constants T0 code consumes. The
//           three section 6.3 budget ceilings land with the paths they bound (T1/T2).

using System;

using TacticalDirector.DeterministicSim;
using TacticalDirector.MatchEngine;

using static TacticalDirector.ProjectConstants.GameplayConfigHolder;

namespace TacticalDirector.MatchPresentation
{
    /// <summary>
    /// Constant catalogue for Match Presentation Depth #48 (Appendix A). No value here reaches the
    /// simulation, a digest or a save.
    /// </summary>
    public static class MatchPresentationConstants
    {
        #region Fixed

        /// <summary>[FIXED] Domain-separating seed of the FM-MP-02 selection mix ("MPRESENT"). Arbitrary
        /// but pinned: changing it re-shuffles every variant choice and improves nothing. Appendix A.1.</summary>
        public const ulong MP_SELECTION_SEED = 0x4D50524553454E54UL;

        /// <summary>[FIXED] Absent-agent sentinel. Not zero, because zero is a valid agent id.
        /// Appendix A.1.</summary>
        public const int MP_NO_SUBJECT = -1;

        /// <summary>[FIXED] Absent-team sentinel for cues whose event carries no team. Not zero, because
        /// zero is the home team. Appendix A.1 (ERR-048-002).</summary>
        public const int MP_NO_TEAM = -1;

        #endregion

        #region Derived

        /// <summary>[DERIVED] Number of <see cref="CommentaryIntent"/> members, <c>None</c> included.
        /// Formula: enum length. Appendix A.2 <c>COMMENTARY_INTENT_COUNT</c>.</summary>
        public static readonly int CommentaryIntentCount = Enum.GetValues(typeof(CommentaryIntent)).Length;

        /// <summary>[DERIVED] Number of <see cref="CueId"/> members, <c>None</c> included.
        /// Formula: enum length. Appendix A.2 <c>CUE_ID_COUNT</c>.</summary>
        public static readonly int CueIdCount = Enum.GetValues(typeof(CueId)).Length;

        /// <summary>[DERIVED] Poses held inline by <see cref="AnimationFrameView"/>: one per on-pitch
        /// agent. Formula: <c>MatchEngineConstants.SQUAD_SIZE</c>. Appendix A.2
        /// <c>MP_ANIM_AGENT_CAPACITY</c>.</summary>
        public const int AnimAgentCapacity = MatchEngineConstants.SQUAD_SIZE;

        #endregion

        #region Cross

        /// <summary>[CROSS] Physics ticks per second. Authoritative source:
        /// <c>DeterministicSimConstants.PHYSICS_TICK_HZ</c> (Deterministic Simulation #16 §3.1.2). Used
        /// only to turn a one-tick position delta into a velocity.</summary>
        public const int PhysicsTickHz = DeterministicSimConstants.PHYSICS_TICK_HZ;

        /// <summary>[CROSS] <c>MatchPhaseChangedEvent.NewPhase</c> value for the half-time boundary.
        /// Authoritative source: Event System #17 row 0x1A, which documents the value on the field but
        /// exposes no symbol to bind to.</summary>
        public const byte PhaseSecondHalf = 0;

        /// <summary>[CROSS] <c>MatchPhaseChangedEvent.NewPhase</c> value for full time. Authoritative
        /// source: as <see cref="PhaseSecondHalf"/>.</summary>
        public const byte PhaseFullTime = 1;

        #endregion

        #region GT

        /// <summary>[GT] Lines held inline by <see cref="CommentaryFeedView"/>. A compile-time constant
        /// rather than a config read because it sizes the view's inline fields (FR-MP-029): a config
        /// value could disagree with the storage. Appendix A.4.</summary>
        public const int COMMENTARY_WINDOW_LINES = 20;

        /// <summary>[GT] Derived speed (m/s) below which an agent walks. Config key
        /// <c>[match-presentation] WalkMaxSpeed</c>. Appendix A.4 <c>MP_WALK_MAX</c>.</summary>
        public static readonly float WalkMaxSpeed =
            BoundedSpeed("WalkMaxSpeed", 2.0f, minimumExclusive: 0f);

        /// <summary>[GT] Derived speed (m/s) below which an agent jogs; at or above it, sprints. Must
        /// exceed <see cref="WalkMaxSpeed"/>. Config key <c>[match-presentation] JogMaxSpeed</c>.
        /// Appendix A.4 <c>MP_JOG_MAX</c>.</summary>
        public static readonly float JogMaxSpeed =
            BoundedSpeed("JogMaxSpeed", 5.0f, minimumExclusive: WalkMaxSpeed);

        /// <summary>[GT] Derived speed (m/s) an agent must exceed for its facing to be recomputed; at or
        /// below it the previous facing is held. Config key <c>[match-presentation] FacingMinSpeed</c>.
        /// Appendix A.4 <c>MP_FACING_MIN_SPEED</c>.</summary>
        public static readonly float FacingMinSpeed =
            BoundedSpeed("FacingMinSpeed", 0.2f, minimumExclusive: 0f);

        #endregion

        /// <summary>
        /// Reads one speed threshold, refusing a non-finite value or one not above
        /// <paramref name="minimumExclusive"/>. An inverted walk/jog pair would make a gait unreachable
        /// without any error. Runs in a static initializer, so a consumer sees the refusal wrapped in
        /// <see cref="TypeInitializationException"/>.
        /// </summary>
        private static float BoundedSpeed(string key, float fallback, float minimumExclusive)
        {
            float value = Config.GetFloat("match-presentation", key, fallback);
            if (float.IsNaN(value) || float.IsInfinity(value) || value <= minimumExclusive)
            {
                throw new ArgumentOutOfRangeException(
                    key, value, "A [match-presentation] speed threshold is non-finite or out of order.");
            }

            return value;
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-12-23 | —      | Initial creation (#48 T0).                                     |
#endregion
