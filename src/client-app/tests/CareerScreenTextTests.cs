// File:     src/client-app/tests/CareerScreenTextTests.cs
// Created:  2026-11-03
// Modified: 2026-12-31 (league headings come from CareerTables)
// Modified (prior): 2026-12-31 (absences name the expected return date)
// Modified (prior): 2026-12-31 (season names; month calendar)
// Modified (prior): 2026-12-31 (match headlines)
// Modified (prior): 2026-12-31
// Modified (prior): 2026-12-30 (scores of played fixtures)
// Modified (prior): 2026-12-30 (dates, ordinal places and the mockup wording)
// Modified (prior): 2026-12-29 (money amounts)
// Modified (prior): 2026-12-29 (club outlook; text sizes)
// Modified (prior): 2026-12-29 (availability note counts injuries from the squad)
// Modified (prior): 2026-12-28 (Continue note; availability note)
// Modified (prior): 2026-12-27 (per-panel text for the mockup layout)
// Modified (prior): 2026-12-21
// Modified (prior): 2026-11-20
// Author:   —
// Spec:     Interactive Unity client §5-P7; Localization #49; Code Standards #20
// Purpose:  Validate career display semantics and shared formatter isolation/admission.

using System;
using System.Globalization;

using NUnit.Framework;

using TacticalDirector.InjuriesMedical;
using TacticalDirector.Localization;
using TacticalDirector.PlayerDatabase;
using TacticalDirector.SeasonSave;

namespace TacticalDirector.ClientApp.Tests
{
    [TestFixture]
    public sealed class CareerScreenTextTests
    {
        [TestCase(1, 20, "strongest")]
        [TestCase(4, 20, "strongest")]
        [TestCase(5, 20, "good enough")]
        [TestCase(10, 20, "good enough")]
        [TestCase(11, 20, "achievement")]
        [TestCase(16, 20, "achievement")]
        [TestCase(17, 20, "weakest")]
        [TestCase(20, 20, "weakest")]
        public void ClubOutlookFollowsTheStrengthRank(int rank, int clubs, string expected) =>
            Assert.That(new CareerScreenText().ClubOutlook(rank, clubs), Does.Contain(expected));

        [TestCase(0L, "0")]
        [TestCase(500000L, "500000")]
        [TestCase(-2500L, "Overdrawn by 2500")]
        [TestCase(long.MinValue, "Overdrawn by 9223372036854775807")]
        public void AmountPutsADebtInWords(long amount, string expected) =>
            Assert.AreEqual(expected, new CareerScreenText().Amount("club.finance.balance", amount));

        [TestCase(100, true, 1f)]
        [TestCase(125, true, 1.25f)]
        [TestCase(200, true, 2f)]
        [TestCase(0, false, 1f)]
        [TestCase(110, false, 1f)]
        [TestCase(400, false, 1f)]
        [TestCase(-100, false, 1f)]
        public void OnlyAnOfferedTextSizeIsRead(int percent, bool isOffered, float scale)
        {
            Assert.AreEqual(isOffered, S0PresentationConfiguration.TryGetScale(percent, out float read));
            Assert.AreEqual(scale, read);
            Assert.DoesNotThrow(() => new S0PresentationConfiguration(read));
        }

        [Test]
        public void SquadLineupExplainsEmergencySelectionAndUnavailablePreviews()
        {
            var text = new CareerScreenText();
            PlayerRecord player = PlayerRecord.CreateDefault(7);
            var injured = new MedicalViewModel(InjurySeverity.Moderate, 2, 1, false);
            var emergency = new CareerSquadViewModel("Club", true, Array.AsReadOnly(new[]
            {
                new CareerSquadViewModel.Player(in player, 1, in injured, 5)
            }));
            Assert.That(text.LineupNote(in emergency), Does.Contain("includes an unavailable player"));
            CareerSquadViewModel.Player absent = emergency.Players[0];
            Assert.AreEqual("Injured, back about 7/3/2026; Banned, 5 matches", text.PlayerStatus(in emergency, in absent));
            Assert.AreEqual("Moderate injury, back about 7/3/2026; Banned, 5 matches", text.StatusDetail(in emergency, in absent));

            var healthy = new MedicalViewModel(InjurySeverity.None, 0, 0, true);
            var available = new CareerSquadViewModel.Player(in player, 1, in healthy, 0);
            var full = new CareerSquadViewModel("Club", true, Array.AsReadOnly(new[] { available }));
            Assert.AreEqual("", text.PlayerStatus(in full, in available));
            Assert.AreEqual("Available", text.StatusDetail(in full, in available));
            var banned = new CareerSquadViewModel.Player(in player, 1, in healthy, 1);
            Assert.AreEqual("Banned, 1 match", text.PlayerStatus(in full, in banned));
            Assert.That(text.LineupNote(in full), Does.Not.Contain("includes an unavailable player"));

            var incomplete = new CareerSquadViewModel("Club", true, Array.AsReadOnly(new[]
            {
                new CareerSquadViewModel.Player(in player, 0, in injured, 0)
            }));
            Assert.AreEqual("The squad cannot field a complete starting XI today.", text.LineupNote(in incomplete));
        }

