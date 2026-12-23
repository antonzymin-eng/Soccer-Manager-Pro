// File:     src/match-presentation/CommentaryIntent.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Match Presentation Depth #48, Code Standards #20
// Purpose:  The commentary line identities. The ordinal is a localization key and is embedded in
//           exported artifacts, so the roster is append-only.

namespace TacticalDirector.MatchPresentation
{
    /// <summary>
    /// What a commentary line is about.
    /// <para>
    /// ORDINAL STABILITY — APPEND-ONLY (FR-MP-014). The ordinal is the <c>LocalOrdinal</c> half of the
    /// #49 template id and is embedded in exported replays. A reorder would re-point every catalogue row
    /// and mislabel every existing export, and neither has a version gate.
    /// </para>
    /// <para>
    /// Every member is backed by an event the engine publishes today. Saves and chances are absent
    /// because nothing publishes them; they are appended when a producer exists.
    /// </para>
    /// </summary>
    public enum CommentaryIntent : int
    {
        /// <summary>Not an intent. Refused by every #48 surface (FR-MP-015).</summary>
        None = 0,

        /// <summary>A goal was awarded.</summary>
        Goal = 1,

        /// <summary>A foul was committed.</summary>
        Foul = 2,

        /// <summary>A first caution.</summary>
        YellowCard = 3,

        /// <summary>A second caution, which dismisses the player.</summary>
        SecondYellowCard = 4,

        /// <summary>A straight dismissal.</summary>
        RedCard = 5,

        /// <summary>An offside call.</summary>
        Offside = 6,

        /// <summary>A corner was awarded.</summary>
        Corner = 7,

        /// <summary>A substitution was made.</summary>
        Substitution = 8,

        /// <summary>The first half ended and the second begins.</summary>
        HalfTime = 9,

        /// <summary>The match ended.</summary>
        FullTime = 10,
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-12-23 | —      | Initial creation (#48 T0).                                     |
#endregion
