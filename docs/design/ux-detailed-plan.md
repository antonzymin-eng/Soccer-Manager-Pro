# System XI — Detailed UX Execution Plan

**Created:** September 4, 2026  
**Last Updated:** December 23, 2026 (v1.42 — Link the draft match highlights design as an unscheduled candidate journey.)
**Last Updated (prior):** November 30, 2026 (v1.41 — T0b renderer targets and S0 re-verification.)
**Last Updated (prior):** November 20, 2026 (v1.40 — Career Home standings paged for keyboard reach.)
**Last Updated (prior):** November 19, 2026 (v1.39 — Schedule keyboard acceptance run; fixture list paged.)
**Last Updated (prior):** November 19, 2026 (v1.38 — Career Home schedule UX acceptance criteria.)
**Last Updated (prior):** November 5, 2026 (v1.37 — T5: refresh authoritative S2 transfer/finance status and link the supplement; host gates unchanged.)
**Last Updated (prior):** November 4, 2026\
**Version:** 1.42\
**Status:** PLAN — ACCEPTED BY THE PROJECT OWNER September 9, 2026; F0–F4 + S0 A–F COMPLETE; G PASS FOR v0.5; H PASS FOR v0.2; I PASS — IMPLEMENTATION HANDOFF; S0 J TECHNICAL REVIEW FAIL October 19; FIXES J-01/J-02/J-04 LANDED October 22; J-05 LANDED October 30 (PR #520); S0 GATE J PASS AND ACCEPTED BY THE OWNER October 30, 2026\
**Parent:** [`ux-high-level-plan.md`](ux-high-level-plan.md)  
**Release target:** owner-played PM-2 with PM-1 as prerequisite; Early Access is not currently planned (roadmap D-14).

---

## 0. Purpose

This is the single execution authority for UX work. It defines work packages, Gates A–J, dependencies, validation mechanics, handoffs, ownership, and the exact next sequence.

It does not redefine domain behavior. Authority remains:

1. APPROVED specification;
2. governing client implementation/design documents;
3. verified production behavior;
4. explicitly labelled future UX intent;
5. visual reference.

The current client documents that must be read before PM-1 work are:

- `docs/tracking/interactive-unity-client-design.md`;
- `docs/tracking/ui-client-framework-design.md`;
- `docs/tracking/ui-framework-t0-implementation-plan.md`;
- `docs/tracking/path-to-playable-roadmap.md`;
- `src/client-app/ClientScreens.cs`;
- `src/client-app/ClientScreenFlow.cs`;
- `src/match-client-unity/README.md`.

The current four-screen/five-edge PM-1 graph is **input**, not a design question.

---

# 1. Plan convergence and external critique

The detailed plan went through three internal critique/revision rounds before v1.0. A subsequent repository-grounded review found additional defects.

## 1.1 Findings accepted

- S0 incorrectly implied the shipping Unity client could currently be launched.
- S0 did not name B8/P4b host verification, B9b/P5b or B10/P6 as implementation dependencies.
- Gate G's 3–5-person aspiration plus a provisional escape hatch could become a permanent no-op.
- The plan omitted the documents that already own screen identities, navigation, P4/P5 splits and the `MonoBehaviour` layering rule.
- The package was not routed through normal tracking/discovery surfaces.
- Gates were duplicated between high-level and detailed plans.
- No effort bands or role ownership were stated.
- The existing browser/replay surfaces were not used as the obvious host-free real-data reference vehicle.

## 1.2 Status claims corrected rather than accepted

Two review claims were stale against the current tree:

- **P4b is landed and partially host-verified.** `src/match-client-unity/README.md` records `MatchClientBehaviour.cs` as LANDED after five AR rounds. September 12 proved pinned-editor compilation; September 13 added tracked-scene Play-mode boot/render smoke evidence. Full host acceptance is still open on click-to-command and the cert-host render-loop/performance capture; P5b and on-host P6 remain open.
- **#30 is implemented.** Its implementation is in `src/season-save/`: `SeasonLoop`, season save state, league bootstrap and T2 round/day progression exist, including `AdvanceAndPlayNextRound`. The meaningful S1 question is which player-facing projection, dispatcher, screen and navigation surfaces exist.

The revised plan below incorporates the structural concerns while using the verified current state.

---

# 2. Durable UX artifacts

Keep documentation lean. UX uses four artifact classes.

## UX-A — Baseline & Evidence Pack

Contains:

- current capability matrix;
- current verification qualifiers;
- existing mockup reconciliation;
- player/task assumptions;
- PM-1/PM-2 task hierarchy;
- current-vs-target navigation map;
- release-scope matrix;
- open UX decisions.

## UX-B — Shared System Pack

Contains only cross-journey rules actually required by S0/S1:

- component/state rules;
- keyboard/focus behavior;
- data-density/table behavior;
- localization/reflow;
- accessibility application expectations;
- art/fallback slots;
- audio/caption placement;
- desktop layout/resolution behavior.

## UX-C — Validation Protocol

Contains:

- scripted walkthroughs;
- participant recruitment/test procedure;
- severity/disposition rules;
- test-data profiles;
- retest rules;
- Unity implementation-verification checklist.

## UX-D — Journey Packet

One packet per journey:

- Gate A audit;
- flow;
- low-fidelity wireframes;
- state matrix;
- cross-stream findings;
- interactive prototype;
- usability evidence;
- high-fidelity references;
- implementation mapping;
- QA cases;
- blockers/deferred items;
- version/change record.

No separate document is required for every subsection.

---

# 3. Capability labels

Every relevant capability receives one label plus a verification qualifier when material.

- `LIVE` — production behavior exists.
- `DESIGNABLE` — owning read/action behavior exists, but player-facing presentation does not.
- `FUTURE-BLOCKED` — implementation needs an owning-system/client change that is absent.
- `OUT-OF-EA` — deliberately outside the Early Access cut.
- `UNKNOWN` — evidence insufficient; cannot be used as a design premise.

Qualifiers include:

- `HOST-UNVERIFIED`;
- `HOST-VERIFIED`;
- `GATE-COMPILED`;
- `SPEC-ONLY`;
- `UNWIRED`;
- `REFERENCE-HARNESS`.

Example: P4b is `LIVE / HOST-UNVERIFIED`, not "unimplemented" and not "verified".

---

# 4. Foundation work

## F0 — Planning/tracking close-out

Before F1 begins:

- `ux-high-level-plan.md` is the strategy authority;
- this file is the execution authority;
- `ux-foundation.md` is bannered as superseded historical context;
- existing `Main Menu.html` is marked provisional;
- repository tracking routes agents to these plans;
- PR #362 remains draft until the planning/tracking corrections are reviewed.

No new high-fidelity UX production occurs during F0.

## F1 — Baseline & Evidence Pack

### F1.1 Current capability matrix

Audit at minimum:

- `src/ui-framework/`;
- `src/client-app/`;
- `src/match-client-core/`;
- `src/match-client-unity/`;
- `src/match-viewer/`;
- `src/match-client-web/`;
- `src/match-analytics/`;
- `src/season-save/`;
- current #38/#48/#49/#51 implementation surfaces;
- later management assemblies relevant to S2.

For each capability record separately:

- domain/read seam;
- command seam;
- UI projection/adapter;
- screen identity;
- navigation edge;
- rendering/binding;
- test/compile state;
- host-cert state;
- capability label.

**Do not infer absence from folder naming.** #30 is the precedent: its implementation is in `src/season-save/`, not `src/season-competition-loop/`.

**Do not trust stale comments as current status.** A source comment saying a spec has no assembly is evidence to investigate, not authority when production code now exists.

### F1.2 Existing reference audit

Review every mockup for:

- task served;
- navigation assumptions;
- displayed data;
- implied controls/actions;
- owning seams;
- localization/a11y risks;
- duplicated primitives;
- status against the capability matrix.

Output columns:

`Reference | Keep | Revise | Retire | Capability gaps | Gate implications`

### F1.3 Player/task assumptions

Use three lightweight hypotheses:

- experienced management-sim player;
- football-literate newcomer;
- efficiency/power user.

No elaborate fictional personas.

### F1.4 PM-1/PM-2 task hierarchy

For each task:

- goal;
- frequency;
- consequence of failure;
- required information;
- required action;
- owning system;
- milestone priority.

Priority: `Critical`, `High`, `Medium`, `Low`.

### F1.5 Early Access success floor

A player must be able to:

- enter/start/resume the supported mode;
- know what needs attention next;
- prepare and start a match;
- read live match state;
- use supported match interventions;
- understand result/core statistics;
- return to season context;
- advance correctly;
- save/quit/resume according to the actual product promise;
- find release-critical settings/accessibility controls.

### F1 exit

No `UNKNOWN` capability may support an S0/S1 design premise. Contradictions become named findings, not assumptions.

---

## F2 — Current-vs-target architecture

### F2.1 Current PM-1 graph — record, do not redesign

`ClientScreenFlow` already owns the legal graph. Record it exactly and cite its five named moves.

The UX workstream may propose a future flow only by labelling the required new `ScreenId`/move/registration as future work. A mockup cannot add an edge.

### F2.2 Future career shell

Map target locations for:

- Home/Season;
- Squad;
- Tactics;
- Training;
- Scouting;
- Transfers;
- Club;
- World;
- settings/help;
- later inbox/news where relevant.

Every destination carries its capability/milestone label.

### F2.3 Interaction architecture

Define only what is not already owned by current navigation code:

- page vs modal vs drawer use;
- subnavigation/tabs;
- attention/badge/banner/toast rules;
- save/load transition blocking;
- contextual help/why-disabled pattern;
- current-vs-target mapping.

### F2 exit

Every S0/S1 task has a place in either the **current** graph or an explicitly **future** target graph. Nothing is ambiguously half-current.

---

## F3 — Shared S0/S1 interaction system

Audit/define only needed primitives:

- primary/secondary/destructive actions;
- nav/tab/focus states;
- dense tables, sort/filter/selection;
- inputs/selectors/toggles;
- tooltips/help;
- modals/confirmation;
- toast/banner/inline feedback;
- loading/empty/partial/stale/error states;
- keyboard traversal and no-trap rules;
- pseudo-locale expansion/reflow;
- maximum supported text scale;
- contrast/colorblind/color-independent semantics;
- font/glyph fallback assumptions;
- missing badge/portrait/stadium/key-art fallbacks;
- caption/HUD coexistence and muted-audio behavior;
- smallest/reference/high-resolution desktop behavior.

### F3 exit

Every shared primitive needed by S0 has defined state, focus, a11y/localization and fallback behavior. No speculative component library is required.

---

## F4 — Validation setup

### F4.1 Methods

Use four layers:

1. contract review;
2. scripted heuristic/self-walkthrough;
3. owner image review for S0; independent task-based participant test for S1;
4. implementation verification.

### F4.2 Binding participant mechanism

**Owner decision, September 30, 2026 — S0 image review.** The project owner instructed that
testers are not required and that he will conduct all image reviews for the current S0 work.
For S0, Anton Zymin's image review replaces the participant round and its recruitment,
availability and independence attestations. The owner reviews the versioned wireframes and
failure/state images, with the Gate-E interaction checks as supporting evidence. Gate G requires
an explicit image-approval record, dispositions for every finding, an explicit C-DEC-1 decision,
and no unresolved Blocker or unaccepted Major. Each accepted Major needs a written rationale
and release condition. Assigning the reviewer is not approving the images. Static images do not establish
independent task completion or runtime interaction correctness. Gates H/I still follow G;
Gate J still requires real-client verification.

For **S1**, Gate G requires:

- **2 independent participants** in one formative round;
- the designer/implementer does not count;
- where practical, one experienced management-sim player and one football-literate newcomer;
- participants may be recruited from the owner's/team's personal or community network; paid recruitment is optional, not assumed;
- repository evidence uses stable anonymous slot IDs (`S0-P1`/`S0-P2`, then `S1-P1`/`S1-P2`);
- personal names and contact details are not repository outputs and must not be recorded;
- F4 records the participant profiles, recruiting channel and privacy-safe attestation mechanism;
- before the journey reaches Gate F, the UX owner attests that two distinct real participants are available for the anonymous slots;
- the test round is scheduled for the first practical session after the prototype passes Gate F;
- if either participant is unavailable, Gate G simply does not pass — there is **no provisional bypass to Gate H/I**.

One round is the default cap. A second round is required only if:

- a Blocker/Major causes a material flow redesign; or
- the owner explicitly requests another validation pass.

This is intentionally small enough to bind in a solo/small-team project while still providing evidence independent of the author.

### F4.3 Scripted self-walkthrough

Before owner image review or independent testing, the author executes the same tasks using:

- baseline data;
- long names/pseudo-locale;
- max text scale;
- keyboard only;
- missing art;
- disabled/error states;
- smallest supported desktop layout.

This is a binding Gate E input, but **never substitutes for Gate G**.

### F4.4 Severity

**Blocker** — critical task cannot be completed; inaccessible critical path; destructive ambiguity; false capability presented as live.

**Major** — repeated critical-info miss; frequent navigation failure; common action misunderstood; severe repeated friction; material localization/a11y failure.

**Moderate** — meaningful confusion/inefficiency with workaround.

**Minor** — polish/microcopy/low-impact consistency.

### F4.5 Disposition

S0/S1 Gate G cannot pass with:

- any unresolved Blocker;
- any unresolved Major unless the project owner explicitly accepts it with rationale and target disposition.

Moderate may be accepted if documented/non-compounding. Minor enters backlog.

### F4.6 Test-data profiles

Minimum profiles:

- ordinary case;
- long player/club/competition names;
- empty/large lists;
- many status indicators;
- pseudo-locale;
- alternate date/currency formatting;
- no save;
- save/load failure where relevant;
- no match frame yet;
- disabled action with reason;
- missing art;
- event-heavy match;
- unusual scoreline;
- full-time/frozen state;
- smallest desktop;
- 1920×1080;
- high-resolution/ultrawide behavior;
- max text scale;
- keyboard-only and mouse-only.

### F4 exit

The protocol is repeatable, the UX owner is assigned, and the review route is explicit: owner
image review for S0 under the September 30 decision; anonymous independent participants for S1.
S0 tester slots and attestations are superseded. The earlier v1.5 timing relaxation is retained
in version history; it is no longer a prerequisite for S0.

---

# 5. Gates A–J — single authoritative definition

These gates apply to every journey. High-level documents refer here rather than duplicating them.

## Gate A — Contract/dependency truth

Before controls are designed:

- identify owning spec/system;
- verify read/data seam;
- verify action/command seam;
- verify UI adapter/projection status;
- verify screen/navigation status;
- verify rendering/host status;
- classify missing surfaces.

**Pass:** every proposed control/data element is backed by a verified owner or explicitly `FUTURE-BLOCKED`; no phantom action.

## Gate B — Task flow

Define:

- entry trigger;
- player goal;
- required information;
- actions/decisions;
- alternate/blocked paths;
- cancellation/back behavior;
- completion state;
- return destination.

**Pass:** flow is coherent without visual styling.

## Gate C — Low-fidelity information design

Define hierarchy, density, primary action, navigation, comparison, progressive disclosure, focus sequence and reflow expectations.

**Pass:** interaction can be evaluated without color, art or polish.

## Gate D — Full state matrix

Cover relevant default/focus/selected/disabled/loading/empty/partial/stale/error/progress/confirmation/success/failure states.

**Pass:** no happy-path-only design.

## Gate E — Cross-stream resilience

Execute/review with:

- pseudo-locale;
- max text scale;
- keyboard only;
- color-independent meaning;
- missing/fallback art;
- audio muted/caption path where relevant;
- smallest/reference/high-resolution layouts;
- representative data extremes.

**Pass:** Blocker/Major findings resolved or recorded before prototype validation.

## Gate F — Interactive prototype

Prototype the complete task including back/cancel and critical failure/disabled states.

The prototype is not required to be Unity. It must accurately label real versus future behavior.

**Pass:** a participant can attempt the complete task without instructions about which control to click.

## Gate G — Design validation

For S0, run the owner image review defined in F4.2. Record the reviewer, date, prototype version,
reviewed image paths, findings, C-DEC-1 decision and explicit approval. **S0 pass:** owner-approved
images; every finding disposition recorded; C-DEC-1 explicitly decided; no unresolved Blocker;
no unaccepted Major. Each accepted Major requires written rationale and a release condition. The decision record must identify this as owner
design review, without claiming independent participant evidence.

For S1, run the F4 participant round.

Record:

- version tested;
- anonymous participant slot, profile and independence attestation;
- task completion;
- wrong turns/hesitation;
- missed information;
- misunderstood controls/states;
- confidence about what happens next;
- findings/severity/disposition/retest.

**S1 pass:** two independent participants completed the round; no unresolved Blocker; no unaccepted Major.

## Gate H — High-fidelity reference

Only after Gate G:

- apply `touchline`;
- finalize shared-component usage;
- show full states;
- apply art slots/fallbacks;
- finalize copy roles/localization keys as appropriate;
- clearly mark future behavior.

**Pass:** design-ready; S0 high-fidelity images explicitly approved by the project owner.

## Gate I — Implementation handoff

Provide:

- journey/screen-state map;
- component mapping;
- focus order;
- data/read mapping;
- action/command mapping;
- navigation mapping;
- localization roles;
- asset slots;
- a11y behavior;
- QA Given/When/Then cases;
- blockers/deferred items.

**Pass:** an implementer can build the supported scope without inventing product behavior.

## Gate J — Implementation verification

Against the real implementation:

- verify hierarchy/states/transitions;
- verify public command paths only;
- verify presentation logic remains outside gate-invisible `MonoBehaviour`s;
- verify focus/keyboard;
- pseudo-locale/max text scale;
- fallback art;
- supported resolutions;
- real data extremes;
- required Unity-host/cert behavior.

**Pass:** implementation matches the validated UX and all named host/roadmap dependencies are closed for that journey.

---

# 6. S0 — PM-1 journey: play one match end-to-end

**Priority:** P0  
**Current graph owner:** `src/client-app/ClientScreenFlow.cs`  
**Current screen identities:** Main Menu, Tactics Setup, Match View, Post-Match Report

## 6.1 Current dependency state

Known before F1:

- P4b Unity render/camera/click binding code is landed and remains `HOST-UNVERIFIED`, but current evidence includes pinned-editor compilation plus tracked-scene Play-mode boot/render smoke; click-to-command and cert-host performance acceptance remain open;
- P5b UGUI shell is open;
- `MatchSetup` carries initial **team** tactics but no per-player `PlayerTactic` setup state/builder; live `SetPlayerTactic` exists, so pre-match Role/Duty/Instructions are a known blocked setup seam rather than an `UNKNOWN` capability;
- on-host P6 is open;
- therefore the shipping Unity PM-1 client cannot currently be launched;
- host-free command/session/render-decision logic exists;
- #37 match analytics exists;
- `match-viewer` and `match-client-web` provide real match presentation/reference behavior host-free.

## 6.2 Roadmap coupling

S0 does **not** wait for all Unity work before design, but the dependencies are explicit:

- **S0 Gates A–E:** host-free; proceed from code/spec/reference evidence.
- **S0 Gate F:** use a design prototype for the full flow; use `match-viewer`/`match-client-web` and captured real outputs to validate Match View data/behavior. Do not extend the browser client into a second shipping implementation.
- **S0 Gate G:** Anton Zymin reviews and explicitly approves the versioned images under F4.2.
- **S0 Gates H–I:** produce the approved visual reference and the implementation packet that directly feeds **B9b/P5b**.
- **Roadmap B8/P4b:** code, pinned-editor compilation and tracked-scene Play-mode boot/render smoke are complete. The row remains open only on the evidence the roadmap still names: click-to-select routed through the shipping P5b interaction path and the budgeted cert-host render-loop/performance capture. Do **not** repeat completed compile/scene-smoke work as if it were still absent; do not promote the partial evidence into Gate-J acceptance.
- **Roadmap B9b/P5b:** consumes the S0 Gate-I packet for the four-screen UGUI binding.
- **Roadmap B10/on-host P6:** verifies scene boot, 60 FPS rendering, live tactical input and render-loop certification.
- **S0 Gate J:** cannot pass until the relevant B8 host verification, B9b and B10 evidence exists.

This lets UX unblock P5b without pretending the client already exists.

## 6.3 S0 Gate-A audit specifics

Verify:

- five legal `ClientScreenFlow` moves;
- tactics/substitution command seams;
- live command marshaling path;
- match frame/read surfaces;
- P5a playback/control-state decisions;
- #37 report inputs;
- current save/new-game limitations for this PM-1-only flow;
- #48/#49/#51 current availability;
- P4b host verification status;
- P5b implementation status.

Output: desired-control table with `LIVE`, `DESIGNABLE`, `FUTURE-BLOCKED`, decorative, or removed.

## 6.4 S0 Gate-B flow

Current production target flow remains:

`Main Menu → Tactics Setup → Match View → Post-Match Report → Main Menu`

plus the existing Tactics Setup cancel/back edge.

UX may not add an abandon-match/back edge unless the current owning design/spec is changed through its own process.

## 6.5 S0 Gate-C/D priorities

### Main Menu

- action hierarchy based on actual supported state;
- unavailable action reason;
- settings access only if real/allocated;
- no key-art dependency.

### Tactics Setup

- reconcile `Tactics.html` with actual command/setup capabilities;
- eliminate or label controls with no seam;
- make readiness/start/cancel state explicit.

### Match View

- score/clock/match state;
- pitch/agent/ball readability;
- real playback state semantics;
- supported tactical/substitution intervention;
- event/full-time feedback;
- no UI-derived analytics or domain causality.

### Post-Match Report

- score/result;
- #37-backed core stats;
- explanatory hierarchy without claiming causal analysis not exposed by #37;
- return action.

## 6.6 S0 prototype vehicle

Use two layers:

1. **Design prototype** under `docs/design/` for the complete four-context journey and all test states.
2. **Real-data/reference check** using existing `match-viewer` / `match-client-web` output or captured real run data.

Do not modify those reference harnesses merely to make the prototype easier. Their role is to prevent a synthetic Match View from drifting away from actual match output.

## 6.7 S0 usability task

Review task goal:

> Prepare the team, start the match, identify what is happening, make one supported intervention, understand the final result, and return successfully.

No step-by-step instruction.

## 6.8 S0 Gate-I handoff target

The implementation packet explicitly targets P5b and names:

- existing `ClientScreens`/`ClientScreenFlow` mapping;
- view-model source per screen;
- dispatcher per actionable screen;
- P5a state decisions already owned outside the binding;
- visual/component/focus/a11y/localization requirements;
- host-only wiring that must decide nothing.

## 6.9 S0 Gate-J host acceptance

Gate J requires evidence that:

- P4b binding compiles/runs on the pinned host and its existing cert obligations pass;
- P5b four-screen UGUI binding is present and follows `ClientScreenFlow` rather than recreating navigation logic;
- on-host P6 scene/live-input/performance checks pass;
- the implemented UX passes pseudo-locale/text-scale/focus/fallback/resolution checks;
- no domain or navigation decision was moved into `MonoBehaviour` to make the design work.

---

# 7. S1 — PM-2 / Early Access journey: run a season loop

**Priority:** P1 / Early Access core

Target journey:

`Launch → New/Continue/Load → Career Home/Season → inspect/prepare/advance → Match → Report → Career Home/Season → Save/Continue`

## 7.1 Known starting state

Do not begin with the false assumption that #30 is absent.

F1 must verify the current state, starting from:

- `src/season-save/SeasonLoop.cs`;
- league/bootstrap types in `src/season-save/`;
- season save manager/codecs;
- `AdvanceAndPlayNextRound` and day/fixture progression;
- any current #30/player-facing projection/adapters;
- `ui-framework` intent catalogue/dispatchers;
- `client-app` screen catalogue and graph.

The expected gap is **presentation composition**, not necessarily domain behavior.

## 7.2 S1 entry conditions

### Design-ahead entry

S1 Gates A–C may begin after:

- F1 has classified the required PM-2 capabilities;
- F2 has separated current versus future career navigation;
- S0 work remains the higher-priority blocker path.

A `FUTURE-BLOCKED` capability may appear in a low-fidelity future-flow design only when labelled.

### Validation/high-fidelity priority entry

S1 Gates D–I become priority work after S0 has passed Gate G or the project owner explicitly determines that parallel S1 work cannot delay an unresolved S0 Blocker/Major.

**T0b Gate H renderer (effective on landing).** Prepare S1 high-fidelity images for the UI Toolkit screen binding. Use UGUI
for PM-2 season screens released under
[the career-lane rules](../tracking/ui-toolkit-presentation-design.md#41-pm-2-dependency-and-fallbacks).
The release carries through PM-2 career-lane acceptance.

### Gate-I condition

Full S1 implementation handoff requires every EA-critical control to have either:

- a real owning seam plus a named UI implementation path; or
- an explicit dependency item/owner that is part of the implementation plan.

It may not silently treat a spec-only or missing screen surface as live.

## 7.3 S1 Gate-A audit

Classify separately:

- league table read model;
- fixture/calendar read model;
- next-fixture/progression state;
- advance command seam;
- UI dispatcher/intent for advance;
- generated new-game bootstrap;
- new-game configuration actually required for EA;
- save capture/load/resume domain support;
- player-facing save browser/continue selection;
- career Home/Season `ScreenId` and navigation;
- post-match return target;
- settings/a11y persistence;
- #37 season/statistic inputs used by the surface.

This prevents both errors: "#30 is missing" and "#30 exists, therefore the UI exists."

## 7.4 Product decisions that UX cannot invent

Escalate if unresolved:

- exact EA new-game options;
- autosave/manual-save promise;
- incompatible-save promise;
- whether Continue auto-selects or opens a picker;
- exact semantic of advance-to-next-day/event/match;
- mandatory blockers before advance.

UX designs the interaction after the product/domain decision; it does not decide the domain rule via a button label.

## 7.5 Career Home information hierarchy

The Home/Season surface should answer:

1. What changed?
2. What needs attention?
3. What is next?
4. What can I do before then?
5. How do I progress?

Candidate modules are admitted only when their data is `LIVE`/`DESIGNABLE` or explicitly future-labelled.

### Schedule candidate

Career Home presents fixture and calendar rows as read-only text. Keyboard focus moves through
Schedule, Fixtures, Calendar and the week controls. In pinned-host S1 validation, use keyboard only
to find the next opponent, date and venue, then browse a later week and return to the current week.
Verify that the rows remain readable at 100% and 200% text scale and that focus stays visible.
Record whether finding and reading fixtures requires individually focusable rows before closing the
schedule UX item.

**Result (November 19, 2026, pinned host, [evidence](../tracking/evidence/host-ad8d4f80-20261119/README.md)).**
At 1280×720 the keyboard-only task passed at 100%: the summary and the first fixture row name the next
opponent, date and venue, week browsing works, and the focus ring was visible at every stop. At 200%, the
unpaged 38-row list sat between Calendar and the first save control, and rows 11–25 never came on screen
without a mouse. One read-only block was therefore not enough. The owner chose paging over individually
focusable rows. The list shows eight fixtures under a position heading, with *Earlier fixtures*, *Upcoming
fixtures* and *Later fixtures* controls that follow the calendar's boundary-focus rule. Re-run at both
scales, every line of every page was fully on screen at some stop in a Tab cycle, measured on the
rendered line bounds. Rows stay read-only text. Shift+Tab, long
club names and other window sizes were not verified in this run.

**Standings (November 20, 2026, pinned host, [evidence](../tracking/evidence/host-52d1f000-standings-20261120/README.md)).** The league table was
read-only text after the last Career Home control, so no key scrolled it into view. At 200%, no row was
ever fully on screen during a Tab cycle; at 100%, 1366×768, only 2 of 21 were. The owner chose the #551
answer. The table shows eight rows under a *Positions 9 to 16 of 20* heading, with *Higher positions*,
*Your position* and *Lower positions* controls after the rows. *Your position* is the default page. Re-run,
every page was fully readable by keyboard at 100% and 200% at 1366×768 and 1920×1080. With 62-character
names and expanded copy at 1366×768 and 200%, two pages missed their heading and two rows. Review fixes
in the same PR made the page heading and rows one Tab stop. Focus shows its top even when the page is
taller than the window, and Down/Up scroll it. A page change also keeps the focused control in view.
Re-run, every page was readable at all three text settings and both sizes.

## 7.6 S1 usability tasks

**November 4 owner scope amendment (roadmap D-11):** interactive career matches and coach
delegation wait together until staff ships. Current S1 validates PM-2's existing Home round-resolution
journey. All eight task IDs/outcomes remain prescribed; the preparation/round tasks below are
explicitly re-scoped, not omitted. The later interactive/delegation journey needs a separate
contract/source-backed UX delta. This amendment grants no Gate-F/G/J pass or participant waiver.

Two participants attempt, at minimum:

- start or resume the supported career mode;
- identify next match and league position;
- inspect the admitted next-fixture readiness context (Home/fixture/squad information, without requiring career Tactics Setup);
- progress correctly;
- resolve a round from Career Home and read its result/table feedback;
- understand the changed table/result;
- save/quit/resume according to the product promise;
- find settings/accessibility.

## 7.7 S1 acceptance

A player can complete repeated league rounds without developer knowledge of #30 internals and without guessing which action progresses time.

---

# 8. S2 — PM-3/deeper management journeys

S2 is never one mega-slice.

Each capability starts at Gate A and activates only when its owning system has a real implementation/read/action surface appropriate to the journey.

Candidate journeys:

- squad inspection/selection — #27 + real selection seam;
- training/progression — #28/#29 wired behavior/action;
- injuries/availability — #41 presentation surface;
- transfers/contracts — #31 implementation plus finance constraints;
- scouting — #32 implementation/read/action surface;
- staff/finances/board/world — owning assemblies/surfaces as they land;
- match highlights viewing mode — owner request, unscheduled; Gate A and draft Gate B in
  [ux-match-highlights.md](ux-match-highlights.md).

A specification is enough for conceptual research but not an implementation handoff.

No S2 high-fidelity work may delay unresolved S0/S1 Early Access work.

## 8.1 Provisional implementation state — to be confirmed, not assumed, at F1.1

Recorded September 6, 2026 by symbol search over `src/`, **not** by folder naming — the #30 lesson in §2 applies to this table as much as to S1, and this is a starting hypothesis for F1.1 to verify, not a finding:

| Capability | Provisional state | Evidence |
|---|---|---|
| Squad inspection/selection (#27) | implementation present | `player-database`, `LineupSelector`, `PlayerAttributeProjection` |
| Training/progression (#28/#29) | implementation present (T0) | `src/training-system/`, `src/player-progression/` |
| Injuries/availability (#41) | implementation present (T0) | `src/injuries-medical/` |
| **Board objectives** | **partially present** | `BoardState`, `BoardObjective` in `src/season-save/` — another capability living under a differently-named assembly |
| Transfers/contracts (#31) | **DESIGNABLE / LIVE (host-free) / HOST-UNVERIFIED** | November 5 refresh: `src/transfers/` T0–T2, `SeasonLoop.SubmitTransferBid` / `DiagnoseTransferBid`, client market/source/coordinator; Unity pages pending |
| Scouting (#32) | **implementation-absent** | no matching type in `src/` |
| Finances / wages | **DESIGNABLE / LIVE (host-free) / HOST-UNVERIFIED** | November 5 refresh: `src/club-finances/`, `SeasonLoop.FinanceView`, `ClubFinancesSource`; wage-bill producer remains absent (#40 KD-5) |
| Staff | **implementation-absent** | no matching type in `src/` |

The remaining implementation-absent rows (scouting and staff) stay `FUTURE-BLOCKED`: research is permitted,
an implementation handoff is not. Transfers and finances now have owner seams and host-free client code;
their Gate A and draft Gates B–C are in [ux-s2-transfers-finances.md](ux-s2-transfers-finances.md).
The November 5 refresh supersedes only those two September hypotheses. It supplies no Unity-host or UX
acceptance evidence; every capability remains gated on its actual implementation and verification.

---

# 9. Parallel-work matrix

| Stream | Can proceed before UX Gate I | UX handoff | UX must not assume |
|---|---|---|---|
| Backend/sim | yes | Gate A exposes missing/available seams | mockup creates domain behavior |
| Unity client | P4b host work and host-free client work continue | S0 Gate I feeds P5b | design screenshot is runtime authority |
| Art | pipeline/style/fallback work | Gates C/E slots; H final usage | final art exists |
| Localization | infrastructure/pseudo-locale | C/D string roles; E validation | English widths are fixed |
| Accessibility | settings/infrastructure | F3/E/J renderer expectations | ad-hoc per-screen application |
| Audio | infrastructure/cue language | E/H caption/feedback placement | audio carries essential state |
| QA | general infrastructure | D/F/I behavior cases | screenshot comparison is sufficient |

---

# 10. Ownership and effort

## 10.1 Role owners

- UX workstream: artifacts, flows, prototypes, findings, handoffs.
- Project owner: release cut, accepted Major findings, unresolved product decisions.
- Owning domain/client subsystem: truth of read/action seams.
- Unity client workstream: P5b implementation.
- Certification/Unity-host workstream: B8/B10 on-host verification.
- QA: implementation acceptance execution with UX cases.

## 10.2 Active UX effort bands

Assuming one primary UX contributor; excludes external waiting:

- F1: 3–4 working days (revised up from 1–2 at v1.2 — F1.1 spans `ui-framework`, `client-app`, `match-client-core`, `match-client-unity`, `season-save`, `match-analytics` and five spec surfaces, and the dependency review that produced v1.1 demonstrated that establishing what actually exists here is slower than it looks: two of its nine findings were wrong about implementation state);
- F2: 0.5–1 day;
- F3: 1–2 days;
- F4: 0.5–1 day;
- S0 A–E: 2–4 days;
- S0 F–G: 2–4 days;
- S0 H–I: 2–3 days;
- S0 J: external implementation/host dependency;
- S1 A–E: 3–5 days;
- S1 F–G: 2–4 days;
- S1 H–I: 2–4 days;
- S1 J: implementation-dependent.

These are planning estimates, not release commitments.

---

# 11. QA handoff

For every journey, QA receives behavior cases using:

- **Given:** starting state/data/resolution/input mode;
- **When:** player attempts task/action;
- **Then:** visible state, navigation, focus, feedback and command/read class;
- **And:** forbidden/phantom behavior does not occur.

Required classes:

- happy path;
- invalid/disabled;
- loading/empty/error;
- keyboard;
- pseudo-locale/max text scale;
- missing-art fallback;
- smallest supported layout;
- relevant real-data extreme.

Visual regression may supplement, never replace, behavior checks.

---

# 12. UX finding ledger

Record:

- journey;
- gate;
- severity;
- evidence;
- owner;
- disposition;
- release condition;
- retest result.

Disposition:

- `FIX NOW`;
- `ACCEPT FOR CURRENT GATE`;
- `DEFER TO P2/P3`;
- `BLOCKED BY DOMAIN/CLIENT IMPLEMENTATION`;
- `INVALID / NOT REPRODUCED`.

A deferred Major must name a concrete milestone/condition; "later polish" is invalid.

---

# 13. Change control after handoff

After Gate H/I:

- usability/accessibility defect fixes reopen the relevant gate;
- cosmetic preference changes normally defer;
- navigation/action changes return to A/B;
- new domain mutation needs return to Gate A and the owning system;
- journey packet version records the change;
- under the T0b amendment, a renderer rebuild of an S0-accepted screen reruns all renderer-sensitive Gate J checks and needs
  explicit owner re-acceptance before it replaces the current screen. The mixed Match View reruns
  full Gate J after its pinned-host focus handoff entry check. See
  [the UI Toolkit presentation plan](../tracking/ui-toolkit-presentation-design.md#3-owner-questions).

---

# 14. Exact first sequence after F0 closes

**Current next step: validate the merged P5b screens on main on the pinned host.**
The four screens merged to main October 8 through #489 at `1c8366d`, before any Unity compile.
Run the [screens record](../tracking/p5b-screens-validation.md) v0.11 procedure against main:
Unity compile and EditMode, Editor-regenerated package lock, real-client I-Q01–19, then B8
profiling. A Unity failure is fixed forward on main. B8/B9b/B10/Gate J remain open.

**Prior next step, October 8, 2026 (superseded by the #489 merge): validate the complete P5b screens on the pinned host.**
The coordinator has the October 7 pinned-host acceptance in [its validation record](../tracking/p5b-lifecycle-validation.md) v0.5.
L2 merged October 8 through #487 at 574b0344. The four screens now have an
[implemented candidate and host procedure](../tracking/p5b-screens-validation.md) v0.1.
All real-client I-Q01–19 and B8/B9b/B10/Gate J remain open; no new product decision or
reopening of approved H/I is inferred from source implementation.

**Prior next step, October 6, 2026 (coordinator work completed): implement the consumed P5b lifecycle/identity slice.**
#478 landed Gate-I technical handoff PASS and owner acceptance at fafb63fc.
#470 foundation then merged October 5 at f276f700 from 509a9f5d after CI run
37264147436 passed and recorded Unity 6000.4.9f1 compile/ClientApp 26/26 evidence.
The merged tree matches the tested head. The source-audited
[P5b lifecycle/identity plan](../tracking/p5b-lifecycle-identity-plan.md) v0.2
allocates the shell lifecycle consumer, renderer Attach/detach, authored identity,
analytics publication and teardown; no internal/opt-in demo ownership remains in
the target. Full time freezes Match View; report navigation requires acknowledgement.
#49 L2 precedes localized copy/scale/screens. All I-Q01–19 and complete
B8/B9b/B10/Gate-J evidence remain due. Approved 36-name fixture, 100–200% text
size, client formatter and H v0.2 pins remain unchanged.

**Prior next-step statement, October 4, 2026 (completed by #478/#470):**
**Current next step: land the reviewed Gate-I record, then refresh #470 and begin the consumed implementation sequence.**
Gate I PASS is recorded in journey §14.11 at reviewed PR #478 head e8ffd89. The owner
approved distinct demo squads, 100–200% text size, the client formatter and the exact
36 names. Binding contracts §§2–5 specify their producers/consumers and reference deltas.
The eleven Gate-I deliverables require no additional product behavior decision. H v0.2
remains approved at a1044d5; prior G/H decisions, hashes and evidence remain unchanged.
Main's #470 Gate-I block clears only when #478 lands. Refresh #470 onto then-current main,
reconcile tracking, run fresh CI and compile its exact head in Unity 6000.4.9f1 before merge.
#49 L2 precedes localized screens; lifecycle/identity and copy/scale/screens follow contracts
§5. All I-Q01–19 and B8/B9b/B10/Gate-J evidence remain due. No merge or runtime acceptance
is inferred. The original first sequence remains for traceability.


1. **F1.1 — current capability matrix.** First explicitly resolve the P4b/P5b/P6 host/client state and #30 `season-save` state that triggered this review.
2. **F1.2 — mockup reconciliation.** Begin with `Tactics.html` and provisional `Main Menu.html`.
3. **F1.4 — PM-1/PM-2 task hierarchy and EA priority.**
4. **F2 — record the existing `ClientScreenFlow`; produce separate future career-shell map.**
5. **F3 — audit only S0-required component/state/a11y/localization/fallback primitives.**
6. **F4 — write scripts, severity ledger and the review mechanism.** S0 uses owner image review under the September 30 decision; the earlier anonymous S0 slots are superseded.
7. **S0 Gate A — COMPLETE September 21, 2026.** The reconciled dependency/control audit is `ux-s0-pm1-journey.md` v0.4.
8. **S0 Gate B — COMPLETE September 28, 2026 (owner-confirmed September 28, 2026).** The task flow is `ux-s0-pm1-journey.md` v0.5 §7. It also corrects Gate A's A-10: Formation has no simulation consumer, so S0's pre-match choice is Mentality.
9. **S0 Gates C–E — COMPLETE September 30, 2026.** `ux-s0-pm1-journey.md` v0.14 §§9–11 records monochrome wireframes, state matrix and executed resilience evidence.
10. **S0 Gate F — COMPLETE September 30, 2026.** The complete vehicle and critical-state evidence are in `docs/design/s0-prototype/`; the owner's September 30 review decision removes the pre-F tester prerequisite.
11. **S0 Gate G — PASS September 30, 2026.** Anton Zymin approved prototype v0.4 at `13c2c09`, all 18 PDFs, and accepted the owner decisions with carried-Major reasons/release conditions. Durable record: `ux-validation-protocol.md` §9.1.
12. **S0 Gate G for v0.5 — PASS September 30, 2026.** Anton Zymin approved the corrected full-time statistics-fault image at `0e8bd2b`, carrying the other 18 forward from approved v0.4 apart from version text. Protocol §9.1.1 pins the image/source hashes and actual confirmation. Baseline 85-check run and focused three-check delta remain unchanged.
13. **S0 Gate H — PASS September 30, 2026.** Anton Zymin replied “images approved” to all 23 H v0.1 views at `4a6220c`. Protocol §9.1.2 records actual confirmation, all 46 image/seven executable-source hashes and preserved 90-check evidence. Packet §13 closes S0-H-001–004 and accepts the H shirt identity recheck; production names/feedback obligations remain.
14. **S0 Gate H v0.2 — PASS October 1, 2026.** Anton Zymin replied “images approved” to all 23 v0.2 views at `a1044d5`. Protocol §9.1.3 pins actual confirmation/time, 46 images, seven sources and walkthrough hash. The unchanged run UX-H-S0-20261001-02 supplies 99 passing checks; prior v0.1 approval/evidence remain intact.
15. **S0 Gate I — PASS October 4, 2026 (technical handoff review).** Journey §14.11 reviews all eleven deliverables and the binding/reference contracts at e8ffd89. The owner decisions remain in §14.10; main release follows #478 landing. #470 needs refresh, fresh CI and exact-head pinned compile before merge. All production QA and host acceptance remain due.

The existing Main Menu reference was revisited at H; its admitted demo-only entry and art fallback are included in the approved image set.

---

# 15. Definition of implementation-ready

A journey is implementation-ready only at Gate I.

For S0 specifically, Gate I means **ready for P5b implementation**, not "PM-1 shipped." Shipping/acceptance still requires Gate J and the named B8/B9b/B10 evidence.

For S1, Gate I cannot contain an unlabeled future control. Every EA-critical dependency has a real surface or a named owner/implementation dependency.

---

# 16. Final readiness critique

After the external dependency review, the plan now has no remaining structural escape hatch:

- current client navigation is inherited, not re-designed;
- landed-code versus host-verification state is explicit;
- S0 has a named consumer and cert path;
- #30 status is measured correctly rather than inferred from a folder name;
- S1 can design ahead without pretending future UI surfaces are live;
- Gate G requires explicit owner image approval for S0 and two independent participants for S1;
- host-free prototype validation uses the existing real-match reference surfaces without turning them into a second shipping client;
- ownership and effort are bounded;
- gates are defined once;
- F1 remains the correct first substantive action.

That prerequisite — repository tracking/discoverability close-out under F0 — **landed September 6, 2026** (`CHANGELOG.md`, `open-issues.md` 21 → 22 active, `file-manifest.md`, `project-reference.md`), so **F1 may begin now**.

Three things are deliberately **not** F1 gates, having been mis-stated as such in the close-out's first draft and corrected at v1.2:

- **PR draft status.** #362 remaining draft is a review-state fact, not a technical dependency. F1 is evidence-gathering against the tree and needs no acceptance decision to proceed.
- **B8 → B9b → B10 host ordering.** It is the recommended implementation sequence and a real dependency for S0 Gates I/J, but it constrains nothing in the F1 capability audit.
- **Gate-G tester recruitment.** S0 uses owner image review under F4.2. S1 retains the anonymous
  participant mechanism; recruitment is not an F1 gate.

---

# 17. Owner acceptance

**September 30, 2026 amendment:** F4.2 records the owner-directed S0 image-review route.
The September 9/11 acceptance and participant limits below are historical decisions superseded
for S0 by that amendment. They do not reinstate a tester prerequisite or count as image approval.

**The project owner accepted this UX planning package on September 9, 2026.** The acceptance covers the package as it stands at this revision: `ux-high-level-plan.md` v1.2, this plan at v1.4, and the F1–F3 outputs `ux-baseline-evidence.md` v0.3, `ux-experience-architecture.md` v0.1 and `ux-shared-system.md` v0.3 (since advanced to v0.4 by the September 11 status-authority correction).

**What it releases.** The acceptance condition recorded against S0-C in `open-issues.md` since F0 is
discharged, so substantial UX *production* from S0-C onward is authorized to proceed under this
plan's gates. At the September 9 acceptance, F4 remained the next work package. The September 11
v1.5 revision records the owner/privacy decisions and separately relaxes F4 participant-availability
timing from F4 exit to pre-Gate-F; under that revised rule F4 is complete and the workstream advances to S0 Gate A.

**What it does not release.** Acceptance is of the plan, not of any outcome the plan still has to earn:

- every Gate A–J pass criterion in §5 stands unchanged, and acceptance is not a pass at any of them;
- **Gate G still binds at two independent participants** (§5, §6.7) and the removed "provisional" bypass is not reinstated;
- **S0 Gate J remains unreachable** until the B8/P4b host verification → B9b/P5b → B10/P6 evidence exists (§6.9, §15); acceptance supplies none of it;
- the acceptance itself did not assign the §10.1 UX-workstream role or waive Gate-G participants;
  subsequent September 11 decisions assign Anton Zymin, make participant identities private, and
  leave the two real independent completions binding at Gate G;
- no simulation, view-model, command, save or navigation contract is created, and the career-return move F2 identified is still owed by the client workstream, not by UX;
- **S2 is capability-gated:** the Transfers/Finances rows in §8.1 are DESIGNABLE with LIVE host-free code
  and HOST-UNVERIFIED rendering; absent scouting/staff capabilities remain `FUTURE-BLOCKED`.

Acceptance is a dated project-owner decision recorded here, in `docs/tracking/open-issues.md`, `docs/tracking/CHANGELOG.md` and `docs/tracking/file-manifest.md`. It is not an agent's to record, infer or extend.

---

## Version History

| Version | Date | Change |
|---|---|---|
| 1.0 | September 4, 2026 | Detailed plan after three internal critique/revision rounds. |
| 1.1 | September 4, 2026 | External dependency-review revision: corrected P4b/#30 state; inherited current client-plan authority; tied S0 Gate I to P5b and Gate J to B8/B9b/B10; made Gate G binding at two independent participants; added real-data prototype strategy, role ownership, effort bands, S1 design-ahead conditions, and tracking close-out as the only prerequisite to F1. |
| 1.2 | September 6, 2026 | F0 closed and F1 unblocked. F1's effort band revised 1–2 → **3–4 working days**. New §8.1 records the provisional S2 implementation state by symbol search with its evidence column, including two findings a folder-name search would have got backwards: board objectives are **present** in `src/season-save/`, while transfers, scouting, finances and staff are implementation-absent. Reaffirms that the tracking close-out was F1's only prerequisite — PR draft status, B8/B9b/B10 host ordering and Gate-G tester recruitment (which §4 already places in F4) are **not** F1 gates. |
| 1.3 | September 7, 2026 | F1, F2 and F3 complete; status advanced to *F0–F3 COMPLETE; F4 NEXT*. Outputs: `ux-baseline-evidence.md` v0.3 (F1), `ux-experience-architecture.md` v0.1 (F2), `ux-shared-system.md` v0.3 (F3). **Also corrects a header/version-history desync introduced at v1.2:** that revision appended its history row and edited the status line but left `**Version:**` at 1.1 and `**Last Updated:**` at September 4, so the file's own header contradicted the manifest, changelog and open-issues entries that all cited it as v1.2. Both fields are re-derived here. |
| 1.4 | September 9, 2026 | **Owner acceptance of the UX planning package, recorded September 9, 2026**, discharging the condition `open-issues.md` had held open since F0. New **§17** states the scope of that acceptance and, more importantly, its limits: Gates A–J are unchanged and unpassed, Gate G still binds at two independent participants, S0 Gate J is still unreachable without B8/B9b/B10 host evidence, the §10.1 role owner and Gate-G participants are still F4 outputs, and §8.1's `FUTURE-BLOCKED` S2 rows are unmoved. Status line advanced accordingly; F4 remains the next work package. Landed alongside `ux-high-level-plan.md` v1.2, which reconciled its §8 F1 band to §10.2's 3–4 working days. |
| 1.5 | September 11, 2026 | Records the project owner's privacy decision: participant names/contact details are omitted from repository evidence and stable anonymous slots are used instead. Separately, this revision deliberately relaxes F4 exit timing from v1.4: participant availability is now owner-attested before Gate F rather than required at F4 exit. Gate G itself is unchanged — two independent completions remain mandatory, with no bypass to H/I. Status advances to **F0–F4 COMPLETE; S0 GATE A NEXT** under that revised timing rule. |
| 1.6 | September 21, 2026 | S0 Gate A closes through reconciled PR #406 / `ux-s0-pm1-journey.md` v0.2 and the execution sequence advances to Gate B. The reconciliation also corrects the plan's current P4b evidence from “never compiled/run” to the September 12 compile plus September 13 tracked-scene Play-mode boot/render smoke result; full host acceptance still waits on click-to-command and cert-host render-loop/performance evidence. No Gate E–J rule, participant requirement, P5b release gate or S1/S2 scope changes. |
| 1.7 | September 21, 2026 | PR #406 review correction. §6.1 records that per-player Role/Duty/Instructions have a bounded `PlayerTactic` vocabulary and a live `SetPlayerTactic` command but **no pre-match `MatchSetup` persistence/builder**, so Gate B may not invent that setup seam. §6.2 reconciles B8 with the roadmap's September 13 state: pinned-editor compile plus tracked-scene boot/render smoke are already complete; only the shipping click path and cert-host render-loop/performance capture remain for B8 acceptance. Gate A remains complete through journey packet v0.3; Gate B remains next. |
| 1.8 | September 21, 2026 | Review closeout pointer sync after `ux-s0-pm1-journey.md` advances to v0.4. The execution sequence and Gate-A result are unchanged; the v0.4 packet only corrects maintained authority pointers and distinguishes `UNWIRED` existing-contract binding gaps from `FUTURE-BLOCKED` missing contract/state/runtime capabilities. Gate B remains next. |
| 1.9 | September 28, 2026 | S0 Gate B closes through `ux-s0-pm1-journey.md` v0.5 §7 (owner-confirmed September 28, 2026) and §14 advances to Gate C. The Gate-B re-check corrects a Gate-A overstatement: `TeamTactic.Formation` is serialized and parsed but read by no simulation system, so S0's one pre-match choice is Mentality (read by the Decision Tree risk multiplier and the engine's defensive-line bias). Gate A's verdict and zero-`UNKNOWN` result stand. The project owner explicitly confirmed B-DEC-1/2/5 (home side, existing AI manager for the opponent, full time as the authoritative transition with the report control as acknowledgement only) on September 28, 2026. P5b remains gated on Gate I. |
| 1.10 | September 30, 2026 | Status sync to S0 packet v0.6: C–E complete with executed prototype evidence; F deliverable ready, formal opening/pass pending both pre-F participant attestations. Gate definitions/participant rules unchanged; G/H/I remain unpassed and #470 blocked. |
| 1.11 | September 30, 2026 | Pointer sync to S0 packet v0.7 after PR #473 review: initial Gate-E pass withdrawn, focus/disclosure Majors fixed and retested in 74-check v0.2 run. F attestation prerequisites and G/H/I sequencing unchanged. |
| 1.12 | September 30, 2026 | Owner-directed S0 image review replaces independent tester recruitment, attestations and sessions. S0 F closes on the existing complete vehicle; G awaits explicit owner image approval and finding dispositions. H images also receive owner review before I. S1 participant mechanism and Gate-J production verification retained. |
| 1.13 | September 30, 2026 | Makes S0 G closure explicit: complete image coverage, every finding disposition, C-DEC-1 decision and written rationale/release condition for accepted Majors. G opens H; H needs separate owner image approval before I. Packet v0.9 adds missing interaction views and visual fixes. |
| 1.14 | September 30, 2026 | Syncs current packet pointer to v0.10 after image-review cleanup; pending owner decisions and H/I follow-ups remain in the packet. Gate rules unchanged. |
| 1.15 | September 30, 2026 | Records G PASS and H OPEN after actual owner decisions/image approval pinned to v0.4 / 13c2c09. I/#470 remain blocked until separate H approval. Current packet pointer and next-step sequence updated; gate rules unchanged. |
| 1.16 | September 30, 2026 | Syncs current v0.5 correction/evidence pointer and G re-review / H-paused status. Preserves actual v0.4 approval and owner decisions. I/#470 remain blocked; gate rules unchanged. |
| 1.17 | September 30, 2026 | Fixes the full-time fault report-note contradiction with three focused checks and one regenerated image. Narrows pending v0.5 review to that image; carries the other 18 from approved v0.4 apart from version text. Adds disabled Close statistics to H backlog. Original approval and accepted decisions preserved; no new approval inferred. |
| 1.18 | September 30, 2026 | Records actual owner approval of the corrected v0.5 full-time fault image at 0e8bd2b, carrying the other 18 forward from approved v0.4 apart from version text. G PASS; H OPEN; I/#470 blocked on separately approved H images. Documents-only recording preserves reviewed source, PDFs and evidence. |
| 1.19 | September 30, 2026 | H v0.1 reference ready on PR #473 base: 23 image pairs / 90 checks, carried findings fixed/retested. H remains OPEN pending separate owner image approval; I/#470 blocked. |
| 1.20 | September 30, 2026 | H v0.1 separately owner-approved at 4a6220c, all 23 views. H PASS; I OPEN for implementation handoff; #470 remains blocked until I passes. |
| 1.21 | October 1, 2026 | Current next step is separate review of corrected H v0.2 (99 checks, 23 image pairs); I on hold for this revision. Actual v0.1 approval and prior version-history rows preserved. |
| 1.22 | October 1, 2026 | Corrects the author-imposed I hold: H PASS / I OPEN remain valid for pinned v0.1. Review of v0.2 is the proposed next action; its adoption requires separate approval. No new owner decision or gate pass inferred. |
| 1.23 | October 1, 2026 | Records actual H v0.2 image approval at a1044d5; I remains OPEN and adopts v0.2 for handoff. Prior approvals/history preserved; #470 still blocked on completed I. |
| 1.24 | October 1, 2026 | Starts S0 Gate I through journey packet §14 with the complete handoff draft and planned implementation QA; identifies identity and scale-allocation blockers. Current next step is review/reconciliation, I IN PROGRESS, #470 remains blocked. Gate definitions, actual H approval and historical sequence unchanged. |
| 1.25 | October 1, 2026 | PR #476 review sync: adds dynamic UI formatting allocation S0-I-003 to the handoff completion conditions alongside identity/scale. I remains IN PROGRESS; #470 remains blocked; gate definitions and prior approvals unchanged. |
| 1.26 | October 3, 2026 | Records the actual B/C/A owner choices in journey §14.10. Current next step is remaining contract/reference completion and final Gate-I review, not repeated product decisions. I IN PROGRESS and #470 blocked; gate definitions/earlier approvals unchanged. |
| 1.27 | October 3, 2026 | Defines the next action as final Gate-I mapping/reference review of the binding-contract proposals, with verdict recording still due. Product choices and prior approvals preserved; I IN PROGRESS, #470 blocked, Gate J requires real implementation evidence. |
| 1.28 | October 4, 2026 | Records technical S0 Gate-I handoff PASS at e8ffd89 and advances next action to landing the verdict then consumed client/localization work. #470 main release follows #478 landing; refresh/CI/pinned compile and Gate J remain due. Gate definitions and prior owner approvals unchanged. |
| 1.29 | October 5, 2026 | Records #470 foundation merged at f276f700 and routes consumed lifecycle/identity implementation to the source-audited plan. Preserves previous sequence and all gate/approval/QA contracts. |
| 1.30 | October 5, 2026 | PR #479 review corrections advance the consumed implementation pointer to v0.2; B9b screen/navigation scope and analytics locking, observer-slot and dependency obligations are explicit. Gate definitions, owner approvals and planned QA unchanged. |
| 1.31 | October 8, 2026 | Sequences exact-head host validation after L2 merged and the complete P5b screen candidate; runtime/cert gates remain open. |
| 1.32 | October 8, 2026 | Records the #489 merge of the P5b screens to main at `1c8366d` ahead of host acceptance; the current next step is the pinned-host run against main (screens record v0.11). Corrects the header, which still read v1.30 after the v1.31 row. Gates, approvals and QA unchanged. |
| 1.33 | October 19, 2026 | S0 Gate-J technical review against the real client on the pinned host: FAIL on two substitution-contract gaps (J-01 keeper pairs, J-02 Law 3 windows). B8/B10 host obligations discharged. Owner items J-04 (visual) and J-05 (10× delivers about 5.5×) remain. Record: `docs/tracking/p5b-real-client-acceptance.md`. Gate definitions unchanged. |
| 1.34 | October 22, 2026 | S0 Gate J: the owner's October 20 decisions are implemented and host-verified (J-01 greyed goalkeeper pairs with reasons, J-02 typed refusal rows with the button kept, J-04 H v0.2 skin with whole-pitch view and statistics in the rail). Technical verdict CONDITIONAL PASS. Record: `docs/tracking/p5b-real-client-acceptance.md` v0.2. |
| 1.35 | October 30, 2026 | S0 Gate J **ACCEPTED**: the B8/B10 re-capture and an uninterrupted I-Q15 pass on the H v0.2 skin (October 29), the owner's wording approval and J-04 visual acceptance (October 28) and J-05 (PR #520, merged `642294d1`; 10× at 601–602 ticks/s) completed §7 of [`p5b-real-client-acceptance.md`](../tracking/p5b-real-client-acceptance.md); the owner signed off on October 30 (record v0.15 §19). |
| 1.36 | November 4, 2026 | Apply owner D-11 deferral of interactive career/delegation until staff; current S1 retains all eight tasks with readiness inspection, Home round/result feedback and between-round save/resume. Update current D-14 release-target pointer. No gate verdict or prior approval/evidence changed. |
| 1.37 | 2026-11-05 | T5: refresh authoritative S2 transfer/finance status and link the supplement; host gates unchanged. |
| 1.40 | November 20, 2026 | Record the standings keyboard-reach gap and the owner's paging fix. |
| 1.42 | December 23, 2026 | Link the draft match highlights design as an unscheduled S2 candidate journey; no gate status changed. |
| 1.41 | November 30, 2026 | T0b: record the S1 Gate H renderer and the Gate J and owner re-acceptance requirements for S0 rebuilds. |
| 1.39 | November 19, 2026 | Record the schedule keyboard run: 200% reach gap, owner's paging decision and the passing re-run. |
| 1.38 | November 19, 2026 | Record the Career Home schedule candidate and its pinned-host keyboard and text-scale acceptance checks. |