        [Test]
        public void ContinueNoteNamesTheSaveThatContinueLoads()
        {
            using var temp = new TempSlots();
            var text = new CareerScreenText();
            var load = new LoadCareerSource(new CareerSessionHolder(), temp.Slots, RoundResolutionMode.QuickSimAll);
            Assert.AreEqual("", text.ContinueNote(default), "Nothing is claimed before the saves are read.");
            LoadCareerViewModel none = load.Project();
            Assert.AreEqual("No career save", text.ContinueNote(in none));

            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            load.Refresh();
            LoadCareerViewModel autosave = load.Project();
            Assert.AreEqual("Autosave", text.ContinueNote(in autosave));

            session.SaveTo(CareerSaveSlot.Manual2);
            load.Refresh();
            LoadCareerViewModel manual = load.Project();
            Assert.AreEqual(CareerSaveSlot.Manual2, manual.LatestSlot, "precondition: the manual save is newest.");
            Assert.AreEqual("Manual slot 2", text.ContinueNote(in manual));
        }

        [Test]
        public void HomeGivesTheAllClearOnlyFromLoadedSquadData()
        {
            var text = new CareerScreenText();
            PlayerRecord player = PlayerRecord.CreateDefault(7);
            var healthy = new MedicalViewModel(InjurySeverity.None, 0, 0, true);
            var hurt = new MedicalViewModel(InjurySeverity.Minor, 5, 0, false);
            CareerSquadViewModel Squad(in MedicalViewModel medical, int ban) => new CareerSquadViewModel("Club", true,
                Array.AsReadOnly(new[] { new CareerSquadViewModel.Player(in player, 1, in medical, ban) }));
            CareerSquadViewModel fit = Squad(in healthy, 0), suspended = Squad(in healthy, 2), injured = Squad(in hurt, 0), missing = default;

            Assert.AreEqual("Everyone is available", text.AvailabilityNote(in fit));
            Assert.AreEqual(1, injured.InjuredCount, "precondition: the squad snapshot carries the injury.");
            Assert.AreEqual("", text.AvailabilityNote(in injured));
            Assert.AreEqual("", text.AvailabilityNote(in suspended));
            Assert.AreEqual(0, missing.SuspendedCount, "precondition: a failed projection counts no suspensions.");
            Assert.AreEqual("Squad data is unavailable.", text.AvailabilityNote(in missing));
        }

        [Test]
        public void CompletedSeasonShowsTheRosterWithNoLineupPreview()
        {
            using var temp = new TempSlots();
            var holder = new CareerSessionHolder();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            holder.Set(session);
            var source = new CareerSquadSource(holder);
            Assert.IsTrue(source.Project().HasStartingEleven);

            CareerTestSupport.ProgressUntil(session, CareerProgressAction.StartNextSeason);
            CareerSquadViewModel completed = source.Project();
            Assert.IsTrue(completed.HasSquad);
            Assert.IsFalse(completed.HasRemainingFixture);
            Assert.IsFalse(completed.HasStartingEleven);
            Assert.AreEqual("Your club has no remaining fixture this season.",
                new CareerScreenText().LineupNote(in completed));
        }

