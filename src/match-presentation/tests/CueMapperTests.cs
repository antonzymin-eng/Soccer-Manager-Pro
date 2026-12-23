// File:     src/match-presentation/tests/CueMapperTests.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Match Presentation Depth #48 §5, Code Standards #20
// Purpose:  FM-MP-04: every event kind maps to its cue, bad ids are refused at the mapper even
//           with the no-op sink, and a disabled mapper does nothing.

using System;
using System.Collections.Generic;

using NUnit.Framework;

using TacticalDirector.BallPhysics;
using TacticalDirector.EventSystem;

using UnityEngine;

namespace TacticalDirector.MatchPresentation.Tests
{
    [TestFixture]
    internal sealed class CueMapperTests
    {
        private const int NoAgent = MatchPresentationConstants.MP_NO_SUBJECT;
        private const int NoTeam = MatchPresentationConstants.MP_NO_TEAM;
        private static readonly Vector3 s_spot = new Vector3(94f, 20f, 0.5f);

        [TestCase(0)]
        [TestCase(1)]
        public void Goal_CarriesTheScoringTeam_ForEitherSide(int team)
        {
            var goal = new GoalAwardedEvent(9, 10, (byte)team, s_spot);
            AssertCue(Single(m => m.MapCue(500, goal)), CueId.GoalScored, 500, team, 9, true);
        }

        [Test]
        public void Goal_WithNoKnownScorer_IsStillACue()
        {
            var goal = new GoalAwardedEvent(-1, -1, 1, s_spot);
            AssertCue(Single(m => m.MapCue(1, goal)), CueId.GoalScored, 1, 1, NoAgent, true);
        }

        [Test]
        public void Foul_NamesTheOffender_AndNoTeam()
        {
            var foul = new FoulCommittedEvent(4, 15, s_spot, 0);
            AssertCue(Single(m => m.MapCue(2, foul)), CueId.FoulCalled, 2, NoTeam, 4, true);
        }

        [TestCase(0, 9)]
        [TestCase(1, 20)]
        public void Offside_CarriesTheOffendingTeam_ForEitherSide(int team, int agent)
        {
            var offside = new OffsideCalledEvent(agent, (byte)team, s_spot);
            AssertCue(Single(m => m.MapCue(3, offside)), CueId.OffsideCalled, 3, team, agent, true);
        }

        [TestCase(EventSystemConstants.CARD_KIND_YELLOW)]
        [TestCase(EventSystemConstants.CARD_KIND_RED)]
        [TestCase(EventSystemConstants.CARD_KIND_SECOND_YELLOW)]
        public void EveryCardKind_IsOneCue(byte kind)
        {
            var card = new CardIssuedEvent(6, kind, 0xFFFF);
            AssertCue(Single(m => m.MapCue(4, card)), CueId.CardShown, 4, NoTeam, 6, false);
        }

        [TestCase(RestartAwardedEvent.INDIRECT_FREE_KICK)]
        [TestCase(RestartAwardedEvent.DIRECT_FREE_KICK)]
        public void KeeperOffenceRestart_IsACue(byte kind)
        {
            var restart = new RestartAwardedEvent(kind, 1, s_spot);
            AssertCue(Single(m => m.MapCue(5, restart)), CueId.KeeperOffenceCalled, 5, 1, NoAgent, true);
        }

        [TestCase((byte)RestartType.ThrowIn)]
        [TestCase((byte)RestartType.GoalKick)]
        [TestCase((byte)RestartType.Corner)]
        public void BoundaryRestart_IsNotACue(byte kind)
        {
            var sink = new RecordingSink();
            new CueMapper(sink, true).MapCue(5, new RestartAwardedEvent(kind, 0, s_spot));
            Assert.AreEqual(0, sink.Cues.Count);
        }

        [TestCase((byte)0, CueId.HalfTimeReached)]
        [TestCase((byte)1, CueId.FullTimeReached)]
        public void PhaseChange_IsACue(byte phase, CueId expected)
        {
            var change = new MatchPhaseChangedEvent(phase, 1, 1);
            AssertCue(Single(m => m.MapCue(6, change)), expected, 6, NoTeam, NoAgent, false);
        }

