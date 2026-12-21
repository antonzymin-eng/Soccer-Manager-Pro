// File:     src/client-app/CareerScreenText.cs
// Created:  2026-11-03
// Modified: 2026-12-21
// Modified (prior): 2026-11-20
// Modified (prior): 2026-11-19 (Localize completed-round scores and format standings columns.)
// Author:   —
// Spec:     Interactive Unity client §5-P7, UX detailed plan §7.5, Localization #49 KD-5
// Purpose:  Separate career copy and host-free presentation formatting over the shared typed formatter.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

using TacticalDirector.InjuriesMedical;
using TacticalDirector.Localization;
using TacticalDirector.SeasonSave;
using TacticalDirector.Transfers;

namespace TacticalDirector.ClientApp
{
    /// <summary>Career-only static keys and display patterns; no S0 catalogue/hash change.</summary>
    public sealed class CareerScreenText
    {
        private static S0TextRole R(string key, string text, string types = "") => new S0TextRole("ui.career.", key, text, types);
        private static readonly S0TextRole[] Roles =
        {
            R("new", "New career"), R("continue", "Continue career"), R("load", "Load career"),
            R("home", "Career home"), R("start", "Start career"), R("back", "Back"),
            R("quit", "Return to Main Menu (without saving)"), R("retry", "Retry career storage"),
            R("busy", "Working... Please wait; navigation and changes are unavailable."),
            R("entry.failed", "The career could not be shown. Return to Main Menu and try Continue."),
            R("no_save", "No loadable career save. Start a career or choose Load to inspect slots."),
            R("choose", "Choose a club. The league is generated; the default objective is a top-half finish."),
            R("select", "Select {0}", "S"), R("selected", "Selected: {0}", "S"),
            R("selection.ready", "Club selected. Ready to start."),
            R("warning", "Saves may become incompatible until the release-readiness checkpoint. Keep a manual save before leaving."),
            R("day", "Advance one day"), R("matchday", "Resolve matchday (on Career Home)"), R("season", "Start next season"),
            R("none", "No progress action available"), R("table", "League table"), R("save", "Save to manual slot {0}", "I"),
            R("slot.auto", "Autosave"), R("slot.manual", "Manual slot {0}", "I"),
            R("empty", "Empty"), R("ready", "Ready"), R("damaged", "Damaged or unreadable - cannot load"),
            R("incompatible", "Incompatible with this build - cannot load"),
            R("slot", "{0}: {1}", "SS"), R("slot.facts", "{0} | {1} | Season {2}, day {3}, round {4}/{5}, position {6}", "SSIIIII"),
            R("overview", "{0} | Season {1}, day {2} | Position {3} | Rounds {4}/{5}", "SIIIII"),
            R("attention", "Injured players: {0}. Board target: position {1} or better. {2}", "IIS"),
            R("ontrack", "Objective on track."), R("offtrack", "Objective off track."),
            R("next", "Next: {0} ({1}), day {2}, in {3} days.", "SSII"), R("home.venue", "home"), R("away.venue", "away"),
            R("complete", "No remaining fixture this season."), R("result", "Last result: {0} {1} - {2} {3}", "SIIS"),
            R("changed", "Last action: {0}", "S"), R("change.None", "No recent action"),
            R("change.Started", "Career started"), R("change.Resumed", "Career resumed"),
            R("change.DayAdvanced", "Day advanced"), R("change.RoundPlayed", "Round resolved"), R("change.SeasonRolled", "New season started"),
            R("results", "Round {0} results", "I"), R("results.score", "{0} {1} - {2} {3}", "SIIS"),
            R("club.managed", "{0} (you)", "S"),
            R("table.position", "Pos"), R("table.club", "Club"), R("table.played", "P"),
            R("table.won", "W"), R("table.drawn", "D"), R("table.lost", "L"),
            R("table.goals_for", "GF"), R("table.goals_against", "GA"),
            R("table.goal_difference", "GD"), R("table.points", "Pts"),
            R("squad", "Squad"), R("availability", "Availability"),
            R("squad.back", "Back to Career Home"),
            R("squad.missing", "Squad data is unavailable."),
            R("squad.lineup", "Automatic starting XI"),
            R("squad.preview", "Based on today's squad and availability. The lineup can change by matchday."),
            R("squad.no_fixture", "Your club has no remaining fixture this season."),
            R("squad.no_lineup", "The squad cannot field a complete starting XI today."),
            R("squad.backfill", "The automatic selection includes an unavailable player so the club can field a full XI."),
            R("squad.others", "Other squad players"), R("squad.roster", "Squad players"),
            R("squad.no_others", "No other squad players."),
            R("squad.player", "{0} | {1}", "SS"),
            R("squad.player.status", "{0} | {1}", "SS"),
            R("availability.injuries", "Injuries"), R("availability.suspensions", "League suspensions"),
            R("availability.no_injuries", "No current injuries."), R("availability.no_suspensions", "No current league suspensions."),
            R("availability.medical_missing", "Medical data is unavailable for this career."),
            R("availability.discipline_missing", "Discipline data is unavailable for this career."),
            R("injury.Minor", "Minor injury"), R("injury.Moderate", "Moderate injury"),
            R("injury.Serious", "Serious injury"),
            R("injury.days.one", "{0} ({1} day of recovery left)", "SI"),
            R("injury.days.other", "{0} ({1} days of recovery left)", "SI"),
            R("ban.one", "Suspended ({0} league match left)", "I"),
            R("ban.other", "Suspended ({0} league matches left)", "I"),
            R("autosave.error", "Autosave failed: {0}", "S"),
            R("schedule", "Schedule"), R("schedule.list", "Fixtures"), R("schedule.calendar", "Calendar"),
            R("schedule.previous", "Previous week"), R("schedule.current", "Current week"), R("schedule.next", "Next week"),
            R("schedule.week", "Days {0} to {1}", "LL"),
            R("schedule.page", "Fixtures {0} to {1} of {2}", "III"),
            R("schedule.page.previous", "Earlier fixtures"), R("schedule.page.current", "Upcoming fixtures"),
            R("schedule.page.next", "Later fixtures"),
            R("table.page", "Positions {0} to {1} of {2}", "III"),
            R("table.page.previous", "Higher positions"), R("table.page.current", "Your position"),
            R("table.page.next", "Lower positions"),
            R("schedule.day", "Day {0}", "L"), R("schedule.today", "Day {0} (today)", "L"),
            R("schedule.fixture", "{0} | {1} ({2}) | {3}", "SSSS"),
            R("schedule.free", "{0} | No club fixture", "S"),
            R("schedule.empty", "No fixtures are scheduled for your club this season."),
            R("schedule.played", "Played"), R("schedule.matchday", "Matchday"), R("schedule.upcoming", "Upcoming"),
            // §5-P8 Transfers / Club Finances (ux-s2-transfers-finances.md §3–§4). Money slots are L (non-negative
            // long) end to end: #31 accepts any non-negative wage, so an amount above int.MaxValue is legal data and
            // must format, never throw (H1).
            R("transfers", "Transfers"), R("finances", "Club finances"),
            R("transfer.window.open", "Transfer window open until day {0}.", "L"),
            R("transfer.window.closed", "Transfer window closed. The next window opens at the start of next season."),
            R("transfer.budget", "Remaining budget: {0} of {1}.", "LL"),
            R("transfer.squad", "Squad: {0} / {1}", "II"),
            R("transfer.tab.others", "Other clubs' players"), R("transfer.tab.own", "Your squad"),
            R("position.Goalkeeper", "Goalkeeper"), R("position.Defender", "Defender"),
            R("position.Midfielder", "Midfielder"), R("position.Forward", "Forward"),
            R("transfer.row", "{0} | {1} | {2} | age {3} | ability {4} | estimated value {5}", "SSSIIL"),
            R("transfer.injured", "Injured"),
            R("transfer.contract", "Contract: {0} per period, {1} seasons", "LI"), R("transfer.nocontract", "No contract"),
            R("transfer.offer", "Make offer"), R("transfer.fee", "Fee"), R("transfer.wage", "Wage per period"),
            R("transfer.length", "Contract seasons"), R("transfer.buyer", "Selling to"),
            R("transfer.outcome.Accepted", "Offer accepted. The transfer is complete."),
            R("transfer.outcome.Rejected", "Offer rejected: too far from their valuation."),
            R("transfer.outcome.CounterOffered", "Close: the club is open to a better offer."),
            R("transfer.outcome.InsufficientBudget", "Not enough budget: {0} remaining.", "L"),
            R("transfer.outcome.SquadFull.buy", "Your squad is full ({0}). Sell a player first.", "I"),
            R("transfer.outcome.SquadFull.sell", "{0} has no room in its squad ({1}).", "SI"),
            // SquadDepleted is #31's complete-starting-eleven predicate (SquadRating.CanFieldStartingEleven via
            // SeasonTransferRoster.CanRelease), not a head count (M8).
            R("transfer.outcome.SquadDepleted.buy", "That club cannot release him: it would be left without a complete starting eleven."),
            R("transfer.outcome.SquadDepleted.sell", "You cannot sell him: your squad would be left without a complete starting eleven."),
            // Client-side offer refusals (TransferOfferIssue): the offer never reaches #31 (M2).
            R("transfer.issue.TransfersUnavailable", "Transfers are not available in this career."),
            R("transfer.issue.WindowClosed", "The transfer window is closed."),
            R("transfer.issue.UnknownPlayer", "That player is no longer listed."),
            R("transfer.issue.WrongDirection", "This offer does not match the club that holds the player."),
            R("transfer.issue.WrongCounterparty", "Choose a different club for this offer."),
            R("transfer.issue.FeeNegative", "The fee cannot be negative."),
            R("transfer.issue.WageOutOfRange", "The wage must be between 0 and {0} per period.", "L"),
            R("transfer.issue.LengthTooShort", "The contract must last at least one season."),
            R("finance.balance", "Balance: {0}", "L"), R("finance.balance.debt", "Balance: overdrawn by {0}", "L"),
            R("finance.transfer", "Transfer budget: {0} (committed {1}, remaining {2})", "LLL"),
            R("finance.wage", "Wage budget: {0}", "L"),
            R("finance.contracts", "Contracted wages: {0} per period across {1} contracts", "LI"),
            R("finance.contracts.saturated", "Contracted wages: more than {0} per period across {1} contracts", "LI"),
            R("finance.wagebill", "Wage bill: not tracked yet"), R("finance.wagebill.tracked", "Wage bill: {0} per period", "L"),
            R("finance.settlement", "Budgets are set again at the end of each season.")
        };
        /// <summary>Creates an admitted lifetime-fixed career formatter, optionally with authored pseudo-locale rows.</summary>
        public CareerScreenText(TemplateCatalogue.StaticRow[] selectedRows = null, LocaleId? locale = null)
        {
            var rows = new TemplateCatalogue.StaticRow[Roles.Length];
            for (int i = 0; i < rows.Length; i++) rows[i] = new TemplateCatalogue.StaticRow(Roles[i].Key, Roles[i].BasePattern);
            Text = new S0TextFormatter(Roles, "ui.career.", new TemplateCatalogue(LocaleId.BaseLocale, rows), selectedRows, locale);
            TableHeaders = Array.AsReadOnly(new[]
            {
                Label("table.position"), Label("table.club"), Label("table.played"), Label("table.won"),
                Label("table.drawn"), Label("table.lost"), Label("table.goals_for"), Label("table.goals_against"),
                Label("table.goal_difference"), Label("table.points")
            });
        }
        /// <summary>The admitted typed formatter, sharing the S0 formatting rules but no S0 content.</summary>
        public S0TextFormatter Text { get; }
        /// <summary>Localized column headers in the order used by <see cref="WriteTableRow"/>.</summary>
        public IReadOnlyList<string> TableHeaders { get; }
        /// <summary>Static localized career label.</summary>
        public string Label(string role) => Text.Label(role);
        /// <summary>Current primary action label; no interactive career edge is promised.</summary>
        public string Progress(CareerProgressAction action) => Label(action == CareerProgressAction.AdvanceDay ? "day" :
            action == CareerProgressAction.PlayMatchday ? "matchday" : action == CareerProgressAction.StartNextSeason ? "season" : "none");
        /// <summary>Formats the automatic lineup and tells the player when current absences require a fallback.</summary>
        public string SquadLineup(in CareerSquadViewModel squad)
        {
            if (!squad.HasSquad) return Label("squad.missing");
            if (!squad.HasRemainingFixture) return Label("squad.no_fixture");
            if (!squad.HasStartingEleven) return Label("squad.no_lineup");

            var lines = new StringBuilder(Label("squad.preview"));
            bool hasBackfill = false;
            for (int i = 0; i < squad.Players.Count && squad.Players[i].StartingSlot > 0; i++)
            {
                CareerSquadViewModel.Player player = squad.Players[i];
                lines.AppendLine().Append(SquadPlayer(in player, "squad.lineup." + i));
                hasBackfill |= player.HasAbsence;
            }

            if (hasBackfill) lines.AppendLine().Append(Label("squad.backfill"));
            return lines.ToString();
        }

