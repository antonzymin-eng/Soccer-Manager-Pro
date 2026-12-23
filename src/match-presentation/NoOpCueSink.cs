// File:     src/match-presentation/NoOpCueSink.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Match Presentation Depth #48, Code Standards #20
// Purpose:  The default cue sink, which discards every cue so that a run without audio is always
//           valid.

namespace TacticalDirector.MatchPresentation
{
    /// <summary>Discards every cue (FR-MP-026).</summary>
    public sealed class NoOpCueSink : ICueSink
    {
        /// <summary>The shared instance. It holds no state.</summary>
        public static readonly NoOpCueSink Instance = new NoOpCueSink();

        private NoOpCueSink()
        {
        }

        /// <inheritdoc />
        public void Emit(CueId cue, in CueParams parameters)
        {
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-12-23 | —      | Initial creation (#48 T0).                                     |
#endregion
