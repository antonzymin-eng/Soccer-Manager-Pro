# Morale reasons — design proposal for Human Systems #33

> **Created:** December 23, 2026 · **Version:** 0.4 · **Status:** APPROVED by the project owner on December 23, 2026
> (§8). The changes are written into the owning specs, and **where this document and a spec differ, the spec
> wins**. The code landed at #33 T0b; saving (T1) and season wiring
> (T2) are still due.
> **Purpose:** Replace #33's morale formula with one that remembers why a player is happy or unhappy, so
> morale can depend on more than the last result. Answers `ERR-033-006`.
> **Base:** #33 T0 on `codex/human-systems-t0` at `4dd86c2` (PR #601), main `f87c1915`.
> **Owning spec:** Personalities, Morale & Squad Dynamics #33. §7 lists every approved spec this changed.

## 1. The problem

**Morale has no memory.** #33 §3.1 moves morale at most 20‰ a day toward a target built from that day's
inputs alone. A result moves morale 20‰, and the next quiet day moves it back. Over 20 simulated seasons
(§6), morale was exactly 500‰ before every match at every club.

**Three more problems would appear as soon as #33 T2 connects the formula:**

1. **Non-starters are always penalised.** The benching penalty applies to anyone with zero minutes on a match
   day. No screen or command lets a manager choose a line-up, so `LineupSelector` picks the best available
   eleven. The 12 non-starters in a 23-player squad are each fit but unused for about 31 of 38 rounds.
2. **Injured and suspended players count as benched.** `HumanSystemsDayInput` has no availability flag.
3. **The cause is lost.** The root adds press and man-management effects into one `ExternalDeltaPermille`
   (`ERR-033-003`, `ERR-030-024`), so no screen could tell the player why someone is unhappy.

## 2. The proposal

Each player keeps **one strength per cause**, in signed per-mille. Examples are recent results, settling in and
long injury. Morale moves toward the player's baseline plus the total of those strengths.

| | Event cause | Standing cause |
|---|---|---|
| Meaning | Something happened | Something is still true |
| Update | Each event adds to the strength, then it is capped | The strength is replaced every day |
| Ending | Fades a little each day | Becomes 0 when the condition ends |
| Example | A defeat | A long injury |

**Why one strength per cause rather than a list of events.** Storage is fixed, a run of results builds up
naturally, and no rule is needed for dropping old events. The cost is detail: the game can say "recent results",
but not "the 4–0 defeat at Atlas".

### 2.1 Daily step

All values are integers in per-mille (‰). Division truncates toward zero. The step draws no random numbers.

```
AdvanceHumanSystemsDay(player, standing[], worldDay):
    F6 guard as today (same day = no-op, skipped day = throw)
    for each event cause c:     strength[c] := clamp(strength[c] × FADE[c] / 1000, −CAP[c], +CAP[c])
    for each standing cause c:  strength[c] := clamp(standing[c], −CAP[c], +CAP[c])
    total  := Σ strength[c] × sensitivity(c, traits) / 1000        # each term truncated separately
    target := clamp(EquilibriumPermille + total, 0, 1000)
    morale := morale moved toward target by at most MORALE_DRIFT_STEP_PERMILLE

RecordReason(player, eventCause, delta):                           # delta in [−1000, +1000]
    strength[c] := clamp(strength[c] + delta, −CAP[c], +CAP[c])
```

- `EquilibriumPermille` stays as the player's baseline (500‰). `MORALE_DRIFT_STEP_PERMILLE` stays at 20.
- **Timing.** Match day runs the daily step first and then the round. A result is recorded straight after the
  round and first affects morale the next day. Because the strength is saved with #33, no "yesterday's result"
  has to be carried across a save.
- **Fading reaches exactly 0.** Truncation removes at least 1‰ a day, so no small remainder lasts forever.

### 2.2 Personality

Each cause is scaled by at most one trait: `sensitivity = 1000 ± 30 × (trait − 10)`. A neutral trait of 10
gives exactly 1000‰. The range over traits 1–20 is 1270–700‰ where a high trait means a smaller effect, and
730–1300‰ where it means a larger one.

| Cause | Trait | Effect of a high trait |
|---|---|---|
| Recent results | Temperament | Smaller swings |
| Playing time (later) | Ambition | Larger |
| Contract (later) | Loyalty | Smaller |
| Manager talk (later) | Professionalism | Smaller |
| Settling in, long injury | None | — |

Determination could make negative reasons fade faster. That is left out of the first build. Every player's
traits are 10 until #33 T3 generates variety, so none of this shows in play before then.

### 2.3 Worked example

A favourite with neutral traits loses (−60‰), then wins an even match seven days later (+40‰).

