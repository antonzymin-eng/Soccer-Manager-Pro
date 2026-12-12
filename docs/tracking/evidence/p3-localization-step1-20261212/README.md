# P-3 localization step 1 — first-half kick-off counterbalanced

**Created:** December 12, 2026 · **Purpose:** retain the run of
[P-3 preregistration §6.1](../../p3-side-effect-preregistration.md) (design fixed at `3701fe8`
before any run), its provenance and its descriptive reading. Non-certifying (Linux .NET shim).
P-3's verdict stays closed at look 1 (Replicated); this step is localization only.

## Result

**Validation gate: PASS.** K0's full-time scores reproduce look 1's SUMMARY scores for all 96
matches, so the K0 procedure (setting the boot designation by reflection to the value it already
held) is exact. Every match's designated taker belongs to its arm's kick-off team.

All figures are 48 seeds, first-half goals per match, slot 0 minus slot 1, averaged over both
squad orientations, with 95% t intervals.

| Quantity | Mean | SD | 95% CI |
|---|---:|---:|---|
| H_K0: slot 0 kicks off (stock) | +1.167 | 1.702 | [+0.672, +1.661] |
| H_K1: slot 1 kicks off | +0.604 | 2.032 | [+0.014, +1.194] |
| **s = (H_K0 + H_K1)/2, slot/direction** | **+0.885** | 1.480 | **[+0.456, +1.315]** |
| **k = (H_K0 − H_K1)/2, kick-off** | **+0.281** | 1.149 | **[−0.052, +0.615]** |
| Second half, K0 (descriptive) | +0.750 | 1.663 | [+0.267, +1.233] |
| Second half, K1 (descriptive) | +0.531 | 1.883 | [−0.016, +1.078] |

**Reading, by the rule fixed in §6.1:** kick-off is ruled out as the main cause. `s`'s interval
excludes 0, and |k| = 0.28 < |s|/2 = 0.44. Step 2 (mirrored fixtures) decides between
direction-dependent and slot-indexed behaviour.

**Caveats:**
- **Kick-off is not shown to be zero.** Its point estimate is +0.28 goals per first half, about a
  third of `s`, and its interval reaches +0.62. A minority contribution from kick-off remains
  possible.
- **s and k assume additivity.** The decomposition assumes the slot/direction and kick-off effects
  add. It is descriptive, as §6.1 states.
- **Consistency checks:**
  - K0's first half (+1.167) plus its second half (+0.750) gives +1.917, look 1's full-match
    effect.
  - In K1, where slot 1 kicks off both halves, slot 0 still leads by +1.135 goals over the full
    match (`results.txt`).
- **Independent recomputation:** numpy over `results.txt` reproduces every figure above.

## Provenance (`provenance.txt`)

- **Measured tree:** a fresh worktree at `d59866c4b19b68ce24afb04cfeb02f0acda1db8a`. Its only
  change is the instrument `src/match-engine/tests/P3KickoffLocalizationTests.cs` (+ `.meta`), at
  SHA-256 `d4956a0d…`, the file committed at `3701fe8`. The runner checked the worktree status
  against exactly that list before building.
- **Build:** fresh Release (`Build succeeded`). Its only warnings are the 3 known `CS0649` in
  `decision-tree/ActionSelector.cs`. The test DLL SHA-256 `816eedd3…` was unchanged across the run.
- **Analysis:** `tools/p3_kickoff_localization.py` (SHA-256 `850b648a…`), from the script checkout
  at `3701fe8`. It uses the pinned P-3 analyzer (`320aeb29…`) for seeds and the t-quantile.
- **Run:** 48 jobs of 4 seeds, covering both kick-off arms and both orientations (192 matches),
  four at a time. All succeeded on the first attempt (`status.txt`). The run lasted from 05:51:36Z
  to 06:10:45Z on December 12, 2026.
- **Input:** only this run's logs (`logs.tar.xz`; `raw-log-digests.txt` hashes them before
  compression). `results.txt` holds the 192 unique result lines.

## Reproduce

```bash
bash docs/tracking/evidence/p3-localization-step1-20261212/run-loc.sh "$PWD" <fresh-output-root>
```

`run-loc.sh` creates and removes its own worktree. To re-analyse the retained logs:

```bash
mkdir /tmp/loc && tar -xJf docs/tracking/evidence/p3-localization-step1-20261212/logs.tar.xz -C /tmp/loc
python3 tools/p3_kickoff_localization.py \
  --look1-summaries docs/tracking/evidence/p3-side-effect-20261212/summaries.txt /tmp/loc/logs/*.log
```
