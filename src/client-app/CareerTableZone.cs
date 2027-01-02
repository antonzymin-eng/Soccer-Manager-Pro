// File:     src/client-app/CareerTableZone.cs
// Created:  2026-12-30
// Modified: 2026-12-30
// Author:   —
// Spec:     Interactive Unity client §5-P7 (Career Home); youth, growth and facilities design §3
// Purpose:  What finishing in a league place leads to.

namespace TacticalDirector.ClientApp
{
    /// <summary>What a final league place leads to. Shown only: no competition acts on it yet.</summary>
    public enum CareerTableZone
    {
        /// <summary>Nothing beyond the place itself.</summary>
        None,

        /// <summary>Entry to the first of the European cups.</summary>
        TopEuropeanCup,

        /// <summary>Entry to one of the other European cups.</summary>
        OtherEuropeanCups,

        /// <summary>A play-off against a club from the division below.</summary>
        RelegationPlayOff,

        /// <summary>A move to the division below.</summary>
        Relegation
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-30 | —      | Coloured places in the league table. |
#endregion
