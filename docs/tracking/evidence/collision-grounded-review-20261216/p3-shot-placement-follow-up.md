# ERR-008-030 shot-placement follow-up

**Created:** December 16, 2026

The composed `DecisionTreeShot_AimsAtSameCanonicalPostForMirroredAttackers` regression failed on
both away flanks before the fix. Both home flanks and both centre-line controls passed. After the
#8 correction, all six cases passed. The regression measures the #6 executor’s pre-error aim
ray at the goal line. [Fix and regression](https://github.com/antonzymin-eng/Soccer-Manager-Pro/commit/0b1b9232fe0a1953ae06d22558008a57f696a19b) ·
[Error record](../../spec-error-log.md#err-008-030)

The matched repeat used the same eight exposed seeds (rows 49–56), both squad orientations, and
the unchanged `PilotShotGkTrace_Report`. The before arm is the published audit control on
`8ceb65ac6bc4c7fea5b8ce4ecdd2be3999d2779c`. The after arm is the Release build from
`0b1b9232fe0a1953ae06d22558008a57f696a19b`, on the same non-certifying Linux .NET shim and SDK
8.0.428. The only production change between arms is the #8 canonical aim selection.
[Before controls](p3-pairs.tsv) · [Matched fixture and analysis plan](../../p3-side-effect-preregistration.md#62-shot-placement-intervention-fixed-december-16-2026-before-the-post-fix-run)

For each seed, `D = ((home − away)unswapped + (home − away)swapped) / 2`. The 95% intervals are
Student t intervals across eight seed-level values (7 degrees of freedom). The change interval
uses the eight per-seed after-minus-before differences. Both orientations completed, leaving no
missing pairs. [Goals and shots by seed and orientation](p3-shot-placement-pairs.tsv) ·
[After-arm SUMMARY lines](p3-shot-placement-summaries.txt)

| Metric | Mean goals per match | Descriptive 95% CI | Positive / tied / negative seeds |
| --- | ---: | ---: | ---: |
| Slot-0 margin before | +2.25 | [+0.46, +4.04] | 6 / 1 / 1 |
| Slot-0 margin after | −0.19 | [−2.94, +2.57] | 3 / 2 / 3 |
| Paired change (after − before) | −2.44 | [−5.88, +1.01] | 2 / 0 / 6 |

The mirrored regression verifies the shot-placement fix. Its share of the P-3 scoring gap is
unknown. Across the eight reused seeds, the before and after margins had a sample correlation of
−0.11. The paired changes had a standard deviation of 4.12 goals versus 2.14 in the before arm.
Pairing therefore provided little precision in this sample. The starting margin of +2.25 was
also higher than the original 48-pair estimate of +1.92, so sampling variation could account for
part of the drop. The paired interval spans zero and the after interval still includes substantial
margins in both directions. [Matched data](p3-shot-placement-pairs.tsv) ·
[Look 1 evidence](../p3-side-effect-20261212/README.md)

P-3 remains open on the fixed tree. A new study with fresh seeds can estimate the residual slot-0
margin. The original 48-pair verdict remains closed at look 1, and seeds 49–56 are excluded from
future independent confirmation. [P-3 issue](../../open-issues.md#p3-slot0-scoring-advantage)

From a Release build of the after tree, run the following from the repository root. Change
`TD_PILOT_SWAP` to `1` for the second orientation.

```bash
seeds=$(tail -n +2 docs/tracking/evidence/collision-grounded-review-20261216/p3-pairs.tsv | cut -f1 | paste -sd,)
TD_PILOT_TRACE=1 TD_PILOT_SWAP=0 TD_PILOT_SEEDS="$seeds" \
  dotnet test src/match-engine/tests/match-engine-tests.gen.csproj -c Release --no-build --no-restore \
  --filter 'FullyQualifiedName~PilotShotGkTrace_Report' --logger 'console;verbosity=detailed'
```

The Linux PR-equivalent gate (`bash tools/run-tests-local.sh --pr`) passed across all 37 test
projects with 4,978 passed, 236 skipped, and zero failures. Quarantine and owner-held RED were
empty. The coverage wrapper reached its assembly-scope ceiling and ran without instrumentation.
Pinned-host Unity verification is pending.
