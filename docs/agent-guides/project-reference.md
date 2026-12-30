# Project agent reference — expanded

> **Created:** March 26, 2026, 11:00 PM PST
> **Change log:** `docs/tracking/CHANGELOG.md` — the `**Last Updated:**` entry chain.
> **Open issues:** `docs/tracking/open-issues.md` — live blockers (`open-issues-resolved.md` for closed ones).
> **Purpose:** Historical snapshot of the detailed repository maps, catalogues, narratives, and issue index moved out of `CLAUDE.md` on August 27, 2026. This file preserves context; it is not an always-read rule file.
> **Precedence:** The compact root `CLAUDE.md`, owning specifications, and live tracking documents override this snapshot. Load only a relevant section, and verify dates, counts, statuses, and paths against their owning files before acting.

---

## PROJECT IDENTITY

**System XI** is a football (soccer) simulation game targeting "Football Manager killer" ambitions. It follows a 10-year, 6-stage development plan. The project is solo-developed with AI assistance.

**Current phase:** Stage 0+1 — Implementation, with the specification frontier now running ahead of the code.

**Specifications:** `SPEC_INDEX.md` records **53 APPROVED / 0 IN REVIEW / 0 NOT STARTED — every spec in the registry is approved.** The APPROVED set is the Stage-0 twenty (all APPROVED May 18, 2026) plus 23 Stage-1-forward and management-layer specs (#21–#34, #37, #38, #40–#45, #49). The last ten — #53, #35, #46, #36, #54, #47, #48, #50, #51, #39 — were promoted **and approved** on July 27, 2026, emptying the pre-promotion backlog and closing the specification phase entirely. The only candidate without a spec is **#52** (Multiplayer Transport), deliberately deferred behind the Stage-5 Fixed64 migration. **Approval approves the forward design, not an implementation** — see the live gap below, which is now the project's dominant fact.

**Implementation:** `src/` holds **42 production assemblies** (recounted December 24, 2026, with #33 T0 `src/human-systems/` and #43 `src/competition/`). Every Stage-0 spec is implemented except **#9 Fixed64** (deferred to Stage 5+ by design) and **#20 Code Standards** (a style guide, not a coded subsystem). A `MatchEngine` composition root wires the subsystems into the deterministic-sim 7-phase tick pipeline, and **a production match now plays** — the possession bootstrap (§5.Z Phase H, July 26, 2026) closed ERR-030-014, under which every match had been a 90-minute 0–0 deadlock with the ball never in motion. **Match Analytics #37 T0 landed July 27, 2026** (`src/match-analytics/` — value types + the pure `XgLocationModel`; no engine wiring yet), giving it a `src/` assembly for the first time.

**The live gap is now the project's dominant fact.** With the specification phase closed, **14 of the 53
APPROVED specs have no `src/` assembly at all** (16 until `src/human-systems/` and `src/competition/` landed; recounted December 24, 2026). The count fell from 19 after **#40 Club Finances** landed
`src/club-finances/` on September 6, 2026 and now **#31 Transfers** lands `src/transfers/` in PR #407.
The specification frontier runs a long way ahead of the implementation, which is a deliberate posture
(specify before coding), and it makes one habit dangerous: **"the spec is APPROVED" now says nothing
whatsoever about whether code exists.** It is true of ~26% of the registry.

**The 14 with no assembly:** #32 Scouting, #34 Staff, #42 Youth, #45 Board — plus the ten approved on July 27: #35, #36, #39, #46, #47, #48, #50, #51, #53, #54. (#31, #33, #40 and #43 have now left this list; the authoritative pair is `docs/specs/SPEC_INDEX.md` and `docs/tracking/path-to-playable-roadmap.md`.)

Sequencing for closing the gap is in `docs/tracking/path-to-playable-roadmap.md`, which is now the
project's live critical path. **Check `src/` before assuming a consumer is available** — the assembly map
above is the reliable index, not the spec registry. **And do not harden, extend or wire a spec
that has no assembly ahead of its own T0 landing** — findings against it are RECORDED and discharged at T0,
in the same commit as the code they govern (`path-to-playable-roadmap.md` **C6**). For *where any entity is
defined and whether it is implemented*, `docs/tracking/data-contract-index.md` is the pointer index.

`src/CLAUDE.md` is the compact authoritative coding guide. It routes expanded coding detail on demand.

---

## REPO STRUCTURE

```
Soccer-Manager-Pro/
├── CLAUDE.md                       ← Compact always-read agent guide
├── .claude/                        ← Agent config: advisor council, orchestrator, project skills (see its README)
├── README.md                       ← Project orientation: vision, repo map, documentation authority
│                                     (NOT a status authority — no spec-status table, assembly map or history)
├── Assets/ Packages/ ProjectSettings/   ← Unity project shell (target editor 6000.4.9f1, DX11)
├── docs/
│   ├── planning/                   ← Master volumes I–IV, master development plan, best practices
│   ├── design/ui-mockups/          ← Non-normative UI visual reference (not on any build path)
│   ├── specs/
│   │   ├── SPEC_INDEX.md           ← Canonical spec numbering and status — 53 folders, all APPROVED
│   │   └── <spec-folder>/          ← One folder per spec; see SPEC_INDEX.md for the number↔folder map
│   └── tracking/                   ← Progress, error log, file manifest, roadmaps, design supplements
├── src/                            ← Implementation (coding began May 19, 2026) — 42 production assemblies
│   ├── CLAUDE.md                   ← Coding guide (read before writing any code)
│   └── <assembly>/                 ← See the assembly map below
└── tools/
    ├── dotnet-ci/                  ← Non-certifying Linux compile/test gate (asmdef→csproj + Unity shim)
    ├── unity-ci/ perf-harness/ spec-stress/
    └── *.py, run-perf-local.sh     ← Budget auditor, seed selection, round-resolution fitter
```

**`src/` assembly map.** Most assemblies are named for their spec folder, but not all — several specs are
implemented inside a differently-named assembly, and several assemblies are not a numbered spec at all.
Do not infer the mapping from the folder name:

| Assembly | Spec | Notes |
|---|---|---|
| `ball-physics`, `agent-movement`, `collision-system`, `first-touch`, `pass-mechanics`, `shot-mechanics`, `heading-mechanics`, `goalkeeper-mechanics` | #1–#6, #10, #11 | Physics layer |
| `positioning-ai`, `pressing-ai`, `defensive-ai`, `attacking-ai` | #12–#15 | Mechanics layer. `positioning-ai` **also** hosts #23 dismarking, #24 build-up structures, #25 positional rotations |
| `decision-tree`, `perception-system` | #8, #7 | AI layer. `decision-tree` also carries #23's marked-pass-target penalty |
| `deterministic-sim`, `event-system` | #16, #17 | Cross-cutting foundations, referenced by all layers |
| `tactical-instructions` | #21 | Also hosts #26 tactical presets |
| `living-world` | #22 | |
| `player-database` | **#27** Squad / Player Data Layer | Name differs from the spec folder (`squad-player-data/`) |
| `player-progression` | **#28** | T0 + **T1/T2a (Aug 8, 2026)** — `ProgressionEngine` (KD-7 sole writer), `ProgressionSaveCodec` (magic-led, ERR-028-004), the FR-PG-021 batch `AdvanceDay`, and the `SquadFor` projection. **Owns the career roster** (KD-4): `Squad` is immutable and seed-rebuilt, so evolving attributes live here and nowhere else. Draw-free — the regen stream is NOT promoted, since the season boundary is deferred |
| `training-system` | **#29** | T0 (Aug 5, 2026) + T1 (Aug 6) — the day step, the growth-input read, the match-entry projection, the `InjuryRiskContribution` #41 reads, and now `TrainingSaveCodec` in #30's season frame. Draw-free by design (FR-TR-008). **T2 (Aug 6) wired it**: `PlayerCareerStates` in `season-save` constructs and owns the per-club set, and `SeasonLoop` drives the day step at slot 2. **Slot 1 is LIVE** since #28 T2a (Aug 8) — `ERR-029-006` fully resolved |
| `injuries-medical` | **#41** | T0 (Aug 5, 2026) + T1 (Aug 6) — the recovery-then-draw day step, the keyed occurrence draw (`DOMAIN_TAG_INJURIES_MEDICAL = 0x2A`; **no** registered stream, ERR-041-002), and now `MedicalSaveCodec` in #30's season frame. **T2 (Aug 6) wired it**: `PlayerCareerStates` owns the per-club set and `SeasonLoop` drives the day step at slot 4, after #29's. The occurrence dial is **ARMED** (FR-MD-027) since the Aug 7 balance pass, measured in the football band |
| `season-save` | **#30** Season & Competition Loop | Also hosts the league bootstrap, the unified season save-file root, and — since #29/#41 T2 — `PlayerCareerStates`, the #30-side owner of both subsystems' per-club state. Since #28 T2a it also hosts `ProgressionSquads` — the `ISquadProvider` projection over #28's block, which lives here because `ISquadProvider` is a `match-engine` type #28 §4.1 forbids #28 to reference |
| `match-analytics` | **#37** Match Analytics & Statistics | T0 only — value types + `XgLocationModel`; no engine wiring, no aggregator. Presentation-layer derivation: **no sim assembly may reference it** (guarded mechanically) |
| `ui-framework` | **#38** UI / Client Framework | T0 substrate only; no screens, no UGUI binding |
| `discipline` | **#44** Discipline / Suspensions | C1+C2 (Aug 13, 2026) — the 35th production assembly: per-player card ledger, live suspension enforcement in selection. #44 T3 (the #30 quick-sim card synthesis) remains open |
| `club-finances` | **#40** Club Finances & Economy | T0 + T1a/T1b + T2a/T2b + T3a foundation landed. #30 now owns production bootstrap, season-boundary settlement, and finance read/query/command routing through `SeasonLoop`; T3b1 daily identity wiring is implemented and compiled on the pinned host (main `93de60f6`, October 9, 2026); T3b2 deterministic revenue tuning and T3c+ stochastic/deep economics remain deferred. |
| `transfers` | **#31** Transfers, Contracts & Negotiation | T0 in PR #407: deterministic valuation + positional scarcity, synchronous negotiation band, contract/window state and atomic manager `SubmitBid`; T1 save, T2 production roster/season wiring and T3 deep tier remain deferred. |
| `competition` | **#43** Competition Structure | T0/T1 plus the first T2 records (Dec 23, 2026): competition formats, the immutable registry and league id, and the `COMP` save block in #30's season frame. Careers still run one league; a two-division registry is refused in live career paths. |
| `human-systems` | **#33** Personalities, Morale & Squad Dynamics | T0 only (Dec 23, 2026): personality, morale day step, club relationship store, derived cliques and chemistry. Draw-free. No save codec, and nothing in `src/` references it; T1 save and T2 season wiring remain. |
| `performance-optimization`, `testing-strategy` | #18, #19 | Infrastructure only — no game-loop types |
| `project-constants` | — | Shared `[GT]` config; read-only by all |
| `match-engine` | — | **Composition root.** Not a numbered spec; governed by `docs/tracking/match-engine-design.md` |
| `match-viewer`, `match-client-core`, `match-client-unity` | — | Presentation tooling / client seams; not numbered specs |
| `match-client-web` | — | The browser match client (roadmap B6). Not a numbered spec; governed by `docs/tracking/browser-match-client-design.md`. The only assembly above BOTH `ui-framework` and `match-analytics`. **NOT the shipping UI** — B6 was reversed to full Unity on Aug 3, 2026; retained as the host-free reference harness. Keep green, do not extend |
| `client-app` | — | **The client composition layer** (roadmap B9c, Aug 7, 2026): the four screens' `ScreenId` catalogue + the `ClientScreenFlow` navigation graph, above `ui-framework` (its only reference). Not a numbered spec; governed by `docs/tracking/interactive-unity-client-design.md` (§5-P5a resolution / v0.17). Exists because FR-UI-010 forbids the framework hard-coding screens and `match-client-unity` is gate-invisible — the P5b binding navigates only through this assembly's five moves |

**Rules:**
- Each spec folder contains ONLY current-version files. No version suffixes in filenames. Git tracks history.
- `SPEC_INDEX.md` is the canonical source of truth for spec numbers, folder names, and approval status.
- `path-to-playable-roadmap.md` is the canonical source for implementation order and milestones. `PROGRESS.md` is historical
  except its Stage 0 spec count (see its October 30, 2026 scope note) and the Spec #20 §7.5 deferred-decision resolutions,
  which that spec's resolution protocol (step 4) still records there; routing changed December 10, 2026 by owner decision (approved November 25, 2026).
- `src/CLAUDE.md` is the compact authoritative coding guide; this snapshot preserves its former expanded taxonomy and examples.
- An APPROVED spec does not imply an implementation exists. Check `src/` first.

---

## CRITICAL DOMAIN CONVENTIONS

These conventions have caused bugs. Memorize them.

### Coordinate System

**Authoritative source:** Ball Physics Spec #1, §1.2 and Appendix C.

| Axis | Direction | Range | Notes |
|------|-----------|-------|-------|
| X | Goal-to-goal (pitch length) | 0–105m | |
| Y | Touchline-to-touchline (pitch width) | 0–68m | |
| Z | Height (vertical, up) | 0m = ground | Ball center rests at 0.11m |

**Origin:** Corner of pitch (0, 0, 0) — NOT pitch center.

### Fatigue Convention

`0.0 = fully rested`, `1.0 = fully fatigued`. Any inversion is a critical error. This has been found inverted before (Pass Mechanics §2 FR-02, now fixed).

### Constant Tags

Every constant in every spec MUST have exactly one of these source tags:

| Tag | Meaning | Rule |
|-----|---------|------|
| `[GT]` | Gameplay-Tuned | Designer sets value; must live in tunable config |
| `[EST]` | Estimated | Placeholder; must be validated before implementation |
| `[FIXED]` | Fixed / physical law | Derived from physics; never tune |
| `[DERIVED]` | Derived from other constants | Formula must be documented; never set independently |
| `[CROSS]` | Cross-spec constant | Defined in another approved spec; consumed read-only here; never set independently in this spec. Citation must name the authoritative spec and section. Use `[CROSS]` only when the value is copied verbatim without modification — if a formula transforms it, tag the result `[DERIVED]`. |
| `[CROSS-PENDING]` | Cross-spec constant blocked on an upstream `IN PROGRESS` spec | Used when a spec consumes a constant that will be `[CROSS]` once the upstream authority spec reaches `APPROVED`, but the numeric value is not yet allocated. Citation must name the authoritative spec, section, and the `spec-error-log.md` back-prop ID tracking the allocation. Promoted to `[CROSS]` atomically with upstream approval. Use sparingly — every `[CROSS-PENDING]` tag is an outstanding cross-spec dependency that gates the consuming spec's own `APPROVED` transition. |

Constants live in their designated `.cs` constant catalogues — no magic numbers in formula code.

### Parameter-Based Physics (No Type Enums)

The Decision Tree supplies physical intent parameters (velocity, spin, angle). Physics systems translate these into vectors. There are NO `KickType`, `ShotType`, or `PassType` enums in the physics layer.

### Heartbeat Tick Rate

Tactical/AI loop: **10 Hz** (100ms per tick). Physics/render loop: **60 Hz** (~16.67ms per frame). These are different loops. Do not conflate them.

### Interface Design Principle

**Write interfaces only when both sides are specified.** Do not create interfaces against unspecified systems. This avoids phantom interface proliferation (ERR-001, ERR-004).

---

## CROSS-REFERENCE SYSTEM

Specs use typed cross-reference IDs:

| Prefix | Meaning | Example |
|--------|---------|---------|
| `XC-` | Cross-spec reference | XC-001 |
| `FM-` | Formula reference | FM-003 |
| `EC-` | Edge case reference | EC-012 |
| `ERR-` | Spec Error Log entry | ERR-010 |

**KNOWN HAZARD — Spec Renumbering Cascades:** When any spec changes its canonical number, ALL cross-references across ALL files must be updated. This has been the single most recurring bug class in this project.

**KNOWN HAZARD — Stale Spec Numbers in Old Files:** Many files written before February 2026 contain wrong spec numbers from an earlier numbering scheme. A complete old-to-correct mapping is in `SPEC_INDEX.md` under "FORMER NUMBERING".

---

## SPEC FILE CONVENTIONS

### Template Structure (every spec follows this)

| Section | Content |
|---------|---------|
| 1 | Introduction, scope, dependencies, key decisions |
| 2 | Functional requirements, data structures, failure modes |
| 3 | Core formulas, algorithms, pseudocode (subsections as needed) |
| 4 | Architecture, file layout, interface contracts |
| 5 | Test plan (unit + integration + validation scenarios) |
| 6 | Performance analysis and budgets |
| 7 | Future extensions and Stage 1+ deferrals |
| 8 | References, citations, DOI verification |
| 9 | Approval Checklist (quality gate) |
| Appendices | Derivations, verification tables, sensitivity analysis |

### Naming Inside Spec Folders

Files within a spec folder use descriptive names without version suffixes:

```
pass-mechanics/
├── outline.md
├── section-1.md
├── section-2.md
├── section-3-1.md          ← Subsections use hyphens
├── section-3-2.md
├── section-3-3-to-3-4.md   ← Grouped subsections
├── section-3-5-to-3-6.md
├── section-3-7-to-3-9.md
├── section-4.md
├── section-5.md
├── section-6.md
├── section-7.md
├── section-8.md
├── section-9-approval-checklist.md
├── appendices.md
└── audit-report.md          ← Comprehensive audit (if completed)
```

---

## AI BEHAVIORAL RULES

### Before Any Task

1. Read this entire `CLAUDE.md`.
2. Check `SPEC_INDEX.md` for current spec numbers and approval status.
3. If modifying a spec, read ALL files in that spec's folder first — not just the target file.
4. If the task involves cross-references, grep the entire `docs/specs/` tree for stale references before finishing.

### When Writing or Editing Specs

- Every constant must have a `[GT]`, `[EST]`, `[FIXED]`, `[DERIVED]`, or `[CROSS]` tag.
- Every formula must include units, valid input ranges, and at least one worked example.
- Never fabricate verification values in Approval Checklists. All values must be programmatically verifiable against source files.
- Append a version history entry to every modified file.
- Include creation date and purpose header on every new file.

### When Writing Code

- C# with Unity 6 LTS conventions (target editor: 6000.4.9f1; see `docs/tracking/certification-platform.md`).
- Struct-based, zero-allocation architecture in the game loop.
- All constants in designated constant catalogue files — no magic numbers.
- **Stage 0 uses `float`. Fixed64 migration is a Stage 5+ concern** (Spec #9 will define the library; existing approved physics specs are drafted against `float` and re-verified against Fixed64 only when cross-platform multiplayer becomes a requirement). Single-machine determinism (replay, save/load, debug rewind) is achieved via state snapshots, not deterministic arithmetic. Cross-platform bit-exact parity is a Stage 5 deliverable, not a Stage 0 quality gate.
- Deterministic replay is a hard requirement — no `System.Random`, no `DateTime.Now` in game logic.
- SplitMix64 for deterministic RNG. In Python tooling: omit `UL` suffix from C# constants; mask all intermediate multiplications with `& 0xFFFFFFFFFFFFFFFF`.

### Things That Have Gone Wrong Before (Learn From History)

| Trap | What happened | Prevention |
|------|---------------|------------|
| Stale spec numbers | Decision Tree was #7 in ~75 places; canonical is #8 | Always check SPEC_INDEX.md |
| Fabricated checklist values | Approval Checklist claimed sections existed that were never written | Verify every checklist entry against actual files |
| Inverted fatigue | FR-02 said "1 = rested" — opposite of correct | 0 = rested, 1 = fatigued. Always. |
| Wrong coordinate origin | "Pitch center" comment in Agent Movement §3.5 | Corner-origin is authoritative (Ball Physics §1.2) |
| Phantom interfaces | Interfaces written against unspecified consumer systems | Only write interfaces when both sides are specified |
| Superseded file references | Approval checklist pointed to v1.2 when current was v1.3 | Git versioning eliminates this (no version suffixes) |
| Never-compiled surfaces | Six consecutive spec test suites — and one *production* assembly (#8) — had never compiled; every "the suite enforces X" claim was unverifiable | The `tools/dotnet-ci` gate compiles the whole tree on every push. Never claim a suite enforces something without running it |
| Green Linux gate, broken Unity build | On September 12, 2026 `main` passed CI but had 22 compile errors in the Unity editor: missing direct asmdef references hidden by MSBuild's transitive references, plus NUnit 3.14-only assertions (`Assert.Multiple`, `Does.Not.Contain(<int>)`) that Unity's bundled NUnit 3.5 lacks | **Unity governs** (owner decision, September 12, 2026): verify in the Unity 6000.4.9f1 editor with a forced `Assets/Scripts` reimport — a plain Refresh sees nothing through the junction. The Linux gate stays as a supplement. Procedure: `coding-reference.md` → BUILD AND TEST COMMANDS |
| Tests that verify composition runs, not that it *works* | The 600-tick capstone asserted tick count, cadence, finiteness, bounds and digest advance — all true of a match in which nothing happens. Every match was a 0–0 deadlock with the ball never in motion for months (ERR-030-014) | Assert the *outcome* the system exists to produce, not just that it ticks without throwing |
| Home-team-only worked examples | Three home/away asymmetry defects (#8 ERR-008-002) shipped because every spec example and every fixture used the home team | Mirror any team-relative geometry test to the away side |
| Tuning a machine that is missing pieces | Seven §5.Z passes fitted `[GT]`s against an engine where the keeper never left his line and **no player could tackle** (`GetAndClearTackleFlag` hardcoded `false` in both adapters). The hazard is diagnostic, not arithmetic: 18%-vs-11% conversion reads as "the shot model is too generous" when part of it is "nobody narrows the angle" | **KD-W1** — do not land a `[GT]` governing an unwired subsystem. Check `match-engine-wiring-backlog.md` first. Measure and fix defects freely; constants wait for one calibration pass against the complete engine |

---

## TRACKING DOCUMENTS

| Document | Location | Purpose |
|----------|----------|---------|
| `SPEC_INDEX.md` | `docs/specs/SPEC_INDEX.md` | Canonical spec numbering, folder mapping, approval status |
| `PROGRESS.md` | `docs/tracking/PROGRESS.md` | Stage 0 spec tracker and the Spec #20 §7.5 deferred-decision resolution record; schedule, milestones and weekly log are historical (not maintained since July 10, 2026) — use `path-to-playable-roadmap.md` |
| `CHANGELOG.md` | `docs/tracking/CHANGELOG.md` | The `**Last Updated:**` entry chain (was the CLAUDE.md header) |
| `open-issues.md` | `docs/tracking/open-issues.md` | Live blockers; `open-issues-resolved.md` holds closed entries |
| `spec-error-log.md` | `docs/tracking/spec-error-log.md` | Cross-spec architectural errors and remediation status |
| `file-manifest.md` | `docs/tracking/file-manifest.md` | Authoritative file inventory (update after every file change) |
| `fix-manifest-pass-mechanics.md` | `docs/tracking/fix-manifest-pass-mechanics.md` | Per-audit fix tracking (Pass Mechanics #5) |
| `data-contract-index.md` | `docs/tracking/data-contract-index.md` | Entity → owning spec § → assembly **pointer** index (restates nothing; the specs remain the authority) |
| `certification-platform.md` | `docs/tracking/certification-platform.md` | Pinned Stage-0 host/engine tuple; recertification rule |
| `cert-run-runbook.md` | `docs/tracking/cert-run-runbook.md` | Step-by-step certification run procedure |

### Pinned-host evidence

- **[W8 B / PR #511, October 17, 2026](../tracking/evidence/host-w8b-e58577de-20261017/README.md):** 13 files added by `e1f7da59`, validated source `e58577de` (src `cae1dd3cc1c6476c59d5344209c2ddefd6884656`). Compile 0 errors; effective MatchEngine 774 passed / 16 skipped / 1 existing inconclusive after a targeted sleep-timeout rerun; W8 B 99/99, re-handling 42/42. The separate EventSystem issue retains its seven failures and exact main comparison. Full SHA-256 coverage is enforced among 19 registered evidence directories. The runtime trees match on docs-only successors; final-head CI passed at `a43bbc1c` and PR #511 merged `c0ffd0d2`. Step 7 is landed.

- **[W8 B measurement closeout, October 17](../tracking/evidence/w8-b-20261015/measurement-closeout/README.md):** Linux .NET Debug with the exact frozen observer, twelve matching fingerprints and all restricted-spell follow-ups. Both measurement questions answered with stated attribution limits; final-head CI passed and PR #511 merged. Exact touch/team follow-up remains a B→C requirement. No Unity result or gameplay change is inferred from these new observations.

### Roadmaps (meta-planning — design no system, open no spec)

| Document | Answers |
|----------|---------|
| `management-layer-spec-roadmap.md` | *Which specs to author, in what order* — the #27–#51 management/off-pitch set, dependency graph, authoring waves |
| `path-to-playable-roadmap.md` | *Which code to land, in what order, to reach a playable build* — Track S (simulation) vs Track C (client), and the quantified constraints that ordering must respect |
| `match-engine-wiring-backlog.md` | *Which already-built match-engine code has no production caller* — the dormant-capability inventory (Aug 4, 2026), its wire-order, and **KD-W1** below. Match engine only; the 22 assembly-less specs stay with the roadmap above |

### Design supplements

`docs/tracking/*-design.md` (42 files) is a governance class of its own: a **DESIGN SUPPLEMENT** is a
converged, adversarially-reviewed design note that either (a) precedes promotion to a numbered spec
(the #21/#22 precedent — a registry row lands only at promotion), or (b) permanently governs a surface that is
deliberately *not* a numbered spec (`match-engine-design.md` for the composition root is the canonical
example). A supplement is not a spec: it does not appear in `SPEC_INDEX.md` and confers no approval status.
Before designing anything, grep `docs/tracking/` — the surface likely already has one.

**As of July 27, 2026 every class-(a) supplement has been promoted**, so a supplement you find in
`docs/tracking/` is now either class (b) — a permanent governor, like `match-engine-design.md` — or the
**pre-promotion history of a spec that already exists**. In the second case the spec folder wins: a
supplement is frozen at its convergence and the section files carry the PASS-1 corrections made after it
(three supplements' proposed `ERR-` ids, for instance, were already filed and were reassigned at
promotion). Read the supplement for the *reasoning*; read the spec for the *contract*.

---

### Project skills and agent configuration

`.claude/` holds checked-in agent configuration — checked in rather than installed personally because
each piece encodes conventions that live in this repo and must version with them. `.claude/README.md`
is its index. Two kinds of thing live there:

**Agent patterns** change *who* does the work: `advisor` (a two-advisor council convened **before**
implementation, on Opus regardless of the session model), `orchestrator` (drives one
path-to-playable roadmap item end to end), `adversarial-review` (the **post**-implementation H/M/L
review loop), and `chat-review` (session analysis). Those surfaces deliberately do not overlap — see
the boundary table in `.claude/README.md`.

**Workflow encodings** change *how* a recurring job is done correctly:
`match-realism-pass`, `snapshot-schema-bump`, `err-file-and-backprop`, `landing-close-out`,
`spec-promotion`, `dotnet-gate`, `steward`. Each was derived from measured repetition — most from
the last 200 commits, `steward` from a two-week session sweep that found PR CI triage and merge
conflicts costing real work with no repo-specific packaging — and carries the traps this project has
actually hit; `.claude/skills/README.md` records that evidence. The ones that need a review or gate
step invoke `adversarial-review` or `dotnet-gate` rather than restating them.

`orientation` is account-level, not in this repo.

---

## OPEN ISSUES

> Full entries live in **`docs/tracking/open-issues.md`**; closed ones in
> **`docs/tracking/open-issues-resolved.md`**. Read the owning file before acting on
> any item below — the titles here are an index, not the record.
>
> **When resolving an issue, move its entry to the resolved archive in the same
> commit.** Do not re-inline entries into this file.
>
> **Long landing narratives live in `docs/tracking/landing-history.md`** (created August 22, 2026).
> Six bullets below had grown into full landing accounts — 72,711 bytes, 70% of this whole file, one
> of them 38.6% on its own — while this section's own contract says the titles here are an index. That
> text was **moved verbatim**, never edited or summarised, and each bullet now carries a one-paragraph
> index entry pointing at its section there. Nothing was deleted and **no item's open/closed status
> changed**. Read `open-issues.md` for the record, `landing-history.md` for the reasoning, and treat a
> moved narrative as frozen at the date of its move — where it disagrees with the owning files, they
> win.
>
> **That discrepancy is CLOSED (August 22, 2026, owner call).** The move had surfaced an index of 17
> bullets against a record of 16 entries, the extra being **#29 Training / #41 Injuries & Medical**,
> which had no owning entry at all. It was verified resolved against the code — `SeasonLoop`
> slot 1 LIVE, the #41 occurrence dial ARMED, every chain `ERR-` id closed — and filed straight to
> `open-issues-resolved.md`, since there was no `open-issues.md` entry to move. **Index and record now
> both read 15.** Three stale `◑` status markers found in the same check (`ERR-029-006`,
> `ERR-041-010`, `ERR-041-001` each led with `◑` while their own cell text already recorded `✅`) were
> corrected in `spec-error-log.md` without editing their narratives.

**Branch cleanup/reachability rule.** A local Git result may support a branch-deletion or evidence-reachability decision only after `python3 tools/dotnet-ci/check_branch_ancestry.py --repo . --ancestor <ref> --descendant <ref>` accepts the repository as non-shallow and evaluates the stored commit graph (replacement refs disabled; legacy grafts rejected). For **remote** branch deletion, the descendant must be a freshly fetched remote-tracking ref such as `refs/remotes/origin/main`, an authoritative remote OID, or an authoritative remote/API comparison; local `main` is sufficient only for local-branch cleanup because a local-only merge does not prove remote publication. If the checkout is shallow, make no local ancestry claim. Fetching refs alone does not satisfy this rule unless the shallow boundary is removed. Current-tree blob absence is not proof that historical evidence is unreachable.

**55 active** / **93 archived**. *(December 30, 2026 — `career-scores-not-saved` opened. Prior: December 29, 2026 — `new-career-club-placeholders` opened. Prior: December 29, 2026 — `team-uniform-colours` opened. Prior: December 28, 2026 — `pm2-mockup-layout-acceptance` opened. Prior: December 28, 2026 — `substitution-outcome-copy` resolved and archived after the wrapped-text fix at `20305d92` and its host text-size check; counts re-derived from owning files. Prior: December 24, 2026 — `substitution-outcome-copy` and `match-highlights-request` opened by PR #602, `human-systems-morale-dynamics` by PR #601 and `league-decoder-standings-coherence` by the PR #600 review; counts re-derived from owning files. Prior: December 20, 2026, D3 fix validated — `ui-toolkit-t1-exit` resolved and archived after the pinned-host run of PR #593 at `64f8600c`; counts re-derived from owning files. Prior: December 20, 2026, T1 host session 2 — `ui-toolkit-t1-exit` updated in place by T1 host session 2 at `80bfac6c`; still active; counts re-derived from owning files. Prior: December 18, 2026, T1 host session 1 — `ui-toolkit-t1-exit` opened by T1 host session 1 at `946767d5`; counts re-derived from owning files. Prior: December 18, 2026, later — `career-engine-resume-unity-timeout` closed on the pinned host at `e8d15d0f` and archived; counts re-derived from owning files. Prior: December 18, 2026 — `career-engine-resume-unity-timeout` opened by the full Unity EditMode run on main `d6d5b889`; counts re-derived from owning files. Prior: December 17, 2026 — the match-engine audit branch's two December 16 entries (`away-shot-placement-frame`, ERR-008-030; `collision-movement-handoff-contract`) are now indexed; counts re-derived from owning files. Prior: December 12, 2026 — `p3-slot0-scoring-advantage` opened (P-3 replicated at look 1); counts re-derived from owning files. Prior: December 9, 2026 — `gk-rush-on-shot` opened (review pilot P-1); counts re-derived from owning files. Prior: December 4, 2026 (later) — `fr-po-031-band-inside-host-noise` opened by the E5 re-baseline; counts re-derived from owning files. Prior: December 4, 2026 — `spec20-unity-language-evidence` closed (host argument recorded, owner sign-off) and archived; counts re-derived from owning files. Prior: November 30, 2026 — `t0a-nunit-xml-redaction` fixed and filed in the resolved archive. Prior: November 30, 2026 — `career-save-body-not-verified-on-load` closed on the pinned host (PR #569 at `ae68453e`) and archived; merged with main `85707f48` (PR #568); counts re-derived from owning files. Prior: November 25, 2026 — `unity-eventsystem-heartbeat` resolved on the pinned host and archived with its duplicate `event-system-tier-c-heartbeat-size-unity` (PR #568). Prior: November 24, 2026, later — `pm2-quick-sim-scale-mismatch` decided (D-17), still active; counts unchanged. Prior: November 24, 2026 — `pm2-quick-sim-scale-mismatch` opened (PM-2 quick-sim check FAILED). Counts re-derived from owning files; the prior 45/84 had missed one active entry (`event-system-tier-c-heartbeat-size-unity`, which this index does not list yet) and one archived entry. Prior: November 21, 2026 — W13 blockers pass: W13-F5, F6, F7, F8, F9 and F10 resolved and archived; one residual (`w13-tight-goalward-contact`) and one flip-measurement finding (`w13-loose-ball-knockdowns`) opened; marking default flipped on; counts re-derived from owning files. Prior: November 20, 2026 — `career-startup-unity-acceptance` resolved on the pinned host and archived; Career on at startup; counts re-derived from owning files. Prior: November 19, 2026 (later) — `career-shutdown-main-thread-wait` resolved on the pinned host and archived; counts re-derived from owning files. Prior: November 19, 2026 — career branch: the P7b startup entry (added November 18 without a count bump) is now indexed, and the save-digest-on-load finding from the `cd3c7b99` pinned-host run is added; counts re-derived from owning files. Prior: November 16, 2026 — W13 merges main `3871c9ac`: both sides' entries kept; counts re-derived from owning files. Prior (main): November 16, 2026 — PR #539 merges main `75485fca`: both sides' new entries kept (`engine-frame-allocation`, `formation-duty-player-control-blocker`, `transfer-wage-unbounded`, `career-shutdown-main-thread-wait`); counts re-derived from owning files. Prior: November 10, 2026 — adds the startup/development-frame allocation issue after the formation/Duty player-control blocker. Counts re-derived from owning files. Prior: November 5, 2026 — `transfer-wage-unbounded` (ERR-031-016) added; counts re-derived from owning files. Prior: November 4, 2026 — `genesis-transfer-budget` resolved by ERR-040-004 and archived. Prior (W13): November 12, 2026 movement review — add W13-F9 stale-request consistency and W13-F10 unresolved mirror asymmetry; no archived entries moved.)* *(November 12, 2026 (final pass) — three W13 entries added (gate flapping + OscillationGuard locks W13-F6, stationary-man orbit W13-F7, tight stand-off body contact W13-F8, each blocks the flip), the goalward-runner entry re-measured, and the `RotateVelocityToward` degenerate-velocity-assert entry archived as a rig artefact; November 12, 2026 — a goalward-runner collision entry (blocks the W13 flip) added after the W13.1c review; W13 entry updated for W13.1 / W13.1c and a `RotateVelocityToward` degenerate-velocity-assert entry added; November 10, 2026 — W13 defender-marking entry added; November 3, 2026 — PR #526 technical host gap closed using PR #535 evidence; late-validation exception retained in the resolved archive. Counts re-derived from owning files.)*


- **Defender marking (W13) — W13.0 / W13.1 / W13.1c merged; blockers F5–F10 fixed and mark movement switched ON by default, merged in PR #562 (`2f513fbc`, November 23, 2026); W13.2 and the pinned-host check merged in PR #564 (`2d89e45a`); §10 capture, stand-off calibration, the loose-ball knockdown decision, general launch and walking acceleration and the #434 player-control blocker still open.** *Owning record: [open-issues.md](../tracking/open-issues.md#w13-defender-marking).*
- **General launch and walking acceleration under tracking — open; the 2.0 m/s² rate cannot recover tracking lag, and a shared fix failed the shot-distance check.** *Owning record: [open-issues.md](../tracking/open-issues.md#agent-launch-walk-acceleration).*
- **The league save decoder accepts standings that contradict their goals or points — open, low priority.** *Owning record: [open-issues.md](../tracking/open-issues.md#league-decoder-standings-coherence).*
- **Marking on raises collision knockdowns ~49%, mostly in loose-ball scrambles where both teams mark — open, owner decision.** *Owning record: [open-issues.md](../tracking/open-issues.md#w13-loose-ball-knockdowns).*

- **MatchEngine startup/development-frame managed allocations — reproduced on unchanged main; pinned-host attribution/fix remains open.** *Owning record: [open-issues.md](../tracking/open-issues.md#engine-frame-allocation).*

- **Non-default formation/Duty sensitivity — player-facing controls blocked until marking is fixed and validated.** *Owning record: [open-issues.md](../tracking/open-issues.md#formation-duty-player-control-blocker).*

- **Human Systems #33 morale is not connected to the season. OPEN; saving due at T1, season wiring at T2.** *Owning record: [open-issues.md](../tracking/open-issues.md#human-systems-morale-dynamics).*
- **#31 accepts any non-negative wage and relates none to #40's `WageBudget` (ERR-031-016). OPEN; owner decision.** *Owning record: [open-issues.md](../tracking/open-issues.md#transfer-wage-unbounded); client guard in place, #31 text untouched.*
- **Players run about 12 km a match but stay within a few metres of one spot; keepers run as far as outfield players. MEASURED ON THREE SEEDS; LOCALIZED December 9, 2026 to two causes (small #12 slot amplitude; orbiting at 2.2 m/s around a reached slot); NOT TUNED, NOT FIXED.** *Owning record: [open-issues.md](../tracking/open-issues.md#engine-players-hold-small-area).*
- **Owner request: a full-screen pitch view for Match View. BUILT AND APPROVED; FRAME-TIME RE-CAPTURE DUE.** *Owning record: [open-issues.md](../tracking/open-issues.md#s0-fullscreen-pitch-request).*
- **Owner request: team circles take the colours of the uniforms the teams wear. DESIGN DIRECTION APPROVED; not built.** *Owning record: [open-issues.md](../tracking/open-issues.md#team-uniform-colours).*
- **New Career shows placeholders for club data that is not built. OPEN; design agreed, to be built from PM-3 part 1.** *Owning record: [open-issues.md](../tracking/open-issues.md#new-career-club-placeholders).*
- **A career save holds no match scores. OPEN; planned, not built.** *Owning record: [open-issues.md](../tracking/open-issues.md#career-scores-not-saved).*
- **Owner request: watch a match as highlights only, with an adjustable highlight level. DESIGN DIRECTION ACCEPTED, REVIEWED (v0.8), DEPTH PHASE.** *Owning record: [open-issues.md](../tracking/open-issues.md#match-highlights-request).*
- **Injury / aging research alignment — owner-signed-off design (August 17, 2026) never scheduled: the `Severe` tier (R-5) and the #41→#28 aftermath seam (R-6) are absent from both specs and `src/`; three #28 back-prop ids it names are consumed. OPEN; UNSCHEDULED.** *Owning record: [open-issues.md](../tracking/open-issues.md#injury-aging-remainder) — per-finding disposition against `38395f8`.*
- **A headless `MatchEngine` match spends ~two-thirds of its time outside the football simulation (perception spatial query ~32%; per-tick snapshot serialize + digest ~35%). Query and digest FIXED October 21 (J-05, P1a/P1b); E5 re-baseline done December 4; E4 measured and P1c landed December 9 (−29.5% matched A/B, digest-identical on Linux; pinned host owed); serialization and the #16 chain decision open.** *Owning record: `open-issues.md`; data: `match-engine-throughput-profile.md`.*
- **FR-PO-031's +5% band is smaller than the pinned host's noise for one 100-run capture (p99 −11% to +24% run to run; July code +11% p50 across sessions) — open, owner and #18 decision.** *Owning record: [open-issues.md](../tracking/open-issues.md#fr-po-031-band-inside-host-noise).*
- **D-07 outside-area handling landed; keepers have no area-aware hand avoidance. MEASURED ON SIX SEEDS: 0 D-07 free kicks, digests unchanged.** Avoidance not built; the whole-ball rule on the front/side area lines is an open owner decision. *Owning record: [open-issues.md](../tracking/open-issues.md#d07-keeper-avoidance).*
- **A keeper in `Recovering` cannot claim, rush or dive; since ERR-011-018 that state lasts up to 0.6 s — claims and dives fell, conversion rose. RECORDED, NOT TUNED.** *Owning record: `open-issues.md`.*
- **Goalkeeper LongKick 35 m target is approved for W8 B; realistic punt length remains open against #5's Lofted trajectory.** PR #461 owner approval accepts the semantic target without claiming the current 22 m/s / zero-spin trajectory reaches it. Close after B records intended target versus actual first ground contact and the evidence supports a separate #5 trajectory decision. *Owning record: `open-issues.md`.*
- **Goal kicks do not apply the owner's keeper-distribution rules, and the keeper is not necessarily the taker. RECORDED, NOT FIXED; deliberately outside W8.** Opened September 25, 2026 by PR #457. Goal kicks go through the restart path (nearest eligible taker, ordinary Decision Tree foot action); #21 does not state whether `GkDistributionPolicy` covers them, and no play-out instruction exists yet.
- **Shallow clone ancestry guard LANDED AS PROCEDURE; external/manual deletion enforcement remains unverified. NARROWED, NOT CLOSED.** `tools/dotnet-ci/check_branch_ancestry.py` refuses shallow histories, disables replacement refs and rejects legacy grafts. Remote deletion additionally requires a freshly fetched remote-tracking descendant or authoritative remote OID/API result; local `main` is only sufficient for local cleanup. Residual: no hook/server-side control proves the guard was used before an external deletion claim. *Owning record: `open-issues.md`.*
- **Owner-held RED topology is now proven and fail-closed; the historical pinned-main leakage mechanism remains open.** PR #420 exact-head run `35420947427` proves `sim_match_engine_close_chance` occurred **0×** in the ordinary executed-result set and **1×** in the dedicated set, and the verifier now mechanically rejects leakage or duplicate/missing dedicated execution. Durable provenance is in `docs/tracking/evidence/pr420-owner-held-isolation.md`. The still-open remainder is narrower: explain or bound why pinned-main run `35133104970` logged the same exclusion filter while showing the 514-case ordinary cardinality. The post-#420 lifecycle follow-up also makes an empty owner-held ledger a valid terminal state: with no held rows, no exclusion is applied and the ordinary suite owns the result. **That terminal state is now active:** on September 20, 2026 the owner retired `sim_match_engine_close_chance`; the historical 0× ordinary / 1× dedicated PR #420 proof remains provenance, while current execution is expected to be ordinary-only. The historical pinned-main leakage issue stays open because retirement does not explain the old excluded-run 514-case census. *Owning record: `open-issues.md`.*
- **`check_drift.sh` cannot detect a truncated append-only tracking chain — proved by a near-miss on PR #394. RECORDED, NOT FIXED.** An automated edit deleted 5,669 lines of `docs/tracking/CHANGELOG.md` (the whole 234-entry header chain) and every existing check passed on the result; reverted byte-identically, nothing lost. The guard and the edit-discipline rule are both owed.
- **Audio & Sound Design (#51) — G0 ACCEPTED September 7, 2026; `ERR-051-001` RECORDED, NOT FIXED; T2/G3 hard-blocked on #48 T0.** No `src/audio/` assembly and no runtime audio exist; the game is silent by design. `AssetRef`/`CueParams` are named by #51 §2.2 but declared nowhere, and the repair is pinned to T0 under C6. *Owning record: `open-issues.md`.*
- **Keepers rush at goal-bound shots struck from outside 16.5 m instead of diving (P-1). CONFIRMED; fix scheduled for the depth phase.** *Owning record: [open-issues.md](../tracking/open-issues.md#gk-rush-on-shot).*
- **Decision Tree #8 aimed away shots by world Y (ERR-008-030). Fixed on the audit branch; a narrow exception to the shot-outcome goal-rate ceiling (certified Unity configuration only, exactly 11 goals, 2.75 against 2.4) is owner-approved, to be revisited with shot-contact logging.** *Owning record: [open-issues.md](../tracking/open-issues.md#away-shot-placement-frame).*
- **Collision #3 applies the same fall resistance with and without controlled possession — OPEN (ERR-003-014).** [Owning record](../tracking/open-issues.md#collision-movement-handoff-contract).
- **The PM-2 host receipts show the career screens before the mockup layout. OPEN; needs a new acceptance run and the owner's review.** *Owning record: [open-issues.md](../tracking/open-issues.md#pm2-mockup-layout-acceptance).*
- **PM-2 quick-sim check FAILED (November 24, 2026): the engine scores ~10 goals/match, and KD-8's mean bar fails on the shipped constants. DECIDED (D-17): keep the constants; known PM-2 limitation until the depth-phase recapture.** *Owning record: [open-issues.md](../tracking/open-issues.md#pm2-quick-sim-scale-mismatch).*
- **A4a round-resolution calibration RAN (August 12, 2026) — the fit is done; the verdict is two-part and both halves are owner decisions, not runs to redo.** 198 real 90-minute `MatchEngine` matches captured over ~1.4 h; the three `QuickSim` `[GT]`s fitted by least squares and their "provisional, not fitted" warning retired; KD-8 **Step 0 PASSED**. **Mean agreement PASS** — after **`ERR-030-033` RESOLVED**: the ±0.25 per-bucket bar sat *below the corpus's own noise floor* (15 of 22 bucket-sides had a standard error larger than the whole bar), so KD-8 now screens on `max(0.25, 2·se)` with ±0.25 kept as a floor; measured worst |z| = 2.06, pooled χ² = 16.0 on 19 dof. **Distribution shape FAIL — `ERR-030-034`, the surviving half of roadmap risk row 1:** the engine is over-dispersed at **z = +5.40** and produces far fewer draws than Poisson (19.2% vs 26.8%), and the two findings are **substantially independent** — the draw deficit's mechanism is NOT established and is not expressible by any mixed-Poisson consistent with the measured home/away correlation. Successor **KD-7a (NB2)** is pre-decided, specified and **deliberately NOT adopted**, on four measured gates. The corpus is committed, so a re-fit against a new family costs seconds. **Also corrected in passing:** the "3.09 goals/match" figure was a *calibration-grid* mean read as if it were a league — the football-comparable numbers are **2.70 ± 0.13** (balanced fixtures) and **2.93 ± 0.15** league-weighted, so the engine has **not** overshot football's goal rate and no `[GT]` was moved. *Full narrative: `docs/tracking/landing-history.md` §1. Owning record: `open-issues.md`.*

- **Football-judgment proxy review — 29 itemized findings open across **19** specs (32 until batch 1 landed Aug 22, 2026); **21 workable today**; the §6 doctrine governs every fix.** The review (`docs/tracking/football-judgment-proxy-review.md`) swept all 53 APPROVED specs for continuous football judgments collapsed into thresholds or bare geometry. **Landed:** `ERR-008-020` (template), `ERR-008-019` (long-shot cliff), and the `ERR-008-021`/`ERR-008-022`/`ERR-008-023` shot-lane chain — plus **batch 1 of the workable queue (Aug 22, 2026)**, spec + code together per §6.3: `ERR-028-020` (age-band growth ramp), `ERR-028-021` (per-player retirement day), `ERR-041-020` (the missing age term in #41's risk assembly). An adversarial-review round over that landing then found and fixed three more Highs (`ERR-028-022`, `ERR-028-023`, `ERR-041-021`). **A second review round (Aug 24) ran only partially** — two of its four lenses (arithmetic, mutation) died on a session limit before producing a finding, so the loop is not yet converged; what it did find corrected two stale claims left standing inside `spec-error-log.md` itself. **Next per §6.3.1:** batch 2 (keeper), pending a fresh post-batch measurement. Also carried: PR #305's unlanded AR-1 H-1 (single-goalkeeper-candidate selection for the P3 exemption) is recorded as real, follow-up-worthy work. *Full narrative: `docs/tracking/landing-history.md` §2 (frozen at the pre-batch-1 snapshot). Owning record: `open-issues.md`.*

- **#28 Player Progression — T1 + T2a LANDED August 8, 2026 (roadmap D1, part one).** `ERR-029-006` CLOSED, #30's KD-2 slot 1 is LIVE, and **the career roster has moved off the world seed**. The load-bearing decision is **KD-4**: `Squad` is immutable and `League` is seed-rebuilt at load, so a player's evolving attributes had nowhere to live and nowhere to persist — #28's block is now the serialized roster and `ProgressionSquads` the single provider every consumer reads through, which retires roadmap A3's property that a career is reopenable from the world seed alone. `SEASON_SAVE_FORMAT_VERSION` **4 → 5**; no draw site, so no stream registration and no digest/schema question. Four ERRs filed and resolved in the same commit (**-003** new-game PA has no derivation and a 0 default makes the daily step a silent no-op; **-004** the save block identified itself by RNG domain tag — the ERR-029-005 MUST arriving in a third spec; **-005** no per-day cursor against a fixture day that runs its slots twice, i.e. a silent ~11% growth-rate error; **ERR-030-030** five stale null-seam sites). **REMAINDER:** the season boundary (retiree removal + 1:1 regen) and with it the `player-progression.regen` stream, plus T3's deep curve. *Full narrative: `docs/tracking/landing-history.md` §4. Owning record: `open-issues.md`.*

- **Match-engine wiring backlog — W1/C1/W2/W4/W5/W6/W7/W12 wired/active; W3 WIRED BUT DORMANT (PR #439; #441 owns Head reachability); W8 B is landed in PR #511; W8 C/W9/W10 remain Class-A work, and the KD-W1 `[GT]` freeze still applies.** Index title refreshed September 23, 2026 at the PR #439 close-out; it previously still described the August state (W1/C1/W2 built-but-disabled, W3–W10 without a production caller). *Full August narrative: `docs/tracking/landing-history.md` §5. Owning records: `match-engine-wiring-backlog.md` v1.32, `open-issues.md`.*

- Testing Strategy #19 FR-TS-043 / ERR-019-003 — auditor implementation present; structural debt disposition, captured approval checks, semantic review and coordinated A3.4 reapproval remain open. *Owning records: `docs/tracking/open-issues.md`, `docs/tracking/ERR-019-001-status.md`, `docs/tracking/a3.4-reapproval-review.md`.*
- Testing Strategy #19 FR-TS-075 / FR-TS-079 / ERR-019-001 — runner/pipeline topology present; certified-host timing/nightly acceptance and coordinated normative/reapproval work remain open. *Owning records: `docs/tracking/open-issues.md`, `docs/tracking/ERR-019-001-status.md`, `docs/tracking/a3.4-reapproval-review.md`.*
- Spec #20 KD-4 still declares Stage 0 verification manual-only and static-analysis tooling "not required", against a tree carrying live blocking checks; modernization deferred out of A3.1b and owed at A3.4. *Owning record: `open-issues.md`.*
- Branding-only spec edits have no exemption from root `CLAUDE.md`'s "append a version-history row to every modified spec file" rule; the System XI rename (PR #359) landed 59 spec files — 47 of them carrying a Version History section — with zero rows. RECORDED, NOT FIXED; owner decision owed. *Owning record: `open-issues.md`.*
- #44 Discipline & Suspensions — C1/C2 LANDED August 13, 2026 (`src/discipline/` is the 35th production assembly, suspensions live end to end); REMAINDER: T3, the #30-owned quick-sim card synthesis. *Owning record: `open-issues.md`.*
- Depleted-squad cover — `ERR-044-003` stage 1 LANDED August 15, 2026; stages 2 and 3 are both blocked, on #42 having a `src/` assembly and on widening the packed `PlayerId` space. *Owning record: `open-issues.md`.*
- DisciplineConfig restructure — DEFERRED by owner (Fable escalation) ruling, August 16, 2026, from the #44 adversarial-review rounds 8–9 M2 finding. *Owning record: `open-issues.md`.*
- `EnvironmentFingerprint.floatModelHash` — hasher, §4.8.3 Mono mapping and the §4.8.2 MXCSR gate all LANDED; see the owning entry for the remainder. *Owning record: `open-issues.md`.*
- Conversion at contact — the CLAIM defect FIXED (ERR-011-008, §5.Z.23); REMAINDER: the `pointQuality` lottery is blocked on a design decision (measured: the geometry-aware form collapses catches to zero and no `[GT]` in range recovers them) — **PARKED August 4, 2026: the keeper rush trigger (wiring backlog W1) changes the contact geometry the decision turns on** — and parry placement is unfixed but currently costless
- Close-chance creation — the DRIBBLE-direction defect FIXED (ERR-008-018, §5.Z.24: the average final-third dribble pointed AWAY from goal); REMAINDER: the funnel itself did not move — the ball still enters the box on 5% of final-third episodes, and the bound is now localized to #8 §3.1.3 generating PASS candidates only at a teammate's CURRENT POSITION, so the tree cannot pass to a place. **Amended Aug 17, 2026:** the Acceptance-3 regression blamed on the -021/-022/-023 shot-lane chain is REFUTED by bisect (chain effect −0.027 ± 0.039, t = −0.70; the −0.119 that drove the rebaseline is the 4.6th percentile of its own two-seed estimator) — the historical `sim_match_engine_close_chance` failure was attributable to C1 / `ERR-012-011`, while the September 20 owner decision retires the held-red exception after current exact evidence passes the unchanged floors; KD-W1 still has nothing to pull back on the shot lane (`close-chance-creation-design.md` §11 / v2.4)
- Foul/card rate — the "~7 red cards per 9 minutes" figure this index carried for months is STALE (resolved July 2026); the live entry records the re-measurement it prompted and the real drift that found. *Owning record: `open-issues.md`.*
- Goalkeeper Mechanics (#11) / Heading Mechanics (#10) engine integration — Phase 1 (opt-in) LANDED; the GK/Heading attribute projections now have a live consumer — REMAINDER: AGENT_BALL duel fan-out now WIRED BUT DORMANT via W3 / PR #439 (no production Head participant — #441), DT-emitted HEADER (ordinal 8 → composure-noise rebaseline), attribute-modulated save commit
- Advanced positional behaviors + game-model/AI-manager tactics — design supplements OPENED (candidate specs #23–#26) — all four promoted to specs and landed; REMAINDER: #26 §9.2 own-`[GT]` balance review
- Living World (#22) season/world loop — slices 1–7 LANDED (incl. the KD-10 season composition root + the InteractionTextGenerator wired into it + deep-memory auto-cite + the opt-in arc-trigger evaluator / `world.arcs` sub-stream); upstream-gated services open
- UI / Client Framework (#38) — T0 substrate LANDED; Wave-7 screens + the UGUI binding remain open.
- UX planning package (`docs/design/ux-high-level-plan.md` **v1.4** + `ux-detailed-plan.md` **v1.9**) — converged and routed from root `CLAUDE.md`; **F0 closed September 6, 2026 and F1 may begin** — corrected the same day from "F1 blocked on owner acceptance while PR #362 is draft", which the plan's own text contradicts: tracking close-out was F1's only prerequisite. Owner acceptance gates UX *production* from S0-C onward, not the F1 audit. **F1 and F2 complete September 7, 2026** (`ux-baseline-evidence.md` v0.3, `ux-experience-architecture.md` v0.1); F3 next. F2's finding is a client dependency, not a UX one: a career shell cannot reuse `Pop()` to return from Post-Match, because `NavigationShell.Pop()` asserts nothing about its destination and `ReturnToMainMenu()` lands correctly today only by stack-root accident. **F3 complete September 7, 2026** (`ux-shared-system.md` v0.3 at that milestone; current artifact v0.4 after the status-authority correction, the shared S0/S1 interaction system); F4 was next at that date, and the plan's header is re-derived at v1.3 after v1.2 left it stating v1.1. F3's claims were verified: `src/ui-framework/` has no focus/keyboard model, `SPEC_INDEX.md` titles #49 a *seam + template-contract slice*, and `src/` has no `Audio*` symbol, so #51 has no consumer. **September 9, 2026 — the high-level plan is corrected to v1.2 before merge:** its §8 F1 effort band still read 1–2 working days against the detailed plan's 3–4, because §8 duplicated the bands rather than citing §10.2; it now names the detailed plan as the authority it mirrors, and all twelve rows were compared — F1 was the only one that differed. **Owner acceptance of the package remains the one item owed before PR #362 merges.** **September 9, 2026 — ACCEPTED BY THE PROJECT OWNER**, discharging the one condition open on this workstream since F0 and the last item owed before PR #362 merges. UX production from S0-C onward is authorized; **F4 is still the next work package**. New §17 of the execution authority bounds the decision: no Gate A–J is passed by it, Gate G still binds at two independent participants, S0 Gate J still needs B8/B9b/B10 host evidence, the §10.1 role owner and Gate-G participants remain F4 outputs, §8.1's `FUTURE-BLOCKED` S2 rows are unmoved, and the career-return navigation move is still the client workstream's. The open issue is amended, not archived — F4 through S1 are unstarted. **September 11, 2026 — F4/privacy revision:** Anton Zymin is the accountable UX owner; participant names/contact details are intentionally omitted in favor of stable anonymous slots and privacy-safe attestations. The v1.5 branch separately moves confirmation of participant availability from F4 exit to pre-Gate-F; that is a deliberate timing relaxation, not a consequence of anonymity. Two distinct real participants remain mandatory before Gate G can pass, and P5b remains gated on S0 Gate I. **September 21, 2026 — S0 Gate A completed in `ux-s0-pm1-journey.md` v0.4; Gate B is next.** **September 28, 2026 — S0 Gate B completed (owner-confirmed September 28, 2026) in `ux-s0-pm1-journey.md` v0.5 §7 (Formation found to have no simulation consumer; S0's pre-match choice is Mentality); Gate C is next.** Current phase is not otherwise duplicated here; see `ux-detailed-plan.md` and `open-issues.md`. *Owning record: `open-issues.md`.*
  **The governance question the August 7, 2026 P5a landing surfaced — where the four screens'
  `ScreenId` catalogue and navigation graph live — was RESOLVED by owner decision later the same day
  and LANDED as `src/client-app/`** (`TacticalDirector.ClientApp`, references only `ui-framework`;
  roadmap B9c, `interactive-unity-client-design.md` v0.17). The `match-engine` composition-root
  precedent carried it: FR-UI-010 makes a concrete screen set composition, not framework, and
  composition lives above what it wires; `match-client-unity` was rejected as gate-invisible (§12
  rule 1). Roadmap §6 item 2's C3 management screens inherit the same home by precedent. What
  remains open of #38 is unchanged: the Wave-7 screens (each gated on its data spec having `src/`)
  and the UGUI binding
- **Presentation layer — the minimal match viewer landed; the interactive Unity client's host-free phases are ALL complete, and what is left is host verification rather than unwritten code.** Complete head-lessly: **P0/P2** (July 24), **P1/P3** (July 27), **the head-less half of P6** (August 3 — `MatchSession.TickOnce/CaptureSave/RestoreFrom` + `TickStampedCommandReplay`, meeting PM-1's determinism exit criterion), **P4a** the render model (August 3) and **P5a** the shell's decisions (August 7). P4 and P5 were each split on the standing **keep-logic-out-of-`MonoBehaviour`s** rule: every decision lives in gate-compiled `match-client-core`/`ui-framework`, the Unity types only assign transforms and forward input, and extending the CI shim to fake `MonoBehaviour`/`GameObject` is **explicitly refused** (a lifecycle-free stand-in lets a dead render loop report green — ERR-030-014 one layer up). **P4b's Unity binding landed as code August 15, 2026** (`src/match-client-unity/MatchClientBehaviour.cs`) and is now **partially host-verified**: pinned-editor compilation succeeded September 12 and the tracked scene booted/rendered in Play mode September 13. **REMAINDER: P5b's UGUI shell and the on-host half of P4b/P6** — click-to-command through a screen and the cert-host FR-PO-052-class render-loop/performance capture remain open; the tracked scene-boot/render smoke itself is no longer missing. All need the pinned host; the host block itself cleared July 19, 2026. **ESCALATED August 3, 2026 — the owner reversed roadmap B6: the product ships this Unity client, not the web-hosted viewer**, so P4/P5 are the critical path and a cert-host run is budgeted *per landing*, not once at the end. P5b's one open layering decision was resolved August 7 by landing `src/client-app/`. *Full narrative: `docs/tracking/landing-history.md` §15. Owning record: `open-issues.md`.*

- Approval tags — NOT "created locally, awaiting push": the eight original tag objects were verified gone on August 17, 2026 and re-created locally that session, and they do not survive the container; the tag-push 403 is still live. *Owning record: `open-issues.md`.*
