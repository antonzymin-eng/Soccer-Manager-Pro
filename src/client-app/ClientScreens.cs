// File:     src/client-app/ClientScreens.cs
// Created:  2026-08-07
// Modified: 2026-12-21
// Modified (prior): 2026-11-05 (§5-P8 Transfers and ClubFinances)
// Author:   —
// Spec:     docs/tracking/interactive-unity-client-design.md §5-P5a / §5-P5b (the four match screens),
//           §5-P7 (the three career screens),
//           UI / Client Framework #38 §3.2 (FR-UI-010), Code Standards #20
// Purpose:  The client's screen catalogue: every ScreenId as a typed, named value. This is the one
//           place a screen identity is minted; every registration and navigation site reads from here.

using TacticalDirector.UiFramework;

namespace TacticalDirector.ClientApp
{
    /// <summary>
    /// The four screens of the interactive Unity client (§5-P5b): Main Menu, Tactics Setup, Match View,
    /// Post-Match Report. FR-UI-010 keeps concrete screens out of <c>ui-framework</c>; this catalogue is
    /// the client-side allocation the framework deliberately refuses to own.
    /// <para>
    /// The legal transitions between these screens are owned by <see cref="ClientScreenFlow"/> — this
    /// type answers only "which screens exist".
    /// </para>
    /// </summary>
    public static class ClientScreens
    {
        /// <summary>Main Menu — the root screen; the shell is never without it beneath the stack.</summary>
        public static readonly ScreenId MainMenu = new ScreenId(ClientAppConstants.SCREEN_ID_MAIN_MENU);

        /// <summary>Tactics Setup — formation / team / player instructions, writing a <c>MatchSetup</c>.</summary>
        public static readonly ScreenId TacticsSetup = new ScreenId(ClientAppConstants.SCREEN_ID_TACTICS_SETUP);

        /// <summary>Match View — the live match canvas, speed controls, and in-match tactical input.</summary>
        public static readonly ScreenId MatchView = new ScreenId(ClientAppConstants.SCREEN_ID_MATCH_VIEW);

        /// <summary>Post-Match Report — final score + stats once the match has ended.</summary>
        public static readonly ScreenId PostMatchReport = new ScreenId(ClientAppConstants.SCREEN_ID_POST_MATCH_REPORT);

        /// <summary>Career Home / Season — the career context root: what changed, what is next, progress (§5-P7).</summary>
        public static readonly ScreenId CareerHome = new ScreenId(ClientAppConstants.SCREEN_ID_CAREER_HOME);

        /// <summary>New Career — choose a club in a freshly generated league (§5-P7).</summary>
        public static readonly ScreenId NewCareer = new ScreenId(ClientAppConstants.SCREEN_ID_NEW_CAREER);

        /// <summary>Load Career — pick a save slot to resume (§5-P7).</summary>
        public static readonly ScreenId LoadCareer = new ScreenId(ClientAppConstants.SCREEN_ID_LOAD_CAREER);

        /// <summary>Transfers: buy and sell offers through #31's command seam (§5-P8).</summary>
        public static readonly ScreenId Transfers = new ScreenId(ClientAppConstants.SCREEN_ID_TRANSFERS);

        /// <summary>Club Finances: the managed club's read-only #40 view (§5-P8).</summary>
        public static readonly ScreenId ClubFinances = new ScreenId(ClientAppConstants.SCREEN_ID_CLUB_FINANCES);

        /// <summary>Career Squad: the current roster and automatic starting-XI preview.</summary>
        public static readonly ScreenId CareerSquad = new ScreenId(ClientAppConstants.SCREEN_ID_CAREER_SQUAD);

        /// <summary>Career Availability: current injuries and league suspensions.</summary>
        public static readonly ScreenId CareerAvailability = new ScreenId(ClientAppConstants.SCREEN_ID_CAREER_AVAILABILITY);
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-08-07 | —      | Initial creation: the four screens as typed ScreenIds.         |
// | 1.1     | 2026-10-18 | —      | §5-P7: CareerHome, NewCareer, LoadCareer.                      |
// | 1.2     | 2026-11-05 | —      | §5-P8: Transfers, ClubFinances.                                |
// | 1.3 | 2026-12-21 | — | Add the PM-2 Squad and Availability screen identities. |
#endregion
