// File:     src/season-save/SeasonLoop.cs
// Created:  2026-07-26
// Modified: 2026-12-23 (#43 T2 round-robin foundation)
// Prior-Modified: 2026-12-22 (#43 T1 review, ERR-030-060)
// Prior-Modified: 2026-12-22 (#43 T1)
// Prior-Modified: 2026-12-21
// Author:   —
// Modified (prior): 2026-11-20 (#44 T3 review: route quick-sim probability preflight through the existing driver.)
// Modified: 2026-11-20 (#44 T3: quick-sim returns synthetic cards for the regular #44 commit.)
// Modified: 2026-11-18 (Cooperative career shutdown.)
// Modified: 2026-11-05 (AR-2: T1 owner diagnosis and budget headroom; ERR-031-017 / ERR-030-059 / ERR-038-006.)
//           Prior: 2026-10-20 (AR round 5 L17/S-L2/S-L4/S-L5 — v1.46: doc comments only — Progression names the mutators' real visibility,
//           the constructor/Restore/RollToNextSeason/SubmitTransferBid exception docs list every confirmed cause, ActiveMatch and
//           AvailableTransferBudget are sim-thread-only, AvailableTransferBudget is the season CEILING.)
//           Prior: 2026-10-20 (AR round 4 S4-L2/L3/L5 — v1.45: the constructor's KD-4 refusal is SeasonCalendar.RequireCursorInvariant; RollToNextSeason's
//           exception docs list every (d″)/#28/window refusal; TransfersSnapshot/FinanceView state the sim-thread-only contract.)
//           Prior: 2026-10-20 (AR round 4 M13 — v1.44: doc comment only on Progression — every mutator is internal.)
//           Prior: 2026-10-20 (AR round 3 S-L1/S-L4/T-L8 — v1.43: the SubmitTransferBid _activeMatch guard is deleted (sim-thread contract documented instead);
//           stale (d″)/contracts comment corrected; RollToNextSeason documents (d″)'s ArgumentException.)
//           Prior: 2026-10-20 (AR round 3 M13 — v1.42: doc-comment only on Progression — reads only; roster moves
//           go through SubmitTransferBid.)
//           Prior: 2026-10-20 (ERR-031-011 — v1.41: (d″) window close anchored to the next calendar's opening
//           fixture day; SubmitTransferBid refuses mid-fixture; roll/bid docs corrected.)
//           Prior: 2026-10-20 (#31 T2 — v1.40: SubmitTransferBid, TransfersSnapshot, the TransferFee refusal,
//           and the staged #31 boundary step (d″).)
//           Prior: 2026-10-19 (ERR-028-025 — v1.39: #28's season boundary is live at step (d) — staged before
//           BeginNextSeason, installed after; (d′) reconciles against the planned rosters; retirees' #44
//           rows dropped.)
//           Prior: 2026-10-18 (#31 T1 — v1.38: the loop carries a cloned #31 TransfersState through the
//           constructor and Restore, checked by SeasonTransfersCoherence, for the save root.)
//           Prior: 2026-10-13
//           Prior: 2026-09-11 (T2b review — v1.33: legacy empty finance migration is Restore-only;
//           generic legacy/unwired empty composition is preserved but every finance read/roll fails loud.)
// Modified: 2026-09-11 (ERR-030-051 — v1.32: #40 T2b runtime wiring. Finance bootstrap is owned by
//           League.CreateLoop; this loop exposes the keyed ledger/read surfaces, stages every club's
//           season settlement at step (b'), and installs it only after BeginNextSeason succeeds.)
// Modified: 2026-09-10 (ERR-030-050 — v1.31: the #40 T1b review restores the persisted-family
//           resume invariant. SeasonLoop now carries the finance entries, constructor/Restore accept
//           financesOrNull, and composition validates any non-empty set against SeasonState.ClubIds.)
// Modified: 2026-08-16, latest (reviewed findings pass, findings A/B — v1.30: the CardLedgerFold
//           construction site in PlayThroughEngine now passes the new required onPitchAgentIdCount
//           parameter (ERR-044-022), MatchEngineConstants.SQUAD_SIZE — the same cross-assembly
//           agreement SeasonLoopDisciplineTests already locks for NO_PLAYER_ID. Comment-only otherwise:
//           states that this call site is where the ERR-044-023 boot-time precondition on the seed is
//           satisfied (read immediately after BootFixtureEngine, before any tick can call
//           SubstitutePlayer). No behaviour change beyond what the new constructor parameter itself
//           enforces — a fresh boot-time seed still satisfies the new guard trivially.)
// Modified: 2026-08-16 (ERR-044-014, adversarial-review H1 — IFixtureDisciplineDriver.OnClubFixture-
//           Played takes the club's roster ids, derived at the resolve→filter→configure site from the
//           UNFILTERED squad by the new RosterIds helper, so #44 no longer derives club membership
//           from #27's id packing — v1.29)
// Modified: 2026-08-15, later (reviewed findings pass, L4 — v1.28: DisciplineConstants.
//           LEAGUE_COMPETITION_KEY reference renamed for that constant's ALL_CAPS -> LeagueCompetitionKey
//           rename (DisciplineConstants.cs v1.5, src/CLAUDE.md reserves ALL_CAPS for [FIXED]). No
//           behaviour change.)
// Modified: 2026-08-15 (reviewed-findings pass — v1.27: M1/ERR-030-040 — the M6 comment's "only guard
//           is clubId < 0" claim is stale since ERR-044-003 stage 1 added a second guard
//           (fieldedPlayerIds == null); corrected to name both guards and state why the null case is
//           structurally excluded (FieldedXi's gate is the same _career/_disciplineDriver union this
//           block already runs under). M5 (code half) — FieldedXi's XML doc now records the
//           substitution dependency on BOTH its consumers, not just #41's appearance record; the
//           SquadRating.cs and discipline/ notes are out of this assembly's scope and are still owed.
//           Prior: 2026-08-15 (AR round 4 fix, M22 — v1.26: PlayNextRound's round-level [GT] pre-check now
//           calls IFixtureDisciplineDriver.RequireCommittableConfig() instead of the static
//           CardLedgerFold.RequireCommittableConfig() directly, so a test can drive the round-level
//           guard through a failing implementation; deleting the prior direct call left the whole tree
//           green (round 3's own M12 defect recurring in the same method).
//           Prior: 2026-08-15, ERR-044-003 stage 1 — IFixtureDisciplineDriver.OnClubFixturePlayed takes
//           the club's fielded eleven, and the XI derivation's gate widens from _career to the union of
//           its two consumers via the new FieldedXi helper, so an extremis appearance no longer serves
//           the ban it was fielded through — v1.25.
//           Prior: 2026-08-13, #44 C1/C2 adversarial review round 4, M17/M16 — v1.24. M17: PlayNextRound
//           runs CardLedgerFold.RequireCommittableConfig with its other guards, before the fixture
//           loop, so the config cause of a post-MarkFixturePlayed commit throw — which strands the
//           round permanently and loses the fixture's whole card list — is refused while nothing has
//           been written; M6's ordering unchanged, both its comment and #30 §3.4 corrected to state
//           that cost honestly. M16: TestOnly_AfterHomeClubServed deleted; the serve+commit
//           collaborator is the constructor-injected IFixtureDisciplineDriver seam (FR-CS-051..054).
//           Prior: v1.23 M12/L9/L10 — the (now deleted) static hook, the M6 comment corrected to
//           "only fold.Commit is fallible", and the boundary-sweep comment. v1.22 M6/M11/L1 —
//           serve+commit moved below MarkFixturePlayed (M6, ERR-030-037), the FR-DC-013 re-key/drop
//           deferral recorded at the RollToNextSeason roster-sync site (M11), and the inverted-order
//           comment sentence deleted (L1). v1.21 Restore threads disciplineOrNull (H1); v1.20 #44
//           T2's four discipline drive points; v1.19 the BirthWorldDay-vs-clock composition check;
//           the pass 1-3 recording chain and the pass-5 doc fix are the rows below.)
// Spec:     Season & Competition Loop #30 §3.3 (day advance / KD-2 tick order), §3.4 (playing a round /
//           KD-9), §3.5 (season-boundary roll / KD-6), §4.3 (the composition root), §4.6 (the #22
//           producer boundary / KD-3), §4.7 (CS0104), Appendix B.1;
//           FR-SN-010/011/012/013/013a/013b/016/017/018/025/026/029/030/031/032/033/034;
//           Training System #29 §3.3/§3.5, FR-TR-004/016/025; Injuries & Medical #41 §3.5,
//           FR-MD-003/022/023/025; Club Finances & Economy #40
//           FR-FN-001/002/003/004/012/013/020/021/023/025/027, §7.1 T2b/T3b1;
//           ERR-030-002 / ERR-030-009 / ERR-030-050 / ERR-030-051 / ERR-030-052;
//           path-to-playable A4 + A5 + D2/D3 (T2); Code Standards #20
// Purpose:  The season composition root — the only writer of SeasonState (KD-7 / FR-SN-032). Advances the
//           world one calendar day at a time in the KD-2 fixed order, resolves a whole round of fixtures,
//           rolls the season boundary into the next season, and hands #37/#38 a read-only view. Runs on
//           the WORLD tick (FR-SN-025); the 10 Hz / 60 Hz match loops live entirely inside a managed
//           fixture's MatchEngine and never drive this.
//
// Not on the 60 Hz hot path (§4.3), so allocation / new / exceptions are permitted — the
// SeasonSaveManager / WorldStore precedent.
//
// CS0104 / §4.7: `MatchEngine` is both a namespace and a class in this scope, so the class is written
// fully qualified as TacticalDirector.MatchEngine.MatchEngine from the first line that needs it — the
// #27 v1.73 lesson, applied by construction rather than discovered by a failed build.

using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading;

using TacticalDirector.ClubFinances;
using TacticalDirector.Competition;
using TacticalDirector.Discipline;
using TacticalDirector.InjuriesMedical;
using TacticalDirector.LivingWorld;
using TacticalDirector.MatchEngine;
using TacticalDirector.PlayerDatabase;
using TacticalDirector.PlayerProgression;
using TacticalDirector.TrainingSystem;
using TacticalDirector.Transfers;

namespace TacticalDirector.SeasonSave
{
    /// <summary>
    /// The season/competition loop (#30 §4.3): owns a <see cref="SeasonState"/>, references a
    /// <see cref="WorldStore"/> it does not own, and holds the managed club's in-progress
    /// <c>MatchEngine</c> or null between fixtures.
    /// <para>
    /// <b>Sole writer (KD-7 / FR-SN-032).</b> Every <see cref="SeasonState"/> mutator is
    /// <c>internal</c> to this assembly, and this class is the only production caller. Season state is
    /// therefore mutable only through the command API below — <see cref="AdvanceToNextFixtureDay"/>,
    /// <see cref="AdvanceAndPlayNextRound"/> and (at #30 T3) the boundary roll — never by field access.
    /// </para>
    /// <para>
    /// <b>Producer, not consumer (KD-3 / FR-SN-016..018).</b> Each played fixture emits exactly one
    /// <see cref="MatchResult"/>, recorded in <see cref="MatchOutcomes"/>. Nothing here calls a #22
    /// ingest method — none exists (<c>WorldLoop</c> phase 1 has no interface, FR-LW-031) and #30 must
    /// not add one; ingest activates with #33 (FR-LW-032). The only #22 surface touched is
    /// <see cref="WorldStore"/>'s public API (FR-SN-018 / FR-LW-003).
    /// </para>
    /// <para>
    /// THREAD SAFETY: none, matching <see cref="SeasonState"/>'s single-threaded contract. #38's client
    /// runs a sim thread beside a UI thread, so this command API is the marshaling point: the UI thread
    /// reads a <see cref="SeasonViewModel"/> snapshot (which copies) and never touches season state.
    /// </para>
    /// </summary>
    public sealed class SeasonLoop
    {
        // Instance-only test seam at the real engine checkpoint, after observing a complete tick batch.
        internal System.Action RoundCancellationCheckpointProbe;
        private readonly WorldStore _world;
        private readonly SeasonState _state;
        private readonly List<MatchResult> _outcomes = new List<MatchResult>();

        // The #29/#41 T2 wiring, or (null, null). Bound as a PAIR because neither half means anything
        // alone: the career state is keyed by (ClubId, PlayerId) and every operation on it reads
        // attributes out of a roster, so a career with no provider could not advance a day and a
        // provider with no career would have nothing to advance.
        private readonly PlayerCareerStates _career;
        private readonly ISquadProvider _careerSquads;
        private readonly ProgressionEngine _progression;

        // #40 T2b: live per-club finance state. League.CreateLoop bootstraps one entry per canonical
        // squad for a new game. Restore validates populated persisted entries and upgrades ONLY an empty
        // persisted T1b block. The generic constructor may still carry the explicit legacy/unwired empty
        // state, but finance reads/commands and the season-boundary settlement fail loud on that state.
        private ClubFinanceEntry[] _finances;

        // #31: the managed club's transfers state. A clone taken at composition (copied, not borrowed);
        // null = #31 not wired. Written only by SubmitTransferBid (through #31's SubmitBid) and by the
        // roll's staged boundary step, which REPLACES the reference after BeginNextSeason (T2).
        private TransfersState _transfers;

        // #44 T2: the discipline tally and its sole writer. Held UNPAIRED (see the constructor) — #44
        // has no day step, no cursor and no provider of its own, so nothing here can fall out of step
        // with anything else. Null means discipline is not wired, which is byte-identical to pre-#44.
        private readonly DisciplineState _discipline;
        private readonly DisciplineRules _disciplineRules;

        // The per-fixture #44 collaborator PlayNextRound drives — null exactly when _disciplineRules
        // is. Constructor-injected (M16) rather than reached through a static hook: the loop's own
        // driver is a thin adapter over _disciplineRules, and a test that needs the block to throw
        // supplies its own implementation instead of the production ordering carrying a call to a
        // process-static delegate (FR-CS-051..054 — a static mutable field cannot be reset between
        // deterministic replays, and "a test MUST clear it in a finally" is the documented-not-enforced
        // standard this assembly rejects for ScheduleFor / TrySetFocus one file over).
        private readonly IFixtureDisciplineDriver _disciplineDriver;

        private TacticalDirector.MatchEngine.MatchEngine _activeMatch;

        /// <summary>
        /// The per-fixture #44 surface <see cref="PlayNextRound"/> drives: the FR-DC-011 serving
        /// decrement and the FR-DC-010 commit of the fixture's folded cards, in that pinned order.
        /// <para>
        /// A seam, not an abstraction boundary: production has exactly one implementation
        /// (<see cref="RulesFixtureDisciplineDriver"/>, over this loop's own
        /// <see cref="DisciplineRules"/>), and it exists so a test can substitute a failing
        /// collaborator through the constructor rather than through process-static state (M16). It is
        /// <c>internal</c> because both sides are in this assembly or its test assembly — no phantom
        /// interface (FR-CS-048/049).
        /// </para>
        /// </summary>
        internal interface IFixtureDisciplineDriver
        {
            /// <summary>
            /// The round-level <c>[GT]</c> pre-check (M17): validates every guard <see cref="CardLedgerFold.Commit"/>
            /// could throw on, once, before the first fixture of the round is touched (M22). Routed
            /// through this seam — rather than <see cref="PlayNextRound"/> calling the static
            /// <see cref="CardLedgerFold.RequireCommittableConfig()"/> directly — for the same reason
            /// <see cref="OnClubFixturePlayed"/> and <see cref="CommitFixtureCards"/> are: a static call
            /// baked into the production round loop cannot be driven by a test, so a test deleting the
            /// call site's ONLY caller leaves the whole tree green (M22 — round 3's M12 defect
            /// recurring in the same method). A test substitutes a driver whose implementation of this
            /// method throws to prove the call is actually reached, and reached BEFORE any fixture is
            /// resolved.
            /// </summary>
            void RequireCommittableConfig();

            /// <summary>Validates the season model's card probabilities before a round that may quick-sim.</summary>
            void RequireQuickSimCardProbabilities();

            /// <summary>
            /// One club's FR-DC-011 ban-serving decrement for a played fixture, over the club's own
            /// roster (<paramref name="clubPlayerIds"/> — ERR-044-014: #44 no longer derives club
            /// membership from #27's id packing, so the caller that resolved the roster supplies it)
            /// and exempting the eleven it fielded (ERR-044-003 stage 1 — a ban is served by the club
            /// playing WITHOUT the banned player, and #30 §2.3 F9's back-fill can put him on the pitch
            /// in extremis).
            /// </summary>
            void OnClubFixturePlayed(int clubId, int[] clubPlayerIds, int[] fieldedPlayerIds);

            /// <summary>
            /// Commits this fixture's buffered cards (FR-DC-010). A cardless quick-sim may supply null.
            /// </summary>
            void CommitFixtureCards(CardLedgerFold foldOrNull);
        }

        /// <summary>The production <see cref="IFixtureDisciplineDriver"/>: a direct pass-through to the
        /// loop's <see cref="DisciplineRules"/>, holding no state of its own.</summary>
        private sealed class RulesFixtureDisciplineDriver : IFixtureDisciplineDriver
        {
            private readonly DisciplineRules _rules;

            internal RulesFixtureDisciplineDriver(DisciplineRules rules)
            {
                _rules = rules;
            }

            /// <inheritdoc />
            public void RequireCommittableConfig() => CardLedgerFold.RequireCommittableConfig();

            /// <inheritdoc />
            public void RequireQuickSimCardProbabilities() => RoundResolutionModel.RequireCardProbabilities(
                SeasonLoopConstants.QuickSimYellowProbability, SeasonLoopConstants.QuickSimStraightRedProbability);

            /// <inheritdoc />
            public void OnClubFixturePlayed(int clubId, int[] clubPlayerIds, int[] fieldedPlayerIds) =>
                _rules.OnClubFixturePlayed(clubId, clubPlayerIds, fieldedPlayerIds);

            /// <inheritdoc />
            public void CommitFixtureCards(CardLedgerFold foldOrNull) => foldOrNull?.Commit(_rules);
        }

