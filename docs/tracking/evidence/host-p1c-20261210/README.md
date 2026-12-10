# Pinned-host Unity validation — P1c perception geometry cache

**Captured:** December 9, 2026, 03:51–05:01 UTC (E2 base-1 and head-1, an earlier session) and December 10, 2026, 20:05–20:50 UTC (base rerun, instrumented head, final-head compile and EditMode).**Created:** December 10, 2026.**Purpose:** The pinned-host evidence that PR #580 (P1c, `perception-shared-pass-design.md` §3.1) was held for: a Unity 6000.4.9f1 compile and EditMode at the final source head, and the E2 per-tick digest comparison of base against P1c. It also records why E2 is not identical on Unity, and the owner's acceptance of that.**Host:** the owner's Windows 11 machine, Unity 6000.4.9f1 (f7258d6eebbe), Mono, batch mode. This is the certified host. The owner's open Editor was not used for any recorded run.**Source:** final head `1984bf09` (contains main `9f4207c8`). The E2 arms are base `78445940` and head `f0bbec0b`. Their production code equals main and the final head respectively, apart from comment-only changes in two perception files. `source-identity.txt` gives the tree hashes.**Integrity:** `SHA256SUMS` covers every other file in this directory and is verified by `tools/dotnet-ci/check_evidence_manifests.py`.

## Result

| Check | Result |
| --- | --- |
| Compile at `1984bf09`, empty `Library` | `Tundra build success`, **0 `error CS`**, 75 `TacticalDirector.*` assemblies, only the six known warnings (`compile.txt`) |
| EditMode, `TacticalDirector.PerceptionSystem.Tests` | 70: 55 passed / **0 failed** / 15 skipped (integration stubs); the P1c lock `P1c_CachedGeometry_MatchesPerPairFunctions_OnSeededLayouts` passes |
| EditMode, `TacticalDirector.MatchEngine.Tests` (whole assembly) | 1,171: 1,148 passed / **0 failed** / 1 existing inconclusive (tackle share 22 against its `> 30` floor, the same as PR #577's host run) / 22 skipped (env-gated diagnostics) |
| E2, per-tick digests, eight full matches | **7 of 8 identical at all 324,000 ticks.** W8 seed `000000005A5A5A5A` diverges at tick 227,916 (heartbeat 37,986, about minute 63) and does not reconverge (`e2-digests.txt`) |
| Determinism of each arm | Base reproduces itself on `000000005A5A5A5A` for all 324,000 ticks. Head reproduces itself on all six W8 seeds, and the instrumented head matches it too. |
| Throughput on Unity (`runTickSeconds`, probe stopwatch) | Base 102.7–106.0 s per match, head 92.3–95.9 s: about **−9%**, against −29.5% on Linux |

**Owner decision, December 10, 2026:** the rounding-level divergence on Unity is accepted. P1c is deterministic, and base's own Unity values depended on Mono's evaluation precision. The merge hold is lifted.

## Why E2 differs on Unity

P1c computes each agent's bearing, squared distance and shadow half-angle from the observer once per run, and stores them in `float[]` caches. Base evaluated the same expressions inline at each use. .NET 8 rounds `float` arithmetic to 32 bits at every step, so on Linux the two are bit-identical; the eight Linux matches were. Under Unity's Mono, base's inline intermediates were kept at higher precision, while P1c's stored values are rounded.

A scratch instrumented build of P1c (`diag-instrumentation.diff.txt`, never committed) also computed base's inline values at every check and logged differences (`diag-log.txt`). On W8 seed `000000005A5A5A5A`:

- field-of-view separations differed from base in the last bits on **8,710,105** checks; for example observer 11, target 1, at heartbeat 1: P1c 17.19429° against base 17.1942978°;
- **one decision flipped** in the whole match, at heartbeat 37,986, observer 17, target 1. P1c's separation was −82.37567°, exactly the effective half-angle of 82.37567°, so the target counted as inside the field of view. Base's was −82.37568°, one ulp outside. The match diverges from that tick;
- no occlusion or blind-side decision differed.

The instrumented run's digests equal the plain head run's at every tick, so the instrumentation changed nothing it measured.

A compute-only `Unity_RunCommand` check in the owner's open Editor compared the inline and stored forms on 2,000,000 random layouts and found no difference. The mismatch shows only inside the engine build, so that isolated check is not evidence either way.

## Method

- **E2 probe** (`e2-probe.cs.txt`): an EditMode test copied untracked into `src/match-engine/tests/` of each arm's worktree. It plays the six frozen W8 seeds (keeper option on, default squads) and two configured-squad seeds for 324,000 ticks each, writing every tick's 32-byte snapshot digest to a `.bin` file. The `.bin` files are not committed; `e2-digests.txt` lists their SHA-256 values and every comparison.
- **December 9 session** (`session-20261209.sh.txt`): head EditMode, six rotated FR-PO-052 capstone rounds, then E2 in the order base, head, head, base. It stopped during the second head run's seventh match, so the second base run never happened. Its logged `exit=` values come from a `date` substitution rather than Unity, so the results XML was used instead (`runs.txt`).
- **December 10** (`single-seed.sh.txt`): the base rerun and the instrumented head run, on `000000005A5A5A5A` only (`TD_E2_ONLY`).
- **Final head** (`final-head.sh.txt`): `Library` deleted, compile with `-quit`, then EditMode for `PerceptionSystem.Tests` and the whole of `MatchEngine.Tests`. P1c changes engine behaviour on Unity, so D-01a requires the whole MatchEngine assembly. Unity's exit code was 2, which the test runner returns whenever a case is inconclusive; `failed` is 0 (`editmode-summary.txt`, `editmode-results.xml.xz`).

## Files

| File | Content |
| --- | --- |
| `compile.txt` | Unity version, Tundra line, assembly count, warnings |
| `editmode-summary.txt`, `editmode-results.xml.xz` | Final-head EditMode totals and the full NUnit XML |
| `e2-digests.txt` | SHA-256 of every complete `.bin`, all base/head comparisons, the probe's per-match summary lines |
| `diag-log.txt`, `diag-instrumentation.diff.txt` | The instrumented run's first log lines, and the scratch patch that produced them |
| `e2-probe.cs.txt` | The scratch E2 probe |
| `session-20261209.sh.txt`, `single-seed.sh.txt`, `final-head.sh.txt` | The scripts that ran each step |
| `runs.txt` | Run times and exit codes |
| `source-identity.txt` | Commits, tree hashes and worktree layout |
