# Competition Structure #43 — Section 3: Core Algorithms

**Created:** July 24, 2026
**Last Updated:** December 24, 2026 (v0.4 — Specify the instance seed formula (ERR-043-004) and pass ranked club ids to the promotion transform (ERR-043-006).)
**Last Updated (prior):** December 22, 2026 (v0.3 — Describe round-robin conversion and result updates at composition (ERR-043-002).)
**Last Updated (prior):** July 24, 2026 (v0.2 — cross-set AR pass 3; prior v0.1 initial)
**Version:** 0.4
**Status:** APPROVED

---

## 3.1 The registry & formats (FR-CP-001..006)

The `CompetitionSet` is a canonically-ordered collection of instances. Instance 0 is the #30 league
**binding** (no data); every other instance owns its entrant set + per-format state and drives
#30's pure machinery:

- **RoundRobin** — `Fixtures := FixtureScheduler.Generate(entrants, instanceSeed)`;
  `Table := LeagueTable.Empty(entrants)`. The season composition root calls these helpers and stores
  their output as #43's records (§2.2). To apply a result, the root reconstructs the #30 working
  table from the saved rows, invokes `ApplyResult`, and replaces the affected fixture and standings
  records together. Restoring an existing season uses the saved records.
  `instanceSeed := DeriveInstanceSeed(worldSeed, competitionId, seasonNumber)`, a pure derivation
  owned by the season composition root:

  ```
  DeriveInstanceSeed(worldSeed, competitionId, seasonNumber):   # all values unitless
      require competitionId >= 1 and seasonNumber >= 0          # i32; worldSeed is any u64
      key := (u64(competitionId) << 32) | u64(seasonNumber)
      return Mix(worldSeed XOR key XOR COMPETITION_INSTANCE_SEED_DOMAIN)   # SplitMix64 finalizer, any u64
  ```

  The key packs both ids without overlap, and XOR and `Mix` are one-to-one. Distinct instances in
  one world therefore always get distinct seeds. They may still get the same schedule: two clubs
  have only two possible schedules (ERR-043-004). **Worked example:** `worldSeed = 19`,
  `competitionId = 1`, `seasonNumber = 0` gives `0x844D961346E0A85D`.
- **Knockout** — rounds are drawn (§3.2) and persisted (§3.3); fixtures for a round are the drawn
  pairings.
- **GroupThenKnockout** — a keyed group-assignment draw (`GroupAssign` purpose) partitions the
  canonical entrant list into groups; each group is a RoundRobin sub-instance; group winners feed a
  knockout `BracketState`.

## 3.2 Keyed draws (deep — FR-CP-007/008/009, the #41 §3.1.1 / #32 §3.3 mechanism)

```
DeriveDrawOrdinal(seasonNumber, roundIndex, slotIndex, purpose) -> u64:
    assert 0 <= roundIndex < CP_ROUND_RADIX                # bound guards (F5)
    assert 0 <= slotIndex  < CP_SLOT_RADIX
    assert 0 <= purpose    < CP_PURPOSE_RADIX
    return (((u64)seasonNumber * CP_ROUND_RADIX + roundIndex) * CP_SLOT_RADIX + slotIndex)
           * CP_PURPOSE_RADIX + purpose

DrawRound(competitionId, seasonNumber, roundIndex, canonicalEntrants) -> int[]:   # FR-CP-009
    drawn := copy(canonicalEntrants)                       # ascending ClubId base (FR-CP-005)
    n := drawn.length
    for i in 0 .. n-2:                                     # keyed Fisher–Yates
        r := KeyedDraw(competition.draws, competitionId,
                       DeriveDrawOrdinal(seasonNumber, roundIndex, i, Pairing)) mod (n - i)
        swap(drawn[i], drawn[i + r])
    return drawn                                           # pairings: [0]v[1], [2]v[3], ...
```

Position-independent: same `(competitionId, seasonNumber, roundIndex, slotIndex, purpose)` ⇒ same
draw across call orders, days, and save/restore; distinct `competitionId`s (`entityId`) make
concurrent competitions mutually independent (FR-CP-024). Radices are fixed constants; purposes
APPEND-only. **No cursor exists** — nothing to serialize, nothing to race.

**Worked example.** Cup `competitionId = 5`, season 0, round 0, canonical entrants
`[3, 7, 12, 20]` (`n = 4`): `i = 0` keyed draw mod 4 → say `2` ⇒ swap idx 0↔2 → `[12, 7, 3, 20]`;
`i = 1` draw mod 3 → say `0` ⇒ no swap; `i = 2` draw mod 2 → say `1` ⇒ swap idx 2↔3 →
`[12, 7, 20, 3]`. Pairings: **12 v 7, 20 v 3**. Re-running in any order reproduces it exactly;
shuffling the input first (then canonicalizing) reproduces it too (the FR-CP-005 lock).

## 3.3 Bracket lifecycle (deep — FR-CP-010/011)

```
ResolveKnockoutRound(comp):
    require prior round fully resolved                     # F2
    if comp.Bracket.CurrentRoundEntrants is not drawn:
        entrants := canonical(currentRoundParticipants)    # round 0: the entrant set; else prior winners
        comp.Bracket.Rounds += { Entrants = DrawRound(...), Winners = [] }    # persisted (FR-CP-010)
    # fixtures = the drawn pairings; each resolves via the #30 resolution paths (managed club ->
    # MatchEngine, others -> the FR-SN-013a model); winners recorded per pairing.
```

