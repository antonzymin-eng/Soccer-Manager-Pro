# Pinned-host Unity validation — D3 fix for the UI Toolkit dialog (`64f8600c`, PR #593)

**Captured:** December 21, 2026, 02:20–02:29 UTC (December 20, 2026 local time; host clock UTC−8), with no code
change between the batch and interactive parts.\
**Created:** December 20, 2026.\
**Purpose:** the two Windows checks that PR #593 left pending: EditMode `TacticalDirector.UiToolkit.Tests`, and the
Play Mode gallery step that opens **Fixture details** from the keyboard. D3 was found in
[T1 host session 2](https://github.com/antonzymin-eng/Soccer-Manager-Pro/blob/85cb4f07321462cf200dbaf8313bbb8a07f006ef/docs/tracking/evidence/host-t1-80bfac6c-20261220/README.md#d3-opening-the-dialog-from-the-keyboard-throws).
The [`ui-toolkit-t1-exit`](../../open-issues-resolved.md#ui-toolkit-t1-exit) entry needed a host run showing the fix and the passing
dialog test before it could close. This run is T1 work off the PM-2 path. The PM-2 career lane stays released to UGUI
under presentation design §4.1 rule 5.\
**Host:** the owner's Windows 11 machine with Unity 6000.4.9f1 (f7258d6eebbe), Direct3D 11, a 1920×1080 display at
100% Windows scaling. This is the certified host.\
**Source:** `codex/fix-d3-keyboard-dialog` at `64f8600c95555b0522d370133946f96c272ae145`, the PR #593 head:
`UiKeyboardScope.cs` v1.3 and `UiComponentTests.cs` v1.5 on `codex/ui-toolkit-t1` at `85cb4f07`. `src` tree
`d54756719bded57bada287d22624a9e61909097f`. The run used a detached sparse worktree with an empty `Library` and
`Assets/Scripts` as a junction to its own `src`. `git status --porcelain` was empty after every run and after the
interactive Editor closed (`source-identity.txt`).\
**Integrity:** `SHA256SUMS` covers every other file in this directory and is verified by
`tools/dotnet-ci/check_evidence_manifests.py`. The PNG captures are stored through Git LFS.\
**Redaction:** Unity logs and NUnit XML have the worktree, log directory and home paths replaced with `<worktree>`,
`<log-dir>` and `<home>`. Licensing, machine-identifier and player-connection/LAN lines are dropped. They are stored
LF-normalised and `xz`-compressed. The helper scripts (`tool-*.txt`) have the same paths replaced, plus `<scratch>`
and `<captures>`.

## Result: D3 is fixed on the pinned host

| Check | Result |
| --- | --- |
| Compile, empty `Library` | PASS: exit 0, **0 `error CS`**, only the three known warnings (`compile.txt`) |
| `TacticalDirector.UiToolkit.Tests`, Direct3D 11 | **8 passed / 0 failed** (`test-summary.txt`). Session 2 at `80bfac6c` had 7 / 1 |
| `DialogTrapsFocusAndRestoresTheOpener` | **PASS** (1.84 s). Its original direct `dialog.Open(opener)` call, which threw in session 2, now passes, as do the new outline-transfer and synthetic-submit assertions |
| `PlayerCompilationExcludesTheGallery` (`[Explicit]`, run alone) | PASS (3.91 s) |
| Play Mode: Enter on **Open fixture details** while it shows the keyboard ring | **PASS**: the dialog opens with its heading focused, and the whole background renders disabled |
| Console and Editor log during Play Mode | **No exception.** Each Play Mode entry logs five Unity AI *"NoSubscription"* errors, as before. 0 warnings |

## Batch run

`run-d3-64f8600c.sh` (`tool-run-d3-64f8600c.sh.txt`) refuses to start unless HEAD is `64f8600c`, the tree is clean,
`Library` is empty and the LFS-tracked `td_mxcsr.dll` is real. It compiles in batch mode, runs the whole assembly
with Direct3D 11, then runs `PlayerCompilationExcludesTheGallery` on its own. The assembly run's Editor log has no
`ArgumentOutOfRangeException`.

## Play Mode gallery step

The `ComponentGallery` scene ran with **Play Maximized** at 1366×768, shown at 1× (`tool-grab.ps1.txt`,
`tool-snapd3.ps1.txt`). Each capture reports the bounding box of the keyboard ring colour (`#9ed6ff`) found by
`tool-pix.ps1.txt`. Keys and clicks came from Claude's computer-use tool as OS-level input. One click on empty
canvas gave the Game view keyboard focus. Everything after it was keyboard input.

| Step | Observed | Ring box (viewport px) | Capture |
| --- | --- | --- | --- |
| Rest | No ring | — | `d3-00-rest` |
| Tab | Ring on the gallery heading, as in session 2 | (152,31)–(1189,74) | `d3-01-tab-heading` |
| Tab, Tab | Ring on **Open fixture details** | (339,151)–(524,186) | `d3-02-tab-opener` |
| **Enter** | **The dialog opens.** Focus and ring are on its heading. The whole background, including the tabs and table, renders disabled. The log has no new line containing "exception" | (387,247)–(978,281) | `d3-03-enter-dialog-open` |
| Tab ×3 | Details text, **Handle Escape here**, **Close details** | (387,304)–(978,372); (387,387)–(970,422); (387,477)–(970,512) | `d3-04`–`d3-06` |
| Tab | Wraps to the dialog heading | (387,247)–(978,281) | `d3-07-tab-wrap-heading` |
| Escape on the heading | The dialog closes. Focus and ring return to the opener. **Background Back actions: 0** | (339,151)–(524,186) | `d3-08-escape-closed-opener` |
| **Enter again** | The dialog reopens from the keyboard with the heading focused | (387,247)–(978,281) | `d3-09-reopen-heading` |
| Shift+Tab | Wraps backwards to **Close details** | (387,477)–(970,512) | `d3-10-shifttab-close` |
| Shift+Tab, Escape | Escape on **Handle Escape here** is consumed. "Escapes handled here: 1", and the dialog stays open | (387,387)–(970,422) | `d3-11-escape-handled-here` |
| Tab, Escape | Escape on **Close details** closes the dialog. Focus returns to the opener, Back still 0 | (339,151)–(524,186) | `d3-12-escape-close-opener` |
| Escape | With the dialog closed, one Escape adds one Back (0 → 1) | (339,151)–(524,186) | `d3-13-escape-back-1` |
| Leave Play Mode | Console: the five *NoSubscription* errors, 0 warnings | — | `console-after-play` |

The PR's checklist asked for the dialog to open with its heading focused, no new exception, Tab wrapping inside,
and Escape restoring focus to the opener with Background Back unchanged. All four hold, on two separate keyboard
opens. The whole interactive Editor log contains no exception header (`interactive-editor-log.txt.xz`).

**Not covered here.** The owner's physical-key Escape check passed in session 2 on a mouse-opened dialog. This run
used computer-use keys, not a person's keyboard. No controller was attached, so the controller Cancel check was not
run. This run did not repeat the session 2 colour, reflow or 1920×1080 captures. The fix changes when the outline
host is removed, not the theme or layout.

## Files

| File | What it is |
| --- | --- |
| `source-identity.txt` | Commit and tree hashes, worktree layout, run order, UTC times, exit codes, porcelain counts |
| `compile.txt` | Compile result and the three warnings |
| `test-summary.txt` | Per-test results from both NUnit XML files |
| `compile-editor-log.txt.xz` | Compile run Editor log |
| `editmode-gfx-results.xml.xz`, `editmode-gfx-editor-log.txt.xz` | Assembly run with Direct3D 11 |
| `explicit-results.xml.xz`, `explicit-editor-log.txt.xz` | `PlayerCompilationExcludesTheGallery` alone |
| `interactive-editor-log.txt.xz` | Editor log for the Play Mode step |
| `captures/d3-*.png` | The Play Mode step at 1366×768, 1× |
| `captures/console-after-play.png` | Console after leaving Play Mode |
| `tool-run-d3-64f8600c.sh.txt` | The batch runner |
| `tool-grab.ps1.txt`, `tool-snapd3.ps1.txt`, `tool-pix.ps1.txt` | Viewport capture and ring-box report |
| `tool-winpos.ps1.txt` | Sized the Editor window so that the Game view showed 1366×768 at 1× |