| Day after the defeat | Strength | Target | Morale |
|---|---:|---:|---:|
| 1 | −57 | 443 | 480 |
| 2 | −54 | 446 | 460 |
| 3 | −51 | 449 | 449 |
| 7 (then wins) | −39 | 461 | 461 |
| 8 | 0 | 500 | 481 |
| 9 | 0 | 500 | 500 |

At Temperament 20 the low point is 463‰ instead of 449‰. Day 1 is 480‰ for both, because the 20‰ step still
limits the first day.

## 3. Which influences, and when

### 3.1 First build — the data exists today

| Cause | Kind | Rule | Fade per day | Cap |
|---|---|---|---:|---:|
| **Recent results** | Event | Result compared with expectation, table below | 950‰ | ±150 |
| **Settling in** | Event | −60 when a player joins by transfer; gone after 60 days | 985‰ | ±100 |
| **Long injury** | Standing | −60 while at least 28 days of recovery remain (`InjuryState.RecoveryRemaining`). Today only the 60-day injury type qualifies. | — | ±100 |

| Result | Favourite | Even | Underdog |
|---|---:|---:|---:|
| Win | +20 | +40 | +60 |
| Draw | −20 | 0 | +20 |
| Loss | −60 | −40 | −20 |

The season root works out the expectation by comparing the two available elevens (`SquadRating.StartingElevenMean`),
plus home advantage. A gap of 1.5 rating points or more makes a favourite and an underdog. #33 receives only the
category, so it stays integer-only and gains no dependency. Every player at the club gets the result effect,
whether or not he played.

### 3.2 Already specified — each joins as its own cause

| Cause | Source | Arrives with |
|---|---|---|
| Press conference | #35 Media | #35 T2 |
| Manager talk | #46 News/Inbox | #46 T3 |
| Board mood | #45 Board | #45 T3 |

### 3.3 Blocked — each needs something built first