        /// <summary>
        /// Composes a loop over an existing world and season.
        /// </summary>
        /// <param name="world">The day-advance substrate. Referenced, not owned — #22 owns its
        /// lifecycle. The caller is responsible for having constructed it from the SAME world seed the
        /// league was generated from (league-bootstrap KD-9); nothing here can verify that.
        /// <para>
        /// While a season is in progress this loop is the sanctioned DRIVER of that clock:
        /// <see cref="AdvanceToNextFixtureDay"/> / <see cref="AdvanceDays"/> run the KD-2 fixed order and
        /// enforce the KD-4 bounds. Calling <c>WorldStore.AdvanceDay()</c> directly bypasses both — it
        /// skips the per-day seams Wave-2+ specs slot into, and can carry the clock past the day the next
        /// season would open, after which <see cref="RollToNextSeason"/> can no longer install a calendar
        /// (the season is then playable by neither route). Drive the clock through this loop.
        /// </para></param>
        /// <param name="season">The season this loop drives. Taken by reference and mutated in place —
        /// this loop becomes its sole writer, so the caller must not retain a second writer.</param>
        /// <param name="mode">How a round's fixtures resolve (§3.4.1). Defaults to the FR-SN-013b
        /// arrangement: the managed club's fixture through the real engine, the rest quick-simmed.</param>
        /// <param name="careerOrNull">
        /// The #29 training / #41 medical state this loop drives (the T2 wiring), or <c>null</c> for a
        /// loop that runs neither — which is what every caller before T2 got, and stays byte-identical.
        /// Must be supplied together with <paramref name="careerSquadsOrNull"/>.
        /// </param>
        /// <param name="careerSquadsOrNull">
        /// The rosters <paramref name="careerOrNull"/> reads attributes from, and the SAME provider
        /// <see cref="AdvanceAndPlayNextRound"/> must be called with — that is enforced rather than
        /// documented, because two providers would silently advance training against one league's
        /// attributes and resolve fixtures against another's.
        /// </param>
        /// <param name="financesOrNull">The #40 finance entries this loop owns at runtime. Null or empty
        /// is the explicit legacy/unwired state for this low-level generic constructor and is NOT silently
        /// initialized here; finance reads/commands and settlement fail loud until a real set exists.
        /// <see cref="League.CreateLoop"/> bootstraps new games, while <see cref="Restore"/> alone may
        /// migrate an empty persisted T1b block. A non-empty set must exactly match the season's club set
        /// and is snapshot-copied/canonicalized at composition (ERR-030-050 / ERR-030-051).</param>
        /// <param name="transfersOrNull">The #31 transfers state this loop carries (#31 T1), or <c>null</c>
        /// when no #31 subsystem is wired. Cloned at composition. It must belong to the season's managed
        /// club and, when a roster provider is resolvable, every contract must name a player that club's
        /// roster carries (<see cref="SeasonTransfersCoherence"/>).</param>
        /// <exception cref="System.ArgumentNullException">A required reference is null.</exception>
        /// <exception cref="System.ArgumentException">
        /// The KD-4 cursor invariant is already violated: the world clock has passed the season's pending
        /// round (F4). Checked here as well as at <c>SeasonSaveManager.Load</c> because a loop can be
        /// composed from a freshly built world and an advanced season without any file involved. Or the
        /// career pair is half-supplied, or a non-empty finance set disagrees with the season's club set.
        /// </exception>
        /// <exception cref="System.InvalidOperationException">
        /// A carried player's cursor or birth anchor is outside the coherent band against the world clock
        /// (AR round 5 S-L2): a #29 training, #41 medical or appearance cursor ahead of the clock or more than
        /// one day behind it (<c>PlayerCareerStates.RequireCursorsWithinClock</c>; the appearance anchor is
        /// ahead-checked only), a #28 progression cursor likewise (<c>RequireProgressionCursorWithinClock</c> —
        /// the sentinel is NOT exempt), or a #28 <c>BirthWorldDay</c> ahead of the clock
        /// (<c>RequireBirthWorldDayWithinClock</c>).
        /// </exception>
        public SeasonLoop(
            WorldStore world,
            SeasonState season,
            RoundResolutionMode mode = RoundResolutionMode.ManagedThroughEngine,
            PlayerCareerStates careerOrNull = null,
            ISquadProvider careerSquadsOrNull = null,
            ProgressionEngine progressionOrNull = null,
            DisciplineState disciplineOrNull = null,
            ClubFinanceEntry[] financesOrNull = null,
            TransfersState transfersOrNull = null,
            CompetitionSet competitionsOrNull = null)
            : this(
                world, season, mode, careerOrNull, careerSquadsOrNull, progressionOrNull,
                disciplineOrNull, disciplineDriverOrNull: null, financesOrNull: financesOrNull,
                transfersOrNull: transfersOrNull, competitionsOrNull: competitionsOrNull)
        {
        }

        /// <summary>
        /// The one constructor body, plus the <see cref="IFixtureDisciplineDriver"/> seam (M16).
        /// <para>
        /// <paramref name="disciplineDriverOrNull"/> is <c>null</c> in every production path — the loop
        /// then builds <see cref="RulesFixtureDisciplineDriver"/> over its own
        /// <see cref="DisciplineRules"/>, which is exactly what the block ran before this seam existed.
        /// A test supplies a driver to make the serve+commit block fail on demand, so the property M6
        /// pins (a throw there leaves the fixture PLAYED and does not double-serve on retry) is lockable
        /// without depending on today's <c>[GT]</c> defaults making <c>DisciplineRules</c> fallible —
        /// and without the production ordering carrying a call to process-static test state, which is
        /// the FR-CS-051..054 pattern this assembly bans and the documented-not-enforced standard it
        /// rejects one file over.
        /// </para>
        /// </summary>
        internal SeasonLoop(
            WorldStore world,
            SeasonState season,
            RoundResolutionMode mode,
            PlayerCareerStates careerOrNull,
            ISquadProvider careerSquadsOrNull,
            ProgressionEngine progressionOrNull,
            DisciplineState disciplineOrNull,
            IFixtureDisciplineDriver disciplineDriverOrNull,
            ClubFinanceEntry[] financesOrNull = null,
            TransfersState transfersOrNull = null,
            CompetitionSet competitionsOrNull = null)
        {
            if (world == null)
            {
                throw new System.ArgumentNullException(nameof(world));
            }

            if (season == null)
            {
                throw new System.ArgumentNullException(nameof(season));
            }

            if (!System.Enum.IsDefined(typeof(RoundResolutionMode), mode))
            {
                throw new System.ArgumentOutOfRangeException(
                    nameof(mode), mode, "Undefined RoundResolutionMode.");
            }

            season.Calendar.RequireCursorInvariant(world.CurrentWorldTick, nameof(season));
            Competitions = competitionsOrNull ?? new CompetitionSet();
            if (Competitions.SecondDivision != null)
            {
                throw new System.InvalidOperationException(
                    "The career loop requires a league-only registry until it can advance both divisions.");
            }

            // #28 T2a — ONE roster authority, enforced by the signature rather than by convention.
            // When a progression store is supplied it IS the roster (KD-4), so the loop derives the
            // provider from it and refuses a separately-supplied one. Accepting both would let a caller
            // hand in the bootstrap product beside the store that has been evolving away from it since
            // day 0 — two surfaces that agree only at the moment anything would compare them, which is
            // the silent-divergence shape #29/#41 T2's H2 filed one layer down.
            //
            // An EMPTY store is NOT that authority (ERR-028-013). It carries no rosters, so it cannot
            // be the thing every consumer reads through, and treating it as wired made the one
            // composition the save root documents impossible to build: SeasonSaveContents.Progression
            // is never null, a pre-#28 save carries a well-formed ZERO-club block, and
            // SeasonSaveManager.Save's own refusal message tells the caller to thread that store back
            // in. Beside a provider it tripped the two-authorities refusal below; alone it failed the
            // season-coverage check. The only way through was to pass null INSTEAD of the loaded
            // store — an undocumented special case, and the opposite of what the guard advised. An
            // empty store is the absence of #28, stated rather than arrived at.
            bool progressionIsRoster = progressionOrNull != null && progressionOrNull.ClubCount > 0;

            if (progressionIsRoster && careerSquadsOrNull != null)
            {
                throw new System.ArgumentException(
                    "Supply a progression store OR a squad provider, never both: when #28 is wired the "
                    + "roster IS its career block (KD-4) and the loop projects the provider from it. A "
                    + "separately-supplied provider would be the day-0 bootstrap, stale by exactly the "
                    + "growth the store has banked.",
                    nameof(careerSquadsOrNull));
            }

            ISquadProvider resolvedSquads = progressionIsRoster
                ? new ProgressionSquads(progressionOrNull)
                : careerSquadsOrNull;

            // The progression store must cover the season, for the same reason the career must (below)
            // and checked in the same place — this is the only layer holding both. A store built over a
            // subset would construct and advance days without complaint, then hand back a null squad
            // part-way through a round, after earlier fixtures had already been applied to the table.
            // Refuse the pairing rather than half-resolving a round.
            if (progressionIsRoster)
            {
                ReadOnlyCollection<int> progressionClubs = season.ClubIds;
                for (int i = 0; i < progressionClubs.Count; i++)
                {
                    if (!progressionOrNull.CarriesClub(progressionClubs[i]))
                    {
                        throw new System.ArgumentException(
                            $"The progression store carries no career state for club "
                            + $"{progressionClubs[i]}, which plays in this season. Seed it over the "
                            + "season's whole club set (ProgressionEngine.SeedFrom).",
                            nameof(progressionOrNull));
                    }
                }
            }

            // A career still cannot be advanced without the rosters its attributes come from.
            if (careerOrNull != null && resolvedSquads == null)
            {
                throw new System.ArgumentException(
                    "The career state needs the squad provider its attributes are read from: supply "
                    + "careerSquadsOrNull, or a populated progression store for the loop to project "
                    + "one from.",
                    nameof(careerSquadsOrNull));
            }

            // …but a provider "on its own" is no longer inert (ERR-028-013). That rule predates #28:
            // a bare ISquadProvider drives nothing, so requiring a career beside it was right. A
            // PROGRESSION store drives slot 1 and is its own provider, so demanding #29/#41 career
            // state beside it makes #28 unusable without two subsystems it does not depend on — and
            // it made slot 1's own `_career == null` branch, the FR-PG-009 "no training anywhere"
            // path, provably unreachable: a guard on a branch nothing can execute, which is how a
            // dead path ships green forever.
            if (careerOrNull == null && resolvedSquads != null && !progressionIsRoster)
            {
                throw new System.ArgumentException(
                    "A squad provider on its own drives nothing: supply the career state it feeds, or "
                    + "a populated progression store, which drives the slot-1 daily step by itself.",
                    nameof(careerSquadsOrNull));
            }

            // The career must cover the season, and this is the only layer holding both — the same
            // argument that puts the KD-4 cursor invariant on the two lines above. A career built over
            // a subset would construct, advance days and roll seasons without complaint (the day steps
            // iterate the CAREER's clubs, not the season's) and then throw from the availability filter
            // part-way through a round, after earlier fixtures in that round had already been applied
            // to the table and marked played. Refuse the pairing instead of half-resolving a round.
            if (careerOrNull != null)
            {
                ReadOnlyCollection<int> seasonClubs = season.ClubIds;
                for (int i = 0; i < seasonClubs.Count; i++)
                {
                    if (!careerOrNull.CarriesClub(seasonClubs[i]))
                    {
                        throw new System.ArgumentException(
                            $"The career carries no state for club {seasonClubs[i]}, which plays in this "
                            + "season. Build it over the season's whole club set "
                            + "(PlayerCareerStates.ForLeague(squads, season.ClubIds)).",
                            nameof(careerOrNull));
                    }
                }

                // The cursor-vs-clock rule at the COMPOSITION boundary (AR pass 6 M3), for the same
                // reason the KD-4 check above runs here: a loop can be composed from a career and a
                // world that never met a save file, and a desynchronised pair either silently skips
                // every day step (cursor ahead — F6 reads the day as done) or wedges permanently
                // (cursor lagging by >= 2 — F7 refuses the gap, and the steps run before the clock
                // increment). The save root enforces the same rules at the file boundary.
                careerOrNull.RequireCursorsWithinClock(world.CurrentWorldTick);
            }

            // The same rule for #28's cursor, at the same boundary and through the same owner
            // (ERR-028-007). A loop can be composed from a store and a world that never met a save
            // file: ahead of the clock silently freezes growth, and lagging by two or more makes the
            // next advance REPLAY the gap, banking days of growth from one day's inputs.
            if (progressionIsRoster)
            {
                ClubCareerStates[] careerBlocks = progressionOrNull.ToBlocks();
                for (int c = 0; c < careerBlocks.Length; c++)
                {
                    for (int p = 0; p < careerBlocks[c].Count; p++)
                    {
                        PlayerCareerStates.RequireProgressionCursorWithinClock(
                            world.CurrentWorldTick,
                            careerBlocks[c].ClubId,
                            careerBlocks[c].Records[p].PlayerId,
                            careerBlocks[c].Lifecycles[p].LastAdvancedWorldDay,
                            "SeasonLoop composition");

                        // M2(b): the sibling check, same walk, same reason a bad cursor is refused
                        // HERE rather than left for a day step to reach it — GrowthProjection now
                        // fails loud on a future-dated anchor (M2(a)), but only once it is stepped.
                        PlayerCareerStates.RequireBirthWorldDayWithinClock(
                            world.CurrentWorldTick,
                            careerBlocks[c].ClubId,
                            careerBlocks[c].Records[p].PlayerId,
                            careerBlocks[c].Lifecycles[p].BirthWorldDay,
                            "SeasonLoop composition");
                    }
                }
            }

            // ERR-030-050 / T2b review: ordinary composition is validation-only. Null/empty stays
            // the explicit legacy/unwired generic state; the Restore entry point performs the one allowed
            // compatibility migration before it calls this constructor. A non-empty set is snapshot-copied
            // and must exactly match this season's stable ClubId universe.
            ClubFinanceEntry[] resolvedFinances = SeasonFinanceCoherence.Normalize(
                season, financesOrNull, nameof(financesOrNull));

            // #31 T1: the save root's cross-blob rule, at the composition boundary too — a loop can be
            // composed from a transfers state and a roster that never met a save file.
            SeasonTransfersCoherence.Require(season, transfersOrNull, resolvedSquads, nameof(transfersOrNull));

            _world = world;
            _state = season;
            Mode = mode;
            _career = careerOrNull;
            _careerSquads = resolvedSquads;

            // Only a store that IS the roster is retained (ERR-028-013): an empty one has nothing for
            // slot 1 to advance, and holding it would make `_progression != null` mean two different
            // things at the two places that read it. Save writes `loop.Progression ?? Empty`, so a
            // loop composed from an empty store still round-trips to the same well-formed zero-club
            // block it was built from.
            _progression = progressionIsRoster ? progressionOrNull : null;
            _finances = resolvedFinances;
            _transfers = transfersOrNull?.Clone();

            // #44 T2. Optional and UNPAIRED, unlike the career/provider pair above: #44 needs no squad
            // provider of its own (it reads the squads the seam already resolved) and no world clock
            // (it has no day step and no cursor — bans are served by fixtures, not by days), so there is
            // no second reference that could disagree with a first. A null state is "discipline is not
            // wired", which is behaviour-identical to before this landing.
            _discipline = disciplineOrNull;
            _disciplineRules = disciplineOrNull == null ? null : new DisciplineRules(disciplineOrNull);

            // The seam is bound here, once, and never reassigned (M16). This guard enforces PRESENCE
            // PAIRING, not object identity (L19 — the two are different claims and this comment
            // previously conflated them): a driver supplied without its companion state is refused,
            // because PlayNextRound gates the whole serve+commit block on _disciplineDriver alone, and a
            // driver running beside a null _discipline would leave the public Discipline property null
            // and the save writing an empty block while #44's per-fixture work still ran — "is
            // discipline wired" would then disagree depending on which of the two fields a caller read
            // (the distinction ERR-030-038/-039 exist over). The reverse direction needs no check: a
            // state supplied with disciplineDriverOrNull == null auto-builds RulesFixtureDisciplineDriver
            // directly from THIS _disciplineRules below, so that pairing holds by construction.
            //
            // What this guard does NOT, and structurally cannot, verify is that a caller-substituted
            // driver (the M16 seam a test uses to force a throw) operates over the SAME DisciplineState
            // instance as disciplineOrNull — IFixtureDisciplineDriver is opaque, so nothing here can
            // inspect what state a supplied implementation wraps. Every test driver in this assembly is
            // constructed over the identical `state` reference also passed as disciplineOrNull (see
            // SeasonLoopDisciplineTests.LoopOver's call sites); that agreement is a convention this
            // guard trusts, not one it enforces. "One answer per object" is therefore true of NULLNESS
            // (wired or not), not of IDENTITY (wired to which state) — a caller that deliberately paired
            // a driver with a different DisciplineState than disciplineOrNull would pass this check and
            // still get two answers.
            if (disciplineDriverOrNull != null && disciplineOrNull == null)
            {
                throw new System.ArgumentException(
                    "A fixture discipline driver needs the DisciplineState it writes: supply "
                    + "disciplineOrNull too, or neither.",
                    nameof(disciplineDriverOrNull));
            }

            _disciplineDriver = _disciplineRules == null
                ? null
                : disciplineDriverOrNull ?? new RulesFixtureDisciplineDriver(_disciplineRules);
        }

        /// <summary>How this loop resolves a round's fixtures (§3.4.1).</summary>
        public RoundResolutionMode Mode { get; }

        /// <summary>The world's current calendar day (<c>WorldStore.CurrentWorldTick</c>).</summary>
        public uint CurrentWorldDay => _world.CurrentWorldTick;

        /// <summary>
        /// The day-advance substrate this loop drives — referenced, not owned (#22 owns its lifecycle).
        /// <para>
        /// <b><c>internal</c>, deliberately.</b> It exists for
        /// <see cref="SeasonSaveManager.Save(SeasonLoop,MatchEngine.MatchEngine,string)"/>, which is in
        /// this assembly and needs the store to snapshot it. Making it public would hand every caller
        /// <c>WorldStore.AdvanceDay()</c>, which bypasses the KD-4 bounds AND the per-day career seams —
        /// and the career then fails loud on the resulting day gap, correctly but a long way from the
        /// call that caused it. The public read of the clock is <see cref="CurrentWorldDay"/>.
        /// </para>
        /// </summary>
        internal WorldStore World => _world;

        /// <summary>True once every round has been played — the caller must run the boundary roll (#30 T3).</summary>
        public bool IsSeasonComplete => _state.Calendar.IsSeasonComplete;

        /// <summary>The index of the round that <see cref="AdvanceAndPlayNextRound"/> would resolve.</summary>
        public int NextRoundIndex => _state.Calendar.NextRoundIndex;

        /// <summary>
        /// The managed club's in-progress match, or <c>null</c> between fixtures (§4.3 / the KD-1
        /// <c>matchPresent</c> flag). Non-null only while a <see cref="RoundResolutionMode.ManagedThroughEngine"/>
        /// or <see cref="RoundResolutionMode.FullEngine"/> fixture is being played, i.e. only inside the
        /// synchronous <see cref="AdvanceAndPlayNextRound"/> call that is ticking it.
        /// <para>
        /// <b>SIM-THREAD ONLY (AR round 5 S-L4)</b> until a seam that can stop the match between ticks exists. The
        /// engine is being advanced by the sim thread at the only moments this is non-null, so a read from
        /// any other thread (the class's THREAD SAFETY note: none) observes a mid-<c>RunTick</c> engine, and
        /// handing it to <see cref="SeasonSaveManager"/> would encode a blob mixing pre- and post-tick state. A
        /// later interactive "watch my match" flow must add that stop-between-ticks seam first; this property is
        /// not it.
        /// </para>
        /// </summary>
        public TacticalDirector.MatchEngine.MatchEngine ActiveMatch => _activeMatch;

        /// <summary>
        /// How many fixtures this loop has resolved through a real <c>MatchEngine</c> rather than the
        /// round-resolution model, across its whole lifetime.
        /// <para>
        /// Session-scoped like <see cref="MatchOutcomes"/> and not serialized. It is the cheapest honest
        /// answer to "did a real match actually run?" without either having to re-run a ~2-minute match
        /// to find out or pin an engine-produced scoreline — which is what the capstone asserts on.
        /// </para>
        /// <para>
        /// <b>Career-scoped, not season-scoped.</b> <see cref="RollToNextSeason"/> deliberately does not
        /// reset it, so from season 2 onward this is a career total. A client wanting "matches watched
        /// this season" must snapshot it at the boundary — <see cref="SeasonRollOutcome"/> is the signal
        /// that the boundary happened — rather than reading this directly.
        /// </para>
        /// </summary>
        public int EnginePlayedFixtures { get; private set; }

        /// <summary>
        /// Every <see cref="MatchResult"/> this loop has emitted, oldest first — the FR-SN-016
        /// match-outcome producer record.
        /// <para>
        /// <b>Session-scoped, deliberately not persisted (ERR-030-013).</b> §4.6 describes
        /// <c>EmitMatchOutcome</c> as recording the result "in <c>SeasonState</c>", but §2.2 and
        /// Appendix B give <see cref="SeasonState"/> no outcome collection, and adding one would be a
        /// <c>SEASON_STATE_FORMAT_VERSION</c> bump carrying a payload with no consumer — #22 ingest does
        /// not exist and FR-SN-017 forbids #30 from creating it. The durable record of what happened is
        /// the league table, which IS serialized; this list is the producer surface #33 will subscribe to
        /// when it lands.
        /// </para>
        /// <para>
        /// It grows for the lifetime of the loop and is never trimmed — 380 entries per 20-club season, so
        /// a long career held in one loop instance accumulates them. Bounded enough not to matter at Stage 2
        /// and deliberately not capped, because silently dropping the oldest outcomes would make the
        /// producer surface lossy right where #33 will want the history.
        /// </para>
        /// <para>
        /// It also spans season boundaries: <see cref="RollToNextSeason"/> does not clear it, and
        /// <see cref="MatchResult"/> carries no season number. <c>WorldDay</c> is non-decreasing but NOT
        /// strictly increasing — every fixture in a round is stamped with that round's single day — so a
        /// consumer separates seasons by bucketing on the boundary days
        /// (<see cref="SeasonRollOutcome.NextFirstFixtureDay"/>) rather than by any field on the result,
        /// and must not treat <c>WorldDay</c> as a unique key.
        /// </para>
        /// </summary>
        public ReadOnlyCollection<MatchResult> MatchOutcomes => _outcomes.AsReadOnly();