        /// <summary>Formats the rest of the roster, or the whole roster when no XI is previewed.</summary>
        public string SquadRoster(in CareerSquadViewModel squad)
        {
            if (!squad.HasSquad) return string.Empty;

            var lines = new StringBuilder();
            for (int i = 0; i < squad.Players.Count; i++)
            {
                CareerSquadViewModel.Player player = squad.Players[i];
                if (player.StartingSlot != 0) continue;
                if (lines.Length > 0) lines.AppendLine();
                lines.Append(SquadPlayer(in player, "squad.roster." + i));
            }

            return lines.Length > 0 ? lines.ToString() : Label("squad.no_others");
        }

        /// <summary>Formats active injuries with their severity and remaining recovery days.</summary>
        public string SquadInjuries(in CareerSquadViewModel squad)
        {
            if (!squad.HasSquad) return Label("squad.missing");
            if (!squad.HasMedical) return Label("availability.medical_missing");
            return Absences(in squad, true);
        }

        /// <summary>Formats current league bans with the number of matches remaining.</summary>
        public string SquadSuspensions(in CareerSquadViewModel squad)
        {
            if (!squad.HasSquad) return string.Empty;
            if (!squad.HasDiscipline) return Label("availability.discipline_missing");
            return Absences(in squad, false);
        }

