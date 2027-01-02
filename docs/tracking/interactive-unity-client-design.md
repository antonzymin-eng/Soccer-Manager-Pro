# Interactive Unity Client — High-Level Implementation Plan

**Last Updated:** January 1, 2027 (v0.61 — §5-P7: Delete finishes an interrupted overwrite first, whatever state the slot reads.)
**Last Updated (prior):** December 31, 2026 (v0.60 — §5-P7: Delete refuses a save whose description belongs to another save; arrow keys on column headings do not sort.)
**Last Updated (prior):** December 31, 2026 (v0.59 — §5-P7: the squad, league and fixture tables take the player's own columns; Squad shows each starter's place in the tactic.)
**Last Updated (prior):** December 31, 2026 (v0.58 — §5-P7: Squad is one table with filters, sorting and player details; the Availability screen is retired.)
**Last Updated (prior):** December 31, 2026 (v0.57 — §5-P7: a month calendar opened from the date; seasons named by years; Delete compares the save's contents.)
**Last Updated (prior):** December 31, 2026 (v0.56 — §5-P7: Fixtures has filters, past seasons and match details; Delete removes only the save that was confirmed.)
**Last Updated (prior):** December 31, 2026 (v0.55 — §5-P7: Load career shows save cards in a window, and a save can be deleted.)

**Last Updated (prior):** December 30, 2026 (v0.54 — §5-P7: scores of the whole season, kept after a load; form latest on the left.)

**Last Updated (prior):** December 30, 2026 (v0.53 — §5-P7: the mockup's five season tabs, dates and Career Home cards.)

**Last Updated (prior):** December 29, 2026 (v0.52 — §5-P7: New Career places for club identity, history, facilities and money.)

**Last Updated (prior):** December 29, 2026 (v0.51 — §5-P7: Main Menu highlight, Options, Credits and Exit game; New Career club details.)

**Last Updated (prior):** December 28, 2026 (v0.50 — §5-P5b: Match View fills the window, or shows movable windows without a pitch.)

**Last Updated (prior):** December 21, 2026 (v0.48 — The PM-2 Squad and Availability pinned-host checks pass at `1b7c8810`.)

**Last Updated (prior):** December 21, 2026 (v0.47 — Allocate the PM-2 Squad and Availability screens and record the host checks.)

**Last Updated (prior):** November 30, 2026 (v0.46 — T0b: renderer binding for later P7 screens.)

**Last Updated (prior):** November 25, 2026 (v0.45 — §5-P7 D-P7-2: a career load checks the save against its sidecar digest and marks a mismatched slot Damaged.)

**Last Updated (prior):** November 20, 2026 (v0.44 — §5-P7b career startup accepted on the pinned host; Career on in the tracked scene.)

**Last Updated (prior):** November 18, 2026 (v0.43 — §5-P7 cooperative career shutdown and write admission.)

**Last Updated (prior):** November 5, 2026 (v0.42 — T5: §5-P8 as built after AR-2 T1–T4; owner preflight, visible projection failures and regression coverage.)

> **Created:** 2026-07-23
> **Status:** DESIGN SUPPLEMENT — plan adversarial-review CONVERGED (AR-1 3H+2M+1L → AR-2 0H+0M+3L →
> AR-3 1H+2M+1L → AR-4 clean → AR-5 0H+2M+3L → AR-6 clean → AR-7 1H+2M+1L → AR-8 clean, see Version
> History); **P0 host-free foundations LANDED 2026-07-24** (the two assemblies, the CI-gate exclusion,
> the streamer seams, the speed-cap raise, `MatchClientConstants`, `MatchSession`, and the host-free
> deterministic command channel — `ManagerCommandQueue` / `MatchClientDriver` / tick-stamped log — with
> head-less tests; see §5-P0/§5-P2 and the Version History v0.7 row). Full dotnet gate not runnable in
> this environment (the network policy blocks the .NET SDK download — the same "runs in CI on push"
> constraint the tree records elsewhere); verified by exhaustive manual review + the `generate_projects.py`
> exclusion confirmed to keep `match-client-unity` out of the shim walk while `match-client-core` stays in.
>
> **UPDATE 2026-08-03 — P1 and P3 also LANDED (2026-07-27); this header and §12 had not been synced.**
> Both landed under the `path-to-playable-roadmap.md` Track-C rows (B1 and B4), which recorded them
> correctly while this supplement continued to describe them as deferred. **P1** — commit `d0e8573`:
> `MatchPeriod` (derived, KD-P1-2), `RestartCue` (KD-P1-5), `MatchEngine.CurrentPeriod` /
> `RestartAppliedThisTick`, `ApplyRestart` declaring its cue (KD-P1-4), and `LiveAgentCue` /
> `RestartBanner` in `match-viewer` (KD-P1-6), carried through `LiveMatchFrame` → `MatchFrameView`.
> Within-tick fields only — **no `SNAPSHOT_SCHEMA_VERSION` change**, per KD-P1-3. **P3** — commit
> `dfa506b`: `FrameInterpolator` (speed-aware alpha; snaps rather than smooths across a restart or
> substitution discontinuity) and `FollowBallCamera` (dead zone, frame-rate-independent smoothing
> proven by step subdivision, centring pitch clamp), 23 tests. **P3 landed two of three deliverables
> by design:** the live-stats accumulator was deliberately not built, because #37's
> `MatchAnalyticsAggregator` (roadmap B3) already is one and a second in `match-client-core` would be
> the parallel-surface trap. Recorded, not silently dropped.
>
> **All host-free phases (P0–P3) are therefore complete.** What remains is P4–P6 — the Unity render
> skin, the UGUI shell, and integration/cert — of which P6's head-less closed-loop scenario is
> gate-verifiable and P4/P5 are verifiable only on the pinned host. That host block cleared with the
> July 19, 2026 certification (`certification-platform.md` v1.4, now v1.6 ✅ PINNED).
>
> **UPDATE 2026-08-03, later same day — the HEAD-LESS HALF of P6 LANDED** (v0.10 row). Both §5-P6
> scenarios (`match-client-command-log-replay`, `match-client-save-restore-replay`) run on the #19
> `ScenarioRunner` in `src/match-client-core/tests/`, gate-checked on every push. Getting there needed
> three production additions the phase description assumes but P0–P3 never built: `MatchSession.TickOnce()`
> (the head-less advance, driving the real `LiveMatchStreamer.TickOnce()` seam via a new
> `InternalsVisibleTo`), `MatchSession.CaptureSave()` (the durable capture P0 deferred, riding the
> `ServiceOnce` seam, with §6.3's drained-empty-before-capture invariant now held by ordering), and
> `MatchSession.RestoreFrom()` (a session over a restored engine, re-applying no boot mutator) — plus
> `TickStampedCommandReplay`, the log-replay mechanism §6.1 defines reproducibility against.
> **What remains of P6 is the on-host half only:** scene boot, 60 FPS render, live tactical input
> through the UI, and the FR-PO-052-class render-loop perf capture — all of which need P4/P5 first.
>
> **UPDATE 2026-08-03 — OWNER DECISION: this plan is now the ONLY UI track** (v0.11 row). The roadmap's
> B6 fork is reversed to option (a): the product ships this Unity client, not the web-hosted viewer
> (`path-to-playable-roadmap.md` §7 supersede note). **P4 is unblocked and is the next step** — the whole
> substrate it binds is already gate-compiled and unchanged. Two standing rules follow, both in §12:
> **keep logic out of `MonoBehaviour`s** (the CI gate cannot see `match-client-unity` and never will;
> extending the Unity shim to fake `MonoBehaviour`/`GameObject` is explicitly refused, because a
> lifecycle-free stand-in lets a dead render loop report green — ERR-030-014 one layer up), and
> **budget a cert-host run per landing, not one at the end.** Note also that `PM-1`'s three
> screen-facing exit criteria are open again here: they were demonstrated on a surface that is no longer
> the product, while its determinism criterion is met head-lessly and stays met.
>
> **UPDATE 2026-08-03, later same day — P4 SPLIT into P4a / P4b, and P4a LANDED** (v0.12 row). The
> split makes rule 1 above a phase boundary rather than a discipline: **P4a is every render
> *decision*** — the corner-origin ⇄ centre-origin coordinate adapter, the IFAB marking catalogue as
> shapes, the roster's shirt numbering, and the per-agent / ball draw states — all in gate-compiled
> `match-client-core`; **P4b is the binding**, which is all that is left for the host. It surfaced
> **KD-P4a-1**: the streamer's boot-time roster cache held goalkeeper flags that
> `MatchEngine.SubstitutePlayer` rewrites, so a keeper substitution desynchronised it from the engine.
> The flag now rides `LiveAgentCue` per tick, which also fixes the browser viewer.
> No section files, no numbered spec.
> Same governance class as `interactive-match-view-design.md` and `match-engine-design.md`.
> **Governs (when implemented):** three new presentation assemblies — host-free `src/match-client-core/`
> (the deterministic session / command-channel / view-state logic), Unity-only
> `src/match-client-unity/` (the render/UGUI skin + scene/prefab/host scaffolding), and host-free
> `src/client-app/` (the client composition layer above `ui-framework` — the four screens' `ScreenId`
> catalogue + the `ClientScreenFlow` navigation graph; the §5-P5a layering question, resolved by owner
> decision 2026-08-07 as a new assembly, v0.17); a small exclusion
> in `tools/dotnet-ci/generate_projects.py` so the Unity-only assembly is not shim-compiled (§5-P0); a
> modification to `match-viewer/LiveMatchStreamer.cs` (adds one optional pre-tick hook + a `ServiceOnce()`
> seam for off-tick save servicing, §5-P0/§6.3); a raise of
> `match-viewer`'s `MaxLiveSpeedMultiplier` config cap (currently 8.0) to ≥ 10 so the 10× control is
> deliverable (§2 item 2); and read-only observation accessors on `MatchEngine`. The manager-command channel lives in `match-client-core` and
> drives only pre-existing public mutators — **no new mutator on `MatchEngine`.** Presentation tooling
> on top of the match-engine composition root, like `match-viewer` — it observes the engine and (via
> §6) drives it only through pre-existing stride-committed public APIs.
> **Supersedes nothing.** Extends the presentation floor established by `match-viewer` (HTML replay
> + live browser viewer). This is the "interactive Unity client (live rendering + input)" the
> presentation OPEN ISSUE names as the next surface above that floor.

---

**UPDATE October 6, 2026 — P5b A–C implementation candidate.** The approved
[plan](p5b-lifecycle-identity-plan.md) is now consumed by a shell coordinator,
frame-owned identity, a synchronized analytics observer/report source and external
renderer attachment. The isolated scene uses an explicit development host. Full time
freezes Match View until the named report action. Existing Open/Cancel remains the
shell's only player-facing surface until #49 L2 and the complete screen slice.
[Validation and remaining host checks](p5b-lifecycle-validation.md) govern the draft;
this is neither a full P5b journey nor a Gate-J/B8/B9b/B10 acceptance claim.

## 1. Problem & current floor

The presentation layer today is **two browser-based surfaces**, both deliberately capped as
"floor" deliverables because there is no Unity host in the build/CI environment:

| Surface | What it is | Governed by |
|---|---|---|
| **HTML replay** | `MatchReplayRecorder` ticks a whole match, `HtmlReplayExporter` emits a self-contained HTML canvas replay (play/pause/scrub/speed) — watched **after** the match. | `match-engine-design.md` §5 Phase F |
| **Live browser viewer** | `LiveMatchStreamer` paces a real `MatchEngine` at wall-clock speed; `LiveMatchServer` (loopback `TcpListener`) streams the latest frame to a polling `<canvas>` page — watched **during** the match. Playback controls only (`/control` = pause/resume/speed); **never** a gameplay-mutation channel. | `interactive-match-view-design.md` |

Both stand on the same load-bearing foundation: the `MatchEngine` **observation surface**
(`BallView` / `AgentView(i)` / `AgentTeamId(i)` / `AgentIsGoalkeeper(i)` / `PossessingAgentId` /
`HomeScore` / `AwayScore` / `MatchEnded` / `CurrentTick` — all read-only value-type copies), whose
**observer-neutrality is digest-locked**: recording/streaming a run is byte-identical to an
unobserved same-seed run.

**What is missing** — and what this plan scopes — is the real target from the master plan (§3.4
Match View / §Month 1-2 2D Rendering, and vol-4 §7 Presentation Proxy): an **in-Unity interactive
client** that (a) renders the live match natively (pitch, 22 agents, ball, camera, HUD) at 60 FPS
inside the engine, and (b) accepts **manager input** — tactical changes and substitutions fed into
the running simulation (plus presentation-only speed/pause, which never touch the simulation, §6.4).
(a) is a richer View over the existing ViewModel; (b) is the genuinely new architectural surface,
because it is the first thing that mutates a live match from the outside, and it must do so
**without breaking determinism**.

## 2. Goal & definition of done

**Goal:** the master plan's Stage-1 Match View deliverable — "watch a simulated match" natively in
Unity, plus live tactical input — reachable from a minimal Main-Menu → Tactics → Match flow.

**Done when:**
1. A Unity scene boots a real `MatchEngine`, renders it live at 60 FPS (pitch + agents + ball +
   ball-height/possession/team cues + follow-ball camera), and shows a score/clock HUD.
2. Speed controls (Pause / 1× / 3× / 5× / 10×) work — the master plan's exact set. (Delivering 10×
   requires raising `match-viewer`'s `MaxLiveSpeedMultiplier` cap, currently 8.0, to ≥ 10 — the
   streamer clamps to that cap, so without the raise 10× is silently 8×; see §Governs / §5-P0.)
3. The manager can change team/player tactics and make substitutions **mid-match**; each change is
   applied at a deterministic tick and recorded in a **tick-stamped command log**, so a match is
   byte-identically reproducible **from that log + the `MatchSetup` (seed + initial squads/tactics/
   manager config) within an uninterrupted session** — *not* from human intent, since the wall-clock
   timing of a live click is not itself reproducible (§6.1).
   Across a save/restore the log is not carried (it is in-memory only, §11), so a resumed match
   reproduces from the restored snapshot + the post-restore log; the match remains save/restore-clean
   through the existing snapshot path either way.
4. A post-match report screen shows final score + basic stats.
5. The build compiles and its editor-mode logic tests pass under the `tools/dotnet-ci` shim; the
   scene/rendering half is verified on the pinned Unity host at a cert run.

**Explicitly still deferred** (see §11): heatmaps/xG/advanced stats overlays, career/season flow,
audio, art polish, networking/multiplayer, and any non-Unity (mobile/console) target.

## 3. Constraints & non-negotiables

These are inherited, not chosen — violating any of them is a defect, not a trade-off.

1. **Determinism is a hard requirement.** Rendering must stay **observer-neutral** (the existing
   digest lock extends to the Unity View). Input must be **capture-replayable**: every manager
   command that mutates the match must enter the snapshot/replay record so a saved match restores
   and re-ticks byte-identically (§6). No `System.Random` / `DateTime.Now` / frame-rate-dependent
   logic ever reaches game state.
2. **Presentation never mutates the engine except through vetted APIs, and the client respects each
   API's lifecycle class** (verified against `MatchEngine.cs`): **pre-kickoff / boot-only** —
   `ConfigureSquads` (throws once the match has ticked, `MatchEngine.cs:1301`), `ConfigureManager`
   (seeds the #26 manager profile / decision cadence), `EnableGkHeading` — are driven once from the
   P0 `MatchSetup`, **never live**; **live, stride-committed** — `SetTeamTactic` / `SetPlayerTactic`
   (stage-then-commit at the AI stride boundary, FR-TI-027) and `SubstitutePlayer` (guarded against
   `_matchEnded`, `MatchEngine.cs:1155`) — are the **only** mutators the live command channel drives.
   The client invents **no** new raw poke into engine state.
3. **Render/sim thread separation via the Presentation Proxy** (vol-4 §7): the sim owns the tick
   loop; the View reads a **lock-guarded latest-frame handoff** (the same thread-safe guarantee as
   the vol-4 double-buffer, implemented with a single lock around the frame swap); the two never
   block each other. `LiveMatchStreamer` is already exactly this ViewModel — the Unity View reuses
   it rather than adding a second engine driver.
4. **Unity host block.** No Unity host exists in this environment (root `CLAUDE.md` OPEN ISSUES).
   The plan is therefore split so that **all engine-facing logic is host-independent** (compiles +
   tests under the netstandard2.1 shim) and **only the thin `MonoBehaviour`/rendering skin needs a
   Unity host** — which now exists for cert runs (the July-19 recertification opened the pinned
   Windows 11 / Unity 6000.4.9f1 / DX11 host).
5. **Layer taxonomy.** The UI layer is Stage 1+ and unspecified (src/CLAUDE.md §3.5.2). This client
   is that layer's first member; it may reference the presentation/observation surface and the
   public mutation API, and **must not** reach into any Physics/Mechanics/AI internals.
6. **Pinned platform.** Unity 6000.4.9f1, DX11, Mono, x64 (`certification-platform.md` v1.4, now v1.6
   ✅ PINNED). UGUI for UI (master plan §3.4), not UI Toolkit, for Stage 1 simplicity.
7. **Command channel is not a dev toy.** Unlike the browser viewer's deliberately inert `/control`,
   this client *does* carry gameplay mutations. That channel must be in-process (Unity UI → driver →
   sim-thread engine), single-operator, and — if it is ever exposed over a socket — authenticated and separate from the
   playback stream. Conflating mutation with the bare loopback viewer server is forbidden (§6).

## 4. Architecture

MVVM, matching vol-4 §7. The key insight: **the Model and ViewModel already exist** — the Unity
client is a new **View** plus a new **input path back into the Model**.

```
 Model (sim thread)        ViewModel: LiveMatchStreamer          View (Unity) · driver (host-free core)
                           (shared, observe-only)
 ┌──────────────┐          ┌────────────────────────────┐        ┌──────────────────────────┐
 │ MatchEngine  │  RunTick  │ - paces ticks (wall clock)  │  frame │ MatchClientBehaviour      │
 │  - live      │◀────────▶│ - lock-guarded latest frame │──────▶│  (MonoBehaviour host)     │
 │    mutators  │  observe  │ - pause / resume / speed    │        │  render + camera + HUD    │
 │              │          │ - OPTIONAL pre-tick hook ───┼──┐     └───────────┬──────────────┘
 └──────┬───────┘          └────────────────────────────┘  │    input events │
        │ mutators invoked                                  │                 ▼
        │ by the hook, on the                               │     ┌──────────────────────────┐
        └─ sim thread, top of tick ◀───────────────────────┴─────│ MatchClientDriver         │
                                       hook calls the driver's    │  - ManagerCommandQueue    │
                                       drain callback             │  - drain callback         │
                                                                  │  - tick-stamped log       │
                                                                  └──────────────────────────┘
```

- **View is replaceable.** The browser viewer and the Unity client are two Views over one
  `LiveMatchStreamer`. Nothing engine-facing is Unity-specific; the Unity assembly is a skin.
- **The shared streamer stays observe-only.** `LiveMatchStreamer` contains **no** mutation logic. It
  gains one **optional** pre-tick hook (a delegate invoked on the sim thread at the top of each tick,
  ahead of the AI phase; the hook receives the engine's **mutation surface as a parameter**, so the
  driver retains no engine reference it could call off the sim thread). The **browser viewer supplies
  no hook**, so its streamer keeps the existing playback-only / disjoint-by-construction invariant
  (`interactive-match-view-design.md` §3/§9.1) — preserved by construction, not convention. The Unity
  client is the only caller that supplies one.
- **Frame path (read):** unchanged and already observer-neutral — the Unity View calls
  `TryGetLatestFrame` (extended in §5-P1 to carry the extra cues Unity can show that the browser
  floor omitted: sent-off / booking / substitution state).
- **Command path (write):** the one new engine-facing surface, owned by the **host-free-core**
  `MatchClientDriver` (in `match-client-core`, **not** the Unity assembly and **not** the shared
  streamer — so the command/determinism logic stays shim-testable, §5-P0). The driver's
  `ManagerCommandQueue` accepts typed **game** commands on the UI thread; the driver's drain callback
  (installed by `MatchSession` as the streamer's pre-tick hook, §5-P0) applies them on the sim thread at
  the tick boundary via the live mutators, and records each in the tick-stamped log. The same
  drain-and-service step is reachable off the tick loop through the streamer's `ServiceOnce()` seam
  (§5-P0/§6.3), so a save requested while the match is paused or finished is serviced on the sim thread
  without advancing a tick. Playback pause/speed are **not** commands — they stay on the streamer's own
  playback surface (§6.4).

## 5. Phased implementation plan

Each phase is independently shippable and independently testable. Phases P0–P3 are **host-free** and
land in `match-client-core` (plus P1's read-only accessors on `match-engine`; compile + logic-test
under the `tools/dotnet-ci` shim every push); P4–P6
are the **Unity-host skin** in `match-client-unity` (verified at a cert run, excluded from the shim
gate — §5-P0). This ordering front-loads everything the host block does *not* prevent.

### P0 — Foundations & scaffolding (host-free)
- **Two assemblies, split on the host-free/host line** (load-bearing — the split is what lets the
  determinism core stay CI-gated while the render skin needs a Unity host):
  - `src/match-client-core/` (`TacticalDirector.MatchClientCore`) — **host-free**; all
    determinism-bearing logic (P0–P3: `MatchSession`, `ManagerCommandQueue`, `MatchClientDriver`, the
    live-frame types, interpolation/camera/stats math). asmdef references `match-engine` +
    `match-viewer` + `deterministic-sim` (+ `tactical-instructions`/`player-database` for command
    payload types). Uses **no** `UnityEngine` rendering type, so the shim compiles and tests it every
    push. Tests asmdef alongside.
  - `src/match-client-unity/` (`TacticalDirector.MatchClientUnity`) — **Unity-only**; the render/UGUI
    skin (P4–P6: `MatchClientBehaviour` + rendering + screens). References `match-client-core`.
- **CI-gate deliverable (P0, not optional):** `tools/dotnet-ci/generate_projects.py` globs *every*
  `*.asmdef` under `src/` (`generate_projects.py:64`) and compiles each against a shim whose entire
  UnityEngine surface is Profiler / Vector2 / Vector3 / Debug / Mathf — **no** `MonoBehaviour` /
  `GameObject` / `Camera` / `SpriteRenderer` — with no per-assembly exclusion. So the Unity-only
  assembly must be **excluded from the generator's walk** (add a skip marker / naming convention it
  honours; a few lines in `generate_projects.py`), leaving the shim gate compiling+testing
  `match-client-core` (and the rest of the tree) unchanged. Without this, `MatchClientBehaviour` — the
  project's first `MonoBehaviour` — turns the whole-tree compile red the moment P4 lands.
- `MatchClientConstants.cs` (in core) — the master plan's speed set (`{Pause, 1, 3, 5, 10}`), camera
  tuning, render-cue sizes ([GT], migrated onto `GameplayConfig` per the June-30 catalogue convention).
- **Speed-cap raise (small `match-viewer` change):** the streamer clamps `SetSpeedMultiplier` to
  `MaxLiveSpeedMultiplier` (config default 8.0, `MatchViewerConstants.cs:90`), so the master-plan 10×
  control (§2) is silently 8× until the cap is raised to ≥ 10. Raise the config default; listed in
  §Governs as a change to the reused `match-viewer` assembly.
- **`LiveMatchStreamer` seams (small `match-viewer` change):** two additions to the reused streamer —
  (i) the **optional pre-tick hook** the driver's drain installs (§4), and (ii) a **`ServiceOnce()`**
  method that performs one sim-thread drain-and-service pass (drain the command queue + honour a pending
  save-capture request) **without advancing a tick**, so a save requested while paused or at full time
  is serviced on the sim thread rather than hanging on a tick boundary that never arrives (§6.3). Both
  reuse the streamer's existing single-writer lock; the browser viewer installs no hook and never calls
  `ServiceOnce()`, so its playback-only / disjoint-by-construction invariant is unchanged.
- A `MatchSession` façade (in core): constructs/configures the **whole live-match composition** from a
  `MatchSetup` value (home/away squads, tactics, manager config, seed) — the `MatchEngine`, the
  `LiveMatchStreamer`, **and the `MatchClientDriver`** — installing the driver's drain as the streamer's
  pre-tick hook, wiring the driver's save-request path through the streamer's `ServiceOnce()` seam (§6.3),
  and exposing the driver's `ManagerCommandQueue` (enqueue-only) to the View. It is the
  single place that owns match lifecycle **and the command-channel wiring**, so the Unity host and any
  head-less test drive the identical composition, input path included. This is the "click Play Match"
  seam the browser design left to Stage-1 UI.

### P1 — Richer observation frame (host-free) — ✅ **LANDED 2026-07-27** (commit `d0e8573`, roadmap B1)
- Extend the live frame with the cues a native View can show that the browser floor skipped:
  per-agent booking/sent-off state, active-substitution markers, current restart/phase. Requires a
  small read-only extension to the `MatchEngine` observation surface (same pattern as v1.24/v1.32 —
  read-only value copies, **no** `SNAPSHOT_SCHEMA_VERSION` change, observer-neutrality re-locked).
- Do this before rendering so the render layer targets the final frame shape once.

#### P1 key decisions

**KD-P1-1 — the engine exposes scalars; the frame does the aggregating.** Every new engine accessor is
a read-only value copy in the established `AgentTeamId(i)` / `AgentIsGoalkeeper(i)` shape. No aggregate
presentation type is declared in `match-engine`. This keeps the safety-critical assembly's public
surface uniform and stops a View's preferred data shape from becoming an engine contract.

**KD-P1-2 — match period is DERIVED, never stored.** `MatchEngine.CurrentPeriod` is a pure function of
the two transition flags `CheckMatchFlowTransitions` already owns — `_matchEnded` and
`_secondHalfStarted` — both of which the payload already serializes. So there is no new state, nothing
added to the snapshot, and no schema change. It lives on the **engine**, not the streamer, because
computing the half-time rule inside a presentation assembly would put a second copy of it in the tree:
the parallel-surface trap (the PM AR-7 M-1 / `POSITION_COUNT` class).
- It reports which transitions have **fired** rather than re-deriving them from `CurrentTick` against
  `HALF_TIME_BOUNDARY_TICK`. That is the stronger form: the boundary constant then has exactly one
  reader in the whole tree, the reported period can never disagree with what the engine actually did,
  and because both flags round-trip through the payload it is correct after a restore for free.
- The enum is `MatchPeriod`, deliberately **not** `MatchPhase` — `TacticalDirector.DecisionTree.MatchPhase`
  already exists with an unrelated meaning (`OPEN_PLAY`…), and both types would be in scope together in
  `match-engine`. This project has hit CS0104 on exactly this collision three times (`TacticTranslation`,
  `PlayerAttributes`, and the §5.Z.9 foul-probability helper).
- Three members only — `FirstHalf` / `SecondHalf` / `FullTime`. The Stage-0 halves model has **no break**:
  `CheckMatchFlowTransitions` resets the ball at the boundary and play continues (FR-TP-019). A
  `HalfTime` member would describe a state the engine cannot be in, and a View would render a pause that
  never happens.

**KD-P1-3 — the restart cue is a WITHIN-TICK engine flag that the streamer latches.** This is the
load-bearing decision. The engine records the restart applied *during the current tick* and clears it at
the top of the next, which is exactly the lifecycle of `_aiPhaseRanThisTick` and the §5.Z.9 foul-candidate
triple. Consequences, all of them the point:
- It is **not cross-tick state**, so the `SerializeWorldState` exclusion proof needs no new class, and
  its current claim — *"no cross-tick gameplay state is excluded"* — stays true as written.
- **No `SNAPSHOT_SCHEMA_VERSION` change**, so no digest rebaseline.
- The cross-tick memory a HUD actually needs ("hold the banner for ~2 s after the whistle") lives in
  `LiveMatchStreamer`, a presentation class with no determinism obligations at all.
- Restore falls out correctly **by construction**: the engine has nothing to restore, and a fresh
  streamer over a restored engine legitimately reports "no restart observed yet".

  The rejected alternative was latching on the engine (`_lastRestartKind`/`_lastRestartTeam`/`_lastRestartTick`).
  It would have introduced the engine's first non-serialized *cross-tick* field, forcing a new exclusion
  class into that proof — for three values no gameplay path ever reads. Serializing them instead was
  rejected for the mirror reason: a schema bump that moves every digest baseline, to persist a HUD banner.

**KD-P1-4 — every restart declares its kind.** `ApplyRestart(position, awardedTeam)` gains a cue
parameter, so each of the six restart sites states *what kind* of restart it is, exactly as §5.Z Phase H
KD-H1 made each state *which team*. Without it a restart reaching the ball-placement primitive
untyped would be reported to the View as whatever the previous restart was — the failure mode KD-H1
already fixed once for the awarded team.

**KD-P1-5 — a separate cue enum, not `RestartType`.** `RestartType` (Ball Physics #1) classifies
**boundary exits** — `None`/`ThrowIn`/`GoalKick`/`Corner`/`KickOff` — and its ordinals carry an explicit
STABILITY paragraph because they are embedded in the `RestartAwardedEvent` (0x19) payload the
digest-load-bearing ledger serializes. Fouls and offside produce **free kicks**, which are not boundary
exits and have no member there. Adding one would widen a digest-bearing domain owned by another spec to
serve a presentation need. So `match-engine` declares its own `RestartCue`
(`None`/`KickOff`/`ThrowIn`/`GoalKick`/`Corner`/`FreeKick`) and maps the physics enum into it at the one
site that has one.

**KD-P1-6 — per-agent cues travel as one array of one struct.** `LiveAgentCue` (yellow cards, sent-off,
bench slot) rides beside the existing positions array rather than adding three parallel arrays to the
frame signature. Future per-agent cues extend the struct instead of re-widening the frame — which is what
"target the final frame shape once" has to mean in practice. `LiveAgentCue` is a **match-viewer** type,
per KD-P1-1.

### P2 — Deterministic manager-command channel (host-free) — **the core new work**
- `ManagerCommandQueue` + a **closed set of typed game commands** — `SetTeamTactic`,
  `SetPlayerTactic`, `Substitute` — each mapping onto exactly one **live, stride-safe** engine
  mutator. Playback pause/speed are **not** in this queue (presentation-only; they stay on the
  streamer's existing playback surface, §6.4). Pre-kickoff/boot mutators (`ConfigureSquads`,
  `ConfigureManager`, `EnableGkHeading`) are **not** here either — they belong to P0 `MatchSetup`
  (§3-2). No `SetManagerMode` live command: flipping Human⇄AI mid-match has no verified engine path.
- A **`MatchClientDriver`** (in host-free `match-client-core`, **not** the Unity assembly — §5-P0)
  owns the queue and a drain callback. The callback is installed as `LiveMatchStreamer`'s **optional
  pre-tick hook**, invoked on the sim thread at the top of each tick ahead of the AI phase; the shared
  streamer itself contains **no** mutation logic and the browser viewer supplies no hook, so its
  playback-only invariant is preserved by construction (§4). See §6 for the determinism design.
- Each drained command is written to a **tick-stamped command log** keyed by its applied tick — the
  mechanism that makes a live match replay-reproducible (§6.3). **This log is a P2 deliverable, not a
  deferral**; only the broader on-disk replay/rewind *feature* that consumes it stays deferred (§11).
- Highest determinism risk, heaviest test + adversarial focus, and **fully exercisable head-less**: a
  test enqueues commands and drives `TickOnce()` directly, proving command apply-tick and drain
  ordering without a Unity host. (The live wall-clock path is reproducible only *via* the log, not
  from human intent — §6.1.)

### P3 — Client-side view state & stats (host-free) — ✅ **LANDED 2026-07-27** (commit `dfa506b`, roadmap B4; two of three by design — see the header UPDATE)
- Frame interpolation math (render at 60 FPS between 10 Hz AI strides / 60 Hz physics — pure
  functions, unit-tested without Unity), follow-ball camera target math, and a minimal live-stats
  accumulator (possession %, shots, score) fed off the observation surface. All pure/testable.

### P4 — Unity render skin

**Split into P4a / P4b on August 3, 2026, as the direct consequence of the §12 status-change rule
"keep logic out of `MonoBehaviour`s".** The rule says every *decision* the render skin makes belongs
in a gate-compiled assembly; the split makes that a phase boundary rather than a discipline. P4a is
every render decision, host-free and gate-tested; P4b is the binding, which cannot be anything else.
Sequencing P4a first means P4b arrives with nothing left to decide — the same argument that put P6's
head-less scenario ahead of P4, applied one level down.

#### P4a — Render model (host-free) — ✅ **LANDED 2026-08-03**
- `PitchViewProjection` — the one documented adapter §7 "Coordinate mapping" requires, mapping the
  engine's **corner-origin** metres (Ball Physics #1 §1.2) to a **centre-origin** view plane at
  1 unit per metre, plus the inverse a pointer click needs and an on-pitch predicate. Centring is
  what makes a home-end position and its away-end mirror differ only in sign, which is what makes
  the mirrored assertions cheap to write.
- `PitchMarkings` / `PitchMarking` / `PitchMarkingKind` — the 12-marking IFAB catalogue as shapes,
  built from the **existing** `MatchViewerConstants` `[FIXED]` values (§7 "one source of truth for
  markings across both Views"), both ends emitted from one loop over a sign so a marking cannot be
  right at one end and wrong at the other. The centre-circle D-arc and the corner arcs are
  deliberately absent: neither has a `[FIXED]` constant and the browser viewer draws neither, so
  adding them would mean inventing geometry here and diverging the two Views.
- `MatchRoster` — the match-**constant** per-slot data (team id, shirt number). The shirt-numbering
  rule lives in `match-viewer`'s `RosterShirtNumbers`, which BOTH Views consume — the P4a landing had
  reimplemented it in C# while leaving the browser viewer's inline `computeJersey` in place, and the
  AR pass collapsed the two (see the AR row below).
- `AgentRenderModel` / `BallRenderModel` / `MatchRenderProjection` — the resolved per-agent and ball
  draw states: **world position** (from the P3 interpolator's buffer, because that is what is
  actually being drawn) with every discrete cue (from the newest captured frame, because cues do not
  interpolate), the possession ring, and the ball's ground shadow. Colour-free by design: a palette
  has no correct answer a test could assert, and `UnityEngine.Color` is not in the shim's surface, so
  the renderer maps `TeamId` and everything upstream of that is here.
- `PitchCameraRig` / `PitchCameraPose` — where the camera goes: height, tilt **from vertical**, and
  the lateral offset that makes the view slightly oblique. A placement is a decision, so it is here
  rather than in the `MonoBehaviour` the gate cannot compile; the pose is two world points rather
  than a rotation, because `Quaternion` is not in the shim and widening it to buy coverage is the
  bargain §12 already refuses.
- Render-cue `[GT]` sizes land with their consumers, as `MatchClientConstants` v1.0 said they would.

#### P4a key decision — the view is tilted, not flat

**KD-P4a-2 — a tilted perspective camera, and no faked height cues (owner call, August 4, 2026).**
P4a first shipped a *flat* top-down view: a 2D plane at 1 unit per metre, with ball height suggested
by lifting the sprite and growing it on a capped ramp. The owner reversed that to an FM-style view —
**from above, tilted back from vertical, slightly off centre** — on the grounds that the ball only
needs to be visible on and above the pitch, not scaled.

The revision **removes more than it adds**, which is why it was taken before P4b rather than after.
With a tilted camera, height is a genuine world axis: the ball is placed at `(x, height, z)` and the
projection conveys altitude by itself. So `BallHeightViewOffsetPerMetre`, `BallHeightScalePerMetre`
and `BallMaxHeightScale` are **deleted**, along with `BallRenderModel.SpritePosition` /
`SpriteRadius` and `MatchRenderProjection.HeightScale` — and with them the AR pass's M-5 finding and
its recorded 10 m saturation limitation, which stop existing rather than needing a retune.

Three things survive the change, each for a stated reason. The **shadow** stays: under any tilt a
lofted ball's screen position separates from the pitch point it is over, and that point is what every
gameplay judgement was made against — it is the one cue perspective cannot supply. `PitchViewProjection`'s
**corner→centre re-origin** stays: it is the ground plane, unchanged. And `FollowBallCamera` stays:
it decides *where* the camera looks, which the tilt does not affect.

**The one real cost is the click inverse.** `ToPitch` was a two-line subtraction; under a tilted
perspective camera, screen position is no longer affine in pitch position, so `TryGroundHit` does a
ray/ground-plane intersection instead. `Camera` is not in the shim and never will be, so the Unity
side supplies the ray (`Camera.ScreenPointToRay`) and the math stays gate-tested on this side.

**Two consequences recorded rather than left implicit.** The engine's Y axis (across the pitch)
becomes the world's **Z**, and its Z (up) becomes the world's **Y** — an axis swap, which is the same
class of trap as the corner-origin one and is locked by its own test. And `FollowBallCamera`'s pitch
clamp describes an axis-aligned rectangle of visible ground, which is exact for a straight-down view
and **approximate** for a tilted one (the real footprint is a trapezoid). The clamp's job is keeping
the target near the pitch, not exact framing, so the approximation is kept deliberately.

> **Amended 2026-08-04 (AR pass 2, AR-P4a2-H1).** The pose is **three** values, not the two this
> decision first specified: `Position`, `LookAt` and `FieldOfViewDegrees`. Height and tilt place the
> camera, but nothing said how much of the pitch it *sees* — so P4b would have picked a field of view
> inside the `MonoBehaviour`, which is a framing decision in the one place the gate cannot compile.
> That is the leak §12 rule 1 and the whole P4a/P4b split exist to close, and it was open in the
> deliverable meant to close it. `CameraVerticalFovDegrees` is a `[GT]` bounded against the tilt
> (`tilt + fov/2 < 90`, or the camera's lowest ray never meets the ground and the visible area is
> unbounded), and `PitchCameraRig.GroundExtentAlongTilt` reports what it buys in metres of visible
> pitch — deliberately asymmetric, because the trapezoid reaches further beyond the aim point than in
> front of it. Aspect ratio stays with Unity: it is a property of the window, not a design choice.

#### P4a key decision

**KD-P4a-1 — the goalkeeper flag is per-frame, not roster metadata.** `LiveMatchStreamer` cached team
ids *and* goalkeeper flags at construction under the comment "roster metadata never changes across a
match". That is true of team ids — a bench player belongs to the team whose bench they sit on — and
**false of goalkeeper flags**: `MatchEngine.SubstitutePlayer` copies the bench player's flag into the
on-pitch slot, so substituting a keeper for an outfield player (or the reverse) moves which slot is
the goalkeeper and the cache silently disagrees with the engine from that tick on. So
`LiveAgentCue` gains `IsGoalkeeper` — the first cue added through the extension mechanism KD-P1-6
created the struct for — sampled every tick beside the cards and bench slot it rides with, and
`MatchRoster` deliberately holds **no** goalkeeper flag so the stale copy cannot be reintroduced. The
streamer's `IsGoalkeeper(int)` accessor is kept and re-documented as boot-time only (a caller needs
roster metadata before the first frame exists), and `LiveMatchServer` now reads the frame cue when
there is a frame — which fixes the same defect in the browser harness, with no JSON or script change.
The alternative, re-reading the engine from the accessor, is exactly the off-sim-thread tear-read the
streamer's single-writer invariant exists to prevent.

#### P4a adversarial-review pass — ✅ **2026-08-04, 1H + 5M + 3L fixed**

Recorded here because one finding changes the **P4a → P4b contract**, not just the code.

**AR-P4a-H1 — a rectangle's corners are normalised, and P4b may rely on it.** `PitchMarkings` builds
each end box from its goal line *inwards*, so the away penalty area and away goal area were emitted
with **descending X** while the home pair ascended. `PitchMarking.Rectangle` now normalises to
`A = min`, `B = max`, so `B − A` is a usable extent for every rectangle. Without that, the binding
would have had to decide whether to normalise — and a binding that took the corners as given draws
exactly two of the five rectangles inverted, at one end only. That is #8 ERR-008-002's home/away
asymmetry class, landing in a `MonoBehaviour` the gate can never compile, inside the type whose whole
purpose is to leave the skin nothing to decide. Lines and goal mouths are deliberately **not**
normalised (a line has direction; a goal mouth is post-to-post). The fixture had been hiding it:
`AssertAreaBox` normalised with `Mathf.Min`/`Max` before asserting, so any corner order passed.

The other four Mediums did not move the phase boundary: the render path gained the non-finite gate its
sibling `MatchFrameView` already had (nothing upstream refuses one — `FrameInterpolator` propagates it
by design); `HasBall` became the stored fact with the ring radius derived from it, so a `[GT]` size can
no longer answer a question about the simulation; `MatchClientConstants` validates at boot instead of
silently repairing a bad cap; two fabricated rationale figures were replaced with checked ones; and the
shirt-numbering rule was collapsed to one implementation shared with the browser viewer.

Re-reviewing the fixes surfaced two more, closed in the same pass: the new non-finite gate ran inside
the write loop, which would have left the destination buffer half this frame and half the last behind
a thrown exception — it now validates in its own pass, keeping `ProjectAgents` all-or-nothing — and
M-4's boot validators were themselves unreachable from any test, so `MatchClientConstantsTests` drives
them directly. Replacing an untestable repair branch with an untestable guard would have moved the
problem rather than fixed it.

#### P4b — Unity binding (host, cert-verified)
- `MatchClientBehaviour : MonoBehaviour` (in `match-client-unity`) — the PlayerLoop host the project
  currently lacks (src/CLAUDE.md "WHAT IS NOT HERE YET"): owns `MatchSession`, reads
  `TryGetLatestFrame` each `Update`, and renders. With P4a landed its whole job is binding —
  instantiate ONE PRIMITIVE PER ENTRY of `PitchMarkings.BuildDrawables()` (**not** `Build()` — the
  P4b AR-1 H-1 finding moved the rectangle-into-four-lines decomposition into `match-client-core`
  itself, so the binding's switch has no `Rectangle` case and synthesises no corner of its own; see
  `PitchMarkings.BuildDrawables`'s own doc) and place each on the ground plane via
  `PitchViewProjection.ToWorld`, at a ground-layer height rather than a flat zero (round-2 M12 —
  coplanar opaque ground layers z-fight in a real renderer: markings lowest, then the ball's shadow,
  then the possession ring, then the agent marker, each its own ordered `[GT]`). Markings are the one
  layer that is itself a BAND, not a plane (round-3 M16, round-4 M19): drawable index `i` (from
  `PitchMarkings.BuildDrawables()`'s stated, deterministic ordering) sits at `MarkingLayerHeightM + i *
  MarkingLayerStepM`, since every drawable landing at the exact same height z-fought WITHIN the marking
  class (a goal-line rectangle edge meeting the goal mouth, the centre spot sitting on the halfway
  line, the centre circle crossing it twice) — `MarkingLayerStepM` is boot-validated (strictly
  positive, and `DRAWABLE_COUNT` steps of it comfortably below `BallShadowLayerHeightM`) so the band
  can neither collapse back to a plane nor grow into the next ground layer up; feed `FollowBallCamera`'s
  target to `PitchCameraRig.ComputePose` and assign the three fields it returns — `Position`,
  `LookAt` (via `transform.LookAt`) and `FieldOfViewDegrees` (`Camera.fieldOfView`); turn a click
  into a ray for `PitchViewProjection.TryGroundHit`; assign `transform.position`/`localScale` from
  the `AgentRenderModel`s and the `BallRenderModel` (unit-radius FLAT ground props scaled on X/Z
  only, the ball the one unit-radius VOLUMETRIC prop scaled uniformly — round-2 M11's clause 2, which
  since round 5's M27 is stated in `src/match-client-unity/README.md` §1 and nowhere else); map
  `TeamId` to a palette. It should contain no DECISION a test would want to reach
  (L11, round 3: the file now has many `RejectWiring` branches, a 3-arm material check, and
  try/catch blocks around BOTH `Awake`'s scene construction (H5) and `Update`'s per-frame render
  calls (L12, round 4) — all deliberately added by H5/H6/M1/L6/L12, none reachable by any test,
  because the whole point is these are fail-loud wiring guards in a file the gate cannot compile.
  M13, round 5: stated descriptively rather than as counts — the "~15" figure was already wrong,
  and a count here goes stale on the next landing that adds a guard, which is the same failure this
  finding kept re-finding on commit counts).
- **Perspective camera, tilted** (KD-P4a-2) — not the orthographic one an earlier draft assumed.
  Markers and markings stay flat primitives on the ground plane; this is a 2.5D presentation, not a
  3D one, and no art pipeline is implied. Shirt-number labels will need billboarding once markers
  foreshorten.
- **The camera is fully specified by the pose — pick nothing here.** Position, aim and field of view
  all come from `PitchCameraRig`, deliberately: how much pitch is in shot is a framing decision, and
  a framing decision chosen in a `MonoBehaviour` is a decision the gate cannot compile (§12 rule 1).
  `PitchCameraRig.GroundExtentAlongTilt` reports what the configured field of view actually sees, in
  metres of pitch, if a landing needs to argue about the framing. Aspect ratio is the one framing
  input the core does not own, because it is a runtime property of the window rather than a design
  choice.

### P5 — Unity UGUI shell

**Split into P5a / P5b on August 7, 2026, for the reason that split P4.** §12 rule 1 says every
decision the shell makes belongs in a gate-compiled assembly; P4a turned that rule into a phase and
P4b arrived with nothing left to decide. The same argument applies here and had not been applied:
"the UGUI shell" as one host-only phase would have put *when a control is available* and *what the
speed buttons offer* inside `MonoBehaviour`s the gate cannot compile — which is exactly the leak
AR-P4a2-H1 caught in the deliverable built to close that leak.

#### P5a — shell decisions, host-free (gate-verified)

**LANDED August 7, 2026.** Two decisions extracted out of the future binding:

- **`PlaybackSpeedLadder`** (`match-client-core`) — the four `[GT]` multipliers as an *ordered*
  ladder, plus the opening rung and the end behaviour. The catalogue held four independent dials; it
  did not say they form a ladder, which one a match opens at, or what "faster" does at 10×.
  Stepping **clamps rather than wraps**: a faster-click at the top that dropped the viewer to 1×
  reads as a fault, not a limit. Pause is deliberately not a rung — it is a streamer state, and no
  multiplier means "stopped" (0× is outside the streamer's legal range anyway).
- **`MatchControlAvailability`** + **`MatchControlLockReason`** (`match-client-core`) — resolves
  §5-P5's standing requirement that "the UI gates tactical input at full time so a click does not
  silently no-op" into a value the binding reads. Three states (`AwaitingFirstFrame`, `Live`,
  `FullTime`), each carrying *why* it is locked so the shell can explain a disabled control.
  Two decisions inside it are worth naming because both are the kind a later tidy-up would reverse:
  **saving stays enabled at full time** (§6.3 — a finished match is exactly when a viewer wants to
  save, and `ServiceOnce()` exists so the capture needs no tick; locking it alongside the tactical
  controls would make a completed match unsaveable), and **a frameless streamer does not resolve to
  `Live`** — `TryGetLatestFrame`'s out-parameter on a false return is `default(LiveMatchFrame)`,
  whose `MatchEnded` is *false*, so a `From` that read the frame unconditionally would report a match
  that has not started as fully interactive.

**One finding, and it is the §5-P0 cap note turned from prose into an assertion.** That note said
`MatchViewerConstants.MaxLiveSpeedMultiplier` must be ≥ 10 so 10× is not refused — and nothing
enforced it. `SetSpeedMultiplier` fail-louds on an out-of-range multiplier, so a cap configured below
a step would have surfaced as *one speed button throwing mid-match while the other three worked*.
`MatchClientConstants.RequireStreamerAcceptsSpeed` now pairs each speed against the streamer's own
`[Min, Max]` at load, in the shape of the existing `RequireFarRayMeetsGround` cross-dial check, so
the process refuses to start instead. Tests express the bounds relative to the cap rather than as
literals, so a retune keeps them meaningful.

**Deliberately NOT built here, and why (a layering decision the owner should make).** The four
screens' **`ScreenId` catalogue and navigation graph** — Main Menu → Tactics Setup → Match View →
Post-Match Report — has no correct home today. `ScreenId` lives in `ui-framework`, but FR-UI-010 is
explicit that the framework hard-codes no screen, so a client's screen catalogue does not belong
there; and `ui-framework` sits *above* `match-client-core`, so the catalogue cannot live in the core
either. The remaining homes are `match-client-unity` (gate-invisible — wrong by rule 1) or a new
assembly above `ui-framework`. That is the same question §6 item 2 of the roadmap already flags for
C3's management screens, and it is not one to settle inside an implementation pass.

**RESOLVED 2026-08-07 — owner decision: a new gate-compiled assembly above `ui-framework`,**
`src/client-app/` (`TacticalDirector.ClientApp`), landed the same day (v0.17). The `match-engine`
precedent carried the argument: a composition root that wires generic infrastructure into a concrete
product lives *above* what it wires, and FR-UI-010 makes the concrete screen set composition, not
framework. The assembly references only `ui-framework` and holds three types: `ClientAppConstants`
(the four `[FIXED]` screen ids, 1–4 — 0 deliberately never allocated, the `ManagerCommandKind.None`
zero-value-safety convention), `ClientScreens` (the ids as typed values), and `ClientScreenFlow`
(the five-edge navigation graph as guarded moves over a **privately-owned** `NavigationShell`, so
the graph is enforced by encapsulation — an edge not encoded there does not exist, and the P5b
binding forwards button clicks and decides nothing). Two edges are `Replace`, both test-locked via
where a later Pop lands: TacticsSetup → MatchView (a running match must not sit above a stale setup
screen a "back" could return to) and MatchView → PostMatchReport (the match is frozen at full time,
§6.2 — a Pop from the report lands on Main Menu, never a dead match view). Deliberately absent: an
abandon-match edge out of MatchView — §5-P5b specifies no quit control, and an edge without a
specified consumer is the phantom FR-CS-049 refuses. C3's management screens (roadmap §6 item 2)
now have their answer by precedent: they register into this same assembly when P7 opens them.

#### P5b — Unity UGUI binding (host, cert-verified)

**Current status, October 5, 2026 — FOUNDATION LANDED; full P5b acceptance open.**
#470 merged at f276f700 from 509a9f5d. CI run 37264147436 passed including the
Linux functional gate; Unity CI tests were skipped. The merged tree has no file
differences from the source compiled/tested on the pinned host (0 compile errors,
ClientApp.Tests 26/26). The dated candidate/compile entries below remain history.
Next is the consumed [lifecycle/identity implementation](p5b-lifecycle-identity-plan.md)
v0.2: shell lifecycle, external renderer Attach/detach, approved fixture/frame identity,
analytics and repeat-session teardown. Full time enters frozen Match View; the
player opens the report explicitly. #49 L2 precedes localized copy/scale/screens.
B8/B9b/B10 and Gate J remain open; this update claims no new runtime/cert proof.

**October 4, 2026 — foundation candidate refreshed after Gate I.** S0 Gate I and
explicit owner acceptance landed via #478 at main fafb63fc. PR #470 now carries the
foundation on that baseline: ClientShellBehaviour forwards the existing Main Menu /
Cancel moves and applies four-root visibility; ClientShellRootSnapshot,
ClientShellWiringValidator/Fault and ClientScreenVisibility keep decisions in ClientApp,
with ten host-free test cases. Null registrations remain stubs; no StartMatch or complete
UGUI journey is exposed. The UI-framework reference lock sanctions this Unity renderer.
The isolated tracked P4b demo explicitly opts in; shell scenes keep boot off until the
consumed lifecycle/renderer Attach slice removes temporary ownership. Gate-I journey
§14/binding contracts are the S0 target; the broader original master-plan list below does
not admit formation/per-player controls into S0. #49 L2 precedes localized screens.

**Candidate, not landed or acceptance-complete:** fresh PR CI and a Unity 6000.4.9f1
compile on the exact refreshed head are required before #470 merges. September 28
compile/smoke/test figures are historical, not refreshed-head evidence. Known obsolete
instance-ID warnings and Unity repo-root test discovery remain recorded. Full P5b,
B8/B9b/B10 and Gate J stay open; no runtime, cert or localized-screen proof is supplied.

**October 4, 2026 — exact-head compile PASSED.** On the pinned host, Unity 6000.4.9f1
(f7258d6eebbe) force-reimported `Assets/Scripts` at #470 head db38e211 from a clean checkout:
Tundra build success (75 items), domain reload complete, **0 compile errors**. Warnings: the two
deferred CS0618 `GetInstanceID()` in ClientShellBehaviour, plus a pre-existing CS0219 in
ball-physics tests (`ff8ae56ab`, not this PR). Fresh CI run 37243726582 was green (Unity tests
skipped). This discharges the compile half of the merge requirement only; EditMode/PlayMode,
runtime, cert and Gate-J evidence are not supplied. Merge is the owner's call.

**October 5, 2026 — review fix: roots under an inactive ancestor are refused.** Codex (P2)
showed that a root beneath an inactive intermediate GameObject passed validation and then
"activated" into a blank screen, because the shell captured only each root's `activeSelf`.
The binding now reports `AreAncestorsActive` and the host-free validator returns the new
`RootUnderInactiveAncestor` fault, keeping the decision gate-compiled (§12 rule 1). Host-free
shell cases 10 → 11. Unity 6000.4.9f1 compile 0 errors; ClientApp.Tests 26/26 in EditMode.

**P5b prerequisite landed September 11, 2026 — deliberately unconsumed, owner-bounded.** `MatchSessionLifecycle` now exists in gate-compiled `match-client-core` as the serial owner above single-match `MatchSession`: it constructs a fresh not-yet-started replacement, stops a running predecessor before publishing the replacement, and provides explicit teardown. It is intentionally not consumed yet because its concrete consumer is the Gate-I-authorized Unity `Attach(MatchSession)` / shell binding identified by PR #361. Owner decision: exactly this one consumer-less prerequisite is allowed; **no second unconsumed lifecycle/UI prerequisite may land before this one is consumed**. The never-started predecessor boundary is chosen rather than accidental: `Stop()` is a no-op before paced playback starts, so lifecycle selection does not revoke a caller-held stale raw reference; the eventual Unity binding must atomically replace its held session and never continue using the predecessor. Eight host-free tests lock the lifecycle surface. This does not make P5b complete and does not authorize the UGUI binding ahead of UX Gate I.
- The master plan's four screens: **Main Menu** (New Demo Match), **Tactics Setup** (formation /
  team / player instructions — writing a `MatchSetup`), **Match View** (canvas + collapsible stats
  panel + the speed controls + in-match tactical-adjustment buttons wired to the P2 command queue),
  **Post-Match Report** (score + stats).
- The in-match tactical buttons are the first UI producers of P2 commands — the input half of "done".
- **Read enablement from `MatchControlAvailability`, and the speed buttons from
  `PlaybackSpeedLadder`** — do not re-derive either in a `MonoBehaviour`. In particular, do not
  delete a sim-side `_matchEnded` guard on the grounds that the UI now checks it: per §6.2 the UI
  gate is a best-effort early-out that trails the sim by ≥ 1 frame, and the sim side is the
  authority. Inverting those two leaves the best-effort half holding the invariant.
- **Budget a cert-host run for this landing** (§7 / C2).

##### Match View layout — owner direction, December 28, 2026

The owner's request, in short: players are circles, not rectangles; the pitch takes the whole screen and menus are
drop-downs when a match is viewed in full or highlights are playing; when a match is simulated without viewing, there
are customizable windows in the middle, left and right, by default detailed match statistics in the middle, the home
team's formation, line-up and statistics on the left, and the same for the away team on the right. This replaces the
pitch-and-rail layout of H v0.2.

| Case | What fills the window | Everything else |
|---|---|---|
| Watching in full | The pitch, between one bar and a one-line strip | Drop-downs under the bar: Team changes, Line-ups, Statistics |
| Highlights | The same layout, when that mode is built ([ux-match-highlights.md](../design/ux-match-highlights.md)) | — |
| Simulating | Three columns of windows; no pitch is drawn | Each window's Arrange menu moves it up, down, to another column or hides it; Windows shows hidden ones and resets |

- The windows are: formation, line-up, statistics and substitutes for each side, match statistics, match events and
  home team changes. The two substitutes windows are hidden by default. The layout is saved for the next match.
- Tactics Setup can start a match either way. A simulation starts at the fastest speed. The bar switches between the
  two at any time without changing the match, its speed or its pause state.
- Formations are the ones the engine fixes at kick-off (`LiveMatchFrame.Formations`), drawn at the slot places of
  Positioning AI #12 §3.1.1, home from the left and away from the right.
- **Not available:** goal scorers, because the engine records the last player in control, who need not be the scorer; and
  per-player match figures beyond cards and substitutions, because no producer publishes them. Career fixtures are resolved without a live match feed, so this screen serves the demo match only
  until interactive career matches exist (roadmap D-11).
- **Approved by the owner on December 29, 2026:** the new wording and the present team colours. The colours will later follow the uniforms that the teams wear ([open-issues.md](open-issues.md#team-uniform-colours)).
- **Due:** B8/B10 frame times on the pinned host.

### P6 — Integration, cert & closed-loop scenario
- A `#19 ScenarioRunner` cross-spec scenario: boot via `MatchSession`, inject a scripted
  tick-stamped command sequence through the queue, assert (a) two runs with the same `MatchSetup` + same
  tick-stamped sequence are digest-identical, and (b) save@N → restore → tick-to-N+K replaying the
  same post-N tick-stamped commands == uninterrupted run. This locks input determinism at the
  composition level, head-less.
- On the pinned host: open the scene, run a live match, capture the FR-PO-052-class render-loop perf
  number, confirm 60 FPS, sign off the rendering half.

### P7 — Career management screens (roadmap C3/C4) — host-free decisions LANDED 2026-10-18

**Governance.** This section is the roadmap §6 item 2 governance for C3 (season/squad screens) and C4
(new-game flow): an extension of this note rather than the Wave-7 #38 screens spec, on the precedent
§6 names. #38 §7.1 gates each screen on its data spec; #30 and #27 are APPROVED **and implemented**
(`src/season-save/`, `src/player-database/`), so the gate is met. The only framework change is the
additive season-intent row of #38 Appendix C (ERR-038-005, below). The P7 screens register into
`src/client-app/` by the §5-P5a precedent.

**T0b renderer rollout (D-16, effective on landing).** The career front door moves to UI Toolkit in T2. T3 uses UI Toolkit for new
season-screen bindings after T1, subject to the PM-2 UGUI release through acceptance under
[#38 §7.2](../specs/ui-client-framework/section-7.md#72-the-unity-rendering-binding-unity-host-gated).
Those screens keep P7's composition and public command paths.

#### PM-2 season inspection screens

These pages follow the [PM-2 UGUI release recorded by T1](ui-toolkit-presentation-design.md#41-pm-2-dependency-and-fallbacks).

| Screen id | Screen | Navigation and data |
| --- | --- | --- |
| 10 | Career Squad | The Squad tab opens the managed roster with its injuries, league suspensions and automatic starting XI. The Home tab or Escape returns to Career Home. |
| 11 | Retired | Career Availability until December 31, 2026. Squad's filters and status column replace it. The id is not used again. |

Squad registers a read-only `CareerSquadViewModel` with a null dispatcher. The worker
projects the career's progression roster and current medical and league discipline state.
The automatic XI reflects the availability and attributes at the time of inspection.
#30 applies its day steps before kickoff, including on the current fixture day, so recovery,
new injuries or progression can change who starts. When the filtered roster requires an emergency
selection, the preview identifies the absence and explains why that player appears in the XI.
Absence labels are localized, with typed quantities and dates.

**Mockup layout (December 27, 2026).** Main Menu, New Career, Load Career and the four season pages use
the shell in `docs/design/ui-mockups/`: a fixed top bar, a grid of cards that each scroll on their own,
and a footer line. It is still UGUI; the UI Toolkit release order above is unchanged.

- The season bar holds the club, the Home, Squad, Fixtures, Transfers and Finances tabs, the date, the Menu button
  and the progress action. Fixtures, Transfers and Finances are states of Career Home (screen id 5), not new screen ids.
- **Squad (owner, December 31, 2026)** is one table with the player's details beside it. The first columns are the place in the tactic, position, name,
  age, current and potential ability in stars, condition, wage per period, contract length and status. The starters come first, in the formation's order.
  - The place in the tactic is a role of the automatic lineup's formation, such as LB. When two starters have one role, their side tells them apart:
    LCB and RCB, LCM and RCM, LST and RST. It is blank for a player who is not picked. A career has no tactic of the player's own yet, so the formation
    is always `STAGE0_FORMATION` (4-4-2). When careers get Tactics Setup, the column has to read that tactic, with substitutes' places as well.
  - Optional columns: estimated value (#31's `ValuePlayer`), training fatigue, training focus, injuries in this career, league yellow cards towards
    the next ban, weaker foot (1 to 5) and each of the 31 attributes.
  - A column heading sorts by that column and a second click reverses it. Place, position, name, age, contract and training focus start with the lowest, the other columns with
    the highest. When the sorted column is removed, the list returns to its first order.
  - One position filter and one of Available, Injured and Suspended can be on together. Each button shows its count in the whole squad, a second
    click switches it off, and All clears both. A career starts with everyone listed.
  - Status is blank for an available player. Otherwise it reads "Injured, back about 12/21/2026" or "Banned, 1 match". The date is today plus the
    recovery days left. Career Home's Needs attention uses the same date.
  - The stars are a fixed scale: `half stars = round(ability × 10 / 10000)`, at least one. *Worked example:* ability 6066 gives 6 half stars, 3.0 of 5.
    The details repeat the rating in words. Potential is the exact value; scouting may later turn it into an estimate.
  - The details list the attributes by group. Goalkeeping appears only for goalkeepers.
- **Player data still to build.** The details name these as "Not available yet". They become columns when they exist. The Columns window repeats the list.

  | Data | What it needs |
  | --- | --- |
  | Shirt number, height, personality | New fields in the player record (#27) and in the save; personality belongs to #33 |
  | Nationality | A field in the player record and in the save, set when a player is created, with a nation from #36 |
  | Preferred foot | The record has a weak-foot rating but not which foot is stronger |
  | Appearances, goals, assists, average rating, form | Per-player match records, which career matches do not keep today (#37 is the statistics specification) |
  | Match sharpness | No owner yet; the career has condition and training fatigue |
  | Morale | #33 Personalities, Morale & Squad Dynamics is approved but not built |
  | Wages by player | #31 gives every player the same starting wage and length, so these columns are equal until contracts are negotiated |
- **Tables with the player's own columns (owner, December 31, 2026).** This covers the squad table, the league table and the fixture list.
  - By mouse: drag a heading to move its column, drag its right edge to resize it, double-click that edge for the automatic width, and right-click a
    heading for the Columns window. A click still sorts the squad. By keyboard the
    arrow keys move between the headings and only Enter or Space sorts.
  - The Columns link in the card's heading opens the same window. It does everything without a mouse: add, remove, move left or right, narrower,
    wider, automatic width, and reset the table.
  - The column that names the row (player, club or opponent) can be moved but not removed.
  - A column has an automatic width until the player sets one. Automatic columns share spare room in proportion to their usual widths, or shrink to
    their smallest. When that is not enough, the table scrolls sideways: by its thumb, a sideways wheel, Shift with the wheel, or the Left and Right
    arrow keys while a row or the card has focus. *Worked example:* columns of 100, 200 and 100 in 800 pixels become 200, 400 and 200.
  - The arrangement is kept per table in the computer's settings (`PlayerPrefs`, `SystemXI.Columns.*`), not in the save. It applies to every career.
    A saved column that a later version no longer has is left out.
  - `ColumnLayout` and `CareerTables` (client-app) hold the rules and the columns. `S0ColumnTable` and `S0TableView` draw them.
  - Not covered yet: the Match View line-ups, which have three columns, and New Career's preview of the starting eleven. The line-ups are to be decided
    with the Match View review.
- Transfers says that buying and selling is not available yet. Finances shows the career's money and contracts as
  read-only text; the full pages of §5-P8 replace both.
- The coordinator accepts save, progress and quit only on Career Home, so using one from another tab
  returns to Home first.
- Menu holds the three manual saves and the return to Main Menu. Escape or a click outside closes it.
- When the columns do not fit (a narrow window or 200% text), the cards stack and the page scrolls.
- **Dates (owner, December 30, 2026).** World day 0 is July 1, 2026 and every screen shows month/day/year. `CareerDate`
  converts by whole-number arithmetic, never from the computer's clock. Rounds are still seven days apart, so matches fall
  on Wednesdays until PM-3's calendar.
- **Season names (owner, December 31, 2026).** A season is named by the years of its first and last round: "2026/27", or "2028" when both are in one
  year. The top bar, status line, Menu, Load career and Fixtures use the name. The saved season number does not change. A save written before the
  sidecar recorded these days shows its date without a season name.
- **Season length.** A season is 37 weeks plus a 56-day break (`SeasonBreakDays`), 315 days, so each one starts about seven weeks earlier in the year:
  2026/27, 2027/28, then "2028". PM-3's calendar has to settle this.
- **Form** is a club's last five results of the season, latest on the left (owner, December 30, 2026), which the legend says.
  The letters carry the meaning; their colours repeat it.
- **Scores** come from the saved season (#30 FR-SN-035), so a load changes nothing on Career Home. In Fixtures and Calendar every
  played match shows its score, home side first, in the colour of the result.
- **Coloured places (owner, December 30, 2026).** Rows are coloured by what a place leads to: first the top European cup, 2nd to
  4th the other European cups, then from the bottom two relegated clubs and two in a play-off above them. The legend under the
  table names each colour with its places, so colour is never the only cue. The counts follow the real league and are
  provisional (`[EST]`, `ClientAppConstants`). No competition acts on them yet, and the legend says so. #43 will own them.
- **The board's target has no line in the table,** because a line could be read as the split of the league into two phases. It
  stays in Needs attention. For the same reason the managed club's row is lighter and bold, without an outline.
- **Badges** are placeholders for crests: initials on the mockup's colour for that club id
  ([club profile design](club-profile-design.md#crests)). The screens do not follow the club's colours yet (step CP2a there).
- Needs attention names up to three absent players and counts the rest.
- Left out because the career does not have the data or feature: club crests, and goalscorers ("Not available yet").
- The mockup's typefaces (PT Sans Narrow, IBM Plex Sans) are not in the project; the client uses its built-in font.

**Fixtures (owner review, December 31, 2026).** This replaces the mockup's list; the mockup's opponent card stays on the right.

- The list is 728 px wide at 100% text, and the match details take the rest of the window. Columns: score, opponent with its badge, home or away,
  matchday, date. The score is green when won, yellow when drawn and red when lost, and the details name the outcome in words, so colour is not the only cue.
  The next match says "Next". The list opens on it.
- Home, Away and All filter by venue. One checkbox per competition filters by competition. National cup and European cups are disabled until #43 has them.
- The arrows page through the seasons, with up to ten finished ones (#30 FR-SN-036), and the heading gives the final place. Both clubs' places in the
  details of a played match are the ones after that matchday, as in its headline; an upcoming match shows today's.
- **Calendar** is a month, Sunday to Saturday, in the same panel. A match day shows the opponent's badge and name, home or away, and the score on a
  tint of its result; the details name the outcome in words. "Next" marks the next match and an outline marks today. Choosing a match day opens its details.
- Its arrows move by month, from the first month of the oldest finished season to the last month of the current one, and Today returns to the current date.
  The venue and competition filters apply here too. The date in the top bar opens the calendar on today from every season tab.
- **A played match** shows goalscorers, best performers (player, rating, highlights), media coverage and match statistics. Everything but the
  headlines says "Not available yet" and depends on the [fast match simulation design](fast-match-sim-design.md), section 8.
- **Media coverage** is up to three headlines that `CareerMatchCoverage` writes from the saved scores: the result, the move in the table and the current run of
  results. They are not saved and change nothing in the career. The media system (#35) replaces them.
- **An upcoming match** compares the two clubs' places, form, points and goals scored and conceded per match.
- "Match details" on Home opens the latest match here. When the page is stacked it scrolls to the details, because the list is above them. The Fixtures tab opens a stacked page at the top.

**Load career (owner review, December 31, 2026).**

- Load career is still its own screen, but its content is a window in the middle of it: up to 760 px wide at 100% text and as
  tall as its cards. It scrolls when it does not fit. Escape and Back return to the Main Menu.
- Each slot has one card: club badge and name, season, date, matches played, place in the table (none before the first match),
  slot name and when it was saved. An empty slot has no buttons.
- A save that cannot be loaded has a "Cannot be loaded" mark, the reason and no Load button. Its career facts still show when they
  can be read.
- **Saved** is the save file's last-write time in the computer's own time zone. It is only shown: a copied file has a new time, so the
  write sequence still decides which save is the latest (D-P7-2).
- **Delete** opens a question that names the save, with the focus on Cancel. It is permanent and works for every slot, including
  the autosave and saves that cannot be loaded. It deletes only the save that the question named, compared by the SHA-256 of
  the file: if another copy of the game has replaced it meanwhile, nothing is deleted and the screen asks the player to look again. Every write and delete holds
  `careers.lock` in the save folder, so two running games take turns. `CareerSaveSlots.Delete` removes the leftovers of interrupted writes first, because the
  next start would restore the save from them. If the save file is in use, the save stays loadable and the screen says why.
  If only the small file that describes the save is in use, the save is gone and the screen says so. The slot stays listed as damaged, with its Delete button, until
  that file is gone too.
  An overwrite that stopped halfway, because another running game died, can leave the previous career's description, or none, beside the new save.
  Delete therefore finishes or undoes such an overwrite before anything else, whether the slot reads loadable, incompatible or damaged. If that
  changes what the slot holds, nothing is deleted: the slot is listed again and waits for a new confirmation. If a file in use prevents the repair,
  the delete fails. A description that fits no save is set aside, so the slot reads damaged and can then be deleted.

**Main Menu and club details (owner review, December 29, 2026).**

- One action is highlighted in the mockup's green: Continue career when a save can be loaded, otherwise New
  career. Nothing is highlighted until the saves are read. The emblem uses the same green.
- Options, Credits and Exit game open a pop-up. Escape or a click outside closes it. Exit game asks first,
  and its focus starts on Cancel. All three are disabled while a career operation runs.
- Options has full screen and text size (100, 125, 150, 175 or 200%). The size is a client setting, not part
  of a save. The text scale is fixed for the life of the shell, so a new size reloads the scene. High contrast
  and Colour-blind-safe colours are left out: the client has no such palettes.
- The New Career club panel also has places for division, founding date, uniforms, rivals, last season, trophies, facilities and media prediction. They say
  "Not available yet" until the [club profile design](club-profile-design.md) is built. The starting money is real.
- New Career shows the selected club's outlook in words, board target, squad strength, average age and
  starting eleven. The eleven is the one `SquadRating` says the club would field, strongest player first.

**Pinned-host checks.** Compile in Unity 6000.4.9f1. From the tracked career scene
at 100% and 200% text scale, use Tab and Shift+Tab to reach the Squad tab, its filters and its column headings, Enter to use them,
and arrow keys to move through the players. Exercise the Home tab and Escape separately and check visible
focus is on the Home tab afterwards. Reopen the page and verify the title, readable rows, current
data and Career Home visibility. Check entry focus on New Career, Load Career and Career Home and
record the editor log and observed results before closing checklist item 1.

**December 21, 2026 — passed at `1b7c8810`, on the layout before the mockup shell** ([receipt](evidence/host-pm2-1b7c8810-20261221/README.md)).
The empty-`Library` compile has 0 errors and only the three known warnings. EditMode
`ClientApp.Tests` and `SeasonSave.Tests` pass 890 of 898, with 8 diagnostics skipped by their own
switches. Every check above holds at 100% and 200% on the 1366×768 layout. The current data included
a training injury, which both pages showed, and a save and reload restored it. While a matchday
resolves, both openers are disabled and Tab skips them. Not covered: a person's keyboard, a
controller, the larger layouts, and a non-empty suspensions list.

**Owner product decisions — October 18, 2026.** `ux-detailed-plan.md` §7.4 lists the product decisions
UX may not invent. The owner answered them on October 18, 2026; they are recorded here as the
authority the code below implements:

| ID | Decision | Implementation consequence |
|---|---|---|
| **D-P7-1** new-game options | The world seed is generated; the player picks a club from the generated league; the board objective is the bootstrap default (top half). No seed entry in Early Access. | `NewCareerSetup.Prepare(seed)` / `Select(club)` / `Start()`. The seed is a parameter: the host binding supplies entropy, this assembly reads no clock and no `System.Random`. |
| **D-P7-2** save promise | One autosave slot, written when a career is created and after every played round and every season roll, plus three manual slots. **Continue** loads the most recently written loadable slot directly; **Load** opens a picker, where a save can also be deleted (owner, December 31, 2026). | `CareerSaveSlots` (four slots; `.tdsave` + client-owned `.slot` sidecar; store-wide monotonic write sequence decides "latest" without clock or file timestamps; since v0.45 a load refuses a save that no longer matches its sidecar's recorded digest, and the slot is marked Damaged). `CareerSession` autosaves; `LoadCareerSource.TryContinue/TryLoad`. |
| **D-P7-3** progress semantics | **Day-granular.** The primary action advances one day; the match appears when its day arrives. | `CareerProgress.NextAction` — exactly one legal action, derived from #30's own guards (table below). |
| **D-P7-4** mandatory blockers before progress | **None.** The lineup is the existing auto-selection (`LineupSelector` behind #30's availability filter). Progress is disabled only while an operation is running. | `CareerSession.IsBusy` / `CareerHomeViewModel.IsProgressBlocked`. |
| **D-P7-5 = D-10** incompatible-save promise | **Saves are breakable through PM-3** (roadmap C4 / D6 / D-10, decided October 18, 2026). *Extended November 3, 2026 (roadmap D-10, v0.86): breakable until the owner's release-readiness checkpoint (D-14; no Early Access planned).* A format-version bump rejects older saves under D-10. General migration remains parked under #50. | For the one-off #43 T1 exception approved by the owner, a slot is `Ready` when its sidecar records the current v9 frame and matching nested versions, or the supported v8 league frame and matching v8 nested versions. Loading v8 supplies the implicit league binding, and the next save writes v9. Unsupported frame or nested versions are `Incompatible`. Those slots are listed and can be overwritten. Load and Continue skip them. A Ready slot whose save fails to decode is marked `Damaged` and no longer qualifies for Continue. [Season save compatibility](../specs/season-competition-loop/appendices.md) |
| **D-P7-6** career match interactivity | **Owner decisions, revised November 4 (D-11):** interactive career matches and delegation wait together until staff ships. PM-2 keeps Career Home round resolution. Future coach policy runs on the simulation thread/shared queue; adaptive opponents use deterministic profile variety. No mid-match saving; Home saving on the same calendar day remains valid. | [Canonical draft](d-p7-6-interactive-career-match-amendment-draft.md) **PARKED** (v0.9 technical content plus an unreviewed §11 carry-forward list; AR-3's proposed fixes unreviewed) until #34 T0 is scheduled. On unparking: independent re-review, real staff/medical/policy, domain-owned record and playback/lifecycle amendments, and technical approval. No new career match edge exists. |

**The progress rule (D-P7-3), against #30's guards.** The client offers only what `SeasonLoop` would
accept, and each withheld action is one #30 refuses (each row has a positive-control test):

| State | Offered | Seam | Withheld, and why #30 refuses it |
|---|---|---|---|
| mid-season, clock before the pending fixture day | `AdvanceDay` | `AdvanceDays(1)` | Play: `PlayNextRound` refuses a round the clock has not reached (§3.3) |
| mid-season, clock ON the fixture day | `PlayMatchday` | `AdvanceAndPlayNextRound()` | Day: `AdvanceDays(1)` would pass the target — KD-4 / FR-SN-011 |
| season complete, final fixture day not yet ticked | `AdvanceDay` | `AdvanceDays(1)` | Roll: ERR-030-053 — the final day's finance accounting must precede settlement |
| season complete, final fixture day ticked | `StartNextSeason` | `RollToNextSeason()` | — (the roll opens the next season; its first fixture day is then ahead, so `AdvanceDay` follows) |

**ERR-038-005 — #38 Appendix C had one season row, and the owner's progress model needs three.**
Appendix C (and `IntentKind`'s own "append ordinal 4 when #30 is built" note) routed only
`AdvanceRound → AdvanceAndPlayNextRound`. With day-granular progress the season dispatcher also owns
`AdvanceDays(1)` and `RollToNextSeason()` — both existing public #30 seams, so the Appendix C rule
("each kind maps to exactly one existing public seam") holds. Landed together: `IntentKind`
**appends** `AdvanceRound = 4`, `AdvanceDay = 5`, `StartNextSeason = 6` (ordinals 1–3 unchanged);
`ManagerIntent` gains three payload-free factories; the new `IntentRouting` is the single
match-vs-season classifier; `MatchTacticsDispatcher` refuses the season kinds with a routing message;
and #38 Appendix C gains the two rows. The KD-U2 drift guard (`EveryMatchIntentKind_MapsToACommandKind`)
would otherwise have failed on the new kinds — it now skips season kinds through `IntentRouting` and
**counts** the three match kinds, and a sibling test asserts every season kind is refused by the match
channel, so the guard is narrowed by classification, not weakened.

**What landed (host-free, gate-compiled, `src/client-app/` unless noted).**

- *Navigation* — `ClientScreens` gains `CareerHome` (5), `NewCareer` (6), `LoadCareer` (7).
  `ClientScreenFlow` gains a seven-registration constructor (the four-registration PM-1 constructor and
  graph are unchanged) and eight guarded career moves: `OpenNewCareer`/`CancelNewCareer`/`StartCareer`,
  `OpenLoadCareer`/`CancelLoadCareer`/`EnterLoadedCareer`, `ContinueCareer`, `QuitToMainMenu`. Both form
  screens are **`Replace`d** by Career Home, so the career root always sits exactly one screen above
  Main Menu and Quit can never land on a stale New/Load form — locked by where Quit lands. On a
  four-screen flow every career move throws.
- *Career runtime* — `CareerSession` owns one running career. **New game (C4)** is the canonical full
  composition: `LeagueBootstrap.Generate` → `ProgressionEngine.SeedFrom` (#28 roster authority, KD-4) →
  `PlayerCareerStates.ForLeague(new ProgressionSquads(...), armed)` (#29/#41, production dial posture,
  FR-MD-027) → `new DisciplineState()` (#44) → `League.CreateLoop` (#40 bootstrapped once, FR-FN-025) →
  autosave. **Resume** threads every `SeasonSaveManager.Load` block back verbatim; the league is
  regenerated from the saved world seed for club identity only, never rosters. `Execute(action)`
  accepts only `NextAction`; `Revision` increments per operation; an autosave failure does not undo the
  step and is held in `LastAutosaveError` until the next success (ux-experience-architecture §7 rule 5).
  `CareerSessionHolder` is the one owned, constructor-injected slot for "the active career".
- *Season dispatcher* — `SeasonCommandDispatcher` is the #38 Appendix C season dispatcher: routes the
  three season kinds through `CareerSession.Execute` (one path for intent and direct call), refuses
  `None` and match kinds (F3).
- *Screens' sources* — `CareerHomeSource` → `CareerHomeViewModel` answers ux-detailed-plan §7.5 in
  order from LIVE surfaces only: what changed (`CareerChange`: managed result / roll outcome), what needs
  attention (injured count via #41 `IsAvailable`, objective on/off track, autosave error), what is next
  (the managed club's fixture in #30's own fixture list, its day, days until), how to progress
  (`NextAction`, `IsProgressBlocked`), plus the ordered table with names. It **caches on the session's
  `Revision`**, so a per-frame `Project()` allocates nothing between operations (#30 has no writer but
  the session, FR-SN-032). `NewCareerSetup` → `NewCareerViewModel`; `LoadCareerSource` →
  `LoadCareerViewModel` (`CanContinue` is Main Menu's Continue enablement; `LastError` is kept until the
  next success; a failed load leaves the active career untouched — §7 rule 4).
- *ui-framework* — `IntentKind` 4–6, `ManagerIntent` factories, `IntentRouting`, the match-dispatcher
  refusal (ERR-038-005).

**Tests.** `ClientApp.Tests` +34 (`ClientScreenFlowCareerTests` 6, `CareerProgressTests` 6,
`CareerSessionTests` 8, `CareerSaveSlotsTests` 7, `CareerScreensTests` 7) plus the three career screens
added to `ClientScreensTests`' three locks; `UiFramework.Tests` +2 with the KD-U2 drift guard narrowed by
classification. The decisive lock is `ResumedCareer_ContinuesExactlyAsTheUninterruptedOne`: two careers
from one seed, one saved to a manual slot and resumed mid-season, played on in lockstep — season state
`FieldsEqual` **and** `SeasonLoop.Snapshot()` bytes equal. All career suites run under
`RoundResolutionMode.QuickSimAll` (a whole season in seconds); `ManagedThroughEngine` is the
production default and is exercised by the existing #30 suites.

**No sim reach.** No `SNAPSHOT_SCHEMA_VERSION` or `SEASON_SAVE_FORMAT_VERSION` change, no RNG stream,
domain tag, draw site or draw-order change; the client calls only public #30 seams. No scenario window,
rate band, corpus fit or perf baseline is perturbed.

**Remaining PM-2 work and deferred interactive follow-up.**

1. **P7b — UGUI binding accepted on the pinned host; Career on at startup since November 20, 2026**
   ([evidence](evidence/host-52d1f000-20261120/README.md)). As first implemented: Career Home,
   New Career, Load Career and menu entries consume cached worker-backed snapshots. Seven-screen
   visibility/root validation and optional shell composition exist; `_enableCareer` defaults false.
   The binding uses the S0 formatter/focus/layout system. Career matchday work uses the existing
   synchronous season operation on a worker, with `IsProgressBlocked` and duplicate-action guards.
   Actual Unity compile/runtime, pseudo-locale, text-scale, focus and copy acceptance remain due.
2. **Deferred: interactive career-fixture seam (D-P7-6), after staff ships** — #30 owns the engine/round/finalizer;
   its domain handle collects private disciplinary/participation records; the session only pumps observations.
   New named career preparation/report/Home moves must preserve provenance and PM-1 behavior.
   Roadmap D-11 records selected-coach delegation, no player re-entry, adaptive opponent, no saving
   during the match and finish/save/exit. The [canonical amendment](d-p7-6-interactive-career-match-amendment-draft.md)
   v0.9 consolidates those choices and retained round/observer/eligibility obligations. Technical
   approval and #30/#26/#34/#41/#44/#38 amendments remain due; no interactive seam exists yet.
   **AR-3 boundary:** v0.8 failed independent review. v0.9 proposes domain-owned collection,
   acknowledged pause/accelerated playback (this plan §6 + match-viewer), explicit fault/close/save
   recovery and stronger tests. The owner deferred delegation until staff ships, selected queued
   simulation-thread coach policy and deterministic profile variety. Interactive career matches are
   deferred too. PM-2 keeps Home resolution; no early #34 slice or interim in-match Exit is required.
   P7b remains an independent opt-in candidate.
3. **S1 UX Gates B–I** — `docs/design/ux-s1-gate-a-audit.md` records Gate A against this landing.
   **November 4 scope refresh:** retain the October 18 audit and refresh the current S1 delta
   against P7b/Home round resolution under revised D-11. S1 does not wait for deferred D-P7-6 approval.
   The eight tasks in the execution plan/protocol cover readiness inspection, Home resolve/result,
   table feedback and between-round saving. Recruitment remains deferred; availability/independence
   are still due before Gate F, and the S0 owner-review waiver does not apply. The later interactive
   career slice requires another contract/source-backed UX delta.
   **P7b (item 1) does not wait for items 2–3:** Career Home, New Career, Load Career and Main Menu
   bindings proceed against the landed sources; the matchday edges are added when item 2 lands.
   **November 3 working implementation:** `ClientScreenVisibility` covers seven screens and
   `ClientShellWiringValidator` has a seven-root overload with the same fault precedence as PM-1.
   `ClientCareerCoordinator` owns background new/load/progress/save work and publishes immutable cached
   views only when the UI calls `Refresh`. All three career registrations use those cached views;
   Home's registered dispatcher queues the existing `SeasonCommandDispatcher`, never direct UI-thread
   mutation. Duplicate actions/navigation are refused from acceptance until UI consumption. Startup
   storage recovery and preview generation also run off-thread. Failures keep a persistent reason;
   failed Load never navigates. `ClientMatchCoordinator` optionally composes these registrations into
   its seven-screen flow, services career completion without a match context, refuses demo actions
   during career work, and waits for accepted work at disposal.
   **November 3 UGUI candidate:** `ClientShellBehaviour` now optionally validates/composes seven roots
   and initializes career storage. `S0ScreensBehaviour.Career.cs` binds menu entries, club choice,
   Home/table/progress, save-slot states and manual saves through cached views. It reuses shared
   scrolling/layout/focus and isolated `CareerScreenText` roles. `_enableCareer` defaults false;
   no scene is changed. The [binding README](../../src/match-client-unity/README.md) records setup
   and host acceptance checks. Linux ClientApp: 218 passed / 3 diagnostic skips, documented crash
   fixture excluded. Actual Unity compilation/runtime and S1 UX approval remain unverified.
   **Host setup/validation still due:** assign seven actual roots and enable career per the README;
   verify initialization, visibility, focus, cached bindings and worker behavior in Unity. Do not call raw career
   sources while work runs. Disable navigation/mutation while `IsBusy` (Home's cached
   `IsProgressBlocked` changes immediately), show persistent `LastError`/autosave errors, and preserve
   incompatible/damaged/empty slot states. Initialization may be retried after failure. For current
   shutdown behavior, see the November 18 entry below. Runtime UGUI validation, localized S1
   copy, focus/reflow, pseudo-locale/scale checks and pinned-host compile/runtime remain outstanding.
   **November 18 shutdown implementation:** the UI stops publication and closes writer admission
   before requesting cancellation. The worker abandons unfinished matchdays at #30's checkpoints.
   Shutdown waits for an already admitted slot transaction through commit or rollback. This includes
   storage recovery and damaged-sidecar invalidation. The detached worker retains its state until exit.
   The tracked scene keeps career opt-in until the pinned host passes compile, Play, close and Stop
   checks. See the [design and acceptance cases](career-shutdown-cancellation-design.md).

   Gate-A audit v0.4 prepares an unadopted delta. [Recruitment brief](../design/ux-s1-recruitment.md)
   records recruitment **deferred by the user November 3**, with no contacts or confirmations.
   S1 testers run at Gate G after a complete current-PM-2 Gate-F prototype,
   which may be host-free. No approval, participant attestation or host acceptance is inferred.
4. **Settings / accessibility** (#49 runtime) and **suspension attention** (#44 has the data; no
   per-club unavailability projection is admitted yet) — both `FUTURE-BLOCKED` for Career Home.

### P8 — Transfer and club-finance screens (PM-3, roadmap D-13) — host-free half LANDED 2026-11-05, AR-2 T1–T4 fixes recorded

**Governance.** The owner put transfer and finance screens into PM-3 on November 4, 2026 (roadmap D-13).
This section extends §5-P7 on the same precedent: #31 and #40 are APPROVED **and implemented**
(`src/transfers/`, `src/club-finances/`), so #38 §7.1's data-spec gate is met. UX status authority is
[`ux-detailed-plan.md`](../design/ux-detailed-plan.md) §8.1; the journey audit and draft Gates B–C are in
[`ux-s2-transfers-finances.md`](../design/ux-s2-transfers-finances.md). The owner answered its Q1–Q3 on November 5, 2026:

| ID | Decision | Implementation consequence |
|---|---|---|
| **D-P8-1** price shown | Estimated value: #31's base `PlayerValuation.ValuePlayer(attributes, age)`. The club's acceptance price also applies its positional need, so it is not shown. | The row carries `EstimatedValue`; the offer fee is pre-filled with it. **Fog condition (M7):** external players' current ability and estimated value are read from truth until #32 T0 (#32 KD-2: manager-side surfaces read only `KnownPlayer`; fog is off at its minimal tier, so nothing differs today). At #32 T0 they MUST switch to `KnownPlayer`; a value-from-knowledge seam would then be filed against #31/#32 (FR-UI-020), not added client-side. |
| **D-P8-2** saving | No autosave after a transfer. Autosave stays after rounds and rolls (D-P7-2). | `CareerSession.SubmitTransfer` never writes a slot. |
| **D-P8-3** counter-offers | No counter figure in PM-3. | `CounterOffered` is shown as "close"; no #31 seam is filed. |

**Scope of this slice.** Host-free code spans `src/client-app/`, `src/transfers/` and `src/season-save/`.
The Unity notice binding also consumes projection errors, pending pinned-host validation. The owner
amendments are #31 FR-TX-030 (ERR-031-017), #30's observer seams (ERR-030-059), and #38 C.2
(ERR-038-006). Framework and match-engine code are unchanged.

- *Navigation.* `ClientScreens` gains `Transfers` (8) and `ClubFinances` (9). `ClientScreenFlow` gains
  a nine-registration constructor (`HasTransferScreens`) and four moves, each from or back to Career Home:
  `OpenTransfers` / `CloseTransfers` and `OpenClubFinances` / `CloseClubFinances` (Push / Pop, so Back and
  Quit keep their P7 meaning). `ClientScreenVisibility` maps both ids. The seven-registration constructor
  is unchanged.
- *Runtime.* `CareerSession.SubmitTransfer(in Offer)` remains one busy/revision operation through
  `SeasonLoop.SubmitTransferBid`, returning #31 outcomes unchanged and never autosaving (D-P8-2).
  `CareerSession.DiagnoseTransfer` and `SeasonLoop.DiagnoseTransferBid` expose #31 FR-TX-030's pure
  preflight on the worker (ERR-031-017 / ERR-030-059). SubmitBid shares that diagnosis and preserves its
  existing caller-contract exceptions as the final backstop. No #31 wage upper bound is added.
- *Sources.* `TransferMarketSource` projects window, owner ceiling/committed/remaining budget,
  squad/club counts and player/contract rows with estimated value. `ClubFinancesSource` projects #40's
  finance view plus #31 contract wages, saturating only when the exact total exceeds long.MaxValue.
  WageBillAggregate stays "not tracked yet" while its #40 producer is absent. Both sources take
  remaining budget from `SeasonLoop.RemainingTransferBudget` (the #31 owner calculation); immutable
  view models carry it as data. The client formula helper `TransferBudgetRule` and its meta were deleted.
- *Coordinator.* The nine-screen route and null Transfers dispatcher are sanctioned by #38 C.2
  (ERR-038-006). `SubmitTransfer` runs on the serialized career worker: live #31 Diagnose first,
  then the interim client wage ceiling, then submission only on success. #31 issues map to localized
  TransferOfferIssue/TransferResult refusals; a repeated sale after a failed market projection is
  refused with LastError null and unchanged state. Results publish even if a projection fails.
  The five views refresh independently and each failed view retains its last good data; Home also
  unblocks progress. LastProjectionError is visible in the Unity notice after LastError. Failed
  Start/Load/Continue Home projection keeps the entry screen, sets localized LastError and clears the
  holder/career snapshots; Start's autosave stays on disk for Continue. Quit clears projection errors.
- *Snapshot hints and policy.* `TransferOfferCheck` is a non-authoritative UI hint over cached facts
  plus the client's wage policy, with its documented check order. It does not check either squad
  capacity. The worker's owner diagnosis is authoritative and can use a different order. Fee ≥ 0,
  length ≥ 1 and wage ≥ 0 belong to #31; the additional client wage ceiling is 50000000 per period
  (ERR-031-016, open owner decision). #31 remains unbounded above. Capacity/negotiation/budget/release
  results stay typed owner outcomes; invariant/integration defects still throw.
- *Copy.* Outcome, refusal and label text in `CareerScreenText` under `ui.career.transfer.*` /
  `ui.career.finance.*`; `transfer.issue.*` carries the refusals. `SquadFull` is split by direction (a
  sale's is the buyer's, named); `SquadDepleted` states the real rule, a complete starting eleven. Money
  formats through the formatter's new non-negative `long` argument type `L` (`S0TextRole` /
  `S0TextFormatter`); the S0 roles and content hash are unchanged.

**Tests.** Owner diagnosis covers every issue and a valid offer and agrees with SubmitBid; existing
#31 tests retain their legacy exception contract. Client tests cover owner wrapper/headroom reads,
no transfer autosave, typed worker refusals (including stale-market repeated-sale), entry projection
rollback, all five projection retention paths, Home unblocking, hint check order, exact/saturated wage
boundaries, long formatter cache updates and the S0 role-type identity. New behavior guards are
mutation-checked with the guarded code removed/changed and then restored. Measured suite and mutation
results live in CHANGELOG / CHANGELOG-src; Unity-host validation remains separate.

**Not in this slice.** The Unity pages, roots and the seven-to-nine-root wiring wait until the P7b binding
compiles on the pinned host; until then no Unity control reaches the new screens. **Known limitation:**
`ClientShellBehaviour` rejects wiring if the flow reaches a screen it has no root for (screens 8/9 until
their roots exist) instead of silently blanking. Contract renewal,
AI-initiated bids, counter figures and the counterparty ledger stay out (Gate A A4/A5/R11, ERR-031-013).

## 6. Deterministic manager-command channel (design detail)

This is the one part of the plan with genuine architectural risk, so it is specified further even
at this stage.

**6.1 Constraints, and what determinism can and cannot mean here.** Manager input arrives on the
**UI thread at an arbitrary wall-clock moment**, but the engine only accepts changes **at a
tick/stride boundary**. Quantizing application to the next boundary (§6.2) is *necessary* but **not
sufficient** for reproducibility: the tick *index* a live click lands on is itself a function of
wall-clock scheduling, pause state, and speed multiplier, so **a live human-driven match is not
byte-reproducible from the human's intent** — you cannot replay "the clicks." Reproducibility is
therefore defined against a **tick-stamped command log** (`(appliedTick, command)`): the match is
byte-identical given *the same `MatchSetup` (which carries the seed and the initial squads / tactics /
manager config / GK-heading flag) + the same log*. This is why the log is a P2 deliverable, not an
optional add-on — without it there is nothing to replay from, and the P6 acceptance test (§5-P6)
would have no defined "the same commands." A naive "call `SetTeamTactic` from the button handler"
fails on both axes: it races the sim thread **and** records no applied tick.

**6.2 Mechanism.** Commands are **enqueued** (thread-safe) on the UI thread and **drained on the sim
thread** by the `MatchClientDriver`'s pre-tick hook (§4), at a fixed point at the top of the tick
ahead of the AI phase — a command enqueued during rendering of tick *N* is applied at the top of
tick *N+1*. Each command carries only data that maps onto a **live** engine mutator (§3-2); there is
no path to poke engine internals or to invoke a pre-kickoff/boot mutator. Apply order within a
drained batch is FIFO and stable. Every applied command is appended to the tick-stamped log with the
tick it was applied at. The hook fires **inside `LiveMatchStreamer.TickOnce()`** (not the background
pacing-loop wrapper around it), so the threaded live loop and a direct head-less `TickOnce()` call
both exercise the drain — that is what makes the P2 determinism test meaningful. Commands enqueued
**after `MatchEnded`** must not mutate the finished match, and the **sim side is the authority** for
that (it reads the engine's live `_matchEnded`, not a lagging frame): `SubstitutePlayer` already guards
`_matchEnded` (`MatchEngine.cs:1155`), and a `SetTeamTactic` / `SetPlayerTactic` staged post-end never
commits — its pending→active commit runs inside the AI phase, which the engine freezes at full time
(the match-flow full-time transition freezes AI/Physics/Resolve). The UI's enqueue-time check (from the
latest frame's `MatchEnded`, which trails the sim by ≥ 1 frame) is therefore a best-effort early-out
only — it **cannot** be the guarantee, because a command can pass it in the window between the sim
setting `_matchEnded` and the UI observing it. Such a straggler is harmless: it is either dropped by the
sim-side guard when next drained, or never drained at all (the auto-paused sim does not tick) — either
way it never mutates the finished match. The UI also gates tactical input at full time (§5-P5) so a
click does not silently no-op. **Design requirement (not assumed):** any live command whose applied
tick would fall at/after `MatchEnded` must be dropped sim-side; where an existing mutator lacks that
guard, P2 adds it at the drain.

**6.3 Save / restore integrity.** Distinct guarantees, all required by §2's done-criteria:
- **Live save → restore (from the current point):** covered by the **existing** snapshot
  serialization — a committed tactic (v9/v10 `TeamTactic`/`PlayerTactic`), a substitution
  (`_activeBenchSlot` + counts + on-pitch attributes), and manager/GK-heading state (v13/v18) are all
  already in the snapshot, so restoring from a snapshot taken *after* a change re-ticks identically
  **with no `SNAPSHOT_SCHEMA_VERSION` bump**. **Invariant (new):** a durable capture must run **on the
  sim thread, with the command queue fully drained** — the engine is single-threaded (only the sim
  thread may touch it, per the `LiveMatchStreamer` single-writer invariant), and a command
  enqueued-but-not-drained at capture time would be silently lost on restore. So a UI-thread save
  request **never calls the engine directly**: it sets a request flag serviced on the sim thread, which
  drains the queue, takes the capture, and hands the resulting bytes back to the UI thread — the same
  disjoint-by-construction rule as the frame read (§4). A naive UI-thread `CaptureDurablePayload` call
  would tear-read mid-tick engine state → corrupt save or crash.
- **Servicing the save when the sim is not ticking (paused / full-time):** the save-request flag must
  be serviceable **without advancing a tick**. The two states where a user most wants to save — paused,
  and the auto-pause at full time (§6.2) — are exactly the states where the pre-tick hook never fires,
  so binding save to "the next tick boundary" would make save-while-paused hang and a completed match
  unsaveable. The streamer therefore exposes a **`ServiceOnce()`** seam (§4/§5-P0): one controlled
  sim-thread pass that drains the command queue and honours a pending capture request **without ticking
  the engine**. The driver invokes it for a save regardless of pause/ended state (the engine is
  quiescent when paused, so a capture there is clean); while running, the pre-tick hook already performs
  the same drain-then-service step each tick, so the two paths share **one** servicing routine (no
  second code path to keep in sync). A completed (`MatchEnded`) match is therefore saveable.
- **Replay from an earlier point (rewind):** requires the tick-stamped log (post-snapshot commands
  are not in an earlier snapshot). P2 *produces* the log; the on-disk persistence + scrub-back
  *feature* that consumes it is deferred (§11) — but the in-memory log itself is not deferred.
- **`EnableGkHeading` interaction:** a GK-heading-on match **is saveable** — no special-casing. Verified
  against `MatchEngine.cs`: `EnableGkHeading` serializes its cross-tick state at
  `SNAPSHOT_SCHEMA_VERSION` 18 (its own contract documents "a flag-on engine is … snapshot-safe"), and
  `CaptureDurableHeader` / `CaptureDurablePayload` do **not** throw on the flag, so the "already in the
  snapshot" guarantee of the first bullet applies unchanged — no `SNAPSHOT_SCHEMA_VERSION` bump, no
  save-affordance gating, and `EnableGkHeading` stays the ordinary P0 setup-only toggle (§3-2). (This
  supersedes an earlier draft that treated GK-heading as save-hostile; that reflected a Phase-1
  fail-loud the project's Phase-2 v18 serialization has since removed — the one live boundary this plan
  had against the engine, re-checked against current source.)

**6.4 Boundary with the browser viewer, and with playback controls.** Two separations, both
load-bearing: (1) the browser `LiveMatchServer` stays playback-only, permanently; this game-command
channel lives **in-process** (Unity UI → driver → sim thread) and is never folded into the loopback
frame stream — remote input, if ever wanted, is a separate authenticated endpoint (§3-7). (2)
**Pause/speed are not game commands.** They are presentation pacing that must never affect tick
content (the browser viewer's core invariant), so they stay on the streamer's existing playback
surface — never the `ManagerCommandQueue`, never the tick-stamped log, never the digest.

## 7. Rendering, camera, HUD (P4/P5 detail)

- **Reuse the geometry that already exists:** `MatchViewerConstants` carries the IFAB pitch-marking
  catalogue the HTML viewer draws; the Unity pitch renders from the same `[FIXED]` values (one
  source of truth for markings across both Views).
- **Coordinate mapping:** engine coordinates are corner-origin (X 0–105 goal-to-goal, Y 0–68
  touchline, Z up) — the View maps to Unity world/screen space in one documented adapter, the only
  place the mapping lives.
- **Interpolation:** render at display rate, interpolating agent/ball positions between the last two
  captured frames (P3) so motion is smooth despite the 10/60 Hz sim cadence — a pure View concern,
  never fed back into the sim.
- **HUD:** score + match clock (reusing the browser viewer's minute-rounding fix), speed indicator,
  collapsible stats panel.

## 8. The Unity host bootstrap (P4)

`MatchClientBehaviour` is the project's first `MonoBehaviour`/PlayerLoop host. It is deliberately
**thin**: lifecycle (`Awake` constructs `MatchSession`, `OnDestroy` stops the streamer), a
per-`Update` frame read + render, and UI-event → command-enqueue. All non-trivial logic stays in the
host-free `match-client-core` (P0–P3) so it remains shim-testable; the Unity-only `match-client-unity`
assembly (excluded from the shim gate, §5-P0) and its `MonoBehaviour` are verified only at a cert run.
This is also where the profiling-marker convention (src/CLAUDE.md §ProfilerMarker) first gets a real
render/Update loop to instrument.

## 9. Testing strategy

- **Host-free (shim, every push):** command-queue determinism (enqueue/drain ordering, apply-tick,
  FIFO batch), the drained-empty-queue-before-capture invariant (§6.3), the `ServiceOnce()`
  save-capture path while **paused and at full time** (§6.3 — a save taken paused/ended round-trips to
  an uninterrupted run), the sim-side post-`MatchEnded` command discard (§6.2 — a command enqueued in
  the end-of-match window is dropped, not stranded), observer-neutrality re-lock for the extended
  frame, interpolation/camera/stat math unit tests, `MatchSession` lifecycle, and
  the P6 `ScenarioRunner` cross-spec scenario (same `MatchSetup` + **same tick-stamped log** ⇒ digest
  equality + save/restore-with-log round-trip). **This proves the reproducible-from-the-log core —
  apply-tick determinism, drain ordering, and log-driven replay — without a Unity host.** (It does
  *not* claim live wall-clock click timing is reproducible; by §6.1 it is not, and reproducibility is
  defined against the log, which is exactly what these tests exercise.)
- **Host (cert run):** scene boot, 60 FPS render, live tactical input through the UI, post-match
  report; FR-PO-052-class render-loop perf capture on the pinned tuple.
- Follows the project's established split: logic is gated in CI; the rendering skin is human/cert
  verified, exactly as `certification-platform.md` already partitions determinism vs. host concerns.

## 10. Risks, dependencies & open questions

| # | Item | Disposition |
|---|---|---|
| R1 | **Unity host availability** for P4–P6. | Mitigated: the July-19 recert opened the pinned host; P0–P3 need no host, so work proceeds regardless. |
| R2 | **Input determinism** (the core risk). | Contained in P2/§6; reproducibility defined against the tick-stamped log (§6.1), fully head-less-testable; heaviest adversarial focus. |
| R3 | **Snapshot schema churn.** | Avoided: live save/restore is covered by the existing v9/v10/v13/v18 serialization **when the command queue is drained empty at capture** (§6.3); the tick-stamped log is an in-memory match-record artifact needing no `SNAPSHOT_SCHEMA_VERSION` bump. Confirm the exclusion set at promotion. |
| R4 | **Scope creep into stats/career.** | Hard-fenced in §11; this client is Match-View-only. |
| R5 | **UGUI vs UI Toolkit.** | Master plan pins UGUI for Stage 1; revisit only if it becomes a real constraint. |
| Q1 | Journal scope. | **Settled:** the in-memory tick-stamped command log is in **P2 scope** (required for §2 item-3 determinism and the P6 test, §6.1); only the on-disk replay/rewind *feature* that consumes it is deferred (§11). |
| Q2 | 2D-first vs. 3D. | Recommend **2D-first** per master plan Month 1-2; 3D is a later polish spec. |
| D1 | Depends on: match-engine observation surface (exists), public mutation API (exists), `LiveMatchStreamer` (exists), pinned Unity host (exists). No upstream blockers for P0–P3. | — |

## 11. What this plan does NOT do

- No heatmaps / xG / PPDA / advanced-stats overlays (master plan §3.3 — separate Stage-1 stats
  spec).
- No season/career/transfer flow — the client boots a single demo match via `MatchSession`; wiring
  it into a career loop is separate Stage-1+ work.
- No audio, no art/animation polish, no 3D (2D-first).
- No on-disk replay/rewind feature — P2 produces the **in-memory** tick-stamped command log; persisting
  it and building scrub-back / rewind on top is a separate Stage-1+ feature (§6.3).
- No networking / multiplayer / remote input (Stage 5+; §6.4).
- No new numbered spec **yet** — this is a design supplement; promotion to a numbered UI spec (the
  first member of the Stage-1 UI layer) follows the #21/#22/#27 precedent if/when the owner elects.

## 12. Recommended next step

~~Promote this note through one adversarial-review cycle to convergence (per project convention),
then land **P0–P2 host-free** first — the foundation + the deterministic command channel — since
that is the highest-risk, fully-testable core and needs no Unity host. The rendering skin (P4–P6)
follows once the input/determinism core is locked and a cert-host slot is scheduled.~~
**DONE** — AR converged at AR-8; P0/P2 landed 2026-07-24, P1/P3 landed 2026-07-27.

~~**Next step (2026-08-03): P6's head-less closed-loop scenario, before P4.** Both preconditions the
original recommendation named are met — the input/determinism core is locked, and the cert-host slot
is no longer hypothetical (the July 19, 2026 certification, `certification-platform.md` v1.4, now v1.6
✅ PINNED, cleared the host block on P4–P6).~~

~~The ordering argument is the shim gate. `match-client-unity` is in
`generate_projects.py`'s `SHIM_EXCLUDED_ASMDEFS`, so **every P4/P5 line is invisible to
`tools/dotnet-ci`** and verifiable only on the pinned host. §5-P6's scenario is the opposite: it is
head-less, gate-verified on every push, and depends on nothing in P4/P5 — it asserts that two runs
with the same `MatchSetup` + tick-stamped sequence are digest-identical, and that
save@N → restore → replay equals an uninterrupted run. Landing it first means the render skin arrives
against an existing determinism lock rather than ahead of one, which is the §9 testing strategy's own
posture and the direct lesson of the capstone that asserted a match ticked while every match was a
0–0 deadlock (ERR-030-014).~~

**DONE — the head-less half of P6 LANDED 2026-08-03** (see the v0.10 Version History row). Both
scenarios are in `src/match-client-core/tests/`, on the #19 `ScenarioRunner`, gate-checked every push.

~~**Next step: P4 on the pinned host**, with P5 and the on-host half of P6 (scene boot, 60 FPS render,
live tactical input through the UI, the FR-PO-052-class render-loop perf capture) after it. Nothing
head-less is now blocking: the render skin arrives against an existing determinism lock, which is
exactly what the ordering argument above was for.~~

**DONE for its host-free half — P4 was split into P4a / P4b, and P4a LANDED 2026-08-03** (see the
v0.12 Version History row and §5-P4). Rule 1 below says every decision the render skin makes belongs
in a gate-compiled assembly; P4a is that rule turned into a phase, so it ran host-free ahead of the
skin exactly as P6's head-less half did. It also surfaced KD-P4a-1 — a stale goalkeeper flag in the
streamer's boot-time roster cache, which had been wrong in the browser viewer since P1 and would
have been inherited wholesale by a Unity roster type.

~~**Next step: P4b on the pinned host**, then P5 and the on-host half of P6 (scene boot, 60 FPS render,
live tactical input through the UI, the FR-PO-052-class render-loop perf capture). P4b now binds a
render model that is already decided and already tested, so what the host verifies is binding, which
is precisely what §12 rule 1 was aiming at.~~

**Amended August 7, 2026 — P5 was split the same way P4 was, and P5a LANDED** (see §5-P5 and the
v0.16 row). The rule-1 argument that produced P4a applies to the shell's own decisions — which
controls are live in which match state, and what the speed buttons offer — and those had not been
extracted. They now live in `match-client-core`, gate-compiled and test-locked.

~~**Next step: P4b on the pinned host**, then P5b and the on-host half of P6. Both remaining phases now
bind surfaces that are already decided and already tested, so what the host verifies is binding —
which is precisely what §12 rule 1 was aiming at. **The one open decision ahead of P5b is a layering
question, not an implementation one:** where the four screens' `ScreenId` catalogue and navigation
graph live, given FR-UI-010 forbids the framework and `ui-framework` sits above `match-client-core`
(§5-P5a, and the same question as roadmap §6 item 2).~~

**The layering decision is RESOLVED and LANDED (2026-08-07, v0.17)** — `src/client-app/`, a new
gate-compiled assembly above `ui-framework`, holds the catalogue and the graph (§5-P5a's resolution
block). **Next step: P4b on the pinned host**, then P5b and the on-host half of P6, with nothing now
ahead of P5b: both remaining phases bind surfaces that are already decided and already tested, so
what the host verifies is binding — which is precisely what §12 rule 1 was aiming at.

### Status change, August 3, 2026 — this plan is now the only UI track

The owner reversed the roadmap's B6 decision: **the product ships this client**, not the web-hosted
viewer (`path-to-playable-roadmap.md` §7 supersede note, v0.11). P4–P6 stop being "the native client we
also want eventually" and become the critical path to a shipping UI. Three consequences for how P4 is
built, in priority order.

**1. The gate cannot see this assembly, and that is permanent — so keep logic out of `MonoBehaviour`s.**
`match-client-unity` is in `SHIM_EXCLUDED_ASMDEFS` and will stay there: the Unity shim covers `Vector2`,
`Vector3`, `Mathf`, `Debug` and `Profiling` — value types and statics that can be reimplemented honestly
— and there is no honest head-less `MonoBehaviour`, `GameObject` or `Camera`. **Do not extend the shim
to buy coverage.** A `MonoBehaviour` stand-in that never receives a lifecycle would let a render loop
that never runs report green, which is ERR-030-014's failure mode transplanted one layer up, and this
repo has already paid for that lesson once at the cost of months of 0–0 matches.

The mitigation is architectural, and P3 already demonstrates it: `FrameInterpolator` and
`FollowBallCamera` are plain C# in `match-client-core`, gate-compiled and test-locked, and they are
where the camera and interpolation *decisions* live. Hold that line for everything P4 adds. Anything
that decides — what to draw, where the camera goes, what a click means, which intent an input maps to,
when a caption shows — belongs in `match-client-core` or `ui-framework`. `MatchClientBehaviour` and its
siblings should assign `transform.position`, instantiate prefabs, and forward input events, and should
contain no branch a test would want to reach. Then the uncovered surface is *binding*, which a cert run
genuinely verifies, rather than *behaviour*, which a cert run verifies only along the paths someone
thought to click.

**2. Budget a cert-host run per landing, not one at the end.** The host block cleared July 19, 2026
(`certification-platform.md` v1.4, now v1.6 ✅ PINNED), so this is a scheduling choice, not an access problem. A
skin first exercised at the end is the never-compiled-surface trap; this project has hit that seven
times, including on a *production* assembly.

**3. `PM-1` must be re-established here.** It was reached on July 27 on the browser surface, and what
that proved — the substrate under a renderer is complete and correct — carries over unchanged, because
the substrate is unchanged. What does not carry over is the milestone itself: three of PM-1's four exit
criteria are statements about a *screen* (a `MatchSetup` from UI input, live tactical changes applied
through the command channel from a screen, a post-match `MatchAnalyticsResult` render). The fourth, the
determinism criterion, is met head-lessly and stays met. Treat the other three as open against this
client.

**What does not change:** no substrate work is needed before P4 starts. #38's view models and
dispatchers, `MatchFrameView`, `MatchViewModelSource`, `MatchTacticsDispatcher`, `NavigationShell`,
`MatchSession`, the command channel and the P6 determinism locks are all in gate-compiled assemblies and
are exactly what a UGUI skin binds — the "renderer is a leaf" property #38's contract was written for,
now being used in the direction it was designed for. And no art pipeline is implied: §5-P4 is 2D-first,
the pitch renders from the IFAB `[FIXED]` geometry already in `MatchViewerConstants`, and agents are
primitives. Sprites are a polish decision, not a prerequisite.

**One thing P4 must not do.** `MatchSession` now exposes two mutually exclusive ways to advance a
match — `Start()` (the streamer's pacing thread) and `TickOnce()` (the head-less advance) — and the
Unity host uses the first. `TickOnce()` throws on a `Start()`ed session, so this is enforced rather
than documented, but `MatchClientBehaviour` should not be tempted to drive the sim from `Update()` via
`TickOnce()`: the pacing loop, not the render loop, owns the tick rate, and driving ticks from
`Update()` would make sim cadence frame-rate-dependent — the §3 constraint-1 violation this whole plan
is built to avoid.

## Version History

| Version | Date | Notes |
| 0.60 | 2026-12-31 | §5-P7: Codex review of `c6db8cd5` — Delete refuses a save whose description belongs to another save and repairs the slot; arrow keys move between column headings without sorting. |
| 0.61 | 2027-01-01 | §5-P7: Codex review of `8a42cb96` — Delete finishes an interrupted overwrite before it compares the slot, also for incompatible and damaged slots. |
| 0.59 | 2026-12-31 | §5-P7: owner request — columns can be added, removed, moved and resized in the squad table, the league table and the fixture list; Squad's first column is the place in the tactic, and value, fatigue, training focus, injuries, yellow cards, weaker foot and all attributes become optional columns. |
| 0.58 | 2026-12-31 | §5-P7: owner review of Squad — one sortable table with filters, stars, status and player details replaces the Players and Availability views; screen id 11 is retired; absences show the expected return date. Table of player data still to build. |
| 0.57 | 2026-12-31 | §5-P7: the owner replaced the week list with a month calendar and season numbers with years. Codex review of `bbf728ce`: places in the details are the ones after the matchday, Delete compares the save's contents under a lock, and a leftover file can be deleted from the picker. |
| 0.56 | 2026-12-31 | §5-P7: Fixtures rebuilt after the owner's review: column order, coloured scores, competition checkboxes, past seasons, best performers and media coverage. Delete checks the save again before it removes it. |
| 0.55 | 2026-12-31 | §5-P7, D-P7-2: Load career is a centred window with one card per save, the reason a save cannot be loaded, and Delete with a confirmation (owner). |
| 0.54 | 2026-12-30 | §5-P7: every played fixture shows its score, also after a load; form is latest on the left (owner). |
| 0.53 | 2026-12-30 | §5-P7: owner review of Career Home — the mockup's tabs with Availability as a view of Squad, Transfers and Finances pages, dates, form, named absences, links, and table places coloured for Europe and relegation instead of the board target line. |
| 0.52 | 2026-12-29 | §5-P7: New Career club panel gains sections for club data, with placeholders until the [club profile design](club-profile-design.md) is built. |
| 0.51 | 2026-12-29 | §5-P7: owner review of Main Menu and New Career — green highlight, Options, Credits, Exit game and the club details. |
| 0.50 | 2026-12-28 | §5-P5b: owner direction for Match View — full-window pitch with round players and drop-downs, or movable windows while simulating. |
| 0.49 | 2026-12-27 | §5-P7: the career screens follow the mockups' shell and card grid; record what differs from the mockups and which receipts are for the older layout. |
| 0.48 | 2026-12-21 | §5-P7: record the passing pinned-host checks for the Squad and Availability screens at `1b7c8810`. |
| 0.47 | 2026-12-21 | §5-P7: allocate screen ids 10 and 11, record the merged UGUI release and define the pinned-host smoke checks. |
| 0.46 | 2026-11-30 | §5-P7: record the T2/T3 bindings and the PM-2 exception from #38 §7.2. |
| 0.45 | 2026-11-25 | §5-P7 D-P7-2: `CareerSaveSlots.Load` checks the save's SHA-256 against the sidecar before decoding; a mismatch is an unloadable save (slot marked Damaged, Continue moves on). Chosen over a backup fallback (no backup survives a committed write) and over relying on #30's decoder (a changed value still decodes). Pinned host at `ae68453e` (November 30, 2026): clean compile, ClientApp EditMode 304 / 0 failed / 3 skipped, and the player flipped-byte check passed (`evidence/host-pr569-ae68453e-20261130`). |
| 0.44 | 2026-11-20 | §5-P7b: startup checklist items 6–8 passed on the pinned host at `52d1f000`; the tracked scene enables Career. |
| 0.43 | 2026-11-18 | §5-P7 cooperative career shutdown, discard of unfinished rounds and writer admission. Pinned host acceptance remains open. |
| 0.42 | 2026-11-05 | T5: §5-P8 as built after AR-2 T1–T4; owner preflight, visible projection failures and regression coverage. |
| 0.41 | 2026-11-05 | §5-P8 brought up to the code after two review rounds (`c1b43e0`, `b57c6cf`): `TransferResult` / `LastTransferResult` replaces `LastTransferOutcome`; `TransferOfferCheck` + `TransferOfferIssue` typed refusals (closed window refused at the coordinator, the session still throws); wage bound 0..50,000,000 (ERR-031-016 filed Open) and fee/length rules; independent projections with `LastProjectionError`; `SquadCount`, saturated wage line, `IsWageBillTracked`, `L` money type; D-P8-1 fog condition on #32; "no framework change" superseded by ERR-038-006 (#38 Appendix C.2); Unity shell rejection recorded as the known limitation; ClientApp 252 / 0 / 3. |
| 0.40 | 2026-11-05 | §5-P8 host-free half landed: screen ids 8/9, four moves, `CareerSession.SubmitTransfer`, `TransferMarketSource` / `ClubFinancesSource`, coordinator operation and copy; tests recorded. Unity pages pending P7b host compile. |
| 0.39 | 2026-11-05 | New §5-P8: transfer and club-finance screens, owner decisions D-P8-1..3 (estimated value, no autosave, no counter figure) and the host-free slice. |
| 0.38 | 2026-11-04 | D-P7-6 row pointer made version-neutral after the parked draft gained §11 (v0.11). No design change. |
| 0.37 | 2026-11-04 | D-P7-6 row points at the owner-parked draft (v0.10, status only). No design change. |
| 0.36 | 2026-11-04 | Point to failed AR-3 and proposed v0.9 fixes; name playback/§6 scope, deferred delegation and owner-selected queued policy/profile variety; interactive career play is deferred too and PM-2 retains Home resolution. No implementation or technical approval. |
| 0.35 | 2026-11-04 | Point to D-P7-6 v0.8 with restored replay/finalizer/drain locks and review traceability; technical approval and pinned-host acceptance remain due. |
| 0.34 | 2026-11-04 | Reconcile P7b opt-in binding candidate with current roadmap, canonical D-P7-6 v0.7 and deferred S1 recruitment; pinned-host/UX acceptance remains due. |
| 0.33 | November 3, 2026 | Consolidate the D-P7-5 checkpoint extension and D-P7-6 draft v0.6 / amended D-11 from parallel v0.32 branches. No contract approval or runtime change. |
| 0.32 | 2026-11-03 | D-P7-5 annotated: roadmap D-10 extended on November 3, 2026, so saves stay breakable until the owner's release-readiness checkpoint (D-14: no Early Access planned). The incompatible-slot behaviour is unchanged. Documentation only. |
| 0.32 (branch-local #534) | 2026-11-02 | **D-P7-6 contract moved to a #30 amendment draft; D-11 amended.** A review of the v0.31 bullet contract against `SeasonLoop` found it incomplete (substitutions vs the starting-XI inputs to #41 appearances and #44 ban serving; the card fold outside the engine snapshot; engine boot and per-tick card observation across assemblies). §5-P7 *Remaining* item 2 now points to the PROPOSED draft `d-p7-6-interactive-career-match-amendment-draft.md` v0.6. The owner amended D-11 the same day: no mid-match saves; quitting a match abandons it and returns to Career Home with the round unplayed (`Match → CareerHome` move); the starting eleven stays automatic. The D-P7-6 row is updated to match. Documentation only. |
| 0.31 | 2026-11-02 | **D-P7-6 re-scoped by owner decision (roadmap D-11).** The owner decided on November 2, 2026 that PM-2 managed fixtures are interactive and unfinished matchdays resume from a save; the October 18 "not an owner question" wording is superseded. §5-P7 *Remaining* item 2 gains the PROPOSED technical contract (reuse #30's existing `matchPresent` match block; stop-between-ticks seam; round lifecycle; exactly-once commitment through the existing finalization path; no-input parity, input-replay and season-commit locks; engine isolation during W8 B→C). Item 3 records S1 Gate A as recorded with a delta refresh due, and early participant recruitment. P7b proceeds independently of items 2–3. Documentation only; no code, schema or format change. |
| 0.30 | 2026-10-18 | **§5-P7 — career management screens (roadmap C3/C4): governance + host-free landing.** Records the owner's October 18, 2026 product decisions D-P7-1..D-P7-5 (club-only new game; autosave + 3 manual slots with direct Continue; day-granular progress; no mandatory blockers; D-10 breakable saves through PM-3) and the D-P7-6 seam fact (no interactive career-fixture seam, so no career → Tactics/Match edges). Landed in `client-app`: three career `ScreenId`s, the seven-registration `ClientScreenFlow` with eight guarded career moves, `CareerProgress` (the progress rule against #30's guards), `CareerSession`/`CareerSessionHolder`, `CareerSaveSlots`, `SeasonCommandDispatcher`, and the Career Home / New Career / Load Career sources; in `ui-framework`, ERR-038-005 (`IntentKind` 4–6, `IntentRouting`). ClientApp.Tests +34, UiFramework.Tests +2. No sim reach. Remaining: P7b host binding, the #30 interactive fixture seam, S1 Gates B–I. **PR 519 review amendment (October 27, 2026):** a failed sidecar write or swap no longer splits a slot's save from its sidecar (both temps are prepared first and a failed sidecar swap restores the backed-up save); a Ready slot whose save fails to decode is invalidated so Continue falls back to the next loadable slot; and the sidecar (layout v2) records every nested sub-blob format version, so an inner bump reads as Incompatible under D-10. A second review pass added: Resume validates its mode before the guarded rebuild, so a caller error never invalidates a healthy slot; and each sidecar records its save's SHA-256, so opening the store recovers a write interrupted between its two swaps (the staged sidecar is swapped in, or the backup is put back). A third pass made recovery keep every file when a sidecar cannot be read (a locked staged sidecar was being deleted as if invalid). A fourth pass made invalidation reversible and narrower: `MarkDamaged` sets the sidecar aside (`.slot.damaged`) instead of deleting it, and `RestoreDamaged` puts it back while it still matches the save; Resume invalidates a slot when #30's load or the rebuild from loaded contents fails, so Continue cannot get stuck on it; the sidecar swap keeps a backup that is put back if the replace fails; the sidecar is flushed to disk before it is swapped in; recovery at open never revives a set-aside slot from stale backups and puts back a save left only as its backup; and cleanup after a committed write is best effort. `RestoreDamaged` has no caller yet: retrying a set-aside slot needs a player-facing action with approved copy. ClientApp.Tests +23 more (+57 in all). |
| 0.29 | 2026-10-06 | Records consumed lifecycle/identity candidate and explicit development host; host-free evidence and pending Unity/full fixture comparison tracked separately. Complete localized screens and acceptance remain open. |
| 0.28 | 2026-10-05 | PR #479 review corrections: implementation pointer v0.2 with explicit analytics locking, observer composition and dependency-lock work; screen/navigation scope retained in B9b. Approved scope and host acceptance unchanged. |
| 0.27 | 2026-10-05 | Records #470 foundation merged at f276f700 with green PR CI; routes consumed lifecycle/identity/analytics and renderer attachment to the new plan. Full P5b/Gate-J acceptance remains open. |
| 0.26 | 2026-10-05 | Records the #470 Codex P2 fix: `AreAncestorsActive` fact plus `RootUnderInactiveAncestor` refusal; Unity compile 0 errors; ClientApp.Tests 26/26 EditMode. |
| 0.25 | 2026-10-04 | Records the #470 exact-head Unity 6000.4.9f1 compile at db38e211 (0 errors; two deferred CS0618; pre-existing CS0219). Compile requirement discharged; no runtime/test/Gate-J claim. |
| 0.24 | 2026-10-04 | PR #470 foundation candidate refreshed onto main fafb63fc after landed Gate I/owner acceptance. Records pure root/wiring/visibility decisions, temporary demo opt-in and remaining consumed lifecycle/localization scope. Fresh CI and exact-head pinned Unity compile remain pre-merge requirements; no P5b/Gate-J completion claim. |
| 0.23 | 2026-09-13 | **P4b host evidence, partial.** First on-host run of `MatchClientBehaviour`. `Scene.unity` is wired to eight placeholder prefabs authored to README §1: flat unit disc, ring and rectangle meshes with zero Y extent under a neutral root; the two stroked rings at the M26 fractions 0.022 and 0.10, outer edge at unit radius; the ball as a ×2 child of the 0.5-radius built-in sphere under a neutral root; Standard-shader materials exposing `_Color`. A 125 m × 88 m pitch plane sits at Y = −0.01 (README §5). Play mode on the pinned host: `ValidateWiring` and every `InstantiatePrefab` check passed; 22 markers, 22 possession rings, ball, shadow and 27 marking drawables were built; the camera followed the ball at about 220 FPS in the editor, with no project errors. A Game-view capture showed every IFAB marking and both team palettes. Two authoring findings. First, the hand-placed stand-ins in the previously untracked scene broke the contract in three ways the runtime checks would have rejected: a volumetric capsule marker, 90°-rotated quad roots, and a Y-squashed cylinder root. Second, README §1 does not say whether a stroked slot's stroke is centred on the unit radius or lies inside it; outer edge at unit radius was chosen and is recorded here as that choice, not as a contract reading. **Not verified:** click-to-select (the click path only logs until P5b), the 60 FPS cert-host render-loop capture, and a non-editor player build. No code change; project configuration (Built-in renderer, legacy input) was reconciled in the preceding commit. |
| 0.22 | 2026-09-11 | **P5b prerequisite:** `MatchSessionLifecycle` + eight host-free tests landed. Owner approves exactly one bounded deliberately-unconsumed prerequisite; no second unconsumed lifecycle/UI prerequisite may land before the Gate-I-authorized `Attach(MatchSession)` / shell binding consumes it. Chosen stale-never-started-reference boundary and Stop/direct-drive limits recorded; P5b remains open. |
| 0.21 | 2026-08-16 | **P4b AR round 4, Medium/Low findings (M19-M22/L12-L13), all fixed — plus M13's third regression, fixed with verified-fresh figures.** M19: `MatchClientConstants.RequireMarkingBandFitsBelowShadowLayer` (round 3's own M16 validator) had no lower bound on `MarkingLayerStepM` — a zero or negative step passed the ceiling check trivially, silently reopening the M16 z-fighting bug with no diagnostic — and its ceiling admitted a step 54-100x finer than the 1 mm M12 itself judged sufficient for the identical hazard at the identical camera distance. Fixed: the validator composes a strictly-positive check first; `MarkingLayerStepM`'s default rises 0.00001 → 0.001 m (matching M12's own judgment), and `BallShadowLayerHeightM`/`PossessionRingLayerHeightM`/`AgentMarkerLayerHeightM` rise together (0.08/0.081/0.082) so the resulting 0.027 m band still clears comfortably, keeping the same 1 mm inter-layer gaps M12 chose. M20: `MatchClientBehaviour`'s two rotation checks (`ValidateWiring`, `InstantiatePrefab`) used sign-sensitive `!= Quaternion.identity` — a legitimately-unrotated transform whose composed quaternion lands on the negative representative of identity was falsely rejected, by a message printing only `eulerAngles` (itself `(0,0,0)` for that case). Both now use a new double-cover-safe `IsIdentityRotation` (`|Dot| >= 1 - 1e-5`), and both messages print the raw `(x,y,z,w)` components too. M21: three doc comments — `BallRenderModel.WorldPosition`/`ShadowPosition` and `MatchClientBehaviour.RenderBall`'s comment — still described the ball's PRE-M17 (round 3) height behaviour; corrected to state the M17 radius floor (`WorldPosition.y == max(sanitised HeightM, Radius)`; `ShadowPosition` always the true ground point, never equal to `WorldPosition`). M22: the prefab-contract clause 2a never distinguished the marking circle and possession ring (STROKED, per `PitchMarkingKind.Circle`'s own doc: "a renderer that collapsed the two would draw a solid centre circle") from the marking spot/agent marker/ball shadow (FILLED); now named in both the type doc and the README's slot table. L12: `Update` had no H5-shaped try/catch — one non-finite frame coordinate (which `MatchRenderProjection` refuses fail-loud, and nothing upstream gates) threw every frame forever, camera and click handling never reached again; now wrapped, routing to `RejectWiring`, mirroring H5's own `Awake` catch with the same "top-level MonoBehaviour callback, not a per-frame inner loop" FR-CS-069 reasoning stated explicitly. L13: the README named no pitch/ground-surface placement requirement, even though `MarkingLayerHeightM` (the lowest M12/M16 layer) defaults to the same `Y = 0` an "obvious" turf plane would use; a new README section states the surface must sit strictly below it, with the pitch's extent for reference. **M13's doc-backprop finding regressed a THIRD time:** round 3's landing (`d17ab63`) updated `CLAUDE.md`/`README.md`/`file-manifest.md`/`open-issues.md`/this supplement but never `CHANGELOG.md`/`CHANGELOG-src.md`, whose newest row still claimed `MatchClientBehaviour.cs` v1.0 → v1.4 and `MatchClientCore.Tests` 165/165 — both stale (actually v1.5 pre-round-4, and 168/168 verified fresh by an isolated `dotnet test` run this round). Also fixed: `CHANGELOG.md`/`CHANGELOG-src.md` new v2.84 entries; `file-manifest.md`'s three self-contradictions (stale H1-H6/M1-M13/L1-L8 range, "two AR rounds", a README row still describing the assembly as empty); root `CLAUDE.md`'s and `src/match-client-unity/README.md`'s stale status lines *(round-5 note: the replacement figures and the `git log` citation written here were themselves wrong; both are DELETED rather than corrected — see v0.22)*; and THIS supplement's own §5-P4b job-list bullet, which still described markings placed "at one of four ordered `[GT]` ground-layer heights" — exactly what round 3's own M16 replaced with the band formula, now corrected to describe it. Gate: build 0 errors / 5 pre-existing warnings (verified by a full solution `-t:Rebuild`, none in this landing's files); `MatchClientCore.Tests` 168/168 (verified by an isolated run, since `run-gate.sh`'s `-clp:ErrorsOnly` build step and piped console output do not preserve a re-inspectable per-suite breakdown); whole-tree gate PASSED, quarantine empty; `MatchEngine.Tests` 436/0/10/446 in 42 m 3 s, unchanged from round 3's baseline. `match-client-unity` stays excluded by design, reviewed by hand. |
| 0.20 | 2026-08-16 | **P4b AR round 3, Medium/Low findings (M14-M18/L9-L11), all fixed.** M14: round 2's M13 backprop had stopped short — `src/match-client-unity/README.md`, root `CLAUDE.md`, `docs/tracking/open-issues.md` and root `README.md` (three spots) all still said the assembly was empty/unbuilt, and `MatchClientBehaviour.cs`'s own doc deferred the Active Input Handling requirement to "the Editor-setup instructions, which this file does not own" — a document that existed nowhere in the repo. The README is now that document: it records the P4b landing briefly and states the 8-slot prefab contract as a table, the Active Input Handling requirement, the host GameObject's own transform requirement (M15, below), and the 2-entry team-colour palette; the four stale docs are corrected to "code landed, host verification outstanding" without rewriting the surrounding history they sit in. M15: `ValidateWiring` gains a world-ROTATION check beside its existing scale check — `Instantiate(prefab, parent)` resets a child's local rotation from the prefab but still inherits the parent's WORLD rotation, and `PlaceRadial`/`RenderAgents`/`RenderBall` assign only world position and local scale, never rotation, so a rotated ancestor would silently tilt every circle, spot, marker, ring, ball and shadow while `PlaceLine`'s markings (which do assign a world rotation) stayed flat — with no diagnostic anywhere. M16: the marking layer becomes a BAND, not a plane — every entry from `PitchMarkings.BuildDrawables()` had been landing at the exact same `MarkingLayerHeightM`, so the boundary/penalty area/goal area/goal mouth all overlapped at each goal line, the centre spot sat exactly on the halfway line, and the centre circle crossed it twice. `BuildMarkings` now threads each drawable's index through to `PlaceLine`/`PlaceRadial` as `MarkingLayerHeightM + i * MarkingLayerStepM`, a new `[GT]` in `MatchClientConstants.cs` boot-validated (`RequireMarkingBandFitsBelowShadowLayer`, in `RequireFarRayMeetsGround`'s pairing-check shape) to keep `DRAWABLE_COUNT` steps of it comfortably under `BallShadowLayerHeightM`. M17: `MatchRenderProjection.ProjectBall` floors the drawn ball's world Y on its DRAWN radius (`BallMarkerRadiusM`, a legibility figure, 0.35 m by default) rather than zero — the prefab contract scales the ball uniformly by that radius, so a sphere of it centred on the engine's raw physical height (0.11 m at rest) had its lower hemisphere below the turf at every height under the radius, including rest, its single most common state, visibly sinking through the ground/markings and swallowing its own shadow. `HeightM` and `ShadowPosition` are untouched. M18: the type-doc prefab-contract clause 2a enumeration gains the goal mouth, missing since round 2's M10 gave it its own prefab despite going through the identical `PlaceLine` path and needing the identical authoring as a marking line. L9: `InstantiatePrefab`'s doc and `BuildScene`'s echoing comment no longer claim to be THE single gate for any further wiring check — round 2's H6 already put a per-marker check in `BuildAgentObjects`, contradicting the claim; both now scope it to checks applying UNIFORMLY to every prefab, naming H6 as the precedent for a per-slot check's correct home. L10: two false verification claims in round 2's own v0.19 row, corrected in place — the "`MatchClientConstantsTests.cs` 165 tests" line attributed the whole `MatchClientCore.Tests` assembly's count to one 11-test file; the `file-manifest.md` header's "Build 0 errors / 0 warnings" is corrected to "5 pre-existing warnings (decision-tree CS0649s)", already documented elsewhere in that same file. L11: §5-P4b's job-list bullet's closing sentence — "It should contain no branch a test would want to reach" — is corrected to "no DECISION a test would want to reach", the rule the rounds actually settled on: the file now has ~15 `RejectWiring` branches, a 3-arm material check and a `try`/`catch`, none reachable by any test because they are fail-loud guards in a file the gate cannot compile. Gate: `MatchClientCore.Tests` green including the new `RequireMarkingBandFitsBelowShadowLayer` coverage and the revised `ProjectBall` ball-height locks; `match-client-unity` stays excluded by design, reviewed by hand. |
| 0.19 | 2026-08-16 | **P4b LANDED — the Unity binding, `MatchClientBehaviour.cs` — and backprop for it into this document (M13 of round 2's Medium/Low pass), since the code landed across three commits without one.** §5-P4b's job-list bullet is corrected: it still described the round-1 contract (rectangles arriving corner-normalised, `B − A` as the extent, everything placed "at zero height") that round 1's own AR-1 H1 finding removed from the binding by moving the rectangle-into-four-lines decomposition into `PitchMarkings.BuildDrawables()`; it now names that method and states the current one-primitive-per-entry contract, plus round 2's M12 ground-layer heights and M11 prefab-contract clause split. **Round 1 AR (H1-H3 + 9M + 5L, commits `97bca12`/`2538147`):** H1 moved the rectangle decomposition into `match-client-core` (above); H2 turned the prefab contract from prose into an enforced check at `InstantiatePrefab` (neutral root, no world-space `LineRenderer`); H3 deleted `PrimitiveDefaultRadiusM` in favour of a unit-radius/unit-length authoring contract. The nine Mediums covered wiring validation before any `Instantiate` call, binding `IsGoalkeeper`/`IsSentOff` as marker tints, the possession-ring radius reading `AgentRenderModel` rather than a second `[GT]`, a once-per-agent `MeshRenderer` resolve via `MaterialPropertyBlock` instead of a per-frame `.material.color` leak, the effective-tick-rate product moving onto `LiveMatchStreamer`, the previous/current frame latch extracted into the new `LiveFrameLatch` (§12 rule 1), `RenderAgents` walking `ProjectAgents`' returned count, and the Active Input Handling project-setting requirement recorded. **Round 2 AR (H4-H6, commit `5c93940`):** H4 was a missing `.meta` (fresh GUID every checkout); H5 made an `Awake` throw terminal rather than leaving the component enabled with null fields (Unity delivers `Start`/`Update` after logging an `Awake` exception); H6 replaced the bare `Shader.PropertyToID("_Color")` literal with the inspector-exposed `_colorPropertyName` plus a per-marker material/property check, since this repo's `GraphicsSettings.asset`/`manifest.json` do not agree on Built-in vs URP. **Round 2 Medium/Low pass (M10-M13/L6-L8, this landing):** M10 gives the goal mouth its own prefab + `[GT] GoalMouthWidthM` instead of sharing the marking line's (`PitchMarkingKind.GoalMouth`'s own doc calls it furniture, not a Law 1 marking). M11 splits prefab-contract clause 2 into 2a (flat ground props — unit radius/length in local XZ, zero extent in local Y, the mesh itself authored flat) and 2b (the ball — the one unit-radius volumetric sphere, scaled uniformly); `GroundScale` is renamed `FlatGroundScale` so the name states which rule a call site follows, and `PlaceLine`'s comment no longer credits `Y = 1` with the flatness. M12 adds four ordered `[GT]` ground-layer heights (markings, ball shadow, possession ring, agent marker — millimetre-scale, strictly ascending) so the four previously-coplanar ground layers do not z-fight; read directly in `MatchClientBehaviour` rather than threaded through the `match-client-core` render models, since the ordering is a pure presentation choice with no simulation meaning and `PitchMarking` carries no height field to extend. L6 short-circuits `BuildMarkings`/`BuildAgentObjects`/`BuildBallObjects`/`BuildScene` on `_wiringRejected` so one bad prefab does not keep instantiating and re-logging for every remaining object. L7 validates `MarkingLineWidthM` (and the new `GoalMouthWidthM`) through `RequireInRange` like their render-cue siblings. L8 adds `RequireTiltOrOffsetNonzero`, a `CameraTiltDegrees`/`CameraLateralOffsetM` pairing check in `RequireFarRayMeetsGround`'s own shape — each dial is individually legal at zero, but both together sit the camera directly above its look-at target, an undefined `Transform.LookAt` rotation. `MatchClientCore.Tests` 165 tests, all green (gate run this landing) — L10 (round 3): the assembly's whole test count, not `MatchClientConstantsTests.cs`'s own (11 of the 165). `match-client-unity` stays excluded from the `dotnet-ci` gate by design (§12 rule 1) — reviewed by hand, as every P4b finding above was. |
| 0.18 | 2026-08-07 | **The v0.17 landing is GATE-VERIFIED, superseding that row's "gate not runnable" line — the SDK installs from the Ubuntu apt archive (8.0.129) even though the dot.net installer is proxy-blocked** (owner-surfaced; recorded beside the gate command in `src/CLAUDE.md`). Build 0 errors / 5 pre-existing warnings; **`ClientApp.Tests` 15/15 on first execution**; the FR-UI-001 reverse-reference scan **fired on `client-app` exactly as designed** and the assembly is now in the sanctioned-renderers list (`MatchViewObserverNeutralityTests.cs` v1.1, `UiFramework.Tests` 50/50 re-run); `MatchEngine.Tests` 434 / 2 / 10 in 48 m 8 s, with **both failures verified pre-existing at `origin/main` `9b8a7b4`** by executing exactly those two tests there (2/2 fail, 11 m 4 s — `sim_match_engine_close_chance` meanCosine −0.119 vs −0.10; `sim_match_engine_keeper_contact` deepDiveEarly = 1; filed as a root OPEN ISSUES entry, owned by the realism track). Every other suite green. PR #310 tracks the branch. |
| 0.17 | 2026-08-07 | **The §5-P5a layering question RESOLVED by owner decision, and the assembly LANDED: `src/client-app/` (`TacticalDirector.ClientApp`), the client composition layer above `ui-framework`.** The four screens' `ScreenId` catalogue and navigation graph now have the home v0.16 recorded as missing. The candidates were `match-client-unity` (gate-invisible — wrong by §12 rule 1) or a new assembly; the owner chose the new assembly on the `match-engine` precedent: a composition root that wires generic infrastructure into a concrete product lives above what it wires, and FR-UI-010 makes a concrete screen set composition, not framework. **Three types, referencing only `ui-framework`:** `ClientAppConstants` (four `[FIXED]` screen ids 1–4; 0 deliberately never allocated — the `ManagerCommandKind.None` zero-value-safety convention `NavigationShell`'s un-rooted `Current` guard cites), `ClientScreens` (the ids as typed values), `ClientScreenFlow` (the five-edge graph — OpenTacticsSetup/Push, CancelTacticsSetup/Pop, StartMatch/Replace, ShowPostMatchReport/Replace, ReturnToMainMenu/Pop — as guarded moves over a **privately-owned** `NavigationShell`, so the graph is enforced by encapsulation rather than convention and the P5b binding decides nothing). **The two Replace edges are the design content** and both are locked by where a later Pop lands (a Push in either's place strands a stale screen beneath the stack and the final `ReturnToMainMenu` assertion fails): TacticsSetup → MatchView because a running match must not sit above a setup screen a "back" could return to, MatchView → PostMatchReport because §6.2 freezes the match at full time and a Pop from the report must land on Main Menu, never a dead match view. **Registration-id transposition is refused at construction** (the ERR-029-005 silent-transposition class — a swapped argument pair would register each screen under the other's identity with all gates green). **Deliberately absent, recorded:** an abandon-match edge out of MatchView — §5-P5b specifies no quit control, and an edge without a specified consumer is the FR-CS-049 phantom. 15 tests (3 catalogue + 12 flow). **No `SNAPSHOT_SCHEMA_VERSION` change, no new RNG stream / domain tag / draw site / draw-order change — nothing here reaches the sim**; blast radius: no scenario tick window, rate band, corpus fit or perf baseline is perturbed (the assembly is above every sim surface and nothing existing references it). **Full dotnet gate NOT RUNNABLE in this environment** (no .NET SDK; CI on push is the compiler — the v0.16 caveat unchanged). Verified instead by manual review against the compile risks that matter here: type/filename match, namespace = rootNamespace, `in`-parameter signatures against `ScreenRegistration`/`NavigationShell`, using-group order, explicit access modifiers, and `generate_projects.py` regenerated clean (66 csproj, both ClientApp projects present). C3's management screens (roadmap §6 item 2) inherit the answer by precedent: they register into this same assembly when P7 opens them. **An adversarial-review pass over the landing found 0 High, 1 Medium, 1 Low, both fixed; a second full pass came back clean.** The Medium is worth naming because it is this project's recurring wrong-verification-count class (the ERR-008-022 "9 locks / 5 of 8" shape): the landing's first-draft record claimed **13 tests (2+11 / 3+10, inconsistently)** across seven documents while the committed fixtures hold **15 (3 catalogue + 12 flow)** — every count above was corrected against `grep -c "\[Test\]"` before commit, not after CI. The Low was a file-count slip in `file-manifest.md`'s header (9 + 10 `.meta` → 7 + 9). |
| 0.16 | 2026-08-07 | **P5 SPLIT into P5a / P5b, and P5a LANDED — the shell's decisions extracted host-free, exactly as P4a did for the render skin.** The split is §12 rule 1 applied to a phase that had not had it applied: "the UGUI shell" as one host-only phase puts *when a control is available* and *what the speed buttons offer* inside `MonoBehaviour`s the gate cannot compile, which is the leak AR-P4a2-H1 found in the deliverable built to close that leak. Landed in `match-client-core`: **`PlaybackSpeedLadder`** (the four `[GT]` multipliers as an ordered ladder — the catalogue held four independent dials and said nothing about order, opening rung, or end behaviour; stepping **clamps rather than wraps**, since a faster-click at 10× dropping the viewer to 1× reads as a fault rather than a limit; pause stays off the ladder because it is a streamer state and 0× is outside the streamer's legal range) and **`MatchControlAvailability`** + **`MatchControlLockReason`** (§5-P5's standing "the UI gates tactical input at full time so a click does not silently no-op", resolved into three states carrying *why* each is locked). **Two decisions inside the availability type are the kind a later tidy-up reverses, so both are test-locked:** saving stays enabled at full time (§6.3 — a finished match is when a viewer wants to save, and `ServiceOnce()` needs no tick; locking it with the tactical controls makes a completed match unsaveable), and a frameless streamer does **not** resolve to `Live` — `TryGetLatestFrame`'s out-parameter on a false return is `default(LiveMatchFrame)` whose `MatchEnded` is *false*, so a `From` reading the frame unconditionally would report a not-yet-started match as fully interactive. **The one finding is the §5-P0 cap note turned from prose into an assertion:** that note required `MaxLiveSpeedMultiplier ≥ 10` so 10× is not refused, and nothing enforced it — `SetSpeedMultiplier` fail-louds, so a cap below a step would have surfaced as *one speed button throwing mid-match while the other three worked*. `MatchClientConstants.RequireStreamerAcceptsSpeed` now pairs each speed against the streamer's `[Min, Max]` at load, in the shape of the existing `RequireFarRayMeetsGround` cross-dial check. **Deliberately not built, and recorded rather than silently dropped:** the four screens' `ScreenId` catalogue and navigation graph, which has no correct home — FR-UI-010 forbids the framework, and `ui-framework` sits *above* `match-client-core` so the core cannot hold it either; the remaining candidates are `match-client-unity` (gate-invisible, wrong by rule 1) or a new assembly. That is a layering decision for the owner and the same question roadmap §6 item 2 already flags for C3. **No `SNAPSHOT_SCHEMA_VERSION` change, no new RNG stream, domain tag or draw site, no draw-order change — nothing here reaches the sim.** No ERR filed: the cap gap was a missing enforcement of an existing design note, not a contradiction in it. **Blast radius checked: nothing moved.** No behaviour change reaches the engine, so no scenario tick window, per-90 rate band, A4a corpus fit or FR-PO-052 baseline is perturbed; `match-client-core` gains tests only. **Full dotnet gate NOT RUNNABLE in this environment** — no .NET SDK, and every SDK binary host (`dot.net`, `builds.dotnet.microsoft.com`, `dotnetcli.azureedge.net`) returns 403 at the agent proxy, so CI on push is the only compiler for this landing. Verified instead by manual review against the compile risks that matter here: type-name/filename match, brace balance, CS0104 collision sweep over the newly-imported `TacticalDirector.MatchViewer` namespace (12 public types, none colliding), `MatchViewerConstants` and the three frame value types confirmed public and `default`-constructible, `using`-group order, private-static-field `s_` naming (FR-CS-002), and `generate_projects.py` regenerated clean (64 csproj). `match-client-core` 135 → ~157 expected. |
|---|---|---|
| 0.15 | 2026-08-04 | **P4a adversarial-review pass 2 — 1 High, 4 Medium fixed; run over the tilted-view revision's own output.** **AR-P4a2-H1 (the one that matters):** the camera rig placed the camera but never said how much it *sees*, so P4b would have chosen a field of view inside the `MonoBehaviour` — a framing decision in the one place the CI gate cannot compile. The leak was in the deliverable built to close exactly that leak. `PitchCameraPose` gains `FieldOfViewDegrees`, `MatchClientConstants` gains `CameraVerticalFovDegrees` bounded *against the tilt* (`tilt + fov/2 < 90`, else the lowest ray never meets the ground), and `PitchCameraRig.GroundExtentAlongTilt` gives the framing a number — asymmetric near/far, because the trapezoid reaches further beyond the aim point than in front of it. KD-P4a-2 is amended in place; §5-P4b's job list now says "pick nothing here". **M-1:** §5-P4b instructed *both* cameras in one bullet — the new `PitchCameraRig` placement and, in the same sentence, the deleted orthographic one — while the bullet below it said the orthographic assumption was wrong. `path-to-playable-roadmap.md` B8 carried only the stale half. **M-2:** `PitchMarking`'s class doc still sent the render skin to `ToView` for markings that must lie on the ground plane (following it stands every marking upright in the world XY plane); `ToView`/`ToPitch` themselves had no production caller left after the revision and are deleted, their tests re-anchored onto `ToWorld`/`TryGroundHit`. **M-3:** `CameraLateralOffsetM` was the only camera dial with no validation and lands straight in the camera's world position — now `RequireFinite` (either sign is meaningful, so a range would be wrong). **M-4:** `MatchClientConstants.cs` and `MatchRenderProjection.cs` never got their v1.4/v1.2 version-history rows in the revision, so each file's newest row described content it no longer had while three documents cited versions the files did not claim. **Sweep after the fixes found one more Medium, so this pass is not converged:** `PitchMarkingKind.Rectangle` still documented corner ordering as *not* guaranteed and told consumers to re-normalise — the exact contract AR pass 1's H-1 reversed. `PitchMarking.cs` was fixed then and the enum beside it was not, so two files stated opposite contracts for one field, and the enum is what a renderer switching on `Kind` reads first. Fixed; the guarantee is test-locked by `EveryRectangleArrivesWithItsCornersNormalised`. `match-client-core` 129 → 135. **Full dotnet gate: PASSED, 0 failures** (30 suites). **Pass 3 then ran over the whole P4a surface and surfaced no High and no Medium — the loop is converged.** It found two Lows, both fixed: `PitchCameraPose`'s header and summary still described it as two values, and a test comment credited the wrong assertion with guarding the static-init-order defect (asserting the tilt is non-zero does NOT catch a reorder — by the time a test reads the field, static init has finished and it reads its real value either way; re-evaluating the invariant on the finished values is what catches it). **Full dotnet gate on the converged tree: PASSED, 0 failures** (30 suites; `match-client-core` 135, `match-engine` 368 unchanged). |
| 0.14 | 2026-08-04 | **KD-P4a-2 — the view is TILTED, and the faked height cues are deleted (owner call).** P4a shipped a flat top-down view with ball height suggested by a sprite lift and a capped size ramp; the owner reversed it to an FM-style view from above, tilted back from vertical and slightly off centre, on the grounds that the ball only needs to be visible on and above the pitch. Taken **before P4b** because it changes a P4a contract and is cheap now, expensive later. **The revision removes more than it adds:** height becomes a real world axis, so `BallHeightViewOffsetPerMetre` / `BallHeightScalePerMetre` / `BallMaxHeightScale`, `BallRenderModel.SpritePosition` / `SpriteRadius` and `MatchRenderProjection.HeightScale` are all gone — and with them v0.13's M-5 finding and its recorded 10 m saturation limitation, which stop existing rather than needing a retune. **New:** `PitchCameraRig` / `PitchCameraPose` (height, tilt-from-vertical, lateral offset; a placement is a decision, so it is gate-compiled, and the pose is two world points because `Quaternion` is not in the shim) and `PitchViewProjection.ToWorld` / `ToWorldGround` / `TryGroundHit`. **The one real cost:** screen position is no longer affine in pitch position, so the click inverse becomes a ray/ground-plane intersection — `Camera` is not in the shim, so Unity supplies the ray and the math stays gate-tested. **Survivors, each for a reason:** the shadow (under any tilt a lofted ball separates from the pitch point it is over — the one cue perspective cannot supply), the corner→centre re-origin (it is the ground plane), and `FollowBallCamera` (it decides *where* the camera looks). **Recorded rather than left implicit:** the engine's Y becomes the world's Z and its Z the world's Y — an axis swap, the same trap class as the corner origin, locked by a test (inverting it fails seven) — and `FollowBallCamera`'s pitch clamp is now approximate, describing a rectangle of visible ground where a tilted view sees a trapezoid; kept deliberately, since its job is keeping the target near the pitch, not exact framing. §5-P4b's job list gains the camera placement and the click ray, and its "orthographic" note is corrected to a tilted perspective camera. |
| 0.13 | 2026-08-04 | **P4a adversarial-review pass — 1 High, 5 Medium, 3 Low fixed; the pass then re-run clean.** §5 gains a P4a AR block and §5-P4b now states the one contract change. **AR-P4a-H1 (the phase-boundary one):** `PitchMarkings` builds each end box from its goal line *inwards*, so the away penalty area and away goal area were emitted with **descending X** while the home pair ascended, and `PitchMarking.Rectangle` documented no ordering. A binding taking `B − A` as an extent would have drawn exactly those two inverted — at one end only, in a `MonoBehaviour` the gate can never compile, inside the type whose purpose is to leave the skin nothing to decide. `Rectangle` now normalises (`A` = min, `B` = max) and P4b may rely on it; lines and goal mouths stay unnormalised by design. The fixture had laundered it (`AssertAreaBox` normalised with `Mathf.Min`/`Max` before asserting); it now reads `A`/`B` directly, and un-normalising the factory fails four tests. **M-2:** the render path had no non-finite gate while `MatchFrameView` refuses one fail-loud, and the doc excusing that said upstream already refused them — false, `FrameInterpolator` *propagates* a non-finite position by design. Ground positions are now refused; ball height keeps degrading gracefully, since a bad height still leaves a true ground position. **M-3:** `HasBall` is the stored fact and the ring radius derives from it, so a `[GT]` size cannot answer "who has the ball". **M-4:** boot-time validation replaces a silent cap repair, and the previously documented-only ring > marker invariant is enforced. **M-5:** two `[GT]` rationales carried fabricated figures (an uncapped 20 m ball is 2.8 m across, not "wider than the penalty area"); replaced with checked numbers plus the cap's real 10 m saturation point. **M-6:** the shirt-numbering rule was **duplicated, not moved** — the browser viewer's `computeJersey` was still live while three documents (this one included) said it had moved into `MatchRoster`; new `match-viewer/RosterShirtNumbers.cs` is now the single implementation both Views consume. **Lows:** a tautological test replaced, `FromStreamer`'s happy path covered, the ring/marker invariant enforced. **Full dotnet gate: PASSED, 0 failures** (whole tree green; all 30 suites reported, quarantine empty) — `match-client-core` 103 → 112, `match-viewer` 41 → 48, `ui-framework` 50 (unchanged), `match-engine` 368 passed / 8 skipped (unchanged; no `match-engine` source is touched by this pass), every other suite unchanged. No new compiler warnings — the five the tree reports are pre-existing CS0649s in `decision-tree`. No schema / RNG / domain-tag / draw-site / draw-order / engine-behaviour change. |
| 0.12 | 2026-08-03 | **P4 SPLIT into P4a / P4b, and P4a LANDED — the render model, host-free.** The split is v0.11 rule 1 ("keep logic out of `MonoBehaviour`s") turned from a discipline into a phase boundary: P4a is every render *decision*, gate-compiled and test-locked in `match-client-core`; P4b is the binding, which cannot be anything else. Sequencing them in that order means P4b arrives with nothing left to decide — the same argument that put P6's head-less scenario ahead of P4, one level down. §5-P4 is rewritten into the two sub-phases with a new KD; §12's next step becomes P4b. **New:** `PitchViewProjection` (the §7 "Coordinate mapping" adapter — corner-origin metres ⇄ a centre-origin view plane at 1 unit per metre, plus the inverse a pointer click needs; centring is what makes a home position and its away mirror differ only in sign, which is why the mirror assertions are one line each); `PitchMarking`/`PitchMarkingKind`/`PitchMarkings` (the 12-marking IFAB catalogue as shapes, read from the **existing** `MatchViewerConstants` `[FIXED]` values per §7's one-source-of-truth rule, both ends emitted from one loop over a sign — the D-arc and corner arcs deliberately absent, since neither has a `[FIXED]` constant and adding them would invent geometry and diverge the two Views); `MatchRoster` (match-constant per-slot data, and the shirt-numbering rule moved out of the browser viewer's inline JavaScript); `AgentRenderModel`/`BallRenderModel`/`MatchRenderProjection` (positions from the P3 interpolator's buffer because that is what is being drawn, every discrete cue from the newest frame because cues do not interpolate; possession ring; the ball's shadow / height-lift / capped-scale cues). Colour-free by design — a palette has no correct answer a test could assert, and `UnityEngine.Color` is not in the shim's surface. **KD-P4a-1, the finding:** `LiveMatchStreamer` cached team ids *and* goalkeeper flags at construction under "roster metadata never changes across a match" — true of team ids, **false of goalkeeper flags**, which `MatchEngine.SubstitutePlayer` rewrites, so a keeper substitution silently desynchronised the cache from the engine (and had been drawing the keeper ring on the wrong player in the browser viewer since P1). `LiveAgentCue` gains `IsGoalkeeper` — the first cue added through the KD-P1-6 extension mechanism — sampled per tick; `MatchRoster` holds no goalkeeper flag at all so the stale copy cannot come back; the streamer's accessor is kept, re-documented as boot-time only; `LiveMatchServer` reads the frame cue when a frame exists, fixing the harness with no JSON or script change. Re-reading the engine from the accessor was rejected: that is the off-sim-thread tear-read the single-writer invariant exists to prevent. **No `SNAPSHOT_SCHEMA_VERSION` change, no new RNG stream / domain tag / draw site, no draw-order change, no engine-behaviour change** — the cue is sampled from an existing read-only accessor. `MatchClientConstants` v1.2 adds the render-cue `[GT]` sizes v1.0 deferred "to P3/P4 with their consumers". |
| 0.11 | 2026-08-03 | **Owner reversed roadmap B6 — this plan is now the only UI track; the product ships this client, not the web-hosted viewer.** Doc-only; no `.cs` changed, no phase re-scoped, no design decision revisited. §12 gains a status-change block recording the three consequences for how P4 is built. **(1) The permanent one: the gate cannot see `match-client-unity` and never will**, so keep logic out of `MonoBehaviour`s — every decision (what to draw, where the camera goes, what a click means, which intent an input maps to) lives in gate-compiled `match-client-core`/`ui-framework`, and the Unity types assign transforms and forward input with no branch a test would want to reach. P3 already demonstrates the pattern (`FrameInterpolator`, `FollowBallCamera` are host-free and test-locked). **Explicitly refused: extending the Unity shim to fake `MonoBehaviour`/`GameObject`/`Camera` to buy coverage** — the shim reimplements value types and statics honestly, and a lifecycle-free stand-in would let a render loop that never runs report green, which is ERR-030-014's failure mode one layer up. That keeps the uncovered surface *binding* (which a cert run verifies) rather than *behaviour* (which it verifies only where someone thought to click). **(2)** Cert-host runs budgeted per P4/P5 landing rather than once at the end — the host block cleared July 19, 2026, so this is scheduling, not access, and a skin first exercised at the end is the never-compiled-surface trap this repo has hit seven times. **(3) `PM-1` must be re-established on this client:** its determinism criterion is met head-lessly and stays met, but its other three exit criteria are statements about a *screen* and were demonstrated on a surface that is no longer the product. **Nothing blocks P4 starting:** the whole substrate a UGUI skin binds — #38's view models and dispatchers, `MatchFrameView`, `MatchSession`, the command channel, the P6 determinism locks — is already gate-compiled and unchanged by the reversal, which is the "renderer is a leaf" property #38's contract was written for. No art prerequisite either: §5-P4 is 2D-first, the pitch renders from the IFAB `[FIXED]` geometry already in `MatchViewerConstants`, agents are primitives, and sprites are polish. |
| 0.10 | 2026-08-03 | **The head-less half of P6 LANDED — §5-P6's closed-loop scenario, before P4, per the v0.9 §12 recommendation.** §12 rewritten (P6 struck through as DONE; next step is P4 on the pinned host). **What §5-P6 turned out to require first.** The phase is written as "boot via `MatchSession`, inject a scripted tick-stamped command sequence, assert (a) digest equality across two runs on the same setup + sequence and (b) save@N → restore → replay == uninterrupted". Three of those verbs had no composition-level surface: `MatchSession` could not be advanced head-lessly (`LiveMatchStreamer.TickOnce()` is `internal` to `match-viewer`; the only public advance is `Start()`'s pacing thread), could not be saved (P0 explicitly deferred "the durable save-capture body that rides the `ServiceOnce` seam"), and could not be restored (the constructor always boot-configures a fresh engine). So P6 is three production additions plus the scenario. **(1) `MatchSession.TickOnce()`** drives the REAL streamer seam — `match-viewer/AssemblyInfo.cs` v1.1 adds `InternalsVisibleTo("TacticalDirector.MatchClientCore")`, keeping the seam internal to `match-viewer` so nothing widens for the browser viewer. A parallel client-side tick path was rejected: routing through the real seam is what makes the scenario a proof about the *shipping* composition — hook, frame capture and full-time auto-pause all behave as under paced playback. `TickOnce()` throws once `Start()` has been called; the streamer's "never concurrently with the pacing loop" rule had been a comment, and two threads through one engine is a data race, so it is now a guard. **(2) `MatchSession.CaptureSave()`** rides the `ServiceOnce` seam, so it works running, paused and at full time (the AR-7 H-1 shape). §6.3's drained-empty-before-capture invariant is now held **by ordering** — one sim-thread pass under the tick gate drains and applies, then encodes — rather than asserted afterwards. An `Encode` fault is latched and rethrown to the `CaptureSave` caller rather than escaping the pre-tick hook and killing the pacing thread (the AR pass-2 isolation posture, applied to a second escape path). The handshake is `Interlocked`/`Volatile`, NOT a lock held across `ServiceOnce`, which would have created the opposite lock order against the tick gate — a latent deadlock the obvious implementation walks straight into. **(3) `MatchSession.RestoreFrom(blob, squads)`** splits the constructor into a static `BootEngine` + an engine-agnostic wiring ctor, so a restored session re-applies no boot mutator; it deliberately takes no `MatchSetup`, since `ConfigureSquads` throws on a ticked engine and re-staging tactics would overwrite restored state. Plus **`TickStampedCommandReplay`** — the mechanism §6.1's invariant is *defined* against, now written down: enqueue each entry immediately before the tick whose pre-tick `CurrentTick` equals its `AppliedTick`, which is exactly where the original drain read the clock, so the log is a fixed point of its own replay (asserted). Out-of-order logs and entries whose application point has passed are refused fail-loud; skipping either silently yields a run that is not the log's run while reporting success. **The scenarios, and the one predicate that carries them.** `match-client-command-log-replay` and `match-client-save-restore-replay`, owning specs {16,19,21}, under `SCENARIO_PATH_CROSS_SPEC_PREFIX`, in the composition root's own test assembly per the `MatchEngineCapstoneScenarios` precedent. Both would pass on a command channel that did nothing — a run reproducing itself proves nothing about whether the commands are in the loop — so a **third, command-free control run must DIVERGE**, in a bounded window around the first command rather than merely eventually. That is the direct lesson of ERR-030-014, and it is the predicate the phase actually rests on. The script is ten commands over all three live mutators and **both teams**, straddling the save tick; a home-only script would have repeated #8 ERR-008-002 one layer up. The save tick is deliberately command-free, and the scenario *checks* that rather than assuming it: a command at the save tick is inside or outside the snapshot depending on drain order within the capture pass while carrying the same stamp either way, which would make the resume-from-N+1 slice silently wrong. **Recorded as deliberately not written:** a "queue drained at capture" predicate inside the scenario. The replay leaves the queue empty at every tick boundary, so it would be true regardless of capture order — vacuous. §6.3 is locked instead by a unit test that enqueues a command immediately before `CaptureSave` and requires it back applied and logged. **Still open in P6:** the on-host half — scene boot, 60 FPS, live tactical input through the UI, the FR-PO-052-class render-loop perf capture — which needs P4/P5 first. No `SNAPSHOT_SCHEMA_VERSION` change, no new RNG stream / domain tag / draw site, no draw-order change, no engine-behaviour change at all. Gate not runnable in this environment (the network policy blocks the .NET SDK download, same as the P0 landing); verified by exhaustive manual review + a `generate_projects.py` run confirming the new `TestingStrategy` reference resolves. |
| 0.9 | 2026-08-03 | **Retroactive sync — P1 and P3 LANDED 2026-07-27; this supplement was never updated and had continued to describe both as deferred.** No design change and no new work: the landings are five weeks old and were recorded correctly in `path-to-playable-roadmap.md` (Track-C rows **B1** and **B4**) at the time. This row closes the drift between the two documents. **P1 (commit `d0e8573`, roadmap B1):** `MatchPeriod` (derived from the two transition flags, KD-P1-2), `RestartCue` as its own enum rather than widening the digest-bearing `RestartType` (KD-P1-5), `MatchEngine.CurrentPeriod` + `RestartAppliedThisTick`, `ApplyRestart` declaring its cue at all six restart sites (KD-P1-4), and `LiveAgentCue` + `RestartBanner` as `match-viewer` types (KD-P1-1/KD-P1-6), carried through `LiveMatchFrame` → `MatchFrameView`. The restart cue stayed a **within-tick** engine field per KD-P1-3, so the `SerializeWorldState` exclusion proof needed no new class and there was **no `SNAPSHOT_SCHEMA_VERSION` change** — the KD held as designed. **P3 (commit `dfa506b`, roadmap B4):** `FrameInterpolator` — speed-aware alpha (an interpolator handed the unscaled tick rate falls further behind the sim every frame at 3×) and blending that **snaps rather than smooths across a discontinuity**, since a restart teleports the ball and a substitution swaps who occupies a roster slot; `FollowBallCamera` — dead zone, `1 − e^(−rate·dt)` smoothing proven frame-rate-independent by step subdivision rather than asserted, and a pitch clamp that centres when the view is wider than the pitch instead of oscillating between two impossible bounds. 23 tests. **P3 landed two of three deliverables, by design:** the §5-P3 live-stats accumulator was deliberately not built — #37's `MatchAnalyticsAggregator` (roadmap B3) already is one, and a second in `match-client-core` would be the parallel-surface trap (the PM AR-7 M-1 / `POSITION_COUNT` class the plan cites elsewhere). Recorded rather than silently dropped. **Consequence: every host-free phase (P0–P3) is complete**; P4–P6 remain, and §12 is rewritten accordingly — its two stated preconditions are now both met, and it recommends P6's head-less closed-loop scenario ahead of P4 because `match-client-unity` sits in `SHIM_EXCLUDED_ASMDEFS` and P4/P5 are therefore invisible to `tools/dotnet-ci`. Doc-only commit; no `.cs` changed, so no gate run. |
| 0.8 | 2026-07-24 | **AR pass over the P0 landing — 3 Medium fixed, doc Lows fixed (pass 1: 0H+2M+3L; pass 2: 0H+1M+0L; pass 3 clean → CONVERGED).** M (pass 1, `MatchClientDriver`): public `Driver.Log` aliased the live `List<T>` the sim thread appends to — a UI-thread read during a running match raced the appender; now every append + read is `_logLock`-guarded and `Log` returns a point-in-time snapshot copy (safe from any thread). M (pass 1, `ManagerCommandKind`/`ManagerCommand`/`ManagerCommandQueue`): `SetTeamTactic` was ordinal 0, so a `default(ManagerCommand)` silently mapped onto `SetTeamTactic(0, default(TeamTactic))` — staging a malformed (non-Balanced zero-value) tactic; added a `None = 0` sentinel (game kinds → 1/2/3), refused fail-loud at `Enqueue` and `Apply`. M (pass 2, `MatchClientDriver`): a command the engine refuses (bad index, sub over the cap / of an already-used or sent-off slot — all reachable via ordinary repeated UI subs; verified `SetPlayerTactic` / `SubstitutePlayer` fail loud) threw inside the pre-tick hook and killed the background pacing thread, silently freezing the match; the drain now isolates a failing command (dropped, not applied, not in `Log`, recorded in a new `FailedCommands` snapshot) so the batch and sim loop carry on (try/catch permitted on this presentation drain path per the streamer's carve-out). L: `ServiceOnce` doc caveat (intended for the paused/full-time path); `TickStampedCommand.AppliedTick` doc tightened (it is the pre-`RunTick` `CurrentTick` = tick N, the design's "top of tick N+1"). Locked by new tests (default-command reject at enqueue + apply; refused-command isolation with batch-continues + no-escape). No production behaviour change on the default/neutral path. |
| 0.7 | 2026-07-24 | **P0 host-free foundations + the P2 deterministic command channel LANDED** (the §12 "land P0–P2 host-free first" recommendation). New assemblies: host-free `src/match-client-core/` (`TacticalDirector.MatchClientCore` — references match-engine + match-viewer + deterministic-sim + tactical-instructions + player-database + project-constants) and Unity-only `src/match-client-unity/` (asmdef + README only; the P4–P6 render skin). Core files: `MatchClientConstants` (master-plan speed set {1,3,5,10} as [GT] scalars), `ILiveMatchMutations` (the closed live-mutator surface — the three stride-safe mutators + tick/match-ended reads; producer + consumer both specified, so not a phantom) + `MatchEngineMutations` pass-through adapter, `ManagerCommandKind`/`ManagerCommand`/`TickStampedCommand` (value-type command + log entry, one factory+Apply path per live mutator; no playback kind per §6.4), `ManagerCommandQueue` (lock-guarded FIFO; UI-thread Enqueue / sim-thread internal DrainInto), `MatchClientDriver` (the `Service` drain = the pre-tick hook body: FIFO apply on the sim thread, per-batch tick-stamp, sim-side post-`MatchEnded` drop, ReadOnlyCollection log view; holds no engine reference — receives the mutation surface per call, §4), `MatchSetup` (immutable boot config; both-or-neither squads) + `MatchSession` (composition root — builds/wires engine+streamer+driver, installs the drain as the streamer pre-tick hook, exposes read=frames / write=commands / `ServiceOnce`). **`match-viewer` changes (§Governs):** `LiveMatchStreamer` gains the optional set-once pre-tick hook + `ServiceOnce()` (both serialized by a new `_tickGate` so the hook never interleaves with a tick; browser viewer installs no hook — playback-only invariant preserved by construction) and `MaxLiveSpeedMultiplier` default 8 → 10 so 10× is deliverable. **CI-gate deliverable:** `generate_projects.py` gains `SHIM_EXCLUDED_ASMDEFS = {TacticalDirector.MatchClientUnity}` so the Unity-only assembly is not shim-compiled (verified: it is not generated; `match-client-core` + its tests are). Head-less tests: `ManagerCommandQueueTests` (FIFO, thread-safe enqueue, the exactly-three-game-kinds §6.4 lock), `MatchClientDriverTests` (FIFO apply-order, per-batch tick-stamp, post-`MatchEnded` drop, two-runs-same-sequence log determinism), `MatchSessionTests` (neutral build + off-tick `ServiceOnce` drain through a real engine logging at tick 0, GK-heading setup, both-or-neither squad guard). Deferred as planned: P1 richer frame, P3 view-state/camera/interp math, P4–P6 Unity skin, and the durable save-capture body that rides the `ServiceOnce` seam. |
| 0.6 | 2026-07-24 | **AR-7 (self-review, 1H+2M+1L, all resolved) — verified against current `MatchEngine.cs`, not the prior passes' assumptions.** The first six passes never re-checked §6's engine facts against source; two had moved. H-1: save requests + post-end commands were serviced **only** by the pre-tick hook, which runs only while the sim is ticking — but the streamer pauses (playback) and auto-pauses at full time, so save-while-paused would hang and a completed match would be unsaveable (both against §2's save/restore done-criterion), and the structural root is that the hook's availability window (ticking-only) did not cover the states where its queued work accumulates. Added a `ServiceOnce()` streamer seam (one sim-thread drain-and-service pass **without advancing a tick**), invoked by the driver for save regardless of pause/ended state; the running path (pre-tick hook) and the paused path share one servicing routine (§4/§5-P0/§6.3/§Governs); §9 gains the paused/ended save-capture test. M-1: §6.3's `EnableGkHeading` bullet was stale, self-contradictory, and mis-cited — it claimed `CaptureDurableHeader`/`CaptureDurablePayload` "throw `NotSupportedException` while Gk-heading is on (`MatchEngine.cs:911,920`)" while its *own first bullet* listed **v18** as covering GK/heading save; verified against source: 911/920 are the `RestoreFromSnapshot` squad-provider fail-loud (capture is at 1938/1957 and does **not** throw), and `EnableGkHeading` documents v18 snapshot-safety since Phase 2. Rewrote the bullet — a flag-on match is saveable, no affordance gating, citation dropped. M-2: §6.2's "reject post-`MatchEnded` at enqueue" read a lagging frame, so a command could slip through in the end-of-match window and strand on the auto-paused sim; moved the authority to the sim side (drain + each mutator's live `_matchEnded` guard), with the UI check demoted to best-effort. L-1: §6.1 reproducibility invariant "seed + log" omitted the initial configuration — tightened to "same `MatchSetup` (seed + squads/tactics/manager config/GK-heading flag) + same log" here, §2 item-3, §5-P6, §9. **AR-8 (pass over the AR-7 diff) — CONVERGENCE:** full re-read; the `ServiceOnce()` seam is consistently referenced across §Governs/§4/§5-P0/§6.2/§6.3, the shared-servicing-routine claim removes the second-code-path hazard the fix could have introduced, the GK-heading correction no longer contradicts the v18 first bullet, and the sim-side post-end authority is consistent with the `ServiceOnce()`/drain discard. No new High/Medium. Converged. |
| 0.5 | 2026-07-23 | **AR-5 (self-review, 0H+2M+3L, all resolved).** The prior "converged" passes never checked the reused streamer's speed clamp against the stated speed set. M-1: done-item 2 requires a 10× control, but `LiveMatchStreamer.SetSpeedMultiplier` clamps to `MaxLiveSpeedMultiplier` (config default 8.0, `MatchViewerConstants.cs:90`) — 10× silently ran at 8×; added the config-cap raise to ≥ 10 as an explicit `match-viewer` change in §Governs / §2 item 2 / §5-P0. M-2: `MatchSession` was billed as the single composition root ("Unity host and any test drive it identically") but the `MatchClientDriver` + pre-tick-hook wiring — the determinism-bearing input path — was left ownerless; put the driver in the façade's charter (§5-P0), so the head-less P2 test drives the exact composition the host ships (§4 command-path updated to "installed by `MatchSession`"). L-1: §5 header now notes P1's accessors land in `match-engine`, not `match-client-core`. L-2: §6.2 now rejects commands enqueued after `MatchEnded` at enqueue (the auto-paused sim thread never drains them). L-3: §6.2 now pins the hook firing **inside `TickOnce()`** (not the pacing-loop wrapper), so the head-less P2 test genuinely exercises the drain. **AR-6 (pass over the AR-5 diff) — CONVERGENCE:** full re-read; the five fixes are internally consistent (the §2 ↔ §Governs ↔ §5-P0 speed-cap cross-refs align; §4 "installed by `MatchSession`" matches the new §5-P0 façade charter; the `MatchSetup` "manager config" addition also closes the prior field-list gap; the §6.2 additions do not conflict with §6.3). No new High/Medium. Converged. |
| 0.4 | 2026-07-23 | **AR-3 (self-review, 1H+2M+1L, all resolved).** The first two passes hunted inside §6 (the command channel) and missed the assembly / CI-gate layer entirely. H-1: P0 named a single `src/match-client-unity/` assembly and P4 put the first-ever `MatchClientBehaviour : MonoBehaviour` render skin in it — but `tools/dotnet-ci/generate_projects.py:64` globs every `*.asmdef` under `src/` and compiles it against a shim with no rendering types, with no per-assembly exclusion; so P4 would either redden the whole-tree compile or (if the assembly were excluded) drop the host-free determinism core out of CI. Split into host-free `match-client-core` (P0–P3, shim-gated) + Unity-only `match-client-unity` (P4–P6), and made a `generate_projects.py` exclusion an explicit P0 deliverable (§Governs / §5 header / §5-P0 / §5-P4 / §8 / §4 diagram + command-path prose). M-1: §6.3 asserted "drained before capture" but never marshalled the durable capture onto the sim thread — a UI-thread `CaptureDurablePayload` would tear-read the single-threaded engine; §6.3 now routes save through a sim-thread request flag drained/captured by the pre-tick hook. M-2: §2 item-3's "reproducible from log + seed" was over-broad — the log is in-memory only (§11), so it holds only within an uninterrupted session; qualified item-3 for the save/restore case. L-1: §Governs omitted the `LiveMatchStreamer` pre-tick-hook modification and mislabeled the command channel as "on `MatchEngine`"; corrected. **AR-4 (pass over the AR-3 diff) — CONVERGENCE:** the full re-read caught one regression the AR-3 edit introduced — §5-P2 still called `MatchClientDriver` "(Unity-client-owned)" after §4/§5-P0/§Governs had moved it to host-free `match-client-core`, a contradiction in the "core new work" section; fixed §5-P2 + aligned the §3-7 shorthand ("Unity UI → driver → sim-thread engine"). No other High/Medium; the v0.2 history row's "Unity-client-owned" wording is left verbatim as a frozen record of AR-1's then-state. |
| 0.3 | 2026-07-23 | **AR-2 (self-review, 0H+0M+3L, all resolved) — CONVERGENCE.** Full re-read of the whole document; the three High + two Medium from AR-1 verified resolved with no regressions. L-1: §1 still listed "speed control" among manager input "fed back into the running simulation," which the tightened §6.4 (pause/speed never touch the sim) now contradicted — reworded to separate presentation-only speed/pause. L-2: the §4 ASCII diagram was misaligned/hard to follow after the driver was added — redrawn cleanly (streamer's pre-tick hook → driver's drain callback → engine mutators on the sim thread; frame → View; input → queue), and a note added that the hook receives the mutation surface as a parameter so the driver keeps no off-thread-callable engine reference (closes a latent thread-safety footgun). L-3: §5-P6 said "same-command runs" while §9 said "same tick-stamped log" — aligned P6 to "same tick-stamped command sequence." No new High or Medium found; the channel-placement, playback/mutation separation, log-based reproducibility definition, drained-empty-before-capture invariant, and lifecycle-split all hold under a fresh hostile read. Converged. |
| 0.2 | 2026-07-23 | **AR-1 (self-review, 3H+2M+1L, all resolved).** H-1: §5-P2 lumped playback pause/speed into the `ManagerCommandQueue` while §6.2 defined every queue command as an engine mutator — pause/speed are presentation-only and must never touch the digest (the browser viewer's core invariant); removed them from the queue, they stay on the streamer's playback surface (§4/§5-P2/§6.4). H-2: §5-P2 put the command drain *inside the shared* `LiveMatchStreamer.TickOnce()`, which would have given the browser viewer's streamer a live mutation path too, regressing its playback-only / disjoint-by-construction invariant; the drain now lives in a Unity-client-owned `MatchClientDriver` installed as an **optional pre-tick hook** — the shared streamer keeps zero mutation logic and the browser viewer supplies no hook (§4 diagram + prose, §5-P2). H-3: §2/§9 claimed live-input determinism while §6.3 leaned toward *deferring* the command journal, and the P6 acceptance test depended on the deferred mechanism — an internal contradiction; resolved by defining reproducibility against a **tick-stamped command log** that is a P2 deliverable (§6.1), settling Q1, and rewording §2 item-3 / §9 / R2–R3 to match (a live match is reproducible from the log, not from human intent). M-1: §6.3 never stated the drained-empty-queue-before-capture invariant (an enqueued-but-undrained command would be lost on restore) and ignored that `CaptureDurable*` throws when `EnableGkHeading` is on — both now addressed in §6.3. M-2: §3-2/§5-P2 mixed live-safe mutators with pre-kickoff/boot-only ones (`ConfigureSquads` throws once ticked, `MatchEngine.cs:1301`); split into a setup-phase set (P0 `MatchSetup`) and a live set (`SetTeamTactic`/`SetPlayerTactic`/`SubstitutePlayer` only), `SetManagerMode` dropped from the live queue. L-1: `LiveMatchStreamer` mischaracterized as "double-buffered" — corrected to "lock-guarded latest-frame handoff (same guarantee as the vol-4 double-buffer)" (§3-3). |
| 0.1 | 2026-07-23 | Initial high-level implementation plan. Scopes the interactive Unity client (live rendering + input) as the next presentation surface above the `match-viewer` HTML-replay / live-browser floor. MVVM over the existing observer-neutral `LiveMatchStreamer` ViewModel; new engine-facing work confined to a deterministic, stride-committed manager-command channel (§6). Phased P0–P6 with P0–P3 host-free (shim-testable) and P4–P6 the cert-verified Unity skin. Not yet adversarially reviewed. |