        [TestCase(1)]
        [TestCase(2)]
        [TestCase(5)]
        public void StaticAvailabilityLabelsLetTheLocalePlaceTheCount(int count)
        {
            var text = new CareerScreenText(new[]
            {
                new TemplateCatalogue.StaticRow(new LocalizationKey("ui.career.injury.until"), "Recovery [{1}] — {0}"),
                new TemplateCatalogue.StaticRow(new LocalizationKey("ui.career.squad.banned"), "League ban [{0}]")
            }, new LocaleId("qps-ploc"));
            PlayerRecord player = PlayerRecord.CreateDefault(7);
            var injured = new MedicalViewModel(InjurySeverity.Moderate, count, 1, false);
            var absent = new CareerSquadViewModel.Player(in player, 0, in injured, count);
            var squad = new CareerSquadViewModel("Club", true, Array.AsReadOnly(new[] { absent }));
            Assert.AreEqual($"Recovery [7/{1 + count}/2026] — Moderate injury", text.InjuryText(in squad, in absent));
            Assert.That(text.StatusDetail(in squad, in absent), Does.EndWith(count == 1 ? "Banned, 1 match" : $"League ban [{count}]"));
        }

        [Test]
        public void CareerContentDoesNotChangeTheS0LoadedIdentity()
        {
            string before = new S0TextFormatter().ContentSha256;
            var text = new CareerScreenText();
            Assert.AreEqual("New career", text.Label("new"));
            Assert.AreEqual(before, new S0TextFormatter().ContentSha256);
            Assert.AreNotEqual(before, text.Text.ContentSha256);
            Assert.Throws<ArgumentException>(() => text.Label("action.demo"));
        }

        [Test]
        public void AuthoredCareerExpansionUsesTheSameTypedAdmission()
        {
            var rows = new[] { new TemplateCatalogue.StaticRow(new LocalizationKey("ui.career.new"), "[Expanded new career label]"),
                new TemplateCatalogue.StaticRow(new LocalizationKey("ui.career.choose.count"), "[Choose from {0} clubs ...]") };
            var text = new CareerScreenText(rows, new LocaleId("qps-ploc"));
            Assert.AreEqual("[Expanded new career label]", text.Label("new"));
            Assert.AreEqual("[Choose from 20 clubs ...]", text.Text.Format("clubs", "choose.count", 20));
            Assert.Throws<ArgumentException>(() => new CareerScreenText(new[] {
                new TemplateCatalogue.StaticRow(new LocalizationKey("ui.career.choose.count"), "Missing required name") }));
            Assert.Throws<ArgumentException>(() => new CareerScreenText(new[] {
                new TemplateCatalogue.StaticRow(new LocalizationKey("ui.s0.action.demo"), "Wrong catalogue") }));
        }

        [TestCase(CareerSlotState.Empty, "Empty", "")]
        [TestCase(CareerSlotState.Damaged, "", "The save file is damaged or cannot be read.")]
        public void ASlotWithoutCareerFacts_IsNamedAndExplained(CareerSlotState state, string line, string problem)
        {
            var text = new CareerScreenText();
            CareerSlotSummary row = CareerSlotSummary.Without(CareerSaveSlot.Manual1, state);
            Assert.AreEqual("Manual slot 1", text.SaveTitle(in row));
            Assert.AreEqual(line, text.SaveSlotLine(in row));
            Assert.AreEqual("", text.SaveFacts(in row));
            Assert.AreEqual(problem, text.SaveProblem(in row));
        }

        [TestCase(CareerSlotState.Ready, "")]
        [TestCase(CareerSlotState.Incompatible, "It was saved by a different version of the game.")]
        public void ASaveCardShowsTheCareer_AndWhyItCannotBeLoaded(CareerSlotState state, string problem)
        {
            var text = new CareerScreenText();
            var row = new CareerSlotSummary(CareerSaveSlot.Manual2, state, 1, 8, 42, 0, "Test Club", 0, 91, 12, 38, 15,
                new DateTime(2026, 12, 31, 21, 5, 0, DateTimeKind.Local).ToUniversalTime(), 7, 266);
            Assert.AreEqual("Test Club", text.SaveTitle(in row));
            Assert.AreEqual("Season 2026/27, 9/30/2026 | 12 of 38 played | 15th", text.SaveFacts(in row));
            Assert.AreEqual("Manual slot 2 | Saved 12/31/2026, 9:05 PM", text.SaveSlotLine(in row));
            Assert.AreEqual("Test Club | Manual slot 2 | Saved 12/31/2026, 9:05 PM", text.SaveToDelete(in row));
            Assert.AreEqual(problem, text.SaveProblem(in row));
        }

