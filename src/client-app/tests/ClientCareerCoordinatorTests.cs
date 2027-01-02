// File:     src/client-app/tests/ClientCareerCoordinatorTests.cs
// Created:  2026-11-03
// Modified: 2026-12-31 (Squad carries the injuries and bans)
// Modified (prior): 2026-12-31 (lock file)
// Modified (prior): 2026-12-31 (PR #607 review: delete only the confirmed save)
// Modified (prior): 2026-12-31
// Modified (prior): 2026-12-27 (availability read from the squad snapshot, not a text block)
// Modified (prior): 2026-12-21
// Modified (prior): 2026-11-19
// Modified (prior): 2026-11-18
// Modified (prior): 2026-11-05 (AR-3 M1: assert one localized career formatter is retained for binding.)
// Author:   —
// Spec:     docs/tracking/interactive-unity-client-design.md §5-P7 (P7b), §5-P8, Code Standards #20
// Purpose:  Lock worker/UI ownership, cached publication, guarded navigation, persistence and failure recovery.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;

using NUnit.Framework;

using TacticalDirector.ClubFinances;
using TacticalDirector.Discipline;
using TacticalDirector.InjuriesMedical;
using TacticalDirector.Localization;
using TacticalDirector.SeasonSave;
using TacticalDirector.Transfers;

using ClubFinanceState = TacticalDirector.ClubFinances.ClubFinances;
using TacticalDirector.UiFramework;

namespace TacticalDirector.ClientApp.Tests
{
    [TestFixture]
    public sealed class ClientCareerCoordinatorTests
    {
        private sealed class Harness : IDisposable
        {
            internal readonly TempSlots Temp = new TempSlots();
            internal readonly Queue<Action> Work = new Queue<Action>();
            internal readonly ClientCareerCoordinator Career;
            internal readonly ClientScreenFlow Flow;

            internal Harness(CareerScreenText screenText = null)
            {
                Career = new ClientCareerCoordinator(Temp.Directory, RoundResolutionMode.QuickSimAll, Work.Enqueue, screenText);
                Flow = Compose(Career);
                Career.Initialize();
                Finish();
            }

            internal Thread StartWorker() => StartThread(Work.Dequeue());

            internal void RunWorker()
            {
                Assert.IsTrue(StartWorker().Join(TimeSpan.FromSeconds(30)), "Career operation did not finish.");
            }

            internal void Finish()
            {
                RunWorker();
                Career.Refresh();
            }

            internal void Start()
            {
                Career.OpenNewCareer(CareerTestSupport.WORLD_SEED);
                Finish();
                Career.SelectClub(CareerTestSupport.MANAGED_CLUB);
                Career.StartCareer();
                Finish();
            }

            public void Dispose()
            {
                while (Work.Count > 0) Finish();
                Career.Dispose();
                Temp.Dispose();
            }
        }

        private static ClientScreenFlow Compose(ClientCareerCoordinator career)
        {
            var flow = new ClientScreenFlow(
                new ScreenRegistration(ClientScreens.MainMenu, null, null),
                new ScreenRegistration(ClientScreens.TacticsSetup, null, null),
                new ScreenRegistration(ClientScreens.MatchView, null, null),
                new ScreenRegistration(ClientScreens.PostMatchReport, null, null),
                career.HomeRegistration, career.NewRegistration, career.LoadRegistration,
                career.TransfersRegistration, career.FinancesRegistration,
                career.SquadRegistration);
            career.AttachFlow(flow);
            return flow;
        }

        [Test]
        public void InitializeDoesNotTouchDiskUntilWorker_AndPublishesOnlyOnUiRefresh()
        {
            using var temp = new TempSlots();
            string path = Path.Combine(temp.Directory, "lazy-store");
            Action pending = null;
            using var career = new ClientCareerCoordinator(path, RoundResolutionMode.QuickSimAll, work => pending = work);
            Compose(career);
            Assert.IsFalse(Directory.Exists(path));
            career.Initialize();
            Assert.IsTrue(career.IsBusy);
            Assert.IsFalse(Directory.Exists(path));
            Assert.IsNull(career.Load.Slots);
            pending();
            Assert.IsTrue(Directory.Exists(path));
            Assert.IsTrue(career.IsBusy, "Worker completion alone cannot publish or navigate.");
            Assert.IsNull(career.Load.Slots);
            career.Refresh();
            Assert.IsTrue(career.IsInitialized);
            Assert.IsFalse(career.IsBusy);
            Assert.AreEqual(CareerSaveSlots.SlotCount, career.Load.Slots.Count);
        }

        [Test]
        public void InjectedCareerCopy_IsTheSharedAdmittedFormatterForUiBinding()
        {
            var selectedRows = new[]
            {
                new TemplateCatalogue.StaticRow(
                    new LocalizationKey("ui.career.new"), "[Translated new career]"),
                new TemplateCatalogue.StaticRow(
                    new LocalizationKey("ui.career.entry.failed"), "[Translated entry failure]")
            };
            var localized = new CareerScreenText(selectedRows, new LocaleId("qps-ploc"));
            using var h = new Harness(localized);

            Assert.AreSame(localized, h.Career.ScreenText,
                "The host binding must consume the exact formatter used for coordinator error copy.");
            Assert.AreEqual("[Translated new career]", h.Career.ScreenText.Label("new"));
            Assert.AreEqual("[Translated entry failure]", h.Career.ScreenText.Label("entry.failed"));
        }

        [Test]
        public void StartPublishesTheChosenCareer_AndReplacesTheFormOnlyAfterCompletion()
        {
            using var h = new Harness();
            h.Career.OpenNewCareer(CareerTestSupport.WORLD_SEED);
            Assert.AreEqual(ClientScreens.NewCareer, h.Flow.Current);
            Assert.IsNull(h.Career.NewCareer.Clubs);
            Assert.Throws<InvalidOperationException>(() => h.Career.SelectClub(CareerTestSupport.MANAGED_CLUB));
            h.Finish();
            Assert.IsFalse(h.Career.CanStart);
            h.Career.SelectClub(CareerTestSupport.MANAGED_CLUB);
            Assert.IsTrue(h.Career.CanStart);
            h.Career.StartCareer();
            Assert.IsFalse(h.Career.CanStart);
            h.RunWorker();
            Assert.AreEqual(ClientScreens.NewCareer, h.Flow.Current);
            Assert.IsFalse(h.Career.Home.HasCareer);
            h.Career.Refresh();
            Assert.AreEqual(ClientScreens.CareerHome, h.Flow.Current);
            Assert.AreEqual(CareerTestSupport.MANAGED_CLUB, h.Career.Home.ManagedClubId);
            Assert.IsTrue(h.Career.Load.CanContinue, "Start autosaves before success is published.");
            h.Career.QuitToMainMenu();
            Assert.AreEqual(ClientScreens.MainMenu, h.Flow.Current);
            Assert.IsFalse(h.Career.Home.HasCareer);
        }

