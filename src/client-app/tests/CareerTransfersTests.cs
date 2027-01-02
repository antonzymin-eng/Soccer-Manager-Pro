// File:     src/client-app/tests/CareerTransfersTests.cs
// Created:  2026-11-05
// Modified: 2026-12-30 (the window closes on a date)
// Modified (prior): 2026-11-05 (AR-2: T6: pin zero-clamped money slots and full uint window close day.)
// Author:   —
// Spec:     docs/tracking/interactive-unity-client-design.md §5-P8 (D-P8-1..3),
//           docs/design/ux-s2-transfers-finances.md §2–§4, Transfers #31 FR-TX-025, Club Finances #40
//           FR-FN-026, Code Standards #20
// Purpose:  Locks the host-free transfer/finance half: CareerSession.SubmitTransfer passes #31's typed
//           outcome through, refuses a closed window before #31, and never autosaves; the two sources read
//           the owners' state; the copy formats every outcome; the flow's moves are guarded. H1: a contract
//           wage up to long.MaxValue (legal at #31) still projects and formats. H2: a sale to a full buyer
//           reads as the buyer's squad, never the manager's.

using System;
using System.IO;

using NUnit.Framework;

using TacticalDirector.PlayerDatabase;
using TacticalDirector.SeasonSave;
using TacticalDirector.Transfers;
using TacticalDirector.UiFramework;

namespace TacticalDirector.ClientApp.Tests
{
    [TestFixture]
    public sealed class CareerTransfersTests
    {
        // ── CareerSession.SubmitTransfer ─────────────────────────────────────────────────────────────

        [TestCase(-1L)]
        [TestCase(long.MinValue)]
        public void DisplayedRemainingBudget_ClampsAtZeroInEveryMoneySlot(long remaining)
        {
            var market = new TransferMarketViewModel(true, 0, 1, true, 0, 44, 100, 101, 23, 25,
                1_000, 3, null, null, remaining);
            var finances = new ClubFinancesViewModel("Club", 1, 100, 101, 50, 0, 0, 0, remaining);
            var offer = new Offer(1, 2, 1, 0, 1, true);
            var text = new CareerScreenText();
            StringAssert.Contains("Remaining budget: 0 of 100.", text.Budget(in market));
            Assert.AreEqual("Not enough budget: 0 remaining.",
                text.Outcome(TransferSubmissionOutcome.InsufficientBudget, in offer, in market));
            string expected = text.Finances(new ClubFinancesViewModel("Club", 1, 100, 101, 50, 0, 0, 0, 0));
            Assert.AreEqual(expected, text.Finances(in finances));
        }

        [Test]
        public void WindowCloseDay_FormatsTheFullUnsignedRange()
        {
            var market = new TransferMarketViewModel(true, 0, 1, true, 0, uint.MaxValue, 100, 0, 23, 25,
                1_000, 3, null, null, 100);
            Assert.AreEqual("Transfer window open until 7/20/11761247.", new CareerScreenText().Window(in market));
        }

        [Test]
        public void GenesisBuy_AtTheClubsPrice_IsAccepted_AndMovesThePlayerBudgetAndRows()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            var holder = new CareerSessionHolder();
            holder.Set(session);
            var market = new TransferMarketSource(holder);
            TransferMarketViewModel before = market.Project();
            Assert.That(before.IsTransfersWired && before.IsWindowOpen, Is.True, "a new career opens in its window");
            Assert.That(before.RemainingBudget, Is.EqualTo(100_000L), "ERR-040-004 genesis ceiling");

            TransferPlayerRow target = CheapestOtherClubPlayer(before);
            long price = ClubPrice(session, target.PlayerId, buy: true);
            Assert.That(price, Is.LessThanOrEqualTo(before.RemainingBudget), "non-vacuity: an affordable target exists");
            Assert.AreEqual(TransferBidIssue.None, session.DiagnoseTransfer(
                new Offer(target.PlayerId, target.ClubId, price, 0L, 1, true)));
            Assert.AreEqual(before.RemainingBudget, session.Loop.RemainingTransferBudget(session.ManagedClubId));
            int revision = session.Revision;

            TransferSubmissionOutcome outcome = session.SubmitTransfer(
                new Offer(target.PlayerId, target.ClubId, price, before.DefaultWagePerPeriod, before.DefaultContractSeasons, true));

            Assert.That(outcome, Is.EqualTo(TransferSubmissionOutcome.Accepted));
            Assert.AreEqual(TransferBidIssue.WrongDirection, session.DiagnoseTransfer(
                new Offer(target.PlayerId, target.ClubId, price, 0L, 1, true)));
            Assert.AreEqual(before.RemainingBudget - price, session.Loop.RemainingTransferBudget(session.ManagedClubId));
            Assert.That(session.Revision, Is.EqualTo(revision + 1));
            Assert.That(session.IsBusy, Is.False);
            TransferMarketViewModel after = market.Project();
            Assert.That(after.CommittedSpend, Is.EqualTo(price));
            Assert.That(after.RemainingBudget, Is.EqualTo(before.RemainingBudget - price));
            Assert.That(after.ManagedSquadCount, Is.EqualTo(before.ManagedSquadCount + 1));
            TransferPlayerRow moved = RowOf(after, target.PlayerId);
            Assert.That(moved.ClubId, Is.EqualTo(session.ManagedClubId));
            Assert.That(moved.IsManaged && moved.HasContract, Is.True, "the buy inserted his managed contract");
            Assert.That(moved.ContractWagePerPeriod, Is.EqualTo(before.DefaultWagePerPeriod));