        [TestCase(0, "12:00 AM")]
        [TestCase(11, "11:00 AM")]
        [TestCase(12, "12:00 PM")]
        [TestCase(13, "1:00 PM")]
        public void TheSaveTimeUsesATwelveHourClock(int hour, string expected)
        {
            var row = new CareerSlotSummary(CareerSaveSlot.Autosave, CareerSlotState.Ready, 1, 8, 42, 0, "Test Club", 0, 0, 0, 38, 4,
                new DateTime(2027, 1, 5, hour, 0, 0, DateTimeKind.Local).ToUniversalTime());
            var text = new CareerScreenText();
            Assert.AreEqual("Autosave | Saved 1/5/2027, " + expected, text.SaveSlotLine(in row));
            Assert.AreEqual("7/1/2026 | 0 of 38 played", text.SaveFacts(in row),
                "Nobody has a place before the first match, and an older save does not record its season's days.");
        }

        [Test]
        public void SaveTextCachesKeepEachCardsTextAcrossARefresh()
        {
            var text = new CareerScreenText();
            var first = new CareerSlotSummary(CareerSaveSlot.Manual1, CareerSlotState.Ready, 1, 8, 42, 0, "Test Club", 0, 91, 12, 38, 15);
            var second = new CareerSlotSummary(CareerSaveSlot.Manual2, CareerSlotState.Ready, 2, 8, 42, 0, "Test Club", 0, 98, 13, 38, 14);
            string before = text.SaveFacts(in first);
            text.SaveFacts(in second);
            Assert.AreSame(before, text.SaveFacts(in first));
        }

        [Test]
        public void TableZonesNameTheirPlaces()
        {
            var text = new CareerScreenText();
            Assert.AreEqual("Top European cup (1)", text.Zone(CareerTableZone.TopEuropeanCup, 1, 1));
            Assert.AreEqual("Other European cups (2-4)", text.Zone(CareerTableZone.OtherEuropeanCups, 2, 4));
            Assert.AreEqual("Relegation play-off (17-18)", text.Zone(CareerTableZone.RelegationPlayOff, 17, 18));
            Assert.AreEqual("Relegation (19-20)", text.Zone(CareerTableZone.Relegation, 19, 20));
        }

        [Test]
        public void NeutralChangeAndSelectionCopyAreSeparateFromTheStartAction()
        {
            var text = new CareerScreenText();
            Assert.AreEqual("No recent action", text.Label("change.None"));
            Assert.AreNotEqual(text.Label("start"), text.Label("selection.ready"));
            StringAssert.Contains("release-readiness checkpoint", text.Label("warning"));
        }

        [Test]
        public void HomeAndResultTextUseTheOwningSnapshots()
        {
            using var temp = new TempSlots();
            var holder = new CareerSessionHolder();
            holder.Set(CareerTestSupport.StartQuick(temp.Slots));
            var source = new CareerHomeSource(holder);
            var text = new CareerScreenText();
            CareerHomeViewModel home = source.Project();
            Assert.AreEqual($"{home.ManagedClubName} | Season 2026/27, 7/1/2026 | Position {home.LeaguePosition} | " +
                $"Rounds 0/{home.RoundCount}", text.Overview(in home));
            Assert.AreEqual($"2026/27 | 0 of {home.RoundCount} played", text.SeasonPlayed(in home));
            Assert.AreEqual("7/8/2026 | Matchday 1", text.When("next", home.NextFixtureDay, home.NextFixtureRoundIndex));
            Assert.AreEqual("Last action: Career started", text.LastAction(in home));
            var cells = new string[CareerTables.League.Count];
            text.WriteTableRow(in home, 0, cells);
            StringAssert.Contains(home.TableClubNames[0], cells[1]);
            Assert.AreEqual("Results", text.ResultsHeading(in home));
            CareerTestSupport.ProgressUntil(holder.Require(), CareerProgressAction.PlayMatchday);
            home = source.Project();
            Assert.AreEqual("Play matchday 1", text.Progress(in home));
            holder.Require().Progress();
            home = source.Project();
            Assert.AreEqual("Matchday 1 results", text.ResultsHeading(in home));
            Assert.AreEqual("Advance one day", text.Progress(in home));

            const int differenceColumn = (int)CareerTables.LeagueColumn.GoalDifference;
            Assert.AreEqual("GD", text.Label(CareerTables.League[differenceColumn].HeadingRole));
            bool hasNegative = false;
            for (int i = 0; i < home.Table.Count; i++)
            {
                text.WriteTableRow(in home, i, cells);
                Assert.AreEqual(home.Table[i].GoalDifference.ToString("+0;-0;0", CultureInfo.InvariantCulture), cells[differenceColumn]);
                Assert.AreEqual(home.Table[i].Points.ToString(CultureInfo.InvariantCulture), cells[differenceColumn + 1]);
                hasNegative |= home.Table[i].GoalDifference < 0;
            }
            Assert.IsTrue(hasNegative, "The test must exercise a signed goal difference.");
        }

