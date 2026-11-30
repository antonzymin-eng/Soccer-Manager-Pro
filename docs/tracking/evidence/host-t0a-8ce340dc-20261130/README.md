# Pinned-host receipts — UI Toolkit T0a, host session 2 (`8ce340dc`)

**Captured:** November 30, 2026, 18:09–18:37 UTC.\
**Created:** November 30, 2026.\
**Purpose:** The host receipts T0a's exit requires ([design supplement §4](../../ui-toolkit-presentation-design.md#4-proposed-phases-not-approved)):
runtime coexistence, keyboard focus across both UI systems, 200% text scale, fonts, and what EditMode tests can check.
The written go/no-go is in [design supplement §4.2](../../ui-toolkit-presentation-design.md#42-t0a-result--november-30-2026).\
**Host:** the owner's Windows 11 machine, Unity 6000.4.9f1 (f7258d6eebbe), Mono. This is the certified host. This
was T0a host session 2 of the two §4.1 rule 3 allows; session 1 (November 23) compiled the spike after a CS0118 fix
and passed its three EditMode tests.\
**Source:** `8ce340dc`, a local merge (not pushed) of the spike `b9c17075` (`origin/codex/ui-toolkit-t0a`) with main
`ce6e0638`. Its `src` tree equals main's, so the S0 screens measured are the current ones. `source-identity.txt`
gives the trees, times and exit codes.\
**Integrity:** `SHA256SUMS` covers every other file in this directory and is verified by
`tools/dotnet-ci/check_evidence_manifests.py`.

## Result

| Receipt item | Result |
| --- | --- |
| Import and compile | Empty `Library`: 0 `error CS`, 76 `TacticalDirector.*` assemblies (75 + the spike tests), no diagnostic naming the spike's UXML, USS, TSS or C#. Three AI Assistant package files failed to import under the deep scratch path; they are unrelated to the spike (`compile.txt`). |
| EditMode | `TacticalDirector.UiToolkitSpike.Tests` 3 passed / 0 failed in batch mode (`editmode-results.xml`, `preflight-receipt.json`): UXML/USS/TSS load and detached clone structure; synthetic Tab and Shift+Tab in an Editor panel; computed styles and reflow at 200%. Everything below needs a running player or Play Mode. |
| Runtime coexistence | The rail and the S0 canvas render together on Main Menu and Match View. Pointer routing holds: a click on a rail button reaches only the rail (1 activation, no UGUI click); clicks on uncovered UGUI controls reach only UGUI (1 `onClick` each); Match View Pause and pitch-marker clicks behave the same with and without the rail (`matchbaseline`). At 1366×768 the rail covers the right edge of the S0 panels. |
| Focus parity, stock S0 | **Fails.** F8 puts Toolkit focus on the rail, and on the next frame S0's `LateUpdate` focus recovery selects the screen heading again (2 of 2 attempts). The two systems cannot share focus without a change to S0. |
| Focus parity, isolated (S0 and shell paused while the rail owns focus) | **Passes.** Tab and Shift+Tab visit the four rail stops in UXML order and wrap, including the focusable text block; Enter activates once; the return button and F8 restore S0's previous selection; S0 Tab and Shift+Tab work after return and after detaching. Tab never crosses between the systems by itself. While the rail has focus, S0's frozen focus ring stays lit, so two indicators show. Pausing the shell also stops the live match refresh. |
| Further S0 behaviours (`extras`) | Arrow keys reach the rail as `KeyDown`; native Down moved focus once (later presses fell inside `StandaloneInputModule`'s 10-per-second limit). Escape arrives as `KeyDown`. A mouse click moves the `:focus` style to the clicked control (S0 shows its ring only after keyboard use). Disabling or hiding the focused control leaves Toolkit with no focus at all. |
| Scale | At 1366×768 and 1920×1080, 100%, 200% via USS variables and 200% panel scale all reflow with no clipped text (`MeasureTextSize` against each box), and every control is reached by Tab and shown fully in view. PageUp/PageDown scroll the region. One defect: changing scale while the region is scrolled leaves the focused control out of view; a `GeometryChangedEvent` → `ScrollTo(focused)` handler fixes it (`extras` pass 1). |
| Font | A runtime SDF `FontAsset` built from Unity's `LegacyRuntime.ttf` (dynamic, 1024×1024 atlas) had every probe glyph (Å, Ł, ź, ã, Ž, digits) and rendered them at 100% and 200% (screenshots). The Q4 fonts were not tested: no font files are in the repository. |

## Method and its limits

The spike's probe is Editor-only (`Assets/Editor/`, Tools menu) and the Unity MCP tools did not load, so the owner's
open Editor was not used. Instead `t0a-player-probe.cs.txt` ports the probe's rail to a runtime driver (same UXML, USS
and TSS, loaded from `Resources`; same F8/F9/F10 handling and handoff logic) and scripts each scenario in a Win64
player built from `8ce340dc` in batch mode. All nine scenario runs used one build.

Input is not a person at a keyboard. Keys are posted to the player's own window as `WM_KEYDOWN`/`WM_KEYUP`, which Unity
reads through the same window-message path as a physical key; the probe logs what the legacy Input Manager saw
(`keysSeen`) and what UI Toolkit delivered (`TK KeyDown`, `TK NavigationMove`) as positive controls. Unity reads
modifier state globally, so Shift is sent with `SendInput`. Pointer clicks move the real cursor over the player's
own window and post the button messages there. The S0 baseline (3 Main Menu stops, forward and backward wrap, one
activation on Enter) is the reference each comparison is read against.

## Receipt correction

The T0b review found a raw `<scratch>` redaction marker in the NUnit XML assembly `fullname`
attribute. Escaping that marker restores XML parsing. The three test identities and results match
`preflight-receipt.json`. The XML and this receipt note have updated SHA-256 entries.
[Resolved issue](../../open-issues-resolved.md#t0a-nunit-xml-redaction).

## Files

| File | What it is |
| --- | --- |
| `source-identity.txt` | Commits, trees, worktree, run times |
| `compile.txt` | Import and compile excerpt from the preflight log |
| `preflight-receipt.json`, `editmode-results.xml` | The spike's own preflight receipt and NUnit 3.5 XML, host paths redacted |
| `player-build.txt` | Player build result and the driver assembly's SHA-256 |
| `probe-<scenario>-<size>.txt` | One log per scenario run: every key and click, the state after it, and UI Toolkit's own event log |
| `screenshots/` | 17 PNG captures read from the backbuffer by the driver (the project has no ScreenCapture module) |
| `t0a-player-probe.cs.txt`, `run-probe.ps1.txt` | Scratch driver and launcher; never part of `src` and not committed elsewhere |

## Version History

| Version | Date | Notes |
| --- | --- | --- |
| 1.0 | November 30, 2026 | Created: T0a host session 2 receipts at `8ce340dc`. |
| 1.1 | November 30, 2026 | Escape the NUnit XML path redaction, match the JSON test results and update the manifest. |