        private string Absences(in CareerSquadViewModel squad, bool medical)
        {
            var lines = new StringBuilder();
            for (int i = 0; i < squad.Players.Count; i++)
            {
                CareerSquadViewModel.Player player = squad.Players[i];
                if (medical ? player.Injury == InjurySeverity.None : player.BanMatches == 0) continue;

                string cell = (medical ? "availability.injuries." : "availability.suspensions.") + i;
                string status = medical ? InjuryStatus(in player, cell) : BanStatus(in player, cell);
                if (lines.Length > 0) lines.AppendLine();
                lines.Append(Text.Format(cell + ".row", "squad.player.status", PlayerNameAndPosition(in player, cell), status));
            }
            return lines.Length > 0 ? lines.ToString() :
                Label(medical ? "availability.no_injuries" : "availability.no_suspensions");
        }

        private string SquadPlayer(in CareerSquadViewModel.Player player, string cell)
        {
            string label = PlayerNameAndPosition(in player, cell);
            if (player.Injury != InjurySeverity.None)
                label = Text.Format(cell + ".injured", "squad.player.status", label, InjuryStatus(in player, cell));
            if (player.BanMatches > 0)
                label = Text.Format(cell + ".banned", "squad.player.status", label, BanStatus(in player, cell));
            return label;
        }

