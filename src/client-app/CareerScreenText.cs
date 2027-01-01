// File:     src/client-app/CareerScreenText.cs
// Created:  2026-11-03
// Modified: 2026-12-31 (PR #607 review: status of a suspended, healthy player)
// Modified (prior): 2026-12-31 (places in the tactic; table columns)
// Modified (prior): 2026-12-31 (squad table and player details; return dates)
// Modified (prior): 2026-12-31 (seasons named by their years; month calendar)
// Modified (prior): 2026-12-31 (past seasons, league places and headlines on Fixtures)
// Modified (prior): 2026-12-31 (save cards and delete confirmation)
// Modified (prior): 2026-12-30 (scores of played fixtures)
// Modified (prior): 2026-12-30 (dates instead of day numbers; Career Home wording from the mockup)
// Modified (prior): 2026-12-29 (New Career sections, with placeholders for club data that is not built)
// Modified (prior): 2026-12-29 (Options, Credits, Exit game and the club details)
// Modified (prior): 2026-12-29 (availability read from the squad snapshot only)
// Modified (prior): 2026-12-28 (name the save Continue loads; no all-clear without squad data)
// Modified (prior): 2026-12-27 (per-panel text for the mockup layout; full-table heading)
// Modified (prior): 2026-12-21
// Modified (prior): 2026-11-20
// Modified (prior): 2026-11-19 (Localize completed-round scores and format standings columns.)
// Author:   —
// Spec:     Interactive Unity client §5-P7, UX detailed plan §7.5, Localization #49 KD-5
// Purpose:  Separate career copy and host-free presentation formatting over the shared typed formatter.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

