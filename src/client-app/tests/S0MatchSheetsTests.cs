// File:     src/client-app/tests/S0MatchSheetsTests.cs
// Created:  2026-12-28
// Modified: 2026-12-29 (events given with their own ticks)
// Modified (prior): 2026-12-28
// Author:   —
// Spec:     Interactive Unity client design §5-P5b, Code Standards #20
// Purpose:  Team sheets, formation places and match events for both sides, from real and altered frames.

using System;
using System.Linq;

using NUnit.Framework;
using UnityEngine;

using TacticalDirector.DeterministicSim;
using TacticalDirector.MatchClientCore;
using TacticalDirector.MatchEngine;
using TacticalDirector.MatchViewer;
using TacticalDirector.TacticalInstructions;
using TacticalDirector.UiFramework;

namespace TacticalDirector.ClientApp.Tests
{
    [TestFixture]
    public sealed class S0MatchSheetsTests
    {
        private sealed class Renderer : IMatchRendererBinding
        {
            public void Attach(MatchSession s, MatchIdentityContext i, ILiveFrameSource f, Action failed)
            {
            }

            public void Detach()
            {
            }
        }

        private static readonly MatchEvent[] NoEvents = Array.Empty<MatchEvent>();
        private ClientMatchCoordinator _shell;
        private S0MatchSheets _sheets;
        private LiveMatchFrame _frame;
        private MatchIdentityContext _identity;

        [SetUp]
        public void SetUp()
        {
            _shell = new ClientMatchCoordinator(new Renderer(), S0DemoFixture.CreateApproved());
            _shell.Flow.OpenTacticsSetup();
            _shell.StartMatchForTests();
            _shell.Session.TickOnce();
            _shell.Refresh(0f);
            Assert.IsTrue(_shell.Context.TryGetLatestFrame(out _frame));
            _identity = _shell.Context.Identity;
            _sheets = new S0MatchSheets(new S0TextFormatter());
        }

        [TearDown]
        public void TearDown() => _shell.Dispose();

        [TestCase(0)]
        [TestCase(1)]
        public void KickOffGivesBothSidesAnElevenABenchAndAShape(int team)
        {
            Assert.IsFalse(_sheets.IsReady);
            Assert.IsTrue(_sheets.Observe(in _frame, _identity, NoEvents));
            Assert.IsTrue(_sheets.IsReady);
            Assert.IsFalse(_sheets.Observe(in _frame, _identity, NoEvents), "the same players change nothing");
            Assert.AreEqual("4-4-2", _sheets.Formation(team));
            Assert.AreEqual(MatchEngineConstants.PLAYERS_PER_TEAM, _sheets.Lineup(team).Count);
            Assert.AreEqual("Goalkeeper", _sheets.Lineup(team)[0].Status);
            foreach (S0MatchSheets.PlayerRow row in _sheets.Lineup(team))
                Assert.Greater(row.Name.Length, 2);
            Assert.AreEqual(_identity.Bench(team, 0).LastName, _sheets.Bench(team)[0].Name.Substring(_identity.Bench(team, 0).FirstName.Length + 1));
            Assert.AreEqual("Available", _sheets.Bench(team)[0].Status);
            // Home keeps goal on the left and away on the right, as on the match pitch.
            float keeper = _sheets.Shape(team)[0].x, striker = _sheets.Shape(team)[10].x;
            Assert.IsTrue(team == 0 ? keeper < striker : keeper > striker);
            Assert.AreEqual(0, _sheets.Events.Count);
        }