        private string PlayerNameAndPosition(in CareerSquadViewModel.Player player, string cell) =>
            Text.Format(cell + ".name", "squad.player", player.Name, Label("position." + player.Position));

        private string InjuryStatus(in CareerSquadViewModel.Player player, string cell) =>
            Text.Format(cell + ".injury", player.RecoveryDays == 1 ? "injury.days.one" : "injury.days.other",
                Label("injury." + player.Injury), player.RecoveryDays);

        private string BanStatus(in CareerSquadViewModel.Player player, string cell) =>
            Text.Format(cell + ".ban", player.BanMatches == 1 ? "ban.one" : "ban.other", player.BanMatches);

        /// <summary>Visible save state; incompatible/damaged slots remain listed.</summary>
        public string Slot(in CareerSlotSummary row)
        {
            string cell = "slot." + (int)row.Slot;
            string name = row.Slot == CareerSaveSlot.Autosave ? Label("slot.auto") : Text.Format(cell + ".name", "slot.manual", (int)row.Slot);
            string state = Label(row.State == CareerSlotState.Empty ? "empty" : row.State == CareerSlotState.Ready ? "ready" :
                row.State == CareerSlotState.Incompatible ? "incompatible" : "damaged");
            string status = Text.Format(cell + ".state", "slot", name, state);
            if (row.State == CareerSlotState.Empty || row.State == CareerSlotState.Damaged)
                return status;
            return Text.Format(cell + ".row", "slot.facts", status, row.ManagedClubName,
                row.SeasonNumber + 1, checked((int)row.WorldDay), row.RoundsPlayed, row.RoundCount, row.LeaguePosition);
        }
        /// <summary>Ordered career context, change, attention and next fixture, sourced only from the supplied snapshot.</summary>
        public string Summary(in CareerHomeViewModel home)
        {
            if (!home.HasCareer) return "";
            var s = new StringBuilder(Text.Format("overview", "overview", home.ManagedClubName, home.SeasonNumber + 1,
                checked((int)home.WorldDay), home.LeaguePosition, home.RoundsPlayed, home.RoundCount));
            s.AppendLine().Append(Text.Format("changed", "changed", Label("change." + home.LastChange.Kind)));
            if (home.LastChange.HasManagedResult && home.LatestRoundResults.Count == 0)
            {
                MatchResult result = home.LastChange.ManagedResult;
                // MatchResult stores goals, not a second presentation score authority.
                s.AppendLine().Append(Text.Format("result", "result",
                    result.HomeClubId == home.ManagedClubId ? home.ManagedClubName : home.LastResultOpponentName,
                    result.HomeGoals, result.AwayGoals,
                    result.AwayClubId == home.ManagedClubId ? home.ManagedClubName : home.LastResultOpponentName));
            }
            s.AppendLine().Append(Text.Format("attention", "attention", home.InjuredPlayerCount, home.ObjectiveTargetPosition,
                Label(home.IsObjectiveOnTrack ? "ontrack" : "offtrack")));
            s.AppendLine().Append(home.HasNextFixture ? Text.Format("next", "next", home.NextOpponentName,
                Label(home.NextFixtureIsHome ? "home.venue" : "away.venue"), checked((int)home.NextFixtureDay), home.DaysUntilNextMatchday) : Label("complete"));
            return s.ToString();
        }