        /// <summary>Day 0 is July 1, 2026. Leap days count, and the largest day a save can hold still has a date.</summary>
        [TestCase(0u, "7/1/2026")]
        [TestCase(98u, "10/7/2026")]
        [TestCase(184u, "1/1/2027")]
        [TestCase(608u, "2/29/2028")]
        [TestCase(146097u, "7/1/2426")]
        [TestCase(uint.MaxValue, "7/20/11761247")]
        public void AWorldDayIsShownAsMonthDayYear(uint day, string expected) =>
            Assert.AreEqual(expected, new CareerScreenText().Date("date", day));

        /// <summary>The teens end in "th" in every hundred.</summary>
        [TestCase(1, "1st")]
        [TestCase(2, "2nd")]
        [TestCase(3, "3rd")]
        [TestCase(4, "4th")]
        [TestCase(11, "11th")]
        [TestCase(12, "12th")]
        [TestCase(13, "13th")]
        [TestCase(20, "20th")]
        [TestCase(21, "21st")]
        [TestCase(111, "111th")]
        [TestCase(122, "122nd")]
        public void APlaceIsAnOrdinal(int place, string expected) =>
            Assert.AreEqual(expected, new CareerScreenText().Place("place", place));

        /// <summary>The scoreline keeps the home side first; the outcome in words is from the asked club's side.</summary>
        [TestCase(2, 1, "Won", "Lost")]
        [TestCase(0, 3, "Lost", "Won")]
        [TestCase(1, 1, "Drew", "Drew")]
        public void OutcomeIsReadFromEachSideOfTheSameScore(int homeGoals, int awayGoals, string forHome, string forAway)
        {
            var text = new CareerScreenText();
            var result = new MatchResult(4, 9, homeGoals, awayGoals, 0, 7);
            Assert.AreEqual(homeGoals + " - " + awayGoals, text.Score("score", in result));
            Assert.AreEqual(forHome, text.Outcome(in result, 4));
            Assert.AreEqual(forAway, text.Outcome(in result, 9));
        }

        /// <summary>The placeholder badge uses at most two initials and never the letters of "FC".</summary>
        [TestCase("Ashford Town", "AT")]
        [TestCase("Fernbrook FC", "F")]
        [TestCase("Queen of the South", "QO")]
        [TestCase("", "")]
        [TestCase(null, "")]
        public void ClubInitialsComeFromTheDisplayName(string name, string expected) =>
            Assert.AreEqual(expected, CareerScreenText.Initials(name));

        /// <summary>The save menu says what each manual slot holds before it is replaced.</summary>
        [Test]
        public void SlotContentsNameWhatASaveWouldReplace()
        {
            var text = new CareerScreenText();
            Assert.AreEqual("Empty", text.SlotContents(CareerSlotSummary.Without(CareerSaveSlot.Manual1, CareerSlotState.Empty)));
            StringAssert.Contains("cannot load",
                text.SlotContents(CareerSlotSummary.Without(CareerSaveSlot.Manual1, CareerSlotState.Damaged)));
            var row = new CareerSlotSummary(CareerSaveSlot.Manual2, CareerSlotState.Ready, 1, 8, 42, 0,
                "Test Club", 0, 35, 5, 38, 15, seasonFirstDay: 7, seasonLastDay: 266);
            Assert.AreEqual("Season 2026/27, 8/5/2026 | Round 5/38 | Position 15", text.SlotContents(in row));
        }