            ClubFinancesViewModel finances = new ClubFinancesSource(holder).Project();
            Assert.That(finances.CommittedTransferSpend, Is.EqualTo(price), "the finance view shows #31's committed fees");
            Assert.That(finances.RemainingTransferBudget, Is.EqualTo(100_000L - price));
        }

        [Test]
        public void TypedOutcomes_PassThroughUnchanged_AndOnlyAcceptedMutates()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            var holder = new CareerSessionHolder();
            holder.Set(session);
            var market = new TransferMarketSource(holder);
            var finances = new ClubFinancesSource(holder);
            TransferMarketViewModel before = market.Project();
            ClubFinancesViewModel cashBefore = finances.Project();
            TransferPlayerRow target = CheapestOtherClubPlayer(before);
            long price = ClubPrice(session, target.PlayerId, buy: true);

            Assert.That(session.SubmitTransfer(new Offer(target.PlayerId, target.ClubId, 1L, 1_000L, 1, true)),
                Is.EqualTo(TransferSubmissionOutcome.Rejected));
            Assert.That(session.SubmitTransfer(new Offer(target.PlayerId, target.ClubId, price - 1L, 1_000L, 1, true)),
                Is.EqualTo(TransferSubmissionOutcome.CounterOffered), "one below the price is inside the counter band");

            TransferPlayerRow expensive = MostExpensiveOtherClubPlayer(before);
            long dearPrice = ClubPrice(session, expensive.PlayerId, buy: true);
            Assert.That(dearPrice, Is.GreaterThan(before.RemainingBudget), "non-vacuity: the league's dearest player costs more than the base ceiling");
            Assert.That(session.SubmitTransfer(new Offer(expensive.PlayerId, expensive.ClubId, dearPrice, 1_000L, 1, true)),
                Is.EqualTo(TransferSubmissionOutcome.InsufficientBudget));

