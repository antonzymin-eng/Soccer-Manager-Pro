// File:     src/match-client-core/MatchEvent.cs
// Created:  2026-12-29
// Modified: 2026-12-29
// Author:   —
// Spec:     Interactive Unity client design §5-P5b, Event System #17 Appendix A, Code Standards #20
// Purpose:  One goal, card or substitution as the match timeline shows it.

namespace TacticalDirector.MatchClientCore
{
    /// <summary>What a <see cref="MatchEvent"/> records.</summary>
    public enum MatchEventKind
    {
        /// <summary>A goal. No player is named: the engine records the last player in control, who need not be the scorer.</summary>
        Goal,
        /// <summary>A yellow card that does not send the player off.</summary>
        YellowCard,
        /// <summary>A red card or a second yellow card.</summary>
        SendingOff,
        /// <summary>One player on for another.</summary>
        Substitution
    }

    /// <summary>One event of the match timeline, with the players as they were when it happened.</summary>
    public readonly struct MatchEvent
    {
        /// <summary>[FIXED] Player id of an event that names no such player.</summary>
        public const int NO_PLAYER = -1;
        /// <summary>Engine tick of the event.</summary>
        public readonly ulong Tick;
        /// <summary>What happened.</summary>
        public readonly MatchEventKind Kind;
        /// <summary>0 home, 1 away: the scoring side, or the player's side.</summary>
        public readonly int TeamId;
        /// <summary>The player booked, sent off or coming on; <see cref="NO_PLAYER"/> for a goal.</summary>
        public readonly int PlayerId;
        /// <summary>The player going off in a substitution, otherwise <see cref="NO_PLAYER"/>.</summary>
        public readonly int ReplacedPlayerId;

        /// <summary>Records one event.</summary>
        public MatchEvent(ulong tick, MatchEventKind kind, int teamId, int playerId = NO_PLAYER, int replacedPlayerId = NO_PLAYER)
        {
            Tick = tick;
            Kind = kind;
            TeamId = teamId;
            PlayerId = playerId;
            ReplacedPlayerId = replacedPlayerId;
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-29 | —      | PR #607 review: the match timeline is recorded tick by tick. |
#endregion
