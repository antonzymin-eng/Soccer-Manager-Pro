// File:     src/match-presentation/tests/CommentaryValueTests.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Match Presentation Depth #48 §5, Code Standards #20
// Purpose:  The commentary value types: fail-loud construction, the by-value window, and the
//           relational properties of the selection mix.

using System;
using System.Collections.Generic;

using NUnit.Framework;

using TacticalDirector.MatchEngine;

namespace TacticalDirector.MatchPresentation.Tests
{
    [TestFixture]
    internal sealed class CommentaryValueTests
    {
        private const int None = MatchPresentationConstants.MP_NO_SUBJECT;
        private const int Window = MatchPresentationConstants.COMMENTARY_WINDOW_LINES;

        private static readonly CommentaryIntent[] s_unrenderable =
        {
            CommentaryIntent.None,
            (CommentaryIntent)(-1),
            (CommentaryIntent)MatchPresentationConstants.CommentaryIntentCount,
            (CommentaryIntent)int.MaxValue,
        };

        // ── Fail-loud (T-MP-FAIL-001/003, T-MP-LOC-005) ──────────────────────────────────────────

        [TestCaseSource(nameof(s_unrenderable))]
        public void UnrenderableIntent_IsRefused_OnEverySurface(CommentaryIntent intent)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new CommentaryLine(1, intent, Slots(7)));
            Assert.Throws<ArgumentOutOfRangeException>(() => SelectionMix.Compute(1, intent, 7));
        }

        [Test]
        public void UnsetLine_CannotEnterAWindow()
        {
            var lines = new[] { Line(1), default(CommentaryLine) };
            Assert.Throws<ArgumentOutOfRangeException>(() => new CommentaryFeedView(lines));
        }

        [Test]
        public void Slots_RefuseMalformedValues()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new CommentarySlots(None - 1, None, 0, 0, 0));
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new CommentarySlots(MatchEngineConstants.AgentIdSpace, None, 0, 0, 0));
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new CommentarySlots(None, MatchEngineConstants.AgentIdSpace, 0, 0, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => new CommentarySlots(0, None, -1, 0, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => new CommentarySlots(0, None, 0, -1, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => new CommentarySlots(0, None, 0, 0, -1));
        }

        [Test]
        public void Slots_AcceptABenchId_AndKeepEveryValueInItsOwnField()
        {
            int bench = MatchEngineConstants.AgentIdSpace - 1;
            var slots = new CommentarySlots(7, bench, 2, 3, 81);
            Assert.AreEqual(7, slots.SubjectAgentId);
            Assert.AreEqual(bench, slots.SecondaryAgentId);
            Assert.AreEqual(2, slots.HomeScore);
            Assert.AreEqual(3, slots.AwayScore);
            Assert.AreEqual(81, slots.Minute);
        }

        // ── The window (T-MP-I-005/007 at value level) ───────────────────────────────────────────

        [Test]
        public void EmptyTranscript_YieldsAnEmptyWindow()
        {
            var view = new CommentaryFeedView(ReadOnlySpan<CommentaryLine>.Empty);
            Assert.AreEqual(0, view.Count);
            Assert.AreEqual(0, default(CommentaryFeedView).Count);
            Assert.Throws<ArgumentOutOfRangeException>(() => view.Line(0));
        }

        [TestCase(1)]
        [TestCase(Window - 1)]
        [TestCase(Window)]
        [TestCase(Window + 1)]
        [TestCase(200)]
        public void Window_HoldsTheMostRecentLines_OldestFirst(int transcriptLength)
        {
            CommentaryLine[] transcript = Transcript(transcriptLength);
            var view = new CommentaryFeedView(transcript);

            int expected = Math.Min(transcriptLength, Window);
            Assert.AreEqual(expected, view.Count);
            for (int i = 0; i < expected; i++)
            {
                Assert.AreEqual(transcript[transcriptLength - expected + i].Tick, view.Line(i).Tick);
            }

            Assert.Throws<ArgumentOutOfRangeException>(() => view.Line(expected));
            Assert.Throws<ArgumentOutOfRangeException>(() => view.Line(-1));
        }

        [Test]
        public void Window_DoesNotChange_WhenTheTranscriptDoes()
        {
            CommentaryLine[] transcript = Transcript(Window);
            var view = new CommentaryFeedView(transcript);
            int before = view.Line(0).Tick;

            for (int i = 0; i < transcript.Length; i++)
            {
                transcript[i] = Line(90_000 + i);
            }

            Assert.AreEqual(before, view.Line(0).Tick);
        }

        // ── The selection mix (T-MP-DET-002/003/004). Relational only: no output is pinned. ─────────

        [Test]
        public void Mix_IsAPureFunctionOfItsKey()
        {
            ulong first = SelectionMix.Compute(5_000, CommentaryIntent.Goal, 7);
            for (int i = 0; i < 50; i++)
            {
                SelectionMix.Compute(i, CommentaryIntent.Foul, i % MatchEngineConstants.SQUAD_SIZE);
            }

            Assert.AreEqual(first, SelectionMix.Compute(5_000, CommentaryIntent.Goal, 7));
        }

        // The counterexample this exists for: with tick dropped from the key, every goal by one player
        // selects one variant for the whole match, and every determinism test still passes.
        [Test]
        public void Mix_TickIsLoadBearing()
        {
            var values = new HashSet<ulong>();
            var variants = new HashSet<ulong>();
            for (int tick = 0; tick < 1_000; tick++)
            {
                ulong value = SelectionMix.Compute(tick, CommentaryIntent.Goal, 7);
                values.Add(value);
                variants.Add(value % 4UL);
            }

            Assert.AreEqual(1_000, values.Count);
            Assert.AreEqual(4, variants.Count, "every variant of a four-variant line should be reachable");
        }

        [Test]
        public void Mix_IntentAndSubjectAreLoadBearing()
        {
            var values = new HashSet<ulong>();
            int keys = 0;
            for (int intent = 1; intent < MatchPresentationConstants.CommentaryIntentCount; intent++)
            {
                for (int subject = None; subject < MatchEngineConstants.AgentIdSpace; subject++)
                {
                    values.Add(SelectionMix.Compute(5_000, (CommentaryIntent)intent, subject));
                    keys++;
                }
            }

            Assert.AreEqual(keys, values.Count, "the absent subject must not collide with any agent");
        }

        [Test]
        public void Mix_RefusesAMalformedKey()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => SelectionMix.Compute(-1, CommentaryIntent.Goal, 7));
            Assert.Throws<ArgumentOutOfRangeException>(
                () => SelectionMix.Compute(1, CommentaryIntent.Goal, None - 1));
            Assert.Throws<ArgumentOutOfRangeException>(
                () => SelectionMix.Compute(1, CommentaryIntent.Goal, MatchEngineConstants.AgentIdSpace));
        }

        private static CommentarySlots Slots(int subject) => new CommentarySlots(subject, None, 1, 0, 1);

        private static CommentaryLine Line(int tick) =>
            new CommentaryLine(tick, CommentaryIntent.Goal, Slots(7));

        private static CommentaryLine[] Transcript(int length)
        {
            var lines = new CommentaryLine[length];
            for (int i = 0; i < length; i++)
            {
                lines[i] = Line(i + 1);
            }

            return lines;
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-12-23 | —      | Initial creation (#48 T0).                                     |
#endregion
