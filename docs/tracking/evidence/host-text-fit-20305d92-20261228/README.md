# Wrapped client text: fix and text-size check — pinned-host evidence

**Captured:** December 28, 2026, 05:29–06:05 UTC.\
**Created:** December 28, 2026.\
**Purpose:** Show that the fault found by [the first text-size check](../host-pr602-text-176c8647-20261227/README.md) is fixed, and repeat that check. It closes [`substitution-outcome-copy`](../../open-issues-resolved.md#substitution-outcome-copy).\
**Host:** the owner's Windows 11 machine, Unity 6000.4.9f1 (DX11, Mono), Editor Play Mode. The owner's checkout and career saves were not used.\
**Source:** `20305d92`; compared with main `fcba1d32`. See `source-identity.txt`.\
**Integrity:** `SHA256SUMS` covers every other file in this directory.

## Result: PASS

| Check | Before | After (`20305d92`) |
| --- | --- | --- |
| Four substitution messages at 100%, 150%, 200% and 200% with long names; Match View and report; 1366×768, 1920×1080, 2560×1440, 800×1000 | 79 of 80 clean (first check) | **80 of 80 clean** |
| Every legal demo pairing (61), ten messages, four screen sizes, 200% | 38 of 2,440 spill (measured again here) | **0 of 2,440** |
| The same at 150% and 100% | 2 and 4 of 2,440 (first check) | **0 and 0** |
| Every active label on 17 screens or states, at three text sizes and four screen sizes | 15 of 13,956 spill | **0 of 13,956** |
| Load Career, and Career Home opened from it, at the same sizes | not measured | **0 of 864** |
| Clean compile; `TacticalDirector.ClientApp.Tests` | — | 0 `error CS`; 325 passed, 0 failed, 5 skipped |

**The fix.** Unity's `Text` works out its height at the pixel-rounded width but wraps the drawn text at the exact width. `S0Text`
uses the width rounded up to a whole pixel for both, and every S0 label is now an `S0Text`. Text may pass its box sideways by less than
one pixel.

**Also fixed.** The audit of all labels found the same fault in two very short labels: the "✓" outcome badge at 100% (12 of the 15) and
the "Pts" column heading at 200% on 800×1000 (3). In a few other places the old code kept an empty extra line, which is gone.
`label-comparison.txt` lists every label whose box or line count changed; other width changes there come from different match statistics.

**A first version of the fix was replaced.** It only made the height match the exact width. That would have stopped the spills by
giving "✓" and "Pts" a second line, so it was not kept.

## Method

`S0HostTextFit.cs` runs the label's own drawing code and compares the resulting glyph boxes with the label's box, so it judges old and
new code the same way. A label spills if a glyph is more than 3 px above or below its box, or more than 3 px plus 0.05 of the font size
to the side. A glyph's box includes a small margin, and one line is at least 14 px. `S0HostSubstitutionText.cs` is the first check's
script with this measurement. On the old source it finds the same 38 pairings as before.

- The "before" log counts 16 more hits: "First half" at 200%, 3.5 px to the side. That is the overhang of a bold "f", which the first,
  fixed 3 px side limit counted. The final limit is applied to both label tables in `label-comparison.txt`.
- A first "after" audit used a side limit that was too tight at 100% and reported 90 false hits, all sideways by 3 px or less. It was
  repeated whole with the final limit; `probe-log-after.txt.xz` is the repeat.
- Each career run starts a new career. Its round-results label shows results text recorded from a round played earlier in the run. The Load Career
  run opens a save made earlier in the run. It was added last, after the clean compile and tests, and only for the fixed code.
- Red card, half-time and full time were forced through the engine test hooks, as in the first check. Long names are a harness fixture.
- The last 100% match run repeats an earlier one, to capture the outcome badges.

## What this does not show

- A player build, or a real red card or full-time whistle.
- Text sizes, screen sizes, names or screen states other than those listed. Scrolled-off text is measured, not only the visible part.
- That CI runs the regression test. It needs Unity, and the Unity job in PR CI is skipped until its license secret is set.

## Added after review (December 28, 2026 local time, December 29 UTC)

**Regression test.** Commit `4a0f6cb5` adds `S0TextTests` (15 EditMode cases) and changes no product code. From an empty Library it
compiles with 0 `error CS` and passes 15 of 15. Each of four deliberately broken renderers fails it. See `s0text-tests.txt`.

**Correction to the two label tables.** Some career texts contain a carriage return. The script that packed this directory turned it into a line
break, which cut those rows in two (672 breaks before, 708 after). `cmp.py` then saw only the first part of those texts and matched 60 labels
whose full texts differ: 13,748 instead of 13,688. The tables now hold the full rows, with a carriage return written as `\r`.
`label-comparison.txt` was made from the unsplit tables, and running `cmp.py` on the repaired ones gives the same file. The measured
numbers were in the intact part of each row, so the spill totals never changed.

## Files

| File | Content |
| --- | --- |
| `summary.txt` | Results per run, generated from the logs |
| `label-comparison.txt` | Labels before and after the fix, by `cmp.py` |
| `labels-before.tsv.xz`, `labels-after.tsv.xz` | Every label measured |
| `probe-log-before.txt.xz`, `probe-log-after.txt.xz` | The full logs |
| `shots.tar` | The message that spilled, the outcome badges, and Career Home at 200%, after the fix |
| `sheet-*.tar` | Contact sheets of the 80 captures, by screen size |
| `editmode-clientapp-results.xml.xz`, `editmode-summary.txt`, `compile.txt` | Clean compile and EditMode run |
| `s0text-tests.txt`, `s0text-tests-results.xml.xz` | The regression test on the fix and on four broken renderers |
| `probe-source/` | The harness, the scripts that drove it, and `mut.py`, which makes the broken renderers |
| `source-identity.txt` | Commits, trees and worktrees |

Host paths are replaced by `<worktree>`, `<out-dir>` and `<scratch>`. Images are in `.tar` because `*.png` and `*.jpg` are LFS-tracked.