        /// <summary>Latest completed round heading and scorelines, or empty until scores are available.</summary>
        public string RoundResults(in CareerHomeViewModel home)
        {
            if (!home.HasCareer || home.LatestRoundResults.Count == 0)
            {
                return "";
            }

            var text = new StringBuilder(Text.Format("results", "results", home.RoundsPlayed));
            for (int i = 0; i < home.LatestRoundResults.Count; i++)
            {
                CareerFixtureResult fixture = home.LatestRoundResults[i];
                string cell = "results.score." + i;
                text.AppendLine().Append(Text.Format(cell, "results.score",
                    ClubName(cell + ".home", fixture.Result.HomeClubId, fixture.HomeClubName, home.ManagedClubId),
                    fixture.Result.HomeGoals, fixture.Result.AwayGoals,
                    ClubName(cell + ".away", fixture.Result.AwayClubId, fixture.AwayClubName, home.ManagedClubId)));
            }

            return text.ToString();
        }

        /// <summary>One page of the managed club's chronological schedule: a position heading, then each
        /// fixture's day, opponent, venue and status.</summary>
        public string FixtureList(in CareerHomeViewModel home, in CareerFixturePage page)
        {
            if (!home.HasCareer)
            {
                return "";
            }

            if (page.Count == 0)
            {
                return Label("schedule.empty");
            }

            var text = new StringBuilder(Text.Format("schedule.page", "schedule.page",
                page.First + 1, page.First + page.Count, page.Total));
            for (int i = page.First; i < page.First + page.Count; i++)
            {
                CareerFixtureView fixture = home.Fixtures[i];
                string cell = "schedule.list." + (i - page.First);
                text.AppendLine().Append(FixtureLine(cell, ScheduleDay(cell, fixture.WorldDay, home.WorldDay),
                    in fixture, home.WorldDay));
            }

            return text.ToString();
        }

