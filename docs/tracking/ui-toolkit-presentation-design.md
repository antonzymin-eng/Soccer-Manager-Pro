# UI Toolkit presentation track — design supplement

Created November 20, 2026. Purpose: record owner decision D-16 (UI Toolkit for menus and management
screens) and lay out the questions, phases and governance changes needed before any migration code lands.
Version 0.16.
Status: **DRAFT design supplement.** D-16, Q1, Q5 and Q6 are owner decisions. T0a gave a
**Go for screens built wholly in UI Toolkit** (§4.2). The owner approved the T0b amendment text
on November 30, 2026 (§4.3), and the amendments landed in PR #571. T1 used both host sessions
(December 18 and 20, 2026) without meeting its exit, so under §4.1 rule 4 the PM-2 career lane proceeds
in UGUI (§4.4). T1 continues off the PM-2 path. T2–T5 are proposed.

Decision register: [roadmap §5.1, D-16](path-to-playable-roadmap.md) ·
Client plan: [interactive Unity client](interactive-unity-client-design.md) ·
UI contract: [#38 UI / Client Framework](../specs/ui-client-framework/) ·
UX authority: [`ux-detailed-plan.md`](../design/ux-detailed-plan.md) ·
Visual references: [`ui-mockups/`](../design/ui-mockups/README.md), [S0 H v0.2](../design/s0-high-fidelity/README.md)

## 1. Owner decision D-16 — November 20, 2026

Anton Zymin decided:

- **UI Toolkit** (UXML layout, USS style sheets) becomes the rendering technology for menus and
  management screens: Main Menu, New Career, Load Career, Career Home, the season screens and all later
  management screens.
- **UGUI stays** for the match pitch and effects-heavy match-day pieces. Both systems run in the same
  scene.

Reasons, as discussed:

1. The owner judged the current screens well below modern-game quality. They use legacy
   `UnityEngine.UI.Text` with one font and flat code-built rectangles, and have no art or motion.
2. A management game is mostly tables, forms and menus. UI Toolkit has style sheets, flexbox reflow,
   virtualized `ListView`/`MultiColumnListView` and runtime data binding for exactly that kind of
   screen.
3. The July mock-ups are HTML/CSS. Their tokens (`assets/tokens.css`) and component styles map closely
   to USS variables and selectors.
4. UGUI keeps its advantages (custom materials, particles, precise per-control navigation) where they
   matter most: on the pitch.

D-16 does **not** by itself:

- amend #38 or the master plan. The owner approved both T0b amendments (§4.3);
- adopt the July mock-ups as the visual target (open question Q2);
- withdraw any S0 acceptance. The accepted S0 screens stay as they are until a rebuilt screen passes
  the re-verification in Q3 and the owner re-accepts it.

The owner also decided Q1 the same day: the migration starts now, alongside PM-2. §4.1 states what that
makes PM-2 depend on, and what happens if the track stalls.

## 2. What does not change

- **View models and coordinators.** `ClientApp`, `UiFramework`, `MatchClientCore` and the career
  coordinator are renderer-independent (#38 §4, roadmap §7). UI Toolkit binds the same view models
  that UGUI binds today. Only the rendering leaf is rebuilt.
- **The roadmap §7 rule.** No decision logic goes in a Unity-side adapter. Everything that decides what
  to show, or what an input means, stays in gate-compiled plain C#.
- **Accessibility requirements.** Full keyboard operation, 200% text scale with reflow, and the contrast
  evidence rules (`ux-shared-system.md` F3-001) apply unchanged. A new look does not lower them.
- **Determinism.** Presentation reads view models only. Nothing in this track enters a snapshot,
  a digest or a save.

## 3. Owner questions

| ID | Question | Status or recommendation |
|---|---|---|
| Q1 | Timing: start now alongside PM-2, or after PM-2 is accepted? | **DECIDED November 20, 2026 by the owner: start now, alongside PM-2.** Otherwise every season screen built in UGUI for PM-2 is built twice. Host work uses the client-only slots D-12 already allows. §4.1 records the resulting PM-2 dependency. |
| Q2 | Visual target: the July mock-ups' design system, the S0 H v0.2 look, or a new art direction? | Recommend the **July mock-ups' design system** (tokens, type, components) as the starting direction, finalized per screen through S1 Gate H image approval. **Q2 does not block T1 or PM-2** (§4.1): T1 can ship on provisional token values. |
| Q3 | How is a rebuilt screen re-verified against S0 Gate J? | The approved T0b text calls for a **targeted Gate J rerun** for renderer-sensitive checks. The view models do not change, but they can be bound wrongly, so each rebuilt screen reruns every Gate J check the renderer can break: hierarchy, screen states and transitions; live command routing through public command paths; presentation logic kept out of gate-invisible `MonoBehaviour`s; focus and keyboard; pseudo-locale and maximum text scale; fallback art; supported resolutions; real-data extremes (longest names, largest squads and tables, empty and error states); and the required host behaviour. Match View's mixed UGUI and UI Toolkit layout reruns all of them. Evidence for paths the rebuild does not touch (engine, session, save) is reused by citation. **The technical rerun does not transfer S0 acceptance:** a rebuilt screen replaces an S0-accepted UGUI screen only after the owner explicitly re-accepts it, as for the original Gate J acceptance. |
| Q4 | Fonts: the mock-ups use Barlow Condensed (display), Barlow or IBM Plex Sans (body) and JetBrains Mono. Adopt these? | Recommend adopting them. All are under the SIL Open Font License; record each font's license in the art asset register when it is added. |
| Q5 | Confirm the PM-2 fallback rules in §4.1. | **DECIDED November 20, 2026 by the owner: rules 1–3 confirmed as written.** |
| Q6 | PR #560 review: should the fallbacks also cover a T1 stall, and survive a late T0a go? | **DECIDED November 20, 2026 by the owner: yes.** Rule 4 (T1 timebox) and rule 5 (a released lane stays released through PM-2 acceptance) added to §4.1. A T0b delay is recorded as an owner-controlled risk, not timeboxed. |

<a name="4-proposed-phases-not-approved"></a>

## 4. Phase plan

T0a records the feasibility result, and T0b records approval of the amendment text. T1–T5 describe
the implementation phases. Runtime phases gather evidence on the pinned Unity 6000.4.9f1
install.

| Phase | Content | Exit |
|---|---|---|
| **T0a — Feasibility spike** | Runtime UI Toolkit panel alongside the existing UGUI canvas; focus and keyboard navigation across both; 200% text scale via `PanelSettings` and USS variables; font assets; how much of a UI Toolkit tree EditMode tests can build and check. Throwaway code on a branch; **no spec, plan or shipped-screen change.** | Host receipt for each item and a written **go/no-go** on keyboard focus parity with the current screens. |
| **T0b — Binding amendments** (only after a T0a go) | Amend #38 and supersede master plan §3.4 (§5). | Owner approved the amendment text on November 30, 2026 (§4.3). |
| **T1 — Tokens and components** | USS tokens; core components: button, tab, chip, card, data table, stat tile, attribute bar, dialog. Contrast evidence for every text/background pair at 100% and 200%. If Q2 is still open, tokens carry provisional values (§4.1). | A component gallery scene captured on the host; contrast table recorded. |
| **T2 — Front door** | Main Menu, New Career, Load Career rebuilt; the UGUI versions removed. | Q3 targeted Gate J rerun; owner image approval, and explicit re-acceptance where a screen replaces an S0-accepted one (Main Menu). |
| **T3 — Career Home and season screens** | Career Home (fixtures, calendar, table, results) and the PM-2 season screens still to come, built once in UI Toolkit. Screens released to UGUI under §4.1 are rebuilt here after PM-2 acceptance. | Q3 targeted Gate J rerun. PM-2 career-lane acceptance runs on these screens unless §4.1 has released the lane (rule 5). |
| **T4 — Match-day overlay** | S0 pre-match screens and the Match View side rail in UI Toolkit; the pitch stays UGUI. | Pinned-host focus handoff before the rail moves (§4.2); Q3 full Gate J rerun for the mixed Match View; owner re-acceptance of each rebuilt S0 screen. |
| **T5 — Motion and polish** | Transitions, hover and press feedback, loading states, art from `docs/design/art/`. | Owner play session. |

### 4.1 PM-2 dependency and fallbacks

**Current status (December 20, 2026): no UI Toolkit phase is on the PM-2 path.** Rule 4 has released the
career lane (see "Rule 4 applied" below). The season screens still to build proceed in UGUI, and rule 5
keeps them there through PM-2 acceptance.

*Historical, until December 20, 2026:* because the owner chose to start now (Q1), roadmap career-lane
item 4 made season screens not yet built wait for T1, so T0a, T0b and T1 were on the PM-2 path. Screens
already merged, or in an open PR, were not held back; T3 rebuilds them.

To keep that dependency from stalling the career lane, the owner confirmed rules 1–3 on November 20, 2026
(Q5) and added rules 4 and 5 the same day (Q6):

1. **Q2 never blocks PM-2.** Components read every color, font and spacing value from USS variables.
   If Q2 is undecided when T1 starts, T1 uses the current H v0.2 values as provisional tokens and
   passes contrast on those. Deciding Q2 later re-values the variables; it does not rebuild screens.
2. **A T0a no-go releases the career lane at once.** Unbuilt season screens resume in UGUI with no
   further wait, and D-16 returns to the owner. The fallback this document recommends then is UGUI
   with TextMeshPro, sprites and a shared component library (§6 risk 1).
3. **T0a is timeboxed.** If T0a has not produced a go/no-go after two host sessions, the career lane
   proceeds in UGUI as under rule 2, while T0a continues off the PM-2 path. The two-session figure is
   a planning limit the owner accepted, not a measured estimate.
4. **T1 is timeboxed too.** If T1 has not met its exit (component gallery captured on the host,
   contrast table recorded) after two host sessions of T1 work following a T0a go, the career lane
   proceeds in UGUI as under rule 2, while T1 continues off the PM-2 path.
5. **A released lane stays released.** Once rule 2, 3 or 4 releases the career lane, UGUI remains a
   valid binding for the PM-2 season screens through PM-2 acceptance: their implementation, their
   S1 Gate H images and the PM-2 career-lane acceptance run. A later T0a go or T1 completion does not
   re-impose UI Toolkit on them, and any T0b amendment must keep this path valid. T3 rebuilds those
   screens in UI Toolkit after PM-2 acceptance.

**Rule 4 applied, December 20, 2026.** T1 host session 2 at `80bfac6c` ended without the exit (§4.4), so the
career lane is released to UGUI, and rule 5 keeps it released through PM-2 acceptance. The owner accepts the
release by merging the [session 2 receipt](evidence/host-t1-80bfac6c-20261220/README.md).

**Residual schedule risk.** T0b has no timebox ([PR #560](https://github.com/antonzymin-eng/Soccer-Manager-Pro/pull/560),
Q6). A T0a go followed by a pending T0b approval holds the affected unbuilt season screens until the
owner approves the amendments or invokes a fallback. Rules 3 and 4 count host sessions spent on
their respective phase. Scheduling those sessions could delay PM-2. Since the December 20, 2026
release, neither risk applies to PM-2. See §4.3 for the owner's
instruction on handling a no-go in this review and the approval that cleared the gate.

### 4.2 T0a result — November 30, 2026

**Verdict: Go, for screens built wholly in UI Toolkit (T1–T3).** Reached in host session 2, inside the §4.1
rule 3 limit, so rule 2 is not triggered and the career lane is not released. Receipts:
[`host-t0a-8ce340dc-20261130`](evidence/host-t0a-8ce340dc-20261130/README.md). The spike (`b9c17075`) was merged
locally with main `ce6e0638`, so the S0 screens compared are the current ones; the probe ran in a Win64 player with
keys posted to its window (method and limits in the receipt).

| S0 behaviour | UI Toolkit, measured | What T1 must add |
|---|---|---|
| Tab and Shift+Tab in layout order, wrapping | Native, in UXML order, wrapping; a focusable text block is a stop, like S0's reading regions | — |
| Enter activates once; a click activates once | Once each; no UGUI action fires | — |
| Focus ring | `:focus` style shows, but also after a mouse click | A keyboard-modality class (UI Toolkit has no `:focus-visible`); S0 shows its ring only after keyboard use |
| Focused control scrolled into view | Needs `ScrollTo` on `FocusIn`; after a scale change while scrolled, focus was left out of view until a `GeometryChangedEvent` handler re-ran `ScrollTo` | Both handlers in the shared scroll component |
| Recovery when the focused control is disabled or hidden | Toolkit keeps no focus at all | A recovery rule, as S0's `RecoverFocus` moves to the screen heading |
| Arrow keys (choice groups, regions, pitch markers) | Arrows arrive as `KeyDown`; native navigation moved once, then hit `StandaloneInputModule`'s 10-per-second limit | S0's arrow semantics as `KeyDown` handlers; S0 implements them by hand too |
| Escape closes a dialog; focus trapped in the dialog | Escape arrives as `KeyDown`; the trap was not exercised | A dialog component with its own trap |
| 200% text with reflow | USS variables double the text; no clipping and every control reachable at 1366×768 and 1920×1080; panel scale 200% also works | Tokens as USS variables (rule 1 already requires this) |
| Font | Runtime SDF from `LegacyRuntime.ttf` renders every probe glyph at 100% and 200% | Q4 fonts still untested (no font files in the repository) |

None of the added items is a missing capability: S0 implements each by hand today, and the `extras` run showed the
scroll guard working in three lines. EditMode tests can build a UXML/USS tree, dispatch synthetic Tab in an Editor
panel and read computed styles and reflow (3/3 on the host); the physical key path, the EventSystem, pointer routing
and composition need a player or Play Mode, as for UGUI today.

**Not shown: two systems sharing focus on one screen.** With S0 unchanged, focus moved into the Toolkit rail and S0's
`LateUpdate` recovery took it back on the next frame (2 of 2). The isolated comparison worked only by pausing S0 and
the shell, which also stops the live match refresh, and it left S0's focus ring lit beside the Toolkit one. Tab never
crosses between the systems by itself. Pointer routing across both was correct. **T4 entry criterion:** before the
Match View side rail moves to UI Toolkit, S0 (or its successor) must yield focus to a Toolkit panel and clear its ring
without pausing live updates, with a defined Tab handoff, proven on the host. This does not touch PM-2: the season
screens are T3 screens with one renderer each.

### 4.3 T0b amendment text review — November 30, 2026

**Technical review: Pass (Codex). Owner approval: Granted November 30, 2026.**

Anton Zymin confirmed approval of the T0b text at `e9a21326` in the T0b conversation with
“record my approval”. This approves the #38 amendment and master plan Amendment 02 for landing.

In the November 30, 2026 T0b conversation, the owner asked Codex to review the text: “You have to
approve the text.” The owner also instructed: “If T0b reaches a no-go, provide feedback and comments,
but do not go straight to building the screens in UGUI”. That instruction governs the response to
a no-go in this review. That instruction preceded the owner's approval recorded above.

The technical review covers
[#38 FR-UI-021](../specs/ui-client-framework/section-2.md),
[#38 §7.2](../specs/ui-client-framework/section-7.md#72-the-unity-rendering-binding-unity-host-gated)
and the [replacement for master plan §3.4](../planning/master-plan-amendment-02-ui-rendering.md).

- The T0a receipts support the single-renderer decision. Both stock mixed-focus attempts failed and
  the isolation workaround paused match refresh. The amendment requires actual bidirectional keyboard
  handoff with one visible focus indicator and live updates before moving the Match View rail.
- The replacement §3.4 carries forward all four screens and their required capabilities. Both
  renderers use the same view-model, navigation and public-command contracts.
- The binding preserves the PM-2 UGUI release through S1 Gate H and acceptance if §4.1 releases the
  lane. T0a reached its Go in session two. The T1 timebox remains in force.
- The T1 components still need keyboard-only focus styling, scroll recovery after layout changes,
  focus recovery when a control disappears, arrow-key parity and dialog focus containment. The
  T0a input was scripted and used Unity's built-in test font. Q4 fonts need their own coverage.
- The repaired NUnit XML parses and agrees with the JSON preflight receipt on all three EditMode
  passes. The [evidence correction](evidence/host-t0a-8ce340dc-20261130/README.md#receipt-correction)
  documents the escaped path marker and updated checksum.
- Each rebuilt S0-accepted screen needs the relevant Gate J rerun and explicit owner re-acceptance.

### 4.4 T1 implementation status

The provisional S0 Gate H v0.2 theme and all eight components are in `src/ui-toolkit/`. The standalone
gallery uses an Editor-only assembly and its scene is outside the player build. The UI Toolkit
binding owns theme application under [F3-003](../design/ux-shared-system.md#15-findings-and-dependencies).
The [host procedure](../agent-guides/ui-toolkit-t1-host.md) records the token contrast pairs and the
keyboard, reflow and glyph checks for the capture.

**Host sessions used: 2 of 2.** The count covers every T1 candidate. On December 18, 2026 the owner
chose this implementation (`codex/ui-toolkit-t1`) over a later rewrite (`6bd478d2`), which no host
session exercised, and the rewrite's branch `ui-toolkit-t1` was deleted the same day. No copy of it
remains on the remote ([deletion record](branch-cleanup-disposition.md#december-18-2026-deletion)).
This branch merged main `0af83dd2` with no source conflict, and the host session validates that
integrated revision.

Session 1 ran on December 18, 2026 at `946767d5` ([receipt](evidence/host-t1-946767d5-20261218/README.md)).

- **Compile:** clean. `PlayerCompilationExcludesTheGallery` and `PlayerConfigurationExcludesTheGallery` pass.
- **EditMode:** 7 of 8 tests pass with a graphics device. `DialogTrapsFocusAndRestoresTheOpener` fails 3 of 3.
  In Play Mode the dialog handled Escape as expected, but the input came from Claude's computer-use tool,
  and the captures do not show which event arrived first. They therefore cannot resolve the Cancel-before-KeyDown
  case the test sends. The physical-key check is pending for session 2.
- **Contrast:** the table holds for every sampled state. Two tokens render 1/255 off, and their ratios are equal
  or higher. The selected tab was not rendered under hover or press, so those two rows are pending for session 2.
- **Captures:** taken at both resolutions and both text sizes.
- **Keyboard behaviour:** order, activation, scrolling, the tab group and dialog Escape pass with computer-use OS input.

The exit is not met:

- **D1:** the keyboard ring is added as a child of the focused text element. That stops the element being
  measured as text, so each focused button and label collapses.
- **D2:** the gallery Back probe counts one Escape twice.

Session 2 ran on December 20, 2026 at `80bfac6c`, after PR #590 ([receipt](evidence/host-t1-80bfac6c-20261220/README.md)).

- **Fixed:** D1, since a focused control changes only the ring pixels, and D2, since each Escape adds one Back.
  The owner's physical-key Escape check passes.
- **Contrast:** the table holds for every state it lists. The selected and unselected tabs were sampled under hover and press.
- **Captures and keyboard behaviour:** taken at both resolutions and both text sizes. Order, activation, scrolling, the
  tab group, focus recovery and dialog Tab wrapping all pass.
- **EditMode:** 7 of 8 pass. `DialogTrapsFocusAndRestoresTheOpener` now throws instead of failing its assertion.

The exit is still not met:

- **D3:** opening the dialog from the keyboard throws `ArgumentOutOfRangeException` in
  `VisualElement.PropagateEnabledToChildren`, called from `UiDialog.Open` (`UiDialog.cs:87`). The dialog stays hidden
  and the background is left part-disabled. Opening it by mouse works. The suspected cause, not verified in code,
  is that the focus ring host is removed from the parent whose children Unity is still iterating.

**D3 fixed, December 20, 2026** ([receipt](evidence/host-d3-64f8600c-20261220/README.md)). PR #593 at `64f8600c`
hides the outline on blur and defers removing its host to the next panel update. On the pinned host the EditMode
assembly passes 8 of 8, including `DialogTrapsFocusAndRestoresTheOpener`. In Play Mode, Enter on the opener opens
the dialog with its heading focused and no exception, Tab wraps inside, and Escape returns focus to the opener with
Back unchanged. The `ui-toolkit-t1-exit` issue is closed. This run is T1 work off the PM-2 path. Rule 5 keeps the
PM-2 season screens in UGUI through PM-2 acceptance.

Both host sessions are used, so §4.1 rule 4 releases the PM-2 career lane to UGUI. T1, including the D3 fix, continues
off the PM-2 path. The T1 exit and PM-2 fallback remain
governed by §4.1. The host guide records the explicit Win64 script
compilation check for gallery exclusion and the controller Cancel check. T3 owns keyboard traversal
for long tables and the outline placement for compound controls with internal focus. [T3 compound-control checks](../agent-guides/ui-toolkit-t1-host.md#t3-compound-controls)

## 5. Governance and follow-up

- [#38 §7.2](../specs/ui-client-framework/section-7.md#72-the-unity-rendering-binding-unity-host-gated)
  sets the approved renderer allocation and runtime verification requirements.
  [Master plan Amendment 02](../planning/master-plan-amendment-02-ui-rendering.md) replaces §3.4
  on landing.
- The [UX execution plan](../design/ux-detailed-plan.md#7-s1--pm-2--early-access-journey-run-a-season-loop)
  records the S1 Gate H renderer and the S0 re-verification rule. The
  [client plan P7](interactive-unity-client-design.md#p7--career-management-screens-roadmap-c3c4--host-free-decisions-landed-2026-10-18)
  records how the career bindings follow T2 and T3.
- T1 records theme application in [F3-003](../design/ux-shared-system.md#15-findings-and-dependencies).
  Unity provides UI Toolkit. The pitch continues to use `com.unity.ugui` 2.0.0.

## 6. Risks

1. **Keyboard focus parity.** S0 Gate J's acceptance relied on UGUI's per-control navigation.
   UI Toolkit's focus model is less granular. T0a's go/no-go exists for this risk. If parity costs too
   much, the fallback is UGUI with TextMeshPro, sprites and a component library, which is slower but
   keeps the current focus code. *T0a (§4.2): parity holds within a UI Toolkit screen with the listed T1
   additions; sharing focus with UGUI on one screen is not yet shown and gates T4.*
2. **Host-only verification.** Like the current UGUI code, UI Toolkit adapters are not compiled by the
   Linux gate. Keep adapters thin and put logic in tested plain C#.
3. **PM-2 delay (closed December 20, 2026).** T1 no longer delays PM-2: rule 4 released the career lane to
   UGUI (§4.1), so the remaining season screens proceed in UGUI. *Historical:* T0a, T0b and T1 sat on the
   PM-2 path until then. §4.1's rules bounded the host effort spent on T0a and T1 before the lane fell
   back. They did not bound a pending T0b approval or a delay in scheduling host sessions.
4. **Double work during the transition.** UGUI screens already merged are rebuilt in T3.
5. **Density against accessibility.** The mock-ups use 12 px tables. At 200% text these must reflow
   (wrap, stack or page), not clip. T1's data table component must show this before T3 depends on it.

## Version History

| Version | Date | Change |
|---|---|---|
| 0.16 | December 20, 2026 | §4.4: D3 fix validated on the pinned host at `64f8600c` (PR #593): EditMode 8 of 8 and the keyboard-opened dialog in Play Mode, with no exception; `ui-toolkit-t1-exit` closed. The PM-2 career lane stays released to UGUI (rule 5). |
| 0.15 | December 20, 2026 | Status line, §4.1, §4.4 and §6: T1 host session 2 recorded at `80bfac6c`. D1 and D2 are fixed, the contrast table holds for every listed state, and the physical-key Escape check passes. The exit is not met (D3: opening the dialog from the keyboard throws at `UiDialog.cs:87`; the EditMode dialog test fails with that exception). 2 of 2 sessions used, so rule 4 releases the PM-2 career lane to UGUI. The owner's merge of the receipt is the acceptance. The PM-2 dependency at the opening of §4.1, the residual schedule risk and §6 risk 3 are marked historical (PR #591 review). |
| 0.14 | December 18, 2026 | §4.4: T1 host session 1 recorded at `946767d5`. The contrast table holds for every sampled state (selected-tab hover and press pending); the exit is not met (D1 focus-ring collapse, D2 Back double count, one EditMode dialog test failure); 1 of 2 sessions used. |
| 0.13 | December 18, 2026 | §4.4: the rewrite's branch is deleted. |
| 0.12 | December 18, 2026 | §4.4: the rewrite is no longer kept as a reference; the owner authorized deleting its branch, with no copy on the remote. |
| 0.11 | December 18, 2026 | §4.4: the owner chose this branch over the rewrite `6bd478d2`; the branch merged main `0af83dd2`; the two-session count covers every T1 candidate and the host validates the integrated revision. |
| 0.10 | November 30, 2026 | Record Win64 script compilation, controller Cancel and T3 compound-control checks. |
| 0.9 | November 30, 2026 | Record the T1 implementation, theme ownership and pending host exit. |
| 0.8 | November 30, 2026 | Record owner approval of T0b at `e9a21326` and its landing status. |
| 0.7 | November 30, 2026 | Record technical review of the proposed amendments, the owner approval gate, the mixed Match View entry criterion and the owner's instruction for a T0b no-go. |
| 0.6 | November 30, 2026 | §4.2 records the T0a result from host session 2 (spike `b9c17075` merged with main `ce6e0638`): Go for screens built wholly in UI Toolkit, with the T1 additions listed; shared focus with UGUI on one screen not shown and made a T4 entry criterion. Status line and §6 risk 1 updated. Receipts: `evidence/host-t0a-8ce340dc-20261130/`. |
| 0.5 | November 20, 2026 | PR #560 review, owner decision Q6: §4.1 adds rule 4 (T1 timebox) and rule 5 (a released lane stays released through PM-2 acceptance; T0b must preserve it) and records the residual T0b and scheduling risk. Q3 adds screen states and transitions, real-data extremes and the `MonoBehaviour` check, and requires owner re-acceptance after the technical rerun. §1, the T2–T4 rows, §5 and §6 risk 3 aligned. |
| 0.4 | November 20, 2026 | Owner confirmed the three §4.1 PM-2 fallback rules as written (Q5). Status, §3, §4.1 and §6 updated. |
| 0.3 | November 20, 2026 | PR #560 review: §4.1 records the PM-2 dependency and proposed fallback rules (Q5); T0 split into a spec-free T0a spike and a conditional T0b; master plan §3.4 added to §5; Q3 changed to a targeted Gate J rerun; risk 3 added. |
| 0.2 | November 20, 2026 | Owner answered Q1: start now, alongside PM-2. Status, §1, §3 and §4 updated. |
| 0.1 | November 20, 2026 | Created. Records owner decision D-16; lists open questions Q1–Q4, proposed phases T0–T5, governance changes and risks. Draft; nothing beyond D-16 approved. |
