// File:     src/match-client-unity/S0PitchLayout.cs
// Created:  2026-10-08
// Modified: 2026-12-28 (formation pitch; the match pitch fills the window)
// Modified (prior): 2026-10-08
// Author:   —
// Spec:     S0 binding contracts §3, Code Standards #20
// Purpose:  Give a formation pitch the height that keeps the true pitch shape at its width.

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TacticalDirector.MatchEngine;

namespace TacticalDirector.MatchClientUnity
{
    /// <summary>A layout element as wide as its parent allows, up to a limit, and as high as a football pitch of that width.</summary>
    internal sealed class S0PitchLayout : UIBehaviour, ILayoutElement
    {
        internal float MaximumWidth;

        /// <inheritdoc/>
        public void CalculateLayoutInputHorizontal()
        {
        }

        /// <inheritdoc/>
        public void CalculateLayoutInputVertical()
        {
        }

        /// <inheritdoc/>
        public float minWidth => 0;
        /// <inheritdoc/>
        public float preferredWidth => MaximumWidth;
        /// <inheritdoc/>
        public float flexibleWidth => 0;
        /// <inheritdoc/>
        public float minHeight => preferredHeight;
        /// <inheritdoc/>
        public float preferredHeight => ((RectTransform)transform).rect.width * MatchEngineConstants.PITCH_WIDTH_M / MatchEngineConstants.PITCH_LENGTH_M;
        /// <inheritdoc/>
        public float flexibleHeight => 0;
        /// <inheritdoc/>
        public int layoutPriority => 1;
    }
}
#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-10-08 | —      | Width-derived pitch geometry in the parent layout pass. |
// | 1.1     | 2026-10-08 | —      | Keep the image aspect within a vertically growable full-label surface. |
// | 2.0     | 2026-12-28 | —      | Only the pitch shape: the match pitch fills the window and no longer needs a label surface. |
#endregion
