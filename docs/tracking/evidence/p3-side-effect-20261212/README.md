# P-3 home-side scoring effect — look 1

**Created:** December 12, 2026 · **Purpose:** retain the look-1 run of the approved
[P-3 preregistration](../../p3-side-effect-preregistration.md) (v0.4c), its provenance and its
verdict. Non-certifying (Linux .NET shim).

## Result

**Replicated at look 1; the run stops (§5).**

| Quantity | Value |
|---|---|
| Pairs | 48 planned, 48 complete, 0 permanently incomplete |
| Primary D (goals/match, slot 0 minus slot 1) | **+1.917** (SD 2.531) |
| t (47 df) | +5.246 against a critical value of 2.685 (α = 0.01, two-sided) |
| 99% CI | **[+0.936, +2.898]**: excludes 0, and the mean is ≥ +0.5 |
| Sign test | 40 positive / 6 negative / 2 zero; two-sided p < 0.0001 |
| Secondary D (shots/match, exploratory) | +3.073, 99% CI [+0.776, +5.369] |
| Goals | slot 0 631, slot 1 447 over 96 matches (11.23 per match) |

The pilot's +1.96 goals/match (12 archived pairs, which generated the hypothesis and are not
reused) replicates on 48 fresh pairs. Slot 0 scores more than slot 1 when squad strength is
balanced by the swap.

**What this does not show:** the cause. "Slot 0" kicks off the first half and, on a reading of
`CheckMatchFlowTransitions`, attacks the same end all match. Localization is §6 of the
preregistration and is not preregistered for inference.

## Provenance (`provenance.txt`)

- **Measured tree:** a clean worktree at `d59866c4b19b68ce24afb04cfeb02f0acda1db8a`, current `main`
  by owner choice. PR #582 is documents only; `src/` and the instrument are identical to `7463566`.
  The worktree had no tracked changes.
- **Build:** a fresh Release build in that worktree. The test DLL SHA-256 `5fb273b9…` was recorded
  before the run and was unchanged after it.
- **Analyzer:** `tools/p3_side_effect_analysis.py`, SHA-256 `320aeb29…`, matching the hash pinned in
  the preregistration §8. It ran from the review-branch checkout at `97eb8dc`.
- **Toolchain and host:** .NET SDK 8.0.134; Linux x86_64 with 4 cores.
- **Instrument:** `PilotShotGkTraceTests.PilotShotGkTrace_Report`, with `TD_PILOT_TRACE=1` and
  `TD_PILOT_SWAP` 0 or 1.
- **Batches:** 24 jobs of 4 seeds each (`jobs.txt`), four at a time. All 24 succeeded on the
  first attempt with 4 SUMMARY lines each, so no retry was needed (`status.txt`).
- **Run time:** 05:24:38Z to 05:34:25Z, December 12, 2026.
- **Analyzer input:** only this run's 24 logs. They are kept in `logs.tar.xz`, and
  `raw-log-digests.txt` hashes them before compression. `summaries.txt` holds the 96 unique SUMMARY
  lines extracted from them.

## Deviations and disclosures

1. **Runner exit.** `run-look.sh` (kept as run) exited 1 at its retry step. With zero failed
   batches, `grep FAILED` returns 1, and under `set -o pipefail` that aborts the script. The
   remaining steps (post-run DLL hash check, log hashes, analysis) were then run by hand, exactly
   as the script defines them. No match or result was affected. Any later use needs `|| true` on
   that grep.
2. **Exposed seed.** Seed `2F7FE1DAE798E276` (look-1 seed 1) was seen in a format smoke test before
   this run, on the review branch, not the measured tree. That is disclosed in the preregistration
   §8. It stays in its registered position. This run's result for it, 13–3 and 8–7 (D = +5.5), is
   identical to the smoke test, which is consistent with determinism across the two trees. The
   verdict does not depend on it: without that pair, D = +1.840 over 47 pairs.
3. **Analyzer report line.** The analyzer prints its hard-coded measured SHA whatever its input.
   The checkout actually used is proven by `provenance.txt`, not by that line.

## Reproduce

From the script checkout, with `<W>` a clean worktree at `d59866c` built with
`python3 tools/dotnet-ci/generate_projects.py` and
`dotnet build src/match-engine/tests/match-engine-tests.gen.csproj -c Release`:

```bash
bash tools/p3-run-look.sh 1 <W> "$PWD" <fresh-output-root>
```

`run-look.sh` in this directory is the **as-run copy**. It exits 1 after a clean run, because of
deviation 1 above. `tools/p3-run-look.sh` is the corrected runner (December 14, 2026). It
tolerates an empty failure list, writes `raw-log-digests.txt`, and exits with the analyzer's status,
or 4 if a batch fails twice. `tools/tests/test_p3_runners.py` locks both exit paths.

To re-analyse the retained logs:

```bash
mkdir /tmp/p3 && tar -xJf docs/tracking/evidence/p3-side-effect-20261212/logs.tar.xz -C /tmp/p3
python3 tools/p3_side_effect_analysis.py analyze --look 1 /tmp/p3/logs/*.log
```
