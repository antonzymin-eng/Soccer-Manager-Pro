# P-3 home-side scoring effect — preregistration

**Created:** December 11, 2026
**Status:** APPROVED v0.4 (owner, December 12, 2026; reviewed at `d7a7221`). **Look 1 run December 12, 2026: Replicated; the run stopped at look 1** (D = +1.917, 99% CI [+0.936, +2.898]; [evidence](evidence/p3-side-effect-20261212/README.md)). §6.1 step 1 run December 12, 2026: decision to investigate step 2 next, kick-off not prioritized (s = +0.885, k = +0.281; paired s/2 − k 95% CI [−0.267, +0.590], so kick-off is not shown to be minor; [evidence](evidence/p3-localization-step1-20261212/README.md)). Step 2 reproduced the #8 shot-placement asymmetry, tracked as ERR-008-030. Section 6.2 records its descriptive follow-up.
**Purpose:** Fix the design, seeds, primary outcome, practical threshold, analysis
and stopping rule for a confirmatory test of pilot finding P-3 before any new match is run. The
finding is a scoring advantage for the team in engine slot 0 ("home") after squad strength is
controlled. This runs in parallel with the
[collision → grounded review](collision-grounded-review-preregistration.md).

**Measured tree:** `main` at `d59866c4b19b68ce24afb04cfeb02f0acda1db8a` (owner choice, December 12,
2026; see §8). Measurement is non-certifying (Linux .NET shim).

---

## 1. Background

The [shot → goalkeeper pilot](evidence/review-pilot-shot-gk-20261209/README.md) ran 12 seeds twice,
with the two generated squads swapped between slots. The pairs are retained in `baseline_24_v12.txt`.

Re-totalled from that file on December 11, 2026 (and independently by Codex on `7463566`):

| Outcome | Pairs | Mean side effect | SD | t | Pairs positive |
|---|---:|---:|---:|---:|---:|
| Goals per match | 12 | +1.96 | 2.43 | 2.80 | 8 |
| Shots per match | 12 | +4.58 | 4.53 | 3.51 | 10 |

These pairs **generated** the hypothesis, so they are excluded from the confirmatory sample (§3).
The p-values are uncorrected. The shots result is exploratory.

**What "home" means here.** Slot 0 kicks off the first half (`FIRST_HALF_KICKOFF_TEAM`). On a
reading of `CheckMatchFlowTransitions`, the engine does not appear to switch ends at half time, so
slot 0 also attacks the same direction all match. Step 0 confirms or corrects this.

A slot-0 effect could therefore come from direction-dependent geometry (the ERR-008-002 class),
from the kickoff, or from team-indexed state or RNG. This test only establishes whether the effect
is real. §6 covers localization.

## 2. Design

- **Paired squad swap.** For each seed, play the match twice with the same match seed: squads
  (A, B) in slots (0, 1), then (B, A). The squads are `BuildSquad(seed, 1)` and `BuildSquad(seed, 2)`
  as built by the pilot instrument.
- **Instrument.** `PilotShotGkTraceTests.PilotShotGkTrace_Report` (`TD_PILOT_TRACE=1`,
  `TD_PILOT_SWAP=0|1`, `TD_PILOT_SEEDS=…`), unchanged at the measured SHA. Its `SUMMARY` lines give
  per-slot goals and shots. Run it with a filter to that test only: the file's other test is the P-1
  reproduction and fails by design.
- **Defaults.** Shipped defaults throughout, including `MarkMovementEnabled = true`. No `[GT]` is changed.

## 3. Seeds

The seeds are fresh and generated deterministically. These historical seeds are excluded:
- the pilot's 12;
- the six #435 foul seeds;
- the six W13 seeds;
- the two pilot seeds `123456789ABCDEF0` and `C0FFEE0000000001`.

All excluded seeds are listed in the generator below.

