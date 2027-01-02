// File:     src/client-app/CareerDeleteOutcome.cs
// Created:  2026-12-31
// Modified: 2026-12-31 (PR #607 review: what a changed slot means)
// Modified (prior): 2026-12-31
// Author:   —
// Spec:     Interactive Unity client §5-P7 (Load Career)
// Purpose:  What happened to a save that the player confirmed for deletion.

namespace TacticalDirector.ClientApp
{
    /// <summary>The result of <see cref="CareerSaveSlots.Delete"/>.</summary>
    public enum CareerDeleteOutcome
    {
        /// <summary>The save and everything recorded about it are gone.</summary>
        Deleted,

        /// <summary>The save is gone, but a file that described it could not be removed.</summary>
        DeletedWithLeftovers,

        /// <summary>The slot does not hold the confirmed save, so nothing was deleted.</summary>
        SlotChanged
    }
}

#region VersionHistory
// | Version | Date | Author | Notes |
// | 1.0 | 2026-12-31 | — | PR #607 review: a changed slot and a leftover file are not a plain success or failure. |
// | 1.1 | 2026-12-31 | — | PR #607 review: a changed slot can also be one whose description belongs to another save. |
#endregion