        // T-MP-FAIL-002: with the default sink installed, because a sink-side check would be absent there.
        [TestCase(CueId.None)]
        [TestCase((CueId)(-1))]
        [TestCase((CueId)int.MaxValue)]
        public void UndefinedCue_IsRefusedAtTheMapper_WithTheNoOpSink(CueId cue)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new CueMapper().EmitCue(cue, default));
        }

        [Test]
        public void FirstOrdinalPastTheRoster_IsRefused()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new CueMapper().EmitCue((CueId)MatchPresentationConstants.CueIdCount, default));
        }

        // T-MP-FAIL-003/004.
        [Test]
        public void MalformedRecord_IsRefused_AndNothingIsEmitted()
        {
            var sink = new RecordingSink();
            var mapper = new CueMapper(sink, true);
            var nowhere = new Vector3(0f, 0f, float.NaN);

            AssertRefused(() => mapper.MapCue(1, new GoalAwardedEvent(9, -1, 2, s_spot)));
            AssertRefused(() => mapper.MapCue(1, new GoalAwardedEvent(22, -1, 0, s_spot)));
            AssertRefused(() => mapper.MapCue(1, new GoalAwardedEvent(9, -1, 0, nowhere)));
            AssertRefused(() => mapper.MapCue(-1, new GoalAwardedEvent(9, -1, 0, s_spot)));
            AssertRefused(() => mapper.MapCue(1, new FoulCommittedEvent(-1, 3, s_spot, 0)));
            AssertRefused(() => mapper.MapCue(1, new FoulCommittedEvent(4, 3, nowhere, 0)));
            AssertRefused(() => mapper.MapCue(1, new OffsideCalledEvent(-1, 0, s_spot)));
            AssertRefused(() => mapper.MapCue(1, new OffsideCalledEvent(9, 2, s_spot)));
            AssertRefused(() => mapper.MapCue(1, new CardIssuedEvent(6, 3, 0xFFFF)));
            AssertRefused(() => mapper.MapCue(1, new CardIssuedEvent(-1, 0, 0xFFFF)));
            AssertRefused(() => mapper.MapCue(1, new RestartAwardedEvent(0, 0, s_spot)));
            AssertRefused(() => mapper.MapCue(1, new RestartAwardedEvent(4, 0, s_spot)));
            AssertRefused(() => mapper.MapCue(1, new RestartAwardedEvent(7, 0, s_spot)));
            AssertRefused(() => mapper.MapCue(1, new RestartAwardedEvent(3, 2, s_spot)));
            AssertRefused(() => mapper.MapCue(1, new MatchPhaseChangedEvent(2, 0, 0)));
            AssertRefused(() => mapper.MapCue(1, new MatchPhaseChangedEvent(0, -1, 0)));
            AssertRefused(() => mapper.MapCue(1, new MatchPhaseChangedEvent(1, 0, -1)));
            AssertRefused(() => mapper.MapCue(1, new GoalAwardedEvent(9, 22, 0, s_spot)));
            AssertRefused(() => mapper.MapCue(1, new GoalAwardedEvent(9, -2, 0, s_spot)));
            AssertRefused(() => mapper.MapCue(1, new FoulCommittedEvent(4, 22, s_spot, 0)));
            AssertRefused(() => mapper.MapCue(1, new FoulCommittedEvent(4, -1, s_spot, 0)));

            Assert.AreEqual(0, sink.Cues.Count);
        }

        // A restart that makes no cue is still a record at the boundary (F3).
        [TestCase((byte)RestartType.ThrowIn)]
        [TestCase((byte)RestartType.GoalKick)]
        [TestCase((byte)RestartType.Corner)]
        public void MalformedBoundaryRestart_IsRefused_ThoughItMakesNoCue(byte kind)
        {
            var mapper = new CueMapper();
            var nowhere = new Vector3(float.PositiveInfinity, 0f, 0f);
            AssertRefused(() => mapper.MapCue(1, new RestartAwardedEvent(kind, 0, nowhere)));
            AssertRefused(() => mapper.MapCue(-1, new RestartAwardedEvent(kind, 0, s_spot)));
        }

        // T-MP-ID-002: off means off, down to not reading the record.
        [Test]
        public void DisabledMapper_DoesNothing()
        {
            var sink = new RecordingSink();
            var mapper = new CueMapper(sink, false);
            mapper.MapCue(1, new GoalAwardedEvent(9, -1, 0, s_spot));
            mapper.MapCue(1, new FoulCommittedEvent(4, 3, s_spot, 0));
            mapper.MapCue(1, new OffsideCalledEvent(9, 0, s_spot));
            mapper.MapCue(1, new CardIssuedEvent(6, 0, 0xFFFF));
            mapper.MapCue(1, new RestartAwardedEvent(5, 0, s_spot));
            mapper.MapCue(1, new MatchPhaseChangedEvent(1, 0, 0));
            Assert.AreEqual(0, sink.Cues.Count);
        }

        [Test]
        public void DefaultMapper_RunsWithoutASink_AndANullSinkIsRefused()
        {
            Assert.DoesNotThrow(() => new CueMapper().MapCue(1, new GoalAwardedEvent(9, -1, 0, s_spot)));
            Assert.Throws<ArgumentNullException>(() => new CueMapper(null, true));
        }

        // Every cue in the roster has a producer. A cue nothing emits is an unmappable row for the shell.
        [Test]
        public void EveryCueInTheRoster_IsEmittedBySomeEvent()
        {
            var sink = new RecordingSink();
            var mapper = new CueMapper(sink, true);
            mapper.MapCue(1, new GoalAwardedEvent(9, -1, 0, s_spot));
            mapper.MapCue(1, new FoulCommittedEvent(4, 3, s_spot, 0));
            mapper.MapCue(1, new OffsideCalledEvent(9, 0, s_spot));
            mapper.MapCue(1, new CardIssuedEvent(6, 0, 0xFFFF));
            mapper.MapCue(1, new RestartAwardedEvent(5, 0, s_spot));
            mapper.MapCue(1, new MatchPhaseChangedEvent(0, 0, 0));
            mapper.MapCue(1, new MatchPhaseChangedEvent(1, 0, 0));

            var emitted = new HashSet<CueId>();
            foreach (KeyValuePair<CueId, CueParams> cue in sink.Cues)
            {
                emitted.Add(cue.Key);
            }

            Assert.AreEqual(MatchPresentationConstants.CueIdCount - 1, emitted.Count);
        }

        private static void AssertRefused(TestDelegate map) => Assert.Throws<ArgumentOutOfRangeException>(map);

        private static KeyValuePair<CueId, CueParams> Single(Action<CueMapper> map)
        {
            var sink = new RecordingSink();
            map(new CueMapper(sink, true));
            Assert.AreEqual(1, sink.Cues.Count);
            return sink.Cues[0];
        }

        private static void AssertCue(
            KeyValuePair<CueId, CueParams> cue, CueId id, int tick, int team, int agent, bool hasLocation)
        {
            Assert.AreEqual(id, cue.Key);
            Assert.AreEqual(tick, cue.Value.Tick);
            Assert.AreEqual(team, cue.Value.TeamId);
            Assert.AreEqual(agent, cue.Value.SubjectAgentId);
            Assert.AreEqual(hasLocation, cue.Value.HasLocation);
            Vector3 expected = hasLocation ? s_spot : Vector3.zero;
            Assert.AreEqual(expected.x, cue.Value.Location.x);
            Assert.AreEqual(expected.y, cue.Value.Location.y);
            Assert.AreEqual(expected.z, cue.Value.Location.z);
        }

        private sealed class RecordingSink : ICueSink
        {
            public readonly List<KeyValuePair<CueId, CueParams>> Cues =
                new List<KeyValuePair<CueId, CueParams>>();

            public void Emit(CueId cue, in CueParams parameters) =>
                Cues.Add(new KeyValuePair<CueId, CueParams>(cue, parameters));
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-12-23 | —      | Initial creation (#48 T0).                                     |
// | 1.1     | 2026-12-23 | —      | Codex review: fields no cue carries are checked too.           |
#endregion
