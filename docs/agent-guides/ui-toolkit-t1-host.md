# UI Toolkit T1 component gallery

Created November 30, 2026. This guide records the provisional theme, contrast measurements, and the
pinned-host checks for the T1 component gallery. The phase exit is a gallery capture on the pinned
host and a recorded contrast table. [T1 phase and PM-2 fallback](../tracking/ui-toolkit-presentation-design.md#4-phase-plan)

## Theme and component ownership

Apply `UiTheme` and `src/ui-toolkit/Components.uss` at the root of each UI Toolkit screen. Unity
imports the assembly and styles through `Assets/Scripts/ui-toolkit/`. The assembly in
`src/ui-toolkit-gallery/` compiles with `UNITY_EDITOR` and the gallery scene is outside player Build Settings.
`Components.uss` imports `Tokens.uss`, which owns palette, type, spacing and control dimensions.
Its provisional palette comes from [S0 Gate H v0.2](../design/s0-high-fidelity/prototype.css). The large-text
class replaces the four type sizes with their 200% equivalents and stacks the table fields with repeated
column labels. The provisional gallery inherits Unity's default runtime font. Adopt the Q4 typeface through the
theme once its assets and fallback chain are approved.

This is the T1 application decision for [F3-003](../design/ux-shared-system.md#15-findings-and-dependencies).
The UI Toolkit rendering layer applies the selected palette, font and scale. The client supplies the
scale setting and localized content to bindings. Button and tab callbacks report UI interactions, while
screen view models and public command paths remain the owners of game data and decisions.

## Measured token contrast

Ratios below use WCAG sRGB relative luminance for the exact foreground and background values in
`Tokens.uss`. T1 uses a 4.5:1 floor for all text, including disabled copy, and a 3:1 floor for focus and
the key component boundaries shown here. Text scale leaves foreground and background tokens identical.
Rendered appearance and glyph coverage at each size are part of the pinned-host capture.

| Use | Foreground / background token roles | 100% | 200% |
| --- | --- | ---: | ---: |
| Screen text | Text / canvas | 17.11:1 | 17.11:1 |
| Card, dialog, and even table row text | Text / surface | 14.76:1 | 14.76:1 |
| Striped table row text | Text / stripe | 15.78:1 | 15.78:1 |
| Secondary button and unselected tab | Text / raised | 12.69:1 | 12.69:1 |
| Secondary button and unselected tab, hover | Text / hover | 10.39:1 | 10.39:1 |
| Secondary button and unselected tab, press | Text / pressed | 8.09:1 | 8.09:1 |
| Card and even row secondary text | Secondary / surface | 9.87:1 | 9.87:1 |
| Striped row stacked field labels | Secondary / stripe | 10.56:1 | 10.56:1 |
| Table headings, statistic captions, neutral chips | Secondary / raised | 8.49:1 | 8.49:1 |
| Disabled action and status | Secondary / inset | 10.77:1 | 10.77:1 |
| Primary action | Primary text / primary | 7.70:1 | 7.70:1 |
| Primary action, hover | Primary text / primary hover | 10.49:1 | 10.49:1 |
| Primary action, press | Primary text / pressed | 8.85:1 | 8.85:1 |
| Statistic values and selected tab | Accent / raised | 8.89:1 | 8.89:1 |
| Selected tab, hover | Accent / hover | 7.28:1 | 7.28:1 |
| Selected tab, press | Accent / pressed | 5.67:1 | 5.67:1 |
| Success chip | Success / raised | 8.31:1 | 8.31:1 |
| Error chip | Error / raised | 6.86:1 | 6.86:1 |
| Keyboard indicator against screen, card, and stripe | Focus / canvas, surface, stripe | 12.05 / 10.40 / 11.12 | 12.05 / 10.40 / 11.12 |
| Keyboard indicator against secondary button states | Focus / raised, hover, pressed | 8.94 / 7.32 / 5.70 | 8.94 / 7.32 / 5.70 |
| Keyboard indicator against primary button states | Focus / primary, primary hover, pressed | 4.95 / 6.75 / 5.70 | 4.95 / 6.75 / 5.70 |
| Card, button, and track outlines against surrounding surfaces | Line / canvas, surface, inset | 4.16 / 3.59 / 3.92 | 4.16 / 3.59 / 3.92 |
| Attribute fill against its track | Accent / inset | 11.28:1 | 11.28:1 |

Selected tabs also use a thicker lower edge, chips name their state, the attribute bar shows a numeric
value, and the disabled example names its state. The keyboard cue adds an inset outline while leaving
the existing component border visible. The outline contrasts against the control or reading-region
background. This lets the selected tab show both its selection underline and its keyboard focus.
Reading headings use 12px padding. Focusable table rows use 8px plus their cell padding. [Shared contrast rules](../design/ux-shared-system.md#10-contrastcolorblindcolor-independent-semantics)

## Pinned-host procedure

**T1 host sessions used: 2 of 2.** The count covers every T1 candidate, including the unused rewrite
`6bd478d2` (its branch was deleted on December 18, 2026) and any T1 host session documented elsewhere ([presentation design §4.1 rule 4](../tracking/ui-toolkit-presentation-design.md#41-pm-2-dependency-and-fallbacks)).
Session 1 ran steps 1–5 on December 18, 2026 at `946767d5` ([receipt](../tracking/evidence/host-t1-946767d5-20261218/README.md)).
It found D1 (each keyboard-focused button and label collapsed), D2 (the gallery Back probe counted one Escape
twice) and a failing `DialogTrapsFocusAndRestoresTheOpener`.
Session 2 ran steps 1–5 on December 20, 2026 at `80bfac6c`, after PR #590 ([receipt](../tracking/evidence/host-t1-80bfac6c-20261220/README.md)).
D1 and D2 are fixed. The contrast table now holds for every state it lists, including the selected tab under hover and press.
The owner's physical-key Escape check passes. The exit is still not met. Opening **Fixture details** from the
keyboard throws `ArgumentOutOfRangeException` at `UiDialog.cs:87`, leaves the dialog hidden and the background
part-disabled (D3), and `DialogTrapsFocusAndRestoresTheOpener` fails with the same exception. Under rule 4 the
PM-2 career lane is released to UGUI (step 6), and T1 continues off the PM-2 path. The D3 fix was validated on
the host on December 20, 2026 at `64f8600c` (PR #593): EditMode 8 of 8, and the keyboard-opened dialog works in
Play Mode ([receipt](../tracking/evidence/host-d3-64f8600c-20261220/README.md)). That run was T1 work outside the
PM-2 path.
For any later host run, validate the head of `main` that carries the fix. Both sessions validated the former
branch `codex/ui-toolkit-t1` (merged in PR #594, then deleted) after its merge of main `0af83dd2`, not the
December 1 commit `984e481f`. Use Windows 11 and Unity **6000.4.9f1** (`f7258d6eebbe`)
with the [standard checkout setup](../../Assets/README.md). Record the commit, working tree state, Unity
version, session number, and result for each check. The scene is
`Assets/Scenes/ComponentGallery.unity`. Open it directly and enter Play Mode.

1. In session 1, import and compile, review the Console for new import or compile errors, and run
   `TacticalDirector.UiToolkit.Tests` in the EditMode Test Runner. In batch mode, use `-runTests
   -testPlatform EditMode -assemblyNames TacticalDirector.UiToolkit.Tests` and keep the XML and Editor
   log. Rerun any window-layout inconclusive result in the interactive Test Runner in the same session.
   The automatic `PlayerConfigurationExcludesTheGallery` test checks the configured assemblies
   and the enabled scene list. Also run the explicit `PlayerCompilationExcludesTheGallery` test individually in EditMode. It compiles
   Win64 player scripts and checks that the component library is emitted and the gallery is absent.
   Record its result with the other host checks.
2. Capture the Game view at **1366×768** and **1920×1080** at both **100%** and **200%**. Capture the
   table and dialog as needed to show the stacked labels, long names, disabled action, accented glyphs,
   focus, and the readability of every contrast-table state. Check header and column alignment at
   100% and the repeated per-row headings at 200%. Keep the full viewport geometry in the evidence.
   The gallery theme imports Unity's default runtime theme, whose button rules can outrank the
   component selectors. Sample the rendered colours of a secondary and a primary button at rest, on
   hover, while pressed and after a mouse click, and of the disabled action and the selected tab, and
   compare them with the tokens in the contrast table. Record any state where Unity's colour or focus
   border appears; the contrast table holds only for the colours actually rendered.
3. With the Game view focused and no control clicked, Tab to the heading and confirm one keyboard
   indicator. Tab and Shift+Tab through the screen in both directions. Verify that the outline moves
   without shrinking headings, buttons or tabs. Click the text-size control and
   activate it with Enter in separate checks. Each gesture should change the scale once, with a visible
   indicator for keyboard input. Check that focus stays visible as layout changes. Reach the bottom
   action and verify arrow and Page Up/Down scrolling from a reading stop.
4. Use the arrow keys, Home, and End on the tab group. Focus should move without committing a selection
   until Enter. Leave the group without committing a selection, then use Tab or Shift+Tab to re-enter
   on the selected tab. Verify its selection underline remains visible alongside the focus outline.
   While focused on **Make this action unavailable**, press Enter and confirm that focus
   recovers to the heading. The EditMode suite also checks hidden and removed controls.
5. With the Game view focused, open **Fixture details** by keyboard. Tab to **Handle Escape here** and
   tap physical Escape once. The dialog should stay open, focus should stay on that control, and
   **Escapes handled here** should read 1. Tab to **Close details** and tap Escape once. The dialog
   should close, focus should return to the opener, and **Background Back actions** should still read
   0. With the dialog closed, tap Escape twice separately. Verify that **Background Back actions**
   advances from 0 to 1 on the first tap and from 1 to 2 on the second. Also check
   Tab and Shift+Tab wrapping, the close button, and clicks on the scrim. If a controller is
   connected, reopen the dialog and press Cancel. It should close and restore focus without
   incrementing the Back counter. Record both counters and inspect the Console.
6. Use session 2 only for any remaining receipt or a focused rerun after a fix. If the gallery capture
   and contrast record are incomplete after session 2, record the PM-2 career-lane release to UGUI
   through acceptance. [Two-session rule](../tracking/ui-toolkit-presentation-design.md#41-pm-2-dependency-and-fallbacks)


## T3 compound controls

A text field or list can put Unity focus on an internal element. In T3, identify the outer focus
surface for each compound control and draw the outline there while Unity retains focus on the inner
element. Verify text editing, list scrolling, and focus recovery at both text sizes.