| Cause | What is missing |
|---|---|
| **Playing time compared with squad role** | A manager line-up choice and a squad-role field. Before that, every non-starter at every club would be unhappy, and the manager could do nothing about it. |
| **Contract running down** | A renewal flow (#31 §7 defers it). Every starting contract lasts 3 seasons, so a whole squad would turn unhappy at once with no remedy. Only the managed club has contracts. |
| **Blocked move** | Bids from AI clubs and transfer requests. Today only the manager's club submits bids. |
| **Individual performance** | Player ratings. #37 statistics are team totals, the engine's goal credit is approximate, and quick-simulated matches have no scorers. |
| **Pay compared with teammates** | Varied wages. Every starting wage is the same. |

### 3.4 Later — new systems

- Morale spreading through cliques, isolated signings, leaders and troublemakers (Master Vol 2 §1.3, §2)
- Fans, media speculation, protests and personal life (Master Vol 2 §1.1, §5, §7)
- Schooling for youth players (Master Vol 3 §5.1)
- Broken promises, captaincy and being played out of position (not in the master volumes)
- Separate confidence and self-belief values (#33 T3), which could each read a different subset of causes

A cause gets its number only when its source is built. This proposal reserves no empty slots or interfaces.

## 4. Data and save

- `MoraleCause` is an append-only byte enum: 1 recent results, 2 settling in, 3 long injury. A removed value is
  never reused.
- The #33 save block stores, per player, a count followed by `(cause u8, strength i32)` for each non-zero
  strength in ascending order. An unknown cause, a repeated cause, a zero strength or one outside ±1000 is rejected on load.
  A retuned `CAP` clamps on the next step and never rejects a save.
- With 460 players and six causes the block grows by at most about 14 KB.
- #33 T1 has not landed, so `HUMAN_SYSTEMS_SAVE_FORMAT_VERSION` stays 1. **Landing T1 before this decision
  would cost a version bump.**
- **When a player changes club:** every cause except long injury is cleared, and settling in is
  added. Retirement removes the whole record (FR-HS-027).
- A read-only accessor returns a player's causes with their scaled strengths, for the squad screen.

## 5. Alternatives considered

| Option | Why not |
|---|---|
| Slowly recovering baseline (`ERR-033-006` option a) | Gives results a memory, but still cannot say why a player is unhappy, and one recovery rate must suit every cause. |
| Larger daily step (option b) | Shows Temperament, but morale still resets after one quiet day. |
| Wait for the balance pass (option c) | The missing memory is in the formula's shape. No choice of values restores it. |
| A list of individual events | Better explanations, but storage grows and needs a rule for dropping events. It can be added later for display without changing the formula. |

## 6. Evidence

Generated leagues with seeds 1–20, 20 clubs, 38 rounds seven days apart, all matches quick-simulated by the
repository's own `SeasonLoop`, with injuries on. The morale rules were then applied to those results in a
separate script with neutral traits. Expectation used each club's full-strength eleven, not the available one.
The scripts are not committed, so the implementation must reproduce these figures as tests.

Morale before a match, excluding each club's first five rounds:

| Rule | 5th–95th percentile | Lowest–highest | Strong clubs, mean | Weak clubs, mean |
|---|---:|---:|---:|---:|
| Current #33 | 500–500 | 500–500 | 500 | 500 |
| Reasons, results not compared with expectation | 432–568 | 419–581 | 541 | 460 |
| **Reasons, results compared with expectation** | 457–543 | 423–590 | 513 | 487 |

- "Strong" and "weak" are clubs whose average rating gap over the season is at least 2 points either way.
- Expectation cuts the permanent gap between strong and weak clubs from 81‰ to 26‰.
- The largest results strength was 133‰, so the ±150‰ cap was never reached.
- The favourite, even and underdog categories covered 31%, 38% and 31% of club matches.
- Keeping the benching penalty in this model would hold every non-starter about 36‰ below neutral all season.
- Each club had about 3.7 injuries of the longest type (60 days) per season.

**Limits.** This tests the arithmetic, not whether it feels right to play. No match-engine result was used, the
settling-in and long-injury values have no evidence behind them, and nothing consumes morale yet (KD-W1). All
values are `[GT]` proposals.

## 7. What approval changed

Filed as `ERR-033-006`, `ERR-033-007`, `ERR-030-061`, `ERR-031-018`, `ERR-035-001`, `ERR-045-003` and `ERR-046-001`.
#33 keeps the type name `HumanSystemsDayInput`, now holding only the day's standing values.

| Spec | Change |
|---|---|
| **#33** | FR-HS-002, FR-HS-010, FR-HS-024, §2.2, §3.1, §4.4, §4.5, Appendix A and the §5 morale tests. Result, minutes, board and external inputs are replaced by causes. `ERR-033-006` closed at T0b. |
| **#30** | Slot 3 inputs; recording results after each round; the expectation category and its constants; `ERR-030-024`'s sum becomes one entry per cause. |
| **#35, #46** | Each supplies its own cause. Their ±1000 limits then act on a capped strength that lasts for weeks, not a one-day nudge, so their authored values need rechecking. |
| **#45** | The board value becomes a standing cause at its T3. |
| **#31** | FR-TX-023 says a player's morale follows him unchanged. It needs an exception for the change-of-club rule, which the season root applies. |

**This reverses `ERR-033-003` in part.** That erratum made the external input anonymous so that a new producer
would not add a field. Causes keep that benefit, because a new source adds one enum value and no field. They give
up #33 not knowing the source, which is the purpose of the change.

**Constants** (all `[GT]`): one fade and one cap per cause, the nine-value results table, the settling-in and
long-injury strengths, the 28-day limit, the sensitivity step (30) and, in #30, the 1.5 rating gap and a home
advantage. That home advantage needs its own constant. `QuickSimHomeAdvantageRating` belongs to the quick-sim
model and may be retuned for other reasons. The three `MORALE_TARGET_*` and `MORALE_TEMPERAMENT_*` constants go.

**Tests the implementation needs:** the §2.3 example day by day; fading to exactly 0 from both signs; each cap;
expectation mirrored between home and away; an injured player unaffected by selection; one record per fixture
across a save and reload; the change-of-club rule; save rejection cases; and the §6 comparison.

**Risk: feedback.** Once the match engine reads morale, results affect morale and morale affects results.
Expectation uses squad ratings rather than morale, and strengths are capped, but the loop must be measured
before that connection is made.

## 8. Decisions for the owner — all approved as recommended, December 23, 2026

| # | Decision | Recommendation |
|---|---|---|
| 1 | Replace the #33 formula with reasons? | **Yes**, before #33 T1 fixes the save format. |
| 2 | First build: recent results, settling in and long injury? | **Yes.** They are the influences that need no other feature. |
| 3 | Compare results with expectation? | **Yes.** Otherwise weak clubs are unhappy all season for doing as well as expected. |
| 4 | Which blocked influence comes next? | **Playing time**, after a manager line-up choice. It is the one managers affect most directly. |

Order of work: the spec changes (landed), the code at #33 T0b (landed), then T1.

## Version history

| Version | Date | Change |
|---|---|---|
| 0.1 | December 23, 2026 | Initial draft for owner review. |
| 0.2 | December 23, 2026 | Owner approved decisions 1–4. Status, §7 and §8 updated; the specs now carry the design. |
| 0.3 | December 23, 2026 | Records that T0b landed. |
| 0.4 | December 24, 2026 | §7 cites ERR-030-061, renumbered because PR #600 uses the first id. |
