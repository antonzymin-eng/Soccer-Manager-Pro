// File:     src/competition/CompetitionConstants.cs
// Created:  2026-12-22
// Modified: 2026-12-24 (#43 T2 review, ERR-043-004)
// Prior-Modified: 2026-12-23 (#43 T2 round-robin foundation)
// Prior-Modified: 2026-12-22 (#43 T1)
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

        /// <summary>[FIXED] Competition save version for a singleton league binding.</summary>
        public const uint COMPETITION_SAVE_FORMAT_VERSION = 1;

        /// <summary>[FIXED] Competition save version for a league and one additional division.</summary>
        public const uint COMPETITION_DIVISION_SAVE_FORMAT_VERSION = 2;

        /// <summary>[FIXED] Separates additional-division schedule seeds from every other key derived
        /// from the world seed (#43 §3.1, ERR-043-004). ASCII <c>COMPSEED</c>.</summary>
        public const ulong COMPETITION_INSTANCE_SEED_DOMAIN = 0x434F4D5053454544UL;
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                        |
// | 1.0     | 2026-12-22 | —      | Adds the league binding id.   |
// | 1.1 | 2026-12-22 | — | Add the competition block magic and independent version. |
// | 1.2 | 2026-12-23 | — | Version the extended round-robin layout independently. |
// | 1.3 | 2026-12-24 | — | Add the instance seed domain (ERR-043-004). |
#endregion
