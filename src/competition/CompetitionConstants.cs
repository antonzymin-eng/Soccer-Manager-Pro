// File:     src/competition/CompetitionConstants.cs
// Created:  2026-12-22
// Modified: 2026-12-22 (#43 T1)
// Prior-Modified: 2026-12-22
// Author:   —
// Spec:     Competition Structure #43 Appendix A; Code Standards #20
// Purpose:  Owns the identity of the binding to the season league.

namespace TacticalDirector.Competition
{
    /// <summary>Constants owned by Competition Structure #43.</summary>
    public static class CompetitionConstants
    {
        /// <summary>[FIXED] The competition id reserved for the #30 league binding.</summary>
        public const int LEAGUE_COMPETITION_ID = 0;

        /// <summary>[FIXED] The format identifier for the competition save block (#43 Appendix B).</summary>
        public const uint COMPETITION_SAVE_MAGIC = 0x504D4F43; // COMP

        /// <summary>[FIXED] The independent version of the competition save block.</summary>
        public const uint COMPETITION_SAVE_FORMAT_VERSION = 1;
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                        |
// | 1.0     | 2026-12-22 | —      | Adds the league binding id.   |
// | 1.1 | 2026-12-22 | — | Add the competition block magic and independent version. |
#endregion
