// File:     src/match-client-core/MatchEventLog.cs
// Created:  2026-12-29
// Modified: 2026-12-29
// Author:   —
// Spec:     Interactive Unity client design §5-P5b, Event System #17 Appendix A, Code Standards #20
// Purpose:  Records goals, cards and substitutions on the tick they happen, so a screen that refreshes less
//           often than the match ticks misses none of them.

using System;
using System.Collections.Generic;

using TacticalDirector.EventSystem;
using TacticalDirector.MatchAnalytics;

namespace TacticalDirector.MatchClientCore
{
    /// <summary>
    /// The match timeline in tick order. The simulation thread adds to it once per tick; any thread may copy from it.
    /// </summary>
    public sealed class MatchEventLog
    {
        private readonly object _gate = new object();
        private readonly List<MatchEvent> _events = new List<MatchEvent>();
        private readonly ITickLedgerTap _tap;
        private readonly Func<int, int> _teamOf;
        private readonly Func<int, int> _playerOf;
        // Who stood in each pitch slot before this tick's records. The engine has already swapped the slot when it
        // publishes a substitution, so the player going off is known only from here.
        private readonly int[] _occupants;

        /// <param name="tap">The engine's event records of the current tick.</param>
        /// <param name="agentCount">Number of pitch slots.</param>
        /// <param name="teamOf">Side of a pitch slot.</param>
        /// <param name="playerOf">Player now in a pitch slot.</param>
        internal MatchEventLog(ITickLedgerTap tap, int agentCount, Func<int, int> teamOf, Func<int, int> playerOf)
        {
            _tap = tap ?? throw new ArgumentNullException(nameof(tap));
            _teamOf = teamOf ?? throw new ArgumentNullException(nameof(teamOf));
            _playerOf = playerOf ?? throw new ArgumentNullException(nameof(playerOf));
            _occupants = new int[agentCount];
            for (int i = 0; i < _occupants.Length; i++)
                _occupants[i] = playerOf(i);
        }

        /// <summary>Reads the records of <paramref name="tick"/>. Called once per completed tick, in order.</summary>
        internal void ObserveTick(ulong tick)
        {
            lock (_gate)
            {
                int count = _tap.RecordCount;
                for (int i = 0; i < count; i++)
                {
                    byte ordinal = _tap.RecordOrdinal(i);
                    if (ordinal == EventRegistry.GetOrdinal<GoalAwardedEvent>())
                        _events.Add(new MatchEvent(tick, MatchEventKind.Goal, _tap.ReadRecord<GoalAwardedEvent>(i).ScoringTeam));
                    else if (ordinal == EventRegistry.GetOrdinal<CardIssuedEvent>())
                    {
                        CardIssuedEvent card = _tap.ReadRecord<CardIssuedEvent>(i);
                        _events.Add(new MatchEvent(tick,
                            card.CardKind == MatchAnalyticsConstants.CardKindYellow ? MatchEventKind.YellowCard : MatchEventKind.SendingOff,
                            _teamOf(card.Recipient), _occupants[card.Recipient]));
                    }
                    else if (ordinal == EventRegistry.GetOrdinal<SubstitutionEvent>())
                    {
                        int slot = _tap.ReadRecord<SubstitutionEvent>(i).Outgoing;
                        int off = _occupants[slot];
                        _occupants[slot] = _playerOf(slot);
                        _events.Add(new MatchEvent(tick, MatchEventKind.Substitution, _teamOf(slot), _occupants[slot], off));
                    }
                }
            }
        }

        /// <summary>
        /// Appends the events after <paramref name="cursor"/> up to and including <paramref name="throughTick"/>, oldest
        /// first, and moves the cursor past them. Start with a cursor of 0. The match may be ahead of the frame on
        /// screen, so the caller passes that frame's tick.
        /// </summary>
        public void CopyNew(ref int cursor, ulong throughTick, List<MatchEvent> into)
        {
            lock (_gate)
                for (; cursor < _events.Count && _events[cursor].Tick <= throughTick; cursor++)
                    into.Add(_events[cursor]);
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-29 | —      | PR #607 review: the match timeline is recorded tick by tick. |
#endregion