        /// <summary>The read-only observation surface for #37 / #38 (FR-SN-033). Reading never mutates.</summary>
        public SeasonViewModel View() => _state.View();

        /// <summary>
        /// The season this loop drives — the <c>season</c> argument
        /// <see cref="SeasonSaveManager.Save"/> needs, and the one #38 binds richer screens to than
        /// <see cref="SeasonViewModel"/> carries.
        /// <para>
        /// Exposing the object does <b>not</b> weaken FR-SN-032: every <see cref="SeasonState"/> mutator is
        /// <c>internal</c> to this assembly, so an outside caller holding this reference can only read.
        /// Inside the assembly the single-writer contract is upheld by this class being the only
        /// production code that touches those mutators.
        /// </para>
        /// </summary>
        public SeasonState State => _state;

        /// <summary>
        /// The #29 training / #41 medical state this loop drives, or <c>null</c> when none is wired.
        /// <para>
        /// The surface a client reads a player's conditioning, focus and fitness through, the surface
        /// the FR-TR-023 focus command is issued on (<c>TrySetFocus</c>), and the surface
        /// <see cref="SeasonSaveManager.Save"/>'s two block arguments come from
        /// (<c>TrainingBlocks()</c> / <c>MedicalBlocks()</c>). Exposed rather than proxied because
        /// every one of those is a read or a command the career state already validates for itself, and
        /// re-declaring them here would put a second copy of each contract on this class.
        /// </para>
        /// </summary>
        public PlayerCareerStates Career => _career;

        /// <summary>
        /// The #44 discipline tally this loop drives, or <c>null</c> when none is wired.
        /// <para>
        /// Read-only from outside: every mutation goes through this loop's own wiring — the fold at
        /// fixture resolution, the serving decrement per played club fixture, the boundary sweep — and
        /// <c>DisciplineState</c>'s own mutators are <c>internal</c> to the discipline assembly, so a
        /// client holding this reference can render a suspension list but cannot forgive one
        /// (FR-DC-022 / §4.5's "MUST NOT let the UI mutate DisciplineState directly").
        /// </para>
        /// <para>The surface <see cref="SeasonSaveManager.Save"/>'s discipline block argument comes from.</para>
        /// </summary>
        public DisciplineState Discipline => _discipline;

        /// <summary>
        /// The #28 career store this loop drives at slot 1, or <c>null</c> when none is wired.
        /// <para>
        /// When non-null this is also <b>the roster authority</b> (KD-4): the provider slots 2 and 4
        /// read through is projected from it, so a client wanting a club's current squad should ask
        /// this rather than the bootstrap it was seeded from. It is the surface
        /// <see cref="SeasonSaveManager.Save(SeasonLoop,MatchEngine.MatchEngine,string)"/> takes the
        /// progression block from, and the surface #31/#38 read
        /// <c>LifecycleView</c> through (FR-PG-023).
        /// </para>
        /// <para>
        /// For READS only (AR round 3 M13; AR round 4 widening; AR round 5 L17): a roster move goes through
        /// <see cref="SubmitTransferBid"/>, never the store directly — EVERY mutator of the store
        /// (<c>AdvanceDay</c>, <c>PrepareSeasonBoundary</c>, <c>CommitSeasonBoundary</c> and <c>MovePlayer</c>;
        /// <c>CanMovePlayer</c> is its read-only predicate) is internal to
        /// <c>TacticalDirector.PlayerProgression</c> and visible only to <c>TacticalDirector.SeasonSave</c> and
        /// the test assemblies through <c>InternalsVisibleTo</c> (ERR-028-028), so a client cannot forge a
        /// roster change that leaves the #29/#41/#30 career rows behind.
        /// </para>
        /// </summary>
        public ProgressionEngine Progression => _progression;

        /// <summary>The career's competition registry, carried across season boundaries.</summary>
        public CompetitionSet Competitions { get; }

        /// <summary>
        /// Returns a detached #40 observer value for one club (FR-FN-003/026). SIM-THREAD ONLY (AR round 4 S4-L5): it reads
        /// the live finance entries, so per the class's THREAD SAFETY note a UI thread must not call it —
        /// the sim thread reads it between rounds and marshals the returned value (or a
        /// <see cref="SeasonViewModel"/> snapshot) across.
        /// </summary>
        public FinancesViewModel FinanceView(int clubId) =>
            SeasonFinanceRuntime.View(_finances, clubId);

        /// <summary>
        /// Returns the club's transfer-spending CEILING for the current season through #40's ledger API
        /// (<c>FinanceLedger.AvailableTransferBudget</c>). It is the ceiling, not the remaining headroom: it
        /// does not subtract #31's committed spend. The headroom a bid is gated against is this value minus
        /// <c>TransfersSnapshot().CommittedSpendThisWindow</c> (AR round 5 S-L5; <c>TransferCommands.SubmitBid</c>
        /// computes exactly that). SIM-THREAD ONLY (AR round 5 S-L4): it reads the live finance entries, so per
        /// the class's THREAD SAFETY note a UI thread must not call it — the sim thread reads it between
        /// rounds and marshals the value across.
        /// </summary>
        /// <exception cref="System.InvalidOperationException">Club finances are not initialized on this loop
        /// (the generic legacy/unwired empty state).</exception>
        /// <exception cref="System.ArgumentOutOfRangeException">No finance entry exists for
        /// <paramref name="clubId"/>.</exception>
        public long AvailableTransferBudget(int clubId) =>
            SeasonFinanceRuntime.AvailableTransferBudget(_finances, clubId);

        /// <summary>Applies one validated #40 ledger transaction to the selected club.</summary>
        /// <exception cref="System.InvalidOperationException">#31 is wired and the line item is
        /// <see cref="FinanceLineItem.TransferFee"/>: transfer fees are posted only by
        /// <see cref="SubmitTransferBid"/>, which also keeps #31's committed-spend counter (KD-2). A second,
        /// spend-blind path for the same money would let a fee bypass the window and budget gates.</exception>
        public void ApplyTransaction(int clubId, in FinanceTransaction transaction)
        {
            if (_transfers != null && transaction.LineItem == FinanceLineItem.TransferFee)
            {
                throw new System.InvalidOperationException(
                    "Transfer fees are posted only through SubmitTransferBid once #31 is wired (KD-2): a direct "
                    + "TransferFee transaction would bypass the window, budget and committed-spend gates.");
            }

            SeasonFinanceRuntime.ApplyTransaction(_finances, clubId, in transaction);
        }

        /// <summary>
        /// A DETACHED copy of the managed club's #31 state — contracts, the active window, committed
        /// spend — for display, or <c>null</c> when #31 is not wired. A copy, because the UI drives #31
        /// only through <see cref="SubmitTransferBid"/> and never mutates its state directly (FR-TX-025).
        /// SIM-THREAD ONLY (AR round 4 S4-L5): the clone is taken from the live state, so a UI thread must not
        /// call it (class THREAD SAFETY note) — the sim thread calls it between rounds and marshals the copy
        /// across, the same way it marshals a <see cref="SeasonViewModel"/>.
        /// </summary>
        public TransfersState TransfersSnapshot() => _transfers?.Clone();

        /// <summary>
        /// The manager's transfer command (#31 FR-TX-025, §7.1 T2): evaluates and, when accepted, commits
        /// one buy or sell for the managed club on today's world day.
        /// <para>
        /// <b>Finance (§7.1 T2's staging seam).</b> The managed club's EXACT live #40 value is copied out,
        /// #31 stages its fee on that copy through <c>FinanceLedger.ApplyTransaction</c> — the canonical
        /// #40 mutation path — and the copy is published back only when the outcome is
        /// <see cref="TransferSubmissionOutcome.Accepted"/>, which #31 returns only after the roster
        /// commit is confirmed. Every other outcome leaves #40 byte-identical. The entry's index is
        /// resolved before the bid, so the publish cannot fail on a lookup after the roster moved.
        /// </para>
        /// <para>
        /// <b>Roster.</b> The production port (<see cref="SeasonTransferRoster"/>) re-homes the player in
        /// the #28 store and moves his #29/#41/#30 rows, all under his unchanged id (ERR-031-005).
        /// </para>
        /// <para>
        /// <b>Sim thread, between rounds.</b> Like every command on this class, a bid must be called on the
        /// sim thread between rounds (see the class's THREAD SAFETY note: none). A transfer re-homes a
        /// player in the very rosters a round's engines are booted from; nothing here can detect a caller
        /// that breaks that contract from another thread, so the contract is the only protection (AR round 3).
        /// </para>
        /// </summary>
        /// <exception cref="System.InvalidOperationException">#31 or #28 is not wired; or club finances are
        /// not initialized on this loop (the generic legacy/unwired empty state — <c>StageFor</c> resolves the
        /// managed club's entry before the bid, AR round 5 S-L2); or a #31 fail-loud
        /// condition — F4 (the command is outside the active window) or the F6 offer-direction mismatch (the
        /// player is not at the club the offer moves him from).</exception>
        /// <exception cref="System.ArgumentOutOfRangeException">A #31 F6 caller-contract violation:
        /// malformed terms (negative fee/wage/id, non-positive length), the managed club or an unknown club
        /// named as counterparty (ERR-031-010), or a player outside the current #27 club universe.</exception>
        public TransferSubmissionOutcome SubmitTransferBid(in Offer offer)
        {
            if (_transfers == null)
            {
                throw new System.InvalidOperationException(
                    "No #31 transfers state is wired on this loop; transfers are a new-game career feature "
                    + "(League.CreateLoop with a progression store) or a restored one.");
            }

            if (_progression == null)
            {
                throw new System.InvalidOperationException(
                    "Transfers re-home players in the #28 store, the roster authority (KD-4); this loop has none.");
            }

            int managed = _state.ManagedClubId;
            ClubFinances.ClubFinances staged = SeasonFinanceRuntime.StageFor(_finances, managed, out int index);
            var commands = new TransferCommands(new SeasonTransferRoster(_progression, _career));
            TransferSubmissionOutcome outcome =
                commands.SubmitBid(in offer, _world.CurrentWorldTick, ref staged, _transfers);
            if (outcome == TransferSubmissionOutcome.Accepted)
            {
                SeasonFinanceRuntime.ReplaceStaged(_finances, index, managed, in staged);
            }

            return outcome;
        }

        /// <summary>Read-only #31 bid diagnosis against live roster/window state. SIM-THREAD ONLY (ERR-030-059).</summary>
        public TransferBidIssue DiagnoseTransferBid(in Offer offer)
        {
            if (_transfers == null || _progression == null)
                throw new System.InvalidOperationException("Transfers are not wired on this loop.");
            return new TransferCommands(new SeasonTransferRoster(_progression, _career))
                .Diagnose(in offer, _world.CurrentWorldTick, _transfers);
        }

        /// <summary>Read-only owner transfer headroom for a club. SIM-THREAD ONLY (ERR-030-059).</summary>
        public long RemainingTransferBudget(int clubId)
        {
            ClubFinances.ClubFinances finances = SeasonFinanceRuntime.StageFor(_finances, clubId, out int _);
            return TransferCommands.RemainingTransferBudget(in finances,
                _transfers != null && _transfers.ManagedClubId == clubId ? _transfers : null);
        }

        /// <summary>
        /// A value-copy snapshot of the live #40 entries for the save root. The clone prevents a save
        /// consumer from becoming a second mutation owner.
        /// </summary>
        internal ClubFinanceEntry[] FinanceEntriesForSave() => (ClubFinanceEntry[])_finances.Clone();

        /// <summary>
        /// The carried #31 state for the save root, or null when #31 is not wired. Internal: the codec only
        /// reads it, and a public accessor would hand every caller a second writer of #31 state (the UI must
        /// go through #31's command seam, FR-TX-025).
        /// </summary>
        internal TransfersState TransfersForSave() => _transfers;

        /// <summary>
        /// Advances the world one calendar day at a time, in the KD-2 fixed order, until the clock sits ON
        /// the next unplayed round's fixture day (§3.3 / FR-SN-010). Returns the number of days advanced —
        /// zero if the clock is already there.
        /// <para>
        /// <b>The fixture day's OWN day steps have not run when this returns</b> — the loop stops as soon
        /// as the clock reaches the target, so the last tick executed is the one for <c>targetDay − 1</c>.
        /// They run at the top of <see cref="AdvanceAndPlayNextRound"/>, pre-round (ERR-030-027), so a
        /// round resolves against matchday-morning career state; the next day-advance's re-run of the
        /// same day is a cursor no-op. See <see cref="RunWorldTickInFixedOrder"/>.
        /// </para>
        /// </summary>
        /// <exception cref="System.InvalidOperationException">The season is complete, so there is no next
        /// fixture day; run the boundary roll first (F5).</exception>
        public int AdvanceToNextFixtureDay()
        {
            uint targetDay = _state.Calendar.NextFixtureDay();   // throws when complete (F5)

            int advanced = 0;
            while (_world.CurrentWorldTick < targetDay)
            {
                RunWorldTickInFixedOrder(ClubFinancesConstants.DeepRevenueEnabled);
                advanced++;
            }

            return advanced;
        }

        /// <summary>
        /// Advances the world exactly <paramref name="days"/> calendar days in the KD-2 fixed order,
        /// regardless of where the next fixture falls — the "skip ahead a bit" surface a client needs
        /// between fixtures, and what makes a mid-sequence save (FR-SN-024) expressible in a test.
        /// </summary>
        /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="days"/> is negative.</exception>
        /// <exception cref="System.InvalidOperationException">The advance would carry the clock past the
        /// day the season's next round is playable on — the pending round's fixture day mid-season, or
        /// the day the NEXT season would open once this one is complete. Either would violate the KD-4
        /// invariant (FR-SN-011).</exception>
        public void AdvanceDays(int days)
            => AdvanceDaysCore(days, ClubFinancesConstants.DeepRevenueEnabled);

        /// <summary>Test-only parameter seam into the same guarded daily command; stores no gate override.</summary>
        internal void TestOnly_AdvanceDays(int days, bool deepRevenueEnabled)
            => AdvanceDaysCore(days, deepRevenueEnabled);

        private void AdvanceDaysCore(int days, bool deepRevenueEnabled)
        {
            if (days < 0)
            {
                throw new System.ArgumentOutOfRangeException(
                    nameof(days), days, "days must be non-negative.");
            }

            ulong endDay = (ulong)_world.CurrentWorldTick + (ulong)days;

            if (!_state.Calendar.IsSeasonComplete)
            {
                uint targetDay = _state.Calendar.NextFixtureDay();
                if (endDay > targetDay)
                {
                    throw new System.InvalidOperationException(
                        $"Advancing {days} days from world-day {_world.CurrentWorldTick} would reach "
                        + $"{endDay}, past the pending round's fixture day {targetDay} — the KD-4 cursor "
                        + "invariant (FR-SN-011). Play the round first.");
                }
            }
            else
            {
                // The same invariant, on the far side of the boundary. RollToNextSeason derives the new
                // calendar purely from the old one (KD-6), so the day the next season opens is already
                // determined the moment this one ends — and the roll refuses to install a calendar that
                // opens in the past. Without this bound a client walking the close season one day at a
                // time can step past that day and reach a state with NO way forward: the season cannot be
                // played (it is complete) and cannot be rolled (the derived calendar is now behind the
                // clock), the world clock only moves forward, and the stuck state saves and reloads
                // cleanly. Refusing the step that would cause it fails loud at the mistake instead.
                uint openingDay = NextSeasonCalendar().NextFixtureDay();
                if (endDay > openingDay)
                {
                    throw new System.InvalidOperationException(
                        $"Advancing {days} days from world-day {_world.CurrentWorldTick} would reach "
                        + $"{endDay}, past the day the next season opens ({openingDay}) — and a roll can "
                        + "no longer install that calendar, leaving the career unable to progress "
                        + "(FR-SN-011). Call RollToNextSeason() first, then advance.");
                }
            }

            for (int i = 0; i < days; i++)
            {
                RunWorldTickInFixedOrder(deepRevenueEnabled);
            }
        }

        /// <summary>
        /// Resolves <b>every</b> fixture of the round at the cursor, applies all their results to the
        /// table, emits one match-outcome per fixture, and advances the cursor by one round
        /// (§3.4 / FR-SN-012). Returns the results in resolution order.
        /// <para>
        /// Resolving a strict subset is forbidden and structurally impossible here: the whole round is
        /// resolved in one call, because leaving a club without a result for a round it had a fixture in
        /// makes the table undefined for that club (the KD-9 finding).
        /// </para>
        /// <para>
        /// <b>Order-independent.</b> The managed fixture consumes its own engine's RNG streams and every
        /// other fixture draws by KEY rather than cursor position (<see cref="RoundResolutionModel"/>), so
        /// permuting the resolution order yields the byte-identical final table (§3.4.1 / T-SN-CAL-003c).
        /// </para>
        /// </summary>
        /// <param name="squads">Resolves a <c>ClubId</c> to its roster. A <see cref="League"/> is one
        /// (league-bootstrap KD-9). Needed for EVERY club in the round, not just the managed one: the
        /// quick-sim's rating is the starting-XI mean of the squad each club would field.</param>
        /// <exception cref="System.ArgumentNullException"><paramref name="squads"/> is null.</exception>
        /// <exception cref="System.InvalidOperationException">The cursor is past the last round, or the
        /// round at the cursor has no unplayed fixtures (F5) — the caller must run the boundary roll.</exception>
        /// <exception cref="System.ArgumentException">A club in the round cannot be resolved to a squad
        /// (F6) — the #27 <see cref="ISquadProvider"/> fail-loud contract; or a career is wired and
        /// <paramref name="squads"/> is not the provider it was bound to.</exception>
        /// <remarks>
        /// With a career wired, matchday's own career day-steps (slots 2 and 4) run HERE, before the
        /// round is resolved — so a player whose recovery expires on matchday is available for it, and
        /// the availability filter reads matchday-morning state, not yesterday's (ERR-030-027, closing
        /// the half of ERR-030-026 deferred to the balance pass). The step is idempotent per day, so
        /// the re-run inside the next day-advance's <see cref="RunWorldTickInFixedOrder"/> is a no-op
        /// over the cursors.
        /// </remarks>
        public MatchResult[] AdvanceAndPlayNextRound() => AdvanceAndPlayNextRound(CancellationToken.None);

        /// <summary>Resolves the whole round using the loop's owned squads, with cooperative shutdown checkpoints.</summary>
        /// <param name="cancellation">The host's shutdown token. The caller must discard this loop if cancelled,
        /// because daily steps and earlier fixtures may already have changed its state.</param>
        /// <exception cref="System.OperationCanceledException">Cancellation was observed. Discard this loop without saving it.</exception>
        public MatchResult[] AdvanceAndPlayNextRound(CancellationToken cancellation)
        {
            // The reachable entry point for a loop that owns its provider (ERR-028-010). When #28 is
            // wired the constructor PROJECTS the provider from the progression store and keeps it
            // private, so the ISquadProvider overload below — which demands reference-equality with
            // that instance — could not be satisfied by any caller: the store's projection was not
            // exposed anywhere, and constructing an equivalent one is a different object. The headline
            // configuration of the #28 landing could therefore advance days and save, and never play a
            // round. Resolving through the loop's own provider also removes the older hazard the
            // overload guards against by hand: there is no second provider to disagree with.
            if (_careerSquads == null)
            {
                throw new System.InvalidOperationException(
                    "This loop owns no squad provider, so it cannot resolve a round on its own. Use "
                    + "AdvanceAndPlayNextRound(ISquadProvider) — the careerless path, where the caller "
                    + "supplies the rosters.");
            }

            return PlayNextRound(_careerSquads, cancellation);
        }

