# Pinned-host Unity validation — UI Toolkit T1, host session 1 (`946767d5`)

**Captured:** December 19, 2026, 00:05–00:09 UTC (batch) and 03:25–04:41 UTC (interactive). Both parts fall on
December 18, 2026 local time, with no code change between them.\
**Created:** December 18, 2026.\
**Purpose:** T1 host session 1 of 2 under [`ui-toolkit-t1-host.md`](../../../agent-guides/ui-toolkit-t1-host.md#pinned-host-procedure)
steps 1–5. The phase exit is a gallery capture on the pinned host and a recorded contrast table
([presentation design §4.1 rule 4](../../ui-toolkit-presentation-design.md#41-pm-2-dependency-and-fallbacks)).\
**Host:** the owner's Windows 11 machine with Unity 6000.4.9f1 (f7258d6eebbe), Direct3D 11, a 1920×1080 display
at 100% Windows scaling. This is the certified host.\
**Source:** `codex/ui-toolkit-t1` at `946767d59921c458d812a1113b28afa725fe2d6c` (which contains main `0af83dd2`),
`src` tree `3ce20407fe9f5262779467328a6d18ce1fded4a3`. The run used a sparse detached worktree with an empty
`Library` and `Assets/Scripts` as a junction to its own `src`. `git status --porcelain` was empty after every
run and after the interactive Editor closed. `source-identity.txt` gives the tree hashes, run order, times and
exit codes.\
**Integrity:** `SHA256SUMS` covers every other file in this directory and is verified by
`tools/dotnet-ci/check_evidence_manifests.py`. The PNG captures are stored through Git LFS by the repository's
`*.png` rule.\
**Redaction:** Unity logs and NUnit XML have the worktree, log directory and home paths replaced with
`<worktree>`, `<log-dir>` and `<home>`. Licensing, machine-identifier and player-connection/LAN lines are dropped.
They are stored LF-normalised and `xz`-compressed. The helper scripts (`tool-*.txt`) have the same paths replaced.

## Result: exit not met; two defects for the T1 owner and one failing EditMode test

| Area | Result |
| --- | --- |
| Compile, empty `Library` | PASS: exit 0, **0 `error CS`**, only the three known warnings (`compile.txt`) |
| `TacticalDirector.UiToolkit.Tests`, Direct3D 11 | **7 passed / 1 failed** (`test-summary.txt`) |
| `PlayerConfigurationExcludesTheGallery`, `PlayerCompilationExcludesTheGallery` (`[Explicit]`, run alone) | PASS, PASS |
| Rendered colours against the contrast table | PASS for every sampled state. Selected-tab hover and press were not rendered: **pending for session 2** |
| Captures at 1366×768 and 1920×1080, 100% and 200% | Taken; layout, stacking and glyphs PASS |
| Keyboard order, activation, scrolling, tab group, dialog Escape | Behaviour PASS with computer-use OS input, except the gallery Back probe (D2). The guide's physical-key Escape check is **pending for session 2** |
| Keyboard focus appearance | **FAIL (D1)**: every focused button and label collapses |

The rendered samples confirm the recorded contrast table for the states measured. The gallery capture cannot serve as the exit while D1 stands:
the keyboard states it would show are broken. Session 2 is left for the rerun after the fixes.

## Step 1 — compile and EditMode (batch)

`run-t1-946767d5.sh` (`tool-run-t1-946767d5.sh.txt`) refuses to start unless HEAD is `946767d5`, the tree is clean,
`Library` is empty and the LFS-tracked `td_mxcsr.dll` is real.

- **`-nographics`:** 3 passed / 5 failed. All five failures are *"No graphic device is available to initialize the
  view"*. Those tests open an Editor window, which batch mode without a graphics device cannot create. This says
  nothing about T1.
- **With Direct3D 11:** 7 passed / 1 failed.
- **`PlayerCompilationExcludesTheGallery`:** passes both inside the assembly run (21.9 s) and alone (3.9 s). It
  compiles Win64 player scripts and checks that the component library is emitted and the gallery is absent.
- **`DialogTrapsFocusAndRestoresTheOpener`:** fails 3 of 3 (the assembly run plus two runs alone) at
  `UiComponentTests.cs:284`, *"Expected: True But was: False"* for `dialog.IsOpen`. The test sends a
  `NavigationCancelEvent` and then a `KeyDownEvent(Escape)` to **Close details**, which carries a
  propagation-stopping callback, and expects the dialog to stay open after one frame.

In step 5 the dialog handled the same gesture as expected: an Escape on the consuming control, sent as OS-level input
by Claude's computer-use tool (see steps 3–5), left the dialog open with focus in place. That does not settle this
failure. The captures show the outcome, not which of the two events arrived first, so they cannot tell whether the
Cancel-before-KeyDown order the test sends was exercised at all. The guide's physical-key check also remains
pending for session 2. The cause of the test failure is not established. One hypothesis, not verified: in an
Editor-window panel, Unity synthesizes a further `NavigationCancelEvent` from the test's KeyDown Escape. That cancel
would arrive without the pairing state `UiDialog.RememberEscape` sets and schedule the deferred close. Either way the
test or its harness needs work before it can lock the behaviour.

## Step 2 — captures and rendered colours

The Game view was set to **Play Maximized**, and the viewport was captured from the screen as lossless PNG
(`tool-grab.ps1.txt`).

- **1366×768:** shown at 1×, so the captures are pixel-exact.
- **1920×1080:** cannot be shown at 1× on a 1080-line display with the Editor around it. It was captured at the
  Game view's 0.72× display scale. UI Toolkit still lays it out at 1920×1080, but the image is downsampled.

Colours were sampled at 1×, taking the dominant colour inside each control's rectangle (`tool-pix.ps1.txt`).

| State | Rendered | Token | Match |
| --- | --- | --- | --- |
| Canvas | `#061320` | canvas `#061320` | exact |
| Card and even table row | `#0b2138` | surface `#0b2238` | green −1 |
| Striped row | `#081c2e` | stripe | exact |
| Secondary button: rest, hover, pressed | `#0d2e4c`, `#113c62`, `#164d79` | raised, hover, pressed | exact |
| Secondary button after a mouse click | `#0d2e4c`, no focus colour | raised | exact |
| Primary button: rest, hover, pressed | `#115590`, `#0d416f`, `#164d79` | primary `#125590`, primary hover, pressed | red −1 at rest; others exact |
| Primary button after a mouse click | `#115590`, no focus colour | primary | red −1 |
| Disabled action | background `#071a2b`, text `#bdccdc`, border `#607995` | inset, secondary, line | exact |
| Selected tab | text and border `#f0cc4a` on `#0d2e4c` | accent on raised | exact |
| Table header and neutral chip | `#0d2e4c` with `#bdccdc` | raised, secondary | exact |
| Text, line, primary text, keyboard ring | `#f2f6ee`, `#607995`, `#ffffff`, `#9ed6ff` | text, line, primary text, focus | exact |
| Success chip | text `#2ee572` on `#0d2e4c` | success on raised | exact |
| Error chip | text `#ff9a9e` on `#0d2e4c` | error on raised | exact |
| Statistic values | `#f0cc4a` on `#0d2e4c` | accent on raised | exact |
| Attribute bar: fill, track | `#f0cc4a`, `#071a2b` | accent, inset | exact |

The last four rows were sampled from capture `01` when PR #589 was reviewed, not during the session. No host
run was added.

Not rendered, so not confirmed:

- **Selected tab, hover and press** (Accent / hover 7.28, Accent / pressed 5.67). No capture shows the selected
  tab under the pointer or pressed. These are **pending for session 2**.
- **Unselected tab, hover and press** share the `.ui-button` `:hover` and `:active` rules that were sampled on the
  secondary buttons (`02`, `03`), but no tab was captured in those states. Capture them in session 2 as well.

No Unity default-theme colour or default focus border appeared in any sampled state. For the sampled states, recomputed with the two
1/255 deviations, every affected ratio is equal to or above the table: Text/surface 14.89 (table 14.76),
Secondary/surface 9.96 (9.87), Focus/surface 10.49 (10.40), Line/surface 3.62 (3.59), Primary text/primary 7.70
(7.70), Focus/primary 4.96 (4.95).

Layout:

- At 100%, table headings line up with their cell columns at both resolutions (captures `71`, `23`).
- At 200%, the table stacks with headings repeated per row, and the long club name wraps (`05`–`07`, `21`, `22`).
- `Ł ó ź ã Ž Å É` render in the table and dialog.
- The disabled example reads **Submit squad · unavailable** in italic.
- While the dialog is open, the controls behind the scrim render disabled (italic) (`11`).

## Steps 3–5 — keyboard, tab group and dialog

Keys and clicks came from Claude's computer-use tool as OS-level input injected into the Windows input queue. They
were not typed by a person on a physical keyboard, and they were not UI Toolkit `SendEvent` synthesis either, which
the EditMode suite already covers. Whether Unity orders the events from this input exactly as it would a physical key
was not measured. Every keyboard PASS below is therefore a PASS for this input method. The guide's step 5
physical-key Escape check is still owed in session 2. A controller was not
attached (Device Manager lists no game controller), so the controller Cancel check was not run.

| Check | Behaviour | Appearance | Captures |
| --- | --- | --- | --- |
| First Tab with nothing clicked reaches the heading with one indicator | PASS | **FAIL (D1)** | `30` |
| Tab order: heading, Text size, Open fixture details, the disabled action skipped, Make this action unavailable, selected tab, five table rows, Back to gallery heading, then wrap to the heading | PASS | FAIL (D1) on every text control; rows correct | `30`–`41` |
| Shift+Tab in reverse, including wrap | PASS | FAIL (D1) | `42`–`44` |
| Text size by one click: 100% to 200% once; no ring after the click | PASS | PASS | `04` |
| Text size by Enter: 100% to 200% once; focus kept through the relayout | PASS | FAIL (D1) | `45` |
| Down, Page Down, Page Up, Up from a focused table row | PASS: 77 px step, one page, returns exactly | rows correct | `46`–`50` |
| Tab group Right, End, Home, and Left wrapping from the first tab move focus without committing ("Showing: Squad" kept) | PASS | FAIL (D1) | `51`–`55c` |
| Enter commits the focused tab ("Showing: Fixtures") | PASS | — | `56` |
| Leave the group uncommitted; Shift+Tab re-enters on the selected tab | PASS | underline and outline both drawn on a collapsed control: FAIL (D1) | `57` |
| Enter on Make this action unavailable: the action disables, focus recovers to the heading | PASS | heading half scrolled off (D1) | `58`, `59` |
| Fixture details opened by keyboard; focus starts on the dialog heading | PASS | FAIL (D1) | `60`, `72` |
| Escape on Handle Escape here: dialog stays open, focus stays, "Escapes handled here: 1" | **PASS** | — | `62`, `63` |
| Escape on Close details: dialog closes, focus returns to the opener, "Background Back actions: 0" | **PASS** | — | `64`, `65` |
| Escape with the dialog closed increments Back | **FAIL (D2)**: +2 per tap, 0 → 2 → 4 | — | `66`–`67c` |
| Tab and Shift+Tab wrap inside the dialog | PASS | — | `68`, `69` |
| Close details by mouse and by Enter: closes, focus to the opener, Back unchanged | PASS | — | `13`, `70`, `70c` |
| Click on the scrim | Dialog stays open and nothing behind activates, as `UiDialog.OnBackdropPointerDown` intends | — | `12` |
| Console during Play Mode | 0 project errors and 0 warnings. Each Play Mode entry logs five *"NoSubscription"* errors from the Unity AI package (`generators.ai.unity.com`); none come from project code | — | `interactive-editor-log.txt.xz` |

### D1: the keyboard ring collapses the text control it marks

`UiKeyboardScope.SetIndicator` adds the ring with `focus.hierarchy.Add(_focusRing)`. Buttons and labels are text
elements. Once a text element has a child, layout stops measuring it as text, and it shrinks to its padding.

| Control | Effect while focused |
| --- | --- |
| Inline buttons | About 30 px wide, with the label wrapping one character per line over the neighbouring controls (`31`, `32`, `34`) |
| Page heading | 24 px tall (2 × 12 px reading padding), so the ring, inset 7 px, is a 10 px strip through the heading text (`30`) |
| Dialog heading and copy | Collapse the same way; the copy slides under **Handle Escape here** (`60`, `61`) |
| Full-width buttons | Keep their stretched width and 40 px minimum height, but the ring crosses the label (`40`, `62`) |
| Table rows | Unaffected, because they are containers (`35`–`39`) |

The collapse persists while focus stays: `31b` was taken 2 s after `31`. It recovers when focus leaves. Scrolling
a focused heading into view uses the collapsed height, which leaves the heading half off screen (`59`). The
EditMode window tests passed, so none of them asserts the focused control's laid-out size.

### D2: the gallery Back probe counts one Escape twice

`GalleryView.cs` lines 97–103 increment "Background Back actions" on both `NavigationCancelEvent` and
`KeyDownEvent(Escape)` at the root. One Escape tap from the computer-use tool delivered both. The dialog suppresses
both correctly: Back stayed 0 when Escape closed it. The probe should count one Back per gesture. Whatever
screen-level Back routing is built later must answer the same pairing question.

## Files

| File | What it is |
| --- | --- |
| `source-identity.txt` | Commit and tree hashes, worktree layout, run order, UTC times, exit codes, porcelain counts |
| `compile.txt` | Compile result and the three warnings |
| `test-summary.txt` | Per-test results from every NUnit XML |
| `compile-editor-log.txt.xz` | Compile run Editor log |
| `editmode-nographics-results.xml.xz`, `editmode-nographics-editor-log.txt.xz` | Assembly run without a graphics device |
| `explicit-results.xml.xz`, `explicit-editor-log.txt.xz` | `PlayerCompilationExcludesTheGallery` alone |
| `editmode-gfx-results.xml.xz`, `editmode-gfx-editor-log.txt.xz` | Assembly run with Direct3D 11 |
| `dialog-rerun1-*`, `dialog-rerun2-*` | `DialogTrapsFocusAndRestoresTheOpener` alone, twice |
| `interactive-editor-log.txt.xz` | Editor log for the steps 2–5 session |
| `captures/*.png` | Viewport captures. `01`–`13`: 1366×768 colour and dialog checks. `20`–`23`: 1920×1080 at 0.72× display. `30`–`72`: keyboard steps 3–5 at 1366×768. A `c` suffix marks a crop of the preceding capture |
| `tool-run-t1-946767d5.sh.txt` | The batch runner (step 1) |
| `tool-grab.ps1.txt`, `tool-snap.ps1.txt` | Screen capture of the viewport; capture plus focus-ring locator |
| `tool-pix.ps1.txt` | Pixel sampler: point colours, colour runs, dominant colours in a rectangle, focus-ring bounding box |
| `tool-winpos.ps1.txt` | Moved the Editor window so that no other window covered the viewport |
