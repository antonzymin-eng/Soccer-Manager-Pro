# Season & Competition Loop Specification #30 — Section 3: Algorithms

**Created:** July 22, 2026
**Last Updated:** December 31, 2026 (v2.34 — ERR-030-064: the codec checks clubs and results of finished seasons)
**Last Updated (prior):** December 31, 2026 (v2.33 — ERR-030-063: the roll keeps the finished season, and §3.6 saves it)
**Last Updated (prior):** December 30, 2026 (v2.32 — ERR-030-062: a fixture is marked played with its score)
**Last Updated (prior):** December 24, 2026 (v2.31 — ERR-030-061: a transfer also closes conferences about the player; queue order survives a save)
**Last Updated (prior):** December 24, 2026 (v2.30 — ERR-030-061: slot 3 empties each morale queue; a transfer drops undelivered deltas)
**Last Updated (prior):** December 23, 2026 (v2.29 — ERR-030-061: how #30 feeds #33 morale reasons)
**Last Updated (prior):** November 20, 2026 (v2.28 — #44 T3 defines quick-sim cards, their commit point, and scoreline compatibility.)
**Last Updated (prior):** November 18, 2026 (v2.27 — Describe shutdown checkpoints and discard of a cancelled round.)
**Last Updated (prior):** October 20, 2026 (v2.26 — ERR-030-057: §3.5 (d″) pseudocode guards a null #28 boundary and derives #31's window from the next calendar's opening fixture day; the (c′) note records that the window's close does not follow roll timing)
**Last Updated (prior):** October 20, 2026 (v2.25 — ERR-030-056: §3.5 gains step (d″), #31's staged boundary, and names `SubmitTransferBid` as ERR-030-005's mid-season roster commit)
**Last Updated (prior):** October 19, 2026 (v2.24 — ERR-028-025: step (d) LIVE — the staged #28 season boundary)
**Last Updated (prior):** October 9, 2026 (v2.23 — ERR-030-053: complete the final fixture day before settlement; preserve refused-roll atomicity)
**Last Updated (prior):** October 8, 2026 (v2.22 — finance slot 11a publishes only after every club succeeds)
**Last Updated (prior):** October 8, 2026 (v2.21 — finance slot 11a completes a day after fixture resolution; existing pre-round slots unchanged)
**Last Updated (prior):** September 11, 2026 (v2.20 — ERR-030-051: #40 T2b makes (b') live while preserving refused-roll atomicity by staging settlement until the fallible season commit succeeds)
**Last Updated:** August 18, 2026, even later still (v2.19 — **adversarial-review round-7 finding M7**,
spec-text only — no code change; the code was already correct): `PlayThroughEngine`'s pseudocode body
derived `homeXi`/`awayXi` via `StartingElevenPlayerIds(...)` directly — a call that never returns null —
while the serve-step comment two lines below justified skipping a null check on those same variables by
citing `FieldedXi`'s null-gating, a distinct producer (`SeasonLoop.cs:1721-1724`) that wraps
`StartingElevenPlayerIds` behind a `_career == null && _disciplineDriver == null` gate. The pseudocode's
own body therefore did not support the null-safety argument built on it. Fixed: `PlayThroughEngine` now
derives `homeXi := FieldedXi(home)` / `awayXi := FieldedXi(away)`, with `StartingElevenPlayerIds` named
as `FieldedXi`'s inner walk; §3.4.1's prose description of `ResolveRound` corrected to name the same
producer on the quick-sim path, so both resolution paths are stated to derive their XIs the same way.
Verified against `src/season-save/SeasonLoop.cs:1721-1724`.
**Last Updated (prior):** August 18, 2026, later still (v2.17 — **ERR-030-047** (adversarial-review round 6, H1,
spec-text only — no code change; the code was already correct): §3.4's normative pseudocode was never
updated when `ERR-044-014` (August 16, 2026) changed the call it specifies. The serve step still read the
two-argument `OnClubFixturePlayed(f.HomeClubId, homeXi)` / `(f.AwayClubId, awayXi)` and the fallibility
comment still said the method "has TWO guards", while the real signature has been
`OnClubFixturePlayed(int clubId, int[] clubPlayerIds, int[] fieldedPlayerIds)` with THREE guards —
`clubId < 0` (F2), `clubPlayerIds == null` (the ERR-044-014 addition) and `fieldedPlayerIds == null`
(ERR-044-003 stage 1) — and the **unfiltered-roster precondition ERR-044-014 introduced appeared NOWHERE
in this spec**: serving MUST read the UNFILTERED roster, because every id whose ban is being served is
precisely an id the availability filter has just removed, so a filtered roster makes every suspension
unservable — permanent, silently, no throw. Fixed on BOTH resolution paths: `PlayThroughEngine` resolves
`homeRoster`/`awayRoster` explicitly and derives `homeRosterIds := RosterIds(homeRoster)` /
`awayRosterIds := RosterIds(awayRoster)` off the unfiltered instances, returning the pair;
`ResolveRound(f, squads)` outputs the same pair from its own resolve → filter site; the serve step passes
`(clubId, roster, xi)` and carries the precondition as a normative MUST; the guard comment names all
three; §3.4.1 states both paths output the pair. Verified against `src/discipline/DisciplineRules.cs`
(lines 318–345, the three guards) and `src/season-save/SeasonLoop.cs` (lines 984–985, the three-argument
calls; `RosterIds` and both derivation sites) before writing.)
**Last Updated (prior):** August 18, 2026, later (v2.16 — reviewed-findings pass, one High (**H-A**): the proof
step v2.15 added to the §3.4 monotonicity lemma was itself UNSOUND in the very case this section names
as its headline — the `ERR-030-044` bench-depth case, where tier 2 is reached with a position-complete
XI and a completing singleton exists with NO position class short at all, refuting the step's "only
when"; and "`F`'s slot classes sum to the eighteen" is not a fact about `F`, so `|F| ≥ 17` did not
follow from it. Replaced with the direct derivation: `{c}` completing ⇒ `|F| + 1 ≥ 18` ⇒ `|F| ≥ 17`,
then two counting cases (XI already position-complete ⇒ every singleton completes; otherwise the
deficit is confined to one class and any completing set contains a completing singleton of that class).
Same conclusion, no false premise; the theorem, search, cap and code are unaffected. Each step verified
against `LineupSelector.TrySelect` and this section's own `ERR-030-044` block before writing.)
**Last Updated (prior):** August 18, 2026 (v2.15 — reviewed-findings pass, one Low (**L5**): the monotonicity
lemma's headline sentence quantified over every `|R*| ≥ 2` winner while its own premise proved only the
narrower claim, supersets of the one completing singleton `{c}` the search happens to find. The missing
step is added — a completing singleton pins the squad's whole shortfall to one position class, which
(a) forces `|F| ≥ 17` and (b) means any completing set of any size must itself contain a member of that
class, i.e. a completing singleton of its own — so the unrestricted conclusion now follows from the
section's own definitions rather than outrunning them. No algorithm, constant, or code changed; the
proof step was missing, not the result.)
**Last Updated (prior):** August 17, 2026, later still (v2.14 — reviewed-findings pass, two Lows: **L4** prefixes
the closed eleven-vs-eighteen `OPEN OWNER QUESTION` block with a `SUPERSEDED` marker so it reads as
history rather than as an open question sitting above its own answer; **L14** softens the ✅ DECIDED
block's "retires the eleven-vs-eighteen question **entirely**" to name precisely what the `ERR-044-003`
cover ladder retires — the reinstatement of a banned player — versus what still turns on the trigger
(whether a bench slot needs cover at all). Neither fix changes a decision, rule, algorithm, constant, or
line of code.)
**Last Updated (prior):** August 17, 2026, later (v2.13 — **H5 (High, reviewed adversarial-review finding): the
§3.4 beyond-cap owner decision was justified by a detector that does not exist.** v2.12's closing
sentence — "the branch is instrumented and locked, so that evidence arrives as a failing test, not as a
surprise" — was FALSE: the beyond-cap branch in `AvailabilityComposition.ChooseSuspendedCandidate` is a
bare early return with no counter, no event, no log, and no throw, and the only lock
(`CapFallbackExtremis_BeyondTheCandidateCap_StillTerminatesAndFieldsASquad`) constructs its thirteen
banned players in the test itself, so it cannot fire because a real season reached `m > 12`. The
sentence is rewritten to state that beyond-cap entry is currently undetectable in production, and the
missing detector is recorded as owed work under the "recorded, not fixed" convention — a recorded
counter or fail-loud on the branch plus a test asserting the counter moves — urgent at the W2 arming /
foul-and-card recalibration, which is expected to move the very card rate the revisit trigger watches.
The decision itself (degrade-to-greedy stays) is unchanged; only its stated justification is corrected.
Documentation only — no code change.)
**Last Updated (prior):** August 17, 2026 (v2.12 — **two OPEN OWNER QUESTIONS in §3.4 CLOSED by owner decision;
no rule, algorithm or constant changed.** (1) The eleven-vs-eighteen back-fill trigger, filed as
`ERR-030-044`'s open half: **keep the eighteen** — the short-bench posture is not built, because the
honest fix for a depleted club is cover (`ERR-044-003` stages 2–3: youth call-ups, then generated
low-attribute cover), which retires the question rather than answering it, and because narrowing the
probe without narrowing selection reproduces the divergence `LineupSelector.TrySelect` was collapsed to
one walk to prevent. (2) The beyond-cap branch: **degrade-to-greedy stays**, and refusing the fixture is
rejected — refusal breaks the twice-affirmed "never worse off than no filter at all" invariant to buy a
corner (`m > 12` concurrently suspended in one squad) that is unreachable at measured card rates. Both
recorded inline at the rule, so a reader meets the decision where the question was.)
**Last Updated (prior):** August 16, 2026, round 5 (v2.11 — a round-5 reviewed-findings pass, two findings, both
fixed. **M1 (annotation only):** v2.10's "`AvailabilityComposition.cs` (two sites)" undercounts — that
round-4 diff corrected THREE sites in that file, not two, and missed a NINTH site entirely
(`AvailabilityCompositionExtremisTests.cs`'s own `CapFallbackExtremis` comment, in a file the same
round-4 commit edited). Real corrected-site total: nine. Annotated in place at every record of the
undercount, not rewritten; the test file's stale comment itself reworded (its v1.4). **L-t3:** two
normative bullets in §3.4's Cap-search rule carried leftover review-severity labels — "Full-set probe
first (Low)." / "Allocation, not just walk count (Low):" — dropped; the findings' severities remain at
v2.10's row. No rule, guarantee, or normative text changed by either finding.)
**Last Updated (prior):** August 16, 2026, even later still (v2.10 — a round-4 reviewed-findings pass over the
`ERR-030-046` landing (six findings, all fixed). §3.4's Commit bullet stated a third case — every member
of `|R*| ≥ 2` completing on its own — with no proof it was ever reachable and no argument it would not
violate the theorem if it were. It is unreachable, and now says why: a **monotonicity lemma**, new above
the Commit bullet, that `LineupSelector`'s per-position top-`k` selection makes `dirty(R)` monotone
non-decreasing under adding candidates, so a completing singleton is already the GLOBAL minimum and a
`|R*| ≥ 2` winner whose every member singly completes cannot arise (verified: `thirdBranchReachable = 0`
over 6,858 oracle cases; collapsing the whole rule to `order[bestSubset[0]]` is behaviour-identical over
3,966 cases and 11/11 tests). The third Commit case is now a fail-loud refusal naming the lemma, not a
re-choice. A **fourth Commit case** is added for the previously undefined "no subset completes at all"
branch (⇒ commit the weakest candidate; the outer loop's own bound reports §2.3 F9), alongside a new
**full-set probe first** bullet that skips the whole `m·2^m` enumeration on that branch by the same
monotonicity argument. Both **"self-heals" residual statements were wrong in the same way** — the Cap
bullet and residual (ii) each said the beyond-cap fallback self-heals, true of the SEARCH resuming but
false of the GUARANTEE, since a greedily committed candidate is never revisited; both corrected, along
with the same wording at `SeasonSaveConstants.cs`, `AvailabilityComposition.cs` (two sites), and the
mirrored residual in `discipline-suspensions/{section-2,section-7}.md`. The Cost bullet gains an
**allocation** sentence (`m = 12` measured at ~74.5 ms / ~157 MiB transient vs ~0.22 ms / ~460 KiB at
`m = 4`). Code: `src/season-save/AvailabilityComposition.cs` v1.8, `SeasonSaveConstants.cs` v1.10,
`src/match-engine/SquadRating.cs` v1.6 (doc only — the falsified ERR-030-045 rationale in its own
"Why this seam exists" paragraph annotated, not deleted); tests:
`AvailabilityCompositionExtremisTests.cs` v1.3 (+2 mutant-killers at the `m == CAP` boundary and a tied
positive-dirty-count case, each verified by actually applying its named mutant and observing the test
fail, then reverting). `spec-error-log.md`'s `ERR-030-046` row annotated with this closure.)
**Last Updated (prior):** August 16, 2026, later still (v2.9 — **`ERR-030-046`**, an **escalated** High: the same
defect survived v2.7's and v2.8's fixes, so the third attempt was ruled rather than iterated. §3.4's
tier-2 within-tier rule is no longer an ordering key at all. v2.8's ascending-`PlayerRating` fallback is a
**global scalar** while `LineupSelector` selects **per position**, so where the fit squad is thin in the
globally-weakest banned player's position the blind pass presses exactly *him* back — into a slot no fit
player can contest — he starts, the reinstated-suspended probe is then unsatisfiable for every later
candidate, and pass 2 falls to roster order. Measured on generated mass-suspension fixtures, **≥ 476 of
1920** had a clean completing choice the algorithm missed. **Root-cause class:** an element-wise greedy
decision of a **set-valued** constraint — a squad is completed by a SET, whether that set starts a banned
man is a property of the SET, and no per-player scalar can express it. The rule becomes a **capped
exhaustive clean-completion search** over subsets of the still-removed candidates, with a stated
**theorem**: within the search bound the composed squad fields the MINIMUM achievable number of
reinstated-suspended players in its eleven — zero whenever any completing choice benches them all — so
one starts only in a **probe-verified forced start**. The residual is exactly two things: forced starts,
and the beyond-cap corner. `ERR-030-044`'s two-case and `ERR-030-045`'s three-case guarantee statements
are **SUPERSEDED**. New `[FIXED] SeasonSaveConstants.EXTREMIS_SEARCH_CANDIDATE_CAP = 12` — an algorithmic
probe budget, not a `[GT]`, not subject to KD-W1. Code: `src/season-save/AvailabilityComposition.cs` v1.7,
`src/season-save/SeasonSaveConstants.cs` v1.9; no change to `SquadRating` / `LineupSelector` /
`MatchEngine`. Locked by the new `WeakPositionExtremis` mutant-killer, observed failing at the pre-fix
tree. Cross-filed at #44 as an EXTENSION of `ERR-044-019`.)
**Last Updated (prior):** August 16, 2026, later (v2.8 — **`ERR-030-045`**, an adversarially-reviewed High
continuing v2.7's, spec + code same commit. §3.4's tier-2 within-tier key, **pass 3**. `ERR-030-044` left
it at "earliest roster position" and claimed the outer loop redeemed that, because "passes 1 and 2 still
decide the reinstatement that finally closes the gap". Both halves were false: fieldability is **monotone
in adding players**, so while a club is short by more than one NO candidate is fieldable and passes 1 and 2
are **structurally unreachable** — pass 3 decides every reinstatement but the last, blindly — and the
blindly reinstated man is then seen in every later candidate's eleven by `AnyReinstatedSuspendedStarts`,
which makes pass 1 unsatisfiable for the final pick too. Net behaviour at `k >= 2` was *exactly*
pre-`ERR-030-044`, in the case a mass-suspension club reaches most readily. Pass 3's key becomes
**ascending selector rank** — `SquadRating.PlayerRating`, a new delegation to
`LineupSelector.MeanAttribute` rather than a second rating formula in `season-save` — ties on earliest
roster position: monotone, hence safe on exactly the passes that get no probe. §3.4's "the stall is now
confined to the forced-start case" is corrected to the honest form: the stall is confined to a reinstatee
who is **actually fielded**, reached both by a single reinstatement with no benchable candidate and by a
`k >= 2` set in which every completing choice starts someone — **a minimisation, not a guarantee**. Code:
`src/season-save/AvailabilityComposition.cs` v1.6, `src/match-engine/SquadRating.cs` v1.5, locked by two
`AvailabilityCompositionExtremisTests` cases that fail at the pre-fix commit. Cross-filed at #44 as an
amendment to `ERR-044-019`.)
**Last Updated (prior):** August 16, 2026 (v2.7 — **`ERR-030-044`**, an adversarially-reviewed High, spec + code
same commit. **Two halves at §3.4's depleted-squad rule.** *(a) Trigger clarification, not a decision
change:* the probe this rule already names — `SquadRating.CanFieldStartingEleven` — is `LineupSelector`'s
FULL selection walk, eleven position-matched starters PLUS the seven-slot bench, so the extremis trigger
is "the club cannot field WHAT SELECTION REQUIRES" and tier 2 is reachable on **bench depth alone**. The
prose has said "field the formation" / "a fieldable eleven" since ERR-030-029 and #44 §2.3 says "cannot
take the field at all"; the mechanism both cite has always meant eighteen. Corrected to the mechanism; the
eleven-vs-eighteen *narrowing* (a short-bench posture) is recorded as the OPEN owner question, deliberately
not resolved here. *(b) Within-tier rule amendment, a defect correction:* tier 2's ordering key was
"earliest roster position", which on a bench-depth shortfall handed the rating-greedy selector whichever
suspended player sat first on the roster and **started** him — while §3.4's own rationale states that
reinstating a suspended player into play "stalls the suspension itself". An ordering key contradicting its
own rule's stated purpose is the ERR class, not a new owner decision. The key becomes "the first candidate,
in roster order, the selector would BENCH; earliest roster position only when no candidate choice keeps
every reinstated-suspended player out of the XI", with the three-pass form stated normatively. Tier 1, the
outer loop, the unfiltered limit and §2.3 F9 untouched. Code: `src/season-save/AvailabilityComposition.cs`
v1.5. Cross-filed at #44 as `ERR-044-019` (§2.3 / §7.2's one-case statement of the compromise corrected to
its true two-case form).)
**Last Updated (prior):** August 15, 2026, later still (v2.6 — **`ERR-030-042`**, a reviewed High from the
same reviewed-findings sweep: §3.4's depleted-squad rule stated ONE ordering key ("pressing the
least-injured players back in one at a time — ascending remaining recovery") and then asserted that
"#44/#36 contribute removals only and inherit the rule unchanged when they join — **#44 has**", while
`src/season-save/AvailabilityComposition.Reinstate` has implemented a TWO-TIER rule since the C1/C2
landing (injured first; a suspended player only when no injured one remains). An implementer following
§3.4 verbatim would have INVERTED the owner's decision silently, because the sole ordering key is
written only by #41 and a suspended-but-uninjured player keeps the `int` default 0 — sorting him to the
front. §3.4 now states the tiers as part of the rule #30 owns, requalifies the inheritance ("the
INVARIANT, not the ordering"), and carries the zero-default trap as an explicit MUST NOT. §2.3 F9's
parenthetical mirrored in the same commit. No code change — the code was already correct.)
**Last Updated (prior):** August 15, 2026, later (v2.5 — a reviewed-findings pass, two spec-text defects,
**`ERR-030-040`** and **`ERR-030-041`**, both spec + code same commit. **ERR-030-040 (M1):** §3.4's
`OnClubFixturePlayed` comment (and its mirror in `src/season-save/SeasonLoop.cs`) still said "its only
guard is `clubId < 0`" — stale since ERR-044-003 stage 1 added a second guard
(`fieldedPlayerIds == null`). Corrected to name both guards and state WHY the null case is structurally
excluded: `FieldedXi` returns non-null exactly when discipline is wired, the same condition this whole
block already runs under — a distant invariant, not a local one, that a narrower `FieldedXi` gate, a
third consumer, or a different-XI-deriving resolution mode would each be enough to break. **ERR-030-041
(M7):** §3.5 step (f)'s stated reason for the sweep's placement — "the sweep is NOT idempotent" — is
false; `DisciplineRules.RollToNextSeason()` sets `Yellows := 0`, so a second run is a no-op, exactly as
the code comment at the same site already said. The placement (after the one commit that can refuse the
roll) is right; only the stated reason was wrong. Corrected to the real reason: a FIRST run against a
roll that is then refused would sweep a discipline state for a season that never began.)
**Last Updated (prior):** August 15, 2026 (v2.4 — **ERR-044-003 stage 1**, owner decision: §3.4's
`AdvanceAndPlayNextRound` pseudocode passes `OnClubFixturePlayed` each club's fielded eleven
(`homeXi`/`awayXi`) rather than calling it with only the club id, and the surrounding comments
corrected — a ban decrements per played fixture the player did NOT appear in, not per played fixture
full stop, matching the amended `#44` FR-DC-011)
**Last Updated (prior):** August 13, 2026, later still (v2.3 — **`ERR-030-039` / M17, a fourth
adversarial-review pass over the #44 C1/C2 landing**: §3.4's `AdvanceAndPlayNextRound` gains the
round-level `RequireCommittableConfig()` step among its guards, and the M6 comment's implicit
"nothing is lost by running the pair last" is replaced by what that placement actually costs — a
throw from `fold.Commit` after `f.Played := true` strands the round PERMANENTLY and loses the
fixture's whole card list. The ordering is unchanged; the config cause is removed ahead of it.)
**Last Updated (prior):** August 13, 2026, later still (v2.2 — **L9, a third adversarial-review pass over the
#44 C1/C2 landing**: §3.4's M6 comment corrected — it claimed `OnClubFixturePlayed` was fallible under
a bound config alongside `fold.Commit`; `OnClubFixturePlayed` reads no `[GT]` and its only guard is
`clubId < 0`, never reachable from a real fixture, so only `fold.Commit` is fallible. Extends the
existing `ERR-030-037` row rather than allocating a new id.)
**Last Updated (prior):** August 13, 2026, later same day (v2.1 — **ERR-030-037** (M8, adversarial review over
the #44 C1/C2 landing): §3.4's `AdvanceAndPlayNextRound`/`PlayThroughEngine` pseudocode gained the
#44 loop it never had — the fold construction and per-tick pump inside `PlayThroughEngine`, and the
serve+commit pair sequenced AFTER `f.Played := true` (M6's fix) rather than omitted entirely; §3.5's
`RollToNextSeason` pseudocode gained step (f), the FR-DC-017 boundary sweep, installed after (e)'s
commits. An implementer following §3.4/§3.5 verbatim before this pass would have rebuilt the loop
with no discipline wiring at all, missing the one ordering that IS #44's off-by-one contract)
**Last Updated (prior):** August 13, 2026 (v2.0 — ERR-030-035's consumers half, #44 C1/C2 landing: §3.4's
three "#44 … join the same seam at their own T-phases" / "when they join" mentions corrected — #44
suspensions have joined, citing ERR-044-002/ERR-044-003 and the code sites; only #36 remains open)
**Last Updated (prior):** August 8, 2026, later still (v1.9 — ERR-030-030: §3.3 slot 1 and §3.5 step (d) corrected to reflect #28 T2a — the daily step is LIVE, the season-boundary roster mutation remains reserved)
**Last Updated (prior):** August 8, 2026, later same day (v1.8 — ERR-030-029 at balance-pass AR pass 12 M4: the depleted-squad back-fill rule, normative at the seam that owns it)
**Last Updated (prior):** August 8, 2026 (v1.7 — balance-pass AR pass 12 M1: §3.3's two stale prose clauses — "steps 1–7" and the only-world-tick-live byte-identity premise — corrected to the post-T2 loop)
**Last Updated (prior):** August 8, 2026, still later same day (v1.6 — balance-pass AR pass 7 L2: v1.5's pseudocode lines reordered below the F5 guards, matching §3.3.2's after-every-guard property and the code. Prior header below.)
**Last Updated (prior):** August 8, 2026, even later same day (v1.5 — balance-pass AR pass 6 L4: §3.4's pseudocode gains the pre-round `RunCareerDaySteps` line and the clock guard defining `worldDay`. Prior header below.)
**Last Updated (prior):** August 8, 2026, later same day (v1.4 — balance-pass AR pass 5 M2: §3.4 caught up with the loop it describes — the filter seam is LIVE, `PlayThroughEngine` shows the filtered squads + entry fatigue + the XI derivation, and the appearance-record step appears at its load-bearing position. Prior header below.)
**Last Updated (prior):** August 8, 2026 (v1.3 — balance-pass AR pass 4 header-currency fix: this header sat at v1.1 / July 27 while the table below carried v1.2 (Aug 7, ERR-030-027 — §3.3.2 pins the pre-round convention) and v1.3 (Aug 8, slots 2/4 marked LIVE) — two consecutive landings missed the bump, the exact drift class the v1.1 note below records this file fixing in itself.)
**Last Updated (prior):** July 27, 2026, later same day (v1.1 — back-props ERR-030-016/-017/-019/-020/-021/-022/-023/-024/-025 landed atomically with the ten-spec approval wave. **`ERR-030-025` is a REASSIGNMENT: this spec's #46 projector seam was authored as `ERR-030-015`, which #30's own T3 landing (roadmap A5) claimed first on main for the §3.5 calendar-rebuild fix while this branch was open — the id-collision class the wave itself documented, recurring live. Main's claim has precedence; the seam moved to `-025`.** **New §3.3.1 records the tick-order reconciliation**: `ERR-030-007` had been filed twice, leaving two step 7s, two step 8s and an orphaned `AdvanceDay` line, so the pinned order was not implementable as written. Also fixed here: this file carried **two bare `**Last Updated:**` labels** claiming v0.8 and v0.9 with different content — the same header-drift class the project has recorded before, and one that made the file self-contradictory about its own currency.)
**Last Updated (prior):** July 25, 2026 (v0.9 — ERR-030-010 §3.7 venue correction, found at #30 T0; prior v0.8 back-prop ERR-030-009 #44 availability-filter null seam in §3.4; prior v0.7 ERR-030-007, v0.6 ERR-030-006, v0.5 ERR-030-004, v0.4 ERR-030-003, v0.3 ERR-030-002, v0.2 PASS-1)
**Last Updated (prior):** July 25, 2026 (v0.8 — back-props ERR-030-008 board tick-order seam + ERR-030-009 JobSecurity derived band; prior v0.7 ERR-030-007 academy, v0.6 ERR-030-006 staff, v0.5 ERR-030-004, v0.4 ERR-030-003, v0.3 ERR-030-002, v0.2 PASS-1)
**Last Updated (prior):** July 27, 2026 (v1.0 — **ERR-030-015**: §3.5's boundary roll gains step (c′), the calendar rebuild it omitted, without which a rolled season is permanently unplayable; found at #30 T3. Also consolidates the TWO stale `Version` fields this header carried — the drift class `spec-error-log.md` v1.43 records. Prior v0.9 ERR-030-010 §3.7 venue correction; v0.8 back-props ERR-030-008/009; v0.7 ERR-030-007, v0.6 ERR-030-006, v0.5 ERR-030-004, v0.4 ERR-030-003, v0.3 ERR-030-002, v0.2 PASS-1)
**Version:** 2.31
**Status:** APPROVED
**Source:** `docs/tracking/season-competition-loop-design.md` v0.2

---

## 3.1 Deterministic round-robin fixture generation (FR-SN-001..004)

The **circle method** (polygon method) produces a single round-robin for `N` clubs in `N−1` rounds;
running it twice with home/away swapped yields the double round-robin (FR-SN-002).

```
Generate(clubIds[N], seed) -> Fixture[]:
    if N < 2: throw            # F1 / FR-SN-004
    ids := clubIds
    if N is odd:
        ids := clubIds + [BYE]  # phantom club; fixtures against BYE are dropped
        M := N + 1
    else:
        M := N
    ring := ids                 # the rotating circle; index 0 is the pinned position
    # Fixed circle rotation — index 0 pinned, the rest rotate. No RNG:
    # the seed selects only the *labelling* order below (§3.1.1), not the pairing structure,
    # so the single-league case needs no draw (FR-SN-027).
    firstLeg := []
    for round in 0 .. M-2:
        for i in 0 .. M/2 - 1:
            a := ring[i]; b := ring[M-1-i]
            if a != BYE and b != BYE:
                # home/away by round parity for a balanced first leg
                (home, away) := (round even) ? (a, b) : (b, a)
                firstLeg.append(Fixture{ round, home, away })
        rotate ring (index 0 fixed; others shift one position)
    # Second leg: same pairings, reversed venue, rounds offset by (M-1).
    secondLeg := [ Fixture{ f.round + (M-1), f.away, f.home } for f in firstLeg ]
    return firstLeg ++ secondLeg
```

**Determinism (FR-SN-001):** the rotation is a fixed integer schedule; there is no RNG in the
pairing. The output is a pure function of `(clubIds, seed)`.

### 3.1.1 Where the seed enters

For the single-league Stage-0 surface, the pairing structure is seed-independent (the circle
method is deterministic on its own). The `seed` selects only a **deterministic label permutation**
of `clubIds` before generation (so two seasons over the same club set differ in *which* club sits at
each ring position, hence the fixture order), drawn once from the season RNG sub-stream
(`DOMAIN_TAG_SEASON_LOOP`). If the permutation is the identity (a documented Stage-0 option), the
generator makes **zero** draws — FR-SN-027's "needs no draw for the single-league case" holds
exactly, and the RNG sub-stream is reserved for genuinely stochastic season events (#43 cup draws,
a rule that leaves a tie to a draw) rather than the schedule itself.

### 3.1.2 Serialization, not regeneration (FR-SN-028 / KD-5)

The concrete `Fixture[]` is **serialized into the season blob**. `Generate` runs once, at season
creation; a loaded season trusts the serialized list and never re-runs the generator. Its
determinism is a two-run creation-time test (§5), not a load-time recomputation.

## 3.2 League table update & tie-breaks (FR-SN-005..008)

```
ApplyResult(table, home, away, homeGoals, awayGoals):
    if home == away: throw                      # F2
    if homeGoals < 0 or awayGoals < 0: throw    # F2
    hr := table.row(home) or throw              # F2 (unknown club)
    ar := table.row(away) or throw
    hr.Played++; ar.Played++
    hr.GoalsFor += homeGoals; hr.GoalsAgainst += awayGoals
    ar.GoalsFor += awayGoals; ar.GoalsAgainst += homeGoals
    hr.GoalDifference = hr.GoalsFor - hr.GoalsAgainst   # recomputed, never accumulated
    ar.GoalDifference = ar.GoalsFor - ar.GoalsAgainst
    if homeGoals > awayGoals:  hr.Won++;  ar.Lost++; hr.Points += WIN_POINTS
    elif homeGoals < awayGoals: ar.Won++; hr.Lost++; ar.Points += WIN_POINTS
    else: hr.Drawn++; ar.Drawn++; hr.Points += DRAW_POINTS; ar.Points += DRAW_POINTS
```

`WIN_POINTS = 3`, `DRAW_POINTS = 1` (`[GT]`, App. A). `GoalDifference` is **recomputed** from GF−GA
each apply (never accumulated) so it cannot drift.

**Tie-break (FR-SN-007), a total order:**

```
Compare(a, b):   # returns a ordered-before b
    by Points   descending
    then GoalDifference descending
    then GoalsFor descending
    then ClubId ascending          # final deterministic tiebreak — clubIds are unique, so never equal
```

`ClubId` ascending as the last key makes the order **total** (no two rows ever compare equal, since
`ClubId` is unique per club — F2 guarantees each club appears once). `OrderedView()` returns a
read-only sorted copy (FR-SN-033 observer-neutrality — sorting a copy never mutates the stored rows).

## 3.3 Calendar cursor & the day-advance tick order (FR-SN-009..012 / KD-2)

```
AdvanceToNextFixtureDay():
    targetDay := Calendar.dayOf(Calendar.NextRoundIndex)
    while WorldStore.CurrentWorldTick < targetDay:       # CurrentWorldTick is uint (WorldStore)
        RunWorldTickInFixedOrder()          # KD-2 — one calendar day
    # cursor is now AT the fixture day; its OWN day-slots have NOT run — they run pre-round
    # inside AdvanceAndPlayNextRound (§3.3.2 / ERR-030-027); the caller runs it next (§3.4)

RunWorldTickInFixedOrder():                 # the KD-2 choke point — pinned order
    # 0. facilities    (#53)  — NULL SEAM today (ERR-030-020 — AdvanceFacilityDay: upgrade-completion
    #                           latch. Numbered ZERO, not inserted as a new "1": #53 must precede every
    #                           same-day consumer of a facility-derived input (#29 step 2, #41 step 4,
    #                           #42 step 7), and renumbering to achieve that would invalidate the step
    #                           numbers six APPROVED specs and the frozen ERR log cite BY NUMBER. See
    #                           the conflict note below)
    # 1. progression   (#28)  — LIVE (T2a, August 8, 2026: SeasonLoop.RunCareerDaySteps gathers the
    #                           batch through PlayerCareerStates.GatherTrainingInputs and hands it to
    #                           ProgressionEngine.AdvanceDay here, before slot 2 — see §3.3.2)
    # 2. training      (#29)  — LIVE (T2, August 6, 2026: SeasonLoop.RunCareerDaySteps drives
    #                           PlayerCareerStates.AdvanceTrainingDay here — see §3.3.2)
    # 3. human-systems (#33)  — NULL SEAM today (ERR-030-061 — live at #33 T2: drain the morale-delta
    #                           producers, build each player's standing values, then
    #                           AdvanceHumanSystemsDay — see §3.3.3)
    # 4. injuries      (#41)  — LIVE (T2, August 6, 2026: AdvanceMedicalDay, armed at the balance
    #                           pass — see §3.3.2. ERR-030-002 — after #28/#29 so the injury-risk
    #                           assembly reads the day's updated fatigue/condition; before the world-day tick)
    # 5. transfers     (#31)  — NULL SEAM today (ERR-030-004 — a deep-tier position reservation: minimal
    #                           transfers are command-driven (SubmitBid), so this seam is empty until the
    #                           deep tier's daily in-flight-negotiation / rival-bid processing; positioned
    #                           after the per-player systems and before the world-day tick)
    # 6. staff         (#34)  — NULL SEAM today (ERR-030-006 — a deep-tier position reservation: #34's
    #                           scaffold projections are pull-based (threaded into #29/#41 when their inputs
    #                           are built), so this seam is empty until the deep tier's daily candidate-pool /
    #                           in-flight-hiring processing; positioned after transfers and before the tick)
    # 7. academy       (#42)  — NULL SEAM today (ERR-030-007 — the youth-intake step: a one-shot
    #                           latched on LastIntakeWorldDay, so on all but one day per intake period
    #                           it is two integer comparisons and a return; positioned after staff and
    #                           before the world-day tick)
    # 8. board         (#45)  — NULL SEAM today (ERR-030-008 — the board-confidence day step:
    #                           one integer drift per modelled club, positioned after academy and before
    #                           the world-day tick. Goes live at #45's own T2, like #42's seam)
    # 9. scouting      (#32)  — NULL SEAM today (ERR-030-022 renumbered this from the duplicate "7" the
    #                           ERR-030-007 collision produced. A deep-tier position reservation: #32's
    #                           minimal tier is the fog-off omniscient identity (no assignment can exist),
    #                           so this seam is empty until the deep tier's daily assignment progress
    #                           (`AdvanceScoutingDay`); its own rationale requires only "after staff",
    #                           which 9 satisfies without moving any other slot)
    # 10. media expiry (#35)  — NULL SEAM today (ERR-030-022 — the conference-window / pending-question
    #                           expiry step. After scouting, before the world-day tick)
    # 11. tenure       (#54)  — NULL SEAM today (ERR-030-021 — EvaluateTenure. Positioned after board
    #                           (step 8) because it READS the day's board confidence; the terminating
    #                           decision itself is #54's, not #30's)
    # 11a. finance (#40 T3b1) — LIVE only at day completion, outside pre-round replay:
    if initialized finance entries exist:
        staged := PrepareDailyRevenue(finance entries, ClubFinancesConstants.DEEP_REVENUE_ENABLED)
        # PrepareDailyRevenue calls AccrueDailyRevenue(entry, 0L, 0L, gate) for each club;
        # no live entry changes if any club fails.
        finance entries := staged
    # 12. world day — advances only after daily accounting succeeds
    WorldStore.AdvanceDay()
```

**KD-4 invariant:** `Calendar.dayOf(NextRoundIndex) ≥ WorldStore.CurrentWorldTick` always; a restore
re-checks this and fails loud (F4). The Wave-2+ seams (the slots at 0–11) are **documented positions**, not
interfaces — #33/#31/#34/#32/#35/#42/#45/#53/#54 each slot into a pre-declared slot when they land
(#28, #29 and #41 already HAVE — slots 1/2/4, live since #28 T2a and #29/#41 T2, §3.3.2), so a wrong order
here would force a re-pin across every Wave-2+ spec (§7). The injuries seam (step 4, appended by ERR-030-002
at #41's approval) is positioned after #28/#29 so its occurrence-risk assembly reads the day's updated
training-fatigue / condition, and before the live world-day tick. The transfers seam (step 5, appended by
ERR-030-004 at #31's approval) is a **deep-tier position reservation** — minimal #31 transfers are
command-driven (`SubmitBid`), so the seam is empty until the deep tier's daily negotiation/rival-bid
processing; it is positioned after the per-player systems and before the world-day tick. The staff seam
(step 6, appended by ERR-030-006 at #34's approval) is likewise a **deep-tier position reservation** — #34's
scaffold projections are pull-based (threaded into #29/#41 when their inputs are built), so the seam is empty
until the deep tier's daily candidate-pool / in-flight-hiring processing; it too sits after transfers and
before the world-day tick. The academy seam (step 7, appended by ERR-030-007 at #42's approval) is the
youth-intake step: unlike steps 5–6 it becomes live at #42's own T-phase rather than only at a deep tier,
but it is a **one-shot latched on `LastIntakeWorldDay`**, so on every day but one per intake period it is
two integer comparisons and a return. The board seam (step 8, appended by ERR-030-008 at #45's approval)
is the board-confidence day step — like the academy seam it goes live at #45's own T-phase rather than only
at a deep tier, and it costs one bounded integer drift per **modelled** club (the minimal tier models the
managed club only). A no-fixture day's advance is **byte-identical to the world** of
a bare `WorldStore.AdvanceDay()` (FR-SN-026 / KD-8) — since #29/#41 T2 the career day-steps also run
(slots 2/4), but their state lives in the career sub-blobs, not the world blob, so the world-digest
identity FR-SN-026 pins is unchanged.

**Finance publication (slot 11a):** #30 installs the detached result returned by
`SeasonFinanceRuntime.PrepareDailyRevenue` only after every club succeeds, before advancing the
world clock. A finance refusal preserves the live finance array and day for retry; all-club staging
remains mandatory when T3b2 supplies non-zero amounts (#40 §3.6).

### 3.3.1 Tick-order reconciliation (ERR-030-022, July 27, 2026)

**The order above was internally broken before this reconciliation**, and it was broken in the way a pinned
sequence breaks: silently, by two independent back-props claiming the same slot. `ERR-030-007` was filed
**twice** — once for #42's academy step and once for #32's scouting step — so the block carried **two step
7s and two step 8s**, plus an orphaned `AdvanceDay` comment line at 9 followed by a second at 8. A reader
implementing it verbatim could not have produced a defensible order, and every one of the six specs that
cites a step by number was citing into an ambiguous list.

Reconciled here: **#32 scouting moves to step 9** (its own stated rationale asks only for *"after staff"*,
which 9 satisfies), the duplicate `AdvanceDay` line is deleted, **#35 media expiry is appended as 10**,
**#54 tenure as 11**, and `AdvanceDay` becomes **12**. `FR-SN-034`'s enumeration is extended to match.

**The conflict this reconciliation had to resolve, recorded because the resolution is a judgement:**
`ERR-030-020` (#53 facilities) requires its step to precede every same-day consumer of a facility-derived
input — steps 2, 4 and 7 — and says to renumber the steps below it. `ERR-030-022` (#35) requires that the
slots approved specs cite **by number** not move. **Both cannot be satisfied by inserting a new step 1.**
Resolved by numbering the facility step **0**: it precedes every consumer, and steps 1–8 keep the numbers
#41, #31, #34, #42, #45 and #32 already cite — as does the frozen ERR log, whose historical entries cannot
be re-dated. A step numbered 0 is unusual; **a renumber that silently invalidates six approved specs'
citations is worse**, and the alternative — patching all six — would edit approved text to accommodate a
numbering preference rather than a design need.

**Errata recorded against this log's own history** (ERR-030-022, filed with #35): `ERR-030-007` was used
for two different changes (#42's academy step, #32's scouting step) and `ERR-030-009` for two more (#45's
`JobSecurity` band, #44's §3.4 availability filter). Both duplications are preserved as-filed — the
historical entries are frozen records — and are noted here so a reader resolving an id against this
section finds the ambiguity documented rather than discovering it.

### 3.3.2 Where the round sits in the day order (ERR-030-026 / ERR-030-027, August 7, 2026)

The slot list above has **no slot for "play the round"** — a round is resolved by a separate command
(§3.4), not by the day advance — so where a fixture sits relative to the fixture day's own slots had
to be pinned explicitly. ERR-030-026 found it emergent (it fell out of `AdvanceToNextFixtureDay`'s
loop condition, producing play-the-round-then-process-matchday, which ran every injury one matchday
longer than its assigned tier); the convention adopted there was interim, with the resolution
deferred to the #29/#41 balance pass. **The pinned convention (ERR-030-027): the fixture day's own
slots 0–11 run at the top of `AdvanceAndPlayNextRound`, before selection and resolution; step 12
(the world-day tick) still runs on the NEXT advance.** Consequences, in order of intent:

- **Recovery lands before selection.** A player whose #41 recovery expires on matchday is available
  for that round — tiers mean exactly what they say, with no absorbed one-day bias for the balance
  pass to fit constants through.
- **The occurrence draw sits on matchday morning.** A player drawn injured on the fixture day is a
  pre-kickoff training-ground loss, filtered by selection. Match participation reaches the draw
  through the FR-MD-010 appearance window, which by construction never contains the current day —
  a match played on day *d* first feeds the draw on day *d+1*. One day of latency in a multi-day
  rolling window, in exchange for keeping #41's one-atomic-step-per-player-day contract (FR-MD-022)
  untouched.
- **The re-run is a no-op.** Both live steps are idempotent per day via their own cursors (F6), so
  the next advance re-entering the same world day advances nothing twice. `AdvanceAndPlayNextRound`
  runs the slots only after every one of its guards, so a refused call advances no cursor.

### 3.3.3 How #30 feeds morale (ERR-030-061, December 23, 2026; live at #33 T2)

#33 remembers why a player is happy or unhappy (#33 KD-9). #30 supplies the facts, as values. With #33 unwired,
nothing below runs. Everything except the producer calls MUST be
connected in one landing, #33 T2, because a missing part fails silently. Each producer's own landing (#35 T2, #46 T3)
MUST connect its slot-3 drain and its transfer drop together.

**1. Each day, at slot 3.**

```
for each producer in MoraleDeltaProducers, in one fixed order:      # {#35, #46}, each from its own landing
    for each player p in ascending PlayerId:
        while producer.TryTakePendingDelta(p, out d):                # oldest first, until none is left
            humanSystems.RecordReason(p, producer.Cause, d)
for each player p in ascending PlayerId:
    standing[LongInjury] := LongInjuryStandingPermille(recoveryRemaining(p))     # #33 §3.1.1 over the #41 value
    humanSystems.AdvanceHumanSystemsDay(p, new HumanSystemsDayInput(standing), worldDay)
```

- **ERR-030-024's sum and clamp are retired.** Each producer has its own #33 cause with its own cap, so there is
  no shared field to overflow and the player can see which cause applied.
- **Each pass empties the queue.** One call returns one delta, and a player can have several waiting, for example
  after two press answers. Taking only one would deliver the next a day late, after a fade, and change morale.
  Oldest first is part of the contract, across a save too, because the cap makes order matter: from 0 with a cap of 100, `+150` then
  `−30` gives 70, and `−30` then `+150` gives 100.
- **The drain also runs on the fixture day's second pass** (§3.3.2), where the day step is a no-op. An answer
  given after the first pass is therefore recorded that day and acts on the next, not lost.
- Slot 3 runs before slot 4, so the injury value is the one #41 committed on the **previous** day. With #41
  unwired it is 0.

**2. After each fixture (§3.4).** #30 classifies the fixture for each club and calls #33 `RecordClubResult` with
that club's unfiltered roster ids. Slot 3 has already run on a fixture day, so the result first acts the next day.

```
gap := homeElevenMean + ResultExpectationHomeAdvantage − awayElevenMean      # rating points, float
home := gap ≥  ResultExpectationGap ? Favourite : gap ≤ −ResultExpectationGap ? Underdog : Even
away := the mirror of home (Favourite ↔ Underdog)
```

`homeElevenMean` and `awayElevenMean` are `SquadRating.StartingElevenMean` (range 1 to 20) of the **available**
squads the fixture was resolved with, on both resolution paths. Expectation MUST NOT read the scoreline, the
simulation's random draw or morale. **Worked example:** home 12.0, away 11.0, gap `12.0 + 0.5 − 11.0 = 1.5`, so the
home club is the favourite and the away club the underdog. With the venues swapped, `11.0 + 0.5 − 12.0 = −0.5`, so
both are even.

**3. After a completed transfer.** When `SubmitTransferBid` (§3.5) returns `Accepted`, for a buy and for a sale:

```
for each producer in MoraleDeltaProducers:  producer.OnPlayerDeparted(playerId)      # #35 FR-ME-035, #46 FR-NW-028
humanSystems.OnClubChanged(playerId)                                                 # once (#33 FR-HS-033)
```

- **The producer call is needed because the player keeps his id.** Without it, slot 3 would record an undelivered
  old-club effect the next day, after `OnClubChanged` had cleared his reasons.
- **It covers effects that do not exist yet.** The producer drops what is waiting and also closes anything that could
  still create an effect from before the move. For #35 that is an unanswered conference about the player.
- `OnClubChanged` MUST be checked as callable before the roster commit, so it cannot fail after it.
  `OnPlayerDeparted` does nothing for a player with nothing waiting or open, and never fails.
- A refused bid drops and records nothing.

## 3.4 Playing a round (FR-SN-012..013b / KD-9)

**Cooperative shutdown.** The owned-squad `AdvanceAndPlayNextRound(CancellationToken)` entry
checks the host's token before mutable round work, between fixtures, between complete batches of
engine ticks, and before advancing the round cursor. Each engine tick completes its discipline
observation before a checkpoint. Cancellation does not enter engine state, the RNG or a save.
If observed, it throws `OperationCanceledException` after clearing the active match. The host
owns an exclusive, discardable loop and MUST abandon it without publishing or saving it. Matchday
preparation and any earlier fixtures may already have modified the discarded loop. Resume by
loading the last completed save into a fresh loop. The two existing non-cancellable entry points
and the full-round result order remain authoritative for completed commands.

A fixture-day begins by running the day's own KD-2 slots pre-round (§3.3.2 / ERR-030-027), then
resolves the **whole round** — every one of its `N/2` fixtures — and applies **all**
their results to the table. Resolving only a subset would leave the unplayed clubs' rows undefined
(the App. C 4-club round 0 = {10v13, 11v12}; playing only 10v13 never gives 11/12 a round-0 result).
The managed club's fixture runs through the full `MatchEngine`; the rest through the round-resolution
model (§3.4.1). The resolve→*filter*→configure seam (ERR-030-009; FR-SN-013) is **LIVE**: #41's
FR-MD-023 availability filter has occupied it since the #29/#41 T2 wiring, applied to **both** clubs
of **every** fixture on **both** resolution paths (the engine boot and the quick-sim rating alike) —
not only the managed squad. #44 suspensions **have joined** the same seam (ERR-044-002, ERR-030-035,
C1/C2, August 13, 2026); #36 international call-ups join it at its own T-phase.

**The filter seam admits more than one consumer** (ERR-030-016, filed at #36's approval): #44
suspensions and #36 international call-ups both reduce the available squad at this point — #44's
removal now lives at `src/discipline/Availability.cs`, gathered alongside #41's at #30's own
`src/season-save/AvailabilityComposition.cs`. **They compose
order-independently *because both are removals*** — set intersection commutes — and that is stated here as
a **property to preserve rather than an accident to rely on**: a future non-removal filter, one that adds
or substitutes a player, would need an **explicit order** and cannot simply join the list. The composition
also carries a shared obligation neither filter owns alone: a squad reduced **below a fieldable eleven by
the composition** is a #44/#36/#30 concern at this seam, not either filter's private business.

**The depleted-squad rule (ERR-030-029, at the balance-pass AR pass 12 — settling the obligation above,
which the code had settled unilaterally at #29/#41 T2 while #36 §2 F7 and §5 T-NT-I-005 were still
waiting on it):** when the composed filters leave a club unable to field **what selection requires**,
the seam back-fills by **pressing removed players back in one at a time**, in the tier order below,
probing the engine's own selector (`SquadRating.CanFieldStartingEleven`) after each, so fieldability is
asked of the selection rule that will actually run rather than answered by a second, parallel rule at
the seam. Back-filling to a player COUNT would be wrong: selection refuses a position-incomplete squad
outright (KD-L3), so eighteen fit outfielders with no goalkeeper would stop the season. In the limit
the back-fill is the whole squad — the unfiltered behaviour — so **the composed filter can never leave
a club worse off than having no filter at all**. If even the whole squad cannot satisfy selection, the
seam **fails loud** (`InvalidOperationException`, §2.3 F9) — that is a roster-integrity bug, not a
football outcome.

> **What "what selection requires" means, exactly — and why this rule's own prose said something
> narrower (`ERR-030-044`, trigger clarification, NOT a change of decision).** The probe named one
> paragraph above is `SquadRating.CanFieldStartingEleven`, and that is `LineupSelector`'s **full
> selection walk**: eleven position-matched starters **plus** the seven-slot bench —
> `PLAYERS_PER_TEAM + SUBSTITUTES_PER_TEAM` = **eighteen** players, position-complete in the starting
> eleven. This rule's prose has said "unable to field the formation" / "a fieldable eleven" since
> ERR-030-029, and #44 §2.3 says "cannot take the field at all"; **the named mechanism has always meant
> eighteen and the prose has always read as eleven.** The consequence is not cosmetic: a club with
> **seventeen** fit, position-complete players can field a perfectly legal XI and still reach the
> back-fill, needing an eighteenth body for the **bench**. Tier 2 is therefore reachable on **bench
> depth alone**, which is what made the within-tier defect below possible. The mechanism is
> authoritative; the prose is corrected to it.
>
> **SUPERSEDED August 17, 2026 — closed by the ✅ DECIDED block immediately below; kept only as history, not as an open question.**
>
> **OPEN OWNER QUESTION, recorded not resolved: should the trigger be narrowed to the eleven?** A
> short-bench posture — refuse to back-fill for bench slots and let a depleted club play with five
> substitutes, or four, or none — is a defensible football answer and would make the extremis tier
> markedly rarer. It is **not** taken here, because it is a change to what a fixture *is*
> (`ConfigureSquads` and every consumer of `LineupPlan` assume a full bench today) and because
> narrowing the probe without narrowing selection would produce exactly the divergence
> `LineupSelector.TrySelect` was collapsed to one walk to prevent (#41 T2 AR pass 1's H3). Filed with
> `ERR-030-044` as the open half; until it is decided, the trigger is the full selection walk and this
> rule is written against that.
>
> **✅ DECIDED August 17, 2026 (owner): keep the eighteen. The short-bench posture is not built.** The
> trigger stays `SquadRating.CanFieldStartingEleven`'s full selection walk, and this rule is now written
> against that permanently rather than provisionally. Two reasons, recorded because the football argument
> for narrowing is real and should not have to be re-made from scratch: (1) the honest fix for a depleted
> club is **cover, not a shorter bench** — youth call-ups and generated low-attribute cover
> (`ERR-044-003` stages 2 and 3) put bodies on the bench ahead of any suspended or injured player, which
> retires the **reinstatement** half of the eleven-vs-eighteen question — once generated cover exists, a
> banned player is never pressed back to fill a bench slot — without retiring the trigger itself: the
> eighteen-player selection walk still decides whether a bench slot counts as needing cover in the first
> place, so a short-bench mechanism built now would be thrown away when that ladder lands. (2) The change is engine surgery, not a
> predicate edit — `ConfigureSquads` and every consumer of `LineupPlan` assume a full bench, and
> narrowing the probe without narrowing selection reproduces the exact divergence
> `LineupSelector.TrySelect` was collapsed to one walk to prevent. `ERR-030-044`'s open half is closed
> by this decision.

**Reinstatement proceeds in TIERS (ERR-030-042).** The tier decides *who is eligible* to be pressed
back at all; the ordering key only ranks players *within* the eligible tier. As implemented at
`src/season-save/AvailabilityComposition.Reinstate`:

- **Tier 1 — the merely injured** (removed by #41 and not also suspended): ascending remaining
  recovery, ties broken by earliest roster position. This is the ordinary path; a club is almost never
  depleted past it.
- **Tier 2 — the suspended** (removed by #44, whether or not also injured): eligible **only when no
  tier-1 player remains and the club still cannot satisfy selection**, then by the within-tier rule
  ruled at `ERR-030-046` below — **not an ordering key at all, but a capped exhaustive search for a
  completing SET of reinstatements that starts the fewest suspended players**, of which one member is
  committed per pass. #44 §2.3 states the tier order in its own words, and #44 §7.2 records it
  as the owner's decision, taken in preference to the deferral queue (refusing the fixture) that spec
  had previously recorded as the alternative.

> **`ERR-030-044`, within-tier rule amendment (a defect correction, NOT a new owner decision).** Tier 2
> previously ordered by **earliest roster position**, full stop. Because the trigger is the full
> selection walk (above), tier 2 fires on **bench depth alone** — and the reinstated player does not go
> onto a bench, he goes into the **pool the rating-greedy selector draws the starting eleven from**. The
> roster-order key therefore hands the selector whichever suspended player happens to sit first on the
> roster, and if he is any good the selector **starts** him: a club that was seventeen fit and one bench
> short fielded its best banned man, in a fixture it could have played legally without him. This rule's
> own rationale, three paragraphs down, states that a suspended player reinstated into play "stalls the
> suspension itself" — so the stated ordering key produced **exactly the outcome the same rule's
> rationale forbids**, which is why this is filed as an `ERR` rather than raised as an owner question:
> an ordering key that contradicts its own rule's stated purpose is a defect in the key.
>
> `ERR-030-044` amended the key to a three-pass probe (benchable candidate / fieldable-at-all /
> roster-order fallback) and `ERR-030-045` re-keyed its third pass to ascending selector rank. **Both are
> superseded by `ERR-030-046` below, which retires the notion of a within-tier ordering key entirely.**
> The diagnosis above stands unchanged and is what the search is built to satisfy; what does not stand is
> either spec's account of the *rule*, and neither pass list is normative any longer. Tier 1's key, the
> outer loop, the never-worse-than-unfiltered limit and the §2.3 F9 terminal refusal were untouched by
> all three landings.

> **`ERR-030-046` — the within-tier RULE (escalated; supersedes the `ERR-030-044` and `ERR-030-045` pass
> lists above).** The same defect survived two successive fixes, so the third attempt was ruled rather
> than iterated, and the ruling changes the *shape* rather than the key. `ERR-030-045`'s ascending
> `SquadRating.PlayerRating` is a **global scalar**, while `LineupSelector` selects **per position**. Where
> the fit squad is thin in the globally *weakest* banned player's position — five midfielders rated 5–7
> against a banned midfielder rated 8, say, with the other banned players defenders that five fit
> defenders outrank — the blind pass presses exactly him back, into a slot no fit player can contest; he
> **starts**; the reinstated-suspended test is then unsatisfiable for every later candidate, and the
> fieldable-at-all pass takes the final pick in roster order. Measured on generated mass-suspension
> fixtures, **at least 476 of 1920** had a clean completing choice the algorithm did not find.
>
> **The root-cause class, which is why a third key was refused:** an **element-wise greedy decision of a
> set-valued constraint**. A depleted club is completed by a **set** of reinstatements; whether that set
> puts a banned player in the eleven is a property **of the set**; and the property is decided per
> position. No per-player scalar — roster order, rating, or any successor — can express it.
>
> **The rule.** Take the still-removed (necessarily suspended) candidates and order them ascending by
> `SquadRating.PlayerRating`, ties on earliest roster position. That is a **total** order and it now
> decides nothing on its own: it fixes what "first" means so the enumeration is canonical and two
> identical calls agree. Let `m` be the candidate count.
>
> - **Cap.** If `m` exceeds `[FIXED] SeasonSaveConstants.EXTREMIS_SEARCH_CANDIDATE_CAP` (**12** — a
>   `2^13` probe bound, an algorithmic budget and explicitly **not** a `[GT]`, so not subject to KD-W1's
>   calibration freeze), the search is refused and the **weakest candidate** is committed, with **no**
>   cleanliness claim. The exact search resumes once `m` falls back inside the bound, but the guarantee
>   does not: a candidate this branch commits is never revisited, so the composition can remain above the
>   minimum for that fixture even after the count recovers.
>
>   **✅ DECIDED August 17, 2026 (owner): degrade-to-greedy stays; the alternative — refusing the fixture
>   beyond the cap — is rejected.** Refusing would break the invariant this whole rule is built on and
>   which #30 has affirmed twice: *the composed filter can never leave a club worse off than having no
>   filter at all.* The corner it would buy is **unreachable at measured card rates** — it needs more
>   than twelve *concurrently suspended* players in one club's squad, against a league in which the one
>   engine-resolved club accrues ~19 reds and ~95 yellows a season and every other club ~1 and ~5.
>   Trading a twice-affirmed invariant for a corner that does not occur is the wrong trade. The
>   beyond-cap branch keeps committing the weakest candidate with **no cleanliness claim**, which is
>   honest about what it does and never refuses a fixture. Revisit only if a future card rate or squad
>   rule makes `m > 12` reachable.
>
>   **⚠️ RECORDED, NOT FIXED (August 17, 2026): beyond-cap entry is currently UNDETECTABLE in
>   production.** The branch — `AvailabilityComposition.ChooseSuspendedCandidate`'s
>   `EXTREMIS_SEARCH_CANDIDATE_CAP` comparison — is a bare early return of the weakest candidate: no
>   counter, no event, no log, no throw. The only lock,
>   `CapFallbackExtremis_BeyondTheCandidateCap_StillTerminatesAndFieldsASquad`, constructs its thirteen
>   banned players inside the test itself, so it proves the fallback's termination, fieldability and
>   repeat-call determinism but **cannot fire because a real season reached `m > 12`**. If the corner
>   ever becomes reachable, the minimality guarantee stops holding SILENTLY — the season plays on and
>   nothing reports it, so the "revisit" evidence above would arrive as nothing at all. The owed work:
>   a recorded counter or fail-loud diagnostic on the beyond-cap branch itself, plus a test asserting
>   the counter moves when the branch runs. It becomes urgent when the W2 arming / foul-and-card
>   recalibration lands — that pass is expected to move the very card rate this revisit trigger
>   watches, and the measured rate is already ~67% drifted (`open-issues.md`, the foul/card entry).
> - **Full-set probe first.** Before enumerating, one probe checks whether `F` plus **every**
>   remaining candidate can field the formation at all. Fieldability is monotone in adding candidates —
>   the same premise the lemma below rests on — so a full set that cannot complete means no subset can
>   either; the weakest candidate is returned directly, saving the full `m·2^m` enumeration on the one
>   call whose answer would have been "no subset completes" (the §2.3 F9 roster-integrity case below).
> - **Search** (`m` within the cap, full set fieldable). Enumerate every subset `R` of the ordered
>   candidates, **sizes ascending**, lexicographically within a size. For each: materialise the filtered
>   squad plus `R` and probe `SquadRating.CanFieldStartingEleven`; a subset that does not complete the
>   squad is skipped. For one that does, count how many of `SquadRating.StartingElevenPlayerIds` belong to
>   a reinstated-suspended player — anyone with `suspended[i]` who is either already back from an earlier
>   pass or a member of `R`.
> - **Preference** over completing subsets: (1) fewest such starters; (2) smallest `|R|`; (3) first in
>   the canonical enumeration. The first subset with a count of **zero** is globally optimal and stops
>   the search, every smaller size having already been exhausted.
> - **Monotonicity lemma — why the third commit branch below is unreachable.** `LineupSelector` selects
>   its starting eleven **per position class**, each slot drawing from its own top-`k`; adding a candidate
>   to any squad can therefore only DISPLACE a same-class player, never change which other classes are
>   satisfied. So `dirty(R)` is monotone **non-decreasing** in `R` under adding candidates, and a
>   completing singleton `{c}` is already the GLOBAL minimum over every completing superset containing
>   `c` — no `|R| ≥ 2` set built on top of it can do better. **This extends from supersets of `c` to
>   every completing set, by a count bound plus the same per-class independence the paragraph above
>   already states** *(derivation corrected August 18, 2026, v2.16 — the v2.15 step it replaces was
>   unsound in the `ERR-030-044` bench-depth case this same rule names; see the version history)*.
>   First the count bound, direct from the probe's own definition: `{c}` completing means
>   `CanFieldStartingEleven(F ∪ {c})`, which requires eighteen distinct players — eleven
>   position-matched starters plus the seven-slot bench, the bench **not** class-typed — so
>   `|F| + 1 ≥ 18`, i.e. `|F| ≥ 17`. Fieldability is pure counting (per class for the starter slots,
>   total for the bench), so two cases cover everything. **(a) `F`'s eleven is already
>   position-complete** — the bench-depth case, tier 2 reached needing only an eighteenth body: the
>   shortfall is pure count, and `F` plus ANY one candidate has `|F| + 1 ≥ 18` players and a
>   position-complete XI, so **every** singleton completes and no position class is short at all — in
>   particular every member of any completing `R` is itself a completing singleton. **(b) `F` cannot
>   fill the position-matched eleven**: adding `c` fixed it, and since adding a candidate can only
>   affect its own class, every other class was already satisfied by `F` alone and the deficit is one
>   slot in `c`'s class `X`. Any completing set `R` must then contain at least one `X`-member `d` —
>   no candidate outside `X` can close `X`'s deficit — and `F ∪ {d}` matches `F ∪ {c}` in every
>   per-class count with `|F ∪ {d}| = |F| + 1 ≥ 18`, so `{d}` completes on its own. Either way `R`
>   contains a completing singleton, and by the monotonicity already established its
>   `dirty` is a floor `R` cannot beat. The search evaluates every singleton at
>   `s == 1` before any larger size, so a completing singleton is found, and committed as the minimum,
>   before a `|R*| ≥ 2` winner is ever reached: **a completing singleton cannot coexist with a strictly
>   better `|R*| ≥ 2` winner while this holds** — not only among supersets of the one the search happens
>   to find, but against every completing set. The premise is `LineupSelector`'s per-position top-`k`
>   selection specifically — verified over 6,858 generated oracle cases (`thirdBranchReachable = 0`;
>   collapsing the whole commit rule to `order[bestSubset[0]]` is behaviour-identical over 3,966 further
>   cases and 11/11 tests) — and a Stage-1 role-weighted or cross-class selection rule would invalidate it
>   and reopen the branch, which is why the third case below fails loud rather than re-choosing.
> - **Commit** — the search chooses a set, the pass commits one member. `|R*| = 1` ⇒ that member.
>   `|R*| ≥ 2` ⇒ the lemma above guarantees every member's own singleton was probed and did **not**
>   complete the squad (a completing singleton would already have won at size 1), so the canonically
>   first such member is committed — the outer loop cannot exit on this pass, so the search reruns next
>   pass with `R* \ {c}` still available. **No subset completes at all** ⇒ commit the weakest candidate;
>   the outer loop's own `availableCount == total` bound, not this rule, is what reports that as the
>   §2.3 F9 roster-integrity case. Should the lemma ever be false — a selection rule that is no longer
>   per-position top-`k` — every member of `R*` completing on its own is detected and refused loudly
>   rather than re-chosen among, since a broken theorem gives no key to re-choose by.
>
> **Guarantee, in theorem form — and stated as a theorem because two weaker claims were falsified within
> two days.** With `m` inside the cap, the composed squad fields the **minimum achievable number of
> reinstated-suspended players in its starting eleven**, minimised over **every** completing subset of the
> still-removed candidates — **zero whenever any completing choice benches them all**. A
> reinstated-suspended player therefore starts only in a **probe-verified forced start**: every completing
> choice within the search bound starts at least as many. The induction step is that committing a
> non-completing member `c` of `R*` cannot raise the optimum for the next pass, because `R* \ {c}` remains
> available and the squad `F ∪ {c} ∪ (R* \ {c})` is byte-identical to the `F ∪ R*` already probed — the
> count reaches `c` through `suspended[c] && !removed[c]` exactly as it reached him through `c ∈ R`.
> Termination is unchanged: `availableCount` strictly increases per pass and §2.3 F9 fires at the bound.
> There is no repair loop and nothing is un-committed.
>
> **Residual, stated exhaustively — and deliberately NOT as an enumeration of routes into a forced start,
> which is the form that was falsified twice.** **(i) Forced starts**, i.e. the cases where the minimum is
> positive: the club's sole goalkeeper being banned is the smallest, and a `k ≥ 2` shortfall in which
> every completing subset starts someone is its generalisation. There the ERR-044-003 stage-1 exemption
> stalls exactly the bans that were fielded, and no fewer. **(ii) The beyond-cap corner** — more than
> `EXTREMIS_SEARCH_CANDIDATE_CAP` concurrent suspended candidates, which no measured card rate reaches;
> that pass degrades to the ascending-rank greedy and makes **no** minimality claim. The exact search
> resumes once the candidate count falls back inside the bound, but the guarantee does not: a greedily
> committed candidate is not revisited, so the composition can remain above the minimum for that fixture.
> Those two are the whole residual, and what deletes (i) is the unbuilt #44 §7.2 tiers, not any rule here.
>
> **Cost.** Worst case `m·2^(m+1)` selection walks — every subset probed for fieldability, a completing
> one probed again for its eleven, over at most `m` passes: **98,304** at the cap. The reachable case is
> `m ≤ 4` ⇒ **≤ 128** walks, single-digit milliseconds; and this path is extremis-only, at season cadence,
> never on any per-tick loop. **Allocation, not just walk count:** each `TrySelect` walk allocates a
> fresh transient buffer per rating read, so the walk count understates the real cost — measured, `m = 12`
> is **~74.5 ms and ~157 MiB transient** against **~0.22 ms / ~460 KiB** at `m = 4`; season cadence and the
> cap's own unreachability at any measured card rate keep both acceptable, and `Compose`'s
> reference-identity fast path (FR-DC-018, the overwhelming majority of fixtures) is unaffected since this
> method is never called on that path.
>
> Tier 1's key, the outer loop, the never-worse-than-unfiltered limit, §2.3 F9's terminal refusal and
> FR-DC-018's reference-identity fast path are **untouched**; there is no RNG, no draw site and no
> format-version movement, and `SquadRating` / `LineupSelector` / `MatchEngine` are unchanged. **Digest
> invariance is not claimed** for a season whose extremis tier fires — a different player is reinstated,
> which is the point.

The tier order is **not** cosmetic and is not merely #44's preference to state: a suspended player who
reaches **the pitch** through this back-fill is exempted from serving that fixture's ban (ERR-044-003
stage 1 — `OnClubFixturePlayed` takes the fielded eleven; see the `AdvanceAndPlayNextRound` block
below), so a fixture he is reinstated **into the starting eleven** for is one his ban does **not**
advance through. Reinstating the suspended ahead of the injured therefore does not merely field the
wrong player, it stalls the suspension itself. (Settled by `ERR-030-046`, superseding the amendments
`ERR-030-044` and `ERR-030-045` made to this paragraph: reinstated onto the **bench** he is not in the
fielded eleven, the exemption does not reach him, and his ban advances normally — and within the search
bound the composed eleven contains the **minimum achievable** number of reinstated-suspended players, so
a ban stalls **only** where the search proved no completing choice avoids the start. Both earlier drafts
tried to characterise that residual by enumerating the routes into it; both enumerations were falsified,
and this paragraph no longer attempts one — see `ERR-030-046`'s residual (i) and (ii) above.)

> **The zero-default trap — an implementation MUST NOT derive the tier from the ordering key.** The
> ordering key is remaining recovery, and only #41 writes it (`PlayerCareerStates.MarkUnavailable`
> writes an entry per squad index and writes **0** for anyone it does not remove). A
> suspended-but-uninjured player therefore has no recovery value at all and carries the
> zero-initialised default — which sorts him to the **front** of an ascending-recovery order. One
> array serving as both tier discriminator and ordering key thus inverts this rule exactly, pressing
> banned players back ahead of every injured one, and it does so **silently**: the
> never-worse-than-unfiltered invariant still holds, the selector still returns a fieldable eleven,
> the season plays on and no failure mode fires. The tier membership must be carried separately —
> `AvailabilityComposition` keeps a `suspended[]` mask beside the recovery key and skips it on the
> tier-1 pass — and a contributor MUST NOT be assumed to write the ordering key for the players it
> removes.

The rule is #30's because FR-MD-023 puts selection on this side of the seam; #44/#36 contribute
removals only. **What a joining contributor inherits is the INVARIANT, not the ordering.** The
invariant — viability is adjudicated here and nowhere else, the selector is the probe, the limit is
the unfiltered squad, the terminal case fails loud (§2.3 F9) — binds every joiner unchanged. The
ordering does not: a contributor whose removals are not interchangeable with #41's introduces a
**tier**, and where that tier sits is part of this rule and is stated here, not in the joining spec.
**#44 has joined on exactly those terms (ERR-044-003, C1/C2):** its own §2.3 F5 fail-loud was withdrawn
in favour of this rule, and its removals became tier 2 above — a suspended player is reinstatable in
extremis under the never-worse-than-unfiltered invariant, but only after tier 1 is exhausted. **#36 is
the one remaining future joiner, and MUST state where its removals sit in this order rather than assume
tier 1.** Two further tiers are agreed and unbuilt (#44 §7.2): youth call-ups, then generated
low-attribute cover, both **ahead of** tier 2 — after which the suspended tier becomes unreachable
rather than merely costly. Both are blocked (#42 Youth has no `src/` assembly; generated cover needs
the packed `PlayerId = clubId × CLUB_SQUAD_SIZE + local` space widened — #27 FR-SQ-010 as amended by
ERR-027-004). When either lands, it inserts into the tier list above; this rule is where that insertion
is recorded.

```
AdvanceAndPlayNextRound(squads: ISquadProvider):
    require not Calendar.IsSeasonComplete       # F5 — season complete; caller runs the boundary roll
    round := Calendar.NextRoundIndex
    roundFixtures := [ f in Fixtures where f.RoundIndex == round and not f.Played ]
    if roundFixtures is empty: throw            # F5
    worldDay := WorldStore.CurrentWorldTick
    require worldDay == Calendar.DayOf(round)   # the clock is AT the fixture day (§3.3's advance
                                                # stops there; playing early or late is a caller bug)
    if discipline is wired:                     # ERR-030-039/M17: the four #44 [GT] guards, ONCE, for
        RequireCommittableConfig()               # the whole round, HERE — with the guards above, before
                                                # anything is written. A bad [GT] is a property of the
                                                # CONFIG, identical for every fixture, and the commit
                                                # that would otherwise throw on it runs AFTER
                                                # `f.Played := true` (see below), where a throw is
                                                # UNRECOVERABLE. Refusing here leaves the round untouched
        if mode can quick-sim: RequireCardProbabilities()
    RunCareerDaySteps(worldDay)                 # the fixture day's OWN slots, pre-round — idempotent,
                                                # so the next advance's re-run is a cursor no-op — and
                                                # AFTER every guard above, so a refused call cannot
                                                # advance a cursor (§3.3.2 / ERR-030-027)
    for f in roundFixtures:                    # ALL N/2 fixtures (FR-SN-012)
        if f.HomeClubId == ManagedClubId or f.AwayClubId == ManagedClubId:
            result, homeXi, awayXi, homeRosterIds, awayRosterIds, fold := PlayThroughEngine(f, squads)
                                                # managed fixture — full engine
        else:
            result, homeXi, awayXi, homeRosterIds, awayRosterIds, fold := ResolveRound(f, squads)
                                                # §3.4.1 — deterministic (FR-SN-013a). ERR-030-047:
                                                # the quick-sim branch derives its XIs AND its
                                                # UNFILTERED roster ids at its own resolve → filter
                                                # site, mirroring PlayThroughEngine below — ban
                                                # serving below runs on BOTH paths, so both paths
                                                # must output the roster serving reads
                                                # fold holds #44 T3 cards when discipline is wired
                                                # and at least one starter received a card
        # The fielded XIs — and, since ERR-044-014, the UNFILTERED roster ids beside them — come OUT
        # of the resolution itself (ERR-041-010(b), balance-pass AR pass 2: a second selection walk
        # here was an unenforced agreement with the configuration, and a second provider read here
        # would be the same parallel-surface shape), and the
        # appearance record is written BEFORE the pinned apply/emit/mark sequence — it is the only
        # fallible call placed BEFORE `f.Played := true` in this block (M6, ERR-030-037 — see below).
        # Both clubs are validated before either is written (pair-atomic, AR pass 3).
        if human systems are wired:             # §3.3.3 / ERR-030-061 — live at #33 T2. Everything that can
                                                # refuse runs HERE, before this fixture's first write, so
                                                # the recording after `f.Played := true` cannot fail. When
                                                # wired, both resolution paths also output the two eleven
                                                # means, and the roster ids are non-null even without #44.
            homeExpectation, awayExpectation := ClassifyExpectation(homeElevenMean, awayElevenMean)
            RequireMoraleRecords(homeRosterIds, awayRosterIds)      # refuses a missing record or a repeated id
        RecordFixtureAppearances(f.HomeClubId, homeXi, f.AwayClubId, awayXi, worldDay)
        Table.ApplyResult(result)              # (1) table  — FR-SN-013 order, every fixture
        EmitMatchOutcome(result)               # (2) event  — producer only (KD-3), one per fixture
        # (2a) media conference QUEUE     (#35) — NULL SEAM (ERR-030-023). Empty until #35 T2.
        # (2b) inbox match-item PROJECTOR (#46) — NULL SEAM (ERR-030-025). Empty until #46 T2.
        #      SAME SITE, TWO SEAMS, deliberately: (2a) is a conference queue and (2b) is an item
        #      projector. Sharing one hook would make #46's most basic item type depend on #35 being
        #      approved; two null seams cost nothing and coalesce into one hook if both land.
        f.Played := true; f.HomeGoals, f.AwayGoals := result     # one write (FR-SN-035, ERR-030-062)
        if human systems are wired:             # §3.3.3 — once per club per PLAYED fixture. After the mark,
                                                # so a retry cannot record it twice; before the discipline
                                                # commit, whose throw would otherwise lose it (M17)
            RecordClubResult(homeRosterIds, resultFor(home), homeExpectation)
            RecordClubResult(awayRosterIds, resultFor(away), awayExpectation)
        # #44 T2 (FR-DC-011): one ban-serving decrement per club per PLAYED fixture the banned player
        # did NOT appear in, on BOTH resolution paths — deliberately NOT gated on a career being wired
        # (a ban is served by the club playing WITHOUT him; ERR-044-003 stage 1). Placed AFTER
        # `f.Played := true`, deliberately (M6, ERR-030-037):
        # fold.Commit IS fallible under a bound config (a threshold or ban length below its floor
        # throws) — OnClubFixturePlayed itself reads no [GT] and cannot throw under any bound config
        # (L9, EXTENDED at M1/ERR-030-040, then at ERR-030-047): it has THREE guards — clubId < 0
        # (F2), a caller-contract bug never reachable from a real fixture; clubPlayerIds == null
        # (ArgumentNullException, ERR-044-014 — membership is read from the roster by presence, never
        # re-derived from #27's id packing); and fieldedPlayerIds == null (ArgumentNullException,
        # ERR-044-003 stage 1). Both null cases are excluded STRUCTURALLY, not by caller discipline:
        # homeXi/awayXi are FieldedXi's output (non-null exactly when a career OR discipline is
        # wired) and homeRosterIds/awayRosterIds are RosterIds' output (non-null exactly when
        # discipline is wired — the same condition the `if discipline is wired:` gate below puts this
        # pair under), so neither
        # array can be null where these calls are reached. Those are distant invariants (each
        # helper's own gate, not a local one) and hold only until either gate is narrowed, a third
        # consumer is added, or a resolution mode derives its XI or roster differently — and serving+committing is
        # independent of
        # Table.ApplyResult/EmitMatchOutcome/`f.Played := true` — so running the pair after the
        # fixture is marked played means a throw from fold.Commit here cannot leave the fixture
        # UNPLAYED with its bans already served once. Before this fix, that throw let a caller
        # retrying AdvanceAndPlayNextRound replay the SAME fixture (the unplayed-index filter did not
        # exclude it) and serve every outstanding ban in the league a SECOND time, silently.
        #
        # M17/ERR-030-039 — what this ordering COSTS, stated rather than glossed. It is not free, and
        # this comment previously implied it was ("nothing is lost by running the pair last"). A throw
        # HERE is unrecoverable in the other direction: `f.Played` is already true, so the retry's
        # unplayed-index filter skips the fixture and its WHOLE card list is gone (Commit is
        # all-or-nothing), and if every fixture of the round throws this way the round is stranded
        # permanently — F5 on every retry, `Calendar.NextRoundIndex` never advancing, the season
        # neither completable nor rollable. Neither position escapes both hazards, so the ordering
        # stands and the CAUSE is removed instead: RequireCommittableConfig above refuses the config
        # that would throw here while nothing has been written at all.
        if discipline is wired:                 # ERR-030-048: the serve+commit pair IS gated, and
                                                # this gate is the one the null-safety argument above
                                                # appeals to. `RosterIds` returns null when discipline
                                                # is unwired, so an UNGATED call passes null and takes
                                                # the clubPlayerIds ArgumentNullException on the FIRST
                                                # fixture of any career without discipline — the loud
                                                # twin of the silently-permanent-ban defect ERR-030-047
                                                # fixed. Note what it is NOT gated on: a CAREER being
                                                # wired (line above) — a ban is served by the club
                                                # playing without him, on both resolution paths.
            OnClubFixturePlayed(f.HomeClubId, homeRosterIds, homeXi)
            OnClubFixturePlayed(f.AwayClubId, awayRosterIds, awayXi)
            # ERR-044-003 stage 1 (August 15, 2026): OnClubFixturePlayed now takes the club's fielded
            # eleven and does NOT decrement a player who appears in it. Ordinarily this changes nothing —
            # the filter has already removed every suspended player before selection, so no banned id can
            # be in homeXi/awayXi. It matters only in the extremis tier (§3.4's depleted-squad back-fill,
            # #44 §2.3 F5 vs #30 §2.3 F9), where a suspended player CAN reach the pitch: without the
            # exemption that appearance also served his ban, making it free.
            # ERR-044-014 (August 16, 2026), back-propagated here at ERR-030-047: OnClubFixturePlayed
            # ALSO takes the club's roster (clubPlayerIds) — membership is decided by PRESENCE in it,
            # never re-derived from #27's packed-id formula, so #44 holds ONE notion of "is this player
            # at this club", the same one its removal half walks. NORMATIVE PRECONDITION — the roster
            # passed here MUST be the UNFILTERED squad's ids: squads.ResolveByClubId(...)'s output
            # BEFORE SelectAvailable runs, resolved one statement above the filter that consumes the
            # same instance (see PlayThroughEngine below; the quick-sim path derives its pair the same
            # way at its own site). Serving walks exactly the players whose bans are outstanding, and
            # those are exactly the players the filter has just REMOVED — feed the FILTERED roster in
            # and no suspended player is ever a member, so no ban ever decrements and every suspension
            # is PERMANENT, silently: no throw, no log, the same permanently-suspended outcome
            # ERR-044-014's retired id-division produced after a transfer, by the opposite route.
            # ...and ONLY THEN this fixture's OWN cards (FR-DC-010, ERR-030-037/#44 §3.3): serving
            # decrements the bans that were outstanding at KICKOFF; the fold adds the ones earned during
            # the fixture just played. Reversing the two would let a player sent off in fixture N serve
            # one match of his ban DURING the match he was dismissed in.
            fold?.Commit(DisciplineRules)
    Calendar.NextRoundIndex := round + 1

PlayThroughEngine(f, squads):
    engine := new MatchEngine(...)             # SeasonLoop._activeMatch — restart-visible for save
    homeRoster := squads.ResolveByClubId(f.HomeClubId)   # resolve (F6 fail-loud) →
    awayRoster := squads.ResolveByClubId(f.AwayClubId)
    home := SelectAvailable(homeRoster)        # → FILTER (FR-MD-023 + FR-DC-010) → configure
    away := SelectAvailable(awayRoster)        #   (the ERR-030-009 seam)
    homeXi := FieldedXi(home)                  # the ids derived at the configuration site itself,
    awayXi := FieldedXi(away)                  # one statement from the ConfigureSquads consuming
                                               # the same squad instances (AR pass 2). FieldedXi is
                                               # the null-gated wrapper (`SeasonLoop.cs:1721-1724`) —
                                               # null when neither a career nor discipline is wired,
                                               # `SquadRating.StartingElevenPlayerIds(squad)` otherwise
                                               # (round-7 finding M7: the pre-fix body called
                                               # `StartingElevenPlayerIds` directly, which never
                                               # returns null, so the serve-step comment's null-safety
                                               # argument below did not actually follow from this body)
    homeRosterIds := RosterIds(homeRoster)     # ERR-044-014 — #44's membership answer, off the
    awayRosterIds := RosterIds(awayRoster)     # UNFILTERED roster, resolved one statement above the
                                               # filter that consumes the same instance: the filtered
                                               # squad is precisely the one with every suspended
                                               # player taken OUT (see the MUST at the serve step
                                               # above)
    engine.ConfigureSquads(home, away,
                           MatchEntryFatigue(home), MatchEntryFatigue(away))   # #29 §3.3 projection
    fold := new CardLedgerFold(engine.PlayerIdsByAgentId(), LEAGUE_COMPETITION_KEY)  # #44 T2, FR-DC-002/005
    while not engine.MatchEnded:
        engine.RunTick()                        # the 10/60 Hz match loop — off the world tick
        fold.ObserveTick(tap)                   # pumped INSIDE the tick loop — the tap is scoped to
                                                # the tick just completed (#37 KD-7); a skipped call
                                                # loses those records rather than deferring them
    # fold returns UNCOMMITTED — PlayNextRound sequences the commit AFTER this fixture's own
    # ban-serving decrement (M6, above)
    return MatchResult{ f.HomeClubId, f.AwayClubId, engine.HomeScore, engine.AwayScore,
                        f.RoundIndex, WorldStore.CurrentWorldTick },
           homeXi, awayXi, homeRosterIds, awayRosterIds, fold
```

The match runs on the 10 Hz/60 Hz loops (`MatchEngine.RunTick` to `MatchEnded` — the real engine
API), but `AdvanceAndPlayNextRound` is invoked *from* the world-tick loop, so the two clocks stay
disjoint (FR-SN-025). `EmitMatchOutcome` records the event on the loop (§4.6) and is producer-only —
#22 ingest activates with #33 (KD-3 / FR-SN-017).

### 3.4.1 Round-resolution model for non-managed fixtures (FR-SN-013a)

The **minimal-first identity** MAY run *every* fixture through the full `MatchEngine` (`ResolveRound`
== `PlayThroughEngine` with a neutral/AI tactic): correct and deterministic, but `N·(N−1)` full
matches per season. The **quick-sim deepening** resolves a non-managed fixture through a deterministic
result model — a scoreline drawn from the `DOMAIN_TAG_SEASON_LOOP` sub-stream (FR-SN-027), keyed on
`(seed, seasonNumber, roundIndex, homeClubId, awayClubId)` so it is replay-stable and independent of
draw order — giving the reserved RNG sub-stream its concrete consumer. Both produce a `MatchResult`
applied to the table identically (FR-SN-012), and both output the fielded XIs and the UNFILTERED
roster ids the serve step consumes (ERR-041-010(b) / ERR-044-014 / ERR-030-047): ban serving runs on
BOTH resolution paths, so each path derives the pair at its own resolve → filter site rather than a
caller re-reading the provider — `ResolveRound`, like `PlayThroughEngine` above, derives its XIs via
`FieldedXi(...)` (the null-gated wrapper, non-null exactly when a career or discipline is wired), which
walks `SquadRating.StartingElevenPlayerIds` internally once the gate has passed (round-7 finding M7:
the same producer on both paths, not two different ones). The choice is a `SeasonState`/config dial, not a
rewrite, and a later spec may upgrade quick-sim to a fuller AI-vs-AI simulation. **Determinism note:**
because the managed fixture consumes the match RNG (its own streams) and non-managed fixtures consume
the season sub-stream by *key* (not by cursor position), the two are order-independent — the same
final table results regardless of the order fixtures within a round are resolved (a §5 lock).

#### Quick-sim cards (#44 T3)

When discipline is wired, #30 synthesizes cards for both selected XIs on the quick-sim path. For
each starter, use `UnitFloat(Mix(fixtureKey XOR sideCardKey) XOR uint(PlayerId))`, with the two
side discriminators in Appendix A. This supplies one uniform draw in `[0, 1)` over the existing
`0x22` fixture key. The draw is independent of selection order and of the goal draws. The model
buffers player-id/card-kind entries in home-XI then away-XI order. #44 applies them in the league
competition through the existing discipline rules after both clubs serve outstanding bans.

Let `pR` and `pY` be the dimensionless straight-red and yellow probabilities per starter. Each
lies in `[0, 1]` and their sum is at most 1. A draw below `pR` gives a straight red. A draw in
`[pR, pR + pY)` gives one yellow. For example, with the defaults, a draw of 0.020 gives one
yellow. The provisional PM-2 defaults give expected counts of 0.99 yellows and 0.176 straight
reds per fixture across 22 starters. They approximate a six-match observation of six yellows and
one straight red. That sample gives limited precision, especially for dismissals.
[W8 B measurement](../../tracking/w8-b-implementation-results.md)

The model gives at most one card per starter. A player who starts all 38 fixtures expects about
1.71 yellows. With independent draws and that many appearances, the probability of reaching the
five-yellow threshold in one season is about 2.7%. The engine's card rates have moved between
captures, so managed and quick-sim clubs can still have different suspension exposure. The
foul/card calibration will characterize both paths before rates or thresholds are retuned.
[Foul and discipline balance](../../tracking/foul-discipline-balance-design.md#7-recorded-not-fixed)

**Scoreline compatibility.** For the same fixture key and ratings the goal model gives the same
scoreline. An already-played fixture retains its applied result on load. A newly earned suspension
can change the selected XI in a subsequent fixture and therefore change its score. Play starting
from the same saved state and using the same T3 settings reproduces both results and discipline.
The existing discipline save block carries the changes.

## 3.5 Season-boundary roll (FR-SN-029 / KD-6)

```
RollToNextSeason():
    RequireEveryFixturePlayed()
    require World.CurrentWorldTick > Calendar.DayOfRound(Calendar.RoundCount - 1)
    # Refuse before all boundary writes; AdvanceDays(1) completes a pending final fixture day.
    finalTable := Table.OrderedView()                 # (a) finalize
    Board.Evaluate(finalTable)                         # (b) board pass/fail + job-security
    # (b'') <-- #54 EvaluateTenure inserts HERE (ERR-030-021) — after the board's verdict, which it
    #           reads. #30 supplies the seam and the ordering; the TERMINATION DECISION IS #54's.
    #           FR-BD-012 previously named #30 as deciding it; #30 contains no such rule and never did.
    # (a')  <-- #43 promotion/relegation transform inserts HERE (FR-SN-031), not built now
    # (b')  #40 finance settlement — LIVE at T2b (ERR-030-051), after (a') so budgets reflect the
    #           post-promotion division. Compute/stage SettleFinances(financeState[club], position,
    #           clubCount, board) for every club HERE; do not install into live finance state yet.
    nextSeed := DeriveNextSeasonSeed(Seed, SeasonNumber)
    Fixtures := FixtureScheduler.Generate(ClubIds, nextSeed)   # (c) regenerate
    Calendar := ShiftForwardOneSeason(Calendar)        # (c′) rebuild — see the correction note
    boundary := Progression?.PrepareSeasonBoundary(worldSeed, SeasonNumber, clock − 1)   # (d) #28 — LIVE
                                                          #     (ERR-028-025): STAGED here, writes nothing
    rosterSync := Career?.PrepareRosterSync(boundary ? PlannedSquads : provider)          # (d′) staged
    nextTransfers := Transfers?.PrepareSeasonBoundary(                                  # (d″) staged (ERR-030-056)
                         boundary ? boundary.RetiredPlayerIds : [],                     #   (ERR-030-057: no #28
                         boundary ? boundary's regens at the managed club : [],         #    store ⇒ no boundary)
                         SummerWindowFor(clock, Calendar.DayOfRound(0)))                #   #31 §3.5, ERR-031-011:
                                                          #     Calendar is ALREADY the next season's (c′)
    Table := LeagueTable.Empty(ClubIds)                # (e) reset
    SeasonNumber++
    Seed := nextSeed
    FinanceState := stagedFinanceState                 # commit b' only AFTER (e) succeeds; cannot throw
    Progression?.CommitSeasonBoundary(boundary)        # commit (d) — cannot throw on a fresh plan
    Career?.CommitRosterSync(rosterSync)               # commit (d′) against the installed roster
    Transfers := nextTransfers                         # commit (d″) — a reference swap, cannot fail
    for pid in (boundary ? boundary.RetiredPlayerIds : []): DisciplineRules?.DropPlayer(pid)   # FR-DC-013
    # (f) #44's season-boundary sweep (FR-DC-017) — LIVE since T2 (C1/C2, August 13, 2026):
    # DisciplineRules.RollToNextSeason() resets every yellow count to 0; UNSERVED BANS CARRY
    # UNCHANGED — a red card in the final round is still a ban in August, which is the whole reason
    # #44 persists rather than recomputing from ledgers it does not keep (KD-1). Installed LAST,
    # after (e)'s commits, for the same reason the roster sync at (d′) is: a discipline state swept
    # for a season that never began is a half-rolled state (M7/ERR-030-041 — CORRECTED; the placement
    # is right, the reason given for it below WAS wrong. The sweep IS idempotent —
    # DisciplineRules.RollToNextSeason() sets Yellows := 0, so a second run finds every row already at
    # 0 and writes nothing, which is NOT the hazard here). The hazard is a FIRST run against a roll that
    # is then REFUSED: BeginNextSeason (e) is the one commit in RollToNextSeason that can throw, and
    # placing the sweep BEFORE it would fire the sweep against a season that never actually began —
    # yellows reset for a roll that did not happen, on a refused-then-retried roll's first attempt, not
    # a repeat. Placed here, after the one commit that can refuse, a refused roll leaves the discipline
    # state untouched, same as the roster sync.
    DisciplineRules?.RollToNextSeason()
```

**Final-day precondition (ERR-030-053):** playing the last round closes its fixtures, not its world
day. After every fixture is played, `RollToNextSeason` MUST refuse while
`WorldStore.CurrentWorldTick <= Calendar.DayOfRound(Calendar.RoundCount - 1)`, before staging or
committing boundary work. Callers use `AdvanceDays(1)` to complete a pending final fixture day through
slot 11a, against the completed season, before settlement resets `SeasonRevenueAccrued`. The roll never
implicitly advances the world. Its refusal preserves the whole save, and Save/Load/Restore preserves this
precondition through the existing world clock. Already-completed final days require no additional step.
The next opening date and `SeasonBreakDays` remain unchanged; completion consumes the first break advance.
T-FN-DAY-008 in #40 §5.9 covers refusal, continuation and the boundary clock contract. T3b2 MUST also
prove that non-zero final-fixture revenue belongs to the completed season before settlement.

**Step (d) is LIVE (ERR-028-025, October 19, 2026).** #28's daily step — derived age, the deterministic
weighted growth spend, and retirement FLAGGING — has been live since T2a at KD-2 slot 1 (§3.3). What (d) adds is
the roster-MUTATION half (#28 §3.4): retirees removed and replaced 1:1, in their own positions (ERR-028-024), by
regens with fresh `NextPlayerId` ids. It is **staged** like (b′): `PrepareSeasonBoundary` writes nothing, (d′)
reconciles the #29/#41/#30 rows against the plan's PLANNED rosters (the store is not yet mutated, so reading the
live provider would reconcile against the pre-boundary roster), and both commit only after `BeginNextSeason`. The
regen stream is boundary-scoped — seeded from the world seed and the completed season number, both persisted — so
a save taken before the roll reproduces the same regens, and the KD-6 restartable-transform property extends to
the roster. Each retiree's #44 row is dropped after the commits (FR-DC-013); nothing can inherit it, because a
regen takes a fresh id and transfers keep ids (ERR-031-005).

**Step (d″) — #31's boundary, and the mid-season roster commit (ERR-030-056, #31 T2, October 20, 2026).** The roll
had no step for #31, so T1's carried contracts could not follow #28's retirements: a retired contracted player
left a contract the save root's coherence rule then refused, and the career could no longer be saved. (d″) is
#31's `PrepareSeasonBoundary` (#31 §3.7) — every managed contract ages one season, the retirees' contracts leave,
each regen joining the managed club is contracted at the genesis terms, committed spend resets, and the next
summer window opens on the roll day (#31 §3.5, ERR-031-008) and closes `SUMMER_WINDOW_IN_SEASON_DAYS` − 1 days after
the next calendar's opening fixture day (ERR-031-011). Without #28 there is no boundary plan, so (d″) passes no
retirees and no arrivals (ERR-030-057). It is staged after (d)/(d′), whose plan it reads,
and installed after (e) by a reference swap. **The mid-season roster commit ERR-030-005 reserved is
`SeasonLoop.SubmitTransferBid`** — the only public writer of #31 state: it copies the managed club's exact live
#40 value, lets #31 stage its fee through `FinanceLedger.ApplyTransaction` on that copy, re-homes the player
through `SeasonTransferRoster` (the #28 record + lifecycle and the #29/#41/#30 rows, under the unchanged id), and
publishes the #40 copy only on `Accepted`. Once #31 is wired, a raw `TransferFee` posting through
`SeasonLoop.ApplyTransaction` is refused, so fees cannot bypass #31's window and spend gates. *(Superseded text: "Step (d) is only partly landed
(ERR-030-030) … stays reserved here until it lands; `AdvanceAges()` at (d) is a placeholder name.")*

**Step (e) also keeps the finished season (FR-SN-036, ERR-030-063).** After its checks pass, `BeginNextSeason` copies the
season number, the fixtures and the round days into a `SeasonRecord`, drops the oldest record when `PAST_SEASON_LIMIT` is
reached, and only then replaces the schedule. The record is a function of the season that ends, so KD-6 still holds.
A season with an unplayed fixture cannot become a record: the roll throws and changes nothing (ERR-030-064).

Each boundary step is first **computed/staged** from the prior state. The supported public operation is the
single synchronous `RollToNextSeason()` call; there is no externally observable save point between its
internal steps. #43 remains a transform inserted at (a'). #40 T2b is live at (b'): its complete per-club
settlement is computed from the final table before regeneration, but live finance entries are not replaced
until after `BeginNextSeason` — the roll's final fallible season commit — succeeds. A refusal therefore
leaves both `SeasonState` and `ClubFinances` untouched; a successful call installs the staged finance values
exactly once. This resolves the prior #40 mid-call-save wording without weakening FR-SN-029 (ERR-030-051).

**Correction note — step (c′) (ERR-030-015, filed at T3 implementation).** Versions of this block before
v0.5 regenerated `Fixtures` but never touched `Calendar`, whose cursor sits at `RoundCount` (season
complete) precisely because the season just ended. Implemented verbatim that produces a season that is
**permanently unplayable**: `IsSeasonComplete` stays true, so `AdvanceToNextFixtureDay` throws F5 and
`AdvanceAndPlayNextRound` throws, on every call for the rest of the career — the transform could not
deliver FR-SN-029's multi-season continuity at all, and no assertion over the rolled state's *fields*
would notice, since schedule, table, seed and season number are all exactly right.
`ShiftForwardOneSeason` shifts the existing round→day mapping forward by one season length plus a
`[GT] SeasonBreakDays` close season and returns the cursor to round 0, so the new season opens exactly
one break after the old one's finale. Shifting the mapping rather than rebuilding a linear calendar is
what keeps the transform pure (a clock-derived first day would make the roll depend on when the client
happened to call it) and preserves a non-uniform schedule — a calendar with a mid-season gap keeps that
gap next season instead of being flattened. The same discipline holds downstream: #31's next transfer window
CLOSES on the next calendar's opening fixture day + `SUMMER_WINDOW_IN_SEASON_DAYS` − 1 (#31 §3.5, ERR-031-011),
not a fixed length from the roll day, so the window's close does not depend on roll timing. The roll's only
clock-dependent outputs are the day the season BEGINS — which is, by definition, the window's open day — and #28's
regen construction day (`clock − 1`, the last lived day, step (d)) (ERR-030-057). The step sits after (c) so a future competition set that
changes the round count regenerates the schedule first; it does not disturb (a')/(b').

**Boundary condition on (c′).** Because the derived calendar is a function of the old one alone, a
client that advanced the world deep into the close season before rolling would install a schedule
opening in the past — a KD-4 / FR-SN-011 cursor-invariant violation. The roll refuses that fail-loud
rather than installing it, and performs no write until every step is computed and validated, so a
refused roll leaves the season **and staged #40 finance result** untouched rather than carrying a
committed board verdict or next-season budget against a schedule that was then rejected.

## 3.6 Season-state sub-blob codec (FR-SN-019..023)

The season block is a pure `CanonicalSerializer` payload, the `WorldStateSerializer` / `MatchSaveCodec`
posture — version gate first, overflow-safe length prefixes, fail-loud on version/prefix/trailing:

```
EncodeSeason(state) -> bytes:
    RequireTableMatchesScores(state)      # FR-SN-035: never write a season that cannot be read back
    WriteU32(SEASON_STATE_FORMAT_VERSION)
    WriteU64(state.Seed)
    WriteI32(state.SeasonNumber)
    WriteI32(state.ManagedClubId)                                    # Appendix B row 3a (ERR-030-011)
    WriteCount(state.ClubIds.Length); for id in ClubIds: WriteI32(id)
    WriteCount(state.Fixtures.Length); for f in Fixtures: WriteFixture(f)   # with its score (Appendix B row 7)
    WriteCalendar(state.Calendar)
    WriteCount(table rows); for r in Table.rows: WriteTableRow(r)     # per-club, ClubId order
    # after the board, ERR-030-063: WriteCount(PastSeasons); per record (oldest first): WriteI32(SeasonNumber),
    #  its fixtures and its round days, both written as above
    WriteBoard(state.Board)     # ERR-030-009: at #45 T2 `JobSecurity` is written as a DERIVED BAND
                                #  (a u8 enum over #45's per-mille confidence), not an independent
                                #  scalar -- see the note below. That is a SEASON_STATE_FORMAT_VERSION
                                #  bump, landing with the effect at #45 T2, not with this spec text.

DecodeSeason(bytes) -> state:
    version = ReadU32(); if version != SEASON_STATE_FORMAT_VERSION: throw   # F3
    ... symmetric reads, each length via ReadCount (0 <= n <= remaining, overflow-safe) ...
    if a fixture is not played and has a score other than 0-0: throw       # FR-SN-035
    if a finished season is out of order, too many, or has a fixture in a round without a day: throw   # FR-SN-036
    if a finished season has a fixture without a result or with a club outside state.clubIds, a club without a match,
       or a club whose goals for + against exceed int.MaxValue: throw                                  # FR-SN-036
    if bytesRead != bytes.Length: throw   # trailing-byte guard (F3)
    RequireTableMatchesScores(state)      # FR-SN-035: per club, P/W/D/L/GF/GA from the scores == its table row
    validate Calendar.nextDay >= 0 and internal coherence          # F4 checked at SeasonLoop.Restore
```

**Worked example (FR-SN-035).** Club 10 has played two fixtures: 2-0 at home and 1-1 away. Its scores give
P 2, W 1, D 1, L 0, GF 3, GA 1. A saved row with GF 4 is refused. Goal counts are whole numbers of at least 0,
and the sums are taken in 64 bits, so a corrupt value cannot wrap into agreement.

**Worked example (FR-SN-036).** With 20 clubs a record is 4 bytes of season number, 4 + 380 × 21 bytes of fixtures and
4 + 38 × 4 bytes of round days: 8,144 bytes. A career in its twelfth season (season number 11) has finished 11 and keeps
the last `PAST_SEASON_LIMIT` = 10, numbers 1 to 10, or 81,440 bytes.

**`JobSecurity` after #45 (ERR-030-009).** Board & Ownership #45 owns a persistent per-club
board-confidence scalar. Keeping an independent `JobSecurity` scalar here alongside it would be **two
truths for one quantity** — they would diverge at the first restore with nothing to detect it — so at
**#45 T2** `BoardState.JobSecurity` stops being independent state and becomes a **derived band**
(`JobSecurityBand`, a `u8` enum) projected on read from #45's confidence. #30 keeps sole ownership of
`BoardObjective` and of the season-boundary pass/fail evaluation; only the *job-security* half moves to a
projection. Two consequences, both deliberate: the season block loses its last `float` (every other
management-layer spec — #28/#33/#40/#41/#42/#45 — is integer-only by requirement), and the representation
change is a **`SEASON_STATE_FORMAT_VERSION` bump**, so pre-T2 saves are rejected fail-loud with **no
migration** (cross-version migration is #50's subject). The bump lands with the *effect* at #45 T2.

`SeasonSaveCodec.Encode`/`Decode` gain the season block between the world and match blocks; the outer
frame becomes `version → matchPresent flag → world block → season block → (match block iff present)`,
and `SEASON_SAVE_FORMAT_VERSION` bumps 1 → 2 (§4). The codec never parses the world or match blob
(each keeps its own version gate) — the season block is the only new thing it reads.

## 3.7 Worked example — 4-club schedule

`clubIds = [10, 11, 12, 13]`, identity permutation. Circle method (M = 4, index 0 fixed):

| Round | Fixtures (home v away) |
|---|---|
| 0 | 10 v 13, 11 v 12 |
| 1 | 12 v 10, 11 v 13 |
| 2 | 10 v 11, 12 v 13 |
| 3 (2nd leg) | 13 v 10, 12 v 11 |
| 4 | 10 v 12, 13 v 11 |
| 5 | 11 v 10, 13 v 12 |

> **Corrected at #30 T0 (ERR-030-010).** Rounds 1 and 4 had their venues inverted — this table was
> hand-derived without applying the §3.1 round-parity rule two subsections above it. §3.1's
> pseudocode is authoritative and unchanged; see Appendix C for the measured justification.

12 fixtures = `N·(N−1) = 4·3` (FR-SN-002); each club appears once per round (FR-SN-003). If clubs 10
and 11 both finish P=3 W=2 D=0 L=1 with GF/GA giving equal GD and equal GF, club 10 orders above 11
by ascending `ClubId` (FR-SN-007 final key) — a total order.

## 3.7 T3b1 finance day completion (ERR-030-052)

The daily finance pass runs only in `RunWorldTickInFixedOrder`, after its career pass and before clock
advance. Slots 0–11 still run pre-round under §3.3.2; slot **11a** does not. A fixture's finance day is
completed by the following advance, after the round; zero-day/refused commands do not enter this slot.
The world's existing clock distinguishes completed days after save/restore, so T3b1 adds no finance
cursor or persisted gate. The season break uses the same path. Generic legacy/unwired empty loops skip
11a without creating cash; canonical new games and restored saves have one finance entry per club.
#40 owns the disabled gate and accounting; #30 forwards zero inputs and owns invocation only.
T-FN-DAY-001–006 in #40 §5.9 cover the runtime and compiled ordering contracts. Revenue magnitudes,
formula inputs and tuning remain T3b2; this back-prop grants no amount-production ownership to #30.

#region VersionHistory
| Version | Date | Author | Notes |
|---|---|---|---|
| 0.1 | 2026-07-22 | — | Initial algorithms: circle-method fixtures, table + tie-break, day-advance order, boundary roll, season codec, worked 4-club schedule. |
| 0.2 | 2026-07-22 | — | Section-file PASS-1: whole-round resolution (KD-9 / FR-SN-012/013a/013b / §3.4 / ManagedClubId), API-name corrections (`RunTick`→`MatchEnded`, `ResolveByClubId`), `uint` world-day, KD-collision + label reconciliation. See section-9 §9.3. |
| 0.3 | 2026-07-23 | — | Back-prop ERR-030-002 (at #41 approval): §3.3 `RunWorldTickInFixedOrder` tick order gains the injuries null seam as step 4 (after #28/#29, before the world-day tick); prose updated (steps 1–4). |
| 0.4 | 2026-07-23 | — | Back-prop ERR-030-003 (at #40 approval): §3.5 `RollToNextSeason` gains the #40 finance-settlement null seam at (b') (after (a') #43 point, before (c) regenerate); prose updated. |
| 0.5 | 2026-07-23 | — | Back-prop ERR-030-004 (at #31 approval): §3.3 `RunWorldTickInFixedOrder` tick order gains the transfers null seam as step 5 (after injuries, before the world-day tick; `AdvanceDay` → step 6); a deep-tier position reservation, empty at minimal. Prose + FR-SN-034 enumeration updated. |
| 0.6 | 2026-07-23 | — | Back-prop ERR-030-006 (at #34 approval): §3.3 `RunWorldTickInFixedOrder` tick order gains the staff null seam as step 6 (after transfers, before the world-day tick; `AdvanceDay` → step 7); a deep-tier position reservation, empty at minimal. Prose + FR-SN-034 enumeration updated. |
| 0.7 | 2026-07-24 | — | Back-prop ERR-030-007 (at #42 approval): §3.3 `RunWorldTickInFixedOrder` tick order gains the academy null seam as step 7 (after staff, before the world-day tick; `AdvanceDay` → step 8); prose records that this seam goes live at #42's own T-phase but is a latched one-shot, so all but one day per intake period costs two comparisons. |
| 0.8 | 2026-07-25 | — | Back-props ERR-030-008 + ERR-030-009 (at #45 approval): §3.3 tick order gains the **board null seam as step 8** (`AdvanceDay` → step 9; prose + "documented positions" extended to steps 1–8 / #45); §3.6 records that at #45 T2 `JobSecurity` is serialized as a **derived band** over #45's confidence rather than an independent scalar — removing the season block's last float and carrying a `SEASON_STATE_FORMAT_VERSION` bump with no migration path. |
| 0.7 | 2026-07-24 | — | Back-prop ERR-030-007 (at #32 approval): §3.3 `RunWorldTickInFixedOrder` tick order gains the scouting null seam as step 7 (after staff so a scouting day reads the day's staff state, before the world-day tick; `AdvanceDay` → step 8); a deep-tier position reservation, empty at minimal (fog-off ⇒ no assignment; `AdvanceScoutingDay` no-ops). Prose + FR-SN-034 enumeration updated. |
| 0.8 | 2026-07-24 | — | Back-prop ERR-030-009 (at #44 approval): §3.4 notes the #44 availability-filter null seam on the managed squad's resolve→configure path (empty until #44 T2; FR-SN-013). |
| 0.9 | 2026-07-25 | — | **ERR-030-010** (a) §3.1 pseudocode binds `ring := ids` (it was used but never defined); (b) (found at #30 T0 implementation): the §3.7 worked schedule's rounds 1 and 4 venue-corrected to agree with §3.1's round-parity rule (which is authoritative and unchanged). |
| 1.0 | 2026-07-27 | — | **ERR-030-015** (found at #30 T3 implementation / roadmap A5): §3.5's `RollToNextSeason` gains step **(c′) rebuild the calendar**. The prior block regenerated `Fixtures` but left `Calendar`'s cursor at `RoundCount`, so a season rolled from it was permanently unplayable — `AdvanceToNextFixtureDay` and `AdvanceAndPlayNextRound` both throw for the rest of the career, and the transform could not deliver FR-SN-029's multi-season continuity at all. Correction note + boundary-condition note added; (a')/(b') insertion points and every surrounding step unchanged. Also consolidated the two stale `Version` header fields. |
| 1.1 | 2026-07-27 | — | **Nine back-props landed atomically with the ten-spec approval wave.** (Authored as `-015`..`-024`; **`-015` was reassigned to `-025`** because #30's own T3 landing claimed `-015` on main first — see the header.) **ERR-030-022** (#35) — new **§3.3.1 tick-order reconciliation**: `ERR-030-007` was filed twice (#42 academy, #32 scouting), so §3.3 carried **two step 7s and two step 8s** plus an orphaned `AdvanceDay` comment; #32 → step 9, #35 media expiry → 10, `AdvanceDay` → 12, duplicate line deleted. **ERR-030-020** (#53) — the facilities seam at **step 0**, numbered zero rather than inserted as a new 1 because it must precede its same-day consumers *and* the six approved specs citing steps 1–8 by number must not be invalidated; §3.3.1 records the conflict and the judgement. **ERR-030-021** (#54) — the tenure seam at step 11 (after board, which it reads) and the `(b'')` boundary insertion point in §3.5; the terminating decision is #54's, not #30's. **ERR-030-023** (#35) + **ERR-030-025** (#46) — the conference-queue and match-item-projector null seams at §3.4's `EmitMatchOutcome` site, deliberately **two seams at one site** so #46's basic item type does not depend on #35 being approved. **ERR-030-024** (#46) — the drain generalized to sum across every external-delta producer. **ERR-030-016** (#36) — §3.4's resolve→filter→configure seam records that it admits multiple consumers, that the current pair composes order-independently **because both are removals**, and that a non-removal filter would need an explicit order. **ERR-030-017** (#47) + **ERR-030-019** (#50) — the outer-frame amendments are recorded in Appendix B. **Also fixed:** the file's duplicate `**Last Updated:**` headers. **Not touched:** the duplicate v0.7/v0.8 history rows below — frozen records, noted as errata in §3.3.1 rather than rewritten. |
| 1.2 | 2026-08-07 | — | **ERR-030-027** (the #29/#41 balance pass, closing the half of ERR-030-026 deferred to it): new **§3.3.2** pins where the round sits in the day order — the fixture day's own slots run at the top of `AdvanceAndPlayNextRound`, pre-round, so recovery lands before selection (tiers mean what they say) and the occurrence draw sits on matchday morning, fed by the FR-MD-010 appearance window (which never contains today). §3.3 pseudocode comment + §3.4 opening amended. #41's FR-MD-022 one-step contract untouched — this is a #30 wiring pin, chosen over splitting #41's step and bumping the medical format. |
| 1.3 | 2026-08-08 | — | **Balance-pass AR pass 3 (L1)**: §3.3's slot list still marked slots 2 (#29) and 4 (#41) "NULL SEAM today" while §3.3.2 — added in the same v1.2 amendment — reasons entirely from their being live; both now marked LIVE (T2), citing §3.3.2. Doc-only. |
| 1.4 | 2026-08-08 | — | **Balance-pass AR pass 5 (M2)**: §3.4 caught up with the loop it describes — the "null seam, empty until #44 T2" sentence retired (the ERR-030-009 seam has been LIVE via #41 FR-MD-023 since T2, both clubs, both paths); `PlayThroughEngine`'s pseudocode gains the filter + the #29 entry-fatigue projection + the XI derivation at the configuration site; `AdvanceAndPlayNextRound` gains the `RecordFixtureAppearances` step at its load-bearing position (before apply/emit/mark, pair-atomic). §3.4 had not been touched since v0.8 while three landings changed the code it specifies. |
| 1.5 | 2026-08-08 | — | **Balance-pass AR pass 6 (L4)**: §3.4's pseudocode gains the two lines its own prose and §3.3.2 make load-bearing — the pre-round `RunCareerDaySteps(worldDay)` call (ERR-030-027) and the clock-at-fixture-day guard that also defines the `worldDay` the block used undefined. |
| 1.6 | 2026-08-08 | — | **Balance-pass AR pass 7 (L2)**: v1.5's own new lines put `RunCareerDaySteps` ABOVE the F5 guards, contradicting §3.3.2's after-every-guard property two sections up and the code it specifies; reordered, with the season-complete refusal the code performs first added (it also makes `Calendar.DayOf(round)` well-defined). (Rows 1.4-1.6 were prepended descending and reordered ascending at AR pass 8 — the defect this file's own v1.1 note records fixing in itself.) |
| 1.7 | 2026-08-08 | — | **Balance-pass AR pass 12 (M1)**: the pass-3 slot-list correction had stopped above §3.3's prose — "(steps 1–7)" predated ERR-030-022's 0–11 numbering, the "when they land" list still counted #29/#41 as future, and the FR-SN-026 premise clause ("with only the world-day tick live") had been false since T2; all three corrected (byte-identity qualified to the WORLD blob — the career sub-blobs carry the day-steps' state). Note: the v0.8 row below claims the seam clause was extended to "steps 1–8" — the file read "1–7" at this correction, so that claim was inaccurate or the edit was later reverted; recorded here rather than silently rewritten. |
| 1.8 | 2026-08-08 | — | **ERR-030-029 (balance-pass AR pass 12, M4)**: the depleted-squad back-fill rule — press the least-injured back in until the engine's own selector can field the formation; in the limit the unfiltered squad, so the filter never leaves a club worse off; terminal refusal fails loud (F9) — had existed in NO spec while `PlayerCareerStates.SelectAvailable` implemented it and #36 §2 F7 / §5 T-NT-I-005 recorded the obligation as OPEN. §3.4 now owns it; the ERR-030-028 class (a shipped behaviour specified nowhere), on a behavioural rule rather than a byte layout. |
| 1.9 | 2026-08-08 | — | **ERR-030-030** (found at #28 T2a implementation): §3.3's slot 1 comment corrected from "NULL SEAM today" to LIVE — `RunCareerDaySteps` gathers the batch through `PlayerCareerStates.GatherTrainingInputs` and hands it to `ProgressionEngine.AdvanceDay` at slot 1, ahead of #29's slot 2 — and the surrounding prose updated to count #28 among the landed seams. §3.5 step (d)'s `AdvanceAges()` comment corrected: the daily half (age derivation, growth, retirement flagging) is LIVE at slot 1, but the step (d) call itself is `RunSeasonBoundary` — the roster-mutation half (retiree removal + regen) — which #28 T2a deliberately does not land, so (d) stays RESERVED, now stated as such rather than a flat "NULL SEAM". Recorded as the identical stale-seam-text class corrected for #29/#41 at balance-pass AR passes 11/12, recurring on the next subsystem to wire. |
| 2.0 | 2026-08-13 | — | **ERR-030-035, consumers half** (#44 C1/C2 landing): §3.4 stopped one landing short of the byte-layout half ERR-030-035 already fixed in Appendix A/B and §4/§2 (FR-SN-021) — three sentences still read "#44 … join the same seam at their own T-phases" / "when they join" as future tense after #44 had actually joined. Corrected to say #44's suspension view has joined (citing ERR-044-002 for the filter re-scope and ERR-044-003 for the depleted-squad rule #44 now inherits), with only #36 left as a future joiner; the composition-site sentence now names `src/discipline/Availability.cs` and `src/season-save/AvailabilityComposition.cs`. |
| 2.1 | 2026-08-13 | — | **ERR-030-037** (M8, adversarial review over the C1/C2 landing): §3.4's pseudocode gains the #44 loop it never had — `PlayThroughEngine` gains the `CardLedgerFold` construction and per-tick `ObserveTick` pump (`fold.ObserveTick(tap)` inside the tick loop), returns `fold` UNCOMMITTED, and `AdvanceAndPlayNextRound` gains the `OnClubFixturePlayed`×2 + `fold?.Commit(...)` pair, sequenced AFTER `f.Played := true` per M6's fix (`SeasonLoop.cs` v1.22) rather than before it as the code read pre-fix. §3.5's `RollToNextSeason` pseudocode gains step (f), `DisciplineRules?.RollToNextSeason()`, installed after (e)'s commits. Locked in code by `SeasonLoopDisciplineTests.ANewBanEarnedThisFixtureIsNotServedByThisSameFixture`. |
| 2.2 | 2026-08-13 | — | **L9** (a third adversarial-review pass over the C1/C2 landing, extending `ERR-030-037` rather than a new id): the M6 comment landed at v2.1 asserted `OnClubFixturePlayed` and `fold.Commit` are "BOTH fallible under a bound config" — false for `OnClubFixturePlayed`, which reads no `[GT]` and refuses only `clubId < 0`, a caller-contract bug no real fixture can trigger. Corrected to name `fold.Commit` as the fallible half alone; the placement argument (running the pair after `f.Played := true`) is unaffected, since it survives on `fold.Commit` alone. Locked in code (`src/season-save/SeasonLoop.cs` v1.23) by `SeasonLoopDisciplineTests.AThrowInsideTheServeAndCommitBlock_LeavesTheFixturePlayed_AndDoesNotDoubleServeOnRetry`. |
| 2.3 | 2026-08-13 | — | **ERR-030-039 (M17, a fourth adversarial-review pass over the C1/C2 landing)**: §3.4's `AdvanceAndPlayNextRound` gains a round-level `RequireCommittableConfig()` step, among the F5/clock guards and before `RunCareerDaySteps` — the four #44 `[GT]` guards asked ONCE for the whole round, since a bad `[GT]` is a property of the config and identical for every fixture in it. Filed because v2.1/v2.2's M6 comment stated only the benefit of the after-the-mark placement and asserted "nothing is lost by running the pair last", while the SAME method's appearance-record comment names that exact outcome — "the cursor never advancing, the season unrecoverable" — as the reason a fallible call must precede the mark. Two opposite rules for one hazard in one method. What M6 costs is now stated: a `fold.Commit` throw after `f.Played := true` leaves the fixture marked played, so the retry's unplayed-index filter skips it and its WHOLE card list is lost (Commit is all-or-nothing since M13), and once every fixture of the round has been marked this way the round throws F5 forever — the cursor never advances, `IsSeasonComplete` stays false and the boundary roll refuses, giving a career that saves and reloads cleanly and can never progress. Neither position escapes both hazards (before the mark, the same throw double-serves every outstanding ban in the league on retry), so the ordering STANDS and the cause is removed instead. Serve-strictly-before-commit is untouched. Code: `SeasonLoop.cs` v1.24, `CardLedgerFold.cs` v1.3. |
| 2.4 | 2026-08-15 | — | **ERR-044-003 stage 1**, owner decision: §3.4's `AdvanceAndPlayNextRound` pseudocode calls `OnClubFixturePlayed(f.HomeClubId, homeXi)` / `OnClubFixturePlayed(f.AwayClubId, awayXi)` rather than the club id alone, with a new comment explaining the extremis exemption (#30 §2.3 F9's depleted-squad back-fill can field a suspended player; without the exemption that appearance also served his ban, for free). The preceding comment block's "a ban is served by the club playing" is corrected to "served by the club playing WITHOUT him" to match the amended `#44` FR-DC-011. Matches `SeasonLoop.cs` v1.25. |
| 2.5 | 2026-08-15 | — | **`ERR-030-040` + `ERR-030-041`** (a reviewed-findings pass over the ERR-044-003 stage 1 landing): §3.4's `OnClubFixturePlayed` comment corrected — "its only guard is `clubId < 0`" went stale when stage 1 added `fieldedPlayerIds == null` beside it; both guards now named, with the structural reason the null case cannot fire on this path. §3.5 step (f)'s idempotency rationale replaced with the real reason (a FIRST run against a roll that is then refused), taken from `SeasonLoop.cs`'s own comment at the mirrored site. **Row added retroactively at v2.6 — as published, v2.5 shipped with its header entry but NO version-history row and no `Version:` field bump (the FR-CS-057 class again); the body edits themselves are v2.5's, unmodified.** |
| 2.6 | 2026-08-15 | — | **`ERR-030-042`** (a reviewed High from the same sweep): §3.4's depleted-squad rule (ERR-030-029) stated a SINGLE ordering key — "pressing the least-injured players back in one at a time — ascending remaining recovery, ties broken by earliest roster position" — and then asserted "#44/#36 contribute removals only and inherit the rule unchanged when they join — **#44 has**". #44 did not: `AvailabilityComposition.Reinstate` has run a TWO-TIER rule since C1/C2 (injured first; a suspended player only once no injured one remains), which #44 §2.3/§7.2 record as an owner decision and #30's spec set never stated. Implemented verbatim, §3.4 INVERTS that decision silently — the ordering key is written only by #41, so a suspended-but-uninjured player keeps the `int` default 0 and sorts to the FRONT. Fixed: the tiers are stated here as part of the rule #30 owns; "inherit the rule unchanged" requalified to the INVARIANT (viability, the selector probe, the unfiltered limit, F9) and explicitly NOT the ordering, with #36 required to state its own tier; the zero-default trap carried as a MUST NOT; the interaction with ERR-044-003 stage 1's serving exemption recorded (a wrongly-reinstated banned player's ban does not advance). #44 §7.2's two unbuilt tiers noted as future insertions into this list. §2.3 F9's parenthetical mirrored in the same commit (`section-2.md` v2.0). NO code change — the code is correct and the spec was wrong. |
| 2.7 | 2026-08-16 | — | **`ERR-030-044`** (an adversarially-reviewed High, spec + code same commit): §3.4's depleted-squad rule, both halves. **(a) Trigger clarification — not a decision change.** The probe this rule already names, `SquadRating.CanFieldStartingEleven`, IS `LineupSelector`'s full selection walk: eleven position-matched starters PLUS the seven-slot bench (`PLAYERS_PER_TEAM + SUBSTITUTES_PER_TEAM` = 18). The prose has read "unable to field the formation" / "a fieldable eleven" since ERR-030-029, and #44 §2.3 reads "cannot take the field at all", while the mechanism both cite has always meant eighteen — so a club with SEVENTEEN fit, position-complete players reaches the extremis tier while able to field a perfectly legal XI, and tier 2 is reachable on **bench depth alone**. Corrected to "cannot field WHAT SELECTION REQUIRES", with the mechanism authoritative. The eleven-vs-eighteen NARROWING (a short-bench posture: refuse to back-fill for bench slots) is recorded as the **OPEN owner question**, deliberately unresolved — it changes what a fixture is, and narrowing the probe without narrowing selection recreates the two-walks divergence `LineupSelector.TrySelect` was collapsed to prevent. **(b) Within-tier rule amendment — a defect correction.** Tier 2 ordered by earliest roster position, full stop; because the trigger fires on bench depth, the reinstated player enters the pool the rating-greedy selector draws the STARTING eleven from, so the key handed the selector whichever suspended player sat first on the roster and STARTED him — a club seventeen fit and one bench short fielded its best banned man in a fixture it could have played legally without him, and ERR-044-003 stage 1's exemption then stalled that ban indefinitely. §3.4's own rationale states that reinstating a suspended player into play "stalls the suspension itself", so the stated ordering key produced exactly the outcome the same rule's rationale forbids — an ERR, not an owner question. The key becomes "the first candidate, in roster order, the selector would BENCH; earliest roster position only when no candidate choice keeps every reinstated-suspended player out of the XI", stated normatively as three passes (benchable / fieldable-at-all / roster-order fallback for the multi-reinstatement case). Tier 1's key, the outer loop, the never-worse-than-unfiltered limit and §2.3 F9's terminal refusal are untouched; the "tier order is not cosmetic" paragraph is amended to the two-case form (benched ⇒ ban advances; forced start ⇒ exempt, and only then does the ban stall). Digest invariance NOT claimed for a season whose extremis tier fires — a different player is reinstated, which is the fix. Code: `src/season-save/AvailabilityComposition.cs` v1.5, locked by `AvailabilityCompositionExtremisTests` (two of whose four cases fail at the pre-fix commit). Cross-filed at #44 as **`ERR-044-019`**. |
| 2.8 | 2026-08-16 | — | **`ERR-030-045`** (an adversarially-reviewed High continuing `ERR-030-044`'s, spec + code same commit): §3.4's tier-2 within-tier key, **pass 3**. v2.7 amended passes 1 and 2 and left pass 3 at "earliest roster position", justifying it with "the outer loop presses another player back and asks again, so passes 1 and 2 still decide the reinstatement that finally closes the gap". That justification was false in both halves, and the code, this section and the new suite all asserted it. **Fieldability is monotone in adding players**, so while the club is short by more than one the probe rejects EVERY candidate: passes 1 and 2 are structurally unreachable and pass 3 decides every reinstatement except the last, blindly. And the blindly chosen man then appears in every later candidate's starting eleven, so `AnyReinstatedSuspendedStarts` makes pass 1 unsatisfiable for the final pick too and it falls to roster order as well — net behaviour at `k >= 2` was *exactly* the pre-`ERR-030-044` behaviour, in the case a mass-suspension club reaches more readily than the single-reinstatement one v2.7 was verified against. Demonstrated by probe: a nineteen-man roster two short, whose roster-earliest banned player is the club's best forward, composed an XI containing him while the alternative pair completes the squad and benches both. Pass 3's key becomes **ascending selector rank** (`SquadRating.PlayerRating` — a new straight delegation to `LineupSelector.MeanAttribute`, NOT a second rating formula in `season-save`; the parallel-surface trap `SquadRating` exists to prevent), ties broken by earliest roster position. The property that matters is that it is **safe without a probe**, which is what the blind passes need: weakest banned back first, so the best is reached only when nothing weaker closes the gap. §3.4's "the stall is now confined to the forced-start case, where no candidate choice avoids it" is corrected — the stall is confined to a reinstatee who is **actually fielded**, and that is reached two ways (a single reinstatement with no benchable candidate, the sole goalkeeper being canonical; and a `k >= 2` set in which every completing choice starts someone). The key **minimises** the second case and does not eliminate it; positional forcing can compel it outright. Stated as a minimisation, not a guarantee, and named as part of the recorded forced-start compromise the unbuilt #44 §7.2 tiers delete. Tier 1, the outer loop, the never-worse-than-unfiltered limit and §2.3 F9 are untouched. Code: `src/season-save/AvailabilityComposition.cs` v1.6, `src/match-engine/SquadRating.cs` v1.5; locked by two `AvailabilityCompositionExtremisTests` cases observed failing at the pre-fix commit and green after. Cross-filed at #44 as an amendment to `ERR-044-019` (§2.3 / §7.2). |
| 2.9 | 2026-08-16 | — | **`ERR-030-046`** (an **ESCALATED** High — the same defect survived v2.7's and v2.8's fixes, so the third attempt was ruled rather than iterated; the no-third-identical-retry rule): §3.4's tier-2 within-tier rule is **no longer an ordering key**. v2.8's ascending-`SquadRating.PlayerRating` fallback is a **global scalar** while `LineupSelector` selects **per position**, so where the fit squad is thin in the globally *weakest* banned player's position the blind pass presses exactly him back — into a slot no fit player can contest — he **starts**, the reinstated-suspended test is then unsatisfiable for every later candidate, and the fieldable-at-all pass takes the final pick in roster order. Measured on generated mass-suspension fixtures, **≥ 476 of 1920** had a clean completing choice the algorithm missed. **Root-cause class: an element-wise greedy decision of a set-valued constraint** — a club is completed by a SET, whether that set starts a banned man is a property of the SET, and it is decided per position, so no per-player scalar can express it. The rule becomes a **capped exhaustive clean-completion search**: candidates ordered ascending by rating (ties on roster index — a total order, and now the only thing the order decides); every subset probed, sizes ascending, lexicographic within a size; preference fewest reinstated-suspended starters, then smallest subset, then canonical first, with the first zero-count subset globally optimal; one member committed per pass under a stated commit rule. New `[FIXED] SeasonSaveConstants.EXTREMIS_SEARCH_CANDIDATE_CAP = 12` bounds the enumeration (`2^13` probes) — an algorithmic budget, **not** a `[GT]`, **not** subject to KD-W1 — beyond which the pass degrades to the ascending-rank greedy with no minimality claim, self-healing as each commit lowers the count. **The guarantee is now a THEOREM:** within the bound the composed squad fields the MINIMUM achievable number of reinstated-suspended players in its eleven, minimised over every completing subset — zero whenever any completing choice benches them all — so one starts only in a probe-verified forced start; the induction step is that committing a non-completing member `c` of `R*` cannot raise the optimum, since `R* \ {c}` stays available and `F ∪ {c} ∪ (R* \ {c})` is byte-identical to the probed `F ∪ R*`. Termination unchanged (`availableCount` strictly increases; §2.3 F9 at the bound; no repair loop). **Residual stated exhaustively and NOT as a route enumeration** (that form was falsified twice): (i) forced starts, where the minimum is positive — sole-GK forcings and their `k ≥ 2` generalisations, and there the ERR-044-003 stage-1 exemption stalls exactly the fielded bans and no fewer; (ii) the beyond-cap corner. `ERR-030-044`'s two-case and `ERR-030-045`'s three-case guarantee statements are **SUPERSEDED**, not amended, and the pass lists they wrote here are no longer normative. Tier 1's key, the outer loop, the never-worse-than-unfiltered limit, §2.3 F9 and FR-DC-018's identity fast path are untouched; no RNG, no draw site, no format-version movement; digest invariance still not claimed for a season whose extremis tier fires. Code: `src/season-save/AvailabilityComposition.cs` v1.7, `src/season-save/SeasonSaveConstants.cs` v1.9 — **no change to `SquadRating.cs` / `LineupSelector.cs` / `MatchEngine.cs`**. Locked by `AvailabilityCompositionExtremisTests` (5 → 8 cases): the `WeakPositionExtremis` mutant-killer (observed FAILING at the pre-fix tree — the banned midfielder in the composed XI), the `MinimalStallExtremis` minimisation lock (dirty count exactly 1, benched reinstatee's ban advancing while the forced keeper's stalls, driven through a played round), and the `CapFallbackExtremis` beyond-cap termination lock. Cross-filed at #44 as an EXTENSION of `ERR-044-019` (`section-2.md` v0.17, `section-7.md` v0.10). |
| 2.10 | 2026-08-16, even later still | — | **Round-4 reviewed-findings pass over the `ERR-030-046` landing (six findings, all fixed).** §3.4's Commit bullet is amended to two proven cases plus a fail-loud third, rather than a re-choice third case that was never proven reachable: a new **monotonicity lemma** bullet states that `LineupSelector`'s per-position top-`k` selection makes `dirty(R)` monotone non-decreasing under adding candidates, so a completing singleton is already the global minimum and a `|R*| ≥ 2` winner whose every member singly completes cannot arise — verified over 6,858 oracle cases (`thirdBranchReachable = 0`) and by behaviour-identity of the collapsed form over 3,966 further cases and 11/11 tests. The Commit bullet's third case is now `AvailabilityComposition.ChooseSuspendedCandidate` failing loud, naming the lemma, rather than re-choosing among size-1 completing subsets — that re-choice machinery is deleted, not dead-coded, and the warning that a Stage-1 role-weighted or cross-class selector would reopen the branch is carried in the lemma bullet itself. A **fourth Commit case** states, for the first time, what happens when no subset completes at all: commit the weakest candidate, with the outer loop's own `availableCount == total` bound reporting §2.3 F9 — previously only the code's `bestSize == 0` fallback did this, undocumented. A new **full-set probe first** bullet records the matching Low fix: one probe over `F` plus every remaining candidate, sound by the same monotonicity argument, skips the whole `m·2^m` enumeration on that branch. Both **"self-heals" statements were wrong the same way** — the Cap bullet and residual (ii) each said the beyond-cap fallback self-heals, true of the exact search resuming, false of the guarantee (a greedily committed candidate is never revisited, so the composition can remain above the minimum for that fixture); both corrected here, at `SeasonSaveConstants.cs`, at `AvailabilityComposition.cs` (two sites), and at the mirrored residual in `discipline-suspensions/{section-2,section-7}.md`. The Cost bullet gains an **allocation** sentence: measured, `m = 12` (the cap) costs ~74.5 ms and ~157 MiB transient against ~0.22 ms / ~460 KiB at `m = 4`, season cadence and the cap's own unreachability keeping both acceptable and `Compose`'s FR-DC-018 identity fast path unaffected. No change to the guarantee, the residual's substance, the tier order, the outer loop, §2.3 F9's terminal refusal, `SquadRating` / `LineupSelector` / `MatchEngine`, or any RNG/draw-site/format-version. Code: `src/season-save/AvailabilityComposition.cs` v1.8 (also: the candidate gather now requires `suspended[i]`, not `removed[i]` alone — Low, ERR-030-046 follow-up, documented-not-enforced), `SeasonSaveConstants.cs` v1.10, `src/match-engine/SquadRating.cs` v1.6 (doc only — `PlayerRating`'s own "Why this seam exists" paragraph still stated ERR-030-045's falsified rationale in present tense; corrected, with the v1.5 history row annotated rather than rewritten). Tests: `AvailabilityCompositionExtremisTests.cs` v1.3, +2 mutant-killers — `InCapBoundaryExtremis` (`m == CAP` exactly, kills the cap comparison mutated `>` → `>=`) and `TiedForcedStartExtremis` (two candidates tied at the same positive dirty count, kills the preference comparison mutated `<` → `<=`) — each verified by actually applying its named mutant, running the filtered suite, observing the failure, and reverting. `spec-error-log.md`'s `ERR-030-046` row gains a dated annotation covering this closure. |
| 2.11 | 2026-08-16, round 5 | — | **Round-5 reviewed-findings pass (two findings, both fixed).** **(M1, annotation only.)** The v2.10 row above's "`AvailabilityComposition.cs` (two sites)" undercounts: that round-4 diff corrected **THREE** sites in `AvailabilityComposition.cs` (~152, ~421, and the inline comment inside `ChooseSuspendedCandidate`'s Cap branch at ~528), not two, and missed a **ninth** site entirely — `AvailabilityCompositionExtremisTests.cs`'s own `CapFallbackExtremis` comment still carried the pre-fix "it self-heals … the exact search resumes for every later pass" sentence, in a file the same round-4 commit edited. The real corrected-site total across the whole sweep is **NINE**: this section's Cap bullet + residual (ii); `AvailabilityComposition.cs` ~152, ~421, ~528; `SeasonSaveConstants.cs` ~118; `discipline-suspensions/section-2.md`; `section-7.md`; and the test comment. Fixed at that file (v1.4) and annotated in place — not rewritten — here, at `SeasonSaveConstants.cs` (v1.11), `AvailabilityComposition.cs` (v1.9), `discipline-suspensions/section-2.md` (v0.19), `section-7.md` (v0.12), and `spec-error-log.md`'s `ERR-030-046` annotation. No behaviour, guarantee, or normative rule changed. **(L-t3.)** Two normative bullets in the Cap-search rule above carried review-severity labels — "Full-set probe first (Low)." and "Allocation, not just walk count (Low):" — left over from the round-4 finding list rather than stated as spec text. Labels dropped; the findings' severities remain recorded at v2.10's own row. No rule text changed. |
| 2.12 | 2026-08-17 | — | **Two §3.4 OPEN OWNER QUESTIONS closed by owner decision — documentation only, no rule, algorithm, constant or code change.** (a) The back-fill **trigger stays the full eighteen-player selection walk**; the short-bench posture is refused and `ERR-030-044`'s open half is closed. (b) The **beyond-cap branch keeps degrading to greedy**; refusing the fixture is rejected as breaking the never-worse-off-than-no-filter invariant for an unreachable corner. Both decisions are written inline at the rules they govern rather than only in a tracking file, and both name what would reopen them (the `ERR-044-003` cover ladder; a card rate or squad rule that makes `m > 12` reachable). |
| 2.13 | 2026-08-17, later | — | **H5 (High, reviewed adversarial-review finding) — the v2.12 beyond-cap decision's justification cited a detector that does not exist.** The Cap decision's closing sentence claimed "the branch is instrumented and locked, so that evidence arrives as a failing test, not as a surprise." Verified false against the code: `AvailabilityComposition.ChooseSuspendedCandidate`'s `EXTREMIS_SEARCH_CANDIDATE_CAP` comparison is a bare early return of the weakest candidate — no counter, no event, no log, no throw — and the only lock, `CapFallbackExtremis_BeyondTheCandidateCap_StillTerminatesAndFieldsASquad` (`AvailabilityCompositionExtremisTests.cs`), constructs its thirteen banned players inside the test, so it proves termination/fieldability/determinism of the fallback but cannot fire because a real season reached `m > 12`. Rewritten to state that beyond-cap entry is currently UNDETECTABLE in production, with the missing detector recorded-not-fixed: the owed work is a recorded counter or fail-loud diagnostic on the branch plus a test asserting the counter moves, urgent at the W2 arming / foul-and-card recalibration, which is expected to move the very card rate the revisit trigger watches (already measured ~67% drifted — `open-issues.md`, the foul/card entry). The owner decision itself (degrade-to-greedy stays; refusing the fixture rejected) is unchanged — only its stated justification. Documentation only; no rule, algorithm, constant, or code change. |
| 2.14 | 2026-08-17, later still | — | **Reviewed-findings pass, two Lows, both fixed.** **L4:** the eleven-vs-eighteen `OPEN OWNER QUESTION` block that v2.12 closed was left standing below its own closure with no marker, so `grep "OPEN OWNER QUESTION"` found a question that reads open one line above its own "✅ DECIDED" answer. Prefixed in place with a `**SUPERSEDED August 17, 2026 …**` marker line, matching the `SquadRating.cs` "kept only as history" annotation convention (v2.10's row cites it) — the original question text is unchanged, not deleted. **L14:** the same ✅ DECIDED block claimed the `ERR-044-003` cover ladder "retires the eleven-vs-eighteen question **entirely**," which overstates it — generated cover retires the *reinstatement* of a banned player onto a depleted bench, but the eighteen-player selection walk still decides whether a bench slot counts as needing cover at all, so the trigger itself is not retired. Reworded to name exactly what retires (reinstatement) and what still turns on the trigger (whether cover is generated for a bench slot in the first place). Neither fix changes the decision, the rule, an algorithm, a constant, or code. |
| 2.15 | 2026-08-18 | — | **Reviewed-findings pass, one Low (L5), documentation only.** The monotonicity lemma's headline sentence — "a completing singleton cannot coexist with a strictly better `|R* | ≥ 2` winner" — quantified over every `|R*| ≥ 2` winner, but the sentence immediately before it proved only the narrower claim: a completing singleton `{c}` is the global minimum over completing SUPERSETS of `c`, which says nothing about a completing `R*` that omits `c` entirely. Fixed by adding the missing step rather than weakening the claim: the same per-class independence the lemma already states (adding a candidate can only affect its own class, never another's) means a completing singleton exists only when the squad's whole shortfall sits in one class, which (a) pins `|F| ≥ 17` — the eighteen `CanFieldStartingEleven` requires, minus the one slot `c` fills — and (b) means ANY completing set, of any size, must itself contain a member of that same class, which alone already closes the sole deficit; so every completing `R*` contains a completing singleton (not necessarily `{c}`, but one of the same class) and the search's monotonicity bounds it below `R*`'s own `dirty`. The unrestricted conclusion now follows from definitions already stated in this section rather than outrunning them. No algorithm, constant, guarantee, or code changed — the search, the cap, the tier order, and `Compose`'s FR-DC-018 fast path are all untouched; this closes a proof gap the load-bearing use (superset monotonicity alone) never actually depended on. **⚠️ CORRECTED August 18, 2026 (v2.16): the step this row added was itself UNSOUND in the very case this section names as its headline** — both halves of its class-partition derivation fail (the "only when" and the `|F| ≥ 17` inference); see v2.16, which replaces the derivation. The row is kept as history, not as the current proof. |
| 2.16 | 2026-08-18 | — | **Reviewed-findings pass, one High (H-A), documentation only — the v2.15 proof step REPLACED; it was unsound in the `ERR-030-044` bench-depth case.** v2.15's derivation asserted (i) "a completing singleton exists **only when** `F`'s entire shortfall sits in one position class — `c`'s own", and (ii) "`F`'s slot classes sum to the eighteen `CanFieldStartingEleven` requires", deriving `|F| ≥ 17` from (ii). Both halves fail against this section's own definitions: `CanFieldStartingEleven` is eleven position-matched starters PLUS a seven-slot bench that is **not class-typed** (the `ERR-030-044` clarification three blocks above the lemma), so in the bench-depth case — tier 2 reached with a position-complete XI, needing only an eighteenth body — a completing singleton exists, EVERY singleton completes, and **no position class is short at all**, refuting (i)'s "only when" and leaving its follow-on ("any completing `R` must contain a member of that same class") with no class to name; and (ii) is not a fact about `F` at all — `F` may hold 25 players and still lack a goalkeeper — so `|F| ≥ 17` did not follow from it. Replaced with the direct derivation the review verified: `{c}` completing ⇒ `|F| + 1 ≥ 18` ⇒ `|F| ≥ 17` (straight from the probe requiring eighteen distinct players); then, fieldability being pure counting (per class for starters, total for the bench), case (a) `F`'s XI position-complete ⇒ the shortfall is pure count and every singleton completes; case (b) otherwise ⇒ per-class independence confines the deficit to `c`'s class `X`, every completing `R` contains an `X`-member `d`, and `F ∪ {d}` matches `F ∪ {c}` in every per-class count at `|F| + 1 ≥ 18`, so `{d}` completes. Either way `R` contains a completing singleton and monotonicity bounds `dirty(R)` below by it — same conclusion, no false premise. Each step was checked against `LineupSelector.TrySelect` (the per-class starter walk, the untyped bench loop, the pure-counting failure conditions) and this section's own `ERR-030-044` trigger-clarification block before writing. The CONCLUSION was never false (the review enumerated the cases and found no counterexample), and the theorem, the search, the cap, the commit rule and the code are all unaffected — but this block exists specifically because two weaker claims were falsified within two days (v2.7 → v2.9), and a proof step false in the section's own headline case does not meet that bar. v2.15's row is annotated in place, not rewritten. |
| 2.17 | 2026-08-18 | — | **ERR-030-047** (adversarial-review round 6, H1 — spec-text only, no code change; the code was already correct): §3.4's normative pseudocode was never updated when `ERR-044-014` (August 16, 2026) changed the call it specifies. The serve step still read the two-argument `OnClubFixturePlayed(f.HomeClubId, homeXi)` / `OnClubFixturePlayed(f.AwayClubId, awayXi)` (the v2.4 form) and the fallibility comment still said the method "has TWO guards" (the v2.5 count), while the real signature has been `OnClubFixturePlayed(int clubId, int[] clubPlayerIds, int[] fieldedPlayerIds)` with THREE guards — `clubId < 0` (F2), `clubPlayerIds == null` (ArgumentNullException, the ERR-044-014 addition) and `fieldedPlayerIds == null` (ArgumentNullException, ERR-044-003 stage 1) — since `src/discipline/DisciplineRules.cs` v1.7 / `src/season-save/SeasonLoop.cs` v1.29. Worse than the stale signature, **the unfiltered-roster precondition ERR-044-014 introduced appeared nowhere in this spec**: serving MUST read the UNFILTERED roster (every id whose ban is being served is precisely an id the availability filter has just removed), so an implementer wiring the serve step off the filtered squad — the only squad the pre-fix pseudocode ever bound — would make every suspension unservable: bans never decrement, every suspension is permanent, silently, no throw and no log. Fixed on BOTH resolution paths: `PlayThroughEngine`'s pseudocode resolves `homeRoster`/`awayRoster` explicitly, derives `homeRosterIds := RosterIds(homeRoster)` / `awayRosterIds := RosterIds(awayRoster)` off the UNFILTERED `squads.ResolveByClubId(...)` output — resolved one statement above the `SelectAvailable` filter that consumes the same instance — and returns the pair; `ResolveRound(f, squads)` outputs the same pair from its own resolve → filter site (ban serving runs on both paths, now also stated in §3.4.1); the serve step becomes `OnClubFixturePlayed(f.HomeClubId, homeRosterIds, homeXi)` / `(f.AwayClubId, awayRosterIds, awayXi)` with the precondition carried as a normative MUST comment; and the guard comment names all THREE guards with both structural null-exclusions (`FieldedXi`'s and `RosterIds`' gates). Verified against `DisciplineRules.cs:318-345` and `SeasonLoop.cs:984-985`/`1622-1638` before writing. Filed at `spec-error-log.md` v2.45. |
| 2.18 | 2026-08-18 | — | **ERR-030-048** (adversarial-review round 7, H4 — spec-text only; the code was already correct). §3.4's `AdvanceAndPlayNextRound` pseudocode ran the `OnClubFixturePlayed` pair and `fold?.Commit` at the same indent as `f.Played := true`, i.e. UNGATED inside the fixture loop — while the comment block directly above justified their null-safety by appealing to "the same condition this whole block already runs under". No such condition existed in the block. The live code wraps both calls in `if (_disciplineDriver != null)` (`SeasonLoop.cs:982`) and `RosterIds` returns **null** when discipline is unwired (`SeasonLoop.cs:1751-1756`), so an implementer following the pseudocode literally passes null and takes the `clubPlayerIds` `ArgumentNullException` (`DisciplineRules.cs:329`) on the FIRST fixture of any career without discipline wired — the loud twin of the silently-permanent-ban defect `ERR-030-047` fixed one round earlier, in the same block, from the same omission. The `fold?.Commit` on the next line being `?.`-guarded made the gap read as deliberate. Pair and commit now sit under an explicit `if discipline is wired:`, and the null-safety comment cites that gate instead of a gate that was not there. Recorded in passing, because it is the reason the two defects are twins: what the block IS NOT gated on is a CAREER being wired — a ban is served by the club playing without him, on both resolution paths. | — |
| 2.19 | 2026-08-18 | — | **Adversarial-review round-7 finding M7** (spec-text only; the code was already correct). `PlayThroughEngine`'s pseudocode body derived `homeXi`/`awayXi` via `StartingElevenPlayerIds(...)` directly — a call that never returns null — while the serve-step comment (§3.4, below the pseudocode) justified skipping a null check on those same variables by citing `FieldedXi`'s null-gating, a DISTINCT producer (`SeasonLoop.cs:1721-1724`: `_career == null && _disciplineDriver == null ? null : SquadRating.StartingElevenPlayerIds(squad)`). The pseudocode's own body therefore did not support the null-safety argument built on it two names later. Fixed: `PlayThroughEngine` now derives `homeXi := FieldedXi(home)` / `awayXi := FieldedXi(away)`, with `StartingElevenPlayerIds` named as `FieldedXi`'s inner walk once the gate has passed; §3.4.1's prose description of `ResolveRound` corrected the same way, so both resolution paths are stated to derive their XIs through the same producer. Verified against `src/season-save/SeasonLoop.cs:1721-1724` before writing. | — |
| 2.20 | 2026-09-11 | — | **ERR-030-051 / #40 T2b.** Step (b') becomes live. The complete finance result is computed there from the final table before regeneration, then installed only after `BeginNextSeason` succeeds; refused rolls leave finance state untouched. The prior mid-roll-save wording is retired because `RollToNextSeason()` is synchronous and exposes no such save seam. |
| 2.21 | 2026-10-08 | — | **T3b1 / ERR-030-052.** finance slot 11a completes a day after fixture resolution; existing pre-round slots unchanged. |
| 2.22 | 2026-10-08 | — | **PR #491 review.** finance slot 11a publishes only after every club succeeds. |
| 2.23 | 2026-10-09 | — | **ERR-030-053 / PR #491 Codex review.** complete the final fixture day before settlement; preserve refused-roll atomicity. |
| 2.24 | 2026-10-19 | — | **ERR-028-025** (#28 boundary landing): §3.5 pseudocode replaces the reserved `AdvanceAges()` with the staged `PrepareSeasonBoundary` / `CommitSeasonBoundary`, (d′) reconciles against the planned rosters, commits after (e), and the FR-DC-013 retirement drop follows; the "only partly landed" paragraph is superseded. |
| 2.25 | 2026-10-20 | — | **ERR-030-056** (#31 T2): §3.5 pseudocode gains step (d″) — #31's `PrepareSeasonBoundary` staged after (d)/(d′), installed after (e); the new paragraph names `SeasonLoop.SubmitTransferBid` as ERR-030-005's mid-season roster commit (exact-value #40 staging, `SeasonTransferRoster` re-home, publish on Accepted) and records the `TransferFee` refusal once #31 is wired. |
| 2.26 | 2026-10-20 | — | **ERR-030-057** (#31 T2 AR round 2): §3.5 (d″) pseudocode read `boundary.RetiredPlayerIds` unconditionally although `boundary` is null without #28 — now `boundary ? … : []` for the retirees, the arrivals and the FR-DC-013 drop, matching `SeasonLoop.RollToNextSeason`; (d″) derives the window as `SummerWindowFor(clock, Calendar.DayOfRound(0))` against the already-rolled calendar (ERR-031-011, was `SummerWindowFrom(clock)`); the (d″) paragraph and the (c′) correction note record that the window's close no longer follows roll timing — only its open day (the season-begin day) and #28's regen construction day do. |
| 2.27 | 2026-11-18 | — | Describe shutdown checkpoints and discard of a cancelled round. |
| 2.28 | 2026-11-20 | — | #44 T3 defines quick-sim cards, their commit point, and scoreline compatibility. |
| 2.29 | 2026-12-23 | — | **ERR-030-061** (#33 ERR-033-006 back-prop, owner-approved): new §3.3.3 defines the slot-3 drain and standing values, the expectation category and the change-of-club call. §3.4 records each played fixture once per club, with all checks before the first write. ERR-030-024's sum and clamp are retired. Live at #33 T2; no code today. |
| 2.30 | 2026-12-24 | — | **ERR-030-061** (PR #601 review): §3.3.3 drains every waiting delta, oldest first, and an accepted transfer drops the player's undelivered deltas before `OnClubChanged`. The §3.4 pre-check also refuses a repeated player id. The id was `ERR-030-060` until PR #600 was found to use it. No code today. |
| 2.31 | 2026-12-24 | — | **ERR-030-061** (PR #601 second review): §3.3.3 calls `OnPlayerDeparted`, which replaces `DropPendingDeltas` and also closes anything that could still create an old-club effect; queue order holds across a save. |
| 2.32 | 2026-12-30 | — | **ERR-030-062**: §3.4 stores the score with the played mark; §3.6 checks scores against the table when writing and reading. |
| 2.33 | 2026-12-31 | — | **ERR-030-063**: §3.5 step (e) adds the finished season to `PastSeasons`; §3.6 writes and checks it, with a worked size. |
| 2.34 | 2026-12-31 | — | **ERR-030-064**: §3.6 refuses a finished season whose table cannot be replayed; §3.5 step (e) refuses to keep a season with an unplayed fixture. |
#endregion
