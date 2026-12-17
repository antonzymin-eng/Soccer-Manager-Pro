# Match-engine audit findings

**Created:** December 16, 2026

**Purpose:** Record the collision-to-recovery audit, foul census, P-3 squad swaps and mirrored
localization, final-third pass audit, and arrival-braking check.

The measured tree was `8ceb65ac6bc4c7fea5b8ce4ecdd2be3999d2779c`. All fresh runs used Release
builds under the non-certifying Linux .NET shim, SDK 8.0.428. The [collision review
preregistration](../../collision-grounded-review-preregistration.md) supplied the phase ordering,
seeds, and collision-time ball categories. The supplementary probe retained the strongest response
per delivered flag and recorded foul status on the fall tick. Its outputs support the entry-level
results below. The preregistration also calls for episode-level extracts and all-pair continuity
bounds, which this audit did not produce.

<a id="collision-grounded-recovery"></a>

## Collision #3 → Agent Movement #2

Resolve(N) writes the knockdown bit and the strongest normalized fall force. Physics(N+1)
consumes both. Movement enters `GROUNDED` with reason `COLLISION`, caches the entry force, and
resets the oscillation guard. Recovery uses the cached force and Strength + Balance, returns to
`IDLE`, and clears the reason and cached force. In the mirrored head-on cases, Resolve tick 2
produced the flag, tick 3 entered `GROUNDED`, and tick 125 recovered. The required dwell was 2.0 s.
The existing tests covered the two expected non-deliveries, a post-collision keeper-handling whistle
and full time. [Engine handoff](../../../../src/match-engine/MatchEngine.cs#L5794) ·
[Movement recovery](../../../../src/agent-movement/AgentStateMachine.cs#L284) ·
[Focused probe output](focused-probes.txt)

All **28,702** delivered flags became a new collision `GROUNDED` entry. Every recovery observed
before full time passed. Five agents were still down at full time. Across the six paired C0
matches with both teams F442, marking raised entries from **1,884.17 to 2,899.50 per match**
(+53.9%). Six marking-off controls reproduced the November entry counts, and all eight current
stock control runs matched the trace counts and final digests. Current seed `1111111111111111`
with marking on had 2,873 entries versus 2,903 in November, and the unchanged stock fixture
reproduced 2,873 on the measured tree. [Per-match trace](collision-matches.csv) ·
[Stock controls](marking-controls.csv) ·
[November measurements](../w13-flip-remeasurement-20261124/README.md)

| Collision-time ball context | Marking off | Marking on | Change across six pairs |
| --- | ---: | ---: | ---: |
| Dead ball | 99 | 82 | −17 |
| Carrier involved | 116 | 128 | +12 |
| Third-party holder | 835 | 1,563 | +728 |
| Pass in flight | 9,333 | 14,515 | +5,182 |
| Loose ball | 922 | 1,109 | +187 |

Pass flight accounts for **85.1%** of the additional entries. The historical end-of-entry-tick
no-holder counter accounts for **87.3%**, and includes passes in flight. At collision time,
88.1% of marking-off and 88.6% of marking-on entries met the audit's non-contest definition. The rule counts participant possession or pass receipt, an agent-ball
collision within six ticks, or a ball within the pickup radius of either participant. The #14 settled-marker and goalward tracking checks passed in both directions.
[Recorded entries](collision-entries.csv.xz) ·
[#14 mark targets](../../../specs/defensive-ai/section-3.md#3131-per-agent-mark-target-composition-w131-err-014-010-fr-da-038)

### Reproduced contract discrepancies

| Finding | Evidence |
| --- | --- |
| #3 and #2 specify different recovery durations. | #3 §3.3's Strength-as-Agility rule gives 0.90 s at Strength 10. The shipped #2 §3.1.5 recovery required 2.0 s at Strength 10, Balance 10, and normalized force 1.0, on both sides. |
| #3 produces a stumble signal that the engine discards. | A 1,791 N same-team contact produced a deterministic stumble signal in both mirrored cases. Both recipients remained `SPRINTING` on the next tick. `_stumbleScratch` is an output sink and movement consumes the knockdown bit and force. |
| FR-05's carrier fall-resistance penalty is absent. | A mirrored 1,366 N test produced a fall probability of 0.732889 both with and without controlled possession. The response uses the unadjusted Strength and has no possession input. |

The recovery timing and stumble probes drove the normal engine tick. The carrier probe compared
the recorded fall probability in the stochastic range on both sides. The report records the
reproductions for review before the contracts and implementation are reconciled.
[#3 FR-05](../../../specs/collision-system/section-2.md) ·
[#3 response](../../../specs/collision-system/section-3-3.md) ·
[#2 grounded recovery](../../../specs/agent-movement/section-3-1-part-3.md) ·
[Probe output](focused-probes.txt)

## #14 tackles and match-flow fouls

The unchanged six-match #435 census produced **42 fouls**, or **7.00 per 90**, against September's
8.33. There were 38 collision fouls and four tackle fouls. The collision path priced 797 of 818
eligible candidates after 21 cooldown suppressions. It called 38 and waved on 759. All 38 called
identities reconciled. There were seven yellows, one straight red, and zero second-yellow
dismissals. The census passed its structural checks, so the discrepancy threshold for #44 did
not fire. [Per-seed census](foul-per-seed.tsv) · [September census](../foul-card-six-seed/README.md)

#14 §3.6.5 adjudicates the committed tackle duel in the AI phase. Its `FOUL` is a decided
`SLIDE_TACKLE` candidate, bypasses the collision cooldown gate under D-04, and uses the same
match-flow card and restart authority. The four tackle fouls happened outside the cooldown in
this sample. Ordinary collision fouls come from qualifying `FROM_BEHIND` onset events, so a later
fall during an existing overlap does not by itself create a new foul candidate.
[#14 tackle resolution](../../../specs/defensive-ai/section-3.md#365-tackle-outcome-resolution-kd-6-revised--err-014-006) ·
[Match-flow consumer](../../../../src/match-engine/MatchEngine.cs#L10551)

## P-3 team symmetry

Reanalysis of the retained preregistered 48-pair logs reproduced **+1.917 slot-0 goals per match**
(99% CI +0.936 to +2.898). On the measured tree, the first eight unused seeds from the planned
look-2 list gave **+2.25**, with a descriptive 95% CI of **+0.46 to +4.04**, six positive pairs,
one negative and one tie. This is a separate descriptive sample. The original study stopped at
look 1. Kick-off localization again passed all 96 K0 score checks. Its paired margin still allows
a meaningful kick-off contribution. [Look 1](../p3-side-effect-20261212/README.md) ·
[Kick-off localization](../p3-localization-step1-20261212/README.md) · [Current pairs](p3-pairs.tsv)

At the first AI stride (physics tick 6), a mirrored MOVE utility difference was explained by #8's
existing composure draw keyed by roster agent ID. The mirrored SHOOT decisions also diverged at
tick 6. #8 chose placement from world Y and the dispatcher passed that (u) unchanged to #6's
canonical shot frame. The away adapter then rotated the resulting shot back to world space.
In the `(82,29) ↔ (23,39)` mirror, both shots aimed at world Y = 36.928 m. The home agent aimed
far post and the away agent aimed near post. The opposite flank reproduced the same far/near
pattern. The #12 slot and #14 marking differences followed the changed play in these shot
fixtures. The placement defect's share of the aggregate scoring effect remains unmeasured.
[#8 option](../../../../src/decision-tree/OptionGenerator.cs#L379) ·
[#6 placement](../../../../src/shot-mechanics/ShotPlacementResolver.cs#L24) ·
[Shot adapter](../../../../src/match-engine/MatchEngine.cs#L10035) · [Probe output](focused-probes.txt)

## Pass, first touch, depth, and arrival

- **#5 → #4 → possession.** The six-match final-third diagnostic tracked 1,035 passes, with
  **27%** reaching the intended receiver and **53%** ending in opposition possession. Ground
  completion was **54%**, through balls **26%**, and lofted passes and crosses **1%** each.
  A two-match trace starting at executor contact retained 382 final-third launches, a wider
  population than the stock diagnostic's settled latch transition. Of the 191 opponent
  recoveries in that trace, zero had an intended-receiver first touch, all 191 receivers held
  #13 `HOLD_SHAPE`, and 160 had most recently selected #8 `INTERCEPT`. At observed recovery the
  distinction is delivery/interception versus the intended receiver's touch. #4 supplies local
  opponent pressure. #13's `BAD_TOUCH` input is still neutral in this MatchEngine adapter.
  [Final-third extract](final-third-extract.txt) · [Contact-based pass trace](pass-path.csv) ·
  [First-touch gate](../../../../src/match-engine/MatchEngine.cs#L6939)
- **Final-third entry → shot decision.** The stock diagnostic averaged 295 episodes per match.
  The penalty area was empty of attacking outfielders in **95%** of sampled final-third strides.
  Even in `InPoss`, the deepest #12 slot averaged **23.3 m** from goal against the **16.5 m**
  box edge. #15 produces run intents, and the live #8 MOVE path reads the #12 slot without that
  run-target overlay. C4 is the missing explicit space candidate in #8 §3.1.3. #5 already
  implements execution for an explicit space aim with no named target. [Final-third extract](final-third-extract.txt) ·
  [Slot handoff](../../../../src/match-engine/MatchEngine.cs#L3945) ·
  [#8 pass generation](../../../../src/decision-tree/OptionGenerator.cs#L128) ·
  [#5 explicit space resolution](../../../../src/pass-mechanics/PassExecutor.cs#L554)
- **#12 → #8 → #2 arrival braking.** At a fixed slot 3 m away, `WalkTo` still moved at
  **2.20 m/s** after 12 seconds and travelled **22.0 m** in the final 10 seconds. The tracking
  command stopped **0.079 m** from the same target. #8 uses tracking for marking MOVE and a
  tiered locomotion command for ordinary MOVE. The separate #21/#26 formation and Duty
  diagnosis remains on its existing hold. [Dispatch](../../../../src/decision-tree/ActionDispatcher.cs#L226) ·
  [Arrival comparison](focused-probes.txt)

## Verification and reproduction

The targeted Agent Movement, Collision, MatchEngine, Decision Tree, Pass Mechanics, First Touch,
and Pressing AI suites returned 664 passes and 62 skips. The MatchEngine selection comprised its
collision trace, marking, pass-in-flight, mirror, tackle, and foul/card tests.

From the measured checkout, generate the Linux test projects with
`python3 tools/dotnet-ci/generate_projects.py` and build
`src/match-engine/tests/match-engine-tests.gen.csproj` in Release. Filter `dotnet test` to each
stock diagnostic in turn:

| Diagnostic | Selection |
| --- | --- |
| Foul census | `TD_FOUL_DIAGNOSTIC=1`, filter `FoulRateDiagnostic_ReportsRateVersusThreshold`. |
| C0 control | `TD_MARKING_MEASURE_OUT=<csv>` and `TD_MARKING_MEASURE_ARMS=off`, filter `MarkingFlip_FullMatchMeasurement`. For the two on controls set the arm to `on` and use `TD_MARKING_MEASURE_SEEDS=0123456789ABCDEF,1111111111111111`. |
| P-3 | `TD_PILOT_TRACE=1` and `TD_PILOT_SEEDS` from [the pair table](p3-pairs.tsv), run once at each `TD_PILOT_SWAP=0` and `1`, filter `PilotShotGkTrace_Report`. |
| Final third | `TD_CREATION_DIAGNOSTIC=1`, filter `CloseChanceDiagnostic_ReportsFinalThirdToBoxFunnel`. |

Use the detailed console logger for the stock reports. To reproduce the supplementary tests, copy
the [probe sources](probes) into `src/match-engine/tests` in a disposable checkout with the
`.txt` suffix removed, rebuild, and filter to `AuditHandoff`, `AuditNarrow`, and `AuditMirror`.
For the match traces, run `AuditContactMatch` with `AUDIT_CONTACT_PREFIX=<output-prefix>` and
`AuditPassPath` with `AUDIT_PASS_FILE=<csv>`. The probes are observation fixtures for the audit
and do not ship with the engine.
