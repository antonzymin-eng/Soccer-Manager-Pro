// File:     src/match-presentation/GaitState.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Match Presentation Depth #48, Code Standards #20
// Purpose:  The gait a derived speed classifies into.

namespace TacticalDirector.MatchPresentation
{
    /// <summary>Display gait, classified from a derived speed (#48 §3.3). Not a state the engine holds.</summary>
    public enum GaitState : int
    {
        /// <summary>Slower than <see cref="MatchPresentationConstants.WalkMaxSpeed"/>, standing
        /// included.</summary>
        Walk = 0,

        /// <summary>From <see cref="MatchPresentationConstants.WalkMaxSpeed"/> up to
        /// <see cref="MatchPresentationConstants.JogMaxSpeed"/>.</summary>
        Jog = 1,

        /// <summary>At or above <see cref="MatchPresentationConstants.JogMaxSpeed"/>.</summary>
        Sprint = 2,
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-12-23 | —      | Initial creation (#48 T0).                                     |
#endregion