        /// <summary>
        /// The careerless / caller-supplied-provider path. When the loop owns a provider (a career, or
        /// #28's projection) prefer the no-argument overload: this one exists for a loop that has no
        /// provider of its own, and it still refuses a provider that disagrees with a wired career.
        /// </summary>
        /// <param name="squads">The rosters this round resolves against.</param>
        public MatchResult[] AdvanceAndPlayNextRound(ISquadProvider squads)
        {
            if (squads == null)
            {
                throw new System.ArgumentNullException(nameof(squads));
            }

            // A wired career reads attributes and availability out of the provider it was constructed
            // with, while this method resolves squads out of the one it is handed. Two different
            // providers would train one league and play another, and every symptom of that would be a
            // plausible-looking result rather than a crash — so require the same object, which for the
            // one caller that matters (a League, which IS the provider) is free.
            // Keyed on the PROVIDER, not on the career (ERR-028-015). Until #28 landed, the pairing
            // rule made `_careerSquads != null` and `_career != null` a biconditional, so keying this
            // on the career was equivalent and nothing distinguished them. ERR-028-013 broke that
            // equivalence deliberately — a populated progression store now composes WITHOUT #29/#41
            // career state — and this gate was left keyed on the half that had stopped covering the
            // case: a progression-only loop skipped it entirely, so a caller could hand in the day-0
            // bootstrap and have the round resolved against attributes the store had already grown
            // away from. That is precisely the divergence ERR-028-010's second half installed this
            // gate to prevent, reopened by the relaxation one commit later. The authority is whatever
            // the loop OWNS, whichever subsystem put it there.
            if (_careerSquads != null && !ReferenceEquals(squads, _careerSquads))
            {
                throw new System.ArgumentException(
                    "This loop owns the ISquadProvider its state is keyed to — a wired career's "
                    + "training and medical state, a #28 store's roster, or both. Pass that same "
                    + "provider, or prefer the no-argument overload, which resolves through it. A "
                    + "different provider would resolve the round against rosters this loop's state "
                    + "does not describe.",
                    nameof(squads));
            }

            return PlayNextRound(squads, CancellationToken.None);
        }

        // The one body both overloads run. Extracted rather than duplicated: two copies of a
        // twelve-guard round resolution is the parallel-surface defect this repo keeps filing.
        private MatchResult[] PlayNextRound(ISquadProvider squads, CancellationToken cancellation)
        {
            if (_state.Calendar.IsSeasonComplete)
            {
                throw new System.InvalidOperationException(
                    "The season is complete; there is no round to play. Run the boundary roll first (F5).");
            }

            int round = _state.Calendar.NextRoundIndex;
            int[] indices = _state.UnplayedFixtureIndicesInRound(round);
            if (indices.Length == 0)
            {
                throw new System.InvalidOperationException(
                    $"Round {round} has no unplayed fixtures (F5).");
            }

            // §3.3's contract is "the cursor is now AT the fixture day; the caller runs
            // AdvanceAndPlayNextRound" — so playing a round the clock has not reached yet is a caller
            // error, and a silent one: every result would be stamped with a WorldDay that is not the
            // fixture's day, and a client could skip the day-advance for a whole career and still get a
            // plausible-looking table. The KD-4 invariant only bounds this from one side (targetDay >=
            // today), which is why it needs its own gate rather than being implied.
            uint fixtureDay = _state.Calendar.DayOfRound(round);
            if (_world.CurrentWorldTick != fixtureDay)
            {
                throw new System.InvalidOperationException(
                    $"Round {round} is played on world-day {fixtureDay} but the world is on day "
                    + $"{_world.CurrentWorldTick}. Call AdvanceToNextFixtureDay() first (§3.3).");
            }

            uint worldDay = _world.CurrentWorldTick;

            // M17: the #44 [GT] guards, once, for the WHOLE round — with the other guards, before
            // anything is written. fold.Commit validates them too (it is this type's contract), but it
            // runs AFTER MarkFixturePlayed by design (M6, ERR-030-037), and a throw there is not a
            // recoverable retry: the fixture is already marked played, so UnplayedFixtureIndicesInRound
            // skips it forever — its whole card list gone (M13 made the commit all-or-nothing, so it is
            // the whole fixture's, not a suffix), and once every fixture in the round has been marked
            // this way PlayNextRound throws "no unplayed fixtures (F5)" permanently, AdvanceCursorOneRound
            // is never reached, IsSeasonComplete stays false and RollToNextSeason refuses. A career that
            // saves and reloads cleanly and can never progress again.
            //
            // A bad [GT] is a property of the CONFIG, not of a fixture: identical for every fixture in
            // the round and knowable before the first one is touched. Asking here costs four integer
            // comparisons per round and makes the config cause of that wedge unreachable, leaving M6's
            // ordering untouched. Gated on discipline being wired, so a pre-#44 loop is unchanged.
            //
            // M22: routed through the IFixtureDisciplineDriver seam rather than calling the static
            // CardLedgerFold.RequireCommittableConfig() directly. A direct static call here is round
            // 3's own M12 defect recurring in the same method: nothing in this process can bind a bad
            // DisciplineConstants value (they are public static readonly, resolved once at their
            // non-negative defaults), so no test can drive the static form through a failing config —
            // deleting this call left the whole tree green. Routing it through the driver lets a test
            // substitute an implementation whose RequireCommittableConfig() throws, proving the call is
            // both reached and reached BEFORE RunCareerDaySteps/the fixture loop below
            // (SeasonLoopDisciplineTests.RequireCommittableConfigDriver_RunsBeforeAnyFixtureIsResolved).
            cancellation.ThrowIfCancellationRequested();
            if (_disciplineDriver != null)
            {
                _disciplineDriver.RequireCommittableConfig();
                if (Mode != RoundResolutionMode.FullEngine)
                {
                    _disciplineDriver.RequireQuickSimCardProbabilities();
                }
            }

            // ERR-030-027: the fixture day's own career day-steps run BEFORE the round, in the same
            // KD-2 slot order, over the WHOLE career — not just the round's clubs, or clubs without a
            // fixture today would desynchronise from those with one. This is what makes the recovery
            // countdown land on the correct side of the round (a player who served his time plays
            // today), and it puts the occurrence draw on matchday MORNING: a player drawn injured now
            // is filtered by SelectAvailable below, which is a training-ground knock before kickoff,
            // not a match injury — match load reaches the draw through the FR-MD-010 appearance
            // window, which never contains today. Runs after every guard above so a refused call
            // cannot advance a cursor.
            RunCareerDaySteps(worldDay);

            var results = new MatchResult[indices.Length];

            for (int i = 0; i < indices.Length; i++)
            {
                cancellation.ThrowIfCancellationRequested();
                Fixture fixture = _state.FixtureAt(indices[i]);
                MatchResult result = ResolveFixture(
                    in fixture, squads, worldDay, cancellation,
                    out int[] homeXi, out int[] awayXi,
                    out int[] homeRosterIds, out int[] awayRosterIds, out CardLedgerFold fold);

                // ERR-041-010(b): the appearance record, written from the XIs the RESOLUTION ITSELF
                // fielded — ResolveFixture hands back the ids it derived at its own filter+configure
                // site (AR pass 2: a second SelectAvailable walk here was an unenforced agreement with
                // the engine's configuration, of exactly the documented-not-structural class this file
                // refuses elsewhere). Null XIs = no career wired = nothing to record. Placed BEFORE
                // the pinned apply/emit/mark sequence (AR pass 1): it is the only fallible call placed
                // BEFORE MarkFixturePlayed in this block (M6, ERR-030-037 — the #44 serve+commit pair
                // below is ALSO fallible, and is deliberately placed AFTER MarkFixturePlayed instead,
                // see that comment), and a throw here would strand the round — the fixture skipped by
                // the unplayed-index filter on retry, the cursor never advancing, the season
                // unrecoverable. The pair form (AR pass 3) validates BOTH clubs before writing EITHER,
                // so a refused away side no longer leaves the home XI carrying an appearance for a
                // fixture that was never applied.
                if (_career != null)
                {
                    _career.RecordFixtureAppearances(
                        fixture.HomeClubId, homeXi, fixture.AwayClubId, awayXi, worldDay);
                }

                // FR-SN-013's pinned order, for every fixture: (1) table, (2) event, then mark played.
                _state.ApplyResult(in result);
                EmitMatchOutcome(in result);
                _state.MarkFixturePlayed(indices[i]);

                // #44 T2 (FR-DC-011): one ban-serving decrement per club per PLAYED fixture, on BOTH
                // resolution paths — ResolveFixture has already branched and returned, so this single
                // site covers the engine and the quick-sim alike. Deliberately NOT gated on _career:
                // a ban is served by the club playing, which has nothing to do with whether training
                // and medical state is wired.
                //
                // M6 (ERR-030-037): placed AFTER MarkFixturePlayed, deliberately. fold.Commit IS
                // fallible under a bound config (DisciplineRules.AddYellow throws below
                // YellowAccumulationThreshold < 1; RequireBanLength throws on a negative [GT] ban
                // length). OnClubFixturePlayed itself is NOT (L9, EXTENDED at M1/ERR-030-040): it
                // reads no [GT], and it has THREE guards — clubId < 0 (F2), fieldedPlayerIds == null
                // (ERR-044-003 stage 1) and clubPlayerIds == null (ERR-044-014) — none of which can
                // fire on this path. clubId < 0 is a caller-contract bug no real fixture can trigger,
                // same as before. Both null guards are excluded structurally, not by caller
                // discipline: homeXi/awayXi are FieldedXi's output, which is non-null exactly when
                // _career != null || _disciplineDriver != null, and homeRosterIds/awayRosterIds are
                // RosterIds' output, which is non-null exactly when _disciplineDriver != null — the
                // SAME condition this whole block already runs under (`if (_disciplineDriver != null)`,
                // above). So whenever this call is reached, neither array it is fed can be null. This
                // is a distant invariant, not a local one: narrowing FieldedXi's or RosterIds' gate,
                // adding a third consumer, or a resolution mode whose XI derivation differs would each
                // be enough to break it, and a post-mark
                // ArgumentNullException here strands the round exactly as M17 describes below for
                // fold.Commit. Placed BEFORE MarkFixturePlayed (as this block did before M6), a throw
                // from fold.Commit here left the fixture UNPLAYED with both clubs' bans already
                // decremented; a caller retrying AdvanceAndPlayNextRound would then replay the SAME
                // fixture — the unplayed-index filter would not exclude it — and decrement every
                // outstanding ban in the league a SECOND time, silently. Now the fixture is already
                // marked played by the time this can throw, so the filter on retry skips it and
                // nothing double-serves — the property locked by SeasonLoopDisciplineTests' M12 test
                // below, independently of whether fold.Commit happens to be fallible today.
                //
                // M17 — what M6 COSTS, stated honestly (this comment previously claimed "nothing is
                // lost by running the pair last", which is false, and the same method's appearance-
                // record comment ~25 lines above names this very outcome as the reason a fallible call
                // must sit before the mark). A throw here is unrecoverable in the other direction: the
                // fixture is already played, so the retry skips it and its whole card list is gone
                // (M13 made the commit all-or-nothing, so it is the whole fixture's), and if every
                // fixture in the round throws this way the round is stranded permanently — F5 on every
                // retry, the cursor never advancing, the season unrollable. The two hazards are not
                // symmetric and neither ordering escapes both: before the mark, a config throw
                // double-serves the league on retry; after it, a config throw strands the round. M6
                // keeps the ordering and REMOVES THE CAUSE instead — CardLedgerFold.RequireCommittable-
                // Config runs at the top of this method, before any fixture is touched, so the config
                // that could throw here is refused while nothing has been written at all.
                //
                // ERR-044-003 stage 1: each club's serving takes the eleven IT fielded — the same
                // arrays the appearance record above consumes, derived once at the filter+configure
                // site. A ban is served by the club playing without the banned player, and #30 §2.3
                // F9's back-fill can field him in extremis; before this, that appearance also served
                // his ban, so it cost him nothing. FieldedXi's gate is the union of both consumers,
                // so these are non-null exactly when _disciplineDriver is.
                //
                // ERR-044-014: and each club's serving also takes the club's ROSTER, derived at the
                // same site from the UNFILTERED squad — the one the filter itself walks, before any
                // removal. #44 used to answer "is this player at this club?" by dividing his id by
                // CLUB_SQUAD_SIZE, a second notion of membership beside the roster walk its own
                // removal half performs; the two agree only while #27's packing holds. The roster
                // must be the unfiltered one, since every id whose ban is being served is precisely
                // an id the filter has removed. RosterIds' gate is _disciplineDriver alone — this
                // block's own condition — so these are non-null exactly when they are read.
                if (_disciplineDriver != null)
                {
                    _disciplineDriver.OnClubFixturePlayed(fixture.HomeClubId, homeRosterIds, homeXi);
                    _disciplineDriver.OnClubFixturePlayed(fixture.AwayClubId, awayRosterIds, awayXi);

                    // ...and ONLY THEN this fixture's own cards (FR-DC-010). The order is the whole
                    // off-by-one contract and it is easy to get backwards: committing first would let
                    // a player sent off in fixture N serve one match of his ban DURING the match he was
                    // dismissed in, so a two-match red would cost him one. Serving decrements the bans
                    // that were outstanding at kickoff; the fold adds the ones he earned after it.
                    _disciplineDriver.CommitFixtureCards(fold);
                }

                results[i] = result;
            }

            cancellation.ThrowIfCancellationRequested();
            _state.AdvanceCursorOneRound();
            return results;
        }

