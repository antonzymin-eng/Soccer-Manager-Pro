# Pinned-host receipts — E5, the FR-PO-052 re-baseline after J-05 (`1ba25e03`)

**Captured:** December 4–5, 2026, 23:44–00:07 UTC.\
**Created:** December 4, 2026.\
**Purpose:** Design check E5 ([perception supplement §5](../../perception-shared-pass-design.md)): Unity-host speed
before and after P1a/P1b (Gate-J finding J-05, PR #520) with `MatchEngineCapstonePerfHarnessTests`, and the
FR-PO-052 baseline it shifts. The new certified numbers are in
[`kickoff-multi-second.cert.md`](../../../specs/performance-optimization/baselines/match-engine/kickoff-multi-second.cert.md) v1.3.\
**Host:** the owner's Windows 11 machine (i5-9300H), Unity 6000.4.9f1 (f7258d6eebbe), Mono, batch mode. This is the
certified host. The owner's open Editor was not used.\
**Integrity:** `SHA256SUMS` covers every other file in this directory and is verified by
`tools/dotnet-ci/check_evidence_manifests.py`.

## Result

| Arm | Commit | Runs | p50 ms/tick, median (range) | p99 ms/tick, median (range) |
| --- | --- | --- | --- | --- |
| pre | `2f885808`, main just before J-05 | 6 | 0.6146 (0.5937–0.6458) | 2.7328 (2.2911–3.0512) |
| j05 | `642294d1`, the #520 merge | 3 | 0.2244 (0.2242–0.2277) | 0.8132 (0.7983–0.8335) |
| post | `1ba25e03`, main today | 6 | 0.2301 (0.2229–0.2449) | 0.8065 (0.7188–0.9995) |
| cert | `224ee7eb`, certified July 19 | 3 | 0.5293 (0.5132–0.5325) | 2.6613 (2.6178–2.6996) |

Each run is `TD_PERF_RUN_COUNT=100`: 100 fresh engines × 600 ticks of the kickoff capstone, 60,000 timed `RunTick`
calls. All 18 runs passed (`results/`).

- **J-05 is the change.** Pre to j05, the same match behaviour (both log the same one `[FirstTouch]` line per
  engine run), p50 falls 63.5% and p99 70.2%.
- **Main has not moved since.** j05 to post: p50 +2.5%, p99 −0.8%, inside post's own run-to-run range. Post's
  kickoff plays differently (no first touch in 600 ticks), so it is a different workload of the same cost.
- **The host reads slower than in July.** The July commit, built with its own July packages and settings, reads
  p50 +11.0% and p99 +3.7% against its own certified 0.4768 / 2.5669 ms. Every one of its three runs was above
  the July p50 by 7.6–11.7%.
- **Systems added cost between July and October.** Pre is 16% slower at p50 than the July commit in the same
  session; J-05 more than paid it back.

**New FR-PO-052 baseline:** post r3, p50 **0.2328** ms, p99 **0.8310** ms (test span 23:54:12–23:54:32 UTC). It is
the median run of session 1 on both percentiles and the upper-median of all six post runs, so it sits slightly on
the slow side, which suits a +5% regression reference. Against the July baseline: p50 −51.2%, p99 −67.6%.

Determinism check (runbook Step 2.5) on the branch with the new constants: `CertifiedPerfBaselineTests` 10/10 and
`MatchEngineCapstoneTests` 3/3, including `TwoSameSeedRuns_ProduceIdenticalDigestChains`
(`results/branch-tests.xml`).

## Method and its limits

Four sparse worktrees, each with an empty `Library`, compiled in batch mode (`compile.txt`). Runs were interleaved
in two sessions with the arm order rotated each round (`summary.txt`, `runs.txt`), so no arm always ran first or
last. The harness times `RunTick` alone, so Unity startup and the j05 re-import inside its first launch are outside
the measurement.

- The host was not idle: the owner's Editor stayed open and a VPN client, a network optimizer and Unity Hub
  were running. Spot samples during runs showed only the batch Unity process using measurable CPU.
- One 100-run capture spreads widely at p99: post's six runs span 0.72–1.00 ms (−11% to +24% of the median),
  and p50 spans −3% to +6%. A +5% FR-PO-031 comparison between two single captures cannot be read on this host;
  see [the open issue](../../open-issues.md#fr-po-031-band-inside-host-noise).
- The pre and j05 arms log one `[FirstTouch]` `Debug.Log` per engine run (100 per capture). That is one tick in
  600, below the p99 rank, so it can move neither percentile.
- Post runs r4–r6 ran after `CertifiedPerfBaselineTests.cs` was edited in the same worktree; the harness does not
  execute that file.

## Files

| File | What it is |
| --- | --- |
| `source-identity.txt` | Commits, trees, host, run windows |
| `compile.txt` | Import and compile per arm, including the j05 retry |
| `runs.txt` | One line per import and per run, as the scripts wrote it |
| `summary.txt` | Per-run table, per-arm medians and the comparisons above |
| `results/perf-<arm>-r<n>.xml` | NUnit 3.5 results for each run; the harness's p50/p99 line is in `<output>`; host paths redacted |
| `results/branch-tests.xml` | The determinism and certified-constant tests on the branch |
| `e5-import.sh.txt`, `e5-measure.sh.txt`, `e5-measure2.sh.txt` | The scratch scripts that ran the session |

## Version History

| Version | Date | Notes |
| --- | --- | --- |
| 1.0 | December 4, 2026 | Created: E5 receipts and the FR-PO-052 re-baseline capture at `1ba25e03`. |