        /// <summary>One calendar week with all club fixtures and dates without a club fixture.</summary>
        public string Calendar(in CareerHomeViewModel home, in CareerCalendarWeek week)
        {
            if (!home.HasCareer)
            {
                return "";
            }

            var text = new StringBuilder(Text.Format("schedule.week", "schedule.week", (long)week.FirstDay, (long)week.LastDay));
            int fixtureIndex = 0;
            while (fixtureIndex < home.Fixtures.Count && home.Fixtures[fixtureIndex].WorldDay < week.FirstDay)
            {
                fixtureIndex++;
            }

            for (uint day = week.FirstDay; ; day++)
            {
                string cell = "schedule.calendar." + (day - week.FirstDay);
                string label = ScheduleDay(cell, day, home.WorldDay);
                int firstFixture = fixtureIndex;
                while (fixtureIndex < home.Fixtures.Count && home.Fixtures[fixtureIndex].WorldDay == day)
                {
                    CareerFixtureView fixture = home.Fixtures[fixtureIndex++];
                    text.AppendLine().Append(FixtureLine(cell + "." + (fixtureIndex - firstFixture), label, in fixture, home.WorldDay));
                }

                if (firstFixture == fixtureIndex)
                {
                    text.AppendLine().Append(Text.Format(cell, "schedule.free", label));
                }

                if (day == week.LastDay)
                {
                    break;
                }
            }

            return text.ToString();
        }

        private string ScheduleDay(string cell, uint day, uint currentDay) =>
            Text.Format(cell + ".day", day == currentDay ? "schedule.today" : "schedule.day", (long)day);

        private string FixtureLine(string cell, string day, in CareerFixtureView fixture, uint currentDay)
        {
            string venue = Label(fixture.IsHome ? "home.venue" : "away.venue");
            string status = Label(fixture.IsPlayed ? "schedule.played" :
                fixture.WorldDay == currentDay ? "schedule.matchday" : "schedule.upcoming");
            return Text.Format(cell, "schedule.fixture", day, fixture.OpponentName, venue, status);
        }
        /// <summary>Window line for the Transfers header (§5-P8).</summary>
        public string Window(in TransferMarketViewModel market) => market.IsWindowOpen
            ? Text.Format("transfer.window", "transfer.window.open", (long)market.WindowCloseDay)
            : Label("transfer.window.closed");

        /// <summary>Budget and squad lines for the Transfers header.</summary>
        public string Budget(in TransferMarketViewModel market) =>
            Text.Format("transfer.budget", "transfer.budget", Math.Max(0L, market.RemainingBudget), market.TransferCeiling)
            + Environment.NewLine
            + Text.Format("transfer.squad", "transfer.squad", market.ManagedSquadCount, market.SquadCapacity);

        /// <summary>One player row; <paramref name="cell"/> keeps each list row's formatter cache separate.</summary>
        public string Player(int cell, in TransferPlayerRow row)
        {
            string line = Text.Format("transfer.row." + cell, "transfer.row", row.Name, row.ClubName,
                Label("position." + row.Position), row.Age, row.CurrentAbility, row.EstimatedValue);
            if (!row.IsAvailable)
            {
                line += " | " + Label("transfer.injured");
            }

            if (row.IsManaged)
            {
                line += " | " + (row.HasContract
                    ? Text.Format("transfer.contract." + cell, "transfer.contract", row.ContractWagePerPeriod, row.ContractSeasons)
                    : Label("transfer.nocontract"));
            }

            return line;
        }