        /// <summary>
        /// The season-boundary roll (§3.5 / FR-SN-029): finalize the table, evaluate the board, derive
        /// the next season's seed, regenerate its schedule and calendar, and reset. Returns what the
        /// board decided and what the new season starts from.
        /// <para>
        /// <b>KD-6 — one restartable transform.</b> The result is a pure function of the persisted
        /// career state — the prior <see cref="SeasonState"/>, the world clock and seed, and the staged
        /// subsystem blocks (#40 finances, the #28 store, the #29/#41 career, #31 transfers): the next
        /// seed derives from the current seed and season number, the schedule from that seed, and the
        /// calendar by shifting THIS season's round spacing forward by one season-length plus the
        /// close-season break. Nothing is drawn from a cursor and nothing reads the wall clock, so a save
        /// taken either side of this call restores to the same continuation, and rolling twice from the
        /// same prior state yields the same next state. The world clock enters only as the boundary's
        /// "today": #28's regen construction day (clock − 1) and the open day of #31's next window — the
        /// window's CLOSE is anchored to the next calendar's opening fixture day (ERR-031-011), so how
        /// long a client lingers in the close season before rolling changes only the day transfers open.
        /// </para>
        /// <para>
        /// <b>Ordering is load-bearing.</b> Everything is computed and validated before anything is
        /// written, and the one write that can fail (<c>BeginNextSeason</c>, which re-applies the
        /// constructor's club-set and calendar-coverage gates) runs BEFORE the non-throwing installs.
        /// #40 follows the same discipline: settlement is COMPUTED at step (b') from the final table,
        /// but its staged values are installed only after <c>BeginNextSeason</c> succeeds. A refused roll
        /// therefore leaves season, board and finances untouched (ERR-030-051).
        /// </para>
        /// <para>
        /// <b>Insertion points (FR-SN-031).</b> (a') #43's promotion/relegation transform remains a
        /// declared empty position. (b') #40's finance settlement is LIVE: it follows (a') and precedes
        /// (c) regeneration so budgets are derived from the completed season/post-promotion division.
        /// (d) #28's season boundary is LIVE (ERR-028-025): retiree removal + 1:1 regen, STAGED at (d)
        /// and installed after (e) like (b'). (d″) #31's boundary is LIVE (ERR-030-056): contract aging,
        /// the retiree/regen contract lockstep, the committed-spend reset and the next summer window
        /// (ERR-031-011), STAGED after (d′) and installed after (e) the same way.
        /// </para>
        /// <para>
        /// <b>Determinism across a save.</b> The regen stream is boundary-scoped — seeded from the world
        /// seed and the completed season number, both persisted — so the KD-6 property above extends to
        /// the roster: a save taken before this call reproduces the same regens.
        /// </para>
        /// <para>
        /// <b>(d′) the FR-TR-025 / FR-MD-025 roster reconciliation is LIVE, and split in two.</b> It
        /// reads the PLANNED rosters at (d′) — after #28's churn — but installs only after
        /// (e)'s commits, because <c>BeginNextSeason</c> is the one write here that can fail and a
        /// career reconciled against a season that never began is the same half-rolled state the
        /// ordering above exists to prevent. Staging throws where the sync throws; installing cannot.
        /// </para>
        /// </summary>
        /// <exception cref="System.InvalidOperationException">
        /// The season is not over (F5 — rounds remain, or a fixture in a resolved round was never
        /// played), or the world clock has already passed the day the new season would open on, which
        /// would install a state violating the KD-4 cursor invariant (FR-SN-011); or the final fixture
        /// day has not been completed through day advancement (ERR-030-053). Also thrown while staging
        /// (AR round 5 S-L2): the (b') finance settlement when club finances are not initialized on this
        /// loop (<c>SeasonFinanceRuntime.PrepareSettlement</c> — the generic legacy/unwired empty state);
        /// and #28's <c>PrepareSeasonBoundary</c> when the PlayerId cursor is exhausted or a generated regen
        /// carries a value the save path would refuse.
        /// </exception>
        /// <exception cref="System.ArgumentException">
        /// The roll can refuse while staging, before anything is written (AR rounds 3-5), and a refused roll
        /// leaves season, board, finances, rosters and contracts untouched. All are integration defects —
        /// #28's boundary plan and the production calendar never produce them. (d′)
        /// (<c>PlayerCareerStates.PrepareRosterSync</c>) refuses a held club the roster provider cannot
        /// resolve, a squad listing a <c>PlayerId</c> twice, and a planned roster that puts one id in two
        /// clubs; (e) <c>SeasonState.BeginNextSeason</c> validates before it mutates and refuses a
        /// next-season schedule whose fixture count differs, that names a club outside the season's club
        /// set, or that spans more rounds than its calendar maps (or a calendar mapping none). (d″)
        /// (<c>TransfersState.PrepareSeasonBoundary</c>) refuses four ways: an arriving managed regen already
        /// holds a contract, an arriving regen is also retired this boundary, an arriving id is listed twice,
        /// or the aged contracts plus the arrivals would exceed <c>CLUB_SQUAD_SIZE</c>. #28's
        /// <c>PrepareSeasonBoundary</c> refuses a <c>worldDay</c> outside the span the carried players'
        /// progression cursors occupy (AR round 4 L16: the regen anchor MUST sit on the cursor day).
        /// </exception>
        /// <exception cref="System.ArgumentOutOfRangeException">
        /// <c>TransferWindow.SummerWindowFor</c> cannot derive the next window: its close would run past
        /// <c>uint.MaxValue</c> (or the opening fixture day precedes the roll day, which the KD-4 refusal
        /// above already excludes).
        /// </exception>
        public SeasonRollOutcome RollToNextSeason()
        {
            if (!_state.Calendar.IsSeasonComplete)
            {
                throw new System.InvalidOperationException(
                    $"The season is not complete — round {_state.Calendar.NextRoundIndex} of "
                    + $"{_state.Calendar.RoundCount} is still pending. Play every round before rolling (F5).");
            }

            RequireEveryFixturePlayed();

            // The last round closes its fixtures, not its world day. Slot 11a must still account for
            // that day against this season before settlement resets its revenue accumulator. Refuse
            // before any boundary writes; AdvanceDays owns completion and its persisted clock cursor.
            uint finalFixtureDay = _state.Calendar.DayOfRound(_state.Calendar.RoundCount - 1);
            if (_world.CurrentWorldTick <= finalFixtureDay)
            {
                throw new System.InvalidOperationException(
                    "Complete the final fixture day with AdvanceDays(1) before rolling to the next "
                    + "season; daily finance accounting must precede settlement (ERR-030-053).");
            }

            // ── (a) finalize ────────────────────────────────────────────────────────────────────
            // The table is already final; what the roll needs from it is the managed club's position.
            int finalPosition = _state.PositionOf(_state.ManagedClubId);

            // ── (b) board pass/fail + job security ──────────────────────────────────────────────
            // The board owns the rule; this step asks it for a verdict rather than re-deriving one, so
            // the reported ObjectiveMet and the job-security consequence cannot drift apart.
            BoardState board = _state.Board;
            int target = board.Objective.TargetPositionOrBetter;
            bool objectiveMet = board.Objective.IsMetBy(finalPosition);
            int securityBefore = board.JobSecurityPerMille;
            BoardState evaluated = board.EvaluateAtSeasonEnd(finalPosition);
            int securityAfter = evaluated.JobSecurityPerMille;

            // ── (a') #43 promotion/relegation inserts HERE (FR-SN-031) — empty at Stage 2. ──────
            // ── (b') #40 finance settlement — LIVE (T2b / ERR-030-051). ─────────────────────────
            // Stage the COMPLETE finance result here, before regeneration, but do not install it yet.
            // BeginNextSeason below is still the roll's fallible commit; mutating _finances before it
            // would leave a refused roll with next-season budgets beside the old season table.
            ClubFinanceEntry[] settledFinances =
                SeasonFinanceRuntime.PrepareSettlement(_state, _finances);

            // ── (c) regenerate ──────────────────────────────────────────────────────────────────
            ulong nextSeed = DeriveNextSeasonSeed(_state.Seed, _state.SeasonNumber);
            Fixture[] nextFixtures = FixtureScheduler.Generate(ClubIdsAscending(), nextSeed);
            SeasonCalendar nextCalendar = NextSeasonCalendar();

            // The KD-4 invariant is the one thing the roll cannot establish on its own: the calendar is
            // derived purely from the old one, so a client that advanced the world deep into the close
            // season before rolling would get a schedule that opens in the past. Refusing here beats
            // installing it and having SeasonLoop's own constructor reject the season on the next load.
            if (!nextCalendar.SatisfiesCursorInvariant(_world.CurrentWorldTick))
            {
                throw new System.InvalidOperationException(
                    $"The next season would open on world-day {nextCalendar.NextFixtureDay()} but the "
                    + $"world is already on day {_world.CurrentWorldTick} — that violates the KD-4 cursor "
                    + "invariant (FR-SN-011). Roll at the end of the season, then advance the world.");
            }

            // ── (d) #28 season boundary — LIVE (ERR-028-025): STAGED here, installed after (e). ──
            // Retiree removal + 1:1 regen in the retiree's position (ERR-028-024) with fresh ids from
            // NextPlayerId. PrepareSeasonBoundary writes nothing; the regen stream is boundary-scoped,
            // seeded from (world seed, the season being completed), so it needs no persisted cursor and
            // a save taken before this roll reproduces it. Regens are constructed on the last LIVED day
            // (clock − 1), where every carried player's cursor sits; ERR-030-053 guarantees the clock is
            // past the final fixture day, so the subtraction cannot wrap.
            SeasonBoundaryPlan boundary = null;
            if (_progression != null)
            {
                boundary = _progression.PrepareSeasonBoundary(
                    _world.WorldSeed, _state.SeasonNumber, _world.CurrentWorldTick - 1u);
            }

            // (d′) the FR-TR-025 / FR-MD-025 roster-membership handoff, STAGED here and installed
            // below. #28's regens and retirements are the roster change, so the reconciliation reads
            // the PLANNED rosters — the store itself is not mutated until (d) is committed, so reading
            // the live provider here would reconcile against the pre-boundary roster and then install
            // a career that disagrees with the committed one. It must not WRITE here either:
            // BeginNextSeason is the one commit in this method that can fail, and a career reconciled
            // against a season that never began is exactly the half-rolled state this method's
            // ordering exists to prevent. Staging is pure and throws where the sync throws; installing
            // cannot fail.
            PlayerCareerStates.RosterSyncPlan rosterSync = default;
            if (_career != null)
            {
                rosterSync = _career.PrepareRosterSync(
                    boundary == null ? _careerSquads : new PlannedSquads(boundary));
            }

            // (d″) #31's boundary (FR-TX-028 / §3.7, ERR-030-056), STAGED here and installed below like
            // (b′)/(d)/(d′): every managed contract ages one season (a contract that would reach 0 is
            // removed); the retirees' contracts leave with them and each regen joining the MANAGED club is
            // seeded the genesis terms (G14 lockstep with #28); committed spend resets; the next summer
            // window opens on the roll day and closes SummerWindowInSeasonDays into the next season,
            // counted from nextCalendar's opening fixture day (ERR-031-011) — so the close does not depend
            // on when the client rolls; only the open day (the day the season begins) does. Pure — builds
            // a new state, writes nothing.
            TransfersState nextTransfers = null;
            if (_transfers != null)
            {
                nextTransfers = _transfers.PrepareSeasonBoundary(
                    boundary == null ? System.Array.Empty<int>() : RetiredFrom(boundary),
                    boundary == null ? System.Array.Empty<int>() : ArrivalsAt(boundary, _transfers.ManagedClubId),
                    TransferWindow.SummerWindowFor(_world.CurrentWorldTick, nextCalendar.DayOfRound(0)));
            }

            // ── (e) commit: schedule + table + season number + seed, then the board verdict ─────
            int completedSeasonNumber = _state.SeasonNumber;
            _state.BeginNextSeason(nextSeed, nextFixtures, nextCalendar);

            // Cannot throw: EvaluateAtSeasonEnd returns an already-validated BoardState.
            _state.SetBoard(evaluated);

            // ERR-030-051: the b' values were calculated from the FINAL table before (c), but become
            // live only now, after the roll's final fallible write. Length and ordering are unchanged,
            // so this copy cannot create/remove a club and cannot throw after composition validation.
            System.Array.Copy(settledFinances, _finances, settledFinances.Length);

            // (d) installs here, after the final write that could have refused the roll. Cannot fail:
            // nothing has mutated the store since PrepareSeasonBoundary (its generation check is the
            // proof), and the store instance is kept, so ProgressionSquads sees the new roster.
            if (boundary != null)
            {
                _progression.CommitSeasonBoundary(boundary);
            }

            // The staged reconciliation installs next, against the roster (d) just installed. The
            // returned churn count is deliberately dropped: what a caller wants to know about a
            // boundary is which players the career now carries, which is readable off Career itself —
            // a count would be a second, weaker answer to the same question.
            if (_career != null)
            {
                _career.CommitRosterSync(in rosterSync);
            }

            // (d″) installs: a reference swap, so it cannot fail.
            if (nextTransfers != null)
            {
                _transfers = nextTransfers;
            }

            // FR-DC-013's retirement drop, delivered here at last (the M11 gap). A retiree's tally and
            // any unserved ban leave with him; nothing can inherit them, because a regen takes a FRESH
            // id from NextPlayerId (FR-PG-011) rather than the retiree's slot. A TRANSFER needs no #44
            // counterpart: PlayerIds are stable across a re-home (ERR-031-005), so a tally follows its
            // player by construction and MigratePlayerId has no caller by design. (The #29/#41/#30 rows do
            // move on a transfer — PlayerCareerStates.MovePlayerRows — and #31's own contracts are inserted or
            // removed by TransferCommands.SubmitBid at the bid; the (d″) step above only ages them, drops
            // the retirees' and seeds the managed regens'.) DropPlayer is infallible.
            if (boundary != null && _disciplineRules != null)
            {
                for (int i = 0; i < boundary.RetiredPlayerIds.Count; i++)
                {
                    _disciplineRules.DropPlayer(boundary.RetiredPlayerIds[i]);
                }
            }

            // M11 (resolved October 19, 2026 — ERR-028-025 / ERR-031-005): FR-DC-013's roster-event
            // delivery point is the block above. The hazard recorded here — a regen filling a vacated
            // packed slot would inherit the retiree's ban — cannot occur: regens take fresh monotonic ids
            // and transfers keep ids.
            //
            // ── (f) #44's season-boundary sweep (FR-DC-017) ────────────────────────────────────
            // Yellows reset; UNSERVED BANS CARRY. A red card in the final round is still a ban in
            // August, which is the whole reason #44 persists rather than recomputing from ledgers it
            // does not keep (KD-1). Installed last, after the one commit that could refuse the roll,
            // for the same reason the roster sync is: RollToNextSeason IS idempotent (it sets
            // Yellows := 0, so a second call is a no-op) — but that only helps a SECOND run after a
            // roll that already succeeded. Placed before (e)'s commits instead, this sweep's FIRST
            // run would fire against a roll that then gets REFUSED — a discipline state swept for a
            // season that never began (L10). Placed here, a refused roll leaves both untouched.
            _disciplineRules?.RollToNextSeason();

            return new SeasonRollOutcome(
                completedSeasonNumber,
                finalPosition,
                target,
                objectiveMet,
                securityBefore,
                securityAfter,
                _state.SeasonNumber,
                nextSeed,
                nextCalendar.NextFixtureDay());
        }

        private static int[] RetiredFrom(SeasonBoundaryPlan boundary)
        {
            var ids = new int[boundary.RetiredPlayerIds.Count];
            boundary.RetiredPlayerIds.CopyTo(ids, 0);
            return ids;
        }

        // The regens joining one club — the managed club's arrivals are the ones #31 contracts (G14).
        private static int[] ArrivalsAt(SeasonBoundaryPlan boundary, int clubId)
        {
            var ids = new List<int>();
            for (int i = 0; i < boundary.RegenPlayerIds.Count; i++)
            {
                if (boundary.RegenClubIds[i] == clubId)
                {
                    ids.Add(boundary.RegenPlayerIds[i]);
                }
            }

            return ids.ToArray();
        }

        /// <summary>
        /// The planned post-boundary rosters as an <see cref="ISquadProvider"/>, for (d′)'s staged career
        /// reconciliation — read-only, never retained past the roll.
        /// </summary>
        private sealed class PlannedSquads : ISquadProvider
        {
            private readonly SeasonBoundaryPlan _plan;

            internal PlannedSquads(SeasonBoundaryPlan plan)
            {
                _plan = plan;
            }

            /// <inheritdoc />
            public Squad ResolveByClubId(int clubId) => _plan.PlannedSquadFor(clubId);
        }

        /// <summary>
        /// The calendar the next season would open on: this season's round spacing shifted forward by
        /// one season length plus the <c>[GT]</c> close season (§3.5 step (c′)).
        /// <para>
        /// One derivation with two readers — <see cref="RollToNextSeason"/> installs it, and
        /// <see cref="AdvanceDays"/> bounds the post-season clock by it. The arithmetic belongs to
        /// <see cref="SeasonCalendar"/>; what lives here is only the choice of
        /// <see cref="SeasonLoopConstants.SeasonBreakDays"/>, so that policy is bound in exactly one place.
        /// </para>
        /// </summary>
        private SeasonCalendar NextSeasonCalendar() =>
            _state.Calendar.ShiftedToNextSeason(SeasonLoopConstants.SeasonBreakDays);

        /// <summary>
        /// The §3.5 <c>DeriveNextSeasonSeed</c>: the successor season's seed, from this season's seed and
        /// number through <see cref="SeasonLoopConstants.SEASON_ROLL_SEED_DOMAIN"/>.
        /// <para>
        /// Folding the season NUMBER in as well as the seed is what stops a career from cycling: seed
        /// alone would make season N+1 a function of season N's seed only, so any repeat of a seed value
        /// would replay a schedule the manager has already seen. The domain constant separates this
        /// derivation from every draw made <i>inside</i> a season (<see cref="RoundResolutionModel"/>),
        /// so a fixture's result cannot correlate with the next season's shape.
        /// </para>
        /// </summary>
        public static ulong DeriveNextSeasonSeed(ulong seasonSeed, int seasonNumber)
        {
            unchecked  // Spec #16 §3.4.4: deliberate 64-bit wrap-around; not an overflow bug
            {
                // Cast through uint so a (structurally impossible) negative season number still mixes to
                // a defined value rather than sign-extending into the high half.
                ulong key = seasonSeed ^ ((ulong)(uint)seasonNumber * 0x9E3779B97F4A7C15UL);
                return RoundResolutionModel.Mix(key ^ SeasonLoopConstants.SEASON_ROLL_SEED_DOMAIN);
            }
        }

        /// <summary>
        /// The club ids as the ascending array <see cref="FixtureScheduler.Generate"/> expects.
        /// </summary>
        private int[] ClubIdsAscending()
        {
            ReadOnlyCollection<int> ids = _state.ClubIds;
            var array = new int[ids.Count];
            for (int i = 0; i < ids.Count; i++)
            {
                array[i] = ids[i];
            }

            return array;
        }

        /// <summary>
        /// F5's second half: a complete cursor is not on its own proof that every fixture was resolved.
        /// No path through <see cref="AdvanceAndPlayNextRound"/> can leave one unplayed, but a restored
        /// blob is only structurally validated, and rolling over an unplayed fixture would erase it
        /// silently — the club would carry a table that never counted a match it was scheduled to play.
        /// </summary>
        private void RequireEveryFixturePlayed()
        {
            ReadOnlyCollection<Fixture> fixtures = _state.Fixtures;
            for (int i = 0; i < fixtures.Count; i++)
            {
                if (!fixtures[i].Played)
                {
                    throw new System.InvalidOperationException(
                        $"Fixture {i} (round {fixtures[i].RoundIndex}, {fixtures[i].HomeClubId} v "
                        + $"{fixtures[i].AwayClubId}) was never played, so the season is not complete "
                        + "even though the calendar cursor is at the end (F5).");
                }
            }
        }

        /// <summary>
        /// Encodes this loop's season state as the season sub-blob (§3.6). The world is snapshotted
        /// separately by <see cref="WorldStore.Snapshot"/>; <c>SeasonSaveManager.Save</c> is what frames
        /// the two (plus an optional in-progress match) into one file.
        /// </summary>
        public byte[] Snapshot() => SeasonStateCodec.Encode(_state);

        /// <summary>
        /// Rebuilds a loop from a world and a season sub-blob — the counterpart of
        /// <see cref="Snapshot"/>. The KD-4 cursor invariant is re-validated by the constructor (F4).
        /// </summary>
        /// <param name="world">The restored world this season runs on.</param>
        /// <param name="seasonBlob">The season sub-blob from <see cref="Snapshot"/>.</param>
        /// <param name="mode">How a round's fixtures resolve (§3.4.1).</param>
        /// <param name="careerOrNull">The restored #29/#41 career state (from
        /// <c>PlayerCareerStates.FromBlocks</c> over <see cref="SeasonSaveContents"/>'s two block
        /// arrays), or null for a loop that drives neither.</param>
        /// <param name="careerSquadsOrNull">The rosters that career reads, on the constructor's terms —
        /// which means it must be null when <paramref name="progressionOrNull"/> is supplied.</param>
        /// <param name="progressionOrNull">The restored #28 career store (from
        /// <see cref="SeasonSaveContents.Progression"/>), or null for a loop that drives no progression.</param>
        /// <param name="disciplineOrNull">The restored #44 tally (from
        /// <see cref="SeasonSaveContents.Discipline"/>), or null for a loop that drives no discipline.
        /// <para>
        /// <b>Threaded here because a career cannot be resumed without it (the C1/C2 AR's H1).</b> This
        /// method took six parameters and none of them was the tally, so a loop rebuilt through the
        /// documented restore path had <c>Discipline == null</c> whatever the file carried — and
        /// <see cref="SeasonSaveManager.Save(SeasonLoop,MatchEngine.MatchEngine,string)"/> then wrote a
        /// well-formed ZERO-ENTRY block over it, forgiving every outstanding suspension and every yellow
        /// in one green save. FR-DC-014 retains no ledgers, so nothing can recompute them. The
        /// destination guard at the write is the second half of that fix; this is the half that makes
        /// the correct resume expressible at all.
        /// </para></param>
        /// <param name="financesOrNull">The restored #40 per-club entries from
        /// <see cref="SeasonSaveContents.Finances"/>. A null/empty value here means the persisted T1b
        /// pre-producer representation and is upgraded by this Restore entry point to one initial entry
        /// per restored SeasonState ClubId before normal composition validation. No ordinary constructor
        /// path performs that migration (ERR-030-050 / T2b review).</param>
        /// <param name="transfersOrNull">The restored #31 state from <see cref="SeasonSaveContents.Transfers"/>,
        /// or null when the save carried none. Threaded here so the documented resume path can carry it at
        /// all — the ERR-030-036 lesson (a Restore with no parameter for a block makes the correct resume
        /// inexpressible).</param>
        /// <param name="competitions">The required #43 registry from <see cref="SeasonSaveContents.Competitions"/>
        /// (ERR-030-060).</param>
        /// <exception cref="System.ArgumentException">The blob is malformed (F3), the restored pair
        /// violates the cursor invariant (F4), or a non-empty finance set disagrees with the season club
        /// universe.</exception>
        /// <exception cref="System.InvalidOperationException">The constructor's cursor-vs-clock refusal
        /// (AR round 5 S-L2): a restored career or progression cursor outside the coherent band against the
        /// world clock, or a restored #28 <c>BirthWorldDay</c> ahead of it.</exception>
        public static SeasonLoop Restore(
            WorldStore world,
            byte[] seasonBlob,
            CompetitionSet competitions,
            RoundResolutionMode mode = RoundResolutionMode.ManagedThroughEngine,
            PlayerCareerStates careerOrNull = null,
            ISquadProvider careerSquadsOrNull = null,
            ProgressionEngine progressionOrNull = null,
            DisciplineState disciplineOrNull = null,
            ClubFinanceEntry[] financesOrNull = null,
            TransfersState transfersOrNull = null)
        {
            if (competitions == null)
            {
                throw new System.ArgumentNullException(nameof(competitions));
            }

            SeasonState restoredSeason = SeasonStateCodec.Decode(seasonBlob);
            ClubFinanceEntry[] restoredFinances = SeasonFinanceCoherence.NormalizeLegacyRestore(
                restoredSeason, financesOrNull, nameof(financesOrNull));

            return new SeasonLoop(
                world, restoredSeason, mode, careerOrNull, careerSquadsOrNull,
                progressionOrNull, disciplineOrNull, restoredFinances, transfersOrNull, competitions);
        }

        /// <summary>
        /// One calendar day, in the KD-2 pinned order (§3.3). Slots 2 and 4 and step 12 are live; every other
        /// step is a <b>documented position</b>, not an interface (FR-SN-034 / FR-LW-031) — each
        /// Wave-2+ spec slots into its pre-declared slot when it lands, so fixing the order now avoids a
        /// re-pin across all of them.
        /// <para>
        /// <b>The slot ORDER is the contract, not just the slot.</b> #41's risk assembly reads the
        /// conditioning and training-fatigue #29 wrote on this same day (ERR-030-002 / #41 KD-6), so
        /// running step 4 before step 2 would price every injury off a one-day-stale training state
        /// without throwing anything.
        /// </para>
        /// <para>
        /// With no career or finance state wired, only step 12 runs. A no-fixture day's advance is
        /// byte-identical to a bare <see cref="WorldStore.AdvanceDay"/> (FR-SN-026 / KD-8), as the
        /// behaviour-neutral floor test asserts. With those systems wired, the world remains identical:
        /// the day steps touch only management state carried in separate save sub-blobs.
        /// </para>
        /// <para>
        /// The career steps take the world day BEFORE step 12's increment — the day being lived,
        /// not the day being entered. That makes the first advance of a fresh world day 0 and keeps
        /// <c>LastAdvancedWorldDay</c> exactly one behind the clock between ticks, so a save taken here
        /// restores without a phantom gap.
        /// </para>
        /// <para>
        /// <b>Where the ROUND sits in this order was ERR-030-026's finding, and is now pinned rather
        /// than emergent</b> — the slot list has no slot for "play the round", because a round is
        /// resolved by a separate command (<see cref="AdvanceAndPlayNextRound"/>) rather than by the
        /// day advance. <see cref="AdvanceToNextFixtureDay"/> still stops the moment the clock REACHES
        /// the fixture day, but the fixture day's own slots no longer wait for the next
        /// advance: <see cref="AdvanceAndPlayNextRound"/> runs them itself, pre-round, through the same
        /// idempotent <see cref="RunCareerDaySteps"/> this method calls — so the re-run here is a
        /// cursor no-op. <b>Matchday is processed, then the round is played</b> (ERR-030-027): the
        /// recovery countdown lands before selection, so a player who served his time plays today, and
        /// the occurrence draw moves to matchday morning, where match load reaches it through the
        /// FR-MD-010 appearance window (which never contains today) instead of through a draw-after-
        /// the-round convention. Locked by <c>DayAdvance_StopsBeforeTheFixtureDaysOwnSteps</c>.
        /// </para>
        /// <para>
        /// T3b1 finance runs at day completion (slot 11a), after the career pass and before the clock
        /// increment. It is deliberately outside the pre-round pass: playing a fixture does not complete
        /// its world day, and the following advance must account for that day exactly once. The world
        /// clock already survives restore, so identity wiring adds no finance cursor (ERR-030-052).
        /// </para>
        /// </summary>
        private void RunWorldTickInFixedOrder(bool deepRevenueEnabled)
        {
            RunCareerDaySteps(_world.CurrentWorldTick);

            // 11a. finance (#40 T3b2) — day completion only, outside the pre-round career pass.
            // The world clock owns invocation: each successful advance completes exactly one day,
            // including a played fixture day and the season break. No second serialized cursor.
            // Generic legacy/unwired loops retain their explicit empty state; canonical new games
            // and restored saves always have entries. Do not bypass the primitive when its gate is off.
            if (_finances.Length > 0)
            {
                _finances = SeasonFinanceRuntime.PrepareDailyRevenue(
                    _finances,
                    deepRevenueEnabled,
                    _state,
                    _world.CurrentWorldTick);
            }

            // 12. world day — LIVE, after the day's finance accounting succeeds.
            _world.AdvanceDay();
        }