            TransferMarketViewModel after = market.Project();
            Assert.That(after.CommittedSpend, Is.Zero, "no refused outcome commits spend");
            Assert.That(after.ManagedSquadCount, Is.EqualTo(before.ManagedSquadCount));
            Assert.That(RowOf(after, target.PlayerId).ClubId, Is.EqualTo(target.ClubId));
            ClubFinancesViewModel cashAfter = finances.Project();
            Assert.That(cashAfter.Balance, Is.EqualTo(cashBefore.Balance), "no refused outcome moves the #40 balance");
            Assert.That(cashAfter.ContractCount, Is.EqualTo(cashBefore.ContractCount));
        }

        [Test]
        public void Sale_IsAccepted_AndCreditsTheBalanceWithoutTouchingTheCeiling()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            var holder = new CareerSessionHolder();
            holder.Set(session);
            var market = new TransferMarketSource(holder);
            var finances = new ClubFinancesSource(holder);
            TransferMarketViewModel before = market.Project();
            ClubFinancesViewModel cashBefore = finances.Project();
            TransferPlayerRow own = FirstContractedManagedPlayer(before);
            Assert.That(own.HasContract, Is.True, "non-vacuity: the sold player held a contract");
            int buyer = FirstOtherClub(before);
            long price = ClubPrice(session, own.PlayerId, buy: false, buyer: buyer);

            Assert.That(session.SubmitTransfer(new Offer(own.PlayerId, buyer, price, 0L, 1, false)),
                Is.EqualTo(TransferSubmissionOutcome.Accepted));

            ClubFinancesViewModel cashAfter = finances.Project();
            Assert.That(cashAfter.Balance, Is.EqualTo(cashBefore.Balance + price));
            Assert.That(cashAfter.TransferBudget, Is.EqualTo(cashBefore.TransferBudget), "only settlement sets the ceiling (FR-FN-003)");
            Assert.That(cashAfter.ContractCount, Is.EqualTo(cashBefore.ContractCount - 1), "the sale removed his contract");
            Assert.That(market.Project().ManagedSquadCount, Is.EqualTo(before.ManagedSquadCount - 1));
        }

        [Test]
        public void AcceptedTransfer_IsNotAutosaved_D_P8_2()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            var holder = new CareerSessionHolder();
            holder.Set(session);
            TransferMarketViewModel market = new TransferMarketSource(holder).Project();
            string autosave = temp.Slots.SavePath(CareerSaveSlot.Autosave);
            byte[] savedBefore = File.ReadAllBytes(autosave);
            TransferPlayerRow target = CheapestOtherClubPlayer(market);

            Assert.That(session.SubmitTransfer(new Offer(target.PlayerId, target.ClubId,
                ClubPrice(session, target.PlayerId, buy: true), 1_000L, 1, true)), Is.EqualTo(TransferSubmissionOutcome.Accepted));

            CollectionAssert.AreEqual(savedBefore, File.ReadAllBytes(autosave), "a transfer never writes the autosave slot");
        }

        [Test]
        public void ClosedWindow_IsRefusedBeforeTransfers_WithNothingChanged()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            var holder = new CareerSessionHolder();
            holder.Set(session);
            var market = new TransferMarketSource(holder);
            TransferPlayerRow target = CheapestOtherClubPlayer(market.Project());
            for (int guard = 0; market.Project().IsWindowOpen; guard++)
            {
                Assert.That(guard, Is.LessThan(500), "the summer window must close");
                session.Progress();
            }

            TransferMarketViewModel closed = market.Project();
            TransferPlayerRow stillThere = RowOf(closed, target.PlayerId);
            var refused = Assert.Throws<InvalidOperationException>(() => session.SubmitTransfer(
                new Offer(target.PlayerId, stillThere.ClubId, 1L, 1_000L, 1, true)));
            StringAssert.StartsWith("The transfer window is closed", refused.Message,
                "the session refuses before #31's own F4 throw becomes the control flow");
            Assert.That(session.IsBusy, Is.False);
            Assert.That(market.Project().CommittedSpend, Is.EqualTo(closed.CommittedSpend));
            Assert.That(RowOf(market.Project(), target.PlayerId).ClubId, Is.EqualTo(stillThere.ClubId));
        }

        [Test]
        public void ThirdSaleToTheSameBuyer_IsSquadFull_AndTheCopyNamesTheBuyerNotYourSquad()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            var holder = new CareerSessionHolder();
            holder.Set(session);
            var market = new TransferMarketSource(holder);
            TransferMarketViewModel before = market.Project();
            int buyer = FirstOtherClub(before);
            TransferClubRow buyerBefore = ClubOf(before, buyer);
            Assert.That(buyerBefore.SquadCount, Is.EqualTo(before.SquadCapacity - 2), "non-vacuity: genesis squads hold capacity - 2");
            Assert.That(ClubOf(before, session.ManagedClubId).SquadCount, Is.EqualTo(before.ManagedSquadCount));

            // Sell from the managed club's most-stocked position so the release-side check (ERR-031-007,
            // SquadDepleted) cannot fire before the buyer-side F5 check under test.
            var stock = new int[Enum.GetValues(typeof(PlayerPosition)).Length];
            foreach (TransferPlayerRow row in before.Players)
            {
                if (row.IsManaged) stock[(int)row.Position]++;
            }

            int deepest = 0;
            for (int p = 1; p < stock.Length; p++)
            {
                if (stock[p] > stock[deepest]) deepest = p;
            }

            var own = new TransferPlayerRow[3];
            int found = 0;
            foreach (TransferPlayerRow row in before.Players)
            {
                if (row.IsManaged && (int)row.Position == deepest && found < own.Length)
                {
                    own[found++] = row;
                }
            }

            Assert.That(found, Is.EqualTo(3));
            Assert.That(session.SubmitTransfer(new Offer(own[0].PlayerId, buyer, 1L, 0L, 1, false)), Is.EqualTo(TransferSubmissionOutcome.Accepted));
            Assert.That(session.SubmitTransfer(new Offer(own[1].PlayerId, buyer, 1L, 0L, 1, false)), Is.EqualTo(TransferSubmissionOutcome.Accepted));
            TransferMarketViewModel full = market.Project();
            Assert.That(ClubOf(full, buyer).SquadCount, Is.EqualTo(full.SquadCapacity), "the club row shows the full buyer");

            var third = new Offer(own[2].PlayerId, buyer, 1L, 0L, 1, false);
            Assert.That(session.SubmitTransfer(third), Is.EqualTo(TransferSubmissionOutcome.SquadFull));
            TransferMarketViewModel after = market.Project();
            Assert.That(after.ManagedSquadCount, Is.EqualTo(before.ManagedSquadCount - 2), "the manager's squad is not full");
            Assert.That(after.HasSquadRoom, Is.True);

            string message = new CareerScreenText().Outcome(TransferSubmissionOutcome.SquadFull, in third, in after);
            StringAssert.Contains(buyerBefore.Name, message);
            StringAssert.DoesNotContain("Your squad", message);
        }

        [Test]
        public void SellingGoalkeepersUntilSquadDepleted_IsACompleteElevenRule_NotAHeadCount_M8()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            var holder = new CareerSessionHolder();
            holder.Set(session);
            var market = new TransferMarketSource(holder);
            TransferMarketViewModel start = market.Project();
            var keepers = new System.Collections.Generic.List<TransferPlayerRow>();
            foreach (TransferPlayerRow row in start.Players)
            {
                if (row.IsManaged && row.Position == PlayerPosition.Goalkeeper) keepers.Add(row);
            }

            Assert.That(keepers.Count, Is.GreaterThanOrEqualTo(2), "non-vacuity: the squad carries goalkeepers to sell");
            Offer refusedOffer = default;
            TransferMarketViewModel at = start;
            bool depleted = false;
            for (int i = 0; i < keepers.Count && !depleted; i++)
            {
                at = market.Project();
                int buyer = -1;
                foreach (TransferClubRow club in at.Clubs)
                {
                    if (!club.IsManaged && club.SquadCount < at.SquadCapacity) { buyer = club.ClubId; break; }
                }

                Assert.That(buyer, Is.GreaterThanOrEqualTo(0), "a buyer with room exists");
                var offer = new Offer(keepers[i].PlayerId, buyer, 1L, 0L, 1, false);
                TransferSubmissionOutcome outcome = session.SubmitTransfer(offer);
                if (outcome == TransferSubmissionOutcome.SquadDepleted)
                {
                    depleted = true;
                    refusedOffer = offer;
                }
                else
                {
                    Assert.That(outcome, Is.EqualTo(TransferSubmissionOutcome.Accepted), "goalkeeper " + i);
                }
            }

            Assert.That(depleted, Is.True, "selling the last spare goalkeepers eventually leaves no complete eleven");
            TransferMarketViewModel after = market.Project();
            Assert.That(after.ManagedSquadCount, Is.GreaterThanOrEqualTo(18),
                "the refusal is the starting-eleven predicate, not a head-count limit");
            Assert.That(after.ManagedSquadCount, Is.EqualTo(at.ManagedSquadCount), "the refused sale changed nothing");
            Assert.That(RowOf(after, refusedOffer.PlayerId).IsManaged, Is.True);

            Assert.That(new CareerScreenText().Outcome(TransferSubmissionOutcome.SquadDepleted, in refusedOffer, in after),
                Is.EqualTo("You cannot sell him: your squad would be left without a complete starting eleven."));
        }

        [Test]
        public void ContractWageSum_ExactlyLongMaxIsExact_OneMoreUnitSaturates()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            var holder = new CareerSessionHolder(); holder.Set(session);
            var market = new TransferMarketSource(holder);
            var finances = new ClubFinancesSource(holder);
            long existing = finances.Project().ContractedWages;
            Assert.Greater(existing, 0L);
            TransferPlayerRow first = CheapestOtherClubPlayer(market.Project());
            Assert.AreEqual(TransferSubmissionOutcome.Accepted, session.SubmitTransfer(new Offer(
                first.PlayerId, first.ClubId, ClubPrice(session, first.PlayerId, true), long.MaxValue - existing, 1, true)));
            ClubFinancesViewModel exact = finances.Project();
            Assert.AreEqual(long.MaxValue, exact.ContractedWages);
            Assert.IsFalse(exact.IsContractedWagesSaturated, "exact maximum is representable");
            TransferPlayerRow second = CheapestOtherClubPlayer(market.Project());
            long fee = ClubPrice(session, second.PlayerId, true);
            Assert.LessOrEqual(fee, market.Project().RemainingBudget, "second buy is affordable");
            Assert.AreEqual(TransferSubmissionOutcome.Accepted, session.SubmitTransfer(new Offer(
                second.PlayerId, second.ClubId, fee, 1L, 1, true)));
            ClubFinancesViewModel overflow = finances.Project();
            Assert.AreEqual(long.MaxValue, overflow.ContractedWages);
            Assert.IsTrue(overflow.IsContractedWagesSaturated, "one unit above maximum is flagged");
        }

        [Test]
        public void HintCheckOrder_WindowAndFeePrecedeTheWagePolicy()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            var holder = new CareerSessionHolder(); holder.Set(session);
            var source = new TransferMarketSource(holder);
            TransferMarketViewModel open = source.Project();
            TransferPlayerRow target = CheapestOtherClubPlayer(open);
            var twoFaults = new Offer(target.PlayerId, target.ClubId, -1L, -1L, 1, true);
            Assert.AreEqual(TransferOfferIssue.FeeNegative, TransferOfferCheck.Check(in open, in twoFaults));
            for (int guard = 0; source.Project().IsWindowOpen; guard++)
            {
                Assert.Less(guard, 500, "the summer window must close");
                session.Progress();
            }
            TransferMarketViewModel closed = source.Project();
            var badWage = new Offer(target.PlayerId, target.ClubId, 1L, -1L, 1, true);
            Assert.AreEqual(TransferOfferIssue.WindowClosed, TransferOfferCheck.Check(in closed, in badWage));
        }

        [Test]
        public void HugeContractWage_LegalAtTransfers_StillProjectsAndFormats_H1()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            var holder = new CareerSessionHolder();
            holder.Set(session);
            var market = new TransferMarketSource(holder);
            var finances = new ClubFinancesSource(holder);
            TransferMarketViewModel before = market.Project();
            Assert.That(finances.Project().ContractedWages, Is.GreaterThan(0L), "non-vacuity: genesis contracts carry wages");
            TransferPlayerRow target = CheapestOtherClubPlayer(before);

            // #31's own seam bounds no wage; only the coordinator does (ClientAppConstants.MAX_OFFER_WAGE_PER_PERIOD).
            Assert.That(session.SubmitTransfer(new Offer(target.PlayerId, target.ClubId,
                ClubPrice(session, target.PlayerId, buy: true), long.MaxValue, 1, true)), Is.EqualTo(TransferSubmissionOutcome.Accepted));

            ClubFinancesViewModel view = finances.Project();
            Assert.That(view.ContractedWages, Is.EqualTo(long.MaxValue));
            Assert.That(view.IsContractedWagesSaturated, Is.True, "the exact sum exceeds long and says so");
            TransferMarketViewModel after = market.Project();
            TransferPlayerRow bought = RowOf(after, target.PlayerId);
            Assert.That(bought.ContractWagePerPeriod, Is.EqualTo(long.MaxValue));

            var text = new CareerScreenText();
            StringAssert.Contains("Contracted wages: more than 9223372036854775807 per period", text.Finances(in view));
            StringAssert.Contains("Contract: 9223372036854775807 per period", text.Player(0, in bought));
            StringAssert.Contains("Remaining budget:", text.Budget(in after));
        }

        [Test]
        public void MoneyAboveIntMaxValue_FormatsAsLong_AndDebtAtLongMinValueClamps()
        {
            var text = new CareerScreenText();
            long big = 3_000_000_000L;
            Assert.That(text.Text.Format("wage", "finance.wage", big), Is.EqualTo("Wage budget: 3000000000"));
            string lines = text.Finances(new ClubFinancesViewModel("Test FC", big, big, 0, big, 0, big, 1, big));
            StringAssert.Contains("Balance: 3000000000", lines);
            StringAssert.Contains("Contracted wages: 3000000000 per period across 1 contracts", lines);
            var row = new TransferPlayerRow(1, 2, "Club", "A Player", PlayerPosition.Forward, 25, 100, true, big, true, true, big, 2);
            StringAssert.Contains("estimated value 3000000000 | Contract: 3000000000 per period, 2 seasons", text.Player(0, in row));

            // -long.MinValue has no long; the debt line clamps to long.MaxValue instead of overflowing.
            StringAssert.Contains("overdrawn by 9223372036854775807",
                text.Finances(new ClubFinancesViewModel("Test FC", long.MinValue, 0, 0, 0, 0, 0, 0, 0)));

            Assert.Throws<ArgumentException>(() => text.Text.Format("wage", "finance.wage", -1L), "L stays non-negative");
            Assert.Throws<ArgumentException>(() => text.Text.Format("wage", "finance.wage", (object)1), "L is exact: an int is refused");
            Assert.DoesNotThrow(() => new S0TextRole("test.long", "{0:D}", "L"), "L admits the integer D format");
        }

        // ── sources ──────────────────────────────────────────────────────────────────────────────────

        [Test]
        public void MarketRows_CoverTheLeague_WithOwnersValuesAndCachedBetweenOperations()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            var holder = new CareerSessionHolder();
            Assert.That(new TransferMarketSource(holder).Project().HasCareer, Is.False, "no career → default");
            holder.Set(session);
            var source = new TransferMarketSource(holder);
            TransferMarketViewModel market = source.Project();

            int expected = 0;
            foreach (int club in session.League.ClubIds())
            {
                expected += session.Loop.Progression.SquadFor(club).Count;
            }

            Assert.That(market.Players.Count, Is.EqualTo(expected), "one row per league player");
            Assert.That(market.Clubs.Count, Is.EqualTo(session.League.ClubIds().Length));
            Assert.That(market.SquadCapacity, Is.EqualTo(PlayerDatabaseConstants.CLUB_SQUAD_SIZE));
            foreach (TransferPlayerRow row in market.Players)
            {
                Assert.That(session.Loop.Progression.TryFindPlayer(row.PlayerId, out PlayerRecord record, out int owner), Is.True);
                Assert.That(row.ClubId, Is.EqualTo(owner));
                Assert.That(row.EstimatedValue, Is.EqualTo(PlayerValuation.ValuePlayer(in record.Attributes, record.Age)), "D-P8-1");
                Assert.That(row.IsManaged, Is.EqualTo(owner == session.ManagedClubId));
                Assert.That(row.CurrentAbility, Is.EqualTo(session.Loop.Progression.LifecycleView(owner, row.PlayerId).CurrentAbility),
                    "the row shows #28's current ability");
                Assert.That(row.CurrentAbility, Is.GreaterThan(0), "non-vacuity: a zero ability would hide a dropped field");
                if (!row.IsManaged)
                {
                    Assert.That(row.HasContract, Is.False, "only managed contracts exist at minimal #31");
                }
            }

            Assert.That(source.Project().Players, Is.SameAs(market.Players), "unchanged revision → cached");
        }

        [Test]
        public void MarketRows_ShowEachPlayersAvailability_FromTheCareerState()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            var holder = new CareerSessionHolder();
            holder.Set(session);
            var source = new TransferMarketSource(holder);
            Assert.That(session.Loop.Career, Is.Not.Null, "the production injury dial is armed in StartNew");
            TransferMarketViewModel market = source.Project();
            bool sawUnavailable = false;
            for (int step = 0; step < 2000 && !sawUnavailable; step++)
            {
                session.Progress();
                market = source.Project();
                foreach (TransferPlayerRow row in market.Players)
                {
                    if (!row.IsAvailable) { sawUnavailable = true; break; }
                }
            }

            Assert.That(sawUnavailable, Is.True, "non-vacuity: an injury occurs within the bounded progress");
            foreach (TransferPlayerRow row in market.Players)
            {
                Assert.That(row.IsAvailable, Is.EqualTo(session.Loop.Career.IsAvailable(row.ClubId, row.PlayerId)),
                    "player " + row.PlayerId);
            }
        }

        [Test]
        public void Finances_ReadTheManagedClubsLedgerAndContracts()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            var holder = new CareerSessionHolder();
            holder.Set(session);
            ClubFinancesViewModel view = new ClubFinancesSource(holder).Project();
            var ledger = session.Loop.FinanceView(session.ManagedClubId);
            Contract[] contracts = session.Loop.TransfersSnapshot().ContractsSnapshot();
            long wages = 0;
            foreach (Contract c in contracts)
            {
                wages += c.WagePerPeriod;
            }

            Assert.That(view.HasCareer, Is.True);
            Assert.That(view.Balance, Is.EqualTo(ledger.Balance));
            Assert.That(view.TransferBudget, Is.EqualTo(ledger.TransferBudget));
            Assert.That(view.WageBudget, Is.EqualTo(ledger.WageBudget));
            Assert.That(view.WageBillAggregate, Is.EqualTo(ledger.WageBillAggregate));
            Assert.That(view.IsWageBillTracked, Is.False, "#40 KD-5: no wage-bill producer yet");
            Assert.That(view.ContractCount, Is.EqualTo(contracts.Length));
            Assert.That(view.ContractCount, Is.GreaterThan(0), "non-vacuity: genesis seeds managed contracts (FR-TX-028)");
            Assert.That(view.ContractedWages, Is.EqualTo(wages));
            Assert.That(view.RemainingTransferBudget, Is.EqualTo(ledger.TransferBudget));
        }

        // ── copy ─────────────────────────────────────────────────────────────────────────────────────

        [Test]
        public void EveryOutcome_HasItsOwnMessage_InBothDirections()
        {
            var text = new CareerScreenText();
            // Distinct counts so each asserted field is provably the one the copy reads: manager 23, capacity 25, buyer 24.
            var market = new TransferMarketViewModel(true, 0, 3, true, 0, 44, 100_000, 40_000, 23, 25, 1_000, 3,
                new System.Collections.ObjectModel.ReadOnlyCollection<TransferPlayerRow>(new TransferPlayerRow[0]),
                new System.Collections.ObjectModel.ReadOnlyCollection<TransferClubRow>(new[]
                {
                    new TransferClubRow(0, "Managed FC", true, 23), new TransferClubRow(7, "Buyer Town", false, 24)
                }), 60_000);
            var buy = new Offer(1, 7, 1L, 1_000L, 1, true);
            var sell = new Offer(2, 7, 1L, 0L, 1, false);
            foreach (Offer offer in new[] { buy, sell })
            {
                var seen = new System.Collections.Generic.HashSet<string>();
                foreach (TransferSubmissionOutcome outcome in Enum.GetValues(typeof(TransferSubmissionOutcome)))
                {
                    Assert.That(seen.Add(text.Outcome(outcome, in offer, in market)), Is.True,
                        outcome + (offer.IsBuy ? " (buy)" : " (sell)") + " repeats another message");
                }
            }

            StringAssert.Contains("60000", text.Outcome(TransferSubmissionOutcome.InsufficientBudget, in buy, in market));
            string fullBuy = text.Outcome(TransferSubmissionOutcome.SquadFull, in buy, in market);
            string fullSell = text.Outcome(TransferSubmissionOutcome.SquadFull, in sell, in market);
            Assert.That(fullBuy, Is.EqualTo("Your squad is full (25). Sell a player first."), "capacity, not the manager's count");
            Assert.That(fullSell, Is.EqualTo("Buyer Town has no room in its squad (25)."), "a sale's F5 is the buyer's squad");
            StringAssert.DoesNotContain("Your squad", fullSell);
            Assert.That(text.Outcome(TransferSubmissionOutcome.SquadDepleted, in buy, in market),
                Is.EqualTo("That club cannot release him: it would be left without a complete starting eleven."));
            Assert.That(text.Outcome(TransferSubmissionOutcome.SquadDepleted, in sell, in market),
                Is.EqualTo("You cannot sell him: your squad would be left without a complete starting eleven."));
            var unknownBuyer = new Offer(2, 99, 1L, 0L, 1, false);
            Assert.Throws<ArgumentException>(() => text.Outcome(TransferSubmissionOutcome.SquadFull, in unknownBuyer, in market));
            StringAssert.Contains("8/14/2026", text.Window(in market));
            Assert.That(market.HasSquadRoom, Is.True, "23 of 25");
        }

        [Test]
        public void Finances_ShowDebtAsOverdrawn_AndTheWageBillAsNotTracked()
        {
            var text = new CareerScreenText();
            string debt = text.Finances(new ClubFinancesViewModel("Test FC", -2_500, 100_000, 0, 50_000, 0, 3_000, 3, 100_000));
            StringAssert.Contains("overdrawn by 2500", debt);
            StringAssert.Contains("not tracked yet", debt);
            StringAssert.Contains("3000", debt);
            Assert.That(text.Finances(default), Is.Empty);
        }

        [Test]
        public void WageBillLine_FollowsTheTrackedFlag_BothBranches_L5()
        {
            var text = new CareerScreenText();
            string untracked = text.Finances(new ClubFinancesViewModel("Test FC", 1, 100, 0, 50, 777, 3_000, 3, 100_000));
            StringAssert.Contains("Wage bill: not tracked yet", untracked);
            StringAssert.DoesNotContain("777", untracked, "an untracked aggregate is never shown");

            string tracked = text.Finances(new ClubFinancesViewModel("Test FC", 1, 100, 0, 50, 777, 3_000, 3, 100, isWageBillTracked: true));
            StringAssert.Contains("Wage bill: 777 per period", tracked);
            StringAssert.DoesNotContain("not tracked yet", tracked);
        }

        [Test]
        public void OfferCheck_NamesEachMistake_AndTheCopySaysIt_M2()
        {
            var players = new System.Collections.ObjectModel.ReadOnlyCollection<TransferPlayerRow>(new[]
            {
                new TransferPlayerRow(1, 7, "Seller", "A Player", PlayerPosition.Forward, 25, 100, true, 1_000, false, false, 0, 0),
                new TransferPlayerRow(2, 0, "Managed FC", "B Player", PlayerPosition.Forward, 25, 100, true, 1_000, true, true, 500, 2),
            });
            var clubs = new System.Collections.ObjectModel.ReadOnlyCollection<TransferClubRow>(new[]
            {
                new TransferClubRow(0, "Managed FC", true, 23), new TransferClubRow(7, "Seller", false, 23), new TransferClubRow(8, "Other", false, 23)
            });
            TransferMarketViewModel open = new TransferMarketViewModel(true, 0, 3, true, 0, 44, 100_000, 0, 23, 25, 1_000, 3, players, clubs, 100_000);
            TransferMarketViewModel closed = new TransferMarketViewModel(true, 0, 60, false, 0, 44, 100_000, 0, 23, 25, 1_000, 3, players, clubs, 100_000);
            long max = ClientAppConstants.MAX_OFFER_WAGE_PER_PERIOD;
            Assert.That(TransferOfferCheck.Check(default, new Offer(1, 7, 1, 1, 1, true)), Is.EqualTo(TransferOfferIssue.TransfersUnavailable));
            var unwired = new TransferMarketViewModel(false, 0, 3, false, 0, 0, 0, 0, 0, 25, 0, 0, players, clubs, 100_000);
            Assert.That(TransferOfferCheck.Check(in unwired, new Offer(1, 7, 1, 1, 1, true)), Is.EqualTo(TransferOfferIssue.TransfersUnavailable));
            Assert.That(TransferOfferCheck.Check(in closed, new Offer(1, 7, 1, 1, 1, true)), Is.EqualTo(TransferOfferIssue.WindowClosed));
            Assert.That(TransferOfferCheck.Check(in open, new Offer(1, 7, 0, 0, 1, true)), Is.EqualTo(TransferOfferIssue.None), "zero fee and wage are legal");
            Assert.That(TransferOfferCheck.Check(in open, new Offer(1, 7, 1, max, 1, true)), Is.EqualTo(TransferOfferIssue.None), "the wage bound is inclusive");
            Assert.That(TransferOfferCheck.Check(in open, new Offer(2, 8, 1, 0, 1, false)), Is.EqualTo(TransferOfferIssue.None));
            Assert.That(TransferOfferCheck.Check(in open, new Offer(3, 7, 1, 1, 1, true)), Is.EqualTo(TransferOfferIssue.UnknownPlayer));
            Assert.That(TransferOfferCheck.Check(in open, new Offer(2, 7, 1, 1, 1, true)), Is.EqualTo(TransferOfferIssue.WrongDirection), "buying your own player");
            Assert.That(TransferOfferCheck.Check(in open, new Offer(1, 8, 1, 0, 1, false)), Is.EqualTo(TransferOfferIssue.WrongDirection), "selling another club's player");
            Assert.That(TransferOfferCheck.Check(in open, new Offer(1, 8, 1, 1, 1, true)), Is.EqualTo(TransferOfferIssue.WrongCounterparty), "buy from a club that is not his");
            Assert.That(TransferOfferCheck.Check(in open, new Offer(2, 0, 1, 0, 1, false)), Is.EqualTo(TransferOfferIssue.WrongCounterparty), "sale to the managed club");
            Assert.That(TransferOfferCheck.Check(in open, new Offer(2, 99, 1, 0, 1, false)), Is.EqualTo(TransferOfferIssue.WrongCounterparty), "sale to an unlisted club");
            Assert.That(TransferOfferCheck.Check(in open, new Offer(1, 7, -1, 1, 1, true)), Is.EqualTo(TransferOfferIssue.FeeNegative));
            Assert.That(TransferOfferCheck.Check(in open, new Offer(1, 7, 1, -1, 1, true)), Is.EqualTo(TransferOfferIssue.WageOutOfRange));
            Assert.That(TransferOfferCheck.Check(in open, new Offer(1, 7, 1, max + 1, 1, true)), Is.EqualTo(TransferOfferIssue.WageOutOfRange));
            Assert.That(TransferOfferCheck.Check(in open, new Offer(1, 7, 1, 1, 0, true)), Is.EqualTo(TransferOfferIssue.LengthTooShort));

            var text = new CareerScreenText();
            var seen = new System.Collections.Generic.HashSet<string>();
            foreach (TransferOfferIssue issue in Enum.GetValues(typeof(TransferOfferIssue)))
            {
                if (issue == TransferOfferIssue.None)
                {
                    Assert.Throws<ArgumentOutOfRangeException>(() => text.Issue(issue));
                    continue;
                }

                string sentence = text.Issue(issue);
                Assert.That(sentence, Is.Not.Empty);
                Assert.That(seen.Add(sentence), Is.True, issue + " repeats another sentence");
                StringAssert.DoesNotContain("F6", sentence, "no developer text");
            }

            StringAssert.Contains(max.ToString(), text.Issue(TransferOfferIssue.WageOutOfRange));

            // One result line: the outcome worded by the result's own offer, or the refusal.
            var sell = new Offer(2, 7, 1, 0, 1, false);
            Assert.That(text.Result(default, in open), Is.Empty);
            Assert.That(text.Result(TransferResult.FromOutcome(in sell, TransferSubmissionOutcome.SquadDepleted), in open),
                Is.EqualTo("You cannot sell him: your squad would be left without a complete starting eleven."));
            Assert.That(text.Result(TransferResult.FromRefusal(in sell, TransferOfferIssue.WindowClosed), in open),
                Is.EqualTo("The transfer window is closed."));
            Assert.Throws<ArgumentException>(() => TransferResult.FromRefusal(in sell, TransferOfferIssue.None));
        }

        // ── flow ─────────────────────────────────────────────────────────────────────────────────────

        [Test]
        public void TransferMoves_AreRefusedWithoutTheScreens_AndOffCareerHome()
        {
            var seven = new ClientScreenFlow(
                Reg(ClientScreens.MainMenu), Reg(ClientScreens.TacticsSetup), Reg(ClientScreens.MatchView),
                Reg(ClientScreens.PostMatchReport), Reg(ClientScreens.CareerHome), Reg(ClientScreens.NewCareer),
                Reg(ClientScreens.LoadCareer));
            Assert.That(seven.HasTransferScreens, Is.False);
            seven.ContinueCareer();
            Assert.Throws<InvalidOperationException>(seven.OpenTransfers);
            Assert.Throws<InvalidOperationException>(seven.OpenClubFinances);

            var nine = new ClientScreenFlow(
                Reg(ClientScreens.MainMenu), Reg(ClientScreens.TacticsSetup), Reg(ClientScreens.MatchView),
                Reg(ClientScreens.PostMatchReport), Reg(ClientScreens.CareerHome), Reg(ClientScreens.NewCareer),
                Reg(ClientScreens.LoadCareer), Reg(ClientScreens.Transfers), Reg(ClientScreens.ClubFinances));
            Assert.That(nine.HasTransferScreens && nine.HasCareerScreens, Is.True);
            Assert.Throws<InvalidOperationException>(nine.OpenTransfers, "Main Menu is not Career Home");
            nine.ContinueCareer();
            nine.OpenTransfers();
            Assert.Throws<InvalidOperationException>(nine.QuitToMainMenu, "quit only from Career Home");
            Assert.Throws<InvalidOperationException>(nine.OpenClubFinances, "no Transfers → Finances edge");
            nine.CloseTransfers();
            Assert.That(nine.Current, Is.EqualTo(ClientScreens.CareerHome));

            Assert.Throws<ArgumentException>(() => new ClientScreenFlow(
                Reg(ClientScreens.MainMenu), Reg(ClientScreens.TacticsSetup), Reg(ClientScreens.MatchView),
                Reg(ClientScreens.PostMatchReport), Reg(ClientScreens.CareerHome), Reg(ClientScreens.NewCareer),
                Reg(ClientScreens.LoadCareer), Reg(ClientScreens.ClubFinances), Reg(ClientScreens.Transfers)),
                "transposed registrations are refused");
        }

        // ── helpers ──────────────────────────────────────────────────────────────────────────────────

        private static ScreenRegistration Reg(ScreenId id) => new ScreenRegistration(id, null, null);

        // The club's acceptance price, computed exactly as TransferCommands.SubmitBid computes it. The UI never
        // shows it (D-P8-1); the test needs it to build deterministic Accepted / CounterOffered offers.
        // This deliberately mirrors #31's private pricing (positional stock excluding the player, then
        // PlayerValuation.CounterpartyValue). If #31 changes its pricing, the Accepted / CounterOffered
        // assertions above fail loudly, which is the intended drift alarm: update this helper with #31.
        private static long ClubPrice(CareerSession session, int playerId, bool buy, int buyer = -1)
        {
            Assert.That(session.Loop.Progression.TryFindPlayer(playerId, out PlayerRecord record, out int owner), Is.True);
            int counterparty = buy ? owner : buyer;
            Squad squad = session.Loop.Progression.SquadFor(counterparty);
            int stock = 0;
            for (int i = 0; i < squad.Count; i++)
            {
                if (squad.GetPlayer(i).Position == record.Position)
                {
                    stock++;
                }
            }

            if (buy)
            {
                stock--;
            }

            return PlayerValuation.CounterpartyValue(in record.Attributes, record.Age, stock);
        }

        private static TransferPlayerRow CheapestOtherClubPlayer(in TransferMarketViewModel market)
        {
            TransferPlayerRow best = default;
            long value = long.MaxValue;
            foreach (TransferPlayerRow row in market.Players)
            {
                if (!row.IsManaged && row.EstimatedValue < value)
                {
                    best = row;
                    value = row.EstimatedValue;
                }
            }

            Assert.That(value, Is.LessThan(long.MaxValue));
            return best;
        }

        private static TransferPlayerRow MostExpensiveOtherClubPlayer(in TransferMarketViewModel market)
        {
            TransferPlayerRow best = default;
            long value = -1;
            foreach (TransferPlayerRow row in market.Players)
            {
                if (!row.IsManaged && row.EstimatedValue > value)
                {
                    best = row;
                    value = row.EstimatedValue;
                }
            }

            return best;
        }

        private static TransferPlayerRow FirstContractedManagedPlayer(in TransferMarketViewModel market)
        {
            foreach (TransferPlayerRow row in market.Players)
            {
                if (row.IsManaged && row.HasContract)
                {
                    return row;
                }
            }

            throw new AssertionException("no contracted managed player");
        }

        private static int FirstOtherClub(in TransferMarketViewModel market)
        {
            foreach (TransferClubRow club in market.Clubs)
            {
                if (!club.IsManaged)
                {
                    return club.ClubId;
                }
            }

            throw new AssertionException("no other club");
        }

        private static TransferClubRow ClubOf(in TransferMarketViewModel market, int clubId)
        {
            foreach (TransferClubRow club in market.Clubs)
            {
                if (club.ClubId == clubId)
                {
                    return club;
                }
            }

            throw new AssertionException("club " + clubId + " is not listed");
        }

        private static TransferPlayerRow RowOf(in TransferMarketViewModel market, int playerId)
        {
            foreach (TransferPlayerRow row in market.Players)
            {
                if (row.PlayerId == playerId)
                {
                    return row;
                }
            }

            throw new AssertionException("player " + playerId + " is not listed");
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-11-05 | —      | Initial creation (§5-P8): SubmitTransfer outcomes/refusals/no-autosave, sources, copy and flow guards. |
// | 1.1     | 2026-11-05 | —      | H1: long.MaxValue contract wage projects (saturated) and formats; money above int.MaxValue formats; long.MinValue debt clamps. H2: third fee-1 sale to one buyer is SquadFull with buyer-named copy; club rows carry SquadCount; EveryOutcome covers both directions. |
// | 1.2 | 2026-11-05 | — | M5: committed/remaining finance fields, row CurrentAbility and IsAvailable asserted against their owners (availability with a bounded-progress non-vacuity guard). M8: goalkeepers sold until SquadDepleted at >= 18 players, new copy. L5: wage-bill both branches. L6: contracted seller asserted, refused outcomes leave the balance, distinct squad counts in the copy fixture, ClubPrice drift note. M2: OfferCheck/Issue/Result copy. |
// | 1.3 | 2026-11-05 | — | T1 view-model headroom is supplied as owner data. |
// | 1.4 | 2026-11-05 | — | T3: projection retention, long-cache/order/saturation boundaries and test-host hygiene. |
// | 1.5 | 2026-11-05 | — | T6: pin zero-clamped money slots and full uint window close day. |
// | 1.6 | 2026-12-30 | — | The window closes on a calendar date. |
#endregion