        /// <summary>
        /// The message for a typed #31 outcome of the submitted <paramref name="offer"/>. Its direction picks the
        /// squad-full and squad-depleted wording: #31's F5 roster check is against the destination, so a sale's
        /// SquadFull is the buying club's (named from <paramref name="market"/>'s club rows), never the manager's.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Unknown outcome.</exception>
        /// <exception cref="ArgumentException">A sale's SquadFull names a buyer the market does not list.</exception>
        public string Outcome(TransferSubmissionOutcome outcome, in Offer offer, in TransferMarketViewModel market)
        {
            switch (outcome)
            {
                case TransferSubmissionOutcome.InsufficientBudget:
                    return Text.Format("transfer.outcome", "transfer.outcome.InsufficientBudget", Math.Max(0L, market.RemainingBudget));
                case TransferSubmissionOutcome.SquadFull:
                    return offer.IsBuy
                        ? Text.Format("transfer.outcome", "transfer.outcome.SquadFull.buy", market.SquadCapacity)
                        : Text.Format("transfer.outcome", "transfer.outcome.SquadFull.sell", ClubName(in market, offer.CounterpartyClubId), market.SquadCapacity);
                case TransferSubmissionOutcome.SquadDepleted:
                    return Label(offer.IsBuy ? "transfer.outcome.SquadDepleted.buy" : "transfer.outcome.SquadDepleted.sell");
                case TransferSubmissionOutcome.Accepted:
                case TransferSubmissionOutcome.Rejected:
                case TransferSubmissionOutcome.CounterOffered:
                    return Label("transfer.outcome." + outcome);
                default:
                    throw new ArgumentOutOfRangeException(nameof(outcome), outcome, "Unknown transfer outcome.");
            }
        }

        /// <summary>
        /// The single result line for a published <see cref="TransferResult"/> (M3): #31's outcome worded by the
        /// result's own offer, or the localized client refusal. Empty for a result without a value.
        /// </summary>
        /// <exception cref="ArgumentException">A sale's SquadFull names a buyer the market does not list.</exception>
        public string Result(in TransferResult result, in TransferMarketViewModel market)
        {
            if (!result.HasValue) return "";
            return result.HasOutcome ? Outcome(result.Outcome, in result.Offer, in market) : Issue(result.Issue);
        }

        /// <summary>The localized sentence for a client-side offer refusal (M2); the page shows it beside the disabled action.</summary>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="issue"/> is <see cref="TransferOfferIssue.None"/> or unknown.</exception>
        public string Issue(TransferOfferIssue issue)
        {
            switch (issue)
            {
                case TransferOfferIssue.WageOutOfRange:
                    return Text.Format("transfer.issue", "transfer.issue.WageOutOfRange", ClientAppConstants.MAX_OFFER_WAGE_PER_PERIOD);
                case TransferOfferIssue.TransfersUnavailable:
                case TransferOfferIssue.WindowClosed:
                case TransferOfferIssue.UnknownPlayer:
                case TransferOfferIssue.WrongDirection:
                case TransferOfferIssue.WrongCounterparty:
                case TransferOfferIssue.FeeNegative:
                case TransferOfferIssue.LengthTooShort:
                    return Label("transfer.issue." + issue);
                default:
                    throw new ArgumentOutOfRangeException(nameof(issue), issue, "Not a refusal reason.");
            }
        }

        /// <summary>The read-only Club Finances lines (§5-P8), in the Gate C order.</summary>
        public string Finances(in ClubFinancesViewModel finances)
        {
            if (!finances.HasCareer) return "";
            // long.MinValue has no positive counterpart; it clamps to long.MaxValue rather than overflowing.
            var s = new StringBuilder(finances.Balance < 0
                ? Text.Format("finance.balance", "finance.balance.debt", finances.Balance == long.MinValue ? long.MaxValue : -finances.Balance)
                : Text.Format("finance.balance", "finance.balance", finances.Balance));
            s.AppendLine().Append(Text.Format("finance.transfer", "finance.transfer", finances.TransferBudget,
                finances.CommittedTransferSpend, Math.Max(0L, finances.RemainingTransferBudget)));
            s.AppendLine().Append(Text.Format("finance.wage", "finance.wage", finances.WageBudget));
            s.AppendLine().Append(Text.Format("finance.contracts",
                finances.IsContractedWagesSaturated ? "finance.contracts.saturated" : "finance.contracts",
                finances.ContractedWages, finances.ContractCount));
            // #40 KD-5: no wage-bill producer yet, so the source leaves IsWageBillTracked false and the figure is never shown.
            s.AppendLine().Append(finances.IsWageBillTracked
                ? Text.Format("finance.wagebill", "finance.wagebill.tracked", finances.WageBillAggregate)
                : Label("finance.wagebill"));
            s.AppendLine().Append(Label("finance.settlement"));
            return s.ToString();
        }

