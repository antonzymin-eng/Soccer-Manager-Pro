// File:     src/match-presentation/CueMapper.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Match Presentation Depth #48, Code Standards #20
// Purpose:  FM-MP-04: maps a match event to a cue identity and emits it into the sink. It stops at
//           the identity; playback is #51's.

using System;

using TacticalDirector.BallPhysics;
using TacticalDirector.EventSystem;

namespace TacticalDirector.MatchPresentation
{
    /// <summary>
    /// Maps match events to cues (FR-MP-023). It observes only: it holds no match state and its one
    /// output is <see cref="ICueSink.Emit"/>. Every position, id and score in a record is checked before
    /// the call returns or emits, including those no cue carries (F3).
    /// <para>
    /// T0 supplies the per-event mapping. Reading the engine's tick ledger and calling these methods is
    /// T1's (#48 §7.5), so nothing calls this type in production yet.
    /// </para>
    /// </summary>
    public sealed class CueMapper
    {
        private readonly ICueSink _sink;
        private readonly bool _isEnabled;

        /// <summary>Creates an enabled mapper over the no-op sink.</summary>
        public CueMapper()
            : this(NoOpCueSink.Instance, true)
        {
        }

        /// <summary>Creates a mapper.</summary>
        /// <param name="sink">Where cues go.</param>
        /// <param name="isEnabled">Whether audio depth is on. When false every call returns at once.</param>
        /// <exception cref="ArgumentNullException"><paramref name="sink"/> is null.</exception>
        public CueMapper(ICueSink sink, bool isEnabled)
        {
            _sink = sink ?? throw new ArgumentNullException(nameof(sink));
            _isEnabled = isEnabled;
        }

        /// <summary>Maps a goal. The team is the scoring team; the scorer may be unknown.</summary>
        public void MapCue(int tick, in GoalAwardedEvent goal)
        {
            if (!_isEnabled)
            {
                return;
            }

            PresentationGate.RequireTeam(goal.ScoringTeam);
            PresentationGate.RequireOnPitchAgentOrNone(goal.Assister);
            EmitCue(CueId.GoalScored, new CueParams(tick, goal.ScoringTeam, goal.Scorer, goal.BallPosition));
        }

        /// <summary>Maps a foul. The event names no team, so neither does the cue.</summary>
        public void MapCue(int tick, in FoulCommittedEvent foul)
        {
            if (!_isEnabled)
            {
                return;
            }

            PresentationGate.RequireOnPitchAgent(foul.Offender);
            PresentationGate.RequireOnPitchAgent(foul.Victim);
            EmitCue(
                CueId.FoulCalled,
                new CueParams(tick, MatchPresentationConstants.MP_NO_TEAM, foul.Offender, foul.Location));
        }

        /// <summary>Maps an offside call. The team is the offending team.</summary>
        public void MapCue(int tick, in OffsideCalledEvent offside)
        {
            if (!_isEnabled)
            {
                return;
            }

            PresentationGate.RequireTeam(offside.Team);
            PresentationGate.RequireOnPitchAgent(offside.OffendingAgentId);
            EmitCue(
                CueId.OffsideCalled,
                new CueParams(tick, offside.Team, offside.OffendingAgentId, offside.Location));
        }

        /// <summary>Maps a card of any kind. The event names no team and no location.</summary>
        /// <exception cref="ArgumentOutOfRangeException">The card kind is unknown.</exception>
        public void MapCue(int tick, in CardIssuedEvent card)
        {
            if (!_isEnabled)
            {
                return;
            }

            PresentationGate.RequireOnPitchAgent(card.Recipient);
            switch (card.CardKind)
            {
                case EventSystemConstants.CARD_KIND_YELLOW:
                case EventSystemConstants.CARD_KIND_RED:
                case EventSystemConstants.CARD_KIND_SECOND_YELLOW:
                    EmitCue(
                        CueId.CardShown,
                        new CueParams(tick, MatchPresentationConstants.MP_NO_TEAM, card.Recipient));
                    return;
                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(card), card.CardKind, "The card kind is unknown.");
            }
        }

        /// <summary>
        /// Maps a restart. Only a goalkeeper-offence free kick makes a cue, because no foul event
        /// accompanies it. Throw-ins, goal kicks and corners make none. The team is the one awarded the
        /// restart.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">The restart kind is unknown.</exception>
        public void MapCue(int tick, in RestartAwardedEvent restart)
        {
            if (!_isEnabled)
            {
                return;
            }

            PresentationGate.RequireTeam(restart.AwardedTeam);

            // Built before the switch so that a restart with no cue is still checked.
            var parameters = new CueParams(
                tick, restart.AwardedTeam, MatchPresentationConstants.MP_NO_SUBJECT, restart.Location);
            switch (restart.RestartKind)
            {
                case (byte)RestartType.ThrowIn:
                case (byte)RestartType.GoalKick:
                case (byte)RestartType.Corner:
                    return;
                case RestartAwardedEvent.INDIRECT_FREE_KICK:
                case RestartAwardedEvent.DIRECT_FREE_KICK:
                    EmitCue(CueId.KeeperOffenceCalled, in parameters);
                    return;
                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(restart), restart.RestartKind, "The restart kind is unknown.");
            }
        }

        /// <summary>Maps the half-time and full-time boundaries.</summary>
        /// <exception cref="ArgumentOutOfRangeException">The phase is unknown.</exception>
        public void MapCue(int tick, in MatchPhaseChangedEvent phase)
        {
            if (!_isEnabled)
            {
                return;
            }

            PresentationGate.RequireScore(phase.HomeScore);
            PresentationGate.RequireScore(phase.AwayScore);
            CueId cue;
            switch (phase.NewPhase)
            {
                case MatchPresentationConstants.PhaseSecondHalf:
                    cue = CueId.HalfTimeReached;
                    break;
                case MatchPresentationConstants.PhaseFullTime:
                    cue = CueId.FullTimeReached;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(phase), phase.NewPhase, "The match phase is unknown.");
            }

            EmitCue(
                cue,
                new CueParams(
                    tick, MatchPresentationConstants.MP_NO_TEAM, MatchPresentationConstants.MP_NO_SUBJECT));
        }

        /// <summary>
        /// The single emit path. The id is checked here and not in the sink, because the default sink
        /// discards everything and would hide a bad id (failure mode F2).
        /// </summary>
        internal void EmitCue(CueId cue, in CueParams parameters)
        {
            PresentationGate.RequireDefinedCue(cue);
            _sink.Emit(cue, in parameters);
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-12-23 | —      | Initial creation (#48 T0).                                     |
// | 1.1     | 2026-12-23 | —      | Codex review: check every record field, cue or not.            |
#endregion