**Winner determination (FR-CP-026):** a pairing's fixture resolves through the #30 paths to a
scoreline; a decisive scoreline names the winner directly. A **level** scoreline resolves via one
keyed tie-break draw — `KeyedDraw(competition.draws, competitionId, DeriveDrawOrdinal(seasonNumber,
roundIndex, pairingIndex, ShootoutTiebreak)) mod 2` selects the pairing entrant (`0` = the first,
`1` = the second) — deterministic, cursor-free, save/restore-stable like every #43 draw; a
non-level result makes **no** tie-break draw. Extra time / replays / two-legged aggregation are §7
extensions that replace this rule as a reviewed change.

Coherence gates (F4, enforced at decode **and** at each mutation): `Winners[k]` ∈
`{Entrants[2k], Entrants[2k+1]}`; `|Rounds[r+1].Entrants| == |Rounds[r].Entrants| / 2`; round-0
entrant multiset == the competition's entrant set. The halving/pairing structure presumes the
**FR-CP-027 power-of-two entrant-count config gate** (validated fail-loud at genesis — a
non-power-of-two knockout is refused, never given implicit byes). A restored bracket is
authoritative — **no draw re-rolls on load** (FR-CP-025); the keyed mechanism makes a test-side
re-derivation cross-check possible (T-CP-DET-004).

## 3.4 Promotion/relegation (deep — FR-CP-015..018, at FR-SN-031's (a'))

```
ApplyPromotionRelegation(finalOrder /* per division, club ids best to worst */, membership):
    # The composition root reads each finalOrder from #30's table (FR-SN-007 total order) and passes
    # club ids only. #43 cannot reference #30's table types (§4.1, ERR-043-006).
    for d in 0 .. finalOrder.length - 2:
        down := last  RELEGATION_COUNT of finalOrder[d]
        up   := first PROMOTION_COUNT  of finalOrder[d+1]
        require RELEGATION_COUNT == PROMOTION_COUNT                            # squad-size-preserving swap
        membership.Swap(down, up)                          # membership ONLY — ClubIds stable (FR-CP-016)
    # applied to every division instance's entrant set — incl. instance 0's SeasonState.ClubIds via
    # #30's command API (the T-phase ERR-030-008 hook) — BEFORE roll step (c) regenerates (FR-CP-017).
```

T2 implements the two-division case. Pure and draw-free; a no-op with one division (FR-CP-018). **Worked example:** division 1 (12
clubs), division 2 (12 clubs), counts = 3: final div-1 positions 10/11/12 (say clubs 8, 2, 19)
swap with final div-2 positions 1/2/3 (say clubs 30, 27, 41). Next season div 1 = {…, 30, 27, 41},
div 2 = {…, 8, 2, 19}; every club keeps its `ClubId`, squad, finances, and knowledge overlay
untouched. Deterministic: same standings ⇒ same swap, always.

## 3.5 The merged fixture-day view (deep — FR-CP-019)

```
MergedNextFixtureDay(instances):                           # pure over the per-instance mappings
    candidates := union of each instance's next unresolved round-day
    # deterministic slotting (config-derived, KD-5): cup rounds are ASSIGNED days, at scheduling
    # time, only from days on which none of the competition's FULL ENTRANT SET has a league
    # fixture (round-level entrants are unknowable at scheduling time — the conservative full-set
    # rule is what a pure function of (league calendar, cup round count, [GT] spacing) can see);
    # no legal day under the spacing => FAIL LOUD at season-scheduling time (F2, config-coherence).
    return min(candidates)                                 # with each day's fixture list
```

Invariants: one fixture per club per day (the FR-SN-003 rule lifted to the collection); #30's
`SeasonCalendar` is never modified (the league instance's mapping is read as-is). The root queries
this view only when `instances.length > 1` — the minimal path never reaches it.

#region VersionHistory
| Version | Date | Author | Notes |
|---|---|---|---|
| 0.1 | 2026-07-24 | — | Initial §3 (registry/formats + instance seeds, keyed Fisher–Yates draw + worked example, bracket lifecycle + coherence gates, promotion/relegation + worked example, merged fixture-day view), promoted from design supplement v0.3. Status IN REVIEW. |
| 0.2 | 2026-07-24 | — | Cross-set AR pass 3: **M-1** — §3.3 gains the FR-CP-026 winner-determination rule (a level scoreline resolves via the keyed `ShootoutTiebreak` draw `mod 2`; no draw on a decisive result) — previously a drawn cup match had no specified winner. **M-2** — the coherence-gate paragraph names the FR-CP-027 power-of-two presumption. **L** — §3.5 disambiguates "entrants" to the **full entrant set** (round-level entrants are unknowable at scheduling time) and adds the slotting-infeasibility fail-loud (F2). |
| 0.3 | 2026-12-22 | — | Describe round-robin conversion and result updates at composition (ERR-043-002). |
| 0.4 | 2026-12-24 | — | Specify the instance seed formula (ERR-043-004) and pass ranked club ids to the promotion transform (ERR-043-006). |
#endregion