        [Test]
        public void TransferOffer_RunsOnTheWorker_AndPublishesItsTypedOutcomeAndFreshSnapshots()
        {
            using var h = new Harness();
            h.Start();
            Assert.IsTrue(h.Career.TransferMarket.IsWindowOpen, "Start publishes the market snapshot.");
            Assert.IsTrue(h.Career.Finances.HasCareer, "Start publishes the finance snapshot.");
            Assert.Throws<InvalidOperationException>(() => h.Career.SubmitTransfer(
                new TacticalDirector.Transfers.Offer(0, 0, 1L, 1L, 1, true)), "offers only on Transfers");

            h.Career.OpenTransfers();
            Assert.AreEqual(ClientScreens.Transfers, h.Flow.Current);
            TransferMarketViewModel before = h.Career.TransferMarket;
            TransferPlayerRow own = default;
            foreach (TransferPlayerRow row in before.Players)
            {
                if (row.IsManaged) { own = row; break; }
            }

            int buyer = -1;
            foreach (TransferClubRow club in before.Clubs)
            {
                if (!club.IsManaged) { buyer = club.ClubId; break; }
            }

            // A sale at fee 1 is at or below every club's value, so it is Accepted.
            h.Career.SubmitTransfer(new TacticalDirector.Transfers.Offer(own.PlayerId, buyer, 1L, 0L, 1, false));
            Assert.IsTrue(h.Career.IsBusy);
            Assert.IsFalse(h.Career.LastTransferResult.HasValue, "nothing is published before Refresh");
            Assert.AreSame(before.Players, h.Career.TransferMarket.Players, "the cached snapshot is untouched while work runs");
            h.Finish();

            Assert.IsTrue(h.Career.LastTransferResult.HasOutcome);
            Assert.AreEqual(TacticalDirector.Transfers.TransferSubmissionOutcome.Accepted, h.Career.LastTransferResult.Outcome);
            Assert.AreEqual(own.PlayerId, h.Career.LastTransferResult.Offer.PlayerId, "M3: the result carries the submitted offer");
            Assert.IsFalse(h.Career.LastTransferResult.Offer.IsBuy);
            Assert.IsNull(h.Career.LastError);
            Assert.IsNull(h.Career.LastProjectionError);
            Assert.AreEqual(ClientScreens.Transfers, h.Flow.Current, "an offer never navigates");
            Assert.AreEqual(before.ManagedSquadCount - 1, h.Career.TransferMarket.ManagedSquadCount);
            Assert.AreEqual(before.TransferCeiling, h.Career.Finances.TransferBudget);

            h.Career.CloseTransfers();
            Assert.IsFalse(h.Career.LastTransferResult.HasValue, "leaving clears the result line");
            h.Career.OpenClubFinances();
            Assert.AreEqual(ClientScreens.ClubFinances, h.Flow.Current);
            h.Career.CloseClubFinances();
            Assert.AreEqual(ClientScreens.CareerHome, h.Flow.Current);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void ResumedOptionalEmptyTransfers_IsTypedUnavailableWithoutStateChange(bool retainWiredMarket)
        {
            using var h = new Harness();
            h.Start();
            TransferMarketViewModel wired = h.Career.TransferMarket;
            TransferPlayerRow own = FirstRow(wired, true);
            var offer = new TacticalDirector.Transfers.Offer(own.PlayerId, FirstOtherClub(wired), 1L, 0L, 1, false);

            // Use the public current-format writer with every career subsystem except optional #31.
            SeasonSaveContents contents = h.Temp.Slots.Load(CareerSaveSlot.Autosave);
            var career = PlayerCareerStates.FromBlocks(
                contents.TrainingClubs, contents.MedicalClubs, contents.AppearanceClubs, injuryOccurrenceEnabled: true);
            var unwired = new SeasonLoop(contents.World, contents.Season, RoundResolutionMode.QuickSimAll,
                career, null, contents.Progression, contents.Discipline, contents.Finances, transfersOrNull: null);
            h.Temp.Slots.Write(CareerSaveSlot.Manual1, unwired, contents.World.WorldSeed, h.Career.Home.ManagedClubName);
            Assert.AreEqual(SeasonSaveConstants.SEASON_SAVE_FORMAT_VERSION,
                h.Temp.Slots.Describe(CareerSaveSlot.Manual1).SeasonSaveFormatVersion);
            Assert.IsNull(h.Temp.Slots.Load(CareerSaveSlot.Manual1).Transfers, "optional block is empty, not damaged");

            if (retainWiredMarket)
            {
                // Preserve the old cached view through the host-free navigation/projection seams.
                h.Flow.QuitToMainMenu();
                h.Career.ProjectionProbe = kind =>
                {
                    if (kind == ClientCareerCoordinator.ProjectionKind.TransferMarket)
                        throw new InvalidOperationException("injected retained wired market");
                };
            }
            else h.Career.QuitToMainMenu();

            h.Career.ContinueCareer();
            h.Finish();
            Assert.AreEqual(ClientScreens.CareerHome, h.Flow.Current);
            Assert.IsTrue(h.Career.Home.HasCareer);
            Assert.AreEqual(CareerSaveSlot.Manual1, h.Career.Load.LatestSlot, "Continue resumed the optional-empty save");
            Assert.IsNull(h.Career.LastError);
            Assert.AreEqual(retainWiredMarket, h.Career.TransferMarket.IsTransfersWired);
            if (retainWiredMarket) Assert.AreSame(wired.Players, h.Career.TransferMarket.Players);
            h.Career.ProjectionProbe = null;
            CareerHomeViewModel before = h.Career.Home;
            ClubFinancesViewModel financesBefore = h.Career.Finances;
            byte[] savedBefore = File.ReadAllBytes(h.Temp.Slots.SavePath(CareerSaveSlot.Manual1));

            h.Career.OpenTransfers();
            h.Career.SubmitTransfer(in offer);
            Assert.AreEqual(1, h.Work.Count, "capability is checked on the serialized worker");
            Assert.IsFalse(h.Career.LastTransferResult.HasValue);
            h.Finish();
            Assert.IsTrue(h.Career.LastTransferResult.HasValue);
            Assert.IsFalse(h.Career.LastTransferResult.HasOutcome);
            Assert.AreEqual(TransferOfferIssue.TransfersUnavailable, h.Career.LastTransferResult.Issue);
            Assert.AreEqual(offer, h.Career.LastTransferResult.Offer);
            Assert.IsNull(h.Career.LastError);
            Assert.IsNull(h.Career.LastProjectionError);
            Assert.IsFalse(h.Career.IsBusy);
            Assert.AreEqual(ClientScreens.Transfers, h.Flow.Current);
            Assert.IsFalse(h.Career.TransferMarket.IsTransfersWired);
            Assert.AreEqual(before.WorldDay, h.Career.Home.WorldDay);
            Assert.AreEqual(before.RoundsPlayed, h.Career.Home.RoundsPlayed);
            Assert.AreEqual(financesBefore.Balance, h.Career.Finances.Balance);
            Assert.AreEqual(financesBefore.ContractCount, h.Career.Finances.ContractCount);
            Assert.AreEqual(financesBefore.CommittedTransferSpend, h.Career.Finances.CommittedTransferSpend);
            h.Career.CloseTransfers();
            h.Career.SaveTo(CareerSaveSlot.Manual2);
            h.Finish();
            Assert.IsNull(h.Career.LastError);
            CollectionAssert.AreEqual(savedBefore, File.ReadAllBytes(h.Temp.Slots.SavePath(CareerSaveSlot.Manual2)),
                "the refused offer changes no serialized subsystem, roster, finance or RNG state");
        }

        [TestCase(true)]
        [TestCase(false)]
        public void SeasonInspectionReadsResumedRosterAndAvailabilityWithoutProgressing(bool hasSavedBan)
        {
            using var h = new Harness();
            Assert.Throws<InvalidOperationException>(h.Career.OpenCareerSquad);
            h.Start();
            CareerSquadViewModel initial = h.Career.Squad;
            Assert.AreEqual(11, initial.Players.Count(player => player.StartingSlot > 0));
            Assert.AreEqual(0, initial.InjuredCount);
            Assert.AreEqual(0, initial.SuspendedCount);

            // An injured starter misses selection. When discipline is wired, the same
            // player is also listed under league suspensions.
            CareerSquadViewModel.Player missing = initial.Players.First(player => player.StartingSlot == 5);
            SeasonSaveContents contents = h.Temp.Slots.Load(CareerSaveSlot.Autosave);
            int club = h.Career.Home.ManagedClubId;
            ClubInjuryStates medical = contents.MedicalClubs.Single(block => block.ClubId == club);
            int index = Array.IndexOf(medical.PlayerIds, missing.Id);
            medical.States[index].Severity = InjurySeverity.Moderate;
            medical.States[index].RecoveryRemaining = 4;
            medical.States[index].InjuryCount = 1;
            var career = PlayerCareerStates.FromBlocks(contents.TrainingClubs, contents.MedicalClubs,
                contents.AppearanceClubs, injuryOccurrenceEnabled: true);
            DisciplineState discipline = hasSavedBan ? DisciplineState.FromEntries(new[]
            {
                new DisciplineEntry(missing.Id, DisciplineConstants.LeagueCompetitionKey, 0, 2)
            }) : null;
            var loop = new SeasonLoop(contents.World, contents.Season, RoundResolutionMode.QuickSimAll,
                career, null, contents.Progression, discipline, contents.Finances, contents.Transfers);
            h.Temp.Slots.Write(CareerSaveSlot.Manual1, loop, contents.World.WorldSeed, initial.ClubName);

            h.Career.QuitToMainMenu();
            Assert.IsFalse(h.Career.Squad.HasSquad);
            h.Career.OpenLoadCareer(); h.Finish();
            h.Career.LoadCareer(CareerSaveSlot.Manual1); h.Finish();
            Assert.IsNull(h.Career.LastError);
            Assert.IsNull(h.Career.LastProjectionError);
            uint day = h.Career.Home.WorldDay;

            h.Career.OpenCareerSquad();
            Assert.AreEqual(ClientScreens.CareerSquad, h.Flow.Current);
            Assert.IsNull(h.Flow.CurrentRegistration.Dispatcher);
            var source = (IViewModelSource<CareerSquadViewModel>)h.Flow.CurrentRegistration.ViewModelSource;
            CareerSquadViewModel resumed = source.Project();
            Assert.AreEqual(initial.Players.Count, resumed.Players.Count);
            Assert.AreEqual(11, resumed.Players.Count(player => player.StartingSlot > 0));
            Assert.AreEqual(0, resumed.Players.Single(player => player.Id == missing.Id).StartingSlot);
            Assert.AreEqual(missing.Name, resumed.Players.Single(player => player.Id == missing.Id).Name);
            Assert.Throws<InvalidOperationException>(h.Career.Progress);
            Assert.AreEqual(day, resumed.WorldDay);
            CareerSquadViewModel.Player absent = resumed.Players.Single(player => player.Id == missing.Id);
            Assert.AreEqual(1, resumed.InjuredCount);
            string returns = h.Career.ScreenText.Date("expected", day + 4);
            Assert.AreEqual("Moderate injury, back about " + returns, h.Career.ScreenText.InjuryText(in resumed, in absent));
            Assert.AreEqual(hasSavedBan ? 1 : 0, resumed.SuspendedCount,
                "an empty discipline tally must not list a suspension");
            Assert.AreEqual("Injured, back about " + returns + (hasSavedBan ? "; Banned, 2 matches" : ""),
                h.Career.ScreenText.PlayerStatus(in resumed, in absent));
            h.Career.CloseCareerSquad();
            Assert.AreEqual(ClientScreens.CareerHome, h.Flow.Current);
            Assert.AreEqual(day, h.Career.Home.WorldDay);
            Assert.IsEmpty(h.Work);
        }

        [Test]
        public void FailedSquadProjectionClearsStaleAvailabilityAndRecoversAfterNextOperation()
        {
            using var h = new Harness();
            h.Start();
            h.Career.ProjectionProbe = kind =>
            {
                if (kind == ClientCareerCoordinator.ProjectionKind.Squad)
                    throw new InvalidOperationException("Injected squad projection failure.");
            };
            h.Career.SaveTo(CareerSaveSlot.Manual1); h.Finish();
            Assert.IsNull(h.Career.LastError);
            Assert.That(h.Career.LastProjectionError, Does.Contain("Injected squad projection failure."));
            Assert.IsFalse(h.Career.Squad.HasSquad);

            h.Career.ProjectionProbe = null;
            h.Career.SaveTo(CareerSaveSlot.Manual1); h.Finish();
            Assert.IsTrue(h.Career.Squad.HasSquad);
            Assert.IsNull(h.Career.LastProjectionError);
        }

        [TestCase(false, false)]
        [TestCase(false, true)]
        [TestCase(true, false)]
        [TestCase(true, true)]
        public void ResumedFinances_UseOwnerMigrationOrKeepSavedValues(bool hasSavedFinances, bool loadExplicitly)
        {
            using var h = new Harness();
            h.Start();

            SeasonSaveContents contents = h.Temp.Slots.Load(CareerSaveSlot.Autosave);
            var career = PlayerCareerStates.FromBlocks(
                contents.TrainingClubs, contents.MedicalClubs, contents.AppearanceClubs,
                injuryOccurrenceEnabled: true);

            // The save format permits an empty #40 block. A non-empty block must be preserved
            // exactly rather than silently reinitialized. Give the latter a non-genesis balance.
            ClubFinanceEntry[] submittedFinances = hasSavedFinances
                ? (ClubFinanceEntry[])contents.Finances.Clone()
                : Array.Empty<ClubFinanceEntry>();
            if (hasSavedFinances)
            {
                bool updated = false;
                for (int i = 0; i < submittedFinances.Length; i++)
                {
                    if (submittedFinances[i].ClubId != h.Career.Home.ManagedClubId) continue;
                    ClubFinanceState state = submittedFinances[i].Finances;
                    state.Balance += 1234L;
                    submittedFinances[i] = new ClubFinanceEntry(submittedFinances[i].ClubId, in state);
                    updated = true;
                    break;
                }
                Assert.IsTrue(updated, "The test must modify the saved managed club.");
            }

            // Ordinary constructor intentionally does not migrate finances. Persist its valid
            // optional-empty state using the public current-format save writer.
            var source = new SeasonLoop(contents.World, contents.Season, RoundResolutionMode.QuickSimAll,
                career, null, contents.Progression, contents.Discipline,
                submittedFinances, contents.Transfers);
            h.Temp.Slots.Write(CareerSaveSlot.Manual1, source, contents.World.WorldSeed,
                h.Career.Home.ManagedClubName);
            Assert.AreEqual(submittedFinances.Length,
                h.Temp.Slots.Load(CareerSaveSlot.Manual1).Finances.Length);

            h.Career.QuitToMainMenu();
            if (loadExplicitly)
            {
                h.Career.OpenLoadCareer();
                h.Finish();
                h.Career.LoadCareer(CareerSaveSlot.Manual1);
            }
            else h.Career.ContinueCareer();
            h.Finish();

            Assert.AreEqual(ClientScreens.CareerHome, h.Flow.Current);
            Assert.IsTrue(h.Career.Home.HasCareer);
            Assert.IsNull(h.Career.LastError);
            Assert.IsNull(h.Career.LastProjectionError, "Both finance and transfer projections must succeed.");
            Assert.IsTrue(h.Career.Finances.HasCareer);
            Assert.IsTrue(h.Career.TransferMarket.IsTransfersWired);
            Assert.IsTrue(h.Career.TransferMarket.IsWindowOpen);

            ClubFinanceState managedExpected = default;
            bool foundManaged = false;
            for (int i = 0; i < contents.Season.ClubIds.Count; i++)
            {
                if (contents.Season.ClubIds[i] != h.Career.Home.ManagedClubId) continue;
                managedExpected = hasSavedFinances
                    ? submittedFinances[i].Finances
                    : ClubFinanceState.CreateInitial(ClubFinancesConstants.StartingClubBalance);
                foundManaged = true;
            }
            Assert.IsTrue(foundManaged);
            Assert.AreEqual(managedExpected.Balance, h.Career.Finances.Balance);
            Assert.AreEqual(managedExpected.TransferBudget, h.Career.Finances.TransferBudget);
            Assert.AreEqual(managedExpected.WageBudget, h.Career.Finances.WageBudget);

            // Re-save before mutation: compare every club and every persisted #40 field, not
            // only the managed club's visible balance. #31, season and world must also survive.
            h.Career.SaveTo(CareerSaveSlot.Manual2);
            h.Finish();
            Assert.IsNull(h.Career.LastError);
            SeasonSaveContents restored = h.Temp.Slots.Load(CareerSaveSlot.Manual2);
            Assert.AreEqual(contents.Season.ClubIds.Count, restored.Finances.Length);
            for (int i = 0; i < restored.Finances.Length; i++)
            {
                Assert.AreEqual(contents.Season.ClubIds[i], restored.Finances[i].ClubId);
                ClubFinanceState expected = hasSavedFinances
                    ? submittedFinances[i].Finances
                    : ClubFinanceState.CreateInitial(ClubFinancesConstants.StartingClubBalance);
                ClubFinanceState actual = restored.Finances[i].Finances;
                Assert.AreEqual(expected.Balance, actual.Balance);
                Assert.AreEqual(expected.TransferBudget, actual.TransferBudget);
                Assert.AreEqual(expected.WageBudget, actual.WageBudget);
                Assert.AreEqual(expected.WageBillAggregate, actual.WageBillAggregate);
                Assert.AreEqual(expected.SeasonRevenueAccrued, actual.SeasonRevenueAccrued);
                Assert.AreEqual(expected.FfpBalanceWindow, actual.FfpBalanceWindow);
            }
            Assert.IsTrue(contents.Season.FieldsEqual(restored.Season));
            Assert.AreEqual(contents.World.CurrentWorldTick, restored.World.CurrentWorldTick);
            CollectionAssert.AreEqual(
                TransfersSaveCodec.Encode(contents.Transfers), TransfersSaveCodec.Encode(restored.Transfers));

            // An ordinary accepted sale still works after either restore path.
            TransferMarketViewModel market = h.Career.TransferMarket;
            var own = FirstRow(market, true);
            var offer = new Offer(own.PlayerId, FirstOtherClub(market), 1L, 0L, 1, false);
            h.Career.OpenTransfers();
            h.Career.SubmitTransfer(in offer);
            h.Finish();
            Assert.IsTrue(h.Career.LastTransferResult.HasOutcome);
            Assert.AreEqual(TransferSubmissionOutcome.Accepted, h.Career.LastTransferResult.Outcome);
            Assert.IsNull(h.Career.LastError);
            Assert.IsNull(h.Career.LastProjectionError);
        }

        [Test]
        public void StaleMarket_RepeatedCompletedSale_IsTypedRefusalWithoutStateChange()
        {
            using var h = new Harness();
            h.Start();
            h.Career.OpenTransfers();
            TransferMarketViewModel before = h.Career.TransferMarket;
            TransferPlayerRow own = FirstRow(before, true);
            var offer = new TacticalDirector.Transfers.Offer(own.PlayerId, FirstOtherClub(before), 1L, 0L, 1, false);
            h.Career.ProjectionProbe = kind =>
            {
                if (kind == ClientCareerCoordinator.ProjectionKind.TransferMarket)
                    throw new InvalidOperationException("injected stale market");
            };
            h.Career.SubmitTransfer(in offer);
            h.Finish();
            Assert.AreEqual(TacticalDirector.Transfers.TransferSubmissionOutcome.Accepted, h.Career.LastTransferResult.Outcome);
            Assert.AreSame(before.Players, h.Career.TransferMarket.Players);
            ClubFinancesViewModel afterSale = h.Career.Finances;
            Assert.AreEqual(TransferOfferIssue.None, TransferOfferCheck.Check(in before, in offer), "stale hint still permits it");
            h.Career.SubmitTransfer(in offer);
            h.Finish();
            Assert.AreEqual(TransferOfferIssue.WrongDirection, h.Career.LastTransferResult.Issue);
            Assert.IsFalse(h.Career.LastTransferResult.HasOutcome);
            Assert.IsNull(h.Career.LastError);
            Assert.AreEqual(afterSale.Balance, h.Career.Finances.Balance);
            Assert.AreEqual(afterSale.ContractCount, h.Career.Finances.ContractCount);
            Assert.AreEqual(afterSale.CommittedTransferSpend, h.Career.Finances.CommittedTransferSpend);
            h.Career.ProjectionProbe = null;
            h.Career.SubmitTransfer(in offer);
            h.Finish();
            Assert.AreEqual(before.ManagedSquadCount - 1, h.Career.TransferMarket.ManagedSquadCount);
        }

        [Test]
        public void PlayerReachableOfferMistakes_AreRefusedByTheWorker_WithTypedReasons()
        {
            using var h = new Harness();
            h.Start();
            h.Career.OpenTransfers();
            TransferMarketViewModel before = h.Career.TransferMarket;
            ClubFinancesViewModel financesBefore = h.Career.Finances;
            TransferPlayerRow target = FirstRow(before, false);
            TransferPlayerRow own = FirstRow(before, true);
            int managed = before.ManagedClubId;
            int otherClub = FirstOtherClub(before);

            long max = ClientAppConstants.MAX_OFFER_WAGE_PER_PERIOD;
            Assert.AreEqual(TacticalDirector.ClubFinances.ClubFinancesConstants.ClubFinancesBudgetCeilingMax, max,
                "the guard is #40's ceiling, consumed read-only ([CROSS])");
            // Terms (H1) and the M2 mistakes the player can reach: every one is a typed refusal, none an exception.
            var refused = new[]
            {
                (new TacticalDirector.Transfers.Offer(target.PlayerId, target.ClubId, 50_000L, long.MaxValue, 1, true), TransferOfferIssue.WageOutOfRange),
                (new TacticalDirector.Transfers.Offer(target.PlayerId, target.ClubId, 50_000L, max + 1L, 1, true), TransferOfferIssue.WageOutOfRange),
                (new TacticalDirector.Transfers.Offer(target.PlayerId, target.ClubId, 50_000L, -1L, 1, true), TransferOfferIssue.WageOutOfRange),
                (new TacticalDirector.Transfers.Offer(target.PlayerId, target.ClubId, -1L, 1_000L, 1, true), TransferOfferIssue.FeeNegative),
                (new TacticalDirector.Transfers.Offer(target.PlayerId, target.ClubId, 50_000L, 1_000L, 0, true), TransferOfferIssue.LengthTooShort),
                (new TacticalDirector.Transfers.Offer(own.PlayerId, managed, 1L, 0L, 1, false), TransferOfferIssue.WrongCounterparty),
                (new TacticalDirector.Transfers.Offer(own.PlayerId, 9999, 1L, 0L, 1, false), TransferOfferIssue.WrongCounterparty),
                (new TacticalDirector.Transfers.Offer(target.PlayerId, otherClub == target.ClubId ? managed : otherClub, 1L, 0L, 1, true), TransferOfferIssue.WrongCounterparty),
                (new TacticalDirector.Transfers.Offer(own.PlayerId, otherClub, 1L, 1_000L, 1, true), TransferOfferIssue.WrongDirection),
                (new TacticalDirector.Transfers.Offer(target.PlayerId, target.ClubId, 1L, 0L, 1, false), TransferOfferIssue.WrongDirection),
                (new TacticalDirector.Transfers.Offer(-5, target.ClubId, 1L, 1_000L, 1, true), TransferOfferIssue.UnknownPlayer),
            };
            int revision = h.Career.Revision;
            foreach ((TacticalDirector.Transfers.Offer offer, TransferOfferIssue expected) in refused)
            {
                string label = "player " + offer.PlayerId + " club " + offer.CounterpartyClubId + " fee " + offer.Fee
                    + ", wage " + offer.WagePerPeriod + ", length " + offer.LengthSeasons + ", buy " + offer.IsBuy;
                Assert.AreNotEqual(TransferOfferIssue.None, TransferOfferCheck.Check(in before, in offer), label + " (non-authoritative hint)");
                h.Career.SubmitTransfer(in offer);
                Assert.AreEqual(1, h.Work.Count, "live diagnosis runs on the worker: " + label);
                h.Finish();
                Assert.IsFalse(h.Career.IsBusy);
                revision += 2;
                Assert.AreEqual(revision, h.Career.Revision, "acceptance and completion publish changes");
                Assert.IsTrue(h.Career.LastTransferResult.HasValue);
                Assert.IsFalse(h.Career.LastTransferResult.HasOutcome, "#31 was never reached");
                Assert.AreEqual(expected, h.Career.LastTransferResult.Issue, label);
                Assert.AreEqual(offer.PlayerId, h.Career.LastTransferResult.Offer.PlayerId);
                Assert.IsNull(h.Career.LastError, "no developer text reaches LastError");
                Assert.AreSame(before.Players, h.Career.TransferMarket.Players, "the career snapshot is unchanged");
                Assert.AreEqual(financesBefore.ContractedWages, h.Career.Finances.ContractedWages);
            }

            // The wage bound is inclusive and the coordinator stays usable: a wage exactly at the ceiling reaches #31.
            h.Career.SubmitTransfer(new TacticalDirector.Transfers.Offer(own.PlayerId, otherClub, 1L, max, 1, false));
            Assert.AreEqual(1, h.Work.Count);
            Assert.IsFalse(h.Career.LastTransferResult.HasValue, "a queued offer clears the previous refusal");
            h.Finish();
            Assert.AreEqual(TacticalDirector.Transfers.TransferSubmissionOutcome.Accepted, h.Career.LastTransferResult.Outcome);
            Assert.IsNull(h.Career.LastError);
            Assert.AreEqual(before.ManagedSquadCount - 1, h.Career.TransferMarket.ManagedSquadCount);
        }

        [Test]
        public void ProgrammerErrors_StayExceptions_WrongScreenAndBusy()
        {
            using var h = new Harness();
            h.Start();
            var offer = new TacticalDirector.Transfers.Offer(0, 0, 1L, 1L, 1, true);
            Assert.Throws<InvalidOperationException>(() => h.Career.SubmitTransfer(in offer), "not on Transfers");
            h.Career.OpenTransfers();
            TransferMarketViewModel market = h.Career.TransferMarket;
            TransferPlayerRow own = FirstRow(market, true);
            h.Career.SubmitTransfer(new TacticalDirector.Transfers.Offer(own.PlayerId, FirstOtherClub(market), 1L, 0L, 1, false));
            Assert.Throws<InvalidOperationException>(() => h.Career.SubmitTransfer(in offer), "busy");
            h.Finish();
        }

        [TestCase(0)]
        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        [TestCase(4)]
        public void FailedProjection_PreservesItsNonDefaultView(int failedKind)
        {
            using var h = new Harness();
            h.Start();
            CareerHomeViewModel home = h.Career.Home;
            NewCareerViewModel setup = h.Career.NewCareer;
            LoadCareerViewModel load = h.Career.Load;
            TransferMarketViewModel market = h.Career.TransferMarket;
            ClubFinancesViewModel finances = h.Career.Finances;
            Assert.IsNotEmpty(home.ManagedClubName);
            Assert.IsTrue(setup.HasSelection);
            Assert.IsNotNull(load.Slots);
            Assert.IsNotNull(market.Players);
            Assert.IsNotEmpty(finances.ClubName);
            h.Career.ProjectionProbe = kind =>
            {
                if ((int)kind == failedKind) throw new InvalidOperationException("injected projection failure");
            };
            h.Career.SaveTo(CareerSaveSlot.Manual1); h.Finish();
            Assert.IsNull(h.Career.LastError);
            Assert.IsNotNull(h.Career.LastProjectionError);
            switch ((ClientCareerCoordinator.ProjectionKind)failedKind)
            {
                case ClientCareerCoordinator.ProjectionKind.Home:
                    Assert.AreEqual(home.ManagedClubName, h.Career.Home.ManagedClubName); break;
                case ClientCareerCoordinator.ProjectionKind.NewCareer:
                    Assert.IsTrue(h.Career.NewCareer.HasSelection);
                    Assert.AreSame(setup.Clubs, h.Career.NewCareer.Clubs); break;
                case ClientCareerCoordinator.ProjectionKind.Load:
                    Assert.AreSame(load.Slots, h.Career.Load.Slots); break;
                case ClientCareerCoordinator.ProjectionKind.TransferMarket:
                    Assert.AreSame(market.Players, h.Career.TransferMarket.Players); break;
                case ClientCareerCoordinator.ProjectionKind.Finances:
                    Assert.AreEqual(finances.ClubName, h.Career.Finances.ClubName); break;
            }
        }

        [Test]
        public void FailedHomeAfterProgress_PreservesCareerAndUnblocksProgress()
        {
            using var h = new Harness();
            h.Start();
            string club = h.Career.Home.ManagedClubName;
            h.Career.ProjectionProbe = kind =>
            {
                if (kind == ClientCareerCoordinator.ProjectionKind.Home)
                    throw new InvalidOperationException("injected home failure");
            };
            h.Career.Progress();
            Assert.IsTrue(h.Career.Home.IsProgressBlocked);
            h.Finish();
            Assert.IsTrue(h.Career.Home.HasCareer);
            Assert.IsFalse(h.Career.Home.IsProgressBlocked);
            Assert.AreEqual(club, h.Career.Home.ManagedClubName);
            Assert.IsNull(h.Career.LastError);
        }

        [Test]
        public void FailingProjection_KeepsItsLastGoodView_AndStillPublishesTheCommittedOutcomeAndOtherViews_M1()
        {
            using var h = new Harness();
            h.Start();
            h.Career.OpenTransfers();
            TransferMarketViewModel before = h.Career.TransferMarket;
            ClubFinancesViewModel financesBefore = h.Career.Finances;
            TransferPlayerRow own = FirstRow(before, true);
            h.Career.ProjectionProbe = kind =>
            {
                if (kind == ClientCareerCoordinator.ProjectionKind.Finances) throw new InvalidOperationException("injected finance failure");
            };

            // A fee-1 sale is Accepted and credits the balance by 1, so a refreshed finance view would differ.
            h.Career.SubmitTransfer(new TacticalDirector.Transfers.Offer(own.PlayerId, FirstOtherClub(before), 1L, 0L, 1, false));
            h.Finish();

            Assert.IsFalse(h.Career.IsBusy);
            Assert.IsNull(h.Career.LastError, "the operation itself succeeded");
            Assert.IsTrue(h.Career.LastTransferResult.HasOutcome);
            Assert.AreEqual(TacticalDirector.Transfers.TransferSubmissionOutcome.Accepted, h.Career.LastTransferResult.Outcome,
                "an accepted transfer is never reported as failed");
            Assert.AreEqual(before.ManagedSquadCount - 1, h.Career.TransferMarket.ManagedSquadCount, "the other views refresh");
            Assert.IsTrue(h.Career.Home.HasCareer);
            Assert.IsFalse(h.Career.Home.IsProgressBlocked, "Home is unblocked again");
            Assert.AreEqual(financesBefore.Balance, h.Career.Finances.Balance, "the failed view keeps its last good value");
            StringAssert.Contains("Finances", h.Career.LastProjectionError);
            StringAssert.Contains("injected finance failure", h.Career.LastProjectionError);

            // A later clean operation refreshes the view and clears the note.
            h.Career.ProjectionProbe = null;
            h.Career.CloseTransfers();
            h.Career.SaveTo(CareerSaveSlot.Manual1);
            h.Finish();
            Assert.IsNull(h.Career.LastProjectionError);
            Assert.AreEqual(financesBefore.Balance + 1L, h.Career.Finances.Balance, "the fee-1 sale shows once projection recovers");
        }

        [TestCase("Start")]
        [TestCase("Load")]
        [TestCase("Continue")]
        public void FailingEntryHomeProjection_ReleasesTheCareerAndPreservesTheAutosave(string entry)
        {
            using var h = new Harness();
            if (entry == "Start")
            {
                h.Career.OpenNewCareer(CareerTestSupport.WORLD_SEED);
                h.Finish();
                h.Career.SelectClub(CareerTestSupport.MANAGED_CLUB);
            }
            else
            {
                h.Start();
                h.Career.QuitToMainMenu();
                if (entry == "Load") { h.Career.OpenLoadCareer(); h.Finish(); }
            }
            ScreenId screen = h.Flow.Current;
            Action enter = entry == "Start" ? (Action)h.Career.StartCareer :
                entry == "Load" ? () => h.Career.LoadCareer(CareerSaveSlot.Autosave) : h.Career.ContinueCareer;
            h.Career.ProjectionProbe = kind =>
            {
                if (kind == ClientCareerCoordinator.ProjectionKind.Home)
                    throw new InvalidOperationException("injected home failure");
            };
            enter(); h.Finish();
            Assert.AreEqual(new CareerScreenText().Label("entry.failed"), h.Career.LastError);
            StringAssert.Contains("Home", h.Career.LastProjectionError);
            Assert.AreEqual(screen, h.Flow.Current);
            Assert.IsFalse(h.Career.Home.HasCareer);
            Assert.IsFalse(h.Career.TransferMarket.HasCareer);
            Assert.IsTrue(h.Career.Load.CanContinue, "the autosave survives the failed entry");
            string autosave = h.Temp.Slots.SavePath(CareerSaveSlot.Autosave);
            byte[] saved = File.ReadAllBytes(autosave);
            h.Career.ProjectionProbe = null;
            h.Career.WorkProbe = () => { throw new InvalidOperationException("stop before retry"); };
            enter(); h.Finish();
            Assert.IsFalse(h.Career.Home.HasCareer, "fresh projection proves the holder was cleared, not just cached Home");
            CollectionAssert.AreEqual(saved, File.ReadAllBytes(autosave));
            h.Career.WorkProbe = null;
        }

        [Test]
        public void FailedEntry_UsesTheInjectedLocalizedMessage()
        {
            var translated = new CareerScreenText(new[] {
                new TacticalDirector.Localization.TemplateCatalogue.StaticRow(
                    new TacticalDirector.Localization.LocalizationKey("ui.career.entry.failed"), "[Translated career display failure]") });
            using var h = new Harness(translated);
            h.Career.OpenNewCareer(CareerTestSupport.WORLD_SEED); h.Finish();
            h.Career.SelectClub(CareerTestSupport.MANAGED_CLUB);
            h.Career.ProjectionProbe = kind =>
            {
                if (kind == ClientCareerCoordinator.ProjectionKind.Home)
                    throw new InvalidOperationException("injected home failure");
            };
            h.Career.StartCareer(); h.Finish();
            Assert.AreEqual("[Translated career display failure]", h.Career.LastError);
        }

        [Test]
        public void QuitToMainMenu_ClearsTheProjectionFailure()
        {
            using var h = new Harness();
            h.Start();
            h.Career.ProjectionProbe = kind =>
            {
                if (kind == ClientCareerCoordinator.ProjectionKind.Finances)
                    throw new InvalidOperationException("injected finances failure");
            };
            h.Career.Progress(); h.Finish();
            Assert.IsNotNull(h.Career.LastProjectionError);
            h.Career.QuitToMainMenu();
            Assert.IsNull(h.Career.LastProjectionError);
        }

        [Test]
        public void QuitToMainMenu_ResetsTheMarketFinancesAndPublishedResult_M4a()
        {
            // CloseTransfers clears the result, so the host-free flow move is used to reach Career Home with the
            // result still published: the reset under test is then the quit's own.
            using var h = new Harness();
            h.Start();
            h.Career.OpenTransfers();
            TransferMarketViewModel market = h.Career.TransferMarket;
            TransferPlayerRow own = FirstRow(market, true);
            h.Career.SubmitTransfer(new TacticalDirector.Transfers.Offer(own.PlayerId, FirstOtherClub(market), 1L, 0L, 1, false));
            h.Finish();
            Assert.IsTrue(h.Career.LastTransferResult.HasValue);
            Assert.IsTrue(h.Career.TransferMarket.HasCareer && h.Career.Finances.HasCareer, "non-vacuity");
            h.Flow.CloseTransfers();
            h.Career.QuitToMainMenu();
            Assert.IsFalse(h.Career.LastTransferResult.HasValue, "quit resets the published result");
            Assert.IsFalse(h.Career.TransferMarket.HasCareer);
            Assert.IsFalse(h.Career.Finances.HasCareer);
            Assert.IsFalse(h.Career.Home.HasCareer);
        }

        [Test]
        public void FailedSubmitAfterAnAcceptedOne_PublishesNoStaleAcceptedResult_M4b()
        {
            using var h = new Harness();
            h.Start();
            h.Career.OpenTransfers();
            TransferMarketViewModel market = h.Career.TransferMarket;
            TransferPlayerRow own = FirstRow(market, true);
            TransferPlayerRow second = SecondRow(market, true);
            int buyer = FirstOtherClub(market);
            h.Career.SubmitTransfer(new TacticalDirector.Transfers.Offer(own.PlayerId, buyer, 1L, 0L, 1, false));
            h.Finish();
            Assert.AreEqual(TacticalDirector.Transfers.TransferSubmissionOutcome.Accepted, h.Career.LastTransferResult.Outcome, "non-vacuity");
            Assert.IsNull(h.Career.LastError);

            // Every typed mistake is now refused before #31, so a worker failure is injected through the seam.
            h.Career.WorkProbe = () => throw new InvalidOperationException("injected worker failure");
            h.Career.SubmitTransfer(new TacticalDirector.Transfers.Offer(second.PlayerId, buyer, 1L, 0L, 1, false));
            h.Finish();
            h.Career.WorkProbe = null;

            Assert.IsFalse(h.Career.LastTransferResult.HasValue, "no stale Accepted survives a failed submit");
            Assert.AreEqual("injected worker failure", h.Career.LastError);
            Assert.IsFalse(h.Career.IsBusy);
            Assert.AreEqual(ClientScreens.Transfers, h.Flow.Current);
        }

        [Test]
        public void ClosedWindow_IsRefusedByTheWorkerWithTypedReason_M4c()
        {
            using var h = new Harness();
            h.Start();
            for (int guard = 0; h.Career.TransferMarket.IsWindowOpen; guard++)
            {
                Assert.Less(guard, 500, "the summer window must close");
                h.Career.Progress();
                h.Finish();
            }

            h.Career.OpenTransfers();
            TransferMarketViewModel closed = h.Career.TransferMarket;
            TransferPlayerRow target = FirstRow(closed, false);
            var offer = new TacticalDirector.Transfers.Offer(target.PlayerId, target.ClubId, 1L, 1_000L, 1, true);
            Assert.AreEqual(TransferOfferIssue.WindowClosed, TransferOfferCheck.Check(in closed, in offer));
            h.Career.SubmitTransfer(in offer);
            Assert.AreEqual(1, h.Work.Count);
            h.Finish();
            Assert.IsFalse(h.Career.IsBusy);
            Assert.AreEqual(TransferOfferIssue.WindowClosed, h.Career.LastTransferResult.Issue);
            Assert.IsFalse(h.Career.LastTransferResult.HasOutcome);
            Assert.IsNull(h.Career.LastError);
        }

        [Test]
        public void OpenTransfers_ClearsThePreviousResult_M4d()
        {
            using var h = new Harness();
            h.Start();
            h.Career.OpenTransfers();
            TransferMarketViewModel market = h.Career.TransferMarket;
            TransferPlayerRow own = FirstRow(market, true);
            h.Career.SubmitTransfer(new TacticalDirector.Transfers.Offer(own.PlayerId, FirstOtherClub(market), 1L, 0L, 1, false));
            h.Finish();
            Assert.IsTrue(h.Career.LastTransferResult.HasValue, "non-vacuity");
            h.Flow.CloseTransfers();   // leaves the coordinator's result in place, so only OpenTransfers can clear it
            h.Career.OpenTransfers();
            Assert.IsFalse(h.Career.LastTransferResult.HasValue);
        }

        private static TransferPlayerRow FirstRow(in TransferMarketViewModel market, bool managed)
        {
            foreach (TransferPlayerRow row in market.Players)
            {
                if (row.IsManaged == managed) return row;
            }

            throw new AssertionException("no row");
        }

        private static TransferPlayerRow SecondRow(in TransferMarketViewModel market, bool managed)
        {
            bool skipped = false;
            foreach (TransferPlayerRow row in market.Players)
            {
                if (row.IsManaged != managed) continue;
                if (skipped) return row;
                skipped = true;
            }

            throw new AssertionException("no second row");
        }

        private static int FirstOtherClub(in TransferMarketViewModel market)
        {
            foreach (TransferClubRow club in market.Clubs)
            {
                if (!club.IsManaged) return club.ClubId;
            }

            throw new AssertionException("no other club");
        }

        [Test]
        public void BusyBlocksDuplicateMutationAndNavigation_WhileCachedHomeRemainsStable()
        {
            using var h = new Harness();
            h.Start();
            CareerHomeViewModel before = h.Career.Home;
            h.Career.Progress();
            Assert.IsTrue(h.Career.Home.IsProgressBlocked);
            Assert.Throws<InvalidOperationException>(h.Career.Progress);
            Assert.Throws<InvalidOperationException>(h.Career.QuitToMainMenu);
            Assert.Throws<InvalidOperationException>(() => h.Career.SaveTo(CareerSaveSlot.Manual1));
            Assert.AreEqual(1, h.Work.Count);
            var source = (IViewModelSource<CareerHomeViewModel>)h.Flow.CurrentRegistration.ViewModelSource;
            Assert.AreEqual(before.WorldDay, source.Project().WorldDay);
            Assert.AreSame(before.Table, source.Project().Table);
            Assert.AreSame(before.Fixtures, source.Project().Fixtures);
            Assert.IsTrue(before.Calendar.FieldsEqual(source.Project().Calendar));
            h.RunWorker();
            Assert.AreEqual(before.WorldDay, source.Project().WorldDay, "No live source polling after worker mutation.");
            Assert.AreSame(before.Fixtures, source.Project().Fixtures);
            h.Career.Refresh();
            Assert.IsFalse(source.Project().IsProgressBlocked);
            Assert.Greater(source.Project().WorldDay, before.WorldDay);
        }

        [Test]
        public void RegisteredDispatcherQueuesOnlyTheOfferedAction_AndMatchdayStaysOnHome()
        {
            using var h = new Harness();
            h.Start();
            ManagerIntent wrong = ManagerIntent.AdvanceRound();
            Assert.Throws<InvalidOperationException>(() => h.Flow.CurrentRegistration.Dispatcher.Dispatch(in wrong));
            while (h.Career.Home.NextAction != CareerProgressAction.PlayMatchday)
            {
                ManagerIntent day = ManagerIntent.AdvanceDay();
                h.Flow.CurrentRegistration.Dispatcher.Dispatch(in day);
                h.Finish();
            }
            CareerHomeViewModel matchday = h.Career.Home;
            h.Career.Progress();
            Assert.AreSame(matchday.LatestRoundResults, h.Career.Home.LatestRoundResults);
            h.RunWorker();
            Assert.AreSame(matchday.LatestRoundResults, h.Career.Home.LatestRoundResults,
                "The worker's outcomes stay private until the client publishes them.");
            h.Career.Refresh();
            Assert.AreEqual(1, h.Career.Home.RoundsPlayed);
            Assert.IsFalse(matchday.Fixtures[0].IsPlayed);
            Assert.IsTrue(h.Career.Home.Fixtures[0].IsPlayed);
            Assert.AreEqual(1, h.Career.Home.Calendar.NextRoundIndex);
            Assert.IsTrue(h.Career.Home.LastChange.HasManagedResult);
            Assert.AreEqual(h.Career.Home.Table.Count / 2, h.Career.Home.LatestRoundResults.Count);
            foreach (CareerFixtureResult fixture in h.Career.Home.LatestRoundResults)
                Assert.AreEqual(h.Career.Home.Calendar.DayOfRound(0), fixture.Result.WorldDay);
            Assert.AreEqual(ClientScreens.CareerHome, h.Flow.Current, "D-P7-6 does not exist yet.");

            var published = h.Career.Home.LatestRoundResults;
            h.Career.Progress();
            Assert.IsTrue(h.Career.Home.IsProgressBlocked);
            Assert.AreSame(published, h.Career.Home.LatestRoundResults);
            h.Finish();
            CollectionAssert.AreEqual(published, h.Career.Home.LatestRoundResults);
        }

        [Test]
        public void ManualSaveAndContinueRestoreTheSavedDay_DirectlyFromMenu()
        {
            using var h = new Harness();
            h.Start();
            h.Career.Progress();
            h.Finish();
            uint day = h.Career.Home.WorldDay;
            h.Career.SaveTo(CareerSaveSlot.Manual2);
            h.Finish();
            h.Career.QuitToMainMenu();
            h.Career.ContinueCareer();
            Assert.AreEqual(ClientScreens.MainMenu, h.Flow.Current);
            h.Finish();
            Assert.AreEqual(ClientScreens.CareerHome, h.Flow.Current);
            Assert.AreEqual(day, h.Career.Home.WorldDay);
            Assert.AreEqual(CareerSaveSlot.Manual2, h.Career.Load.LatestSlot);
            Assert.Throws<ArgumentOutOfRangeException>(() => h.Career.SaveTo(CareerSaveSlot.Autosave));
            Assert.IsFalse(h.Career.IsBusy);
        }

        [Test]
        public void FailedLoadKeepsPickerAndReason_ThenSuccessfulLoadClearsTheError()
        {
            using var h = new Harness();
            h.Start();
            h.Career.QuitToMainMenu();
            h.Career.OpenLoadCareer();
            h.Finish();
            h.Career.LoadCareer(CareerSaveSlot.Manual3);
            h.Finish();
            Assert.AreEqual(ClientScreens.LoadCareer, h.Flow.Current);
            Assert.IsNotEmpty(h.Career.LastError);
            string error = h.Career.LastError;
            h.Career.Refresh();
            Assert.AreEqual(error, h.Career.LastError);
            Assert.IsFalse(h.Career.Home.HasCareer);
            h.Career.LoadCareer(CareerSaveSlot.Autosave);
            h.Finish();
            Assert.IsNull(h.Career.LastError);
            Assert.AreEqual(ClientScreens.CareerHome, h.Flow.Current);
        }

        [Test]
        public void DeleteSave_EmptiesTheSlot_StaysOnThePicker_AndEndsContinue()
        {
            using var h = new Harness();
            h.Start();
            Assert.Throws<InvalidOperationException>(() => h.Career.DeleteSave(Row(h, CareerSaveSlot.Autosave)), "Only the picker deletes.");
            h.Career.QuitToMainMenu();
            h.Career.OpenLoadCareer();
            h.Finish();
            Assert.Throws<InvalidOperationException>(() => h.Career.DeleteSave(Row(h, CareerSaveSlot.Manual3)), "Nothing to delete.");
            Assert.Throws<ArgumentOutOfRangeException>(() => h.Career.DeleteSave(CareerSlotSummary.Without((CareerSaveSlot)9, CareerSlotState.Ready)));
            Assert.IsFalse(h.Career.IsBusy);
            h.Career.DeleteSave(Row(h, CareerSaveSlot.Autosave));
            Assert.IsTrue(h.Career.IsBusy);
            h.Finish();
            Assert.IsNull(h.Career.LastError);
            Assert.AreEqual(ClientScreens.LoadCareer, h.Flow.Current);
            Assert.AreEqual(CareerSlotState.Empty, h.Career.Load.Slots[(int)CareerSaveSlot.Autosave].State);
            Assert.IsFalse(h.Career.Load.CanContinue);
        }

        [Test]
        public void AFailedDelete_KeepsTheSaveAndSaysWhy()
        {
            if (Path.DirectorySeparatorChar != '\\') Assert.Ignore("Only Windows refuses to delete a file in use.");
            using var h = new Harness();
            h.Start();
            h.Career.QuitToMainMenu();
            h.Career.OpenLoadCareer();
            h.Finish();
            using (File.Open(Path.Combine(h.Temp.Directory, "autosave.tdsave"), FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                h.Career.DeleteSave(Row(h, CareerSaveSlot.Autosave));
                h.Finish();
            }

            StringAssert.Contains("Could not delete", h.Career.LastError);
            Assert.IsTrue(h.Career.Load.CanContinue);

            using (File.Open(Path.Combine(h.Temp.Directory, "autosave.slot"), FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                h.Career.DeleteSave(Row(h, CareerSaveSlot.Autosave));
                h.Finish();
            }

            StringAssert.StartsWith("The save was deleted, but", h.Career.LastError);
            Assert.IsFalse(h.Career.Load.CanContinue);
        }

        [Test]
        public void DeleteSave_OfASlotAnotherGameReplaced_KeepsTheNewSaveAndShowsIt()
        {
            using var h = new Harness();
            h.Start();
            h.Career.QuitToMainMenu();
            h.Career.OpenLoadCareer();
            h.Finish();
            CareerSlotSummary confirmed = Row(h, CareerSaveSlot.Autosave);
            CareerSession other = CareerSession.StartNew(CareerTestSupport.WORLD_SEED + 1, CareerTestSupport.MANAGED_CLUB + 1,
                new CareerSaveSlots(h.Temp.Directory), RoundResolutionMode.QuickSimAll);

            h.Career.DeleteSave(confirmed);
            h.Finish();
            StringAssert.StartsWith("Nothing was deleted", h.Career.LastError);
            Assert.AreNotEqual(confirmed.ManagedClubName, other.ManagedClubName);
            Assert.AreEqual(other.ManagedClubName, Row(h, CareerSaveSlot.Autosave).ManagedClubName, "The picker names the new save.");
            Assert.IsTrue(h.Career.Load.CanContinue);
        }

        private static CareerSlotSummary Row(Harness h, CareerSaveSlot slot) =>
            h.Career.Load.Slots == null ? CareerSlotSummary.Without(slot, CareerSlotState.Ready) : h.Career.Load.Slots[(int)slot];

        [Test]
        public void CancelReturnsToMenu_AndReentryRequiresFreshClubSelection()
        {
            using var h = new Harness();
            h.Career.OpenNewCareer(CareerTestSupport.WORLD_SEED);
            h.Finish();
            h.Career.SelectClub(CareerTestSupport.MANAGED_CLUB);
            h.Career.CancelNewCareer();
            h.Career.OpenNewCareer(CareerTestSupport.WORLD_SEED);
            h.Finish();
            Assert.IsFalse(h.Career.NewCareer.HasSelection);
            h.Career.CancelNewCareer();
            h.Career.OpenLoadCareer();
            h.Finish();
            h.Career.CancelLoadCareer();
            Assert.AreEqual(ClientScreens.MainMenu, h.Flow.Current);
        }

        [Test]
        public void FailedNewPreview_DoesNotRestorePreviousSelection()
        {
            using var h = new Harness();
            h.Career.OpenNewCareer(CareerTestSupport.WORLD_SEED);
            h.Finish();
            h.Career.SelectClub(CareerTestSupport.MANAGED_CLUB);
            h.Career.CancelNewCareer();

            h.Career.WorkProbe = () => throw new InvalidOperationException("Preview unavailable");
            h.Career.OpenNewCareer(CareerTestSupport.WORLD_SEED);
            h.Finish();

            Assert.AreEqual(ClientScreens.NewCareer, h.Flow.Current);
            Assert.AreEqual("Preview unavailable", h.Career.LastError);
            Assert.IsNull(h.Career.NewCareer.Clubs);
            Assert.IsFalse(h.Career.CanStart);

            h.Career.WorkProbe = null;
            h.Career.CancelNewCareer();
            h.Career.OpenNewCareer(CareerTestSupport.WORLD_SEED);
            h.Finish();

            Assert.IsNull(h.Career.LastError);
            Assert.IsNotEmpty(h.Career.NewCareer.Clubs);
            Assert.IsFalse(h.Career.CanStart);
        }

        [Test]
        public void SaveFailureLeavesProgressIntact_AndSuccessfulRetryClearsTheError()
        {
            using var h = new Harness();
            h.Start();
            h.Career.Progress();
            h.Finish();
            uint day = h.Career.Home.WorldDay;
            string blocked = h.Temp.Slots.SavePath(CareerSaveSlot.Manual1);
            Directory.CreateDirectory(blocked);
            h.Career.SaveTo(CareerSaveSlot.Manual1);
            h.Finish();
            Assert.IsNotEmpty(h.Career.LastError);
            Assert.AreEqual(day, h.Career.Home.WorldDay);
            Assert.AreEqual(ClientScreens.CareerHome, h.Flow.Current);
            Assert.IsFalse(h.Career.IsBusy);
            Directory.Delete(blocked);
            h.Career.SaveTo(CareerSaveSlot.Manual1);
            h.Finish();
            Assert.IsNull(h.Career.LastError);
            Assert.AreEqual(day, h.Career.Home.WorldDay);
            Assert.IsTrue(h.Career.Load.Slots[(int)CareerSaveSlot.Manual1].IsLoadable);
        }

        [Test]
        public void DiskInitializationFailureDoesNotReplaceViews_AndCanBeRetried()
        {
            using var temp = new TempSlots();
            string blocked = Path.Combine(temp.Directory, "blocked-store");
            File.WriteAllText(blocked, "file prevents directory creation");
            Action pending = null;
            using var career = new ClientCareerCoordinator(blocked, RoundResolutionMode.QuickSimAll, work => pending = work);
            Compose(career);
            career.Initialize();
            pending();
            career.Refresh();
            Assert.IsFalse(career.IsInitialized);
            Assert.IsNotEmpty(career.LastError);
            Assert.IsNull(career.Load.Slots);
            File.Delete(blocked);
            career.Initialize();
            pending();
            career.Refresh();
            Assert.IsTrue(career.IsInitialized);
            Assert.IsNull(career.LastError);
        }

        [Test]
        public void SchedulingFailureCanBeRetried_AndDoesNotLeaveBusyStuck()
        {
            using var temp = new TempSlots();
            bool fail = true;
            using var career = new ClientCareerCoordinator(temp.Directory, RoundResolutionMode.QuickSimAll,
                work => { if (fail) throw new InvalidOperationException("worker unavailable"); work(); });
            Compose(career);
            career.Initialize();
            career.Refresh();
            Assert.IsFalse(career.IsBusy);
            Assert.IsFalse(career.IsInitialized);
            Assert.AreEqual("worker unavailable", career.LastError);
            fail = false;
            career.Initialize();
            career.Refresh();
            Assert.IsTrue(career.IsInitialized);
            Assert.IsNull(career.LastError);
        }

        [Test]
        public void StaleCompletionCannotNavigateAfterTheScreenWasChangedOutsideTheCoordinator()
        {
            using var h = new Harness();
            h.Start();
            h.Career.QuitToMainMenu();
            h.Career.ContinueCareer();
            h.Flow.OpenTacticsSetup();
            h.Finish();
            Assert.AreEqual(ClientScreens.TacticsSetup, h.Flow.Current);
            StringAssert.Contains("screen changed", h.Career.LastError);
        }

        [Test]
        public void StaleFailedCompletionPreservesTheOriginalLoadError()
        {
            using var h = new Harness();
            h.Career.ContinueCareer();
            h.Flow.OpenTacticsSetup();
            h.Finish();
            Assert.AreEqual(ClientScreens.TacticsSetup, h.Flow.Current);
            Assert.IsNotEmpty(h.Career.Load.LastError);
            StringAssert.StartsWith(h.Career.Load.LastError, h.Career.LastError);
            StringAssert.Contains("screen changed", h.Career.LastError);
        }

        [Test]
        public void ShutdownSkipsQueuedInitializationAndSuppressesItsCompletion()
        {
            using var temp = new TempSlots();
            string directory = Path.Combine(temp.Directory, "queued-store");
            Action pending = null;
            using var career = new ClientCareerCoordinator(directory, RoundResolutionMode.QuickSimAll,
                work => pending = work);
            Compose(career);
            career.Initialize();

            Thread shutdown = StartThread(career.Dispose);
            bool returnedBeforeWorker = shutdown.Join(TimeSpan.FromSeconds(5));
            pending();
            Assert.IsTrue(shutdown.Join(TimeSpan.FromSeconds(5)));
            Assert.IsTrue(returnedBeforeWorker, "Shutdown must not wait for queued work.");
            career.Dispose();
            career.Refresh();

            Assert.IsFalse(Directory.Exists(directory));
            Assert.IsFalse(career.IsInitialized);
            Assert.Throws<ObjectDisposedException>(career.Initialize);
        }

        [Test]
        public void ShutdownBeforeWriteAdmissionPreservesThePairAndAllowsDeterministicReplay()
        {
            using var h = new Harness();
            h.Start();
            ReachMatchday(h);
            string save = h.Temp.Slots.SavePath(CareerSaveSlot.Autosave);
            string sidecar = Path.ChangeExtension(save, ".slot");
            byte[] oldSave = File.ReadAllBytes(save);
            byte[] oldSidecar = File.ReadAllBytes(sidecar);
            long oldSequence = h.Temp.Slots.Describe(CareerSaveSlot.Autosave).Sequence;
            using var awaitingAdmission = new ManualResetEventSlim();
            using var releaseWorker = new ManualResetEventSlim();
            h.Career.WriteAdmissionProbe = () =>
            {
                awaitingAdmission.Set();
                releaseWorker.Wait();
            };
            h.Career.Progress();
            Thread worker = h.StartWorker();
            Thread shutdown = null;
            byte[] replayedSave;
            byte[] replayedSidecar;
            try
            {
                Assert.IsTrue(awaitingAdmission.Wait(TimeSpan.FromSeconds(30)));
                shutdown = StartThread(h.Career.Dispose);
                Assert.IsTrue(shutdown.Join(TimeSpan.FromSeconds(5)), "A writer awaiting admission must not delay shutdown.");

                CollectionAssert.AreEqual(oldSave, File.ReadAllBytes(save));
                CollectionAssert.AreEqual(oldSidecar, File.ReadAllBytes(sidecar));
                CollectionAssert.AreEquivalent(new[] { save, sidecar, Path.Combine(h.Temp.Directory, "careers.lock") }, Directory.GetFiles(h.Temp.Directory));
                var replacement = new CareerSaveSlots(h.Temp.Directory);
                Assert.IsTrue(replacement.TryGetLatest(out CareerSlotSummary latest));
                Assert.AreEqual(CareerSaveSlot.Autosave, latest.Slot);
                Assert.AreEqual(oldSequence, latest.Sequence);
                CareerSession resumed = CareerSession.ContinueLatest(replacement, RoundResolutionMode.QuickSimAll);
                CareerTestSupport.ProgressUntil(resumed, CareerProgressAction.PlayMatchday);
                resumed.Progress();
                replayedSave = File.ReadAllBytes(save);
                replayedSidecar = File.ReadAllBytes(sidecar);
            }
            finally
            {
                releaseWorker.Set();
                Assert.IsTrue(worker.Join(TimeSpan.FromSeconds(30)));
                if (shutdown != null) Assert.IsTrue(shutdown.Join(TimeSpan.FromSeconds(5)));
            }

            using var baseline = new TempSlots();
            CareerSession uninterrupted = CareerTestSupport.StartQuick(baseline.Slots);
            CareerTestSupport.ProgressUntil(uninterrupted, CareerProgressAction.PlayMatchday);
            uninterrupted.Progress();
            string expectedSave = baseline.Slots.SavePath(CareerSaveSlot.Autosave);
            CollectionAssert.AreEqual(File.ReadAllBytes(expectedSave), replayedSave);
            CollectionAssert.AreEqual(File.ReadAllBytes(Path.ChangeExtension(expectedSave, ".slot")), replayedSidecar);
            CollectionAssert.AreEqual(replayedSave, File.ReadAllBytes(save), "The old writer must not change the replacement save.");
            CollectionAssert.AreEqual(replayedSidecar, File.ReadAllBytes(sidecar));
            CollectionAssert.AreEquivalent(new[] { save, sidecar, Path.Combine(h.Temp.Directory, "careers.lock") }, Directory.GetFiles(h.Temp.Directory));
            h.Career.Refresh();
            Assert.IsNull(h.Career.LastError);
            Assert.AreEqual(CareerProgressAction.PlayMatchday, h.Career.Home.NextAction, "No completed round may publish after shutdown.");
        }

        [TestCase(false)]
        [TestCase(true)]
        public void ShutdownWaitsForAnAdmittedPairToCommitOrRollBack(bool failSwap)
        {
            using var h = new Harness();
            h.Start();
            ReachMatchday(h);
            string save = h.Temp.Slots.SavePath(CareerSaveSlot.Autosave);
            string sidecar = Path.ChangeExtension(save, ".slot");
            byte[] oldSave = File.ReadAllBytes(save);
            byte[] oldSidecar = File.ReadAllBytes(sidecar);
            using var betweenSwaps = new ManualResetEventSlim();
            using var finishSwap = new ManualResetEventSlim();
            using var drainingWriter = new ManualResetEventSlim();
            h.Career.WriteDrainProbe = drainingWriter.Set;
            h.Career.AfterSaveSwapProbe = () =>
            {
                betweenSwaps.Set();
                finishSwap.Wait();
                if (failSwap) throw new IOException("Injected sidecar swap failure.");
            };
            bool wasProjected = false;
            h.Career.ProjectionProbe = _ => wasProjected = true;

            h.Career.Progress();
            Thread worker = h.StartWorker();
            Thread shutdown = null;
            try
            {
                Assert.IsTrue(betweenSwaps.Wait(TimeSpan.FromSeconds(30)));
                CollectionAssert.AreEqual(oldSidecar, File.ReadAllBytes(sidecar));
                shutdown = StartThread(h.Career.Dispose);
                Assert.IsTrue(drainingWriter.Wait(TimeSpan.FromSeconds(5)),
                    "Shutdown must acquire the lifetime gate and reach the writer drain.");
                Assert.IsFalse(shutdown.Join(TimeSpan.FromMilliseconds(100)),
                    "Shutdown returned before the admitted pair finished.");
            }
            finally
            {
                finishSwap.Set();
                Assert.IsTrue(worker.Join(TimeSpan.FromSeconds(30)));
                if (shutdown != null) Assert.IsTrue(shutdown.Join(TimeSpan.FromSeconds(5)));
            }

            h.Career.Refresh();
            Assert.IsFalse(wasProjected);
            Assert.IsNull(h.Career.LastError);
            if (failSwap)
            {
                CollectionAssert.AreEqual(oldSave, File.ReadAllBytes(save));
                CollectionAssert.AreEqual(oldSidecar, File.ReadAllBytes(sidecar));
            }
            var reopened = new CareerSaveSlots(h.Temp.Directory);
            Assert.AreEqual(failSwap ? 0 : 1, reopened.Describe(CareerSaveSlot.Autosave).RoundsPlayed);
            Assert.AreEqual(failSwap ? 0 : 1, reopened.Load(CareerSaveSlot.Autosave).Season.Calendar.NextRoundIndex);
            CollectionAssert.AreEquivalent(new[] { save, sidecar, Path.Combine(h.Temp.Directory, "careers.lock") }, Directory.GetFiles(h.Temp.Directory));
        }

        [Test]
        public void ShutdownDuringLoadCannotInvalidateAReplacementSave()
        {
            using var h = new Harness();
            h.Start();
            h.Career.QuitToMainMenu();
            string save = h.Temp.Slots.SavePath(CareerSaveSlot.Autosave);
            string sidecar = Path.ChangeExtension(save, ".slot");
            byte[] validSave = File.ReadAllBytes(save);
            byte[] validSidecar = File.ReadAllBytes(sidecar);
            File.WriteAllBytes(save, new byte[] { 0 });

            using var awaitingInvalidation = new ManualResetEventSlim();
            using var releaseWorker = new ManualResetEventSlim();
            h.Career.WriteAdmissionProbe = () => { awaitingInvalidation.Set(); releaseWorker.Wait(); };
            h.Career.ContinueCareer();
            Thread worker = h.StartWorker();
            Thread shutdown = null;
            try
            {
                Assert.IsTrue(awaitingInvalidation.Wait(TimeSpan.FromSeconds(5)));
                shutdown = StartThread(h.Career.Dispose);
                Assert.IsTrue(shutdown.Join(TimeSpan.FromSeconds(5)));
                File.WriteAllBytes(save, validSave);
            }
            finally
            {
                releaseWorker.Set();
                Assert.IsTrue(worker.Join(TimeSpan.FromSeconds(30)));
                if (shutdown != null) Assert.IsTrue(shutdown.Join(TimeSpan.FromSeconds(5)));
            }

            h.Career.Refresh();
            Assert.AreEqual(ClientScreens.MainMenu, h.Flow.Current);
            Assert.IsNull(h.Career.LastError);
            CollectionAssert.AreEqual(validSidecar, File.ReadAllBytes(sidecar));
            Assert.AreEqual(CareerSlotState.Ready, h.Temp.Slots.Describe(CareerSaveSlot.Autosave).State);
        }

        [Test]
        public void ShutdownDoesNotWaitForReadOnlyProjection()
        {
            using var h = new Harness();
            h.Start();
            using var projecting = new ManualResetEventSlim();
            using var finishProjection = new ManualResetEventSlim();
            h.Career.ProjectionProbe = _ => { projecting.Set(); finishProjection.Wait(); };
            uint day = h.Career.Home.WorldDay;
            h.Career.Progress();
            Thread worker = h.StartWorker();
            Thread shutdown = null;
            try
            {
                Assert.IsTrue(projecting.Wait(TimeSpan.FromSeconds(5)));
                shutdown = StartThread(h.Career.Dispose);
                Assert.IsTrue(shutdown.Join(TimeSpan.FromSeconds(5)), "Shutdown must not join read-only work.");
            }
            finally
            {
                finishProjection.Set();
                Assert.IsTrue(worker.Join(TimeSpan.FromSeconds(30)));
                if (shutdown != null) Assert.IsTrue(shutdown.Join(TimeSpan.FromSeconds(5)));
            }
            h.Career.Refresh();
            Assert.AreEqual(day, h.Career.Home.WorldDay);
        }

        private static Thread StartThread(Action action)
        {
            var worker = new Thread(() => action()) { IsBackground = true };
            worker.Start();
            return worker;
        }

        private static void ReachMatchday(Harness h)
        {
            while (h.Career.Home.NextAction == CareerProgressAction.AdvanceDay)
            {
                h.Career.Progress();
                h.Finish();
            }
            Assert.AreEqual(CareerProgressAction.PlayMatchday, h.Career.Home.NextAction);
        }

        private static void WaitForWorker(ClientCareerCoordinator career)
        {
            var timeout = Stopwatch.StartNew();
            while (career.IsBusy && timeout.Elapsed < TimeSpan.FromSeconds(30))
            {
                career.Refresh();
                Thread.Yield();
            }
            Assert.IsFalse(career.IsBusy);
        }

        [Test]
        public void ProductionWorkerCompletesOffThread_AndIdlePollingKeepsTheRevisionStable()
        {
            using var temp = new TempSlots();
            using var career = new ClientCareerCoordinator(temp.Directory, RoundResolutionMode.QuickSimAll);
            Compose(career);
            career.Initialize();
            WaitForWorker(career);
            Assert.IsTrue(career.IsInitialized);
            int revision = career.Revision;
            var slots = career.Load.Slots;
            career.Refresh();
            Assert.AreEqual(revision, career.Revision);
            Assert.AreSame(slots, career.Load.Slots);
            career.OpenNewCareer(CareerTestSupport.WORLD_SEED);
            WaitForWorker(career);
            career.SelectClub(CareerTestSupport.MANAGED_CLUB);
            career.StartCareer();
            WaitForWorker(career);
            for (int i = 0; i < 10; i++)
            {
                int previous = career.Revision;
                career.Progress();
                WaitForWorker(career);
                Assert.Greater(career.Revision, previous);
                Assert.IsNull(career.LastError);
            }
            career.Dispose();
            career.Dispose();
            Assert.Throws<ObjectDisposedException>(career.Initialize);
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-11-03 | —      | P7b deterministic worker/UI publication and navigation regression cases. |
// | 1.1     | 2026-11-04 | —      | Retain the underlying load failure when navigation becomes stale. |
// | 1.2     | 2026-11-05 | —      | §5-P8: nine-screen composition; worker-run SubmitTransfer publishes its typed outcome and fresh market/finance snapshots. |
// | 1.3     | 2026-11-05 | —      | H1: out-of-range offer terms (wage above the [CROSS] #40 ceiling, negatives, zero length) are refused before the worker; the inclusive bound still reaches #31. |
// | 1.4     | 2026-11-05 | —      | M1: a failing projection keeps its last good view and the committed outcome publishes (injected probe). M2: player-reachable offer mistakes are typed refusals (H1 test rewritten); programmer errors stay exceptions. M4: quit reset, no stale result after a failed submit, closed-window refusal, OpenTransfers clears the result. |
// | 1.5 | 2026-11-05 | — | T1 live owner refusal and stale-market completed-sale regression. |
// | 1.6 | 2026-11-05 | — | T2: visible projection errors and consistent failed-entry rollback. |
// | 1.7 | 2026-11-05 | — | T3: projection retention, long-cache/order/saturation boundaries and test-host hygiene. |
// | 1.8 | 2026-11-05 | — | AR-1 M1: resume a current-format optional-empty #31 save; assert typed unavailability, stale wired cache independence and unchanged serialized state. |
// | 1.9 | 2026-11-05 | — | AR-2 M1: four Continue/Load cases covering empty #40 migration, nondefault populated preservation, complete finance state, market projections and accepted offers. |
// | 1.10 | 2026-11-05 | — | AR-3 M1: localized career formatter identity is retained and exposed for the Unity binding. |
// | 1.11 | 2026-11-18 | — | Cover failed preview recovery after abandoning an earlier selection. |
// | 1.12 | 2026-11-18 | — | Exercise queued cancellation, write admission and rollback races, and replay from unchanged slots. |
// | 1.13 | 2026-11-18 | — | Observe actual writer drain entry before asserting that shutdown waits. |
// | 1.14 | 2026-11-19 | — | Verify pending and completed worker publication carries dated fixtures. |
// | 1.15 | 2026-11-19 | — | Keep scorelines private until matchday completion is published. |
// | 1.16 | 2026-12-21 | — | Cover resumed availability, read-only navigation and failed projection recovery. |
// | 1.17 | 2026-12-21 | — | Exercise resumed careers with a populated or empty discipline tally. |
// | 1.18 | 2026-12-27 | — | Read injuries and bans from the squad snapshot and its per-player text. |
// | 1.19 | 2026-12-31 | — | Deleting a save from the picker, and a delete that fails. |
// | 1.20 | 2026-12-31 | — | PR #607 review: a delete of a replaced save, and a leftover file. |
// | 1.21 | 2026-12-31 | — | The save folder also holds the lock file. |
// | 1.22 | 2026-12-31 | — | Squad carries the injuries and bans; Availability is gone. |
#endregion