        [Test]
        public void AFixtureStatusFollowsTheMatch()
        {
            using var temp = new TempSlots();
            var holder = new CareerSessionHolder();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            holder.Set(session);
            var source = new CareerHomeSource(holder);
            var text = new CareerScreenText();
            CareerHomeViewModel home = source.Project();
            CareerFixtureView fixture = home.Fixtures[0];
            Assert.AreEqual("Upcoming", text.FixtureStatus("status", in fixture, home.ManagedClubId, home.WorldDay));
            CareerTestSupport.ProgressUntil(session, CareerProgressAction.PlayMatchday);
            home = source.Project();
            Assert.AreEqual("Today", text.FixtureStatus("status", in fixture, home.ManagedClubId, home.WorldDay));
            session.Progress();
            home = source.Project();
            fixture = home.Fixtures[0];
            Assert.IsTrue(home.TryGetLastMatch(out CareerFixtureResult last));
            Assert.AreEqual(last.Result.HomeGoals + " - " + last.Result.AwayGoals + " " + text.Outcome(in last.Result, home.ManagedClubId),
                text.FixtureStatus("status", in fixture, home.ManagedClubId, home.WorldDay));
        }

        /// <summary>A season is named by the years its first and last round fall in.</summary>
        [TestCase(2026, 7, 8, 2027, 3, 24, "2026/27")]
        [TestCase(2028, 3, 29, 2028, 12, 13, "2028")]
        [TestCase(2028, 1, 1, 2028, 12, 31, "2028")]
        [TestCase(2099, 8, 1, 2100, 5, 1, "2099/00")]
        public void ASeasonIsNamedByItsYears(int year, int month, int day, int lastYear, int lastMonth, int lastDay, string expected)
        {
            var start = new DateTime(2026, 7, 1);
            Assert.AreEqual(expected, new CareerScreenText().SeasonName("season",
                (uint)(new DateTime(year, month, day) - start).Days, (uint)(new DateTime(lastYear, lastMonth, lastDay) - start).Days));
        }

        [Test]
        public void TheCalendarNamesItsMonthInTheAuthoredLocale()
        {
            using var temp = new TempSlots();
            var holder = new CareerSessionHolder();
            holder.Set(CareerTestSupport.StartQuick(temp.Slots));
            CareerHomeViewModel home = new CareerHomeSource(holder).Project();
            CareerCalendarMonth july = CareerCalendarMonth.At(in home, 0), march = CareerCalendarMonth.At(in home, uint.MaxValue);
            var text = new CareerScreenText();
            Assert.AreEqual("July 2026", text.Month(in july));
            Assert.AreEqual("March 2027", text.Month(in march));
            var localized = new CareerScreenText(new[]
            {
                new TemplateCatalogue.StaticRow(new LocalizationKey("ui.career.month.title"), "{1} - {0}"),
                new TemplateCatalogue.StaticRow(new LocalizationKey("ui.career.month.7"), "[July]")
            }, new LocaleId("qps-ploc"));
            Assert.AreEqual("2026 - [July]", localized.Month(in july));
        }

        [TestCase(7, 3, "2.3")]
        [TestCase(5, 2, "2.5")]
        [TestCase(0, 4, "0.0")]
        [TestCase(39, 20, "2.0")]
        [TestCase(0, 0, "-")]
        public void PerMatchRoundsToOneDecimal(int goals, int played, string expected) =>
            Assert.AreEqual(expected, new CareerScreenText().PerMatch("rate", goals, played));

