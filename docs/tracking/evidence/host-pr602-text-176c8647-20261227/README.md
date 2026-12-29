# Text-size check of the substitution messages — pinned-host evidence (PR #602)

**Captured:** December 27, 2026, 22:29–22:39 UTC.\
**Created:** December 27, 2026.\
**Purpose:** The last open item of [`substitution-outcome-copy`](../../open-issues.md#substitution-outcome-copy): a look at the longer substitution messages on the host at 100–200% text size.\
**Host:** the owner's Windows 11 machine, Unity 6000.4.9f1 (DX11, Mono), Editor Play Mode. The owner's checkout was not used and no other Editor was open.\
**Source:** `176c8647` (`src` tree `4e6ff26a`), unmodified. `main` at `8a8b6735` has the same `src`. See `source-identity.txt`.\
**Integrity:** `SHA256SUMS` covers every other file in this directory.

## Result: FAIL — the last line of a message can fall outside its row

At 200% text on 1366×768, "Not applied — Chris Vale (shirt 3) → Miles West (shirt 13, bench slot 2); the match ended before it
could apply." needs four lines, but its row is three lines tall. "apply." is drawn below the row and is partly hidden by the
next box (`shots-spill.tar`). It appears without any window resize and is still there 180 frames later.

| Check | Result |
| --- | --- |
| Four messages at 100%, 150%, 200% and 200% with long names; Match View and report; 1366×768, 1920×1080, 2560×1440, 800×1000 | 80 captures: 79 clean, **1 spill** (above). Wording correct in all. No row overlaps another, leaves its panel or shrinks its text |
| Every legal demo-squad pairing (61), Match View row, 200% | New messages: **38 of 976 spill**; 32 of them are the full-time message at 1366×768 (32 of 61 pairings). Older messages: 0 of 1,464 |
| The same at 150% | New messages: 2 of 976. Older messages: 0 of 1,464 |
| The same at 100% | New messages: 0 of 976. **Older messages: 4 of 1,464**, all the generic "Not applied" row |

**Cause.** The row height is computed for a width rounded to a whole pixel, and the text is drawn at the exact width. Here
that is 548 against 547.768. Text that only just fits the rounded width wraps once more when drawn. The S0 canvases set
`pixelPerfect` (`src/match-client-unity/S0UiFactory.cs`), and Unity's `Text.preferredHeight` then uses the rounded width.

**Not caused by the new wording.** The older generic message spills at 100% too. The new wording makes it much more frequent
in one case, because the full-time message happens to end within a pixel of the row width at 200% on 1366×768.

**Earlier audits could not see this.** The I-Q16 clipping audit counts vertical clipping only for text set to truncate. These
labels overflow instead, so it reported 0 problems here as well. Its earlier zero counts therefore do not rule this fault out.

## Method

`S0HostSubstitutionText.cs` ran beside the archived I-Q16 harness. Requests were made through the shipped controls. The
dismissal, half-time and full-time were forced through the engine test hooks that `S0ScreenPresentationTests` uses, and the
client read them from the next real frame. For the pairing runs the harness set the row's text, made by the shipped formatter,
and its outcome style directly. Long names are a harness fixture.

- The 100% state pass was run twice with the same result.
- The first 150% pairing run was stopped by the next command before its last group. It was repeated whole.
- One extra control is void: it was run on the report, where the message fits on one line, so nothing was cut off. The real spill shows that
  the row check detects the fault.

## What this does not show

- A player build, or a real red card or full-time whistle.
- Text sizes, screen sizes or names other than those listed. The pairing runs cover the Match View row, not the report row.
- Other wrapped text in the client. It uses the same label code, but was not measured for this fault.

## Files

| File | Content |
| --- | --- |
| `summary.txt` | Results per pass, generated from the log |
| `probe-log.txt.xz` | The full log, with every measured row |
| `shots-spill.tar` | The failing capture, its repeat without a resize, and the same state at 1920×1080 |
| `shots-ok.tar` | Three clean captures at 200% on 1366×768, one with long names |
| `sheet-*.tar` | Contact sheets of every capture, by screen size |
| `probe-source/` | The harness and the scripts that drove it |
| `source-identity.txt`, `compile.txt` | Commit, trees and worktree; compile excerpt |

Host paths are replaced by `<worktree>`, `<out-dir>` and `<scratch>`. Images are in `.tar` because `*.png` and `*.jpg` are LFS-tracked.