        private static string ClubName(in TransferMarketViewModel market, int clubId)
        {
            if (market.Clubs != null)
            {
                foreach (TransferClubRow club in market.Clubs)
                {
                    if (club.ClubId == clubId) return club.Name;
                }
            }

            throw new ArgumentException("Club " + clubId + " is not in the market's club rows.", nameof(clubId));
        }

        /// <summary>The standings page heading, for example "Positions 9 to 16 of 20"; empty without a career
        /// or with an empty table.</summary>
        public string StandingsHeading(in CareerHomeViewModel home, in CareerStandingsPage page)
        {
            if (!home.HasCareer || page.Count == 0)
            {
                return "";
            }

            return Text.Format("table.page", "table.page", page.First + 1, page.First + page.Count, page.Total);
        }

        /// <summary>Writes one standings row to a buffer sized for <see cref="TableHeaders"/>.</summary>
        public void WriteTableRow(in CareerHomeViewModel home, int index, string[] cells)
        {
            LeagueTableRow row = home.Table[index];
            cells[0] = TableNumber(index + 1);
            cells[1] = ClubName("table.club." + index, row.ClubId, home.TableClubNames[index], home.ManagedClubId);
            cells[2] = TableNumber(row.Played);
            cells[3] = TableNumber(row.Won);
            cells[4] = TableNumber(row.Drawn);
            cells[5] = TableNumber(row.Lost);
            cells[6] = TableNumber(row.GoalsFor);
            cells[7] = TableNumber(row.GoalsAgainst);
            cells[8] = TableNumber(row.GoalDifference);
            cells[9] = TableNumber(row.Points);
        }

        private static string TableNumber(int value) => value.ToString(CultureInfo.InvariantCulture);

        private string ClubName(string cell, int clubId, string name, int managedClubId) =>
            clubId == managedClubId ? Text.Format(cell, "club.managed", name) : name;
    }
}
#region VersionHistory
// | Version | Date | Author | Notes |
// | 1.0 | 2026-11-03 | — | Isolated career role register, slot states and Home formatting. |
// | 1.1 | 2026-11-04 | — | Localized slot composition, neutral selection/change copy, D-10 disclosure and distinct row cache keys. |
// | 1.2 | 2026-11-05 | — | §5-P8: transfer/finance roles, window/budget/row/outcome/finance formatting; outcomes keyed by #31's typed result. |
// | 1.3 | 2026-11-05 | — | H1: money roles use the L (long) type, no int cast; long.MinValue debt clamps to long.MaxValue; saturated-wage line. H2: SquadFull split into .buy/.sell (buyer named); Outcome takes the submitted Offer. |
// | 1.4 | 2026-11-05 | — | M2: transfer.issue.* roles + Issue(). M3: Result(in TransferResult, in market). M8: SquadDepleted copy names the complete starting eleven. L5: wage-bill line gated on IsWageBillTracked (finance.wagebill.tracked role). |
// | 1.5 | 2026-11-05 | — | T2: visible projection errors and consistent failed-entry rollback. |
// | 1.6 | 2026-11-05 | — | T6: clamp displayed headroom and format full uint window close day. |
// | 1.7 | 2026-11-19 | — | Localize schedule rows, fixture status and calendar week navigation. |
// | 1.8 | 2026-11-19 | — | Page the fixture list with a position heading (keyboard reach at 200% text scale). |
// | 1.9 | 2026-11-19 | — | Localize completed-round scores and format standings columns. |
// | 1.10 | 2026-11-20 | — | Page the standings: position heading and Higher / Your / Lower position labels (keyboard reach at 200% text scale). |
// | 1.11 | 2026-12-21 | — | Format the squad, lineup preview, injury recovery and league bans. |
#endregion
