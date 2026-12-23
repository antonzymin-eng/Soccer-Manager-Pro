// File:     src/match-presentation/CommentaryLine.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Match Presentation Depth #48, Code Standards #20
// Purpose:  One captured commentary line: tick, intent and native values.

namespace TacticalDirector.MatchPresentation
{
    /// <summary>One captured line. Native values only (FR-MP-011).</summary>
    public readonly struct CommentaryLine
    {
        /// <summary>Physics tick the line was captured on.</summary>
        public readonly int Tick;

        /// <summary>What the line is about. <c>None</c> only on an unset line.</summary>
        public readonly CommentaryIntent Intent;

        /// <summary>The line's values.</summary>
        public readonly CommentarySlots Slots;

        /// <summary>Creates a line.</summary>
        /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="tick"/> is negative, or
        /// <paramref name="intent"/> is <c>None</c> or undefined.</exception>
        public CommentaryLine(int tick, CommentaryIntent intent, in CommentarySlots slots)
        {
            PresentationGate.RequireTick(tick);
            PresentationGate.RequireRenderableIntent(intent);
            Tick = tick;
            Intent = intent;
            Slots = slots;
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-12-23 | —      | Initial creation (#48 T0).                                     |
#endregion
