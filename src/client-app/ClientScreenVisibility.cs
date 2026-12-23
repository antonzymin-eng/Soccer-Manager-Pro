// File:     src/client-app/ClientScreenVisibility.cs
// Created:  2026-09-04
// Modified: 2026-12-21
// Modified (prior): 2026-11-05
// Author:   —
// Spec:     docs/tracking/interactive-unity-client-design.md §5-P5a / §5-P5b,
//           UI / Client Framework #38 §3.2, Code Standards #20 §12 rule 1
// Purpose:  Host-free exhaustive mapping from the eleven-screen catalogue to visibility. The Unity
//           binding applies these booleans and contains no screen-identity decision branch.

using System;

using TacticalDirector.UiFramework;

namespace TacticalDirector.ClientApp
{
    /// <summary>
    /// The mutually-exclusive screen visibility flags for one <see cref="ClientScreens"/> state.
    /// The exhaustive ScreenId decision lives here because <c>match-client-unity</c> is not gate-compiled.
    /// </summary>
    public readonly struct ClientScreenVisibility
    {
        /// <summary>Whether the Main Menu root is visible.</summary>
        public readonly bool MainMenu;

        /// <summary>Whether the Tactics Setup root is visible.</summary>
        public readonly bool TacticsSetup;

        /// <summary>Whether the Match View root is visible.</summary>
        public readonly bool MatchView;

        /// <summary>Whether the Post-Match Report root is visible.</summary>
        public readonly bool PostMatchReport;

        /// <summary>Whether the Career Home page is visible.</summary>
        public readonly bool CareerHome;

        /// <summary>Whether the New Career root is visible.</summary>
        public readonly bool NewCareer;

        /// <summary>Whether the Load Career root is visible.</summary>
        public readonly bool LoadCareer;

        /// <summary>Whether the Transfers root is visible (§5-P8).</summary>
        public readonly bool Transfers;

        /// <summary>Whether the Club Finances root is visible (§5-P8).</summary>
        public readonly bool ClubFinances;

        /// <summary>Whether the Career Squad page is visible.</summary>
        public readonly bool CareerSquad;

        /// <summary>Whether the Career Availability page is visible.</summary>
        public readonly bool CareerAvailability;

        /// <summary>Whether the authored Career Home root should host one of its runtime pages.</summary>
        public bool CareerSeasonRoot => CareerHome || CareerSquad || CareerAvailability;

        private ClientScreenVisibility(bool mainMenu, bool tacticsSetup, bool matchView, bool postMatchReport,
            bool careerHome = false, bool newCareer = false, bool loadCareer = false,
            bool transfers = false, bool clubFinances = false,
            bool careerSquad = false, bool careerAvailability = false)
        {
            MainMenu = mainMenu;
            TacticsSetup = tacticsSetup;
            MatchView = matchView;
            PostMatchReport = postMatchReport;
            CareerHome = careerHome;
            NewCareer = newCareer;
            LoadCareer = loadCareer;
            Transfers = transfers;
            ClubFinances = clubFinances;
            CareerSquad = careerSquad;
            CareerAvailability = careerAvailability;
        }

        /// <summary>Maps a catalogue screen to exactly one visible root and refuses unknown ids.</summary>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="screen"/> is not in the client catalogue.</exception>
        public static ClientScreenVisibility From(ScreenId screen)
        {
            if (screen == ClientScreens.MainMenu)
            {
                return new ClientScreenVisibility(true, false, false, false);
            }

            if (screen == ClientScreens.TacticsSetup)
            {
                return new ClientScreenVisibility(false, true, false, false);
            }

            if (screen == ClientScreens.MatchView)
            {
                return new ClientScreenVisibility(false, false, true, false);
            }

            if (screen == ClientScreens.PostMatchReport)
            {
                return new ClientScreenVisibility(false, false, false, true);
            }

            if (screen == ClientScreens.CareerHome)
            {
                return new ClientScreenVisibility(false, false, false, false, careerHome: true);
            }

            if (screen == ClientScreens.NewCareer)
            {
                return new ClientScreenVisibility(false, false, false, false, newCareer: true);
            }

            if (screen == ClientScreens.LoadCareer)
            {
                return new ClientScreenVisibility(false, false, false, false, loadCareer: true);
            }

            if (screen == ClientScreens.Transfers)
            {
                return new ClientScreenVisibility(false, false, false, false, transfers: true);
            }

            if (screen == ClientScreens.ClubFinances)
            {
                return new ClientScreenVisibility(false, false, false, false, clubFinances: true);
            }

            if (screen == ClientScreens.CareerSquad)
            {
                return new ClientScreenVisibility(false, false, false, false, careerSquad: true);
            }

            if (screen == ClientScreens.CareerAvailability)
            {
                return new ClientScreenVisibility(false, false, false, false, careerAvailability: true);
            }

            throw new ArgumentOutOfRangeException(
                nameof(screen), screen.Value,
                "ScreenId is not a ClientScreens catalogue entry.");
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-09-04 | —      | Extracted exhaustive screen→visibility decision from P5b bind. |
// | 1.1     | 2026-11-03 | —      | P7b foundation: three career roots; PM-1 mapping unchanged.    |
// | 1.2     | 2026-11-05 | —      | §5-P8: Transfers and Club Finances flags; earlier mappings unchanged. |
// | 1.3 | 2026-12-21 | — | Map the two career inspection pages separately from Career Home. |
#endregion
