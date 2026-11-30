# Master Plan Amendment 02 — User Interface and Rendering

**Created:** November 30, 2026\
**Status:** Owner-approved November 30, 2026. Effective on landing.\
**Purpose:** Supersede [master development plan §3.4](master-development-plan.md#34-user-interface-basic)
and adopt roadmap decision D-16.\
**Text review:** [T0b review and owner approval](../tracking/ui-toolkit-presentation-design.md#43-t0b-amendment-text-review--november-30-2026).

## Replacement for §3.4 User Interface (Basic)

The following screen requirements apply to the Stage 1 tactical demo.

| Screen | Required capabilities |
|---|---|
| Main Menu (Stage 1 demo) | New Demo Match, Options, Exit |
| Tactics Setup | Formation selection, team instructions, individual player instructions, save and load tactics |
| Match View | 2D pitch, collapsible statistics, Pause and 1×/3×/5×/10× speed controls, tactical adjustments |
| Post-Match Report | Final score, statistics comparison, heatmaps, event timeline |

The current career-enabled Main Menu also offers **New career**, **Continue career** and **Load career**
alongside **Play a demo match**. [Unity client career startup](../../src/match-client-unity/README.md#p7b-career-binding).

The Unity client uses **UI Toolkit** (UXML and USS) for menus and management screens and **UGUI** for
the match pitch and effects-heavy match-day elements. Both bind to the same
[#38 client framework](../specs/ui-client-framework/section-7.md#72-the-unity-rendering-binding-unity-host-gated).
The desktop client may host both renderers in the same scene. The Match View side rail moves to UI
Toolkit only after T4's pinned-host entry check demonstrates keyboard handoff, a single visible
keyboard focus indicator and uninterrupted live match updates.

New PM-2 season screens follow the T1 component exit and the
[career-lane rules](../tracking/ui-toolkit-presentation-design.md#41-pm-2-dependency-and-fallbacks).
When those rules release the lane, UGUI remains valid for the affected screens through S1 Gate H and
PM-2 acceptance. T3 migrates those screens after acceptance. Replacing an S0-accepted screen requires
the relevant Gate J verification and explicit owner re-acceptance.

## Version History

| Version | Date | Change |
|---|---|---|
| v0.1 | November 30, 2026 | Propose a replacement for §3.4 with the D-16 renderer allocation, transition and host gates. |
| v0.2 | November 30, 2026 | Clarify the Stage 1 demo scope and record the current career-enabled Main Menu actions. |
| v0.3 | November 30, 2026 | Record owner approval of the T0b text at `e9a21326`. |
