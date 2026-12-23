// File:     src/match-presentation/ICueSink.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Match Presentation Depth #48, Code Standards #20
// Purpose:  The seam the cue mapper emits into. #48 declares it; the client shell implements it
//           against #51.

namespace TacticalDirector.MatchPresentation
{
    /// <summary>
    /// Receives mapped cues (FR-MP-024). The client shell supplies the implementation; #51 must not
    /// (FR-MP-025). <see cref="NoOpCueSink"/> is the default.
    /// </summary>
    public interface ICueSink
    {
        /// <summary>Receives one cue. The mapper has already refused undefined ids, so an implementation
        /// need not re-check. Called on the thread that feeds the mapper.</summary>
        void Emit(CueId cue, in CueParams parameters);
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-12-23 | —      | Initial creation (#48 T0).                                     |
#endregion