        /// <summary>
        /// Slots 0–11 of the KD-2 day order for one world day (#30 §3.3 as reconciled by
        /// ERR-030-022/-020) — everything except step 12's clock increment. Idempotent per day: both
        /// live steps carry their own per-player cursor, so the second caller of the same day is a
        /// no-op. Called from two places, deliberately:
        /// <see cref="RunWorldTickInFixedOrder"/> (every advanced day) and
        /// <see cref="AdvanceAndPlayNextRound"/> (the fixture day, pre-round — ERR-030-027).
        /// </summary>
        /// <param name="day">The world day being lived — the clock BEFORE step 12's increment.</param>
        private void RunCareerDaySteps(uint day)
        {
            // 0. facilities    (#53) — NULL SEAM (ERR-030-020: the upgrade-completion latch; numbered
            //                          zero so it precedes its same-day consumers without renumbering
            //                          the slots six APPROVED specs cite by number)
            // 1. progression   (#28) — LIVE (T2a, August 8, 2026: ERR-029-006 closed). #29 §3.5 step 1:
            //                          #30 gathers each player's ComputeTrainingInput into the batch and
            //                          hands it to #28's FR-PG-021 AdvanceDay. The gather is a pure read
            //                          of fields slot 2 does not mutate (FR-TR-006), so slots 1 and 2
            //                          are order-independent — but the batch is taken BEFORE slot 2 runs
            //                          so that independence is a property of the code and not only of
            //                          the argument for it.
            if (_progression != null)
            {
                TrainingInputBatch growth = _career != null
                    ? new TrainingInputBatch(
                        _career.GatherTrainingInputs(_careerSquads, CoachingModifier.Identity))
                    : TrainingInputBatch.Neutral;
                _progression.AdvanceDay(day, in growth);
            }

            // 2. training      (#29) — LIVE (T2).
            if (_career != null)
            {
                _career.AdvanceTrainingDay(day, _careerSquads, CoachingModifier.Identity);
            }

            // 3. human-systems (#33) — NULL SEAM
            // 4. injuries      (#41) — LIVE (T2). ERR-030-002: after #28/#29 so it reads the day's
            //                          updated fatigue/condition; before the world-day tick.
            if (_career != null)
            {
                _career.AdvanceMedicalDay(
                    day, _world.WorldSeed, _careerSquads, MedicalModifier.Identity);
            }

            // 5. transfers     (#31) — NULL SEAM (ERR-030-004: a deep-tier position reservation;
            //                          minimal transfers are command-driven)
            // 6. staff         (#34) — NULL SEAM (ERR-030-006: deep-tier position reservation;
            //                          #34's scaffold projections are pull-based)
            // 7. academy       (#42) — NULL SEAM (ERR-030-007: the youth-intake one-shot, latched on
            //                          LastIntakeWorldDay; live at #42's own T-phase)
            // 8. board         (#45) — NULL SEAM (ERR-030-008: one bounded integer drift per modelled
            //                          club; live at #45's own T-phase)
            // 9. scouting      (#32) — NULL SEAM (ERR-030-022: deep-tier assignment progress; the
            //                          minimal tier is the fog-off identity, so the seam is empty)
            // 10. media expiry (#35) — NULL SEAM (ERR-030-022: conference-window / pending-question
            //                          expiry; after scouting, before the world-day tick)
            // 11. tenure       (#54) — NULL SEAM (ERR-030-021: EvaluateTenure — after board, whose
            //                          confidence it reads; the terminating decision is #54's)
        }

        /// <summary>
        /// Routes one fixture to its producer (§3.4 / FR-SN-013 / FR-SN-013b): the managed club's fixture
        /// through the full engine under <see cref="RoundResolutionMode.ManagedThroughEngine"/>, every
        /// fixture through the engine under <see cref="RoundResolutionMode.FullEngine"/>, everything else
        /// through <see cref="RoundResolutionModel"/>.
        /// <para>
        /// <b>The fielded XIs come out of THIS method</b> (ERR-041-010(b), AR pass 2): each branch
        /// derives them at its own filter/configure site — the engine branch inside
        /// <see cref="BootFixtureEngine"/>, one statement from the <c>ConfigureSquads</c> that consumes
        /// the same squad instances; the quick-sim branch from the very squads its rating reads — so
        /// the appearance record cannot drift from what the resolution actually fielded. Null with no
        /// career wired. When a manager-chosen XI lands (#38 Wave-7), the id derivation moves WITH the
        /// configuration it sits beside, not in a distant caller.
        /// </para>
        /// </summary>
        private MatchResult ResolveFixture(
            in Fixture fixture, ISquadProvider squads, uint worldDay, CancellationToken cancellation,
            out int[] homeXi, out int[] awayXi,
            out int[] homeRosterIds, out int[] awayRosterIds, out CardLedgerFold foldOrNull)
        {
            bool managed = fixture.Involves(_state.ManagedClubId);

            if (ShouldPlayThroughEngine(Mode, managed))
            {
                return PlayThroughEngine(
                    in fixture, squads, worldDay, cancellation, out homeXi, out awayXi,
                    out homeRosterIds, out awayRosterIds, out foldOrNull);
            }

            Squad homeRoster = ResolveSquad(squads, fixture.HomeClubId);
            Squad awayRoster = ResolveSquad(squads, fixture.AwayClubId);
            Squad home = SelectAvailable(homeRoster);
            Squad away = SelectAvailable(awayRoster);
            homeXi = FieldedXi(home);
            awayXi = FieldedXi(away);

            // ERR-044-014: the UNFILTERED rosters — see RosterIds for why serving cannot read the
            // filtered squad, every id it serves being one the filter has just removed from it.
            homeRosterIds = RosterIds(homeRoster);
            awayRosterIds = RosterIds(awayRoster);

            // #29's match-entry fatigue is deliberately NOT an input here, unlike the availability
            // filter one line above. §3.4.1 keys this model on the rating differential alone, and the
            // rating is a property of the squad, not of how tired it is — feeding fatigue in would be a
            // change to the model, not a wiring gap. It is called out because the two are the same class
            // of thing and the filter's own comment argues the opposite way for itself: a club missing
            // four first-choice players is rated as such whether or not a human is watching, while a
            // club that trained flat out all week is not. Inert today (Balanced projects exactly 0), and
            // due with the balance pass that decides whether the quick-sim should model condition at all.
            //
            // Each club's rating is recomputed per fixture rather than cached, so a club is re-rated once
            // per matchday (38 times a season). That is deliberate: a cache would be state this loop would
            // then have to invalidate on every squad change — transfers (#31), injuries (#41), progression
            // (#28) all move ratings — and getting that wrong would silently resolve a season against stale
            // strengths. Selection is pure and the cost is microseconds against a season measured in
            // milliseconds; revisit only if profiling says otherwise.
            MatchResult result = RoundResolutionModel.Resolve(
                in fixture,
                _state.Seed,
                _state.SeasonNumber,
                SquadRating.StartingElevenMean(home),
                SquadRating.StartingElevenMean(away),
                worldDay);
            foldOrNull = _disciplineDriver == null
                ? null
                : RoundResolutionModel.SynthesizeCards(
                    in fixture, _state.Seed, _state.SeasonNumber, homeXi, awayXi,
                    SeasonLoopConstants.QuickSimYellowProbability, SeasonLoopConstants.QuickSimStraightRedProbability);
            return result;
        }

        /// <summary>
        /// The §3.4 / FR-SN-013b routing decision, extracted as a pure predicate so all six
        /// (mode × managed) combinations are unit-testable. Inline, the
        /// <see cref="RoundResolutionMode.FullEngine"/> branch could only be covered by running two real
        /// 90-minute matches, so a typo in it would have shipped as "FullEngine quietly behaves like
        /// ManagedThroughEngine".
        /// </summary>
        internal static bool ShouldPlayThroughEngine(RoundResolutionMode mode, bool managed)
        {
            switch (mode)
            {
                case RoundResolutionMode.FullEngine:
                    return true;
                case RoundResolutionMode.ManagedThroughEngine:
                    return managed;
                case RoundResolutionMode.QuickSimAll:
                    return false;
                default:
                    // Unreachable: the constructor gates the mode with Enum.IsDefined. Fail loud rather
                    // than silently quick-simming a fixture a future mode meant to route elsewhere.
                    throw new System.ArgumentOutOfRangeException(
                        nameof(mode), mode, "Undefined RoundResolutionMode.");
            }
        }

        /// <summary>
        /// Plays a fixture through a real <c>MatchEngine</c> (§3.4 <c>PlayThroughEngine</c>): boot from the
        /// fixture-keyed seed, configure both squads, tick the 10 Hz / 60 Hz loops to full time, and read
        /// the score off the engine.
        /// <para>
        /// The match runs on its own clocks while this method is invoked from the world-tick loop, so the
        /// two remain disjoint (FR-SN-025) — the world day does not advance during a match.
        /// </para>
        /// <para>
        /// The boot — the ERR-030-009 availability filter, #29's match-entry fatigue, and the
        /// <c>ConfigureSquads</c> call that consumes both — is <see cref="BootFixtureEngine"/>; what is
        /// left here is the run loop and the result. See that method for why the split exists.
        /// </para>
        /// <para>
        /// With a career wired this resolves against MATCHDAY-MORNING state: the fixture day's own
        /// career day-steps have already run pre-round at the top of
        /// <see cref="AdvanceAndPlayNextRound"/> (ERR-030-027), so the availability filter and the
        /// entry-fatigue projection read the day being played, not yesterday.
        /// </para>
        /// </summary>
        private MatchResult PlayThroughEngine(
            in Fixture fixture, ISquadProvider squads, uint worldDay, CancellationToken cancellation,
            out int[] homeXi, out int[] awayXi,
            out int[] homeRosterIds, out int[] awayRosterIds, out CardLedgerFold foldOrNull)
        {
            foldOrNull = null;
            TacticalDirector.MatchEngine.MatchEngine engine = BootFixtureEngine(
                in fixture, squads, out homeXi, out awayXi, out homeRosterIds, out awayRosterIds);

            // #44 T2 (FR-DC-002/005): the occupancy fold, seeded from the engine's OWN slot→player map
            // — not a second LineupSelector walk here, which is the parallel-surface trap SquadRating
            // exists to prevent and which #29/#41's T2 AR pass 2 filed when a fielded XI was re-derived.
            // Null when discipline is not wired, and then not a single tick does any extra work.
            //
            // ERR-044-022/-023 (reviewed findings pass): MatchEngineConstants.SQUAD_SIZE is the
            // on-pitch/bench boundary CardLedgerFold's constructor now requires, and this call site is
            // exactly where the ERR-044-023 boot-time precondition is satisfied — PlayerIdsByAgentId()
            // is read here, immediately after BootFixtureEngine and before the tick loop below can ever
            // call SubstitutePlayer, so the seed is the one moment the engine's map is one-to-one.
            CardLedgerFold fold = _disciplineRules == null
                ? null
                : new CardLedgerFold(
                    engine.PlayerIdsByAgentId(), MatchEngineConstants.SQUAD_SIZE,
                    DisciplineConstants.LeagueCompetitionKey);
            MatchEngineDisciplineTap tap = fold == null ? null : new MatchEngineDisciplineTap(engine);

            // Recorded (L-5, adversarial review) — when the mid-match save seam reaches this path
            // (MatchSession.TickOnce/CaptureSave/RestoreFrom, one assembly over; CardLedgerFold.cs's own
            // type remarks track the same unreachability), THIS is the point where `fold`'s buffered,
            // uncommitted pending list must be persisted alongside the engine snapshot, or the fixture
            // refused outright — a mid-fixture restore today would rebuild an empty fold and silently
            // lose every card issued before the save.
            _activeMatch = engine;
            try
            {
                cancellation.ThrowIfCancellationRequested();
                int ticksUntilCheckpoint = SeasonLoopConstants.ROUND_CANCELLATION_POLL_TICKS;
                while (!engine.MatchEnded)
                {
                    engine.RunTick();

                    // Pumped INSIDE the tick loop because the tap is scoped to the tick just completed
                    // (#37 KD-7): a skipped call does not defer those records, it loses them. Read-only,
                    // so the fixture's digest is identical observed or not (FR-DC-003).
                    fold?.ObserveTick(tap);
                    if (--ticksUntilCheckpoint == 0)
                    {
                        RoundCancellationCheckpointProbe?.Invoke();
                        cancellation.ThrowIfCancellationRequested();
                        ticksUntilCheckpoint = SeasonLoopConstants.ROUND_CANCELLATION_POLL_TICKS;
                    }
                }

                cancellation.ThrowIfCancellationRequested();
                // The fold is handed back UNCOMMITTED, deliberately — see PlayNextRound, where the
                // commit is sequenced after this fixture's own ban-serving decrement. A fixture that
                // throws mid-match therefore commits nothing: the buffered half-fixture is discarded
                // with the engine rather than banked.
                foldOrNull = fold;

                EnginePlayedFixtures++;

                return new MatchResult(
                    fixture.HomeClubId,
                    fixture.AwayClubId,
                    engine.HomeScore,
                    engine.AwayScore,
                    fixture.RoundIndex,
                    worldDay);
            }
            finally
            {
                // Cleared even if the engine throws mid-match, so a failed fixture cannot leave a dead
                // engine reachable through ActiveMatch for the rest of the season.
                _activeMatch = null;
            }
        }

        /// <summary>
        /// The boot half of <see cref="PlayThroughEngine"/>, extracted: resolve → filter → project →
        /// configure, returning a kicked-off-ready engine without running a tick of it.
        /// <para>
        /// <b>Extracted so it can be tested, for the reason <see cref="ShouldPlayThroughEngine"/> was.</b>
        /// Inline, every decision here — the ERR-030-009 filter on BOTH clubs, #29's match-entry fatigue
        /// projected AFTER that filter because filtering renumbers the local indices it is keyed by, and
        /// the four-argument <c>ConfigureSquads</c> that consumes it — could only be reached by playing a
        /// full 90-minute match, which no suite in this assembly does (the capstone owns that cost). So
        /// the whole career-wired match-boot path shipped at T2 with no execution anywhere: the sole
        /// production call site of the entry-fatigue seam, unrun. That is the ERR-030-014 shape, and this
        /// seam is what lets a millisecond-scale test assert on the configured engine instead.
        /// </para>
        /// <para>
        /// Draws no RNG of its own beyond seeding the engine, and mutates no season state, so calling it
        /// and discarding the engine is free of side effects on this loop.
        /// </para>
        /// </summary>
        /// <param name="fixture">The fixture to boot an engine for.</param>
        /// <param name="squads">The provider the rosters resolve from.</param>
        internal TacticalDirector.MatchEngine.MatchEngine BootFixtureEngine(
            in Fixture fixture, ISquadProvider squads)
        {
            return BootFixtureEngine(in fixture, squads, out _, out _, out _, out _);
        }

        /// <summary>
        /// The id-producing form (ERR-041-010(b), AR pass 2): the fielded XIs are derived HERE, from
        /// the same filtered squad instances the <c>ConfigureSquads</c> one statement below consumes —
        /// so the appearance record's source is the configuration site itself, and a future
        /// manager-chosen XI changes both or neither. This overload IS the production path
        /// (<see cref="PlayThroughEngine"/> calls it); the discarding form above exists for boot-only
        /// assertions.
        /// </summary>
        /// <param name="fixture">The fixture to boot an engine for.</param>
        /// <param name="squads">The provider the rosters resolve from.</param>
        /// <param name="homeXi">The home club's fielded starting eleven, or null with neither a career
        /// nor discipline wired — see <see cref="FieldedXi"/> for why both consumers gate it.</param>
        /// <param name="awayXi">The away club's fielded starting eleven, on the same terms.</param>
        /// <param name="homeRosterIds">The home club's UNFILTERED roster ids, or null with discipline
        /// unwired — see <see cref="RosterIds"/> (ERR-044-014).</param>
        /// <param name="awayRosterIds">The away club's, on the same terms.</param>
        internal TacticalDirector.MatchEngine.MatchEngine BootFixtureEngine(
            in Fixture fixture, ISquadProvider squads, out int[] homeXi, out int[] awayXi,
            out int[] homeRosterIds, out int[] awayRosterIds)
        {
            // ── resolve → filter → configure (ERR-030-009). #44's suspension removals joined the
            //    filter at their own T2 (roadmap C2); the seam now composes #41 and #44 — see
            //    SelectAvailable and AvailabilityComposition. #36 call-ups are the next contributor. ──
            Squad homeRoster = ResolveSquad(squads, fixture.HomeClubId);
            Squad awayRoster = ResolveSquad(squads, fixture.AwayClubId);
            Squad home = SelectAvailable(homeRoster);
            Squad away = SelectAvailable(awayRoster);

            // The XI derivation sits against the squads ConfigureSquads consumes. Today both go
            // through the one LineupSelector walk (SquadRating is its public read); the colocation is
            // what makes a future explicit-XI seam edit this method, not a distant record site.
            homeXi = FieldedXi(home);
            awayXi = FieldedXi(away);

            // #44's membership answer comes off the PRE-filter squad, at the same site, for the same
            // reason (ERR-044-014): a second read of the provider in the caller would be the
            // parallel-surface shape AR pass 2 filed, and the post-filter squad is precisely the one
            // with the suspended players taken out of it.
            homeRosterIds = RosterIds(homeRoster);
            awayRosterIds = RosterIds(awayRoster);

            ulong matchSeed = RoundResolutionModel.MatchSeedFor(in fixture, _state.Seed, _state.SeasonNumber);
            var engine = new TacticalDirector.MatchEngine.MatchEngine(matchSeed);
            engine.ConfigureSquads(home, away, MatchEntryFatigue(home), MatchEntryFatigue(away));
            return engine;
        }

        /// <summary>
        /// Resolves one club's roster, failing loud on an unresolvable id (F6). <see cref="ISquadProvider"/>
        /// returns null by contract so the consumer's gate — this one — decides, rather than any provider
        /// silently substituting a default roster.
        /// </summary>
        private static Squad ResolveSquad(ISquadProvider squads, int clubId)
        {
            Squad squad = squads.ResolveByClubId(clubId);
            if (squad == null)
            {
                throw new System.ArgumentException(
                    $"ISquadProvider cannot resolve club {clubId}; a round cannot be resolved without "
                    + "every participating club's roster (F6).",
                    nameof(squads));
            }

            return squad;
        }

        /// <summary>
        /// The composed availability filter (#30 §3.4), applied between resolving a roster and using
        /// it — the ERR-030-009 seam. Two contributors today: #41's FR-MD-023 injury removals and
        /// #44's FR-DC-010 suspension removals. With neither wired, and with both wired over a squad
        /// that is fully fit and fully eligible, this returns the same instance, so the
        /// resolved-and-configured path is reference-identical to the pre-T2 one.
        /// <para>
        /// Applied to quick-simmed fixtures as well as engine ones, and to <b>both</b> clubs of every
        /// fixture: the quick-sim rates a club by the XI it would field, and a club missing four
        /// first-choice players should be rated as such whether or not a human is watching. For #44
        /// that is not merely consistent but load-bearing — FR-DC-011 serves a ban on every played club
        /// fixture regardless of path, so filtering on one path only would let a quick-sim fixture
        /// decrement a ban the banned player had just played through (ERR-044-002; FR-DC-010's
        /// engine-only wording is the narrower text and #30 §3.4 is the authority).
        /// </para>
        /// <para>
        /// The removal/back-fill split lives in <see cref="AvailabilityComposition"/> — see that type
        /// for why a second contributor could not simply be chained after the first.
        /// </para>
        /// </summary>
        private Squad SelectAvailable(Squad squad) =>
            AvailabilityComposition.Compose(
                squad, _career, _discipline, DisciplineConstants.LeagueCompetitionKey);