        [Test]
        public void FormationsAreReadPerSide()
        {
            LiveMatchFrame frame = With(_frame.AgentCues, _frame.Score,
                new MatchFormationState(TacticFormation.F433, TacticFormation.F433, TacticFormation.F4231, TacticFormation.F4231));
            _sheets.Observe(in frame, _identity, NoEvents);
            Assert.AreEqual("4-3-3", _sheets.Formation(0));
            Assert.AreEqual("4-2-3-1", _sheets.Formation(1));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void GoalsCardsAndSubstitutionsAreListedNewestFirst(int team)
        {
            _sheets.Observe(in _frame, _identity, NoEvents);
            string side = team == 0 ? "Home" : "Away";
            int booked = Agent(team, 4), replaced = Agent(team, 6);
            int bookedId = _frame.AgentCues[booked].PlayerId, replacedId = _frame.AgentCues[replaced].PlayerId;
            int substituteId = _identity.Boot.BenchPlayerId(team, 2);
            string leaver = _sheets.Lineup(team)[6].Name;

            LiveAgentCue[] cues = Card(_frame.AgentCues, booked, 1, false);
            LiveMatchFrame yellow = With(cues, _frame.Score, _frame.Formations);
            Assert.IsTrue(_sheets.Observe(in yellow, _identity, new[] { new MatchEvent(At(12), MatchEventKind.Goal, team) }));
            Assert.AreEqual("Yellow card", _sheets.Lineup(team)[4].Status);

            // One refresh that covers a booking, a dismissal and the booked player's substitution, 40 minutes apart.
            cues = Card(cues, booked, 2, true);
            cues[replaced] = new LiveAgentCue(0, false, 2, false, substituteId);
            LiveMatchFrame late = With(cues, _frame.Score, _frame.Formations);
            Assert.IsTrue(_sheets.Observe(in late, _identity, new[]
            {
                new MatchEvent(At(30), MatchEventKind.YellowCard, team, replacedId),
                new MatchEvent(At(55), MatchEventKind.SendingOff, team, bookedId),
                new MatchEvent(At(70), MatchEventKind.Substitution, team, substituteId, replacedId)
            }));
            Assert.AreEqual("Sent off", _sheets.Lineup(team)[4].Status);
            Assert.IsTrue(_sheets.Lineup(team)[4].IsSentOff);

            string substitute = _identity.Bench(team, 2).FirstName + " " + _identity.Bench(team, 2).LastName;
            CollectionAssert.AreEqual(new[] { "70", "55", "30", "12" }, _sheets.Events.Select(row => row.Minute));
            Assert.AreEqual(side + ": " + substitute + " on for " + leaver, _sheets.Events[0].Text);
            StringAssert.EndsWith(" sent off", _sheets.Events[1].Text);
            Assert.AreEqual(side + ": yellow card for " + leaver, _sheets.Events[2].Text);
            Assert.AreEqual(side + ": goal", _sheets.Events[3].Text);
            Assert.AreEqual(substitute, _sheets.Lineup(team)[6].Name);
            Assert.AreEqual("Came on", _sheets.Lineup(team)[6].Status);
            Assert.AreEqual("Came on", _sheets.Bench(team)[2].Status);
            Assert.AreEqual("Available", _sheets.Bench(1 - team)[2].Status);

            _sheets.Clear();
            Assert.IsFalse(_sheets.IsReady);
            Assert.AreEqual(0, _sheets.Events.Count);
        }

        private static ulong At(int minute) => (ulong)minute * 60UL * DeterministicSimConstants.PHYSICS_TICK_HZ;

        private int Agent(int team, int row)
        {
            for (int i = 0; i < MatchEngineConstants.SQUAD_SIZE; i++)
                if (_identity.Roster.TeamId(i) == team && row-- == 0)
                    return i;
            throw new ArgumentOutOfRangeException(nameof(row));
        }

        private static LiveAgentCue[] Card(LiveAgentCue[] cues, int agent, int yellow, bool isSentOff)
        {
            var next = (LiveAgentCue[])cues.Clone();
            next[agent] = new LiveAgentCue(yellow, isSentOff, cues[agent].BenchSlot, cues[agent].IsGoalkeeper, cues[agent].PlayerId);
            return next;
        }

        private LiveMatchFrame With(LiveAgentCue[] cues, Scoreline score, MatchFormationState formations) => new LiveMatchFrame(
            _frame.Tick, default(Vector3), MatchEngineConstants.NO_POSSESSION, _frame.AgentPositions, cues,
            _frame.SubstitutionsUsed, score, false, MatchPeriod.FirstHalf, RestartBanner.None, null, formations);
    }
}
#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-28 | —      | Both sides' sheets, shapes and events. |
// | 1.1     | 2026-12-29 | —      | PR #607 review: several events in one refresh keep their order, minutes and players. |
#endregion
