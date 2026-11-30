# UI / Client Framework #38 — Section 7: Forward Extensions

**Created:** July 22, 2026
**Last Updated:** November 30, 2026 (v0.7 — owner approved the T0b amendment text.)
**Last Updated (prior):** November 30, 2026 (v0.6 — T0b: summarize the PM-2 UGUI release criteria in §7.2.)
**Last Updated (prior):** November 30, 2026 (v0.5 — T0b: Specify renderer allocation, PM-2 transition and T4 host entry criteria.)
**Last Updated (prior):** November 5, 2026 (v0.4 — T4 / ERR-038-006: qualify dispatcher route and remove transfer from missing seams.)
**Last Updated (prior):** November 5, 2026 (v0.3 — ERR-038-006: the Transfer screen row no longer reads #31 as unbuilt)
**Version:** 0.7
**Status:** APPROVED
**T0b amendment:** Owner-approved November 30, 2026. Effective on landing ([§9.6.1](section-9-approval-checklist.md#961-t0b-amendment-review--november-30-2026)).

---

## 7.1 The Wave-7 screen-spec roadmap (KD-2)

The screens are separate specs, each **gated on its data spec existing** (a screen against unbuilt data
is the phantom-consumer trap). Each registers into the `NavigationShell` and binds `IViewModelSource<T>`
and `ICommandDispatcher` for intents; a C.2 coordinator operation uses a null dispatcher and the listed
public owner seam. **No framework code change per screen** (this slice is the identity they extend).

| Screen (later spec) | Binds (view model from) | Action route (owning-spec seam; intents or C.2 coordinator) | Gated on |
|---|---|---|---|
| Tactics screen (S1) | #21 tactic types / engine observation | `SetTeamTactic`/`SetPlayerTactic` (exist) | — (buildable after this framework) |
| Post-match report | #37 `MatchAnalyticsResult` | (read-only) | #37 (APPROVED) |
| Season/league screen | #30 table + calendar VM | `AdvanceAndPlayNextRound` | #30 (APPROVED) |
| Squad screen | #27 roster VM | selection seam | #27 (APPROVED) + a selection seam |
| Transfer screen | #31 transfer VM | transfer-action seam | **#31 built (T0–T2)** — the seam is `SeasonLoop.SubmitTransferBid` (FR-TX-025); reached through the client coordinator's `SubmitTransfer`, not an intent (Appendix C career-command table, ERR-038-006) |
| Training / scouting | #29 / #32 VMs | their action seams | **#29 / #32 (not built)** |

The framework does **not** author any of these VMs or dispatchers now (KD-2). A screen whose owning-spec
seam is missing (training/scouting) waits for that spec to add the seam (FR-UI-020 / KD-4).

## 7.2 The Unity rendering binding (Unity-host-gated)

Under roadmap decision D-16 and
[master plan Amendment 02](../../planning/master-plan-amendment-02-ui-rendering.md), the Unity client uses
**UI Toolkit** (UXML and USS) for menus and management screens and **UGUI** for the match pitch and
effects-heavy match-day elements. The match view reads the latest published `LiveMatchStreamer` frame
at render cadence (§3.4). Both renderers bind the framework's existing view models and dispatchers.

- **Season screens.** New PM-2 season screens without a merged implementation or open PR use UI
  Toolkit after T1 delivers a component gallery captured on the pinned host and records its
  contrast table. The career lane is released to UGUI on a T0a no-go, after two T0a host sessions
  without a verdict, or after two T1 host sessions following a T0a go without meeting the T1 exit
  criteria. Pending T0b approval holds the affected screens unless the owner invokes a fallback.
  Once released, UGUI remains valid
  for implementation, S1 Gate H images and PM-2 career-lane acceptance even if T0a or T1 later
  succeeds. T3 rebuilds the released screens in UI Toolkit after PM-2 acceptance.
  [Owner-confirmed career-lane rules](../../tracking/ui-toolkit-presentation-design.md#41-pm-2-dependency-and-fallbacks).
- **Existing screens.** Current UGUI screens stay in service until their phased replacements qualify.
  A rebuilt S0-accepted screen may replace the current binding only after its renderer-sensitive
  Gate J checks pass and the project owner explicitly re-accepts it.
- **Match View side rail.** Before T4 moves this rail to UI Toolkit, the pinned Unity host MUST
  demonstrate keyboard focus handoff in both directions, defined Tab and Shift+Tab behavior at the
  renderer boundary, a visible focus indicator only in the owning renderer during keyboard use, and
  uninterrupted live match updates. The mixed screen then reruns full Gate J and requires owner
  re-acceptance. [T0a](../../tracking/ui-toolkit-presentation-design.md#42-t0a-result--november-30-2026)
  supports screens built wholly in UI Toolkit. Its mixed-focus failure is a T4 entry condition.

## 7.3 Composition of #37 / #48 / #49 (KD-5)

A screen composes independent read-only inputs, each owned elsewhere:
- **#37 analytics** — a `MatchAnalyticsResult` VM the post-match screen binds (the UI renders, computes
  no stat).
- **#48 presentation depth** — commentary/animation/audio assets a screen binds when #48 lands (no UI
  logic).
- **#49 localization** — localized strings the UI renders through #49's seam; the UI holds no string
  catalogue (that is #49). The view-model contract is the composition seam; adding an input never
  changes the framework.

## 7.4 Generalization seams

- `IViewModelSource<T>` / `ICommandDispatcher` are generic, so a new screen or data source plugs in
  without a framework change.
- `ManagerIntent` is an extensible typed intent — a new intent kind maps to a new **existing** public
  seam (never a new UI mutation path, KD-1/KD-4).
- The refresh-cadence `[GT]` is a presentation-feel value (illustrative), tunable without a contract
  change.

#region VersionHistory
| Version | Date | Author | Notes |
|---|---|---|---|
| 0.1 | 2026-07-22 | — | Initial forward extensions: the Wave-7 screen-spec roadmap (data-spec gating), the UGUI-host binding, the #37/#48/#49 composition seam, generalization seams. Status IN REVIEW. |
| 0.2 | 2026-07-22 | — | Section-file PASS-1 (0H+2M+2L; M-1 match-view reads streamer frame, M-2 cross-thread command marshaling FR-UI-023/F6, L-1 dispatcher split, L-2 Pop-below-root) → AR-2 convergence; APPROVED. See section-9 §9.3.1. |
| 0.3 | 2026-11-05 | — | ERR-038-006: payload-carrying career commands are sanctioned as composition-root (client-app) coordinator operations onto a named public owner seam; FR-UI-003 and FR-UI-020 unchanged; intents stay the route for payload-free and match commands. First instance: `SubmitTransfer` → `SeasonLoop.SubmitTransferBid` (#31 FR-TX-025). Additive; approval status unchanged. |
| 0.4 | 2026-11-05 | — | T4 / ERR-038-006: qualify dispatcher route and remove transfer from missing seams. |
| 0.5 | 2026-11-30 | Codex | T0b: Specify renderer allocation, PM-2 transition and T4 host entry criteria. |
| 0.6 | 2026-11-30 | Codex | Spell out the existing PM-2 fallback triggers, T0b hold and duration of a UGUI release. |
| 0.7 | 2026-11-30 | Codex | Record owner approval of the T0b text reviewed at `e9a21326`. |
#endregion