using TacticalDirector.Localization;
using TacticalDirector.MatchEngine;
using TacticalDirector.PositioningAI;
using TacticalDirector.SeasonSave;
using TacticalDirector.TrainingSystem;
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
            R("selected", "Selected"),
            R("selection.ready", "Club selected. Ready to start."),
            R("choose.title", "Choose your club"), R("choose.count", "{0} clubs", "I"),
            R("choose.none", "Choose a club to see what the board expects."),
            R("club.target", "Board target"), R("club.strength", "Squad strength"),
            R("club.average_age", "Average age"), R("club.age", "{0}.{1}", "II"),
            R("club.eleven", "Starting eleven"), R("club.eleven.order", "Strongest player first"),
            R("club.column.age", "Age"), R("club.player.age", "{0}", "I"), R("club.player", "{0} {1}", "SS"),
            // Sections of the club panel whose data is not built yet: docs/tracking/club-profile-design.md.
            R("club.pending", "Not available yet"), R("club.blank", "-"),
            R("club.origin", "Division and founding date: not available yet"), R("club.media", "Media prediction"),
            R("club.uniforms", "Uniforms"), R("club.uniform.alternate", "Alternate"), R("club.rivals", "Rivals"),
            R("club.rivals.main", "Main rival"),
            R("club.last", "Last season"), R("club.last.finish", "Finish"), R("club.last.record", "Won, drawn, lost"),
            R("club.last.goals", "Goals for and against"),
            R("club.trophies", "Trophies"), R("club.trophies.league", "League titles"),
            R("club.facilities", "Stadium and facilities"), R("club.stadium", "Stadium"), R("club.stadium.seats", "Seats"),
            R("club.facility.training", "Training ground"), R("club.facility.youth", "Youth facilities"),
            R("club.facility.medical", "Medical centre"),
            R("club.finances", "Finances"), R("club.finance.status", "Financial status"), R("club.finance.balance", "Balance"),
            R("club.finance.transfer", "Transfer budget"), R("club.finance.wage", "Wage budget"),
            R("club.amount", "{0}", "L"), R("club.amount.debt", "Overdrawn by {0}", "L"),
            R("outlook.strongest", "One of the strongest squads in the league."),
            R("outlook.top_half", "A squad good enough for the top half."),
            R("outlook.stretch", "A top-half finish would be an achievement."),
            R("outlook.weakest", "One of the weakest squads in the league."),
            R("club.rank", "{0} of {1}", "II"), R("position.target", "Position {0} or better", "I"),
            R("warning", "Saves may become incompatible until the release-readiness checkpoint. Keep a manual save before leaving."),
            R("day", "Advance one day"), R("matchday", "Play matchday {0}", "I"), R("season", "Start next season"),
            R("none", "No progress action available"), R("table", "League table"), R("save", "Save to manual slot {0}", "I"),
            R("slot.auto", "Autosave"), R("slot.manual", "Manual slot {0}", "I"),
            R("empty", "Empty"), R("damaged", "Damaged or unreadable - cannot load"),
            R("incompatible", "Incompatible with this build - cannot load"),
            R("slot.brief", "{0} | Round {1}/{2} | Position {3}", "SIII"),
            R("overview", "{0} | {1} | Position {2} | Rounds {3}/{4}", "SSIII"),
            R("date", "{1}/{2}/{0}", "III"),
            R("season.year", "{0}", "I"), R("season.years", "{0}/{1}", "IS"), R("season.when", "Season {0}, {1}", "SS"),
            R("menu", "Menu"), R("nav.home", "Home"), R("menu.title", "Career menu"),
            R("hint", "Tab moves between controls. Enter selects. Arrow keys scroll or move within a list."),
            R("brand.title", "SYSTEM XI"), R("brand.badge", "XI"), R("brand.subtitle", "Football management simulation"),
            R("note.new", "Choose a club"), R("note.none", "No career save"),
            R("note.load", "Browse saves"), R("note.demo", "One match"),
            R("load.action", "Load"), R("load.saved", "{0} | Saved {1}, {2}", "SSS"),
            R("time.am", "{0}:{1} AM", "IS"), R("time.pm", "{0}:{1} PM", "IS"),
            R("load.facts", "{0} | {1} of {2} played | {3}", "SIIS"),
            R("load.facts.start", "{0} | {1} of {2} played", "SII"),
            R("load.blocked", "Cannot be loaded"),
            R("load.incompatible", "It was saved by a different version of the game."),
            R("load.damaged", "The save file is damaged or cannot be read."),
            R("delete", "Delete"), R("delete.title", "Delete this save?"), R("delete.save", "{0} | {1}", "SS"),
            R("delete.note", "The save is removed permanently. You cannot undo this."),
            R("options", "Options"), R("options.done", "Done"),
            R("options.screen", "Full screen: {0}", "S"), R("options.on", "On"), R("options.off", "Off"),
            R("options.text", "Text size: {0}%", "I"), R("options.percent", "{0}%", "I"),
            R("options.reload", "A new text size reloads the Main Menu when you choose Done."),
            R("credits", "Credits"), R("credits.engine", "Made with Unity."), R("close", "Close"),
            R("exit", "Exit game"), R("exit.title", "Exit game?"), R("exit.note", "The game will close."), R("cancel", "Cancel"),
            R("season.played", "{0} | {1} of {2} played", "SII"),
            R("place.st", "{0}st", "I"), R("place.nd", "{0}nd", "I"), R("place.rd", "{0}rd", "I"), R("place.th", "{0}th", "I"),
            R("attention", "Needs attention"), R("attention.target", "Board target: {0} or better", "S"),
            R("attention.before", "The season has not started"), R("attention.place", "You are {0}", "S"),
            R("attention.short.one", "You are {0}, 1 place short", "S"), R("attention.short", "You are {0}, {1} places short", "SI"),
            R("ontrack", "On track"), R("offtrack", "Behind"),
            R("attention.player", "{0} | {1}", "SS"), R("attention.more", "Other absent players: {0}", "I"),
            R("attention.injured", "Injured"), R("attention.suspended", "Suspended"),
            R("attention.ban.one", "misses the next league match"), R("attention.ban", "misses the next {0} league matches", "I"),
            R("attention.fit", "Everyone is available"),
            R("next", "Next match"), R("next.when", "{0} | Matchday {1}", "SI"), R("next.versus", "v"),
            R("next.home", "Home league match"), R("next.away", "Away league match"),
            R("link.fixtures", "All fixtures"), R("link.details", "Match details"),
            R("home.label", "Home"), R("away.label", "Away"),
            R("complete", "No remaining fixture this season."),
            R("soon", "Coming up"), R("soon.count", "Next {0}", "I"), R("soon.none", "No further matches this season."),
            R("last", "Last match"), R("last.scorers", "Goalscorers"), R("last.none", "The score appears here after your next match."),
            R("last.score", "{0} - {1}", "II"), R("outcome.won", "Won"), R("outcome.drawn", "Drew"), R("outcome.lost", "Lost"),
            R("changed", "Last action: {0}", "S"), R("change.None", "No recent action"),
            R("change.Started", "Career started"), R("change.Resumed", "Career resumed"),
            R("change.DayAdvanced", "Day advanced"), R("change.RoundPlayed", "Round resolved"), R("change.SeasonRolled", "New season started"),
            R("results", "Matchday {0} results", "I"), R("results.title", "Results"),
            R("results.none", "Results appear here after the next matchday."),
            R("table.position", "Pos"), R("table.club", "Club"), R("table.played", "P"),
            R("table.won", "W"), R("table.drawn", "D"), R("table.lost", "L"),
            R("table.goals_for", "GF"), R("table.goals_against", "GA"),
            R("table.goal_difference", "GD"), R("table.points", "Pts"), R("table.form", "Form"),
            R("table.position.name", "Position"), R("table.played.name", "Played"), R("table.won.name", "Won"),
            R("table.drawn.name", "Drawn"), R("table.lost.name", "Lost"), R("table.goals_for.name", "Goals for"),
            R("table.goals_against.name", "Goals against"), R("table.goal_difference.name", "Goal difference"), R("table.points.name", "Points"),
            R("table.zone.TopEuropeanCup", "Top European cup"), R("table.zone.OtherEuropeanCups", "Other European cups"),
            R("table.zone.RelegationPlayOff", "Relegation play-off"), R("table.zone.Relegation", "Relegation"),
            R("table.zone.place", "{0} ({1})", "SI"), R("table.zone.places", "{0} ({1}-{2})", "SII"),
            R("table.zone.pending", "European cups and relegation are not available yet."), R("table.form.order", "Form: latest match on the left."),
            R("squad", "Squad"),
            R("squad.missing", "Squad data is unavailable."),
            R("squad.preview", "Picked: the automatic {0}. It can change before kickoff.", "S"),
            R("squad.no_fixture", "Your club has no remaining fixture this season."),
            R("squad.no_lineup", "The squad cannot field a complete starting XI today."),
            R("squad.backfill", "The automatic selection includes an unavailable player so the club can field a full XI."),
            R("squad.none", "No players match these filters."), R("squad.filter", "{0} ({1})", "SI"),
            R("squad.all", "All"), R("squad.filter.Goalkeeper", "Goalkeepers"), R("squad.filter.Defender", "Defenders"),
            R("squad.filter.Midfielder", "Midfielders"), R("squad.filter.Forward", "Forwards"),
            R("squad.filter.Available", "Available"), R("squad.filter.Injured", "Injured"), R("squad.filter.Suspended", "Suspended"),
            R("squad.players", "Players"), R("squad.column.lineup", "Picked"), R("squad.column.name", "Name"), R("squad.column.position", "Position"), R("squad.column.short_position", "Pos."), R("squad.column.age", "Age"),
            R("squad.column.ability", "Ability"), R("squad.column.potential", "Potential"), R("squad.column.condition", "Condition"),
            R("squad.column.wage", "Wage"), R("squad.column.contract", "Contract"), R("squad.column.status", "Status"),
            R("squad.column.value", "Value"), R("squad.column.fatigue", "Fatigue"), R("squad.column.training", "Training"),
            R("squad.column.injuries", "Injuries"), R("squad.column.yellow_cards", "Yellows"), R("squad.column.weak_foot", "Weak foot"),
            R("squad.condition", "{0}%", "I"),
            R("squad.contract.one", "1 season"), R("squad.contract", "{0} seasons", "I"),
            R("squad.summary", "{0} players | Average age {1} | Injured: {2} | Suspended: {3} | Wages: {4} per period", "ISIIL"),
            R("squad.available", "Available"), R("squad.both", "{0}; {1}", "SS"),
            R("squad.injured", "Injured, back about {0}", "S"), R("squad.banned.one", "Banned, 1 match"), R("squad.banned", "Banned, {0} matches", "I"),
            R("player.position", "Position"), R("player.name", "Name"), R("player.age", "Age"), R("player.ability", "Current ability"), R("player.potential", "Potential ability"),
            R("player.lineup", "Place in tactic"), R("player.lineup.value", "{0} ({1})", "SS"), R("player.lineup.none", "Not picked"),
            R("player.value", "Estimated value"), R("player.fatigue", "Training fatigue"), R("player.training", "Training focus"),
            R("player.injuries", "Career injuries"), R("player.yellow_cards", "League yellow cards"), R("player.weak_foot", "Weaker foot (1-5)"),
            R("training.Balanced", "Balanced"), R("training.Rest", "Rest"), R("training.Fitness", "Fitness"),
            R("training.Technical", "Technical"), R("training.Physical", "Physical"), R("training.Tactical", "Tactical"),
            R("formation.F442", "4-4-2"), R("formation.F433", "4-3-3"), R("formation.F4231", "4-2-3-1"),
            R("tactic.left", "L{0}", "S"), R("tactic.right", "R{0}", "S"),
            R("tactic.role.GK", "GK"), R("tactic.role.LB", "LB"), R("tactic.role.CB", "CB"), R("tactic.role.RB", "RB"), R("tactic.role.LM", "LM"),
            R("tactic.role.CM", "CM"), R("tactic.role.RM", "RM"), R("tactic.role.DM", "DM"), R("tactic.role.LW", "LW"), R("tactic.role.CF", "CF"),
            R("tactic.role.RW", "RW"), R("tactic.role.AM", "AM"), R("tactic.role.ST", "ST"),
            R("player.stars", "{0}.{1} of 5", "II"), R("player.condition", "Condition"), R("player.contract", "Contract"),
            R("player.contract.left.one", "1 season left"), R("player.contract.left", "{0} seasons left", "I"),
            R("player.wage", "Wage per period"), R("player.status", "Status"),
            R("player.pending", "Shirt number, nationality, preferred foot, height, personality, morale, form, match sharpness, appearances, goals, assists and average rating."),
            R("columns", "Columns"), R("columns.title", "Columns: {0}", "S"),
            R("columns.hint", "You can also drag a heading to move it, drag its right edge to resize it, or right-click it."),
            R("columns.shown", "Shown, from left to right"), R("columns.add", "Add a column"), R("columns.all", "Every column is shown."),
            R("columns.move_left", "Move left"), R("columns.move_right", "Move right"), R("columns.narrower", "Narrower"),
            R("columns.wider", "Wider"), R("columns.automatic", "Automatic width"), R("columns.remove", "Remove"),
            R("columns.reset", "Reset this table"), R("columns.done", "Done"), R("columns.pending", "Not available yet: {0}", "S"),
            R("columns.player", "Player"), R("columns.contract", "Contract and value"), R("columns.fitness", "Fitness and availability"),
            R("columns.table", "League table"), R("columns.match", "Match"),
            R("position.short.Goalkeeper", "GK"), R("position.short.Defender", "DF"), R("position.short.Midfielder", "MF"), R("position.short.Forward", "FW"),
            R("attributes.technical", "Technical"), R("attributes.mental", "Mental"), R("attributes.physical", "Physical"), R("attributes.goalkeeping", "Goalkeeping"),
            R("attribute.passing", "Passing"), R("attribute.technique", "Technique"), R("attribute.first_touch", "First touch"),
            R("attribute.dribbling", "Dribbling"), R("attribute.crossing", "Crossing"), R("attribute.finishing", "Finishing"),
            R("attribute.long_shots", "Long shots"), R("attribute.heading", "Heading"), R("attribute.tackling", "Tackling"), R("attribute.marking", "Marking"),
            R("attribute.decisions", "Decisions"), R("attribute.vision", "Vision"), R("attribute.composure", "Composure"),
            R("attribute.anticipation", "Anticipation"), R("attribute.positioning", "Positioning"), R("attribute.concentration", "Concentration"),
            R("attribute.teamwork", "Teamwork"), R("attribute.work_rate", "Work rate"), R("attribute.aggression", "Aggression"),
            R("attribute.pace", "Pace"), R("attribute.acceleration", "Acceleration"), R("attribute.agility", "Agility"),
            R("attribute.balance", "Balance"), R("attribute.strength", "Strength"), R("attribute.stamina", "Stamina"),
            R("attribute.passing.short", "Pas"), R("attribute.technique.short", "Tec"), R("attribute.first_touch.short", "Fir"), R("attribute.dribbling.short", "Dri"),
            R("attribute.crossing.short", "Cro"), R("attribute.finishing.short", "Fin"), R("attribute.long_shots.short", "Lon"), R("attribute.heading.short", "Hea"),
            R("attribute.tackling.short", "Tck"), R("attribute.marking.short", "Mar"), R("attribute.decisions.short", "Dec"), R("attribute.vision.short", "Vis"),
            R("attribute.composure.short", "Cmp"), R("attribute.anticipation.short", "Ant"), R("attribute.positioning.short", "Pos"), R("attribute.concentration.short", "Cnt"),
            R("attribute.teamwork.short", "Tea"), R("attribute.work_rate.short", "Wor"), R("attribute.aggression.short", "Agg"), R("attribute.pace.short", "Pac"),
            R("attribute.acceleration.short", "Acc"), R("attribute.agility.short", "Agi"), R("attribute.balance.short", "Bal"), R("attribute.strength.short", "Str"),
            R("attribute.stamina.short", "Sta"), R("attribute.reflexes.short", "Ref"), R("attribute.handling.short", "Han"), R("attribute.aerial.short", "Aer"),
            R("attribute.one_on_one.short", "1v1"), R("attribute.throwing.short", "Thr"), R("attribute.kicking.short", "Kic"),
            R("attribute.reflexes", "Reflexes"), R("attribute.handling", "Handling"), R("attribute.aerial", "Aerial ability"),
            R("attribute.one_on_one", "One on ones"), R("attribute.throwing", "Throwing"), R("attribute.kicking", "Kicking"),
            R("injury.Minor", "Minor injury"), R("injury.Moderate", "Moderate injury"),
            R("injury.Serious", "Serious injury"),
            R("injury.until", "{0}, back about {1}", "SS"),
            R("autosave.error", "Autosave failed: {0}", "S"),
            R("schedule.list", "Fixtures"), R("schedule.view", "List"), R("schedule.calendar", "Calendar"),
            R("schedule.today", "Today"), R("month.title", "{0} {1}", "SI"),
            R("month.1", "January"), R("month.2", "February"), R("month.3", "March"), R("month.4", "April"),
            R("month.5", "May"), R("month.6", "June"), R("month.7", "July"), R("month.8", "August"),
            R("month.9", "September"), R("month.10", "October"), R("month.11", "November"), R("month.12", "December"),
            R("weekday.0", "Sun"), R("weekday.1", "Mon"), R("weekday.2", "Tue"), R("weekday.3", "Wed"),
            R("weekday.4", "Thu"), R("weekday.5", "Fri"), R("weekday.6", "Sat"),
            R("fixtures.number", "{0}", "I"), R("fixtures.heading", "Matchday {0}", "I"), R("fixtures.next", "Next"),
            R("fixtures.matchday", "Matchday"), R("fixtures.date", "Date"), R("fixtures.venue", "Home / Away"),
            R("fixtures.opponent", "Opponent"), R("fixtures.score", "Score"), R("fixtures.count", "{0} of {1} played", "II"),
            R("fixtures.finished", "Season finished: {0}", "S"),
            R("fixtures.older", "<"), R("fixtures.newer", ">"), R("fixtures.all", "All"),
            R("fixtures.league", "League"), R("fixtures.cup", "National cup"), R("fixtures.europe", "European cups"),
            R("fixtures.none", "No matches for these filters."), R("fixtures.weekday", "Day"), R("fixtures.competition", "Competition"),
            R("fixtures.place", "Place"), R("fixtures.place.name", "Opponent's league place"),
            R("fixtures.scorers", "Goalscorers"), R("fixtures.performers", "Best performers"),
            R("fixtures.statistics", "Match statistics"), R("fixtures.media", "Media coverage"),
            R("performer.player", "Player"), R("performer.rating", "Rating"), R("performer.highlights", "Highlights"),
            R("media.national", "National press"), R("media.local", "Local press"), R("media.club", "Club news"),
            R("media.goalless", "No goals between {0} and {1}", "SS"), R("media.draw", "{0} and {1} draw {2}-{3}", "SSII"),
            R("media.win", "{0} beat {1} {2}-{3}", "SSII"), R("media.win.big", "Big win: {0} beat {1} {2}-{3}", "SSII"),
            R("media.loss", "{1} beat {0} {2}-{3}", "SSII"), R("media.loss.big", "Heavy defeat: {1} beat {0} {2}-{3}", "SSII"),
            R("media.table.top", "{0} go top of the table", "S"), R("media.table.stay_top", "{0} stay top of the table", "S"),
            R("media.table.first", "{0} start the season in {1} place", "SS"), R("media.table.up", "{0} climb to {1} place", "SS"),
            R("media.table.down", "{0} drop to {1} place", "SS"), R("media.table.same", "{0} stay in {1} place", "SS"),
            R("media.run.wins", "{0}: {1} wins in a row", "SI"), R("media.run.losses", "{0}: {1} defeats in a row", "SI"),
            R("media.run.first_win", "{0} win after {1} matches without a victory", "SI"),
            R("media.run.first_loss", "{0} lose after {1} matches without a defeat", "SI"),
            R("media.run.unbeaten", "{0}: {1} matches without a defeat", "SI"), R("media.run.winless", "{0}: {1} matches without a win", "SI"),
            R("media.won.home", "{0} win in front of their own fans", "S"), R("media.won.away", "{0} win away from home", "S"),
            R("media.lost.home", "{0} lose in front of their own fans", "S"), R("media.lost.away", "{0} lose away from home", "S"),
            R("media.drew.home", "{0} draw in front of their own fans", "S"), R("media.drew.away", "{0} draw away from home", "S"),
            R("compare", "Season so far"), R("compare.points", "Points"), R("compare.goals_for", "Goals scored per match"),
            R("compare.goals_against", "Goals conceded per match"), R("compare.rate", "{0}.{1}", "II"),
            R("schedule.played", "{0} - {1} {2}", "IIS"), R("schedule.matchday", "Today"), R("schedule.upcoming", "Upcoming"),
            // §5-P8 Transfers / Club Finances (ux-s2-transfers-finances.md §3–§4). Money slots are L (non-negative
            // long) end to end: #31 accepts any non-negative wage, so an amount above int.MaxValue is legal data and
            // must format, never throw (H1).
            R("transfers", "Transfers"), R("finances", "Club finances"), R("nav.finances", "Finances"),
            R("transfers.pending", "Buying and selling players is not available yet."),
            R("transfer.window.open", "Transfer window open until {0}.", "S"),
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
        }
        /// <summary>The admitted typed formatter, sharing the S0 formatting rules but no S0 content.</summary>
        public S0TextFormatter Text { get; }
        /// <summary>Static localized career label.</summary>
        public string Label(string role) => Text.Label(role);
        /// <summary>Current primary action label.</summary>
        public string Progress(in CareerHomeViewModel home) => home.NextAction == CareerProgressAction.PlayMatchday
            ? Text.Format("matchday", "matchday", home.RoundsPlayed + 1)
            : Label(home.NextAction == CareerProgressAction.AdvanceDay ? "day" :
                home.NextAction == CareerProgressAction.StartNextSeason ? "season" : "none");
        /// <summary>The note under the squad table: what its starting XI is, or why there is none.</summary>
        public string LineupNote(in CareerSquadViewModel squad)
        {
            if (!squad.HasSquad) return Label("squad.missing");
            if (!squad.HasRemainingFixture) return Label("squad.no_fixture");
            if (!squad.HasStartingEleven) return Label("squad.no_lineup");
            for (int i = 0; i < squad.Players.Count && squad.Players[i].StartingSlot > 0; i++)
            {
                if (squad.Players[i].HasAbsence)
                    return Preview() + Environment.NewLine + Label("squad.backfill");
            }

            return Preview();
        }

        private string Preview() => Text.Format("squad.preview", "squad.preview", Label("formation." + MatchEngineConstants.STAGE0_FORMATION));

        /// <summary>
        /// The player's place in the automatic lineup, such as LB. Two players in one role are told apart by their side,
        /// such as LCB and RCB. Empty for a player who is not picked.
        /// </summary>
        public string PickedPlace(in CareerSquadViewModel.Player player)
        {
            if (player.StartingSlot == 0) return "";
            FormationSlotRecord[] slots = PositioningAIConstants.GetFormationSlots(MatchEngineConstants.STAGE0_FORMATION);
            FormationSlotRecord own = slots[player.StartingSlot - 1];
            string role = Label("tactic.role." + own.Role);
            foreach (FormationSlotRecord other in slots)
            {
                // The left back's side has the lower share.
                if (other.Role == own.Role && other.LateralPct != own.LateralPct)
                    return Text.Format("tactic.place." + player.StartingSlot, own.LateralPct < other.LateralPct ? "tactic.left" : "tactic.right", role);
            }

            return role;
        }

        /// <summary><see cref="PickedPlace"/> with the formation, or in words when the player is not picked.</summary>
        public string PickedDetail(in CareerSquadViewModel.Player player) => player.StartingSlot == 0 ? Label("player.lineup.none") :
            Text.Format("player.lineup.value", "player.lineup.value", PickedPlace(in player), Label("formation." + MatchEngineConstants.STAGE0_FORMATION));

        /// <summary>
        /// The text of one squad table cell. The position and both abilities are empty, because the table draws a tag
        /// and stars for them.
        /// </summary>
        public string SquadCell(string cell, in CareerSquadViewModel squad, in CareerSquadViewModel.Player player, CareerSquadList.Column column)
        {
            cell += "." + column;
            switch (column)
            {
                case CareerSquadList.Column.Lineup: return PickedPlace(in player);
                case CareerSquadList.Column.Position:
                case CareerSquadList.Column.Ability:
                case CareerSquadList.Column.Potential: return "";
                case CareerSquadList.Column.Name: return player.Name;
                case CareerSquadList.Column.Age: return Text.Format(cell, "fixtures.number", player.Age);
                case CareerSquadList.Column.Condition: return Condition(cell, in player);
                case CareerSquadList.Column.Wage: return Wage(cell, in player);
                case CareerSquadList.Column.Contract: return ContractLength(cell, in player);
                case CareerSquadList.Column.Status: return PlayerStatus(in squad, in player);
                case CareerSquadList.Column.Value: return Amount(cell, player.Value);
                case CareerSquadList.Column.Fatigue: return Share(cell, player.Fatigue, TrainingSystemConstants.TrainingFatigueMax);
                case CareerSquadList.Column.TrainingFocus: return Label("training." + player.TrainingFocus);
                case CareerSquadList.Column.Injuries: return Text.Format(cell, "fixtures.number", player.InjuryCount);
                case CareerSquadList.Column.YellowCards: return Text.Format(cell, "fixtures.number", player.YellowCards);
                case CareerSquadList.Column.WeakFoot: return Text.Format(cell, "fixtures.number", player.Attributes.WeakFootRating);
                default:
                    return Text.Format(cell, "fixtures.number", player.Attributes.ToArray()[column - CareerSquadList.Column.FirstAttribute]);
            }
        }

        /// <summary>The table's status: nothing for an available player, or each reason with the expected return.</summary>
        public string PlayerStatus(in CareerSquadViewModel squad, in CareerSquadViewModel.Player player) =>
            !player.HasAbsence ? "" : Reasons("squad.player." + player.Id, in player, !player.IsInjured ? "" :
                Text.Format("squad.player." + player.Id + ".injury", "squad.injured", ReturnDate(in squad, in player)));

        /// <summary>As <see cref="PlayerStatus"/>, with the injury's severity, and in words when the player is available.</summary>
        public string StatusDetail(in CareerSquadViewModel squad, in CareerSquadViewModel.Player player) =>
            player.HasAbsence ? Reasons("player.status", in player, player.IsInjured ? InjuryText(in squad, in player) : "") : Label("squad.available");

        /// <summary>The injury with its severity and expected return. The player must be injured.</summary>
        public string InjuryText(in CareerSquadViewModel squad, in CareerSquadViewModel.Player player) =>
            Text.Format("availability.injury." + player.Id, "injury.until", Label("injury." + player.Injury), ReturnDate(in squad, in player));

        // The injury text is empty for a player who is only suspended: no severity has a label then.
        private string Reasons(string cell, in CareerSquadViewModel.Player player, string injury)
        {
            if (!player.IsSuspended) return injury;
            string ban = player.BanMatches == 1 ? Label("squad.banned.one") : Text.Format(cell + ".ban", "squad.banned", player.BanMatches);
            return player.IsInjured ? Text.Format(cell + ".both", "squad.both", injury, ban) : ban;
        }

        private string ReturnDate(in CareerSquadViewModel squad, in CareerSquadViewModel.Player player) =>
            Date("squad.return." + player.Id, squad.WorldDay + (uint)player.RecoveryDays);

        /// <summary>Localized playing position.</summary>
        public string Position(in CareerSquadViewModel.Player player) => Label("position." + player.Position);

        /// <summary>The position in two letters, for a table tag.</summary>
        public string ShortPosition(in CareerSquadViewModel.Player player) => Label("position.short." + player.Position);

        /// <summary>A filter button's label with the number of players it lists.</summary>
        public string SquadFilter(string role, int count) => Text.Format(role + ".count", "squad.filter", Label(role), count);

        /// <summary>The name of a filter's button.</summary>
        public static string FilterRole(CareerSquadList.Filter filter) => "squad.filter." + filter;

        /// <summary>One attribute's value.</summary>
        public string Attribute(in CareerSquadViewModel.Player player, int index) =>
            Text.Format("attribute.value." + index, "fixtures.number", player.Attributes.ToArray()[index]);

        /// <summary>Physical condition as a whole percentage, rounded down so that only full condition shows 100%.</summary>
        public string Condition(string cell, in CareerSquadViewModel.Player player) =>
            Share(cell, player.Condition, TrainingSystemConstants.ConditionMax);

        private string Share(string cell, int value, int full)
        {
            const int PERCENT = 100;
            return Text.Format(cell, "squad.condition", (int)((long)value * PERCENT / full));
        }

        /// <summary>The seasons left on a contract, or a dash without one.</summary>
        public string ContractLength(string cell, in CareerSquadViewModel.Player player, bool isDetail = false)
        {
            if (!player.Contract.HasValue) return Label(isDetail ? "transfer.nocontract" : "club.blank");
            string role = isDetail ? "player.contract.left" : "squad.contract";
            int seasons = player.Contract.Value.LengthSeasons;
            return seasons == 1 ? Label(role + ".one") : Text.Format(cell, role, seasons);
        }

        /// <summary>The contracted wage, or a dash without a contract.</summary>
        public string Wage(string cell, in CareerSquadViewModel.Player player) =>
            player.Contract.HasValue ? Text.Format(cell, "club.amount", player.Contract.Value.WagePerPeriod) : Label("club.blank");

        /// <summary>An ability in words, so that the stars are never the only cue.</summary>
        public string Stars(string cell, int ability)
        {
            const int HALF_IN_TENTHS = 5;
            int halves = CareerSquadViewModel.HalfStars(ability);
            return Text.Format(cell, "player.stars", halves / 2, halves % 2 * HALF_IN_TENTHS);
        }

        /// <summary>The line under the squad table: size, average age, absences and wages.</summary>
        public string SquadSummary(in CareerSquadViewModel squad) => !squad.HasSquad ? "" : Text.Format("squad.summary", "squad.summary",
            squad.Players.Count, Tenths("squad.age", squad.AverageAgeTenths), squad.InjuredCount, squad.SuspendedCount, squad.TotalWages);

        private string Tenths(string cell, int tenths) =>
            Text.Format(cell, "club.age", tenths / ClientAppConstants.AGE_TENTHS, tenths % ClientAppConstants.AGE_TENTHS);

        private string SlotName(CareerSaveSlot slot, string cell) =>
            slot == CareerSaveSlot.Autosave ? Label("slot.auto") : Text.Format(cell, "slot.manual", (int)slot);

        /// <summary>The save that Continue loads, "No career save", or nothing until the saves have been read.</summary>
        public string ContinueNote(in LoadCareerViewModel load) =>
            load.CanContinue ? SlotName(load.LatestSlot, "continue.name") : load.Slots == null ? "" : Label("note.none");

        /// <summary>
        /// The Main Menu's warning that no save can be loaded. A first start has nothing to warn about:
        /// <see cref="ContinueNote"/> already says that there is no save.
        /// </summary>
        public string SavesNote(in LoadCareerViewModel load)
        {
            if (load.Slots == null || load.CanContinue) return "";
            foreach (CareerSlotSummary slot in load.Slots)
            {
                if (slot.State != CareerSlotState.Empty) return Label("no_save");
            }

            return "";
        }

        /// <summary>
        /// Home's availability line: "Everyone is available" only when squad data proves it, a notice when that data is
        /// missing, or nothing when the injury and suspension counts say it. Both counts come from the squad snapshot,
        /// because Home keeps its last good snapshot when its own projection fails.
        /// </summary>
        public string AvailabilityNote(in CareerSquadViewModel squad) =>
            !squad.HasSquad ? Label("squad.missing") : squad.InjuredCount == 0 && squad.SuspendedCount == 0 ? Label("attention.fit") : "";

        /// <summary>The heading of a save's card: the club, or the slot when there is no career to name.</summary>
        public string SaveTitle(in CareerSlotSummary row) =>
            HasFacts(in row) ? row.ManagedClubName : SlotName(row.Slot, SaveCell(in row) + ".name");

        /// <summary>Which slot a save is in and when it was written, in the computer's own time.</summary>
        public string SaveSlotLine(in CareerSlotSummary row)
        {
            if (row.State == CareerSlotState.Empty) return Label("empty");
            if (!HasFacts(in row)) return "";
            string cell = SaveCell(in row);
            string slot = SlotName(row.Slot, cell + ".name");
            if (row.SavedAtUtc == default) return slot;
            DateTime at = row.SavedAtUtc.ToLocalTime();
            int hour = at.Hour % 12 == 0 ? 12 : at.Hour % 12;
            return Text.Format(cell + ".saved", "load.saved", slot,
                Text.Format(cell + ".saved.date", "date", at.Year, at.Month, at.Day),
                Text.Format(cell + ".saved.time", at.Hour < 12 ? "time.am" : "time.pm", hour,
                    at.Minute.ToString("00", CultureInfo.InvariantCulture)));
        }

        /// <summary>Where the career stands: season, date, matches played and, once one is played, the place in the table.</summary>
        public string SaveFacts(in CareerSlotSummary row)
        {
            if (!HasFacts(in row)) return "";
            string cell = SaveCell(in row);
            string when = SaveWhen(cell, in row);
            return row.RoundsPlayed == 0
                ? Text.Format(cell + ".facts", "load.facts.start", when, row.RoundsPlayed, row.RoundCount)
                : Text.Format(cell + ".facts", "load.facts", when, row.RoundsPlayed, row.RoundCount,
                    Place(cell + ".place", row.LeaguePosition));
        }

        /// <summary>Why a save cannot be loaded, or nothing when it can or when the slot is empty.</summary>
        public string SaveProblem(in CareerSlotSummary row) =>
            row.State == CareerSlotState.Incompatible ? Label("load.incompatible") :
            row.State == CareerSlotState.Damaged ? Label("load.damaged") : "";

        /// <summary>The save that a delete would remove, for the confirmation.</summary>
        public string SaveToDelete(in CareerSlotSummary row) => HasFacts(in row)
            ? Text.Format("delete.save", "delete.save", row.ManagedClubName, SaveSlotLine(in row))
            : SaveTitle(in row);

        private static bool HasFacts(in CareerSlotSummary row) =>
            row.State == CareerSlotState.Ready || row.State == CareerSlotState.Incompatible;

        private static string SaveCell(in CareerSlotSummary row) => "save." + (int)row.Slot;

        /// <summary>What saving to a manual slot would replace: its career facts, or its state in words.</summary>
        public string SlotContents(in CareerSlotSummary row)
        {
            if (row.State != CareerSlotState.Ready)
                return Label(row.State == CareerSlotState.Empty ? "empty" :
                    row.State == CareerSlotState.Incompatible ? "incompatible" : "damaged");
            string cell = "slot." + (int)row.Slot;
            return Text.Format(cell + ".brief", "slot.brief", SaveWhen(cell, in row),
                row.RoundsPlayed, row.RoundCount, row.LeaguePosition);
        }

        /// <summary>One line of career context for the status strip.</summary>
        public string Overview(in CareerHomeViewModel home) => !home.HasCareer ? "" :
            Text.Format("overview", "overview", home.ManagedClubName,
                SeasonWhen("overview", SeasonName("overview.season", in home), home.WorldDay), home.LeaguePosition, home.RoundsPlayed, home.RoundCount);

        /// <summary>The most recent career operation, for the status strip.</summary>
        public string LastAction(in CareerHomeViewModel home) => !home.HasCareer ? "" :
            Text.Format("changed", "changed", Label("change." + home.LastChange.Kind));

        /// <summary>The season and how much of it is played, for the top bar.</summary>
        public string SeasonPlayed(in CareerHomeViewModel home) =>
            Text.Format("season.played", "season.played", SeasonName("bar.season", in home), home.RoundsPlayed, home.RoundCount);

        /// <summary>
        /// A season's name from the years its rounds fall in: "2026/27", or "2028" when the first and the last round are
        /// in one calendar year.
        /// </summary>
        public string SeasonName(string cell, uint firstDay, uint lastDay)
        {
            const int CENTURY = 100;
            int first = CareerDate.FromWorldDay(firstDay).Year, last = CareerDate.FromWorldDay(lastDay).Year;
            return first == last
                ? Text.Format(cell, "season.year", first)
                : Text.Format(cell, "season.years", first, (last % CENTURY).ToString("00", CultureInfo.InvariantCulture));
        }

        /// <summary>The name of the season being played.</summary>
        public string SeasonName(string cell, in CareerHomeViewModel home) =>
            SeasonName(cell, home.Calendar.DayOfRound(0), home.Calendar.DayOfRound(home.Calendar.RoundCount - 1));

        private string SeasonWhen(string cell, string season, uint worldDay) =>
            Text.Format(cell + ".when", "season.when", season, Date(cell + ".date", worldDay));

        // A save written before the season's days were recorded shows only its date.
        private string SaveWhen(string cell, in CareerSlotSummary row) => row.HasSeasonDays
            ? SeasonWhen(cell, SeasonName(cell + ".season", row.SeasonFirstDay, row.SeasonLastDay), row.WorldDay)
            : Date(cell + ".date", row.WorldDay);

        /// <summary>The calendar date of a world day, as month/day/year.</summary>
        public string Date(string cell, uint worldDay)
        {
            CareerDate date = CareerDate.FromWorldDay(worldDay);
            return Text.Format(cell, "date", date.Year, date.Month, date.DayOfMonth);
        }

        /// <summary>A fixture's date and one-based matchday number.</summary>
        public string When(string cell, uint worldDay, int roundIndex) =>
            Text.Format(cell, "next.when", Date(cell + ".date", worldDay), roundIndex + 1);

        /// <summary>A place in the table as an ordinal: 1st, 2nd, 3rd, 4th, 11th.</summary>
        public string Place(string cell, int place)
        {
            int unit = place % 100 / 10 == 1 ? 0 : place % 10;
            return Text.Format(cell, unit == 1 ? "place.st" : unit == 2 ? "place.nd" : unit == 3 ? "place.rd" : "place.th", place);
        }

        /// <summary>The board's target in words.</summary>
        public string BoardTarget(in CareerHomeViewModel home) =>
            Text.Format("objective", "attention.target", Place("objective.place", home.ObjectiveTargetPosition));

        /// <summary>How the managed club stands against the board's target.</summary>
        public string BoardProgress(in CareerHomeViewModel home)
        {
            // Before the first round every club is level, so a place would mean nothing.
            if (home.RoundsPlayed == 0) return Label("attention.before");
            string place = Place("position.place", home.LeaguePosition);
            int missing = home.LeaguePosition - home.ObjectiveTargetPosition;
            return missing <= 0 ? Text.Format("position", "attention.place", place) :
                missing == 1 ? Text.Format("position", "attention.short.one", place) :
                Text.Format("position", "attention.short", place, missing);
        }

        /// <summary>Why a player is absent, after the player's position, for the attention card.</summary>
        public string AbsenceNote(in CareerSquadViewModel squad, in CareerSquadViewModel.Player player)
        {
            string cell = "attention.player." + player.Id;
            string ban = player.BanMatches == 1 ? Label("attention.ban.one") : Text.Format(cell + ".ban", "attention.ban", player.BanMatches);
            string reason = !player.IsInjured ? ban : !player.IsSuspended ? InjuryText(in squad, in player) :
                Text.Format(cell + ".both", "squad.both", InjuryText(in squad, in player), ban);
            return Text.Format(cell, "attention.player", Position(in player), reason);
        }

        /// <summary>A coloured group of table places with their numbers, so that the colour is never the only cue.</summary>
        public string Zone(CareerTableZone zone, int first, int last)
        {
            string name = "table.zone." + zone;
            return first == last ? Text.Format(name + ".range", "table.zone.place", Label(name), first)
                : Text.Format(name + ".range", "table.zone.places", Label(name), first, last);
        }

        /// <summary>The letter for one match of a club's form; a dash when the score is not known.</summary>
        public string Form(CareerFormMark mark) => Label(mark == CareerFormMark.Won ? "table.won" :
            mark == CareerFormMark.Drawn ? "table.drawn" : mark == CareerFormMark.Lost ? "table.lost" : "club.blank");

        /// <summary>Capitalized venue for a table cell.</summary>
        public string Venue(bool isHome) => Label(isHome ? "home.label" : "away.label");

        /// <summary>A scoreline with the home side first.</summary>
        public string Score(string cell, in MatchResult result) =>
            Text.Format(cell, "last.score", result.HomeGoals, result.AwayGoals);

        /// <summary>The result in words from <paramref name="clubId"/>'s side.</summary>
        public string Outcome(in MatchResult result, int clubId)
        {
            int difference = result.HomeGoals - result.AwayGoals;
            if (result.AwayClubId == clubId) difference = -difference;
            return Label(difference > 0 ? "outcome.won" : difference < 0 ? "outcome.lost" : "outcome.drawn");
        }

        /// <summary>Goals per match to one decimal place; a dash before the first match.</summary>
        public string PerMatch(string cell, int goals, int played)
        {
            if (played == 0) return Label("club.blank");
            const int TENTHS = 10;
            int rate = (goals * TENTHS + played / 2) / played;
            return Text.Format(cell, "compare.rate", rate / TENTHS, rate % TENTHS);
        }

        /// <summary>Heading for the latest completed round, or the plain title until scores are available.</summary>
        public string ResultsHeading(in CareerHomeViewModel home) => !home.HasCareer || home.LatestRoundResults.Count == 0
            ? Label("results.title") : Text.Format("results", "results", home.RoundsPlayed);

        /// <summary>
        /// A fixture's status: the score with the home side first and the outcome for <paramref name="clubId"/>
        /// when it is played, otherwise a word.
        /// </summary>
        public string FixtureStatus(string cell, in CareerFixtureView fixture, int clubId, uint currentDay) => fixture.IsPlayed
            ? Text.Format(cell, "schedule.played", fixture.Result.HomeGoals, fixture.Result.AwayGoals, Outcome(in fixture.Result, clubId))
            : Label(fixture.WorldDay == currentDay ? "schedule.matchday" : "schedule.upcoming");

        /// <summary>What the squad's strength rank means, in one sentence; rank 1 is the strongest of <paramref name="clubs"/>.</summary>
        public string ClubOutlook(int rank, int clubs)
        {
            int band = clubs / ClientAppConstants.CLUB_OUTLOOK_BANDS;
            return Label(rank <= band ? "outlook.strongest" : rank <= clubs / 2 ? "outlook.top_half" :
                rank <= clubs - band ? "outlook.stretch" : "outlook.weakest");
        }

        /// <summary>An amount of money in the cell named <paramref name="cell"/>; a debt is shown in words.</summary>
        public string Amount(string cell, long amount) => amount < 0
            ? Text.Format(cell, "club.amount.debt", amount == long.MinValue ? long.MaxValue : -amount)
            : Text.Format(cell, "club.amount", amount);

        /// <summary>The position of one player of a previewed eleven.</summary>
        public string Position(NewCareerClubDetail.Player player) => Label("position." + player.Position);

        /// <summary>The squad's average age, to one decimal place.</summary>
        public string AverageAge(NewCareerClubDetail club) => Tenths("club.age", club.AverageAgeTenths);

        /// <summary>Up to two initials for a club's neutral placeholder badge; "FC" is not an initial.</summary>
        public static string Initials(string clubName)
        {
            var initials = new StringBuilder(2);
            foreach (string word in (clubName ?? string.Empty).Split(' '))
            {
                if (word.Length > 0 && word != "FC" && initials.Length < 2) initials.Append(char.ToUpperInvariant(word[0]));
            }

            return initials.ToString();
        }

        /// <summary>A month's name and year, above the calendar.</summary>
        public string Month(in CareerCalendarMonth month) =>
            Text.Format("month.title", "month.title", Label("month." + month.Month), month.Year);

        /// <summary>Window line for the Transfers header (§5-P8).</summary>
        public string Window(in TransferMarketViewModel market) => market.IsWindowOpen
            ? Text.Format("transfer.window", "transfer.window.open", Date("transfer.window.date", market.WindowCloseDay))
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

        /// <summary>Writes the text of one standings row by <see cref="CareerTables.LeagueColumn"/>; the form has none.</summary>
        public void WriteTableRow(in CareerHomeViewModel home, int index, string[] cells)
        {
            LeagueTableRow row = home.Table[index];
            cells[0] = TableNumber(index + 1);
            cells[1] = home.TableClubNames[index];
            cells[2] = TableNumber(row.Played);
            cells[3] = TableNumber(row.Won);
            cells[4] = TableNumber(row.Drawn);
            cells[5] = TableNumber(row.Lost);
            cells[6] = TableNumber(row.GoalsFor);
            cells[7] = TableNumber(row.GoalsAgainst);
            cells[8] = (row.GoalDifference > 0 ? "+" : "") + TableNumber(row.GoalDifference);
            cells[9] = TableNumber(row.Points);
        }

        private static string TableNumber(int value) => value.ToString(CultureInfo.InvariantCulture);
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
// | 1.12 | 2026-12-21 | — | Use localizable count labels and disclose that kickoff-day updates may change selection. |
// | 1.13 | 2026-12-27 | — | Text for the mockup layout: per-panel labels, cells and badges replace the Summary, RoundResults, FixtureList and squad text blocks; the standings heading covers the whole table. |
// | 1.14 | 2026-12-28 | — | PR #606 review: ContinueNote names the save Continue loads (note.continue removed); AvailabilityNote gives the all-clear only from loaded squad data. |
// | 1.15 | 2026-12-29 | — | PR #606 second review: AvailabilityNote takes both counts from the squad snapshot. |
// | 1.16 | 2026-12-29 | — | Main Menu Options, Credits and Exit game; New Career outlook, average age and starting eleven; SavesNote warns only when a save exists. |
// | 1.17 | 2026-12-29 | — | New Career club sections, a placeholder for club data that is not built, and money amounts. |
// | 1.18 | 2026-12-30 | — | Owner review of Career Home: dates replace day numbers, ordinal places, named absences, form letters, table zones and the mockup's labels; the (you) mark, the countdown and the standings row count are gone. |
// | 1.19 | 2026-12-30 | — | Played fixtures show their score and outcome; form is latest on the left. |
// | 1.20 | 2026-12-31 | — | Save cards on Load Career: club, slot, time saved, career facts, why a save cannot be loaded, and the delete confirmation. |
// | 1.21 | 2026-12-31 | — | Fixtures: score column, filters, past seasons, match detail sections, headlines and goals per match. |
// | 1.22 | 2026-12-31 | — | Seasons are named by their years; month and weekday names replace the week list. |
// | 1.23 | 2026-12-31 | — | Squad table, filters, summary and player details; absences name the expected return date instead of days. |
// | 1.24 | 2026-12-31 | — | Places in the tactic, optional squad columns and the window that arranges columns; `TableHeaders` gives way to `CareerTables.League`. |
// | 1.25 | 2026-12-31 | — | PR #607 review: a player who is suspended but not injured has a status in the details. |
#endregion
