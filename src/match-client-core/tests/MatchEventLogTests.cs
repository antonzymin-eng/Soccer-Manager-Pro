// File:     src/match-client-core/tests/MatchEventLogTests.cs
// Created:  2026-12-29
// Modified: 2026-12-29
// Author:   —
// Spec:     Interactive Unity client design §5-P5b, Event System #17 Appendix A, Code Standards #20
// Purpose:  The timeline keeps every event with its own tick and the player who was there at the time.

using System;
using System.Collections.Generic;

using NUnit.Framework;
using UnityEngine;

using TacticalDirector.EventSystem;
using TacticalDirector.MatchAnalytics;

namespace TacticalDirector.MatchClientCore.Tests
{
    [TestFixture]
    public sealed class MatchEventLogTests
    {
        private const int AGENTS = 22;

        private sealed class Tap : ITickLedgerTap
        {
            internal readonly List<(byte Ordinal, object Record)> Records = new List<(byte, object)>();
            public int RecordCount => Records.Count;
            public byte RecordOrdinal(int index) => Records[index].Ordinal;
            public T ReadRecord<T>(int index) where T : struct => (T)Records[index].Record;
            internal void Add<T>(T record) where T : struct => Records.Add((EventRegistry.GetOrdinal<T>(), record));
        }

        private Tap _tap;
        private int[] _players;
        private MatchEventLog _log;

        [SetUp]
        public void SetUp()
        {
            _tap = new Tap();
            _players = new int[AGENTS];
            for (int i = 0; i < AGENTS; i++)
                _players[i] = 100 + i;
            _log = new MatchEventLog(_tap, AGENTS, slot => slot < AGENTS / 2 ? 0 : 1, slot => _players[slot]);
        }

        private void Tick(ulong tick, params Action[] records)
        {
            _tap.Records.Clear();
            foreach (Action record in records)
                record();
            _log.ObserveTick(tick);
        }

        private Action Card(int slot, byte kind) => () => _tap.Add(new CardIssuedEvent(slot, kind, 0));

        // As in the engine: the slot already holds the new player when the record is published.
        private Action Substitute(int slot, int incoming) => () =>
        {
            _players[slot] = incoming;
            _tap.Add(new SubstitutionEvent(slot, AGENTS, (byte)(slot < AGENTS / 2 ? 0 : 1), 0));
        };

        private List<MatchEvent> Read(ref int cursor, ulong through)
        {
            var read = new List<MatchEvent>();
            _log.CopyNew(ref cursor, through, read);
            return read;
        }

        private static void AssertEvent(MatchEvent actual, ulong tick, MatchEventKind kind, int team, int player, int replaced)
        {
            Assert.AreEqual(tick, actual.Tick);
            Assert.AreEqual(kind, actual.Kind);
            Assert.AreEqual(team, actual.TeamId);
            Assert.AreEqual(player, actual.PlayerId);
            Assert.AreEqual(replaced, actual.ReplacedPlayerId);
        }

        [TestCase(4, 0, false)]
        [TestCase(15, 1, false)]
        [TestCase(4, 0, true)]
        [TestCase(15, 1, true)]
        public void ABookingAndASubstitutionOfTheSamePlayerAreBothKept(int slot, int team, bool isSameTick)
        {
            if (isSameTick)
                Tick(10, Card(slot, MatchAnalyticsConstants.CardKindYellow), Substitute(slot, 900));
            else
            {
                Tick(9, Card(slot, MatchAnalyticsConstants.CardKindYellow));
                Tick(10, Substitute(slot, 900));
            }

            Tick(11, Card(slot, MatchAnalyticsConstants.CardKindYellow));
            int cursor = 0;
            List<MatchEvent> events = Read(ref cursor, 11);
            Assert.AreEqual(3, events.Count);
            AssertEvent(events[0], isSameTick ? 10UL : 9UL, MatchEventKind.YellowCard, team, 100 + slot, MatchEvent.NO_PLAYER);
            AssertEvent(events[1], 10, MatchEventKind.Substitution, team, 900, 100 + slot);
            AssertEvent(events[2], 11, MatchEventKind.YellowCard, team, 900, MatchEvent.NO_PLAYER);
        }

        [Test]
        public void EveryCardKindAndAGoalAreRecorded()
        {
            Tick(1, Card(2, MatchAnalyticsConstants.CardKindRed), Card(12, MatchAnalyticsConstants.CardKindSecondYellow),
                () => _tap.Add(new GoalAwardedEvent(12, -1, 1, Vector3.zero)));
            int cursor = 0;
            List<MatchEvent> events = Read(ref cursor, 1);
            AssertEvent(events[0], 1, MatchEventKind.SendingOff, 0, 102, MatchEvent.NO_PLAYER);
            AssertEvent(events[1], 1, MatchEventKind.SendingOff, 1, 112, MatchEvent.NO_PLAYER);
            AssertEvent(events[2], 1, MatchEventKind.Goal, 1, MatchEvent.NO_PLAYER, MatchEvent.NO_PLAYER);
        }

        [Test]
        public void EventsAfterTheFrameOnScreenWaitForIt()
        {
            Tick(5, Card(1, MatchAnalyticsConstants.CardKindYellow));
            Tick(8, Card(2, MatchAnalyticsConstants.CardKindYellow));
            int cursor = 0;
            Assert.AreEqual(0, Read(ref cursor, 4).Count);
            Assert.AreEqual(5UL, Read(ref cursor, 7)[0].Tick);
            Assert.AreEqual(1, cursor);
            Assert.AreEqual(8UL, Read(ref cursor, 8)[0].Tick);
            Assert.AreEqual(0, Read(ref cursor, 100).Count);
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-29 | —      | PR #607 review: same-player events, card kinds, goals and reading up to a frame. |
#endregion
