// File:     src/client-app/tests/ClientScreensTests.cs
// Created:  2026-08-07
// Modified: 2026-12-31 (retired Career Availability id)
// Modified (prior): 2026-12-21
// Modified (prior): 2026-10-18
// Author:   —
// Spec:     docs/tracking/interactive-unity-client-design.md §5-P5a (screen catalogue), Code
//           Standards #20
// Purpose:  Locks the screen catalogue's identity properties: distinct ids, none of them the
//           zero value default(ScreenId) aliases, each reading from its constant.

using NUnit.Framework;

using TacticalDirector.ClientApp;
using TacticalDirector.UiFramework;

namespace TacticalDirector.ClientApp.Tests
{
    [TestFixture]
    public sealed class ClientScreensTests
    {
        private static ScreenId[] AllScreens() => new[]
        {
            ClientScreens.MainMenu,
            ClientScreens.TacticsSetup,
            ClientScreens.MatchView,
            ClientScreens.PostMatchReport,
            ClientScreens.CareerHome,
            ClientScreens.NewCareer,
            ClientScreens.LoadCareer,
            ClientScreens.Transfers,
            ClientScreens.ClubFinances,
            ClientScreens.CareerSquad,
        };

        [Test]
        public void EveryCatalogueScreenIdIsDistinct()
        {
            ScreenId[] screens = AllScreens();
            for (int i = 0; i < screens.Length; i++)
            {
                for (int j = i + 1; j < screens.Length; j++)
                {
                    Assert.AreNotEqual(screens[i], screens[j],
                        "Two catalogue screens share an id — every registration and navigation " +
                        "keyed on the second would silently hit the first.");
                }
            }
        }

        // Zero-value safety: NavigationShell's un-rooted Current guard exists because
        // default(ScreenId) is id 0 — so no real screen may occupy 0, or an uninitialized
        // ScreenId field would silently alias it.
        [Test]
        public void NoScreenAliasesTheZeroValue()
        {
            foreach (ScreenId screen in AllScreens())
            {
                Assert.AreNotEqual(default(ScreenId), screen,
                    "A catalogue screen occupies id 0, which default(ScreenId) aliases.");
            }
        }

        [Test]
        public void EachScreenReadsItsCatalogueConstant()
        {
            Assert.AreEqual(ClientAppConstants.SCREEN_ID_MAIN_MENU, ClientScreens.MainMenu.Value);
            Assert.AreEqual(ClientAppConstants.SCREEN_ID_TACTICS_SETUP, ClientScreens.TacticsSetup.Value);
            Assert.AreEqual(ClientAppConstants.SCREEN_ID_MATCH_VIEW, ClientScreens.MatchView.Value);
            Assert.AreEqual(ClientAppConstants.SCREEN_ID_POST_MATCH_REPORT, ClientScreens.PostMatchReport.Value);
            Assert.AreEqual(ClientAppConstants.SCREEN_ID_CAREER_HOME, ClientScreens.CareerHome.Value);
            Assert.AreEqual(ClientAppConstants.SCREEN_ID_NEW_CAREER, ClientScreens.NewCareer.Value);
            Assert.AreEqual(ClientAppConstants.SCREEN_ID_LOAD_CAREER, ClientScreens.LoadCareer.Value);
            Assert.AreEqual(ClientAppConstants.SCREEN_ID_TRANSFERS, ClientScreens.Transfers.Value);
            Assert.AreEqual(ClientAppConstants.SCREEN_ID_CLUB_FINANCES, ClientScreens.ClubFinances.Value);
            Assert.AreEqual(ClientAppConstants.SCREEN_ID_CAREER_SQUAD, ClientScreens.CareerSquad.Value);
        }

        // 11 was Career Availability. An old note or save that names it must not open another screen.
        [Test]
        public void TheRetiredAvailabilityIdIsNotReused()
        {
            const int RETIRED = 11;
            foreach (ScreenId screen in AllScreens()) Assert.AreNotEqual(RETIRED, screen.Value);
            Assert.Throws<System.ArgumentOutOfRangeException>(() => ClientScreenVisibility.From(new ScreenId(RETIRED)));
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-08-07 | —      | Initial creation: distinctness, zero-value safety, constant    |
// |         |            |        | wiring.                                                        |
// | 1.1     | 2026-10-18 | —      | §5-P7: the three career screens join all three locks.          |
// | 1.2 | 2026-12-21 | — | Include every allocated screen in the catalogue tests. |
// | 1.3 | 2026-12-31 | — | The retired Career Availability id is not reused. |
#endregion
