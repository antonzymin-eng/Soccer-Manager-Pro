// File:     src/client-app/CareerFormMark.cs
// Created:  2026-12-30
// Modified: 2026-12-30
// Author:   —
// Spec:     Interactive Unity client §5-P7 (Career Home); docs/design/ui-mockups Career Home
// Purpose:  One match in a club's recent form.

namespace TacticalDirector.ClientApp
{
    /// <summary>A club's result in one completed round.</summary>
    public enum CareerFormMark
    {
        /// <summary>No match is saved for the club in this round.</summary>
        Unknown,

        /// <summary>The club won.</summary>
        Won,

        /// <summary>The club drew.</summary>
        Drawn,

        /// <summary>The club lost.</summary>
        Lost
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-30 | —      | Recent form for the league table and the next match. |
// | 1.1     | 2026-12-30 | —      | Unknown means that no match is saved.                 |
#endregion
