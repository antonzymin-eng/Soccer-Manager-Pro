// File:     src/client-app/tests/S0ScreenPresentationTests.cs
// Created:  2026-10-08
// Modified: 2026-12-29 (events notice after an observer fault)
// Modified (prior): 2026-12-29 (match events after a late refresh)
// Modified (prior): 2026-12-28 (simulation start; bare shirt numbers)
// Modified (prior): 2026-10-29 (cancel/reopen substitution availability regression)
// Modified (prior): 2026-10-21
// Author:   —
// Spec:     S0 I-Q01–14/16/18, Code Standards #20
// Purpose:  Exercise real coordinator/session/driver and admitted content through the shipping presenter path.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
#if UNITY_5_3_OR_NEWER
using UnityEngine.TestTools.Constraints;
using UnityIs = UnityEngine.TestTools.Constraints.Is;
#endif
using TacticalDirector.MatchAnalytics;
using TacticalDirector.EventSystem;
using TacticalDirector.DeterministicSim;
using TacticalDirector.Localization;
using TacticalDirector.MatchClientCore;
using TacticalDirector.MatchEngine;
using TacticalDirector.MatchViewer;
using TacticalDirector.TacticalInstructions;
using TacticalDirector.UiFramework;

namespace TacticalDirector.ClientApp.Tests
{
    [TestFixture]
    public sealed class S0ScreenPresentationTests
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

        private ClientMatchCoordinator _shell;
        private S0ScreenPresenter _view;
        [SetUp]
        public void SetUp()
        {
            _shell = new ClientMatchCoordinator(new Renderer(), S0DemoFixture.CreateApproved());
            _view = new S0ScreenPresenter(_shell, new S0TextFormatter(), new S0PresentationConfiguration());
        }

        [TearDown]
        public void TearDown() => _shell.Dispose();
        private void Start()
        {
            _view.OpenSetup();
            _shell.StartMatchForTests();
            _view.Refresh();
        }

        private void Tick()
        {
            _shell.Session.TickOnce();
            _shell.Refresh(0f);
            _view.Refresh();
        }

        private void End()
        {
            EventBus.BeginTick((uint)_shell.Session.CurrentTick);
            EventBus.BeginPhase(PhaseId.Input);
            _shell.Session.TestOnly_Engine.TestOnly_CheckMatchFlowTransitions(MatchEngineConstants.MATCH_TICKS_TOTAL);
            Tick();
        }

        [Test]
        public void WaitingWithholdsScoreAndClockAndRefreshNeverAdvances()
        {
            Start();
            Assert.AreEqual("—", _view.Score);
            Assert.AreEqual("Clock awaiting first frame", _view.Clock);
            Assert.IsFalse(_view.CanPause);
            Assert.IsFalse(_view.CanChangeMentality);
            Assert.IsFalse(_view.CanReport);
            for (int i = 0; i < 10; i++)
                _view.Refresh();
            Assert.AreEqual(0UL, _shell.Session.CurrentTick);
            Tick();
            Assert.AreEqual("0 – 0", _view.Score);
            Assert.AreEqual("Minute 0", _view.Clock);
            Assert.IsTrue(_view.CanPause);
            Assert.IsTrue(_view.CanChangeMentality);
        }

        [Test]
        public void PitchInspectionReachesEveryDescriptionWithoutAdvancingOrQueuingCommands()
        {
            Start();
            Tick();
            ulong tick = _shell.Session.CurrentTick;
            var descriptions = new HashSet<string>();
            var markers = new int[MatchEngineConstants.SQUAD_SIZE];
            for (int i = 0; i < markers.Length; i++)
                markers[i] = i;
            int current = S0FocusNavigation.FirstAvailable(markers, _ => true);
            for (int i = 0; i < markers.Length; i++)
            {
                string description = _view.PitchPlayerDescription(current);
                StringAssert.Contains(current < MatchEngineConstants.PLAYERS_PER_TEAM ? "Home" : "Away", description);
                StringAssert.Contains("shirt", description);
                if (_view.Frame.AgentCues[current].IsGoalkeeper)
                    StringAssert.Contains("Goalkeeper", description);
                Assert.IsTrue(descriptions.Add(description), "every marker exposes its own identity");
                current = S0FocusNavigation.Move(markers, current, 1, _ => true);
            }
            Assert.AreEqual(0, current);
            Assert.AreEqual(tick, _shell.Session.CurrentTick);
            Assert.AreEqual(0, _shell.Session.Commands.Count);
            Assert.AreEqual(S0ScreenPresenter.DialogKind.None, _view.Dialog);
        }

