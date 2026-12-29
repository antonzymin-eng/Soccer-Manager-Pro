// File:     src/match-client-unity/S0Label.cs
// Created:  2026-12-27
// Modified: 2026-12-27
// Author:   —
// Spec:     S0 binding contracts §3 (text wraps, never truncates), Code Standards #20
// Purpose:  Text whose full wrapped height is also its minimum, so a card that must shrink takes the space
//           from its scroll area and never from its words.

using UnityEngine.UI;

namespace TacticalDirector.MatchClientUnity
{
    /// <summary>UGUI Text reports a zero minimum height, which lets a layout group squeeze it; this one does not.</summary>
    internal sealed class S0Label : Text
    {
        /// <inheritdoc/>
        public override float minHeight => preferredHeight;
    }
}
#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-27 | —      | Minimum height equals the wrapped height. |
#endregion