        /// <summary>Each match is own goals, other goals and the place after it; the last one gets the headlines.</summary>
        [TestCase("2-1@4", "Own FC beat Rival 2-1", "Own FC start the season in 4th place", "Own FC win in front of their own fans")]
        [TestCase("0-0@4 1-4@9", "Heavy defeat: Rival beat Own FC 4-1", "Own FC drop to 9th place", "Own FC lose away from home")]
        [TestCase("1-0@2 4-1@1", "Big win: Own FC beat Rival 4-1", "Own FC go top of the table", "Own FC: 2 wins in a row")]
        [TestCase("1-0@1 0-0@1", "No goals between Own FC and Rival", "Own FC stay top of the table", "Own FC draw away from home")]
        [TestCase("1-0@3 0-0@3 2-2@3", "Own FC and Rival draw 2-2", "Own FC stay in 3rd place", "Own FC: 3 matches without a defeat")]
        [TestCase("0-1@8 0-0@8 1-1@8", "Own FC and Rival draw 1-1", "Own FC stay in 8th place", "Own FC: 3 matches without a win")]
        [TestCase("0-1@9 0-1@9 0-0@9 1-0@7", "Own FC beat Rival 1-0", "Own FC climb to 7th place", "Own FC win after 3 matches without a victory")]
        [TestCase("1-0@2 1-0@2 0-0@2 0-2@5", "Rival beat Own FC 2-0", "Own FC drop to 5th place", "Own FC lose after 3 matches without a defeat")]
        [TestCase("0-1@9 0-1@9", "Rival beat Own FC 1-0", "Own FC stay in 9th place", "Own FC: 2 defeats in a row")]
        public void HeadlinesFollowTheScoreTheTableAndTheRun(string season, string result, string table, string run)
        {
            string[] matches = season.Split(' ');
            var fixtures = new CareerFixtureView[matches.Length + 1];
            for (int i = 0; i < fixtures.Length; i++)
            {
                // Home and away matches alternate, so both sides of a score are read.
                bool isHome = i % 2 == 0, isPlayed = i < matches.Length;
                int[] parts = isPlayed ? Array.ConvertAll(matches[i].Split('-', '@'), int.Parse) : new int[3];
                MatchResult score = !isPlayed ? default : isHome ? new MatchResult(1, 2, parts[0], parts[1], i, (uint)i)
                    : new MatchResult(2, 1, parts[1], parts[0], i, (uint)i);
                fixtures[i] = new CareerFixtureView(i, (uint)i, 2, "Rival", isHome, isPlayed, in score, parts[2], 0);
            }

            var headlines = new string[CareerMatchCoverage.HEADLINE_COUNT];
            var text = new CareerScreenText();
            CareerMatchCoverage.Write(text, "Own FC", fixtures, matches.Length - 1, headlines);
            Assert.AreEqual(new[] { result, table, run }, headlines);
            Assert.Throws<ArgumentException>(() => CareerMatchCoverage.Write(text, "Own FC", fixtures, matches.Length, headlines),
                "a match that is not played has no headlines.");
        }
    }
}
#region VersionHistory
// | Version | Date | Author | Notes |
// | 1.0 | 2026-11-03 | — | Career copy isolation, pseudo-locale schemas, save states and real Home/result text. |
// | 1.1 | 2026-11-04 | — | Cover translated slot composition, per-row caching and neutral/release-checkpoint copy. |
// | 1.2 | 2026-11-19 | — | Cover localized list and calendar rows and their matchday and played states. |
// | 1.3 | 2026-11-19 | — | Cover the paged fixture list, its position heading and paging labels. |
// | 1.4 | 2026-11-19 | — | Verify localized scorelines and signed goal differences. |
// | 1.5 | 2026-11-20 | — | Cover the standings page heading and the Higher / Your / Lower position labels. |
// | 1.6 | 2026-12-21 | — | Cover inspection fallbacks and localized quantity labels. |
// | 1.9 | 2026-12-27 | — | Per-panel text: overview, countdown, outcomes, initials, slot contents and player status. |
// | 1.10 | 2026-12-28 | — | Continue names its save; Home gives the all-clear only from loaded squad data. |
// | 1.11 | 2026-12-29 | — | The all-clear is refused by an injury in the squad snapshot. |
// | 1.16 | 2026-12-29 | — | Club outlook per strength rank; only an offered text size is read from the settings. |
// | 1.17 | 2026-12-29 | — | Money amounts, including a debt. |
// | 1.18 | 2026-12-30 | — | Dates, ordinal places, the numbered matchday action and the signed goal difference. |
// | 1.19 | 2026-12-30 | — | A played fixture shows its score and outcome. |
// | 1.20 | 2026-12-31 | — | Save cards: career facts, time saved, why a save cannot be loaded, and the delete question. |
// | 1.21 | 2026-12-31 | — | Goals per match, and headlines from the score, the table and the run of results. |
// | 1.22 | 2026-12-31 | — | Seasons named by years, and the calendar's month title. |
// | 1.23 | 2026-12-31 | — | Absences name the expected return date. |
// | 1.24 | 2026-12-31 | — | League headings are read from CareerTables. |
#endregion