        [Test]
        public void RefreshWithSettledCommandHistoryDoesNotAllocateOnUnchangedFrames()
        {
            Start();
            Tick();
            _view.OpenMentality();
            _view.SelectRequestedMentality(Mentality.Positive);
            _view.SubmitMentality();
            Tick();
            _view.Refresh();
#if UNITY_5_3_OR_NEWER
            // Use the native GC recorder; Mono's managed byte counter is not the Editor oracle.
            TestDelegate control = () => GC.KeepAlive(new byte[1024]);
            Assert.That(control, UnityIs.AllocatingGCMemory(),
                "Unity allocation recorder must detect a known live allocation.");
            TestDelegate refresh = () =>
            {
                for (int i = 0; i < 1000; i++)
                    _view.Refresh();
            };
            refresh(); // warm delegate invocation before native recording
            Assert.That(refresh, UnityIs.Not.AllocatingGCMemory());
#else
            // A stubbed/unsupported runtime counter must never certify the zero-allocation assertion.
            long controlBefore = GC.GetAllocatedBytesForCurrentThread();
            byte[] control = new byte[1024];
            long controlBytes = GC.GetAllocatedBytesForCurrentThread() - controlBefore;
            GC.KeepAlive(control);
            Assert.Greater(controlBytes, 0L, "Allocation counter must detect a known live allocation on this runtime.");
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 1000; i++)
                _view.Refresh();
            long bytes = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.AreEqual(0, bytes);
#endif
        }

        [Test]
        public void OrdinaryAcceptedFramesDoNotInvalidateStructuralBindings()
        {
            Start();
            Tick();
            int revision = _view.Revision;
            ulong tick = _view.Frame.Tick;
            Tick();
            Assert.Greater(_view.Frame.Tick, tick);
            Assert.AreEqual(revision, _view.Revision);
            _view.OpenMentality();
            Assert.Greater(_view.Revision, revision);
            revision = _view.Revision;
            Tick();
            Assert.AreEqual(revision, _view.Revision, "an open draft retains bindings on ordinary frames");
            End();
            Assert.Greater(_view.Revision, revision);
            Assert.IsTrue(_view.CanReport);
        }

        [Test]
        public void DraftCancelDoesNotDispatchAndSetupReentryIsBalanced()
        {
            _view.OpenSetup();
            _view.SelectSetupMentality(Mentality.Attacking);
            _view.SelectSetupMarkingScheme(MarkingScheme.Zonal);
            _view.CancelSetup();
            _view.OpenSetup();
            Assert.AreEqual(Mentality.Balanced, _shell.DraftMentality);
            Assert.AreEqual(MarkingScheme.Mixed, _view.SetupMarkingScheme);
            Assert.IsFalse(_shell.HasMatch);
            _shell.StartMatchForTests();
            Tick();
            _view.OpenMentality();
            _view.SelectRequestedMentality(Mentality.Defensive);
            _view.CancelDialog();
            Assert.AreEqual(0, _shell.Session.Commands.Count);
            Assert.AreEqual(Mentality.Balanced, _view.CurrentMentality);
        }

        [Test]
        public void SetupMarkingScheme_RejectsAnUndefinedValueAndKeepsTheDraft()
        {
            _view.OpenSetup();
            _view.SelectSetupMarkingScheme(MarkingScheme.Zonal);

            Assert.Throws<ArgumentOutOfRangeException>(() => _view.SelectSetupMarkingScheme((MarkingScheme)99));
            Assert.AreEqual(MarkingScheme.Zonal, _view.SetupMarkingScheme);
        }

        [TestCase(MarkingScheme.Zonal)]
        [TestCase(MarkingScheme.ManOriented)]
        public void SetupMarkingScheme_ReachesTheHomeEngineTactic(MarkingScheme scheme)
        {
            _view.OpenSetup();
            Assert.AreEqual(MarkingScheme.Mixed, _view.SetupMarkingScheme);
            _view.SelectSetupMarkingScheme(scheme);
            Assert.AreEqual(scheme, _view.SetupMarkingScheme);

            Assert.IsTrue(_shell.StartMatchForTests());
            for (int tick = 0; tick < DeterministicSimConstants.AI_PHASE_STRIDE; tick++)
                Tick();

            Assert.AreEqual(scheme, _shell.Session.TestOnly_Engine.TestOnly_ActiveMarkingScheme(0));
            Assert.AreEqual(MarkingScheme.Mixed, _shell.Session.TestOnly_Engine.TestOnly_ActiveMarkingScheme(1));
        }

        [Test]
        public void PausedDistinctRequestsStayPendingThenSettleWithoutReusingOldEvidence()
        {
            Start();
            Tick();
            _view.TogglePause();
            _view.OpenMentality();
            _view.SelectRequestedMentality(Mentality.Attacking);
            ClientChangeRecord first = _view.SubmitMentality();
            _view.OpenSubstitution();
            _view.SelectOutgoing(_view.Outgoing[0].Index);
            _view.SelectIncoming(_view.Incoming[0].Index);
            ClientChangeRecord sub = _view.SubmitSubstitution();
            ulong tick = _shell.Session.CurrentTick;
            _view.Refresh();
            _view.Refresh();
            Assert.AreEqual(tick, _shell.Session.CurrentTick);
            Assert.AreEqual(2, _shell.Session.Commands.Count);
            Assert.AreEqual(ClientChangeStatus.Pending, first.Status);
            Assert.AreEqual(ClientChangeStatus.Pending, sub.Status);
            Assert.AreEqual(Mentality.Balanced, _view.CurrentMentality);
            StringAssert.Contains("resume", _view.Feedback[0]);
            Assert.IsFalse(_view.CanChangeMentality);
            Assert.IsFalse(_view.CanSubstitute);
            _view.TogglePause();
            Tick();
            Assert.AreEqual(ClientChangeStatus.Applied, first.Status);
            Assert.AreEqual(ClientChangeStatus.Pending, sub.Status,
                "Acceptance is not execution: the player must wait for a stoppage.");
            _shell.Session.TestOnly_Engine.TestOnly_ApplyRestart(new Vector2(52.5f, 34f), 0);
            Tick();
            Assert.AreEqual(ClientChangeStatus.Applied, sub.Status);
            Assert.AreEqual(Mentality.Attacking, _view.CurrentMentality);
            _view.OpenMentality();
            _view.SelectRequestedMentality(Mentality.Attacking);
            ClientChangeRecord second = _view.SubmitMentality();
            Assert.AreEqual(ClientChangeStatus.Pending, second.Status);
            _view.Refresh();
            Assert.AreEqual(ClientChangeStatus.Pending, second.Status);
            Tick();
            Assert.AreEqual(ClientChangeStatus.Applied, second.Status);
            Assert.AreEqual(3, _view.Feedback.Count);
            StringAssert.Contains(sub.Outgoing.FirstName, _view.Feedback[1]);
            StringAssert.Contains(sub.Incoming.FirstName, _view.Feedback[1]);
        }

        [Test]
        public void AcceptedPendingSubstitutionRemovesBothPlayersFromLaterChoices()
        {
            // PR #505 review: an accepted request changes no roster cue until its stoppage, so the
            // choice lists must also follow the reservations, or a second order could name the same
            // outgoing player or bench player again.
            Start();
            Tick();
            _view.OpenSubstitution();
            int outCount = _view.Outgoing.Count;
            int inCount = _view.Incoming.Count;
            int outSlot = _view.Outgoing[0].Index;
            int bench = _view.Incoming[0].Index;
            _view.SelectOutgoing(outSlot);
            _view.SelectIncoming(bench);
            ClientChangeRecord sub = _view.SubmitSubstitution();
            Assert.IsNotNull(sub);
            Tick();
            Assert.AreEqual(ClientChangeStatus.Pending, sub.Status, "precondition: accepted, not executed");
            Assert.AreEqual(1, _shell.Session.TestOnly_Engine.PendingSubstitutionCount, "precondition: queued in the engine");
            Assert.IsTrue(_view.CanSubstitute, "a second order may be made while the first waits");

            _view.OpenSubstitution();
            Assert.AreEqual(outCount - 1, _view.Outgoing.Count);
            Assert.AreEqual(inCount - 1, _view.Incoming.Count);
            foreach (S0ScreenPresenter.PlayerChoice c in _view.Outgoing)
                Assert.AreNotEqual(outSlot, c.Index, "the reserved outgoing player is not offered again");
            foreach (S0ScreenPresenter.PlayerChoice c in _view.Incoming)
                Assert.AreNotEqual(bench, c.Index, "the reserved bench player is not offered again");
            Assert.Throws<ArgumentException>(() => _view.SelectOutgoing(outSlot));
            Assert.Throws<ArgumentException>(() => _view.SelectIncoming(bench));
        }

        [Test]
        public void ASimulationStartsWithoutThePitchAtTheFastestSpeedAndCanBeWatched()
        {
            _view.OpenSetup();
            _view.StartSimulation();
            _shell.Session.Streamer.Pause();
            Assert.AreEqual(ClientScreens.MatchView, _view.Screen);
            Assert.IsFalse(_view.IsWatching);
            Assert.AreEqual(PlaybackSpeedLadder.MultiplierAt(PlaybackSpeedLadder.FastestIndex), _shell.Session.Streamer.SpeedMultiplier);
            _view.SetWatching(true);
            Assert.IsTrue(_view.IsWatching);
            Assert.AreEqual(PlaybackSpeedLadder.MultiplierAt(PlaybackSpeedLadder.FastestIndex), _shell.Session.Streamer.SpeedMultiplier, "watching does not change the speed");
        }

        [Test]
        public void FullTimeSettlesOnlyUnmatchedRequestsKeepsTheViewAndRequiresExplicitReport()
        {
            Start();
            Tick();
            _view.SetWatching(false);
            _view.OpenMentality();
            ClientChangeRecord pending = _view.SubmitMentality();
            End();
            Assert.AreEqual(ClientChangeStatus.NotApplied, pending.Status);
            Assert.IsFalse(_view.IsWatching, "full time does not bring the pitch back");
            Assert.AreEqual("", _view.StatisticsNotice);
            Assert.IsFalse(_view.CanPause);
            Assert.IsFalse(_view.CanChangeMentality);
            Assert.IsTrue(_view.CanReport);
            Assert.AreEqual(ClientScreens.MatchView, _view.Screen);
            _view.ShowReport();
            Assert.AreEqual(ClientScreens.PostMatchReport, _view.Screen);
            _view.ReturnToMenu();
            Assert.IsFalse(_shell.HasMatch);
            Assert.AreEqual(0, _view.Feedback.Count);
            Assert.IsTrue(_view.IsWatching, "each match starts on the pitch");
            Start();
            Tick();
            Assert.AreEqual(0, _view.Feedback.Count);
            Assert.AreEqual(Mentality.Balanced, _view.CurrentMentality);
        }

        [Test]
        public void AppliedBeforeWhistleStaysAppliedAndChoiceHistoryDoesNotChange()
        {
            Start();
            Tick();
            _view.OpenMentality();
            _view.SelectRequestedMentality(Mentality.Positive);
            ClientChangeRecord request = _view.SubmitMentality();
            Tick();
            End();
            Assert.AreEqual(ClientChangeStatus.Applied, request.Status);
            StringAssert.Contains("Applied", _view.Feedback[0]);
        }

        [Test]
        public void KeeperAndBenchChoicesUseAuthoredIdentityAndStalePairSendsNothing()
        {
            Start();
            Tick();
            Assert.AreEqual(MatchEngineConstants.PLAYERS_PER_TEAM, _view.Outgoing.Count);
            Assert.AreEqual(MatchEngineConstants.SUBSTITUTES_PER_TEAM, _view.Incoming.Count);
            Assert.That(_view.Outgoing[0].Label, Does.Contain("shirt"));
            bool keeper = false;
            foreach (var c in _view.Outgoing)
                keeper |= c.Label.Contains("goalkeeper");
            Assert.IsTrue(keeper);
            _view.OpenSubstitution();
            _view.SelectOutgoing(_view.Outgoing[0].Index);
            _view.SelectIncoming(_view.Incoming[0].Index);
            // An accepted replacement invalidates a previously staged slot/identity pair.
            _shell.Session.TestOnly_Engine.SubstitutePlayer(0, _view.SelectedOutgoing, _view.SelectedIncoming, SubstitutionReason.Tactical);
            Tick();
            Assert.IsNull(_view.SubmitSubstitution());
            Assert.AreEqual(0, _shell.Session.Commands.Count);
            StringAssert.Contains("no longer available", _view.ChoiceNotice);
            Assert.AreEqual(MatchEngineConstants.SUBSTITUTES_PER_TEAM - 1, _view.Incoming.Count);
        }

        [Test]
        public void PlaybackLadderClampsAndPausePreservesSelectedRung()
        {
            Start();
            Tick();
            Assert.IsFalse(_view.CanSlower);
            for (int i = 0; i < 8; i++)
                _view.Faster();
            Assert.IsFalse(_view.CanFaster);
            StringAssert.Contains("10×", _view.Speed);
            _view.TogglePause();
            StringAssert.Contains("Paused", _view.Speed);
            _view.TogglePause();
            StringAssert.Contains("10×", _view.Speed);
            for (int i = 0; i < 8; i++)
                _view.Slower();
            Assert.IsFalse(_view.CanSlower);
            StringAssert.Contains("1×", _view.Speed);
        }

        [Test]
        public void StatisticsUseOneRealPublicationAndDoNotOfferUnavailableXgOrShots()
        {
            Start();
            Tick();
            Assert.IsTrue(_view.HasStatistics);
            Assert.AreEqual(11, _view.Statistics.Count);
            bool substitutions = false;
            foreach (var row in _view.Statistics)
            {
                Assert.AreNotEqual("Shots", row.Label);
                Assert.AreNotEqual("Expected goals (xG)", row.Label);
                substitutions |= row.Label == "Substitutions";
            }

            Assert.IsTrue(substitutions);
            ulong tick = _shell.Session.CurrentTick;
            _view.SetWatching(false);
            _view.SetWatching(true);
            Assert.AreEqual(tick, _shell.Session.CurrentTick);
        }

        private sealed class FaultingSample : IWorldStateSample
        {
            private readonly IWorldStateSample _inner;
            internal FaultingSample(IWorldStateSample inner)
            {
                _inner = inner;
            }

            public Vector2 BallPosition => throw new ArgumentException("controlled observer failure");
            public int AgentCount => _inner.AgentCount;

            public Vector2 AgentPosition(int i) => _inner.AgentPosition(i);
            public int AgentTeamId(int i) => _inner.AgentTeamId(i);
            public bool AgentIsActive(int i) => _inner.AgentIsActive(i);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void ActualObserverFaultKeepsScoreAndReportUsableWithInitiallyHiddenPartials(bool beforeFirst)
        {
            Start();
            if (!beforeFirst)
                Tick();
            SessionMatchAnalytics analytics = _shell.Context.Analytics;
            FieldInfo sample = typeof(SessionMatchAnalytics).GetField("_sample", BindingFlags.Instance | BindingFlags.NonPublic);
            sample.SetValue(analytics, new FaultingSample((IWorldStateSample)sample.GetValue(analytics)));
            Tick();
            Assert.IsTrue(_view.IsStatisticsIncomplete);
            StringAssert.Contains("incomplete", _view.StatisticsNotice);
            Assert.IsTrue(_view.CanPause);
            ulong previous = _view.Frame.Tick;
            Tick();
            Assert.Greater(_view.Frame.Tick, previous);
            Assert.AreEqual(!beforeFirst, _view.HasStatistics);
            End();
            _view.ShowReport();
            Assert.IsFalse(_view.IsPartialReportOpen);
            StringAssert.Contains("Final score remains available", _view.StatisticsNotice);
            _view.TogglePartialReport();
            Assert.AreEqual(!beforeFirst, _view.IsPartialReportOpen);
            _view.ReturnToMenu();
            Assert.AreEqual(ClientScreens.MainMenu, _view.Screen);
        }

        [Test]
        public void MatchEventsSayWhenTheyStoppedAfterAnObserverFault()
        {
            Start();
            while (S0ScreenPresenter.Minute(_shell.Session.CurrentTick) < 1)
                _shell.Session.TickOnce();
            Tick();
            Assert.AreEqual("", _view.EventsNotice, "a healthy list needs no notice.");
            SessionMatchAnalytics analytics = _shell.Context.Analytics;
            FieldInfo sample = typeof(SessionMatchAnalytics).GetField("_sample", BindingFlags.Instance | BindingFlags.NonPublic);
            sample.SetValue(analytics, new FaultingSample((IWorldStateSample)sample.GetValue(analytics)));
            Tick();
            int listed = _view.Sheets.Events.Count;
            const string expected = "Match events stopped at minute 1. Later goals, cards and substitutions are not listed.";
            Assert.AreEqual(expected, _view.EventsNotice);

            int slot = HomeOutfieldSlot(HomeKeeperSlot());
            _shell.Session.TestOnly_Engine.SubstitutePlayer(0, slot, 2, SubstitutionReason.Tactical);
            while (S0ScreenPresenter.Minute(_shell.Session.CurrentTick) < 2)
                _shell.Session.TickOnce();
            Tick();
            Assert.IsTrue(_view.Frame.AgentCues[slot].IsSubstitute, "precondition: the change is on the pitch.");
            Assert.AreEqual(listed, _view.Sheets.Events.Count, "precondition: the list has stopped.");
            Assert.AreEqual(expected, _view.EventsNotice, "the cutoff stays where the list ended.");
            End();
            Assert.AreEqual(expected, _view.EventsNotice);
            _view.ShowReport();
            _view.ReturnToMenu();
            Assert.AreEqual("", _view.EventsNotice, "the next match starts without it.");
        }

        private int HomeKeeperSlot()
        {
            for (int i = 0; i < _view.Frame.AgentCues.Count; i++)
                if (_shell.Context.Identity.Roster.TeamId(i) == 0 && _view.Frame.AgentCues[i].IsGoalkeeper)
                    return i;
            Assert.Fail("No home keeper.");
            return -1;
        }

        private int HomeOutfieldSlot(int keeper)
        {
            foreach (S0ScreenPresenter.PlayerChoice c in _view.Outgoing)
                if (c.Index != keeper)
                    return c.Index;
            Assert.Fail("No home outfield player.");
            return -1;
        }

        private bool BenchIsKeeper(int bench) => _shell.Fixture.IsAuthoredGoalkeeper(_shell.Context.Identity.Bench(0, bench).PlayerId);

        [Test]
        public void GoalkeeperMismatchedBenchChoicesAreListedButUnavailableWithReason()
        {
            // Gate J J-01: the engine always refuses a keeper/outfield pair (GoalkeeperRoleMismatch)
            // while the team has a keeper on the pitch, so the chooser greys those choices out.
            Start();
            Tick();
            _view.OpenSubstitution();
            int keeper = HomeKeeperSlot();
            int outfield = HomeOutfieldSlot(keeper);
            int benchKeeper = -1, benchOutfield = -1;
            foreach (S0ScreenPresenter.PlayerChoice c in _view.Incoming)
            {
                Assert.IsTrue(c.IsAvailable, "nothing is greyed out before an outgoing player is chosen");
                if (BenchIsKeeper(c.Index)) benchKeeper = c.Index; else if (benchOutfield < 0) benchOutfield = c.Index;
            }
            Assert.GreaterOrEqual(benchKeeper, 0, "precondition: the demo bench has a keeper");

            _view.SelectOutgoing(keeper);
            foreach (S0ScreenPresenter.PlayerChoice c in _view.Incoming)
            {
                Assert.AreEqual(BenchIsKeeper(c.Index), c.IsAvailable);
                if (!c.IsAvailable)
                    Assert.AreEqual("Unavailable — a goalkeeper can only be replaced by a goalkeeper.", c.UnavailableReason);
            }
            Assert.Throws<ArgumentException>(() => _view.SelectIncoming(benchOutfield));
            _view.SelectIncoming(benchKeeper);
            Assert.IsTrue(_view.CanSubmitSubstitution);

            // Switching to an outfield player clears the now-illegal keeper choice.
            _view.SelectOutgoing(outfield);
            Assert.AreEqual(-1, _view.SelectedIncoming);
            Assert.IsFalse(_view.CanSubmitSubstitution);
            foreach (S0ScreenPresenter.PlayerChoice c in _view.Incoming)
            {
                Assert.AreEqual(!BenchIsKeeper(c.Index), c.IsAvailable);
                if (!c.IsAvailable)
                    Assert.AreEqual("Unavailable — a goalkeeper can only come on for the goalkeeper.", c.UnavailableReason);
            }
            Assert.AreEqual(0, _shell.Session.Commands.Count, "greying out sends nothing");
        }

        [Test]
        public void ReopeningSubstitutionAfterCancelGreysNothingBeforeAnOutgoingPick()
        {
            // A cancelled keeper draft must not leave its keeper-specific reasons on the bench:
            // the reopened dialog has no outgoing player, so every bench choice is available.
            Start();
            Tick();
            _view.OpenSubstitution();
            _view.SelectOutgoing(HomeKeeperSlot());
            _view.CancelDialog();
            _view.OpenSubstitution();
            Assert.AreEqual(-1, _view.SelectedOutgoing);
            foreach (S0ScreenPresenter.PlayerChoice c in _view.Incoming)
            {
                Assert.IsTrue(c.IsAvailable, "nothing is greyed out before an outgoing player is chosen");
                Assert.AreEqual("", c.UnavailableReason);
            }
        }

        [Test]
        public void BenchKeeperMayReplaceAnOutfieldPlayerAfterTheKeeperIsSentOff()
        {
            // The engine's keeper fallback: with no keeper on the pitch, a bench keeper may come on
            // for an outfield player. The chooser must offer that pair, and the engine must accept it.
            Start();
            Tick();
            int keeper = HomeKeeperSlot();
            _shell.Session.TestOnly_Engine.TestOnly_SetIsSentOff(keeper, true);
            Tick();
            _view.OpenSubstitution();
            foreach (S0ScreenPresenter.PlayerChoice c in _view.Outgoing)
                Assert.AreNotEqual(keeper, c.Index, "a sent-off keeper is not offered");
            int outfield = _view.Outgoing[0].Index;
            _view.SelectOutgoing(outfield);
            int benchKeeper = -1;
            foreach (S0ScreenPresenter.PlayerChoice c in _view.Incoming)
            {
                Assert.IsTrue(c.IsAvailable, "every bench player may replace an outfield player now");
                if (BenchIsKeeper(c.Index)) benchKeeper = c.Index;
            }
            _view.SelectIncoming(benchKeeper);
            ClientChangeRecord request = _view.SubmitSubstitution();
            Tick();
            Assert.AreNotEqual(ClientChangeStatus.Refused, request.Status, "the engine admits the fallback");
        }

        [Test]
        public void RealDrainRefusalShowsGenericPersistentOutcomeAndNoPredictedReplacement()
        {
            Start();
            Tick();
            _view.OpenSubstitution();
            _view.SelectOutgoing(_view.Outgoing[0].Index);
            _view.SelectIncoming(_view.Incoming[0].Index);
            ClientChangeRecord request = _view.SubmitSubstitution();
            // The accepted frame was legal at Submit; the engine now owns a different legal state.
            _shell.Session.TestOnly_Engine.SubstitutePlayer(0, request.Command.OutSlotIndex, request.Command.BenchIndex, SubstitutionReason.Tactical);
            Tick();
            Assert.AreEqual(ClientChangeStatus.Refused, request.Status);
            StringAssert.Contains("Refused", _view.Feedback[0]);
            // Gate J J-02: the engine-typed reason (OutgoingAlreadyReplaced) is named, not inferred.
            Assert.AreEqual(SubstitutionRequestStatus.OutgoingAlreadyReplaced, request.RefusalReason);
            StringAssert.Contains("one of these players is no longer available", _view.Feedback[0]);
            Assert.IsFalse(_view.Feedback[0].Contains("private"));
            _view.Refresh();
            StringAssert.Contains(request.Outgoing.FirstName, _view.Feedback[0]);
        }

        [Test]
        public void MatchEventsKeepTheirOwnMinuteWhenTheScreenRefreshesLate()
        {
            Start();
            Tick();
            int slot = 0;
            while (_shell.Context.Identity.Roster.TeamId(slot) != 0 || _view.Frame.AgentCues[slot].IsGoalkeeper)
                slot++;
            string off = _view.Sheets.Lineup(0)[slot].Name;
            _shell.Session.TestOnly_Engine.SubstitutePlayer(0, slot, 2, SubstitutionReason.Tactical);
            // Over a minute of match before the next look at it.
            while (S0ScreenPresenter.Minute(_shell.Session.CurrentTick) < 1)
                _shell.Session.TickOnce();
            Tick();
            Assert.AreEqual("1", new string(_view.Clock.Where(char.IsDigit).ToArray()), "precondition: the screen is a minute on.");
            MatchPlayerIdentity on = _shell.Context.Identity.Bench(0, 2);
            string expected = "Home: " + on.FirstName + " " + on.LastName + " on for " + off;
            S0MatchSheets.EventRow row = _view.Sheets.Events.Single(e => e.Text == expected);
            Assert.AreEqual("0", row.Minute);
        }

        private ClientChangeRecord SubmitFirstLegalSubstitution()
        {
            _view.OpenSubstitution();
            _view.SelectOutgoing(_view.Outgoing[0].Index);
            _view.SelectIncoming(_view.Incoming[0].Index);
            ClientChangeRecord sub = _view.SubmitSubstitution();
            Assert.IsNotNull(sub);
            return sub;
        }

        [Test]
        public void SubstitutionReadsPendingThenAcceptedThenAppliedRunningAndPaused()
        {
            Start();
            Tick();
            ClientChangeRecord sub = SubmitFirstLegalSubstitution();
            _view.Refresh();
            StringAssert.StartsWith("Pending — ", _view.Feedback[0], "not yet handled by the engine");
            StringAssert.EndsWith("waiting to be applied.", _view.Feedback[0]);

            Tick();
            Assert.AreEqual(1, _shell.Session.TestOnly_Engine.PendingSubstitutionCount, "precondition: queued, not executed");
            StringAssert.StartsWith("Accepted — ", _view.Feedback[0]);
            StringAssert.EndsWith("waiting for the next eligible stoppage.", _view.Feedback[0]);
            Assert.AreEqual(ClientChangeStatus.Pending, _view.FeedbackStatus[0], "accepted keeps the unresolved styling");

            _view.TogglePause();
            _view.Refresh();
            StringAssert.StartsWith("Accepted — ", _view.Feedback[0]);
            StringAssert.EndsWith("resume to continue.", _view.Feedback[0]);
            _view.TogglePause();
            _view.Refresh();
            StringAssert.EndsWith("waiting for the next eligible stoppage.", _view.Feedback[0]);

            _shell.Session.TestOnly_Engine.TestOnly_ApplyRestart(new Vector2(52.5f, 34f), 0);
            Tick();
            Assert.AreEqual(ClientChangeStatus.Applied, sub.Status);
            StringAssert.StartsWith("Applied — ", _view.Feedback[0]);
        }

        [Test]
        public void SubstitutionStillWaitingAtFullTimeSaysTheMatchEnded()
        {
            Start();
            // Half-time is itself a stoppage: End() from the first half would cross it and make the change.
            EventBus.BeginTick((uint)_shell.Session.CurrentTick);
            EventBus.BeginPhase(PhaseId.Input);
            _shell.Session.TestOnly_Engine.TestOnly_CheckMatchFlowTransitions(MatchEngineConstants.HALF_TIME_BOUNDARY_TICK);
            Tick();
            ClientChangeRecord sub = SubmitFirstLegalSubstitution();
            Tick();
            Assert.AreEqual(1, _shell.Session.TestOnly_Engine.PendingSubstitutionCount, "precondition: queued, not executed");
            End();
            Assert.AreEqual(ClientChangeStatus.NotApplied, sub.Status);
            StringAssert.StartsWith("Not applied — ", _view.Feedback[0]);
            StringAssert.EndsWith("; the match ended before it could apply.", _view.Feedback[0]);
            StringAssert.Contains(sub.Outgoing.LastName, _view.Feedback[0]);
        }

        [Test]
        public void SubstitutionCancelledByADismissalNamesTheSentOffPlayerAndKeepsItAtFullTime()
        {
            Start();
            Tick();
            ClientChangeRecord sub = SubmitFirstLegalSubstitution();
            Tick();
            _shell.Session.TestOnly_Engine.TestOnly_SetIsSentOff(sub.Command.OutSlotIndex, true);
            Tick();
            Assert.AreEqual(ClientChangeStatus.NotApplied, sub.Status);
            StringAssert.EndsWith("; the outgoing player was sent off.", _view.Feedback[0]);
            End();
            StringAssert.EndsWith("; the outgoing player was sent off.", _view.Feedback[0]);
        }

        [TestCase(0UL, 0)]
        [TestCase(3599UL, 0)]
        [TestCase(3600UL, 1)]
        [TestCase(324000UL, 90)]
        public void ClockUsesPhysicsTicks(ulong tick, int minute) => Assert.AreEqual(minute, S0ScreenPresenter.Minute(tick));
        [Test]
        public void AllMentalitiesHaveLabelsAndEffects()
        {
            Assert.AreEqual(7, S0ScreenPresenter.Mentalities.Count);
            foreach (Mentality m in S0ScreenPresenter.Mentalities)
                StringAssert.Contains("line", _view.MentalityChoice(m));
        }
    }
}
#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-10-08 | —      | Real composed screen and driver scenarios; no Unity visual claim. |
// | 1.1     | 2026-10-08 | —      | Reproduce structural invalidation and unchanged-frame allocations after command settlement. |
// | 1.2     | 2026-10-08 | —      | Known-allocation control rejects an always-zero runtime counter before measuring the unchanged path. |
// | 1.3     | 2026-10-08 | —      | Editor uses native allocation constraint with a positive control; Linux retains the checked byte counter. |
// | 1.4     | 2026-10-08 | —      | Composed read-only pitch inspection reaches all 22 current player descriptions without ticking or dispatching. |
// | 1.5     | 2026-10-15 | —      | Match Flow §6 (PR #505): the substitution stays Pending after acceptance and settles only after a restart executes it. |
// | 1.6     | 2026-10-15 | —      | PR #505 review: after an accepted, unexecuted substitution, a second dialog offers neither the reserved outgoing player nor the reserved bench player, through the presenter. Failed before the fix. |
// | 1.7     | 2026-10-21 | —      | Gate J J-01: goalkeeper-mismatched bench choices are listed but unavailable with a reason, and the keeper fallback after a sent-off keeper is offered and accepted. J-02: a real-drain refusal names its engine-typed reason. |
// | 1.8     | 2026-10-29 | —      | PR #518 review (P2): after a goalkeeper outgoing pick is cancelled, the reopened dialog greys out no bench choice. Failed before the fix. |
// | 1.9     | 2026-12-23 | —      | substitution-outcome-copy: a composed match shows pending, accepted (running and paused), applied, ended at full time and cancelled by a dismissal as different text. |
// | 1.10 | 2026-12-28 | — | A simulation starts without the pitch at the fastest speed and can be watched; statistics open state removed. |
// | 1.11 | 2026-12-29 | — | PR #607 review: a substitution keeps its own minute when the screen refreshes a minute later. |
// | 1.12 | 2026-12-29 | — | PR #607 second review: after an observer fault the events notice names the cutoff and the next match starts without it. |
#endregion
