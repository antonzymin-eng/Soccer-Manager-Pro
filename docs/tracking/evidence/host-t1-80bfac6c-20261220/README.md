# Pinned-host Unity validation — UI Toolkit T1, host session 2 (`80bfac6c`)

**Captured:** December 20, 2026, 22:50–22:53 UTC (batch) and December 20, 22:58 UTC to December 21, 01:31 UTC
(interactive). Every part falls on December 20, 2026 local time (host clock UTC−8), with no code change between
them.\
**Created:** December 20, 2026.\
**Purpose:** T1 host session 2 of 2 under [`ui-toolkit-t1-host.md`](../../../agent-guides/ui-toolkit-t1-host.md#pinned-host-procedure)
steps 1–5, the rerun after the session 1 fixes (PR #590). The phase exit is a gallery capture on the pinned host
and a recorded contrast table ([presentation design §4.1 rule 4](../../ui-toolkit-presentation-design.md#41-pm-2-dependency-and-fallbacks)).\
**Host:** the owner's Windows 11 machine with Unity 6000.4.9f1 (f7258d6eebbe), Direct3D 11, a 1920×1080 display
at 100% Windows scaling. This is the certified host.\
**Source:** `codex/ui-toolkit-t1` at `80bfac6cbf9493a57a73c60033ff33fd10a351a7`, the merge of PR #590
(`96df263b`) onto the session 1 receipt merge `65b120c5`. `src` tree `c7207c8d144b048efd6260c091e40d111dc339d7`.
The run used a detached worktree with an empty `Library` and `Assets/Scripts` as a junction to its own `src`.
`git status --porcelain` was empty after every run and after the interactive Editor closed. `source-identity.txt`
gives the tree hashes, run order, times and exit codes.\
**Integrity:** `SHA256SUMS` covers every other file in this directory and is verified by
`tools/dotnet-ci/check_evidence_manifests.py`. The PNG captures are stored through Git LFS by the repository's
`*.png` rule.\
**Redaction:** Unity logs and NUnit XML have the worktree, log directory and home paths replaced with
`<worktree>`, `<log-dir>` and `<home>`. Licensing, machine-identifier and player-connection/LAN lines are dropped.
They are stored LF-normalised and `xz`-compressed. The helper scripts (`tool-*.txt`) have the same paths replaced,
plus `<scratch>` and `<captures>` for the helper and capture folders.

## Result: exit not met after both sessions; the PM-2 career lane is released to UGUI

| Area | Result |
| --- | --- |
| Compile, empty `Library` | PASS: exit 0, **0 `error CS`**, only the three known warnings (`compile.txt`) |
| `TacticalDirector.UiToolkit.Tests`, Direct3D 11 | **7 passed / 1 failed** (`test-summary.txt`). `DialogTrapsFocusAndRestoresTheOpener` now fails with an exception (D3) |
| `PlayerConfigurationExcludesTheGallery`, `PlayerCompilationExcludesTheGallery` (`[Explicit]`, also run alone) | PASS, PASS |
| Rendered colours against the contrast table | **PASS for every state in the table**, including the selected and unselected tabs under hover and press, which session 1 left pending |
| Captures at 1366×768 and 1920×1080, 100% and 200% | Taken; layout, stacking and glyphs PASS |
| D1 (focused text controls collapse) | **Fixed.** A focused heading changes only the ring pixels |
| D2 (gallery Back counts one Escape twice) | **Fixed.** One Back per Escape, with the owner's physical keys and with computer-use input |
| Step 5 physical-key Escape check | **PASS** (owner, physical keyboard), with the dialog opened by mouse |
| Opening **Fixture details** from the keyboard | **FAIL (D3)**: `ArgumentOutOfRangeException` at `UiDialog.cs:87`; the dialog does not appear and the background is left part-disabled |

The contrast table is now confirmed for every state it lists, so that half of the exit is met. The gallery capture
cannot stand as the exit while the dialog component cannot be opened from the keyboard and its EditMode test
fails. This was the second of the two T1 host sessions. Under rule 4 the PM-2 career lane therefore proceeds in
UGUI, while T1 continues off the PM-2 path. Under rule 5 the lane stays released through PM-2 acceptance. Guide
step 6 records that release through acceptance. The owner accepts it by merging the pull request that adds this
receipt. The T1 owner can validate the D3 fix separately on a new commit. That validation no longer gates PM-2.

## Step 1 — compile and EditMode (batch)

`run-t1-80bfac6c.sh` (`tool-run-t1-80bfac6c.sh.txt`) refuses to start unless HEAD is `80bfac6c`, the tree is clean,
`Library` is empty and the LFS-tracked `td_mxcsr.dll` is real. Unlike session 1, both test runs had a graphics
device (Direct3D 11). The `-nographics` assembly run was dropped, because five of its tests need an Editor window.

- **Assembly run:** 7 passed / 1 failed.
- **`PlayerCompilationExcludesTheGallery`:** passes inside the assembly run (21.45 s) and alone (4.64 s).
- **`DialogTrapsFocusAndRestoresTheOpener`:** fails after 2.03 s. It no longer fails on its assertion. It now throws
  `System.ArgumentOutOfRangeException` from `VisualElement.PropagateEnabledToChildren`, called from
  `UiDialog.Open` → `_background.SetEnabled(false)` (`UiDialog.cs:87`), at `UiComponentTests.cs:278`. Step 5 reproduces
  the same exception in Play Mode (D3 below).

The sparse-checkout pattern meant to leave out `docs/tracking/evidence/` was rewritten by Git Bash path conversion
when it was set, so it excluded nothing (`source-identity.txt`). Unity does not import `docs/`, and the tree hashes
are the committed ones, so the run is unaffected.

## Step 2 — captures and rendered colours

The Game view was set to **Play Maximized**. Its *Low Resolution Aspect Ratios* option was on. At 100% Windows
scaling it has no effect. The viewport was captured from the screen as lossless PNG (`tool-grab.ps1.txt`,
`tool-snap.ps1.txt`, `tool-snap19.ps1.txt`).

- **1366×768:** shown at 1×, so the captures are pixel-exact.
- **1920×1080:** shown at the Game view's 0.72× display scale, as in session 1. UI Toolkit still lays it out at
  1920×1080, but the image is downsampled.

Colours were sampled at 1× as the dominant colours inside each control's rectangle (`tool-sample.ps1.txt`).
Hover and press were held with the pointer. For a press, the button was released off the control, and nothing
activated.

| State | Rendered | Token | Match | Captures |
| --- | --- | --- | --- | --- |
| Canvas | `#061320` | canvas | exact | `1366-100-01` |
| Card, even table row, dialog surface | `#0b2138` | surface `#0b2238` | green −1 | `1366-100-01`, `1366-200-03`, `1366-200-05` |
| Striped row | `#081c2e` | stripe | exact | `1366-200-03` |
| Secondary button: rest, hover, pressed | `#0d2e4c`, `#113c62`, `#164d79` | raised, hover, pressed | exact | `1366-100-01`, `03`, `07` |
| Secondary button after a mouse click | `#0d2e4c`, border `#607995`, no focus colour | raised, line | exact | `1366-200-01` |
| Primary button: rest, hover, pressed | `#115590`, `#0d416f`, `#164d79` | primary `#125590`, primary hover, pressed | red −1 at rest | `1366-100-01`, `04`, `08` |
| **Selected tab: rest, hover, pressed** | `#0d2e4c`, `#113c62`, `#164d79`, text `#f0cc4a` | raised, hover, pressed; accent | exact | `1366-100-01`, `05`, `09` |
| **Unselected tab: rest, hover, pressed** | `#0d2e4c`, `#113c62`, `#164d79`, text `#f2f6ee` | raised, hover, pressed; text | exact | `1366-100-01`, `06`, `10` |
| Disabled action | `#071a2b`, text `#bdccdc` | inset, secondary | exact | `1366-100-01` |
| Success chip, statistic value, attribute fill and track | `#2ee572`, `#f0cc4a` on `#0d2e4c`; track `#071a2b` | success, accent on raised; inset | exact | `1366-100-01` |
| Keyboard ring | `#9ed6ff` | focus | exact | `k-01` onward |

The new rows close session 1's pending states. The selected tab renders accent text on the hover and pressed
tokens, so Accent / hover (7.28:1) and Accent / pressed (5.67:1) hold as recorded. No Unity default-theme colour or
default focus border appeared in any sampled state. The two 1/255 deviations are the same as in session 1, and
their ratios are equal to or above the table.

Layout:

- At 100%, table headings line up with their columns at both resolutions (`1366-100-02`, `1920-100-01`).
- At 200%, the table stacks with headings repeated per row, and the long club name wraps (`1366-200-02`–`04`,
  `1920-200-01`–`03`). The dialog wraps its copy at 200% (`1366-200-05`).
- `Ł ó ź ã Ž Å É` render in the table and dialog.
- While the dialog is open, the controls behind the scrim render disabled (`d-04`).

## Steps 3–5 — keyboard, tab group and dialog

Except for the owner's step 5 check, keys and clicks came from Claude's computer-use tool as OS-level input. The
step 5 Escape check used the owner's physical keyboard. No controller was attached, so the controller Cancel check
was not run.

| Check | Result | Captures |
| --- | --- | --- |
| First Tab with nothing clicked reaches the heading with one indicator; nothing but the ring changes (pixel diff against `k-00` confined to the ring box) | PASS | `k-00`, `k-01` |
| Tab order: heading, Text size, Open fixture details, disabled action skipped, Make this action unavailable, selected tab, five table rows, Back to gallery heading, wrap to the heading | PASS; every control keeps its size | `k-01`–`k-12` |
| Shift+Tab in reverse, including the wrap | PASS | `k-13`–`k-22` |
| Text size by one click: 100% → 200% once; no ring after the click | PASS | `1366-200-01` |
| Text size by Enter: once each way, with the ring following the resized control | PASS | `k-23`, `k-24` |
| Down, Page Down, Page Up, Up from a focused table row: the page scrolls, focus stays on the row | PASS | `k-25`–`k-29` |
| Tab group Right, End, Home and Left (wrapping from the first tab) move focus without committing ("Showing: Squad" kept) | PASS | `k-30`–`k-32`, `k-37`, `k-38` |
| Enter commits the focused tab ("Showing: Club information") | PASS | `k-39` |
| Leave the group uncommitted; Shift+Tab re-enters on the selected tab, which keeps its 5 px accent lower edge alongside the ring | PASS | `k-33`, `k-34` |
| Enter on Make this action unavailable: the action disables, focus recovers to the heading | PASS | `k-35`, `k-36` |
| **Fixture details opened by keyboard** (Enter on the opener) | **FAIL (D3)** | `d-00`, `d-01` |
| Fixture details opened by mouse; focus starts on the dialog heading | PASS | `d-04` |
| Tab and Shift+Tab wrap inside the dialog: heading, details, Handle Escape here, Close details | PASS | `d-05`–`d-09` |
| Click on the scrim: the dialog stays open and keeps focus | PASS | `d-10`, `d-11` |
| Close details by mouse: closes, Back unchanged | PASS (see the pointer note below) | `d-12` |
| **Owner, physical keys:** Escape on Handle Escape here keeps the dialog open with "Escapes handled here: 1"; Escape on Close details closes it with Back unchanged; two Escapes with the dialog closed add one Back each | **PASS** | `e-01` |
| Console during Play Mode | 0 warnings. Each Play Mode entry logs five *"NoSubscription"* errors from the Unity AI package. The only project errors are the three D3 exceptions | `console-after-play`, `interactive-editor-log.txt.xz` |

**The owner's check.** The first attempt did not test Escape. The log shows the D3 exception at 01:16:50 and
01:17:00 UTC, so the dialog had been opened from the keyboard and never appeared. Before that, the owner had
closed the mouse-opened dialog left for the check with a click. After the first attempt Back read 5. The owner
reopened the dialog by mouse and repeated the four presses, and reported every number as expected. The gallery then read
**Background Back actions: 7** (5, unchanged when Escape closed the dialog, then 6 and 7). The log had no new
exception (`e-01`). This is the guide's physical-key check for both the dialog Escape handling and the D2 fix.

### D3: opening the dialog from the keyboard throws

Pressing Enter on **Open fixture details** while it shows the keyboard ring throws at `UiDialog.cs:87`:

```
ArgumentOutOfRangeException: Index was out of range.
  at List`1.get_Item
  at VisualElement.PropagateEnabledToChildren   (8 levels)
  at VisualElement.SetEnabled
  at UiDialog.Open (UiDialog.cs:87)
  at GalleryView ... AddActions (GalleryView.cs:53)
  at Button.OnNavigationSubmit
```

The exception leaves `Open` before `_overlay.style.display = Flex`, so the dialog stays hidden. `IsOpen` is
already true, and the background is disabled only up to the point where propagation stopped. The action row
renders disabled, while the tabs and table stay enabled. Tab then moves into the background (`d-02`), so there
is no focus trap. One Escape runs `Close`, re-enables the background and returns focus to the opener with Back
unchanged (`d-03`). Opening by mouse, with no keyboard ring on screen, works every time (`d-04`, `1366-200-05`).

Suspected cause, consistent with the trace and with the difference between keyboard and mouse but not verified
in code: `SetEnabled(false)` disables the focused opener during propagation, and the opener loses focus.
`UiKeyboardScope.OnFocusOut` then calls `SetIndicator(null)`, which runs `_ringHost.RemoveFromHierarchy()`. PR #590
places `_ringHost` as a sibling of the focused control, in the parent whose children Unity is iterating. That
removal shrinks the list during the loop. The fix belongs with the T1 owner. For example, hide the ring host
instead of removing it while focus is changing, or defer the removal.

### Other observations

- **A 1–2 px width change on first interaction.** At Play Mode entry the action buttons measure 1–2 px wider than after the
  first hover or focus on them (`k-00` against `k-02`; `1366-100-01` against `1366-100-03`), and they keep the
  narrower width afterwards. The change is not tied to focus: it first appeared on a mouse hover, and the
  narrower width persists after focus leaves. No control collapses. Session 1's captures were not checked for it.
- **Pointer position with jumped clicks.** Twice, a click whose pointer jumped in from outside the window acted on
  the control under the pointer's previous in-window position: the scrim the first time, then Text size. A first
  click on Close details had no effect (`d-12`). A later attempt to open the dialog at 200% toggled Text size
  instead. With a hover before each click, every later click acted on its target, including the reproduction
  attempts. This looks like a property of the injected input, not of the gallery, and a person moving a mouse
  does not produce it.

## Files

| File | What it is |
| --- | --- |
| `source-identity.txt` | Commit and tree hashes, worktree layout, run order, UTC times, exit codes, porcelain counts |
| `compile.txt` | Compile result and the three warnings |
| `test-summary.txt` | Per-test results from both NUnit XML files |
| `compile-editor-log.txt.xz` | Compile run Editor log |
| `editmode-gfx-results.xml.xz`, `editmode-gfx-editor-log.txt.xz` | Assembly run with Direct3D 11 |
| `explicit-results.xml.xz`, `explicit-editor-log.txt.xz` | `PlayerCompilationExcludesTheGallery` alone |
| `interactive-editor-log.txt.xz` | Editor log for the steps 2–5 session, including the three D3 exceptions |
| `captures/1366-*.png` | 1366×768 at 1×: colours, hover and press states (`1366-100-*`), 200% pages and the dialog (`1366-200-*`) |
| `captures/1920-*.png` | 1920×1080 at the 0.72× display scale |
| `captures/k-*.png` | Keyboard steps 3–4 (`k-00` is the resting state used for pixel diffs) |
| `captures/d-*.png` | Dialog steps: D3 (`d-00`–`d-03`), then the mouse-opened dialog |
| `captures/e-01-after-owner-escape.png` | Gallery after the owner's physical-key check |
| `captures/console-after-play.png` | Console after leaving Play Mode |
| `tool-run-t1-80bfac6c.sh.txt` | The batch runner (step 1) |
| `tool-grab.ps1.txt`, `tool-snap.ps1.txt`, `tool-snap19.ps1.txt`, `tool-kstep.ps1.txt` | Screen capture of the viewport at each resolution; capture plus focus-ring and button-edge report |
| `tool-pix.ps1.txt`, `tool-sample.ps1.txt`, `tool-diff.ps1.txt` | Pixel sampler, dominant colours per rectangle, pixel diff between two captures |
| `tool-winpos.ps1.txt` | Moved the Editor window so that no other window covered the viewport |