```python
# SplitMix64 (Python mirror: no UL suffix; products masked to 64 bits)
M = 0xFFFFFFFFFFFFFFFF
def splitmix64(state):
    while True:
        state = (state + 0x9E3779B97F4A7C15) & M
        z = state
        z = ((z ^ (z >> 30)) * 0xBF58476D1CE4E5B9) & M
        z = ((z ^ (z >> 27)) * 0x94D049BB133111EB) & M
        yield z ^ (z >> 31)

EXCLUDED = {0x0F1E2D3C4B5A6978, 0x00000000D1A6D05E, 0x1, 0xABCDEF12, 0x99887766, 0x5A5A5A5A,
            0x0123456789ABCDEF, 0x1111111111111111, 0x2222222222222222, 0x3333333333333333,
            0xDEADBEEFCAFEBABE, 0x0F0F0F0F0F0F0F0F, 0x123456789ABCDEF0, 0x5EED000000000003,
            0xA5A5A5A5A5A5A5A5, 0xC0FFEE0000000001}
seeds = []
for v in splitmix64(0x5033202612110001):
    if v and v not in EXCLUDED and v not in seeds:
        seeds.append(v)
    if len(seeds) == 144:
        break
text = "".join(f"{v:016X}\n" for v in seeds)
# sha256(text) must equal 5eabe7944dfc539f4e43a54a988972c4fd238e11e8b28681ac7c0329475c7dd0
```

- **Look 1** uses seeds 1–48 (96 matches).
- **Look 2** adds seeds 49–144 (192 more matches).
- The first and last Look 1 seeds are `2F7FE1DAE798E276` and `42ED650DCFA28C14`.
- The run must regenerate the list and check its SHA-256 before the first match.

## 4. Outcomes

- **Primary:** the per-pair side effect in **scoreboard goals**:
  `D = ((G0 − G1) | swap=0 + (G0 − G1) | swap=1) ÷ 2`, where `Gk` is slot k's goals. Averaging
  over both orientations removes squad strength. D is in goals per match, so its range is the
  observed scoreline range.
  - *Worked example (pilot seed `0F1E2D3C4B5A6978`):* 10–2 unswapped and 3–6 swapped give
    D = ((10 − 2) + (3 − 6)) ÷ 2 = +2.5.
- **Secondary (exploratory, no decision attached):** the same contrast for shots, and the per-half
  goal split if the instrument reports it.

**Practical threshold: 0.5 goals per match in either direction** (|D| ≥ 0.5).
- *Basis:* about 5% of the current ~10 goals per match.
- *Reasoning:* the engine models no crowd or travel, so any slot-0 advantage is an artifact. The
  threshold is set where an artifact starts to bias paired comparisons and team-relative evidence
  enough to matter.
- *Status:* an analysis threshold, not a `[GT]`.

## 5. Analysis and stopping rule

The test is a two-sided one-sample t-test of mean D against 0 over pairs, with a sign test reported
alongside. The overall α is 0.05, split across two looks (0.01, then 0.04). At each look, the
interval is the matching two-sided t interval:
- **look 1:** 99%, critical value = the 0.995 quantile of t₄₇ ≈ 2.685;
- **look 2:** 96%, critical value = the 0.98 quantile of t₁₄₃ ≈ 2.07.

**Verdicts.** The same rule applies at both looks. The first row that matches wins:

| # | Condition on that look's CI and mean D | Verdict |
|---|---|---|
| 1 | CI excludes 0, mean D ≥ +0.5 | **Replicated** (the pilot's direction: slot 0 favoured) |
| 2 | CI excludes 0, mean D ≤ −0.5 | **Reversed** (slot 1 favoured; the pilot's sign does not hold) |
| 3 | CI excludes 0, \|mean D\| < 0.5 | **Real but below the practical threshold** |
| 4 | CI lies entirely within (−0.5, +0.5) | **Negligible** |
| 5 | Anything else | **Inconclusive**: a meaningful effect is still possible |

**Stopping.**
- **Look 1 (48 pairs)** stops only on Replicated, Reversed or Negligible. Any other result goes on
  to look 2. A look-1 "real but below threshold" is not a stop: the estimate is refined at look 2.
  Row 3 can occur at look 1 when the observed variance is low.
- At the planning SD, look 1's CI half-width is about 0.94, so a look-1 Negligible stop is not
  expected. The rule is kept so both looks use the same verdicts.
- **Look 2 (all 144 pairs)** is final.

**Actions.**

| Verdict | Action |
|---|---|
| Replicated, Reversed | §6 localization. A Reversed result is also recorded as a failure of the pilot's direction. |
| Real but below threshold | Record; owner decides whether to localize. |
| Negligible | Close P-3. |
| Inconclusive | Report estimate and CI; a larger run needs its own preregistration. |

**Operating characteristics.** Simulated with normal D, planning SD 2.43 and 100,000 runs per
row, including the look-1 stop:

| True effect | Pairs | Replicated | Reversed | Real but small | Negligible | Inconclusive |
|---:|---:|---:|---:|---:|---:|---:|
| 0 | 144 | 1.1% | 1.1% | 2.4% | 30.9% | 64.5% |
| +0.5 | 144 | 51.8% | 0.0% | 14.4% | 1.8% | 32.0% |
| +1.0 | 144 | 99.4% | 0.0% | 0.4% | 0.0% | 0.2% |
| 0 | 210 | 0.6% | 0.7% | 3.6% | 63.5% | 31.7% |
| +0.5 | 210 | 52.1% | 0.0% | 30.3% | 1.9% | 15.7% |
| 0 | 270 | 0.5% | 0.6% | 3.7% | 80.5% | 14.7% |
| +0.5 | 270 | 52.8% | 0.0% | 38.0% | 1.9% | 7.3% |

Codex independently simulated this design with 500,000 runs per scenario and got the same figures
within simulation error: 66%, 82%, 52% and 31% at 144 and 210 pairs.

- **False positives:** at a true effect of 0 with 144 pairs, a verdict of 1, 2 or 3 occurs about
  4.6% of the time. That is within the planned α of 0.05.
- **What 144 pairs is for:** replicating the pilot's +1.96 signal. An effect of 1.0 gets Replicated
  99% of the time.
- **Detection versus "Replicated."** At a true +0.5, the CI excludes 0 about 66% of the time at 144
  pairs (82% at 210). Replicated stays near 52% at every size, because it also needs the point
  estimate to reach 0.5. When the effect is exactly at the threshold, that is close to a coin flip
  at any sample size.
- **Weakness:** with no real effect, 144 pairs give Negligible only about 31% of the time. A null
  result will usually read as Inconclusive. About 80% Negligible under no effect needs about 270
  pairs.

**Sample size: 48 then 144 pairs**, for the replication goal. The owner confirmed this on
December 12, 2026. A later run that aims to rule out an effect of 0.5 is a separate preregistration
with fresh seeds (see the integrity rules).

**Integrity rules.**
- No seed is dropped, and the analysis script is committed before look 1 runs.
- **A match that fails to complete** is re-run once. If it fails again, the failure is
  **diagnosed** before anything is filed, because infrastructure failures can also recur. Only a
  failure traced to the engine is filed as an engine defect. Either way, the pair is **permanently
  incomplete** for this run.
- **Look 1 with any permanently incomplete pair:** no stop. Look 2 runs.
- **Look 2 with any permanently incomplete pair:** the final verdict is **Inconclusive**.
  Imputation cannot bound the verdict, because each substituted value changes both the mean and the
  CI width. A value inside the observed range can therefore produce a verdict that the minimum and
  maximum substitutions both miss. The verdict is computed for three variants and reported **only
  as sensitivity analyses**:
  1. the incomplete pairs excluded;
  2. each incomplete pair set to the minimum observed D;
  3. each incomplete pair set to the maximum observed D.
- **More than two permanently incomplete pairs at a look:** P-3 pauses until the cause is diagnosed.
  No verdict is issued from that run.
- **Later studies:** this run registers no extension rule. A later equivalence study (about 270
  pairs to rule out an effect of 0.5) must use **fresh** seeds: seeds 145 and beyond from the same
  generator, or a new root. It must not pool this run's pairs.

## 6. If Replicated or Reversed: localization (planned, not preregistered for inference)

1. **Kickoff or direction.** Fixed in §6.1 below before step 1 runs. A per-half split alone is only
   descriptive, because the kick-off assignment changes together with match state at half time.
2. **Mirrored fixtures.** Use the existing home/away mirrored test pattern: build the same
   situation for slot 0 and mirrored for slot 1, and find the first decision or physics output that
   differs. Candidates come from the ERR-008-002 class (team-relative geometry in #8, #12–#15 and
   the engine adapters).
3. **Filing.** A reproduced asymmetry is a correctness defect (allowed under KD-W1). It is filed
   through `err-file-and-backprop` with a mirrored regression test.

### 6.1 Step 1 design: kick-off assignment, controlled first half (fixed December 12, 2026, before any run)

This step is localization: the CIs below are descriptive, with no α spending and no verdict that
reopens P-3. P-3 stays closed at look 1 (Replicated).

**What the stock engine does.** At boot, slot 0 is designated the first-half kick-off taker
(`MatchEngine.cs`: `_possessingAgentId = SelectRestartTaker(centre, FIRST_HALF_KICKOFF_TEAM)`, the
only production use of that constant). At half time `CheckMatchFlowTransitions` awards the kick-off
to slot 1 (`SECOND_HALF_KICKOFF_TEAM`). Attack directions never change: slot 0 defends x = 0 and
attacks +x (`OwnGoalX`, `AttackDirectionX`).

**Arms.** Each arm plays the same 48 look-1 seeds, in both squad orientations, with the pilot's
`BuildSquad` squads:
- **K0 (stock):** slot 0 kicks off the first half.
- **K1:** slot 1 kicks off the first half. The only intervention is that the boot designation is
  replaced, before the first tick, by `SelectRestartTaker(centre, 1)`. The test sets the private
  field by reflection, so the ball stays a placed `Stationary` ball with a designated taker,
  exactly as the boot leaves it.

The procedure is identical for K0: the boot designation is overwritten with
`SelectRestartTaker(centre, 0)`, the value it already holds. Everything else is held fixed: seeds,
squads, directions and the second-half kick-off (always slot 1).

**Captured per match:** the exact half-time score, read after the last first-half tick
(`HALF_TIME_BOUNDARY_TICK − 1`, before the transition), and the full-time score.

**Validation gate.** K0's full-time scores must equal look 1's SUMMARY scores for all 96 matches.
Any mismatch means the procedure or the tree differs from look 1, and step 1 is void until that is
explained.

**Quantities.** All are per seed, averaged over both orientations, in first-half goals per match,
slot 0 minus slot 1:
- `H_K0` and `H_K1`.
- Slot/direction component `s = (H_K0 + H_K1) / 2`. The kick-off advantage is held to the same
  team in neither arm and cancels.
- Kick-off component `k = (H_K0 − H_K1) / 2`: the first-half advantage of kicking off, for
  whichever slot does it.
- Each is reported with mean, SD and a 95% t interval over the 48 seeds.
- **Worked example:** `H_K0 = +1.0` and `H_K1 = +0.6` give `s = +0.8` and `k = +0.2`.

**Reading (fixed now):**
- **Investigate step 2 next; kick-off not prioritized:** `s`'s interval excludes 0, and
  `|k| < |s| / 2` at the point estimate. Step 2 (mirrored fixtures) then decides between
  direction-dependent and slot-indexed behaviour. This is a decision about what to investigate next,
  read from point estimates. It does not establish that kick-off is minor; the paired interval of
  `|s|/2 − |k|` is reported alongside, aligned to the signs of the point estimates, so a reversed `k`
  counts against the margin.
- **Examine the kick-off sequence first:** `k`'s interval excludes 0 and `|k| ≥ |s| / 2`. The
  kick-off sequence (restart handling, first possession) is examined first, before step 2.
- **Otherwise:** report both components; step 2 runs anyway.

**Descriptive only:** second-half goals for K0 and K1.

**Run discipline:** as for look 1.
- **Measured tree:** a clean worktree at `d59866c4`, with the step-1 instrument file added; no
  other change. Its file hash goes into the evidence.
- **Build:** a fresh Release build.
- **Batches:** bounded batches, with one retry for a failed batch.
- **Analysis input:** only the new logs.

### 6.2 Shot-placement intervention (fixed December 16, 2026, before the post-fix run)

The exploratory audit exposed seeds 49–56 from the original planned second look. The original
study stopped at look 1. These eight seeds are now ineligible for an independent confirmatory
sample. They can serve as matched controls for the one-change ERR-008-030 intervention.

Replay both squad orientations for those eight seeds, with the same defaults and the unchanged
`PilotShotGkTrace_Report` instrument. Compare each seed's slot-0-minus-slot-1 difference, averaged
over the two squad orientations, with its published audit pair from `8ceb65a`. Report the before
and after goals and shots, the paired mean goal change, and its descriptive 95% t interval. The
comparison estimates the change in this corpus and leaves the original P-3 verdict closed.
[Audit controls](evidence/collision-grounded-review-20261216/p3-pairs.tsv)

**Completed December 16, 2026.** The matched change was −2.44 goals per match (descriptive 95% CI
−5.88 to +1.01). The fixed tree’s residual slot-0 margin remains an open question for a fresh-seed study.
[Follow-up evidence](evidence/collision-grounded-review-20261216/p3-shot-placement-follow-up.md)

## 7. Scope

Out of scope:
- goal-rate investigation (D-17);
- any `[GT]` change (KD-W1);
- the 12 archived pairs, except as background.

## 8. Recording

**Run inputs, fixed before look 1 (December 12, 2026):**
- **Measured SHA:** `main` at `d59866c4b19b68ce24afb04cfeb02f0acda1db8a`, chosen by the owner as
  "current main". It is PR #582's merge, documents only; `src/` and `PilotShotGkTraceTests.cs` are
  byte-identical to `7463566`. The run checks out exactly this commit, for example in a worktree.
  It does not use any branch that carries the collision trace seam.
- **Analysis script:** `tools/p3_side_effect_analysis.py` v1.0, with locks in
  `tools/tests/test_p3_side_effect_analysis.py`. The script carries the measured SHA, regenerates
  and hash-checks the seeds, and applies §4–§5 and the integrity rules without discretion. It
  refuses unplanned seeds, conflicting duplicate results, and any planned pair that is neither
  complete nor declared permanently incomplete.
- **Script identity:** the measured SHA predates the script, so the script is run from a separate
  checkout of commit `1e69b43` or later. Its file must hash to SHA-256 `320aeb2982a8c170a606d5f0322d86cfeeecf07ec39d24979e2a00a7b053d561`; any later change to
  the script needs a version-history row here before it is used.
- **Commands:**
  1. From the script checkout: `python3 tools/p3_side_effect_analysis.py seeds --look 1` prints the
     `TD_PILOT_SEEDS` value. Use `--look 2` for all 144 seeds.
  2. From the measured checkout (`d59866c`, Release build): run `PilotShotGkTrace_Report` twice,
     with `TD_PILOT_TRACE=1` and `TD_PILOT_SWAP=0`, then `TD_PILOT_SWAP=1`, using a console logger
     at detailed verbosity, so the `SUMMARY` lines reach the output.
  3. From the script checkout: `python3 tools/p3_side_effect_analysis.py analyze --look 1 <outputs…>`,
     adding `--incomplete <seeds>` only after the re-run and diagnosis in §5.
- **Disclosure:** on December 12, 2026, a format smoke test parsed real instrument output for seed
  `2F7FE1DAE798E276` (look-1 seed 1, both orientations). It ran on the review branch, not on the
  measured SHA. The result was seen and is not used. The real run plays every seed fresh on the
  measured SHA, and the rules above were fixed before the smoke test.

Results go to `docs/tracking/evidence/p3-side-effect-<date>/`. The record holds:
- the measured SHA;
- the toolchain;
- the seed-list hash check;
- raw `SUMMARY` output with SHA256SUMS;
- the analysis script and output;
- the look reached;
- the verdict.

## Version history

| Version | Date | Author | Notes |
|---|---|---|---|
| 0.5e | 2026-12-16 | — | §6.2 records the completed matched repeat (`9ff75ca`) and its interpretation. The original study design and look-1 verdict are unchanged. |
| 0.5d | 2026-12-16 | — | §6.2 records 49–56 as exposed and fixes the matched ERR-008-030 intervention. The look-1 verdict is unchanged. |
| 0.5c | 2026-12-14 | — | Codex re-review: the reported paired margin is `|s|/2 − |k|`, sign-aligned to the point estimates. The rule is unchanged, and the archived figures are unchanged because both estimates are positive. |
| 0.5b | 2026-12-14 | — | Codex review of `99cf23c`: §6.1's reading labels are reworded as decisions about what to investigate next, and the paired `s/2 − k` interval is reported. The rule's conditions are unchanged. |
| 0.5a | 2026-12-12 | — | Status only: §6.1 step 1 run and recorded. No rule changed. |
| 0.5 | 2026-12-12 | — | §6.1 fixes the step-1 localization design before any run: the K0/K1 first-half kick-off arms, the boot-designation-only intervention, the exact half-time capture, the K0 = look-1 validation gate, the `s`/`k` decomposition with a worked example, and the reading rules. P-3's verdict is unchanged and closed. |
| 0.4d | 2026-12-12 | — | Status only: look 1 run and recorded (Replicated; stop). No rule changed. |
| 0.4c | 2026-12-12 | — | §8 separates the measured checkout (instrument) from the script checkout, and pins the script by SHA-256. No rule changed. |
| 0.4b | 2026-12-12 | — | Run inputs recorded (§8): measured SHA `d59866c` (owner: current main), analysis script and its locks, commands, and a smoke-test disclosure. No rule changed. |
| 0.4a | 2026-12-12 | — | Status only: approved by the owner at 144 pairs after the fifth Codex review. No rule changed. |
| 0.4 | 2026-12-12 | — | Fourth Codex review; owner confirmed 144 pairs. A permanently incomplete final sample is Inconclusive, and imputations are sensitivity analyses only. A second failed run is diagnosed before any defect is filed. Look 1 never stops with an incomplete pair. A later equivalence study must use fresh seeds; no extension rule is registered. |
| 0.3 | 2026-12-12 | — | Third Codex review. One five-row verdict rule at both looks (Replicated only in the pilot's direction; Reversed; Real but below threshold; Negligible; Inconclusive). Look 1 stops only on Replicated, Reversed or Negligible. Incomplete pairs defined (re-run once, file, three-way bounding by observed min and max D, pause above two). Operating characteristics re-simulated at 144, 210 and 270 pairs; 144 kept for replication. |
| 0.2 | 2026-12-11 | — | Second Codex review. Practical threshold ±0.5 in either direction; futility only when the look's CI lies within ±0.5 (unreachable at look 1, stated); four-way look-2 verdict including **inconclusive**; operating characteristics simulated for the full two-look rule at 144 and 210 pairs; 48→144 kept, 210 offered as an owner choice. |
| 0.1 | 2026-12-11 | — | Draft for owner approval, per the December 11 Codex review (fresh seed pairs, primary outcome, minimum effect, stopping rule). |