        /// <summary>
        /// Returns the automatic starting XI from the supplied current roster using today's availability.
        /// An incomplete roster yields an empty array. The next round runs its day steps before selecting
        /// the XI, so recovery, new injuries, or progression can change the selection even on the same day.
        /// </summary>
        public int[] PreviewStartingEleven(Squad squad)
        {
            if (squad == null) throw new System.ArgumentNullException(nameof(squad));
            return SquadRating.CanFieldStartingEleven(squad)
                ? SquadRating.StartingElevenPlayerIds(SelectAvailable(squad))
                : System.Array.Empty<int>();
        }

        /// <summary>
        /// The eleven a filtered squad fields, or <c>null</c> when nothing needs it.
        /// <para>
        /// Two consumers now, and the gate is their union rather than either one's condition: #41's
        /// FR-MD-010 appearance record (<c>_career</c>) and, since ERR-044-003 stage 1, #44's serving
        /// exemption (<c>_disciplineDriver</c>). Keyed off <c>_disciplineDriver</c> and not
        /// <c>_discipline</c> deliberately — the driver is what <see cref="PlayNextRound"/> actually
        /// calls, so the thing that needs the array is the thing that gates deriving it, and a test
        /// substituting a driver cannot end up with a null eleven the production path would have had.
        /// </para>
        /// <para>
        /// One <c>LineupSelector</c> walk, taken at the filter+configure site rather than re-derived
        /// by a caller (AR pass 2's parallel-surface finding); <see cref="SquadRating"/> is its read.
        /// </para>
        /// <para>
        /// <b>M5 — the substitution dependency, on BOTH consumers now.</b> This returns the STARTING
        /// eleven, not a record of who actually played. Stage 0 has no production
        /// <c>MatchEngine.SubstitutePlayer</c> call site, so "who started" and "who played" coincide
        /// today for both readers — but if that changes, they diverge for both at once. #41's
        /// appearance record would misattribute an appearance; #44's <c>OnClubFixturePlayed</c>
        /// exemption (ERR-044-003 stage 1) is worse than stale in that case — a suspended player pressed
        /// in by the extremis back-fill and then substituted OFF before a card is drawn would still read
        /// as "fielded" and have his ban served for a match he barely played, while one substituted ON
        /// (including a suspended player brought on as a sub) would NOT read as fielded and have his
        /// ban served for a match he did play. <c>SquadRating.StartingElevenPlayerIds</c>'s own XML
        /// doc (v1.3, `src/match-engine/SquadRating.cs`) names only the appearance record as affected by
        /// this dependency — the #44 serving exemption is a second consumer of the same gap, added
        /// August 15, 2026, and is not yet recorded there. Out of this assembly's scope to fix (that
        /// file is owned by `match-engine`; the exemption itself by `discipline`) — recorded here so the
        /// next reader of either file finds the other.
        /// </para>
        /// </summary>
        private int[] FieldedXi(Squad squad) =>
            _career == null && _disciplineDriver == null
                ? null
                : SquadRating.StartingElevenPlayerIds(squad);

        /// <summary>
        /// Every player id on a club's roster, or <c>null</c> when nothing needs it — #44's answer to
        /// "is this player at this club?" (ERR-044-014), and the reason it no longer has to compute one.
        /// <para>
        /// <b>The squad passed here MUST be the UNFILTERED one.</b> Serving walks the players whose
        /// bans are outstanding, and those are exactly the players
        /// <see cref="SelectAvailable"/> has just removed — feed it the filtered squad and every
        /// suspension becomes unservable, which is the same permanently-suspended outcome the id
        /// derivation this replaces would have produced after a transfer. Both call sites therefore
        /// take it from <see cref="ResolveSquad"/>'s output, before the filter, one statement above the
        /// filter that consumes the same instance.
        /// </para>
        /// <para>
        /// Gated on <c>_disciplineDriver</c> alone — narrower than <see cref="FieldedXi"/>'s union,
        /// because #44 is the only consumer — and that gate is the same condition
        /// <see cref="PlayNextRound"/>'s serve+commit block runs under, so the array is non-null
        /// exactly where it is read.
        /// </para>
        /// <para>
        /// Allocates one <c>int[]</c> per club per fixture, the <see cref="FieldedXi"/> pattern: this
        /// is the season path, not the 60 Hz one (§4.3), and a cached id array would be state this
        /// loop would have to invalidate on every roster change — the argument
        /// <see cref="ResolveFixture"/> already makes for re-rating a squad each matchday.
        /// </para>
        /// </summary>
        private int[] RosterIds(Squad squad)
        {
            if (_disciplineDriver == null)
            {
                return null;
            }

            var ids = new int[squad.Count];
            for (int i = 0; i < squad.Count; i++)
            {
                ids[i] = squad.GetPlayer(i).PlayerId;
            }

            return ids;
        }

        /// <summary>
        /// #29's per-local-index match-entry fatigue for a squad about to be configured, or <c>null</c>
        /// when no career is wired — which <c>ConfigureSquads</c> reads as "rested", its boot value.
        /// </summary>
        private float[] MatchEntryFatigue(Squad squad) =>
            _career == null ? null : _career.MatchEntryFatigue(squad);

