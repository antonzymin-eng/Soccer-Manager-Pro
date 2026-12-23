# Match-engine audit findings

**Created:** December 16, 2026

**Purpose:** Record the collision-to-recovery audit, foul census, P-3 squad swaps and mirrored
localization, final-third pass audit, and arrival-braking check.

The measured tree was `8ceb65ac6bc4c7fea5b8ce4ecdd2be3999d2779c`. All fresh runs used Release
builds under the non-certifying Linux .NET shim, SDK 8.0.428. **Scope:** The collision trace is exploratory. The formal measurement in the [collision review
preregistration](../../collision-grounded-review-preregistration.md) remains on hold. The exploratory trace reused its phase ordering,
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
and full time. [Engine handoff](https://github.com/antonzymin-eng/Soccer-Manager-Pro/blob/8ceb65ac6bc4c7fea5b8ce4ecdd2be3999d2779c/src/match-engine/MatchEngine.cs#L5794) ·
[Movement recovery](https://github.com/antonzymin-eng/Soccer-Manager-Pro/blob/8ceb65ac6bc4c7fea5b8ce4ecdd2be3999d2779c/src/agent-movement/AgentStateMachine.cs#L284) ·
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

Pass flight accounts for **85.1%** of the additional entries. Genuinely loose play accounts for
187 additional entries. The historical end-of-entry-tick no-holder counter accounts for
**87.3%** of the increase and includes passes in flight. The exploratory contest rule counts
participant possession or pass receipt, an agent-ball collision within six ticks, or a ball within
the pickup radius of either participant. By team slot, the non-contest shares were **88.23%**
(4,987/5,652) and **87.94%** (4,971/5,653) with marking off, and **88.54%** (7,682/8,676) and
**88.65%** (7,731/8,721) with marking on. The #14 settled-marker and goalward tracking checks
passed in both directions. [Recorded entries](collision-entries.csv.xz) ·
[#14 mark targets](../../../specs/defensive-ai/section-3.md#3131-per-agent-mark-target-composition-w131-err-014-010-fr-da-038)

### #3 specification staleness and missing carrier resistance

| Finding | Evidence |
| --- | --- |
| Stale recovery-duration text | FR-05 assigns duration to Agent Movement. The shipped collision result has carried no duration field since v1.1. #3 §3.3 still gives 0.90 s for the Strength-as-Agility example and §3.4 still passes the duration to movement. FR-05 gives a force-dependent 0.5–3.0 s range, §3.3 derives duration from Agility alone, and the outline caps duration at 2.0 s. In the mirrored case #2 owned the 2.0 s dwell at Strength 10, Balance 10, and normalized force 1.0. |
| FR-05 stumble wording conflicts with the documented B4 decision | B4 discards collision stumble output at the MatchEngine boundary in Stage 0. A 1,791 N same-team contact emitted the stumble signal on both sides and both recipients remained `SPRINTING` on the next tick. The runtime follows B4. FR-05 still promises a movement transition. |
| Missing carrier-resistance requirement | At 1,366 N the mirrored probes returned 0.732889 both with and without controlled possession. Collision uses unadjusted Strength and receives no possession input, despite FR-05's reduced effective Strength requirement. |

These findings belong to Collision System #3 errata work. The first two concern the wording of the
existing ownership and Stage-0 decision. Carrier resistance is a missing behavior.
[#3 FR-05](../../../specs/collision-system/section-2.md) ·
[#3 duration text](../../../specs/collision-system/section-3-3.md) ·
[#3 outline](../../../specs/collision-system/outline.md) ·
[B4 decision](../../match-engine-design.md) · [Probe output](focused-probes.txt)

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
[Match-flow consumer](https://github.com/antonzymin-eng/Soccer-Manager-Pro/blob/8ceb65ac6bc4c7fea5b8ce4ecdd2be3999d2779c/src/match-engine/MatchEngine.cs#L10551)

## P-3 team symmetry

Reanalysis of the retained preregistered 48-pair logs reproduced **+1.917 slot-0 goals per match**
(99% CI +0.936 to +2.898). On the measured tree, seeds 49–56 from the planned
look-2 list gave **+2.25**, with a descriptive 95% CI of **+0.46 to +4.04**, six positive pairs,
one negative and one tie. This was a descriptive reuse of the closed study’s planned second-look
seeds. The original verdict remains closed at look 1. Seeds 49–56 are now exposed and must be
excluded from any future independent confirmatory sample. Kick-off localization again passed all 96 K0 score checks. Its paired margin still allows
a meaningful kick-off contribution. [Look 1](../p3-side-effect-20261212/README.md) ·
[Kick-off localization](../p3-localization-step1-20261212/README.md) · [Current pairs](p3-pairs.tsv)

At the first AI stride (physics tick 6), a mirrored MOVE utility difference was explained by #8's
existing composure draw keyed by roster agent ID. The mirrored SHOOT decisions also diverged at
tick 6. #8 chose placement from world Y and the dispatcher passed that (u) unchanged to #6's
canonical shot frame. The away adapter then rotated the resulting shot back to world space.
In the `(82,29) ↔ (23,39)` mirror, both shots aimed at world Y = 36.928 m. The home agent aimed
far post and the away agent aimed near post. The opposite flank reproduced the same far/near
pattern. The #12 slot and #14 marking differences followed the changed play in these shot
fixtures.
[#8 option](https://github.com/antonzymin-eng/Soccer-Manager-Pro/blob/8ceb65ac6bc4c7fea5b8ce4ecdd2be3999d2779c/src/decision-tree/OptionGenerator.cs#L379) ·
[#6 placement](https://github.com/antonzymin-eng/Soccer-Manager-Pro/blob/8ceb65ac6bc4c7fea5b8ce4ecdd2be3999d2779c/src/shot-mechanics/ShotPlacementResolver.cs#L24) ·
[Shot adapter](https://github.com/antonzymin-eng/Soccer-Manager-Pro/blob/8ceb65ac6bc4c7fea5b8ce4ecdd2be3999d2779c/src/match-engine/MatchEngine.cs#L10035) · [Probe output](focused-probes.txt)

The subsequent ERR-008-030 fix passed the mirrored regression. On the same eight squad-swap
pairs, the mean slot-0 margin moved from +2.25 to −0.19 goals per match. The paired change
was −2.44 (descriptive 95% CI −5.88 to +1.01). The shot-placement defect is fixed. Its share of
the P-3 scoring gap is unknown, and P-3 remains open.
[Shot-placement follow-up](p3-shot-placement-follow-up.md)

## Pass, first touch, depth, and arrival

- **#5 → #4 → possession.** The six-match final-third diagnostic tracked 1,035 passes, with
  **27%** reaching the intended receiver and **53%** ending in opposition possession. Ground
  completion was **54%**, through balls **26%**, and lofted passes and crosses **1%** each.
  A two-match trace starting at executor contact retained 382 final-third launches, a wider
  population than the stock diagnostic's settled latch transition. None of the 191 opponent
  recoveries had a prior intended-receiver first touch. #13 `HOLD_SHAPE` was recorded for all
  379 acquisitions, including all 191 opponent recoveries and all 121 intended completions.
  Three passes ended dead and had no recipient. #8 `INTERCEPT` was the most recent action for
  160/191 opponent recoveries (83.8%), 91/121 intended completions (75.2%), and 57/67
  other-teammate recoveries (85.1%). These are recipient-state observations. They cannot
  attribute the losses to pressing or to the `INTERCEPT` action. #4 supplies local opponent
  pressure. #13's `BAD_TOUCH` input is neutral in this MatchEngine adapter.
  [Final-third extract](final-third-extract.txt) · [Contact-based pass trace](pass-path.csv) ·
  [First-touch gate](https://github.com/antonzymin-eng/Soccer-Manager-Pro/blob/8ceb65ac6bc4c7fea5b8ce4ecdd2be3999d2779c/src/match-engine/MatchEngine.cs#L6939)
- **Final-third entry → shot decision.** The stock diagnostic averaged 295 episodes per match.
  The penalty area was empty of attacking outfielders in **95%** of sampled final-third strides.
  Even in `InPoss`, the deepest #12 slot averaged **23.3 m** from goal against the **16.5 m**
  box edge. #15 produces run intents, and the live #8 MOVE path reads the #12 slot without that
  run-target overlay. C4 is the missing explicit space candidate in #8 §3.1.3. #5 already
  implements execution for an explicit space aim with no named target. [Final-third extract](final-third-extract.txt) ·
  [Slot handoff](https://github.com/antonzymin-eng/Soccer-Manager-Pro/blob/8ceb65ac6bc4c7fea5b8ce4ecdd2be3999d2779c/src/match-engine/MatchEngine.cs#L3967-L3981) ·
  [#8 pass generation](https://github.com/antonzymin-eng/Soccer-Manager-Pro/blob/8ceb65ac6bc4c7fea5b8ce4ecdd2be3999d2779c/src/decision-tree/OptionGenerator.cs#L128) ·
  [#5 explicit space resolution](https://github.com/antonzymin-eng/Soccer-Manager-Pro/blob/8ceb65ac6bc4c7fea5b8ce4ecdd2be3999d2779c/src/pass-mechanics/PassExecutor.cs#L556-L588)
- **#12 → #8 → #2 arrival braking.** At a fixed slot 3 m away, `WalkTo` still moved at
  **2.20 m/s** after 12 seconds and travelled **22.0 m** in the final 10 seconds. The tracking
  command stopped **0.079 m** from the same target. #8 uses tracking for marking MOVE and a
  tiered locomotion command for ordinary MOVE. The separate #21/#26 formation and Duty
  diagnosis remains on its existing hold. [Existing arrival issue](../../open-issues.md#engine-players-hold-small-area) · [Dispatch](https://github.com/antonzymin-eng/Soccer-Manager-Pro/blob/8ceb65ac6bc4c7fea5b8ce4ecdd2be3999d2779c/src/decision-tree/ActionDispatcher.cs#L226) ·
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
