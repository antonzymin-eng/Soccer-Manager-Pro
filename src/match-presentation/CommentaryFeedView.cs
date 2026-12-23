// File:     src/match-presentation/CommentaryFeedView.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Match Presentation Depth #48, Code Standards #20
// Purpose:  The bounded by-value commentary window a screen renders. Lines are inline fields, so a
//           window can neither alias the transcript nor allocate per refresh.

using System;

namespace TacticalDirector.MatchPresentation
{
    /// <summary>
    /// The most recent lines of a transcript, copied by value (FR-MP-029). Taking a window and then
    /// appending to the transcript does not change the window. The default value is the empty window.
    /// </summary>
    public readonly struct CommentaryFeedView
    {
        // Inline storage. An array field would be shared by every copy of this struct and would cost an
        // allocation per refresh. The field count is locked to COMMENTARY_WINDOW_LINES by test.
        private readonly CommentaryLine _line0;
        private readonly CommentaryLine _line1;
        private readonly CommentaryLine _line2;
        private readonly CommentaryLine _line3;
        private readonly CommentaryLine _line4;
        private readonly CommentaryLine _line5;
        private readonly CommentaryLine _line6;
        private readonly CommentaryLine _line7;
        private readonly CommentaryLine _line8;
        private readonly CommentaryLine _line9;
        private readonly CommentaryLine _line10;
        private readonly CommentaryLine _line11;
        private readonly CommentaryLine _line12;
        private readonly CommentaryLine _line13;
        private readonly CommentaryLine _line14;
        private readonly CommentaryLine _line15;
        private readonly CommentaryLine _line16;
        private readonly CommentaryLine _line17;
        private readonly CommentaryLine _line18;
        private readonly CommentaryLine _line19;

        /// <summary>Number of lines held, at most
        /// <see cref="MatchPresentationConstants.COMMENTARY_WINDOW_LINES"/>.</summary>
        public readonly int Count;

        /// <summary>
        /// Copies the last <see cref="MatchPresentationConstants.COMMENTARY_WINDOW_LINES"/> lines of
        /// <paramref name="transcript"/>, or all of them when there are fewer.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">A copied line was never set (its intent is
        /// <c>None</c>).</exception>
        public CommentaryFeedView(ReadOnlySpan<CommentaryLine> transcript)
        {
            int count = Math.Min(transcript.Length, MatchPresentationConstants.COMMENTARY_WINDOW_LINES);
            ReadOnlySpan<CommentaryLine> recent = transcript.Slice(transcript.Length - count, count);
            for (int i = 0; i < recent.Length; i++)
            {
                PresentationGate.RequireRenderableIntent(recent[i].Intent);
            }

            Count = count;
            _line0 = At(recent, 0);
            _line1 = At(recent, 1);
            _line2 = At(recent, 2);
            _line3 = At(recent, 3);
            _line4 = At(recent, 4);
            _line5 = At(recent, 5);
            _line6 = At(recent, 6);
            _line7 = At(recent, 7);
            _line8 = At(recent, 8);
            _line9 = At(recent, 9);
            _line10 = At(recent, 10);
            _line11 = At(recent, 11);
            _line12 = At(recent, 12);
            _line13 = At(recent, 13);
            _line14 = At(recent, 14);
            _line15 = At(recent, 15);
            _line16 = At(recent, 16);
            _line17 = At(recent, 17);
            _line18 = At(recent, 18);
            _line19 = At(recent, 19);
        }

        /// <summary>Returns line <paramref name="index"/>, oldest first.</summary>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is outside
        /// <c>[0, Count)</c>.</exception>
        public CommentaryLine Line(int index)
        {
            if (index < 0 || index >= Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index), index, "No such line in the window.");
            }

            switch (index)
            {
                case 0: return _line0;
                case 1: return _line1;
                case 2: return _line2;
                case 3: return _line3;
                case 4: return _line4;
                case 5: return _line5;
                case 6: return _line6;
                case 7: return _line7;
                case 8: return _line8;
                case 9: return _line9;
                case 10: return _line10;
                case 11: return _line11;
                case 12: return _line12;
                case 13: return _line13;
                case 14: return _line14;
                case 15: return _line15;
                case 16: return _line16;
                case 17: return _line17;
                case 18: return _line18;
                case 19: return _line19;
                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(index), index, "The window's inline storage is smaller than its capacity.");
            }
        }

        private static CommentaryLine At(ReadOnlySpan<CommentaryLine> lines, int index) =>
            index < lines.Length ? lines[index] : default;
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-12-23 | —      | Initial creation (#48 T0).                                     |
#endregion