        /// <summary>
        /// The FR-SN-016 match-outcome producer step. Records the result and nothing else — see
        /// <see cref="MatchOutcomes"/> for why it is session-scoped rather than serialized
        /// (ERR-030-013), and §4.6 / FR-SN-017 for why it calls no #22 ingest.
        /// </summary>
        private void EmitMatchOutcome(in MatchResult result) => _outcomes.Add(result);
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                              |
// | 1.0     | 2026-07-26 | —      | Initial implementation (#30 T2 / roadmap A4): the composition root  |
// |         |            |        | with the KD-2 fixed day-advance order (only the world tick live),   |
// |         |            |        | whole-round resolution routed by RoundResolutionMode, the FR-SN-016 |
// |         |            |        | producer record, the #44 availability-filter null seam, season      |
// |         |            |        | sub-blob Snapshot/Restore, and the read-only SeasonViewModel.       |
// | 1.1     | 2026-07-27 | —      | #30 T3 / roadmap A5: RollToNextSeason — the KD-6 restartable        |
// |         |            |        | boundary transform (finalize → board evaluate → regenerate →        |
// |         |            |        | reset), pure in the prior SeasonState so a save either side of it   |
// |         |            |        | restores to the same continuation. The (a') #43 and (b') #40        |
// |         |            |        | insertion points and (d) #28's age advance are declared positions,  |
// |         |            |        | not interfaces. Everything is computed and validated before any     |
// |         |            |        | write, and the throwing commit runs before the non-throwing one, so |
// |         |            |        | a refused roll leaves the season untouched. Plus the pure           |
// |         |            |        | ShiftCalendarToNextSeason / DeriveNextSeasonSeed helpers,           |
// |         |            |        | extracted so their branches are testable without driving a          |
// |         |            |        | 380-fixture season to its boundary first. (ShiftCalendarToNextSeason|
// |         |            |        | moved to SeasonCalendar.ShiftedToNextSeason at v1.3 below.)         |
// | 1.2     | 2026-07-27 | —      | #30 T3 AR: AdvanceDays now bounds the POST-season advance by the    |
// |         |            |        | day the next season would open. Its KD-4 guard covered only the     |
// |         |            |        | in-season case, so walking the close season past that day reached a |
// |         |            |        | career that could neither be played (season complete) nor rolled    |
// |         |            |        | (the derived calendar now opens in the past) — unrecoverable, and   |
// |         |            |        | it saved and reloaded cleanly. Plus: the step (b) job-security      |
// |         |            |        | arithmetic moved to BoardState.EvaluateAtSeasonEnd (it had          |
// |         |            |        | re-derived IsMetBy); EnginePlayedFixtures / MatchOutcomes docs      |
// |         |            |        | corrected — both span the season boundary, which T3 made true.      |
// | 1.3     | 2026-07-27 | —      | #30 T3 AR (L): the §3.5 step (c′) calendar shift moved to           |
// |         |            |        | SeasonCalendar.ShiftedToNextSeason — it was pure calendar           |
// |         |            |        | arithmetic on the composition root, next to nothing else that       |
// |         |            |        | understood round days, and it copied the day array twice and        |
// |         |            |        | re-validated an ordering it provably preserves. What stays here is  |
// |         |            |        | NextSeasonCalendar(): the choice of the [GT] close season, bound in |
// |         |            |        | one place and read by both AdvanceDays and RollToNextSeason.        |
// | 1.4     | 2026-07-27 | —      | #30 T3 AR pass 4 (doc): MatchOutcomes claimed results are ordered  |
// |         |            |        | by STRICTLY increasing WorldDay. They are non-decreasing — a round |
// |         |            |        | captures one worldDay and stamps every fixture in it with that —   |
// |         |            |        | so a consumer must not use WorldDay as a unique key.                |
// | 1.5     | 2026-08-06 | —      | Doc-only: the State summary quoted SeasonSaveManager.Save's four- |
// |         |            |        | argument form, which #29/#41 T1 replaced. Points at the method     |
// |         |            |        | instead, so the citation cannot go stale on the next signature     |
// |         |            |        | change.                                                            |
// | 1.6     | 2026-08-06 | —      | #29/#41 T2: the loop optionally drives a PlayerCareerStates. Slot |
// |         |            |        | 2 (#29 AdvanceTrainingDay) and slot 4 (#41 AdvanceMedicalDay) go  |
// |         |            |        | live in the KD-2 order — #41 after #29 so its risk reads the same-|
// |         |            |        | day conditioning (ERR-030-002) — both taking the world day BEFORE |
// |         |            |        | step 9's increment. ResolveFixture and PlayThroughEngine gain the |
// |         |            |        | FR-MD-023 availability filter at the pre-declared ERR-030-009     |
// |         |            |        | resolve→filter→configure position (#44 joins the same call), and  |
// |         |            |        | the engine path passes #29's match-entry fatigue, projected after |
// |         |            |        | the filter because filtering renumbers the local indices it is    |
// |         |            |        | keyed by. RollToNextSeason gains (d') the FR-TR-025 / FR-MD-025   |
// |         |            |        | roster reconciliation, before the commits so a refused roll       |
// |         |            |        | leaves the career untouched too. The career and its provider bind |
// |         |            |        | as a pair, and AdvanceAndPlayNextRound refuses a DIFFERENT        |
// |         |            |        | provider — two would train one league and play another, with      |
// |         |            |        | every symptom a plausible result rather than a crash. Unwired     |
// |         |            |        | (careerOrNull == null) is byte-identical to v1.5 throughout.      |
// | 1.7     | 2026-08-06 | —      | T2 AR pass 1 (2M). The constructor now requires the career to     |
// |         |            |        | carry every club in the season — this is the only layer holding   |
// |         |            |        | both, the same argument that puts the KD-4 cursor invariant here, |
// |         |            |        | and a career over a subset otherwise constructed happily and then |
// |         |            |        | threw from the availability filter part-way through a round,      |
// |         |            |        | after earlier fixtures had been applied to the table. And (d′)    |
// |         |            |        | splits: the roster reconciliation is STAGED at (d′) and INSTALLED |
// |         |            |        | after (e)'s commits. v1.6 wrote it before BeginNextSeason — the   |
// |         |            |        | one commit this method's own docs call fallible — so a refused    |
// |         |            |        | roll left a career reconciled against a season that never began, |
// |         |            |        | flatly contradicting the comment that claimed otherwise. Plus an  |
// |         |            |        | INTERNAL World accessor, so the new SeasonSaveManager.Save        |
// |         |            |        | overload can capture a whole season from the loop alone without   |
// |         |            |        | handing every caller AdvanceDay() past the KD-4 bounds.           |
// | 1.8     | 2026-08-06 | —      | T2 AR passes 3-5 (1M + 2L). **M (pass 5):** where the ROUND sits |
// |         |            |        | in the KD-2 day order was settled by AdvanceToNextFixtureDay's   |
// |         |            |        | loop condition and declared nowhere. It stops on REACHING the    |
// |         |            |        | fixture day, so matchday's own steps 2 and 4 run after the round: |
// |         |            |        | right for #41's occurrence draw, wrong for the recovery countdown |
// |         |            |        | that shares its atomic step, which makes every injury one         |
// |         |            |        | matchday longer than its tier. Splitting the halves would change |
// |         |            |        | #41's contract, so the convention is stated on three methods,    |
// |         |            |        | filed as ERR-030-026 and locked by a test — the balance pass now  |
// |         |            |        | fits recovery tiers against a written rule, not an emergent one.  |
// |         |            |        | **L:** the quick-sim's silence about match-entry fatigue is now   |
// |         |            |        | an argued omission rather than an unremarked one (the filter one  |
// |         |            |        | line above argues the opposite way for itself); the v1.7 row's    |
// |         |            |        | "public World accessor" corrected to internal, which is what      |
// |         |            |        | landed; Career's summary points at TrySetFocus, since ScheduleFor |
// |         |            |        | is no longer the public focus surface.                            |
// | 1.9     | 2026-08-07 | —      | Balance pass D1 (ERR-030-027): AdvanceAndPlayNextRound runs the   |
// |         |            |        | fixture day's own career day-steps pre-round, through the new     |
// |         |            |        | RunCareerDaySteps helper both callers share — slots 1-8 extracted |
// |         |            |        | from RunWorldTickInFixedOrder, idempotent per day via the two     |
// |         |            |        | live steps' own cursors, so the post-round re-run is a no-op.     |
// |         |            |        | Closes the recovery half of ERR-030-026: a player whose recovery  |
// |         |            |        | expires on matchday now plays it, tiers mean what they say, and   |
// |         |            |        | the occurrence draw sits on matchday morning where the FR-MD-010  |
// |         |            |        | appearance window (which never contains today) feeds it. Placed   |
// |         |            |        | after every guard so a refused call advances no cursor. #41's     |
// |         |            |        | step contract (FR-MD-022) is untouched — this is a #30 wiring     |
// |         |            |        | decision, the cheaper shape the balance-pass council converged    |
// |         |            |        | on over splitting the step and bumping the medical format.        |
// | 1.10    | 2026-08-07 | —      | Balance pass D2 (ERR-041-010(b)): after each fixture resolves,    |
// |         |            |        | RecordFieldedAppearances writes both clubs' fielded XIs into the  |
// |         |            |        | career's appearance record via SquadRating.StartingElevenPlayer-  |
// |         |            |        | Ids — the same single TrySelect walk, so the recorded eleven IS   |
// |         |            |        | the fielded eleven on both resolution paths.                      |
// | 1.11    | 2026-08-07 | —      | Balance-pass AR pass 1 (3L): RecordFieldedAppearances moves ABOVE |
// |         |            |        | the apply/emit/mark sequence — the only fallible call in the      |
// |         |            |        | block, and a throw after MarkFixturePlayed strands the round      |
// |         |            |        | unrecoverably; RunCareerDaySteps' seam list renumbered to the     |
// |         |            |        | spec's 0-12 order (slot 0 was missing, the tick was "9");         |
// |         |            |        | PlayThroughEngine's summary no longer states the retired          |
// |         |            |        | ERR-030-026 convention.                                           |
// | 1.12    | 2026-08-07 | —      | Balance-pass AR pass 2 (M): the fielded XIs come OUT of           |
// |         |            |        | ResolveFixture — the engine branch derives them inside            |
// |         |            |        | BootFixtureEngine one statement from the ConfigureSquads that     |
// |         |            |        | consumes the same squad instances, the quick-sim branch from the  |
// |         |            |        | very squads its rating reads — replacing the loop's second        |
// |         |            |        | SelectAvailable walk, which was an unenforced agreement with the  |
// |         |            |        | engine's configuration (the documented-not-structural class).     |
// |         |            |        | Slots 9-11 join the seam list. (Rows 1.11/1.12 were appended out  |
// |         |            |        | of order and swapped at AR pass 3 — L2.)                          |
// | 1.13    | 2026-08-08 | —      | Balance-pass AR pass 3 (L): the recording goes through the new    |
// |         |            |        | RecordFixtureAppearances pair form — BOTH clubs validated before  |
// |         |            |        | EITHER is written, so a refused away side no longer leaves the    |
// |         |            |        | home XI carrying an appearance for a fixture never applied.       |
// | 1.14    | 2026-08-08 | —      | Balance-pass AR pass 5 (M5, doc only): a stale "every career   |
// |         |            |        | until the dial is armed" sentence updated — the dial has been  |
// |         |            |        | armed since the balance pass.                                  |
// | 1.15    | 2026-08-08 | —      | Balance-pass AR pass 6 (M3 + L1): the constructor pairs the    |
// |         |            |        | career against the world clock (RequireCursorsWithinClock)    |
// |         |            |        | beside its KD-4 and coverage gates; three step-9 prose sites  |
// |         |            |        | corrected to step 12 (step 9 is the #32 scouting null seam    |
// |         |            |        | under pass 1's own renumbering).                              |
// | 1.16    | 2026-08-08 | —      | #28 T2a: optional ProgressionEngine; slot 1 LIVE (gathers the  |
// |         |            |        | #29 batch via PlayerCareerStates.GatherTrainingInputs and hands|
// |         |            |        | it to the FR-PG-021 batch AdvanceDay); the constructor REFUSES a|
// |         |            |        | separately-supplied ISquadProvider when a store is present and |
// |         |            |        | projects one from it instead (KD-4 single roster authority), and|
// |         |            |        | gates the store's coverage + its cursor vs the world clock     |
// |         |            |        | (ERR-028-007).                                                 |
// | 1.17    | 2026-08-09 | —      | AR pass 2 (H1 + M1), ERR-028-013: an EMPTY ProgressionEngine is |
// |         |            |        | no longer treated as a wired roster authority — it carries no   |
// |         |            |        | rosters, and treating it as wired made the pre-#28 save the save |
// |         |            |        | root deliberately WRITES impossible to resume, since            |
// |         |            |        | SeasonSaveContents.Progression is never null. The pairing rule   |
// |         |            |        | also splits: a career still needs a provider, but a populated    |
// |         |            |        | store now composes WITHOUT #29/#41 career state, which is what   |
// |         |            |        | makes slot 1's `_career == null` Neutral branch reachable — it   |
// |         |            |        | had been provably dead since it was written.                    |
// | 1.18    | 2026-08-10 | —      | AR pass 3 (ERR-028-015, High): the two-provider reference gate  |
// |         |            |        | on AdvanceAndPlayNextRound(ISquadProvider) was keyed on         |
// |         |            |        | `_career`, which v1.17's relaxation had just stopped being      |
// |         |            |        | equivalent to `_careerSquads`. A progression-only loop skipped  |
// |         |            |        | the gate entirely, so the day-0 bootstrap could resolve a round |
// |         |            |        | against attributes the store had grown away from — the          |
// |         |            |        | ERR-028-010 divergence, reopened by the fix one commit later.   |
// |         |            |        | Rekeyed to the provider the loop OWNS. Mutation-verified.       |
// | 1.19    | 2026-08-11 | —      | AR pass 6, M2(b). The per-player composition walk (ERR-028-007) |
// |         |            |        | gains PlayerCareerStates.RequireBirthWorldDayWithinClock beside |
// |         |            |        | RequireProgressionCursorWithinClock: a BirthWorldDay ahead of   |
// |         |            |        | the world clock is corrupt state (GrowthProjection would derive |
// |         |            |        | a negative age from it) and is now refused HERE, at composition,|
// |         |            |        | rather than left for a day step to reach GrowthProjection's own |
// |         |            |        | new M2(a) guard.                                                 |
// | 1.20    | 2026-08-13 | —      | #44 T2 (roadmap C2). The loop drives discipline at four points: |
// |         |            |        | the composed availability filter at the ERR-030-009 seam (both  |
// |         |            |        | clubs, BOTH resolution paths — ERR-044-002); the tap-fed         |
// |         |            |        | CardLedgerFold around an engine-resolved fixture, pumped INSIDE |
// |         |            |        | the tick loop because the tap is scoped to one tick; the        |
// |         |            |        | FR-DC-011 serving decrement per played club fixture; and the    |
// |         |            |        | FR-DC-017 boundary sweep after the roll's one fallible commit.  |
// |         |            |        | The fold is handed back UNCOMMITTED and committed AFTER the     |
// |         |            |        | serving decrement — the whole off-by-one contract lives in that |
// |         |            |        | order, and reversed it would let a player sent off in fixture N |
// |         |            |        | serve one match of his ban during the match he was dismissed    |
// |         |            |        | in. The discipline state is optional and UNPAIRED (no provider, |
// |         |            |        | no cursor, no day step), so null is byte-identical to pre-#44.  |
// | 1.21    | 2026-08-13 | —      | #44 C1/C2 adversarial review, H1 (ERR-030-036). Restore gains a  |
// |         |            |        | seventh parameter, disciplineOrNull, forwarded to the           |
// |         |            |        | constructor. Without it the documented restore path could not   |
// |         |            |        | carry SeasonSaveContents.Discipline at all, so a resumed loop   |
// |         |            |        | always had Discipline == null and the next Save wrote a         |
// |         |            |        | zero-entry DISC block over the file's live tally — every        |
// |         |            |        | outstanding suspension and yellow forgiven, silently, with the  |
// |         |            |        | frame still v6 and Load still succeeding. FR-DC-014 keeps no    |
// |         |            |        | ledgers, so nothing downstream can recompute them. The          |
// |         |            |        | destination-side refusal is the other half (SeasonSaveManager   |
// |         |            |        | v1.23).                                                          |
// | 1.22    | 2026-08-13 | —      | #44 C1/C2 adversarial review round 2 (M6/M11/L1, ERR-030-037).  |
// |         |            |        | **M6:** the serve+commit pair (OnClubFixturePlayed ×2 +         |
// |         |            |        | fold?.Commit) moves from BEFORE to AFTER MarkFixturePlayed —    |
// |         |            |        | both calls are fallible under a bound config, and running them  |
// |         |            |        | before the fixture was marked played meant a throw left it      |
// |         |            |        | UNPLAYED with both clubs' bans already decremented once; a      |
// |         |            |        | retried AdvanceAndPlayNextRound then replayed the fixture and   |
// |         |            |        | served every outstanding ban a second time, silently. The       |
// |         |            |        | serve-before-commit ORDER between the two calls (the off-by-one |
// |         |            |        | contract itself) is unchanged — only their position relative to |
// |         |            |        | MarkFixturePlayed moved. **M11:** RollToNextSeason's roster-sync|
// |         |            |        | site gains a comment naming FR-DC-013's two unwired methods     |
// |         |            |        | (DisciplineRules.MigratePlayerId / DropPlayer) and the id-reuse |
// |         |            |        | inheritance hazard a #28 boundary regen would hit — a retiree's |
// |         |            |        | vacated clubId*CLUB_SQUAD_SIZE+local id inherited by his regen  |
// |         |            |        | replacement, silently carrying the retiree's ban/yellows too.   |
// |         |            |        | Not wired (the roster-move hook it needs does not exist).       |
// |         |            |        | **L1:** deleted the RecordFixtureAppearances comment's inverted |
// |         |            |        | "(inside ResolveFixture)" sentence, which claimed serving runs  |
// |         |            |        | after the fold commits — backwards on both counts (Commit runs  |
// |         |            |        | after serving, and PlayThroughEngine hands the fold back        |
// |         |            |        | UNCOMMITTED). Locked by                                         |
// |         |            |        | SeasonLoopDisciplineTests.ANewBanEarnedThisFixtureIsNotServed-  |
// |         |            |        | ByThisSameFixture (v1.2 of that file).                          |
// |         |            |        | **CORRECTION (v1.23, M12):** "both calls are fallible" above is |
// |         |            |        | wrong — OnClubFixturePlayed reads no [GT] and cannot throw      |
// |         |            |        | under any bound config (L9); only fold.Commit is fallible. And  |
// |         |            |        | the ANewBanEarnedThisFixtureIsNotServedByThisSameFixture lock   |
// |         |            |        | cited above locks M7 (the ORDER between OnClubFixturePlayed and |
// |         |            |        | fold.Commit) — it is blind to M6 itself (the block's POSITION   |
// |         |            |        | relative to MarkFixturePlayed): moving the whole block back     |
// |         |            |        | above MarkFixturePlayed leaves that lock green. M6's position   |
// |         |            |        | claim had NO test that failed when reverted until v1.23.        |
// | 1.23    | 2026-08-13 | —      | #44 C1/C2 adversarial review round 3 (M12/L9/L10).              |
// |         |            |        | **M12:** added TestOnly_AfterHomeClubServed, invoked between    |
// |         |            |        | the home- and away-club OnClubFixturePlayed calls, so a test    |
// |         |            |        | can force a throw INSIDE the serve+commit block without         |
// |         |            |        | depending on DisciplineRules being fallible under today's       |
// |         |            |        | defaults. SeasonLoopDisciplineTests gains                       |
// |         |            |        | AThrowInsideTheServeAndCommitBlock_LeavesTheFixturePlayed_And-  |
// |         |            |        | DoesNotDoubleServeOnRetry, which asserts the fixture IS played  |
// |         |            |        | after the forced throw and that a retry does not re-serve the   |
// |         |            |        | same club's ban — VERIFIED by temporarily moving the discipline |
// |         |            |        | block back above MarkFixturePlayed and watching the new test go |
// |         |            |        | red, then restoring the fix. **L9:** the v1.22 M6 comment        |
// |         |            |        | corrected in place — OnClubFixturePlayed is not config-fallible.|
// |         |            |        | **L10:** the (f) boundary-sweep comment corrected — RollToNext- |
// |         |            |        | Season IS idempotent; the real hazard this ordering prevents is |
// |         |            |        | the sweep's FIRST run landing against a roll that then gets     |
// |         |            |        | refused, not a second run forgiving a second season.            |
// | 1.24    | 2026-08-13 | —      | #44 C1/C2 adversarial review round 4 (M17 + M16).               |
// |         |            |        | **M17:** PlayNextRound calls CardLedgerFold.RequireCommittable- |
// |         |            |        | Config once, with its other guards, before the fixture loop. M6 |
// |         |            |        | put the fallible commit AFTER MarkFixturePlayed, so a config    |
// |         |            |        | throw there strands the round PERMANENTLY (the retry's unplayed |
// |         |            |        | filter skips the fixture, the cursor never advances, F5 forever)|
// |         |            |        | and loses that fixture's whole card list — the outcome this     |
// |         |            |        | method's own appearance-record comment names as the reason a    |
// |         |            |        | fallible call must precede the mark, while M6's comment claimed |
// |         |            |        | "nothing is lost by running the pair last". Both comments and   |
// |         |            |        | #30 §3.4 now state the cost honestly; the ordering is unchanged |
// |         |            |        | (serve strictly before commit, both after the mark) and the     |
// |         |            |        | CAUSE is removed instead, since a bad [GT] is a property of the |
// |         |            |        | config and identical for every fixture in the round.            |
// |         |            |        | **M16:** TestOnly_AfterHomeClubServed — process-static mutable  |
// |         |            |        | state on a production class, invoked from the production round  |
// |         |            |        | loop mid-way through a persisted-state mutation — is DELETED.   |
// |         |            |        | The serve+commit collaborator is now the constructor-injected   |
// |         |            |        | IFixtureDisciplineDriver seam (FR-CS-051..054 name constructor  |
// |         |            |        | injection as the required alternative); production binds        |
// |         |            |        | RulesFixtureDisciplineDriver over the loop's own DisciplineRules|
// |         |            |        | and a test supplies a failing implementation. The M12 position  |
// |         |            |        | lock drives the seam instead of the static and still fails when |
// |         |            |        | the block moves back above MarkFixturePlayed.                   |
// | 1.25    | 2026-08-15 | —      | ERR-044-003 stage 1, owner decision. IFixtureDisciplineDriver.  |
// |         |            |        | OnClubFixturePlayed (and DisciplineRules') gains a required     |
// |         |            |        | int[] fieldedPlayerIds, and PlayNextRound passes each club the  |
// |         |            |        | XI it actually fielded, so the FR-DC-011 decrement skips a      |
// |         |            |        | player who took part. Reason: #30 §2.3 F9's back-fill can field |
// |         |            |        | a SUSPENDED player in extremis (AvailabilityComposition.        |
// |         |            |        | Reinstate) and this loop then served his ban for the very       |
// |         |            |        | fixture he played, so the appearance cost nothing — recorded as |
// |         |            |        | an open owner call at the C1/C2 landing, now decided. The XIs   |
// |         |            |        | are the SAME arrays ERR-041-010(b)'s appearance record already  |
// |         |            |        | consumed, so no second selection walk appears (AR pass 2's      |
// |         |            |        | parallel-surface finding); the derivation moves behind          |
// |         |            |        | FieldedXi, whose gate is the union of the two consumers rather  |
// |         |            |        | than _career alone — keyed on _disciplineDriver, the thing      |
// |         |            |        | PlayNextRound actually calls, so a substituted driver cannot    |
// |         |            |        | be handed a null eleven the production path would have filled.  |
// | 1.26    | 2026-08-15 | —      | AR round 4 fixes (M22 + L19). M22: PlayNextRound's round-level  |
// |         |            |        | [GT] pre-check routes through the new IFixtureDisciplineDriver. |
// |         |            |        | RequireCommittableConfig() member instead of calling the static |
// |         |            |        | CardLedgerFold.RequireCommittableConfig() directly — round 3's  |
// |         |            |        | own M12 defect recurring in the same method: DisciplineConstants|
// |         |            |        | is public static readonly and cannot be rebound in this process,|
// |         |            |        | so nothing could ever drive the static call through a failing   |
// |         |            |        | config, and deleting the call left the whole tree green.        |
// |         |            |        | RulesFixtureDisciplineDriver.RequireCommittableConfig is a      |
// |         |            |        | direct pass-through (no behaviour change on the production      |
// |         |            |        | path); ThrowOnFirstServeDriver gains the same pass-through so it|
// |         |            |        | still compiles against the widened interface. VERIFIED by       |
// |         |            |        | executing: temporarily deleting the                              |
// |         |            |        | `_disciplineDriver.RequireCommittableConfig();` call turns the   |
// |         |            |        | new RequireCommittableConfigDriver_RunsBeforeAnyFixtureIsResolved|
// |         |            |        | test red (the forced throw never fires), then restoring the call|
// |         |            |        | turns it green again. L19: the constructor's driver/tally guard  |
// |         |            |        | comment claimed "two answers to 'is discipline wired' in one    |
// |         |            |        | object" as if the guard closed the question fully, but the code |
// |         |            |        | only enforces PRESENCE pairing (both null or both non-null) —   |
// |         |            |        | it cannot and does not verify that a caller-substituted driver  |
// |         |            |        | wraps the SAME DisciplineState instance as disciplineOrNull,    |
// |         |            |        | since IFixtureDisciplineDriver is opaque. Comment corrected to  |
// |         |            |        | say precisely that: nullness is enforced, identity is a trusted |
// |         |            |        | convention every driver in this assembly happens to follow.     |
// | 1.27    | 2026-08-15 | —      | Reviewed-findings pass. M1/ERR-030-040: the M6 comment's "only  |
// |         |            |        | guard is clubId < 0" claim (L9) is stale since ERR-044-003      |
// |         |            |        | stage 1 added a second guard (fieldedPlayerIds == null);        |
// |         |            |        | corrected to name both and state why the null case is           |
// |         |            |        | structurally excluded — FieldedXi returns non-null exactly when |
// |         |            |        | _career != null || _disciplineDriver != null, the same          |
// |         |            |        | condition this block already runs under. A distant invariant,   |
// |         |            |        | not a local one: narrowing FieldedXi's gate, a third consumer,  |
// |         |            |        | or a resolution mode with a different XI derivation would each  |
// |         |            |        | reopen it. M5 (code half): FieldedXi's XML doc now records the  |
// |         |            |        | substitution dependency (STARTING eleven != who played) on BOTH |
// |         |            |        | its consumers — #41's appearance record AND, since ERR-044-003  |
// |         |            |        | stage 1, #44's serving exemption. SquadRating.cs v1.3 names     |
// |         |            |        | only the first; that file and discipline/ are out of this       |
// |         |            |        | assembly's scope, so their own notes are still owed.            |
// | 1.28    | 2026-08-15, later | — | Reviewed findings pass, L4. DisciplineConstants.               |
// |         |            |        | LEAGUE_COMPETITION_KEY -> LeagueCompetitionKey rename           |
// |         |            |        | (ALL_CAPS is reserved for [FIXED]; this constant is [CROSS]).   |
// |         |            |        | Two call sites updated. No behaviour change.                    |
// | 1.29    | 2026-08-16 | —      | ERR-044-014 (adversarial review, H1). IFixtureDisciplineDriver.|
// |         |            |        | OnClubFixturePlayed and its production implementation take the  |
// |         |            |        | club's roster ids beside the fielded eleven, because #44 no     |
// |         |            |        | longer derives club membership from PlayerId / CLUB_SQUAD_SIZE. |
// |         |            |        | New private RosterIds(Squad) mirrors FieldedXi, gated on        |
// |         |            |        | _disciplineDriver alone (#44 is its only consumer), and is fed  |
// |         |            |        | the UNFILTERED squad — the filtered one has exactly the         |
// |         |            |        | suspended players removed from it, so serving off it would make |
// |         |            |        | every ban unservable. ResolveFixture / PlayThroughEngine /      |
// |         |            |        | BootFixtureEngine gain two out parameters so the ids are        |
// |         |            |        | derived at the resolve→filter→configure site the XIs already    |
// |         |            |        | come from (AR pass 2's parallel-surface rule), not by a second  |
// |         |            |        | provider read in PlayNextRound. The M6 comment's guard          |
// |         |            |        | inventory goes two -> three and records why the new null guard  |
// |         |            |        | is structurally excluded too. No behaviour change on today's    |
// |         |            |        | packed ids over a full roster.                                  |
// | 1.30    | 2026-08-16, latest | — | Reviewed findings pass, findings A/B. PlayThroughEngine's   |
// |         |            |        | CardLedgerFold construction passes the new required             |
// |         |            |        | onPitchAgentIdCount parameter (ERR-044-022) —                   |
// |         |            |        | MatchEngineConstants.SQUAD_SIZE, the same cross-assembly value  |
// |         |            |        | SeasonLoopDisciplineTests already locks against                 |
// |         |            |        | CardLedgerFold.NO_PLAYER via NO_PLAYER_ID. Comment added noting |
// |         |            |        | this call site is where the ERR-044-023 boot-time precondition  |
// |         |            |        | on the seed is satisfied. No behaviour change.                   |
// | 1.31    | 2026-09-10 | —      | ERR-030-050: the #40 T1b finance state now lives on SeasonLoop,  |
// |         |            |        | constructor/Restore accept financesOrNull, and non-empty entries |
// |         |            |        | are normalized against the current SeasonState.ClubIds so the    |
// |         |            |        | persisted family is resumable before T2 wires its producer.      |
// | 1.32    | 2026-09-11 | —      | ERR-030-051 / #40 T2b: live keyed finance read/ledger commands;   |
// |         |            |        | settlement staged at (b') and installed only after the season    |
// |         |            |        | commit succeeds, preserving all-or-nothing boundary semantics.    |
// | 1.33    | 2026-09-11 | —      | T2b review: legacy empty initialization moved behind Restore;     |
// |         |            |        | ordinary generic composition is validation-only and fail-loud.    |
// | 1.34    | 2026-10-08 | —      | ERR-030-052 / #40 T3b1: slot 11a daily identity accounting before clock advance; no fixture-day replay or save cursor. |
// | 1.35    | 2026-10-08 | —      | PR #491 review: daily accounting publishes a staged array after all clubs succeed. |
// | 1.36 | 2026-10-09 | — | ERR-030-053: require final fixture day completion before season settlement. |
// | 1.37 | 2026-10-13 | — | T3b2: forward sole #40 config gate and day facts; parameter-only test seam shares guarded advance. |
// | 1.38 | 2026-10-18 | — | #31 T1: carry a cloned TransfersState (ctor/Restore transfersOrNull, SeasonTransfersCoherence, internal TransfersForSave); nothing drives it until T2. |
// | 1.39 | 2026-10-19 | — | ERR-028-025: step (d) LIVE — PrepareSeasonBoundary staged before (e), CommitSeasonBoundary after; (d′) PrepareRosterSync reads the planned rosters (PlannedSquads); FR-DC-013 retirement drop delivered; M11 resolved. |
// | 1.40 | 2026-10-20 | — | #31 T2: SubmitTransferBid (exact-value #40 staging, publish only on Accepted, the SeasonTransferRoster port); TransfersSnapshot; ApplyTransaction refuses TransferFee once #31 is wired; roll step (d″) stages #31's season boundary (aging, retiree/regen contract lockstep, spend reset, next window) and installs after BeginNextSeason. AR round 1 L2: version rows reordered. |
// | 1.41 | 2026-10-20 | — | ERR-031-011 (AR round 2): (d″) passes SummerWindowFor(roll day, nextCalendar.DayOfRound(0)) so the window close no longer depends on roll timing; SubmitTransferBid fails loud while ActiveMatch is non-null; its exception docs name ArgumentOutOfRangeException for F6 caller-contract violations; the RollToNextSeason summary lists (d″) and states KD-6 over persisted career state. |
// | 1.42 | 2026-10-20 | — | AR round 3 M13 (ERR-028-028): doc comment on Progression only — a read surface; roster moves go through SubmitTransferBid. No behaviour change. |
// | 1.43 | 2026-10-20 | — | AR round 3 S-L1/S-L4/T-L8: SubmitTransferBid's _activeMatch guard deleted (it could not fire on one thread and was a racy check-then-act across threads; the sim-thread-between-rounds contract is documented from the class's THREAD SAFETY note); the roll-time comment no longer says (d″) moves #31's contracts on a transfer; RollToNextSeason documents (d″)'s ArgumentException. |
// | 1.44 | 2026-10-20 | — | AR round 4 M13 (ERR-028-028 widening): doc comment on Progression only — every mutator (AdvanceDay, PrepareSeasonBoundary, CommitSeasonBoundary, CanMovePlayer/MovePlayer) is internal. No behaviour change. |
// | 1.45 | 2026-10-20 | — | AR round 4 S4-L2/L3/L5: the constructor's KD-4 refusal delegates to SeasonCalendar.RequireCursorInvariant (shared with League.CreateLoop; ParamName stays "season"); RollToNextSeason's ArgumentException doc lists all four (d″) causes and #28's worldDay-span refusal, plus SummerWindowFor's ArgumentOutOfRangeException; TransfersSnapshot and FinanceView state that they are sim-thread-only. |
// | 1.46 | 2026-10-20 | — | AR round 5 (doc comments only, no behaviour change): L17 Progression's doc names the mutators' real visibility (internal to PlayerProgression, visible to SeasonSave and the test assemblies via InternalsVisibleTo; CanMovePlayer is a predicate); S-L2 the constructor, Restore, RollToNextSeason and SubmitTransferBid list the InvalidOperationException / ArgumentException causes confirmed in source (cursor-vs-clock band, PrepareSettlement and StageFor uninitialized finances, #28 Prepare, PrepareRosterSync, BeginNextSeason); S-L4 ActiveMatch and AvailableTransferBudget are sim-thread-only; S-L5 AvailableTransferBudget is documented as the season ceiling (headroom = ceiling - TransfersSnapshot().CommittedSpendThisWindow). |
// | 1.47 | 2026-11-05 | — | T1 owner diagnosis and budget headroom; ERR-031-017 / ERR-030-059 / ERR-038-006. |
// | 1.48 | 2026-11-18 | — | Add opt-in stop checkpoints between complete season fixtures and match tick batches. |
// | 1.49 | 2026-11-18 | — | Read the shutdown checkpoint interval from the season constant catalogue. |
// | 1.50 | 2026-11-20 | — | #44 T3: quick-sim buffers both XIs' cards and commits them after ban serving. |
// | 1.51 | 2026-11-20 | — | #44 T3 review: route the probability preflight through the existing discipline driver. |
// | 1.52 | 2026-12-21 | — | Expose the existing filter and automatic starting XI as a read-only preview. |
// | 1.53 | 2026-12-21 | — | Document that the preview precedes any kickoff-day changes. |
// | 1.54 | 2026-12-22 | — | Compose the competition registry in the season save. |
// | 1.55 | 2026-12-22 | — | Require the loaded competition registry at Restore (ERR-030-060). |
// | 1.56 | 2026-12-23 | — | Refuse a second division until the career loop can advance it. |
#endregion
