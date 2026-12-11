# P-3 home-side scoring effect — preregistration

**Created:** December 11, 2026
**Status:** DRAFT v0.2 — awaiting owner approval. Nothing below has been run.
**Purpose:** Fix the design, seeds, primary outcome, practical threshold, analysis
and stopping rule for a confirmatory test of pilot finding P-3 before any new match is run. The
finding is a scoring advantage for the team in engine slot 0 ("home") after squad strength is
controlled. This runs in parallel with the
[collision → grounded review](collision-grounded-review-preregistration.md).

**Measured tree:** the `main` commit current when this document is approved. Record its full SHA in
§8 before the first run. Measurement is non-certifying (Linux .NET shim).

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
interval is the matching two-sided t interval: 99% at look 1, 96% at look 2.

**Look 1** (48 pairs, 99% CI):
- **Replicated:** the CI excludes 0 (|t| ≥ the 0.995 quantile of t₄₇, ≈ 2.685). Stop and go to §6.
  At this sample size that requires |mean D| ≥ about 0.94 at the planning SD, so the effect also
  clears the practical threshold.
- **Negligible (futility stop):** only if the whole CI lies within (−0.5, +0.5). At the planning
  SD the CI's half-width is about 0.94, so this stop cannot trigger in practice. It is kept so the
  rule is the same at both looks, not because it is expected to fire.
- **Otherwise:** run look 2.

**Look 2** (all 144 pairs, 96% CI; the 0.98 quantile of t₁₄₃ is ≈ 2.07):

| CI position | Verdict | Action |
|---|---|---|
| Excludes 0, and \|mean D\| ≥ 0.5 | Replicated | §6 localization |
| Excludes 0, and \|mean D\| < 0.5 | Real but below the practical threshold | Record; owner decides whether to localize |
| Includes 0 and lies within (−0.5, +0.5) | Negligible | Close P-3 |
| Includes 0 and reaches beyond ±0.5 | **Inconclusive**: a meaningful effect is still possible | Report estimate and CI; a larger run needs its own preregistration |

Either sign counts: a negative mean D is a side effect favouring slot 1 and is handled the same way.

**Operating characteristics** (simulated: normal D, planning SD 2.43, 4,000 runs each, including
the look-1 stop; ± about 1.5 percentage points):

| True effect | Pairs | Replicated (any look) | Real but small | Negligible | Inconclusive |
|---:|---:|---:|---:|---:|---:|
| 0 | 144 | 2.4% | 2.5% | 32% | 63% |
| 0.5 | 144 | 53% | 14% | 2% | 32% |
| 1.0 | 144 | 99% | 0.4% | 0% | 0.3% |
| 0.5 | 210 | 53% | 30% | 2% | 16% |
| 0 | 210 | 1.1% | 3.7% | 64% | 31% |

- **False positives:** about 4.9% at a true effect of 0 (any "replicated" or "real but small"
  verdict), consistent with α = 0.05.
- **What 144 pairs is for:** replicating the pilot's +1.96 signal; power is about 99% for an effect
  of 1.0 or more. Detecting a true 0.5 at all (any CI excluding 0) has about 67% power, in line with
  Codex's independent 66%.
- **Weakness:** with no real effect, 144 pairs reach "negligible" only about a third of the time. A
  null result will usually read as inconclusive.
- **Owner choice:** about 80% power at 0.5 needs about 200–210 pairs (simulated 80% at 200, 83% at
  210). That run also reaches "negligible" about 64% of the time under no effect. The seed generator
  extends deterministically, so the first 144 seeds do not change.

**This draft keeps 48 then 144 pairs** (Codex's recommendation for the initial replication goal). If
the owner picks 210, look 2 uses seeds 1–210, the hash in §3 is recomputed for 210 seeds, and the
critical value becomes the 0.98 quantile of t₂₀₉ (≈ 2.07).

**Integrity rules:**
- No seed is dropped.
- A match that fails to complete is re-run once. If it fails again, the pair is reported as
  missing and the analysis is repeated with it counted at D = 0 and at its worst case.
- The analysis script is committed before look 1 runs.

## 6. If replicated: localization (planned, not preregistered for inference)

1. **Kickoff or direction.** Read the per-half goals and the attacking direction to separate the
   two.
2. **Mirrored fixtures.** Use the existing home/away mirrored test pattern: build the same
   situation for slot 0 and mirrored for slot 1, and find the first decision or physics output that
   differs. Candidates come from the ERR-008-002 class (team-relative geometry in #8, #12–#15 and
   the engine adapters).
3. **Filing.** A reproduced asymmetry is a correctness defect (allowed under KD-W1). It is filed
   through `err-file-and-backprop` with a mirrored regression test.

## 7. Scope

Out of scope:
- goal-rate investigation (D-17);
- any `[GT]` change (KD-W1);
- the 12 archived pairs, except as background.

## 8. Recording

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
| 0.2 | 2026-12-11 | — | Second Codex review. Practical threshold ±0.5 in either direction; futility only when the look's CI lies within ±0.5 (unreachable at look 1, stated); four-way look-2 verdict including **inconclusive**; operating characteristics simulated for the full two-look rule at 144 and 210 pairs; 48→144 kept, 210 offered as an owner choice. |
| 0.1 | 2026-12-11 | — | Draft for owner approval, per the December 11 Codex review (fresh seed pairs, primary outcome, minimum effect, stopping rule). |
