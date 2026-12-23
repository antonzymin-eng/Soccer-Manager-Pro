// File:     src/match-presentation/CueId.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Match Presentation Depth #48, Code Standards #20
// Purpose:  The semantic event identities the cue mapper emits. The client shell maps each one to
//           an audio key.

namespace TacticalDirector.MatchPresentation
{
    /// <summary>
    /// What happened, as an audio-relevant event. This names the event, not a sound: the client shell
    /// owns the table from here to #51's <c>CueKey</c>, and several cues may share one sound.
    /// <para>
    /// ORDINAL STABILITY — APPEND-ONLY (FR-MP-027, as corrected by ERR-048-001). The shell's table is
    /// keyed on this ordinal, so a renumber would silently re-point cues.
    /// </para>
    /// </summary>
    public enum CueId : int
    {
        /// <summary>Not a cue. Refused at the mapper (FR-MP-023, failure mode F2).</summary>
        None = 0,

        /// <summary>A goal was awarded.</summary>
        GoalScored = 1,

        /// <summary>Play stopped for a foul.</summary>
        FoulCalled = 2,

        /// <summary>Play stopped for offside.</summary>
        OffsideCalled = 3,

        /// <summary>Play stopped for a goalkeeper handling offence.</summary>
        KeeperOffenceCalled = 4,

        /// <summary>A card of any colour was shown.</summary>
        CardShown = 5,

        /// <summary>The first half ended.</summary>
        HalfTimeReached = 6,

        /// <summary>The match ended.</summary>
        FullTimeReached = 7,
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-12-23 | —      | Initial creation (#48 T0).                                     |
#endregion
