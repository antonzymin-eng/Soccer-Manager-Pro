# Code Standards & Style Guide Specification #20 — Section 3: Technical Specification

**File:** `docs/specs/code-standards/section-3.md`
**Purpose:** Rule mechanics for all FR-CS-### groups. Provides the "how the rule is
applied" detail — code shapes, exception lists, worked examples, cross-references.
FR definitions (rule statements and conformance levels) live in §2.2; this section
does not restate them. Appendix D is the single source of truth for banned/required
API symbol lists; §3.3 and §3.4 cite it by category name only.

**Created:** May 7, 2026
**Modified:** December 24, 2026
**Version:** 1.24
**Status:** AMENDMENT DRAFT (A3.1a; approved v1.8 baseline remains in force)
**Specification Number:** 20 of 20 (Stage 0 — Physics Foundation)
**Authoring spec:** `outline-detailed.md` v1.3, §SECTION 3
**Amendment plan:** `docs/planning/project-architecture-governance-integration-plan.md`
v0.35, §6; A3.1a
**Subsection target lengths:** §3.1 ~150 lines · §3.2 ~120 lines · §3.3 ~100 lines ·
§3.4 ~120 lines · §3.5 ~420 lines after A3.1a · §3.6 ~90 lines · §3.7 ~30 lines ·
§3.8 ~10 lines · §3.9 ~60 lines · §3.10 ~10 lines

---

## Table of Contents

- [3.1 C# Style Rules (FR-CS-001 … FR-CS-015)](#31-c-style-rules-fr-cs-001--fr-cs-015)
- [3.2 Constant Declaration & Tagging (FR-CS-016 … FR-CS-025)](#32-constant-declaration--tagging-fr-cs-016--fr-cs-025)
- [3.3 Allocation Discipline (FR-CS-026 … FR-CS-035)](#33-allocation-discipline-fr-cs-026--fr-cs-035)
- [3.4 Determinism in Code (FR-CS-036 … FR-CS-045)](#34-determinism-in-code-fr-cs-036--fr-cs-045)
- [3.5 Dependency Direction & Interface Design (FR-CS-046 … FR-CS-055; FR-CS-074 … FR-CS-081)](#35-dependency-direction--interface-design-fr-cs-046--fr-cs-055-fr-cs-074--fr-cs-081)
- [3.6 Documentation Conventions (FR-CS-056 … FR-CS-065)](#36-documentation-conventions-fr-cs-056--fr-cs-065)
- [3.7 Numeric Type Discipline (FR-CS-071 … FR-CS-073)](#37-numeric-type-discipline-fr-cs-071--fr-cs-073)
- [3.8 Worked Examples Index](#38-worked-examples-index)
- [3.9 Edge Cases (Rule-Application Carve-Outs)](#39-edge-cases-rule-application-carve-outs)
- [3.10 Constants Catalogue](#310-constants-catalogue)
- [3.11 Version History](#311-version-history)

---

## 3.1 C# Style Rules (FR-CS-001 … FR-CS-015)

*Implements:* FR-CS-001–015. See §2.2.1 for rule statements and conformance levels.

---

### 3.1.1 Naming

Four naming contexts cover all identifiers in the codebase. Hungarian notation and
any other prefix/suffix scheme not listed here is prohibited by implication.

| Context | Convention | Example |
|---|---|---|
| Types (class, struct, enum, delegate, interface, record) | PascalCase | `BallState`, `IEventBus`, `ContactZone` |
| Methods, properties, events | PascalCase | `ApplyKick`, `CurrentSpeed`, `OnBounce` |
| Local variables and parameters | camelCase | `deltaTime`, `agentId`, `spinVector` |
| Private instance fields | `_camelCase` | `_clock`, `_updateMarker`, `_agentCount` |
| Constants with tag `[FIXED]` | `ALL_CAPS` | `BALL_RADIUS`, `DRAG_COEFFICIENT` |
| Constants with any other tag | PascalCase | `MaxSubsteps`, `TerminalVelocity` |

**Anti-example — Hungarian notation (prohibited):**

```csharp
// VIOLATION — FR-CS-001/002: Hungarian prefix adds type-noise with no value in a
// strongly-typed language. Rename to remove the type prefix.
float fBallRadius = 0.11f;    // 'f' prefix
int   nAgentCount = 22;        // 'n' prefix
bool  bIsGrounded  = true;     // 'b' prefix
```

**Compliant naming:**

```csharp
// COMPLIANT — FR-CS-001/002
float ballRadius  = 0.11f;
int   agentCount  = 22;
bool  isGrounded  = true;
```

---

### 3.1.2 File Layout

Each `.cs` file contains exactly one public type (FR-CS-005). The filename matches
the type name exactly, including case. Files containing only a `static class` of
constants follow the same rule (`BallPhysicsConstants.cs` for
`public static class BallPhysicsConstants`).

**`using` ordering** (FR-CS-006): System namespaces first, Unity namespaces second,
project namespaces third. Each group separated by one blank line. Alphabetical within
each group is RECOMMENDED but not enforced.

```csharp
// COMPLIANT — FR-CS-006: using order
using System;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.Profiling;

using TacticalDirector.BallPhysics;
using TacticalDirector.Shared;
```

**Namespace rule** (FR-CS-007): The declared namespace matches the folder path from
`src/` root — one namespace per assembly (§4.3 flat-namespace rule). A file in
`src/ball-physics/` declares `namespace TacticalDirector.BallPhysics`. Sub-folders
within the same assembly do *not* introduce sub-namespaces.

**Partial classes:** Unity-generated partial classes (e.g., MonoBehaviour inspector
scaffolding) are permitted. Developer-authored partial classes that span logical
concerns are prohibited. A partial class is only allowed when both parts are
generated artefacts or when the Unity editor requires it.

---

### 3.1.3 Language Version and Feature Gating

**Language version pin** (FR-CS-008; `ERR-020-008`): the certified Stage 0 host is
Unity **6000.4.9f1**. FR-CS-008 is active with a **C# 9.0 working ceiling**. Production
code **MUST** stay within that ceiling even if a supplemental compiler accepts newer
syntax. The governing Unity editor compile decides compatibility. The synthetic Linux
projects independently set `<LangVersion>9.0</LangVersion>`; that setting is not a
measurement of Unity's compiler arguments.

**D5 closed December 4, 2026.** A clean compile in the pinned editor passes
`-langversion:9.0` in every compiler response file: all 75 project assemblies and the 52
Unity/package assemblies, with no project override. The evidence is
`docs/tracking/evidence/host-d5-langversion-cd0d41d1-20261204/`, cited in the `certification-platform.md`
language row, and the Platform Certification owner signed off. The host argument
therefore equals the working ceiling. Raising the ceiling needs a new host measurement and
sign-off; documentation or a Linux result alone is not enough.

The Linux gate excludes `TacticalDirector.MatchClientUnity`
(`src/match-client-unity/`, `SHIM_EXCLUDED_ASMDEFS`). The same working ceiling and
mandatory §5.4.1 item 8 review apply to it; the governing Unity compile must include it.

**C# 9.0 is a ceiling, not a blanket feature guarantee.** The pinned editor compile
decides which features are usable. `init` accessors, including properties generated by
positional records, require `System.Runtime.CompilerServices.IsExternalInit`; no such
compatibility type exists in the repository. This prerequisite does not impose a blanket
ban on plain non-positional record classes that use no `init` accessors. FR-CS-009 still
limits records to DTOs, and their use must compile in the pinned editor.

**Allowed/project-gated features** (FR-CS-009), subject to the working ceiling and
the pinned Unity editor's supported subset:

| Feature | Condition |
|---|---|
| Records | DTOs only. Positional records and `init` accessors require `IsExternalInit` compatibility support; plain record classes without `init` are not blocked by that prerequisite. Pinned Unity compilation remains required. |
| Pattern matching (`is`, `switch` expressions) | C# 9.0 forms supported by the pinned Unity editor only. |
| Expression-bodied members (`=>`) | Simple single-expression members only; not for multi-step logic. |
| `readonly struct` | Strongly preferred for all immutable value types. |
| Default interface methods | Permitted only where the pinned Unity editor supports them and subject to §3.5 interface rules. |
| File-scoped namespaces | **Prohibited** — C# 10 feature; outside the working ceiling. |
| `required` members | **Prohibited** — C# 11 feature; outside the working ceiling. |
| Primary constructors | **Prohibited** — C# 12 feature; outside the working ceiling. |

**Banned in game-logic code** (FR-CS-010):

| Feature | Reason |
|---|---|
| `dynamic` | Bypasses compile-time type safety; introduces non-deterministic dispatch paths. See Appendix D `det-banned`. |
| `async`/`await` for game-state work | Breaks deterministic tick ordering; Task continuations run on unpredictable frames. |
| `unsafe` without sign-off | Pointer arithmetic requires explicit lead-developer sign-off recorded in the PR description. |

---

### 3.1.4 Whitespace and Braces

These decisions are recorded once here and listed as permanent exclusions in §7.4 to
prevent relitigation.

- **Indentation:** 4 spaces. Tabs are prohibited (FR-CS-011). This is enforced by
  `.editorconfig` at the Stage 0+1 transition (§5.2).
- **Brace style:** Allman — opening brace on its own line (FR-CS-012).
- **`var` usage** (FR-CS-013): permitted when the type is unambiguously clear from the
  RHS. `var state = new BallState()` is clear; `var result = Compute()` is not.

```csharp
// COMPLIANT — FR-CS-011/012: 4-space indent, Allman braces
public void Update(ref BallState state)
{
    if (state.IsGrounded)
    {
        ApplyFriction(ref state);
    }
}

// VIOLATION — K&R brace style (not Allman)
public void Update(ref BallState state) {   // opening brace on same line
    if (state.IsGrounded) {
        ApplyFriction(ref state);
    }
}
```

---

### 3.1.5 Access Modifiers

Every type, method, property, field, and event declaration **MUST** carry an explicit
access modifier (FR-CS-014). Relying on C#'s implicit `private` for fields or implicit
`internal` for types is prohibited.

`internal` is permitted only for types whose consumers are all within the same assembly.
It **MUST NOT** be used to expose types to other assemblies (FR-CS-015); cross-assembly
surface must be `public` and declared via `.asmdef` references (FR-CS-055).

```csharp
// COMPLIANT — FR-CS-014: explicit on every declaration
public sealed class BallStateSystem
{
    private readonly MatchClock _clock;
    private static readonly ProfilerMarker s_marker = …;

    public BallStateSystem(MatchClock clock) { … }
    public void Update(ref BallState state) { … }
    private static void ApplyDrag(ref BallState state, float dt) { … }
}

// VIOLATION — implicit private (no access modifier on field and method)
sealed class BallStateSystem           // implicit internal on the type
{
    readonly MatchClock _clock;        // implicit private on field
    static void ApplyDrag(…) { … }    // implicit private on method
}
```

---

## 3.2 Constant Declaration & Tagging (FR-CS-016 … FR-CS-025)

*Implements:* FR-CS-016–025. See §2.2.2 for rule statements and conformance levels.

---

### 3.2.1 Citation — Constant Tag Definitions

The following table is **owned by root `CLAUDE.md` — "Constant Tags"**. It is
reproduced here verbatim as a citation for code-author convenience. This subsection
does not redefine or extend the tag vocabulary; it only applies it at code level.
If a discrepancy exists between this table and root `CLAUDE.md`, root `CLAUDE.md`
is authoritative.

| Tag | Meaning | Rule |
|---|---|---|
| `[GT]` | Gameplay-Tuned | Designer sets value; must live in tunable config |
| `[EST]` | Estimated | Placeholder; must be validated before implementation |
| `[FIXED]` | Fixed / physical law | Derived from physics; never tune |
| `[DERIVED]` | Derived from other constants | Formula must be documented; never set independently |
| `[CROSS]` | Cross-spec constant | Defined in another approved spec; consumed read-only here; never set independently in this spec. Citation must name the authoritative spec and section. Use `[CROSS]` only when the value is copied verbatim without modification — if a formula transforms it, tag the result `[DERIVED]`. |
| `[CROSS-PENDING]` | Cross-spec constant blocked on an upstream `IN PROGRESS` spec | Used when a spec consumes a constant that will be `[CROSS]` once the upstream authority spec reaches `APPROVED`, but the numeric value is not yet allocated. Citation must name the authoritative spec, section, and the `spec-error-log.md` back-prop ID tracking the allocation. Promoted to `[CROSS]` atomically with upstream approval. Use sparingly — every `[CROSS-PENDING]` tag is an outstanding cross-spec dependency that gates the consuming spec's own `APPROVED` transition. |

*(Source: root `CLAUDE.md` — "Constant Tags", retrieved May 7, 2026; the `[CROSS-PENDING]`
row re-retrieved verbatim August 18, 2026 — round-6 finding H6, filed as `ERR-020-006`:
the root table holds SIX tags and this citation had reproduced five, so every constant
carrying the tag was formally outside FR-CS-017's closed enumeration — a MUST-level
violation of an APPROVED spec — while the tag stood at **218** occurrences under
`docs/specs/` immediately BEFORE this fix (`git grep -c 'CROSS-PENDING' 9b841d1^ --
docs/specs | awk -F: '{s+=$NF} END {print s}'`, re-verified August 18, 2026; the plain
`grep -rn 'CROSS-PENDING' docs/specs/ | wc -l` no longer returns 218 — later same-day
passes, this one included, keep adding citations of the tag itself and the count keeps
climbing, so a live command is not stable proof of a historical figure) and the
`.github/workflows/ci.yml` tag lint accepted it throughout.
§9.4 re-approval trigger 1 required this table to track any root-table tag addition and
was not honoured when the tag was added on August 10, 2026; the table update landed with
this fix, but the trigger's FULL mandate — re-verification of every §9.1/§9.2 checklist
item — was not actually run until round-7 finding M2 (August 18, 2026, later; see
`section-9-approval-checklist.md` §9.4's re-verification record), which is when the
trigger was genuinely honoured.)*

---

### 3.2.2 Code-Level Binding Rule

Every constant in implementation code **MUST** appear in a constants catalogue file
(FR-CS-016). The rule has two components:

1. **Location:** The constant is declared in `<SpecName>Constants.cs` or
   `ProjectConstants.cs` (§4.2). It is not declared inline in formula, system, or
   struct files.
2. **Tag in XML doc comment:** The constant's CLAUDE.md tag appears in the XML doc
   comment immediately preceding the `const` or `static readonly` declaration
   (FR-CS-017). The tag is part of the doc comment, not a separate inline comment.

```csharp
// COMPLIANT — FR-CS-016, FR-CS-017: constant in catalogue; tag in XML doc comment
/// <summary>[FIXED] Ball radius in metres. Ball Physics Spec #1 §2.1.</summary>
public const float BALL_RADIUS = 0.11f;

// VIOLATION — FR-CS-016: constant declared in formula code, not catalogue
public void ApplyGravity(ref BallState state, float dt)
{
    const float gravity = 9.81f;   // must be in BallPhysicsConstants.cs
    state.Velocity.z -= gravity * dt;
}
```

---

### 3.2.3 Tag → C# Storage Class Mapping

| Tag | C# storage class | Naming | XML doc requirement | Notes |
|---|---|---|---|---|
| `[FIXED]` | `public const` | `ALL_CAPS` | Tag + spec section | Compile-time literal; inlined by compiler (FR-CS-018) |
| `[GT]` | `public static readonly` | PascalCase | Tag + config-key reference | Loaded from tunable config at boot; not a `const` (FR-CS-019) |
| `[EST]` | `public static readonly` | PascalCase | Tag + validation requirement | `// TODO: validate` on declaration line; `spec-error-log.md` entry required (FR-CS-020) |
| `[DERIVED]` | `public static readonly` | PascalCase | Tag + formula + source constants | Formula derivation cited in summary; never set independently (FR-CS-021) |
| `[CROSS]` | `public static readonly` | PascalCase (see const-mirror carve-out) | Tag + authoritative spec & section | Mirror of source-of-truth; never modified here (FR-CS-022). Const-mirror carve-out below |
| `[CROSS-PENDING]` | `public static readonly` | PascalCase | Tag + authoritative spec & section + the `spec-error-log.md` back-prop ID tracking the allocation | Transitional pre-state of `[CROSS]`: the upstream value is not yet allocated, so the tag normally lives in the consuming SPEC rather than in code; a code-level declaration follows `[CROSS]`'s storage class and is re-tagged `[CROSS]` atomically with upstream approval (root `CLAUDE.md` — "Constant Tags"; FR-CS-017) |

Per-tag region ordering within a catalogue file (§4.2; round-7 finding M5 — FR-CS-025
governs catalogue file NAMING only, not per-tag region ordering, so the authority cited
here is §4.2 directly rather than that FR):
`[FIXED]` → `[DERIVED]` → `[CROSS]` → `[CROSS-PENDING]` → `[GT]` → `[EST]`

Rationale: most-immutable to most-mutable. `[FIXED]` constants never change; `[EST]`
constants are placeholders. Readers scanning a catalogue file encounter the stable
values first. See Appendix C §C.1 for a complete worked example. (`[CROSS-PENDING]`
sits directly after the `[CROSS]` region it promotes into, so a promotion is a
one-region move; Appendix C's exemplar predates the tag and demonstrates the other
five.)

**Const-mirror carve-out (extends ERR-020-004; added August 18, 2026, round-6 finding
H7, filed as `ERR-020-007`).** A `[CROSS]` mirror whose initializer is a compile-time constant expression
referencing the owning catalogue's own `public const` (or enum-member) declaration —
e.g. `public const byte CardKindYellow = EventSystemConstants.CARD_KIND_YELLOW;` —
**MAY** be declared `public const` instead of `public static readonly`. Reasoning: the
`static readonly` default exists so a mirror can bind to a runtime-initialized source
and to signal "not a locally-owned literal"; when the source is itself a compile-time
constant and the mirror's initializer *is* the source symbol, the compiler enforces
value identity on every build of the tree, so the divergence risk the default guards
against cannot arise — and only a `const` mirror stays usable where the language
requires a constant expression (`switch` labels, attribute arguments, other `const`
initializers), which is what pushed the live tree to this shape (19 such declarations
across `discipline`, `match-engine`, `match-analytics`, and `player-progression` on
August 18, 2026). Two bounds. (1) A **literal-initialized** mirror never qualifies:
with no source symbol in the initializer there is nothing for the compiler to enforce,
so it keeps the `public static readonly` default — the `// TODO: mirror from
ProjectConstants` tick-rate declarations are the standing example and remain
non-conformant under this carve-out exactly as before it. (2) Naming: a qualifying
`const` mirror **MAY** keep the `[CROSS]` PascalCase default, **or** carry an `ALL_CAPS`
identifier consistent with the owning catalogue's `[FIXED]` convention — both forms are
live in the tree; PascalCase keeps the mirror visually consistent with its `[CROSS]`
siblings, while `ALL_CAPS` keeps it consistent with the `[FIXED]` block it sits beside.
The `ALL_CAPS` arm deliberately does **not** require the source identifier *unchanged*:
of the nine `ALL_CAPS` mirrors measured on August 18, 2026, only three reuse the source
name (`TEAM_COUNT`, `ATTRIBUTE_MIN`, `ATTRIBUTE_MAX`); the other six rename to
disambiguate at the destination — `MatchAnalyticsConstants.PITCH_LENGTH_M`,
`PITCH_WIDTH_M` and `GOAL_WIDTH_M` add the unit suffix their `BallPhysicsConstants.Pitch`
sources lack, and `RESTART_KIND_THROW_IN`/`_GOAL_KICK`/`_CORNER` mirror `RestartType`
enum members, whose source identifiers are not `ALL_CAPS` at all and so could not be
reused unchanged even in principle. An "unchanged identifier" rule would leave those six
non-conformant while the carve-out's own evidence counted them as conforming. §4.2's
owning-catalogue carve-out cites a conforming example.

---

### 3.2.4 Magic-Number Prohibition

Any unqualified numeric literal in formula, system, or struct code is a magic number
and a FR-CS-023 violation. The fix is always the same: move the value into the
appropriate constants catalogue with the correct tag.

**Violation and compliant refactor:**

```csharp
// VIOLATION — FR-CS-023: three magic numbers
public void ApplyGravity(ref BallState state, float dt)
{
    state.Velocity.z -= 9.81f * dt;          // magic: gravitational acceleration
    if (state.Velocity.z < -35.0f)            // magic: terminal velocity cap
        state.Velocity.z = -35.0f;
}

// COMPLIANT — FR-CS-016/023: named constants from BallPhysicsConstants
public void ApplyGravity(ref BallState state, float dt)
{
    state.Velocity.z -= BallPhysicsConstants.GRAVITY * dt;
    if (state.Velocity.z < -BallPhysicsConstants.TERMINAL_VELOCITY)
        state.Velocity.z = -BallPhysicsConstants.TERMINAL_VELOCITY;
}
```

**Permitted literal exceptions** (FR-CS-024):

| Literal | Permitted context | Rationale |
|---|---|---|
| `0`, `1` | Loop-control bounds (`for (int i = 0; i < n; i++)`) | Universal loop idiom; extracting to a constant adds no clarity |
| `array.Length` | Array-length-of-self comparisons | Structural, not domain-specific |
| Expected values in unit-test assertions | `Assert.AreEqual(3, result.Count)` | Test fixture context; test values are not formula constants |
| Bit-pattern literals (e.g., `0xFFFFFFFFFFFFFFFF`) | Determinism scaffolding only | Must be annotated with `// §3.4` |

---

## 3.3 Allocation Discipline (FR-CS-026 … FR-CS-035)

*Implements:* FR-CS-026–035. See §2.2.3 for rule statements and conformance levels.
For the authoritative symbol list of prohibited constructs see Appendix D category
**"alloc-hot-path"**. This section provides mechanics only; it does not reproduce the
Appendix D symbol list.

---

### 3.3.1 Game-Loop Zero-Allocation Rule

Any method on the 60 Hz physics/render update path — directly or transitively called
by the physics or render loop entry point — must produce zero managed-memory
allocations per invocation (FR-CS-026, FR-CS-066). The budget source is
`docs/planning/development-best-practices.md`.

"Managed-memory allocation" means any operation that causes the .NET garbage collector
to allocate from the managed heap: `new` class-type expressions, boxing, closures,
LINQ chains, and all constructs listed in Appendix D category "alloc-hot-path".

The zero-allocation budget is verified at Stage 0 by code review and at Stage 1+ by a
profiler-based allocation test (§5.2, §5.6).

---

### 3.3.2 Banned Constructs in Hot-Path Code

The full list of prohibited constructs is in Appendix D category **"alloc-hot-path"**
(FR-CS-027–034). The following categories summarise the types of construct that are
banned; consult Appendix D for the specific symbols and class/method names that apply
at Stage 1 to `BannedSymbols.txt`.

- **Boxing** — value type cast to `object` or to a non-`struct` interface.
- **LINQ-to-objects** — any `System.Linq` fluent chain that returns `IEnumerable<T>`
  or materialises a new collection.
- **`params` arrays** — a declaration-site ban; callers cannot opt out.
- **String formatting** — `string.Format`, `$"…"` interpolation, and `+` concatenation
  with non-constant operands.
- **Closures** — any lambda or anonymous method that captures a local variable.
- **Non-`struct` enumerators** — `foreach` over `List<T>`, `Dictionary<K,V>`, etc.
- **Reflection** — `System.Reflection` APIs.

---

### 3.3.3 Required Allocation-Free Patterns

When a game-loop method needs to pass state across a call boundary, produce a result,
or communicate an event, the following patterns **MUST** replace allocating equivalents
(FR-CS-033). See also Appendix D category **"det-required-patterns"**.

**Ref-passed structs** — pass game state by `ref` instead of copying a class instance:

```csharp
// COMPLIANT — FR-CS-033: ref-passed struct; zero allocation on call
public static void ApplyDrag(ref BallState state, float dt)
{
    state.Velocity *= 1.0f - BallPhysicsConstants.DRAG_COEFFICIENT * dt;
}

// VIOLATION — class-based state forces heap allocation or boxing on cast
// public static void ApplyDrag(IBallState state, float dt) { … }
```

Additional required patterns:

| Pattern | When to use |
|---|---|
| Pre-allocated fixed-size buffer | When a method needs a temporary array of bounded size |
| Object pool | For rare-path allocations (e.g., one-time match-start setup) where zero-alloc patterns are impractical |
| Struct-based events | For cross-assembly event dispatch (FR-CS-047, §3.5.2) |
| `stackalloc` | For transient buffers whose size is statically bounded (FR-CS-035) |

---

### 3.3.4 Presentation / Client (Non-Loop) Allocation Budget

Code in the **Presentation and Client tiers** (§3.5.2 tiers 8 and 9), plus the Unity host code outside the gate, is not on the 60 Hz game-loop path. Its allocation budget is
**< 1 MB per frame** (FR-CS-067), sourced from
`docs/planning/development-best-practices.md`. The "alloc-hot-path" bans (§3.3.2)
are relaxed for code in these tiers, except where a method there directly calls
into a game-loop system.

---

### 3.3.5 Verification

At Stage 0: manual code review — the reviewer checks that no banned construct appears
in any method that is transitively called by the physics loop (§5.1).

At Stage 0+1: Unity Profiler allocation track + a custom Unity analyzer (§5.2) flag
allocations in game-state assemblies.

---

## 3.4 Determinism in Code (FR-CS-036 … FR-CS-045)

*Implements:* FR-CS-036–045. See §2.2.4 for rule statements and conformance levels.

---

### 3.4.1 Citation — Root CLAUDE.md Determinism Rules

The determinism rules for this project are **owned by root `CLAUDE.md` — "When
Writing Code"**. The binding rules reproduced here are derived from that source;
if a discrepancy exists, root `CLAUDE.md` is authoritative.

Relevant excerpt (paraphrased for citation; the binding text is in §2.2.4 FR-CS-036–045):

> Deterministic replay is a hard requirement — no `System.Random`, no `DateTime.Now`
> in game logic. SplitMix64 for deterministic RNG. In Python tooling: omit `UL` suffix
> from C# constants; mask all intermediate multiplications with `& 0xFFFFFFFFFFFFFFFF`.
>
> *(root `CLAUDE.md` — "When Writing Code", retrieved May 7, 2026)*

This section binds those rules to enforceable code shapes. It does not restate the
underlying rationale (single-machine determinism via state snapshots, Stage 5+
Fixed64 migration — both owned by root `CLAUDE.md`).

---

### 3.4.2 Banned APIs in Game-Logic Code

The authoritative symbol list is Appendix D category **"det-banned"**
(FR-CS-036–040). This section provides mechanics only.

Any API in the "det-banned" category that appears in a game-state assembly is a
FR-CS-036–040 violation and triggers Mode 1 (Review Block) in §2.3. The benchmark
carve-out in §3.9.5 applies only to files explicitly marked `// benchmark-only` and
excluded from the game-state assembly graph.

The categories of banned API:

- **Non-deterministic RNG** (FR-CS-036) — Appendix D "det-banned".
- **Wall-clock time** (FR-CS-037) — Appendix D "det-banned".
- **Process-unique identifiers** (FR-CS-038) — Appendix D "det-banned".
- **Multithreaded game-state** (FR-CS-039) — Appendix D "det-banned".
- **Hardware-intrinsic FMA** (FR-CS-040) — Appendix D "det-banned"; override
  requires sign-off + platform pin.

---

### 3.4.3 Required APIs and Patterns in Game-Logic Code

The authoritative lists are Appendix D categories **"det-required-apis"** and
**"det-required-patterns"** (FR-CS-041–045).

**Required APIs** (Appendix D §D.3):

| Need | Required API | FR-CS-### |
|---|---|---|
| Random number generation | `SplitMix64` helper | FR-CS-041 |
| Simulation time | `MatchClock` (injected) | FR-CS-042 |
| Trigonometry / math | Project math helper | FR-CS-043 |
| Performance profiling | `ProfilerMarker` | FR-CS-070 |

**Required patterns** (Appendix D §D.4): see §3.4.4 below for the two distinct
64-bit multiplication rules.

---

### 3.4.4 64-Bit Multiplication Semantics

Two separate rules apply in two separate contexts. They must not be conflated.

**Rule A — C# game-logic code (FR-CS-044):**

Where a 64-bit intermediate multiplication appears in a seed or hash chain (e.g., a
SplitMix64 step), the multiplication **MUST** be wrapped in `unchecked { … }`. This
makes the intended 64-bit truncation explicit to the reader and suppresses the C#
checked-context overflow exception that would otherwise fire in debug builds.

```csharp
// COMPLIANT — FR-CS-044: unchecked scope makes truncation explicit
// SplitMix64 step; §3.4.4 C# rule
private static ulong SplitMix64Step(ref ulong state)
{
    unchecked  // §3.4.4: deliberate 64-bit wrap-around; not an overflow bug
    {
        state += 0x9E3779B97F4A7C15UL;
        ulong z = state;
        z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
        z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
        return z ^ (z >> 31);
    }
}
```

**Rule B — Python (or other non-C#) tooling that mirrors C# constants (FR-CS-045):**

Where Python tooling replicates a SplitMix64 step or other hash chain to verify
`[FIXED]` / `[DERIVED]` constants, every intermediate 64-bit multiplication **MUST**
be masked with `& 0xFFFFFFFFFFFFFFFF`. The C# `UL` integer suffix **MUST** be omitted
(Python integers are arbitrary-precision; the suffix has no meaning and causes a
syntax error).

```python
# COMPLIANT — FR-CS-045: mask intermediates; no UL suffix
# SplitMix64 step; §3.4.4 Python rule
def splitmix64_step(state: int) -> tuple[int, int]:
    state = (state + 0x9E3779B97F4A7C15) & 0xFFFFFFFFFFFFFFFF  # no UL suffix
    z = state
    z = ((z ^ (z >> 30)) * 0xBF58476D1CE4E5B9) & 0xFFFFFFFFFFFFFFFF
    z = ((z ^ (z >> 27)) * 0x94D049BB133111EB) & 0xFFFFFFFFFFFFFFFF
    return state, z ^ (z >> 31)
```

These two rules are kept separate so neither infects the other's domain: C# game code
uses `unchecked` (a language scope); Python tooling uses bitwise masking (a runtime
operation). Mixing them — adding `& 0xFFFFFFFFFFFFFFFF` to C# code, or using `unchecked`
in Python — is incorrect and confuses the semantics of each rule.

---

## 3.5 Dependency Direction & Interface Design (FR-CS-046 … FR-CS-055; FR-CS-074 … FR-CS-081)

*Implements:* FR-CS-046–055 and FR-CS-074–081. See §2.2.5 and §2.2.9 for rule
statements and conformance levels.

---

### 3.5.1 Citation — Root CLAUDE.md Interface Principle

The interface design principle for this project is **owned by root `CLAUDE.md` —
"Interface Design Principle"**:

> **Write interfaces only when both sides are specified.** Do not create interfaces
> against unspecified systems. This avoids phantom interface proliferation (ERR-001,
> ERR-004).
>
> *(root `CLAUDE.md` — "Interface Design Principle", retrieved May 7, 2026)*

This subsection does not redefine the principle; it binds it to file-level placement
rules (§3.5.3) and extends it with the tier-order and event-dispatch rules below.

---

### 3.5.2 Tier Order and Dependency Arrows

Assembly references must flow in one direction only (FR-CS-046). The canonical order
is a **ten-tier** order covering every assembly folder in `src/`. Two terms used by
the table are fixed here so every row means the same thing by them: the **gameplay
tiers** are tiers 1–4 — Physics, Configuration, Mechanics and AI, the tiers that
decide what happens on the pitch — and the table *covers* the two
**Infrastructure** assemblies without *ordering* them: their row is out of band
(FR-CS-046b binds them by name), and it must never be folded into the numbered
order:

| Tier | Assemblies | Why this tier |
|---|---|---|
| 0 **Foundation** | `project-constants`, `deterministic-sim`, `event-system` | Referenceable by everything; reference nothing but each other. |
| 1 **Physics** | `ball-physics`, `agent-movement`, `collision-system`, `first-touch`, `pass-mechanics`, `shot-mechanics`, `heading-mechanics`, `goalkeeper-mechanics` | Ball, body and contact. Parameter-driven — no type enums (see root `CLAUDE.md`). |
| 2 **Configuration** | `tactical-instructions` (#21) | May be referenced by Mechanics, AI, Data, Composition, Management, Presentation and Client — everything above; references only `project-constants`. Today's consumers are Mechanics (all four), AI's `decision-tree` (`perception-system` does not reference it), Composition's `match-engine`, and Client's `match-client-core`, `match-client-web`, `ui-framework`, `client-app` and `match-client-unity` (P5b setup/choice binding) — no Data or Management or Presentation assembly references it. A separate tier below Mechanics states that one-way relationship outright rather than burying it in an intra-tier edge; seating it *inside* Mechanics would be legal (`decision-tree` → Mechanics is downward and already exists) but would make the four Mechanics assemblies' dependence on it invisible to the order. **No Physics assembly references it**, so seating it above Physics keeps the physics tier parameter-only. |
| 3 **Mechanics** | `positioning-ai`, `pressing-ai`, `defensive-ai`, `attacking-ai` | Off-ball and on-ball behaviour over the physics primitives. |
| 4 **AI** | `decision-tree`, `perception-system` | Choice and what a player can know. |
| 5 **Data** | `player-database` (#27) | May be referenced by Composition, Management, Presentation and Client — everything above; references only `deterministic-sim`. Today's consumers are Composition's `match-engine`, eight of the ten Management assemblies (`player-progression`, `training-system`, `injuries-medical`, `discipline`, `season-save`, `club-finances`, `transfers`, `human-systems` — not `living-world` or `competition`) and Client's `match-client-core` and `client-app` (P5b admitted fixture) — and by **no gameplay-tier assembly**. Seating it above AI preserves that: the gameplay tiers keep operating on struct parameters, not squad rows. |
| 6 **Composition** | `match-engine` | References all four gameplay tiers plus Data; the only assembly that does. Not a numbered spec — governed by `docs/tracking/match-engine-design.md`. |
| 7 **Management** | `living-world` (#22), `player-progression` (#28), `training-system` (#29), `injuries-medical` (#41), `discipline` (#44), `season-save` (#30), `club-finances` (#40), `transfers` (#31), `competition` (#43), `human-systems` (#33) | Long-horizon state above a single match. |
| 8 **Presentation** | `match-viewer`, `match-analytics` (#37) | Derived from a played match. This tier is what keeps the root `CLAUDE.md` rule that **no sim assembly may reference `match-analytics`** true. |
| 9 **Client** | `match-client-core`, `ui-framework` (#38), `client-app`, `match-client-unity`, `match-client-web`, `localization` (#49), `ui-toolkit` (#38), `ui-toolkit-gallery` | Screens, shells and hosts, including client-facing localization infrastructure. The gallery is an Editor-only host for the UI Toolkit components. |
| — **Infrastructure** | `performance-optimization` (#18), `testing-strategy` (#19) | Out of band: not members of the order, and no tier may reference them at runtime. |

```
  Foundation ──► Physics ──► Configuration ──► Mechanics ──► AI ──► Data
      ──► Composition ──► Management ──► Presentation ──► Client

        ──►  reads "is available to"

        NO upward references permitted (FR-CS-046)
```

Stated the other way round, in the words the root `CLAUDE.md` uses: **AI → Mechanics →
Physics, never the reverse** — an assembly may reference assemblies below it in the
order, never above. The two notations are the same rule; `──►` above points from the
provider to the consumer, the root `CLAUDE.md` arrow points from the consumer to the
provider. Both files label their arrow so the reader never has to reconstruct which
convention is in force.

**P5b consumed dependency update (October 6, 2026).** `match-client-core` now
references Presentation's `match-analytics` for its synchronized session observer
and immutable publication. `client-app` consumes that lifecycle/publication plus
`match-viewer`, `match-engine`, `player-database` and `tactical-instructions` for
its concrete S0 setup and report. Direct test references follow their consumed
contracts. #37's sanctioned-consumer lock names these clients; simulation has no
reference to analytics or client/UI assemblies. This records downward/intra-tier
references without approving the pending #20 governance amendment.

**P5b localized screens dependency update (October 8, 2026).** `client-app` and
`match-client-unity` consume `localization` through `S0TextFormatter` and composition.
The #49 reverse-reference lock admits only those two exact production paths; no
simulation consumer is admitted. `client-app` references `deterministic-sim` directly
for the physics-clock conversion. The Unity skin names `tactical-instructions`
directly for Mentality choices and built-in UGUI's `UnityEngine.UI` assembly. The
tier checker resolves that external assembly only for the exact Unity skin asmdef,
against manifest/lock pin `com.unity.ugui` 2.0.0 and both built-in module dependencies;
resolved package metadata participates in graph evidence. Unknown references and
all existing project direction/cycle rules still fail. Package resolution and
Editor regeneration of the candidate lock remain pinned-host checks.

**A tier is a ceiling, not a licence.** An individual spec may forbid a reference the
tier order permits — #44 Discipline sits in Management but its FR-DC set forbids it to
reference `match-engine` or `season-save`, and the composition root mediates instead.
Where a spec is stricter, the spec wins.

**Intra-tier references are permitted; intra-tier cycles are not.** An assembly MAY
reference another assembly in the same tier (`pressing-ai` → `positioning-ai` is the
standing example), but the assembly reference graph as a whole MUST remain acyclic
(FR-CS-046a). This is already enforced mechanically — Unity rejects circular `.asmdef`
references, and `tools/dotnet-ci/generate_projects.py` emits one `<ProjectReference>`
per `.asmdef` reference, so a cycle also fails the Linux compile gate. It is written
down because a build error reports what broke, not why the constraint exists.

**Placement rule for new assemblies.** A commit that adds a production
`src/<folder>/<name>.asmdef` **MUST** place that folder in the table above in the
same commit — the table enumerates, so an unamended table is stale the moment the
folder lands. The seating is a **bound plus a justified choice**, not a derivation:
an assembly **MUST NOT** be seated at or below the tier of any assembly it
references, except that FR-CS-046a permits seating it *at* the tier of an assembly
it references intra-tier (`pressing-ai` → `positioning-ai` is the standing example).
Within that bound the tier **is a design choice** and **MUST** be justified in the
row's *Why this tier* cell — the justification is what the table's third column
exists to hold, and a brief characterisation of the tier's role ("Long-horizon state
above a single match") satisfies it for an assembly that fits the characterisation.
The bound is exactly FR-CS-046/046a read from the seating side, so it holds of a
table iff the graph has no upward reference. *(An earlier form of this rule stated
the seating as an equality — "the lowest tier strictly above every assembly it
references" — which 27 of the 33 ordered seatings do not satisfy, would have
mandated seating a Management-shaped assembly that reads only `player-database`
into Composition, and was unsatisfiable for the four assemblies whose highest
reference is tier 9; restated as the bound at v1.4.)* The two out-of-band
**Infrastructure** assemblies are outside the seating rule twice over: the
references they source seat them in no tier — FR-CS-046b binds them instead — and a
new assembly cannot acquire a tier through them, since no ordered tier may reference
them at runtime. Because the table is **folder-keyed**, a top-level `src/<folder>/`
**MUST** hold exactly one production `.asmdef`: a second one under the same folder
(at any nesting depth outside `[Tt]ests/`) has no seat of its own and is a hard
failure of the mechanical check below — this constraint was previously enforced by
the tool but written nowhere.

This rule is enforced mechanically by `tools/assembly-tier-check.py`
(`python3 tools/assembly-tier-check.py --repo .`), **run by the `Spec hygiene
checks` job in `.github/workflows/ci.yml` on every push to `main` and every pull
request targeting `main`** — that workflow's triggers are `main`-scoped, so a push
to a topic branch runs nothing and the gate binds at the merge point. *(Corrected
August 18, 2026: this sentence read "on every push and pull request", which
overstates the workflow's actual triggers.)* The tool
re-parses the table above rather than carrying its own copy, enumerates every
production `src/<folder>/<name>.asmdef`, and fails on a folder absent from the
table, a table entry naming no existing folder, a top-level folder holding more
than one production `.asmdef`, a tier row whose *Why this tier* cell is empty, any
upward reference, any reference that breaks FR-CS-046b in either direction (an
ordered-tier assembly referencing Infrastructure, or an Infrastructure assembly
referencing anything other than tier 0 or its Infrastructure peer), any cycle, or
an Infrastructure row that no longer names exactly the assemblies FR-CS-046b binds
— membership in the out-of-band set is asserted **by name** against FR-CS-046b's
own list in §2.2.5 (parsed, not duplicated), so reseating that row into the
numbered order cannot silently disable the FR-CS-046b checks — re-running the
adoption verification below on every invocation instead of leaving it a one-off
hand check. Two halves of the placement rule remain review matters, not mechanical
ones: whether the table was amended *in the same commit* as the `.asmdef` (CI sees
only the resulting tree, so a stale table fails the next run, whichever commit
caused it), and whether a *Why this tier* justification is *adequate* — the tool
verifies only that the cell is non-empty.

**Verification at adoption (August 17, 2026).** The order was derived from the
`.asmdef` reference graph, not from folder names, and checked against it: all **35**
production assembly folders in `src/` are placed, none is named that does not exist,
and across every production `.asmdef` reference there are **zero upward references**.
The 148 production→production references partition as **105 downward, 38 intra-tier, and
5 sourced by the two out-of-band Infrastructure assemblies** (`performance-optimization`
→ `deterministic-sim`, `project-constants`; `testing-strategy` → `deterministic-sim`,
`performance-optimization`, `project-constants`), which the order does not rank — all of
them already present and the whole graph acyclic. Quoting 105 + 38 as if it were the
whole is what makes the count unreconcilable for a reader who re-derives it: the total is
148, and `tools/assembly-tier-check.py` prints all four figures for exactly that reason. Adopting the order therefore changed nothing that compiles; it
constrains only what can be written next. Test assemblies (`src/*/[Tt]ests/`) are **not**
members of the order and are excluded from the check: a test assembly legitimately
references upward (`event-system.Tests` → `decision-tree`), which is why FR-CS-046 binds
production assemblies only.

**Struct-event upward flow** (FR-CS-047): when an event must propagate upward through
the tier order (e.g., a physics system notifying an AI system), it is dispatched as
a `struct` via a pre-allocated event bus, not as a class-based `event Action<T>` or
delegate. This keeps the physics assembly free of any reference to the AI assembly
while preserving the event-notification pattern.

---

### 3.5.3 Interface Placement Rule

An `interface` file **MUST** reside in the same assembly as at least one of its
specified consumers (FR-CS-048). This is the file-level binding of root `CLAUDE.md`'s
"both sides specified" principle.

**Phantom interface anti-pattern** (FR-CS-049): placing an `interface` in a folder or
assembly whose consumer side is not yet written is the phantom interface error
documented in `docs/tracking/spec-error-log.md` as ERR-001 and ERR-004. The correct
response is to delay creating the interface until the consumer spec is approved.

```
// VIOLATION — phantom interface: IGoalkeeperResponse defined in shot-mechanics
// assembly but GoalkeeperMechanics (#11) is NOT YET SPECIFIED.
// src/shot-mechanics/IGoalkeeperResponse.cs   ← FR-CS-049 violation
interface IGoalkeeperResponse { … }

// COMPLIANT — no interface declared; ShotExecutedEvent (a struct) is published
// instead. GoalkeeperMechanics subscribes when it is specified and implemented.
// src/shot-mechanics/ShotExecutedEvent.cs     ← struct event; no interface needed
public readonly struct ShotExecutedEvent { … }
```

---

### 3.5.4 Event-vs-Interface Decision Tree

Apply this decision tree when choosing a cross-boundary communication mechanism for a
new system interaction (FR-CS-050). Document the chosen path in the file header's
purpose field.

```
Cross-assembly communication needed?
│
├─ NO ──► Direct method call within assembly.
│
└─ YES ─► Is the consumer assembly specified
           (written or in an approved Stage 0 spec)?
           │
           ├─ NO ──► Do NOT create an interface or event type yet.
           │          Wait. Creating either now risks phantom interfaces
           │          (FR-CS-049) or prematurely locking a contract.
           │
           └─ YES ─► Will there be more than one implementation
                      of the producer-side contract?
                      │
                      ├─ YES ─► Interface (FR-CS-048).
                      │          Place in consumer's assembly.
                      │
                      └─ NO ──► Is this a cross-tier notification
                                 (producer in a lower tier than consumer)?
                                 │
                                 ├─ YES ─► Struct event on event bus
                                 │          (FR-CS-047). Zero-alloc;
                                 │          no upward assembly reference.
                                 │
                                 └─ NO ──► Direct method call.
                                            (Intra-tier or downward call.)
```

---

### 3.5.5 Anti-Patterns Prohibited in Game-Logic Code

Each of the following patterns is banned in game-state assemblies (FR-CS-051–054).
Each entry: the pattern, the rule, and a one-line rationale.

| Anti-pattern | FR-CS-### | Rationale |
|---|---|---|
| **Service locator** — a global registry that resolves service instances by type key (e.g., `ServiceLocator.Get<IPhysicsService>()`) | FR-CS-051 | Hides dependencies; makes deterministic testing impossible without replacing the global registry |
| **Ambient context** — a static property returning the "current" instance (e.g., `MatchContext.Current`) | FR-CS-052 | Creates hidden state; breaks determinism in multi-test runs and replay rewind |
| **Static mutable singleton** — a `static` field holding a mutable instance shared by all callers | FR-CS-053 | Cannot be reset between deterministic replay ticks; violates single-machine replay guarantees |
| **Generic DI container in game loop** — IoC frameworks (Zenject, VContainer, `Microsoft.Extensions.DependencyInjection`) on the hot path | FR-CS-054 | Reflection-based resolution allocates; breaks zero-allocation budget (FR-CS-026) |

Dependency injection is not prohibited. Constructor injection — passing dependencies
as constructor parameters — is the required pattern. The prohibition is on *runtime
resolution* machinery in the game loop, not on the dependency-injection principle.

---

### 3.5.6 Integration Identity, Ownership & Activation

*Implements:* FR-CS-074–076, FR-CS-080–081. Governance FR-AG-021–025 remains
the upstream authority. The canonical machine contracts are schema version `1.0.0`
under `docs/tracking/architecture-governance/schemas/`; executable interpretation is
`tools/architecture-governance/reference_semantics.py` semantics version `2.1.0`.

#### Stable identity and canonical selectors

A durable architectural concept receives a stable `component_id`. Compiler discovery
also emits a deterministic `symbol_key`, but that key identifies the current source
symbol and is not a replacement for the architectural identity. A file move or symbol
rename **MUST** preserve `component_id`, update `current_selector`, and append the old
selector plus `superseded_reason` to `selector_history`.

Every blocking selector **MUST** use the `selector-v1` object from
`common.schema.json`. It includes `assembly` and a typed kind. Type identifiers use C#
XML-documentation-ID type-signature spelling. Method selectors also include the
containing type, member name, parameter type identifiers, generic arity, and static
flag; constructor, property, field, and event selectors use their schema-defined fields.
This preserves overload distinctions, including `System.Int32` versus the by-reference
form `System.Int32@`. An ambiguous or multiply resolving selector is non-conformant in
strict mode.

#### Integration contract

Each applicable durable runtime-bearing component **MUST** have one record in
`integration-contracts.json`. Required ownership and lifecycle fields are:

| Concern | Canonical field(s) |
|---|---|
| Identity and binding | `contract_id`, `component_id`, `current_selector`, `selector_history` |
| Integration owner and point | `owning_host`, `owning_assembly`, `composition_root` |
| Lifecycle ownership | `construction_path`, `activation_phase`, `update_use_owner`, `teardown_owner` |
| Alternate and bypass paths | `relevant_testhost_path`, `alternate_supported_paths`, `prohibited_bypass_paths` |
| Ordering and static initialization | `static_initialization_involved`, `lifecycle_ordering_requirements` |
| Applicability and activation | `na_fields`, `activation_state`, `tuning_surface_selectors` |

The schema-v1 fields above are strings, but their values are not free-form prose. The
binding grammar is:

| Field | Required value and resolution target |
|---|---|
| `owning_host` | Exact `component_id` of one contract in the integration-contract registry. |
| `owning_assembly` | Exact case-sensitive assembly identity emitted by the assembly/compiler inventory. |
| `composition_root` | Exact `surface_id` classified as `production-runtime-root`. |
| `construction_path` | Two or more `component_id`/`surface_id` tokens joined by the literal delimiter ` -> `; every token resolves in its owning registry and every adjacent step is present in the dependency graph. |
| `activation_phase` | Exact `surface_id` in the runtime-surface registry; the same identifier **MUST** resolve to a dependency-graph node whose `kind` is `lifecycle`. The N/A sentinel defined below is the only alternative. |
| `update_use_owner`, `teardown_owner` | Exact `surface_id` in the runtime-surface registry; the same identifier **MUST** resolve to a dependency-graph node whose `kind` is `lifecycle`. The N/A sentinel defined below is the only alternative. |
| `relevant_testhost_path` | Normalized repository-relative path using `/`; the path exists, its relevant discovered surfaces are classified `test-only`, and it resolves to a dependency node of kind `testhost`; or the N/A sentinel defined below. |
| `alternate_supported_paths`, `prohibited_bypass_paths` | Exact `surface_id` values in the runtime-surface registry; absence is an empty list, not N/A. |

Resolution is ordinal and case-sensitive after repository separators are normalized to
`/`. Missing or multiply resolving identities, a nonexistent path, a wrong structural
classification, or a construction step absent from the dependency graph is
non-conformant.

Schema `1.0.0` and reference semantics `2.1.0` validate the contract envelope,
selector shapes, and activation-state invariants; they do **not** yet perform the
cross-registry/repository resolution in this table. Until the A4 resolver implements
that resolution with closed-inventory and blind-spot fixtures, these string fields are
declarations only and **MUST NOT** support a Machine blocking claim. Schema acceptance
alone is not evidence that a binding exists.

The four lifecycle phases are separate declarations. A required field **MUST NOT** be
omitted or set to null merely because the phase does not exist. For
`activation_phase`, `update_use_owner`, `teardown_owner`, or
`relevant_testhost_path`, and only those fields, N/A is represented by the exact string
`not-applicable`. `na_fields` **MUST** contain exactly one matching entry whose `field`
names that field and whose `justification` is non-empty. A listed field whose value is
not `not-applicable`, a sentinel without a matching entry, a duplicate entry, or an
entry naming any other field is non-conformant. List-valued path fields use an empty
list when no path exists and never use the sentinel.

N/A is valid only when the phase or relevant testhost genuinely does not exist. It is
not a substitute for an unknown owner, an undiscovered path, or unfinished
integration. The schema-v1 shape accepts this representation, but reference semantics
`2.1.0` does not yet enforce the field/sentinel pairing; therefore an N/A declaration
also remains non-blocking until the A4 resolver enforces these rules.

`activation_state` is independent of structural classification and has exactly four
values:

| State | Required interpretation |
|---|---|
| `active` | Production execution is intended; required reachability evidence may not contradict it. |
| `intentionally-disabled` | Deliberate owner decision; also requires `activation_owner`, `decision_ref`, a resolvable typed `disable_anchor`, and `reactivation_condition`. |
| `pending-integration` | Known incomplete wiring; also requires `activation_owner`, `integration_gap`, and `activation_condition`; it does not satisfy an active requirement. |
| `unresolved` | Activation intent is unknown and cannot satisfy strict conformance. |

A disable anchor consists of a canonical `selector`, an `equals` or `not-equals`
operator, and an `expected` object with a declared `value_type` and value. Missing,
ambiguous, or drifted anchors fail. Free text may explain a record, but it cannot satisfy
a blocking ownership, activation, or disabled-state assertion.

Lifecycle proof is distinct from this declaration. Its dependency graph edges **MUST**
use typed `source`, `target`, and `relation` fields. Lifecycle relations are
`lifecycle-member`, `ordering`, `synchronization`, `thread-affinity`, and
`testhost-equivalent`. A blocking order claim requires mechanically verifiable edge
evidence, an execution record, or a Spec #19-approved bounded substitute; the contract's
`lifecycle_ordering_requirements` prose alone is not proof.

Examples of the contract, selectors, and identity-preserving rename flow are in
Appendix F.

---

### 3.5.7 Closed Runtime Surfaces, Bypasses & Static Initialization

*Implements:* FR-CS-075, FR-CS-077–081.

The runtime discovery universe is closed, not sampled. It **MUST** include all assembly
definitions; Unity lifecycle and initialization entry surfaces; conventional `Main`
entry points; supported serialized and factory activation surfaces; testhosts and
tooling assemblies; explicit static constructors; and compiler-generated type
initialization caused by static field initializers. Finite non-inferable intent may be
declared only through the canonical bootstrap schema until it is promoted into final
classification and contract records.

Every discovered surface is recorded with `surface_id`, current `symbol_key`, `kind`,
`source_path`, `signature`, `assembly`, and one structural classification:

- `production-runtime-root`
- `contracted-child`
- `test-only`
- `tooling-only`
- `generated-or-external`
- `non-runtime-bearing`

After initial baseline acceptance, strict mode **MUST** fail when a newly discovered
surface lacks one of these classifications.

Durable architectural surfaces also carry their stable `component_id` and `contract_id`.
Structural role and activation state **MUST NOT** be collapsed into one field. Every
production host and composition root emitted by the approved discovery universe must
therefore resolve to a classification and, where runtime-bearing, its contract.

Applicable alternate hosts, testhosts, tools, and development bootstraps **MUST** be
included. Each must preserve the applicable invariant or have an approved divergence
whose evidence is current for that exact surface. Test classification **MUST** consider
assembly metadata, source path, platform and define constraints, references, compiler
facts, and explicit classification. A `.Tests` name suffix alone is not enough to
establish test-only classification.

Closed-world absence is demonstrated, not declared. Regex or public-member inventory
alone is not an absence proof. A no-bypass or no-unclassified-public-entry claim may
block only after compiler-backed discovery has demonstrated the finite search universe
and blind-spot fixtures cover alternate factories and callers. Until then, inventory is
diagnostic and unsupported semantic absence claims remain non-blocking evidence.

Known prohibited bypass selectors are enforceable only inside their defined closed
search universe. A known-path list does not prove that no other bypass exists.

Within the mechanically closed governed surface:

- every known alternate or bypass activation path is prohibited or explicitly classified;
- a supported activation path is listed by the applicable contract;
- an unsupported bypass is listed in `prohibited_bypass_paths` and must be absent;
- an alternate supported path is listed in `alternate_supported_paths` and receives the
  same applicable proof;
- an activation-capable public surface is contract-supported, classified `test-only`,
  mechanically demonstrated non-activating (with durable disablement recorded as
  `intentionally-disabled`), or made non-public.

Static initialization participates in these same rules. Discovery **MUST** inspect both
an explicit `static TypeName()` constructor and the implicit type initializer generated
for static field initializers. When either participates in construction, activation, or
ordering, the contract sets `static_initialization_involved` to true and the dependency
closure records the relevant lifecycle/order edges. Static initialization **MUST NOT**
create an undeclared alternate root or bypass the composition root, lifecycle owner, or
teardown requirements.

Mechanical checks may block only on compiler-supported facts and the typed records
above. Unsupported semantic assertions remain report-only until their coverage and
false-positive/false-negative behavior are verified as required by Governance
FR-AG-034/035/036A.

---

## 3.6 Documentation Conventions (FR-CS-056 … FR-CS-065)

*Implements:* FR-CS-056–065. See §2.2.6 for rule statements and conformance levels.

---

### 3.6.1 Citation — Root CLAUDE.md Documentation Rules

Two documentation rules are **owned by root `CLAUDE.md` — "When Writing or Editing
Specs"** and bound here to C# code:

> - Include creation date and purpose header on every new file.
> - Append a version history entry to every modified file.
>
> *(root `CLAUDE.md` — "When Writing or Editing Specs", retrieved May 7, 2026)*

Additionally, the inline-comment policy is **owned by root `CLAUDE.md` — "When
Writing Code"**:

> Default to writing no comments. Only add one when the WHY is non-obvious.
>
> *(root `CLAUDE.md` — "When Writing Code", retrieved May 7, 2026)*

This subsection binds these rules to C# file and code structures; it does not
restate their rationale.

---

### 3.6.2 File Header

Every new `.cs` file **MUST** open with the file header block defined in Appendix A
(FR-CS-056, FR-CS-057). The required fields are: file path, created date, last-modified
date, author, spec-citation list, and a purpose statement of ≤ 2 sentences.

The `Modified:` field **MUST** be updated on every change and **MUST** match the date
of the latest row in the version-history block (§3.6.3). A mismatch is a FR-CS-057
violation.

See Appendix A for the paste-ready template and a populated example.

---

### 3.6.3 Version-History Block

The version-history block lives in a `#region VersionHistory … #endregion` at the
**end** of every `.cs` file (FR-CS-058, FR-CS-059). It is never placed mid-file or
interspersed with logic. New rows are appended; rows are never deleted or edited
(they are the change log).

See Appendix B for the paste-ready template and column rules.

---

### 3.6.4 XML Doc Comments

| Target | Required? | Governing FR | Notes |
|---|---|---|---|
| `public` type (class, struct, enum, interface, delegate) | MUST | FR-CS-060 | `<summary>` required; `<remarks>` optional |
| `public` or `protected` method, property, event | MUST | FR-CS-060 | Include `<param>` for non-obvious parameters |
| Constant declaration (any access modifier) | MUST | FR-CS-061 | Satisfies both FR-CS-060 (if public) and FR-CS-061 simultaneously |
| `private`/`internal` type or member | SHOULD | FR-CS-060 | Not enforced at Stage 0; enforced at Stage 1 analyzer level |

Public constants are covered by both FR-CS-060 and FR-CS-061. A single XML doc comment
satisfies both requirements simultaneously; no duplication is needed.

```csharp
// COMPLIANT — FR-CS-060 + FR-CS-061: one doc comment satisfies both FRs
/// <summary>[FIXED] Ball radius in metres. Ball Physics Spec #1 §2.1.</summary>
public const float BALL_RADIUS = 0.11f;

// COMPLIANT — FR-CS-061 (non-public constant also requires a doc comment)
/// <summary>[GT] Internal substep count. Loaded from config at boot.</summary>
private static readonly int _maxSubsteps = 4;
```

---

### 3.6.5 Cross-Reference Comment Style

Typed cross-reference IDs must be used whenever a comment references another spec,
formula, edge case, or error log entry (FR-CS-062, FR-CS-063; root `CLAUDE.md` —
"Cross-Reference System"). The four prefixes and their usage:

```csharp
// XC-001-001: depends on BallState layout defined in Ball Physics Spec #1 §3.1.
//             Coordinate convention: X goal-to-goal, Y touchline, Z vertical up.

// FM-001: drag model — v' = v × (1 − DRAG_COEFFICIENT × dt)

// EC-012: ball resting at Z = BALL_RADIUS (0.11 m), not Z = 0.

// ERR-016-002: EntityId no-reuse constraint from Deterministic Simulation #16 §3.2.5.
//              Back-propagated to Agent Movement #2 §2.5 and Decision Tree #8 §1.7.3.
```

IDs **MUST** match identifiers defined in their owning specification (FR-CS-063).
Never fabricate an ID. If the referenced cross-spec binding does not yet have an
assigned ID in its owning spec, leave a `// TODO: assign XC-###` comment rather than
inventing a number.

---

### 3.6.6 Inline Comment Policy

Inline comments follow the policy owned by root `CLAUDE.md` — "When Writing Code"
(FR-CS-064): write a comment only when the **WHY** is non-obvious. Well-named
identifiers, explicit constants, and XML doc comments carry the *what*. An inline
comment is warranted only for:

- A hidden constraint (e.g., an ordering dependency that is not visible from the call
  site).
- A subtle invariant that would surprise a reader.
- A workaround for a specific external bug.
- A rule citation (e.g., `// §3.4.4`, `// FR-CS-026`).

Comments that explain *what* the code does, reference the current task, or
attribute code to a caller are prohibited by the same CLAUDE.md policy.

**Commented-out code** (FR-CS-065) is prohibited in any commit merged to a shared
branch. If code is temporarily disabled during development it must be deleted; version
control preserves the history. Leaving commented-out code signals unfinished work and
creates reviewer confusion about whether the block is meant to be restored.

---

## 3.7 Numeric Type Discipline (FR-CS-071 … FR-CS-073)

*Implements:* FR-CS-071–073. See §2.2.8 for rule statements and conformance levels.
These rules cite root `CLAUDE.md` — "When Writing Code" as their source.

---

### 3.7.1 Stage 0: `float` Throughout Game Logic

All continuous numeric quantities in game-logic code at Stage 0 use `float`
(FR-CS-071). This includes positions, velocities, angles, forces, attribute values,
and time deltas. The rule applies to **every production assembly under `src/`** —
Foundation through Client, *including* the two out-of-band **Infrastructure**
assemblies (`performance-optimization`, `testing-strategy`), which acquire no tier
under FR-CS-046 but are production code all the same — FR-CS-071 itself carries no narrower scoping, and the
retired three-layer wording (*"the Physics, Mechanics, and AI layers"*) was near-vacuous
under the four-layer taxonomy but under the ten-tier order would exclude six tiers,
`deterministic-sim`, `player-database`, `match-engine`, `season-save`, `discipline` and
`match-analytics` among them.

The decision to use `float` at Stage 0 is owned by root `CLAUDE.md` — "When Writing
Code": *"Stage 0 uses float. Fixed64 migration is a Stage 5+ concern."* Single-machine
determinism is achieved via state snapshots, not by fixed-point arithmetic.

---

### 3.7.2 `double` Requires Sign-Off

`double` is banned in game-logic code by default (FR-CS-072). Override requires both:

1. Lead-developer sign-off in the PR description.
2. An inline comment at the use site citing the rationale.

The dual-condition override pattern matches FR-CS-040 (FMA) and FR-CS-010 (`unsafe`).
The rationale for the ban: mixing `float` and `double` in physics computations
introduces implicit widening conversions that obscure the true precision budget and
complicate any future Fixed64 migration at Stage 5+.

---

### 3.7.3 `decimal` Always Banned

`decimal` is prohibited in game-logic code at every stage (FR-CS-073). `decimal` is
a base-10 type designed for financial calculations; it is not appropriate for physics
simulation. Its precision model is incompatible with the Stage 5+ Fixed64 migration
target.

---

### 3.7.4 Stage 5+ Fixed64 Transition

When Spec #9 (Fixed64 Math Library) activates at Stage 5+, the numeric type for
game-logic code changes from `float` to the Fixed64 type defined in that spec. The
transition is out of scope for Spec #20. See Spec #9 for the Fixed64 API surface and
root `CLAUDE.md` for the transition timeline.

---

## 3.8 Worked Examples Index

Full exemplar source files are in Appendix C. The table below maps rule areas to the
specific lines in those files where each rule is demonstrated.

| Rule area | FR-CS-### | Exemplar file | Where |
|---|---|---|---|
| Naming (PascalCase, `_camelCase`, `ALL_CAPS`) | FR-CS-001–004 | Appendix C §C.1 and §C.2 | Class names, field names, const names |
| File layout (one type, `using` order, namespace) | FR-CS-005–007 | Both exemplars | Top of each file |
| Language features allowed / banned | FR-CS-009–010 | Appendix C §C.2 | `sealed` class, no `dynamic` |
| 4-space indent, Allman braces | FR-CS-011–012 | Both exemplars | All method bodies |
| Explicit access modifiers | FR-CS-014–015 | Both exemplars | Every declaration |
| Five of the six tag types, per-tag region ordering (`[CROSS-PENDING]` postdates the exemplar — §3.2.3) | FR-CS-016–025 | Appendix C §C.1 | Constants regions |
| Ref-passed struct, no boxing | FR-CS-026–035 | Appendix C §C.2 | `Update(ref BallState state)` |
| MatchClock injection, no DateTime.Now | FR-CS-041–042 | Appendix C §C.2 | Constructor + `Update` |
| `unchecked` 64-bit multiplication | FR-CS-044 | §3.4.4 code block | Inline in §3.4.4 |
| Python masking rule | FR-CS-045 | §3.4.4 code block | Inline in §3.4.4 |
| Struct event (no phantom interface) | FR-CS-047–049 | Appendix C §C.2 | `PublishBounceEvent` method |
| Integration contract and stable identity | FR-CS-074–076 | Appendix F | Contract and rename examples |
| Closed runtime surfaces, bypasses, static initialization | FR-CS-077–081 | Appendix F | Classification and typed-edge examples |
| File header template | FR-CS-056–057 | Both exemplars | Top of each file |
| Version-history `#region` | FR-CS-058–059 | Both exemplars | End of each file |
| XML doc comments | FR-CS-060–061 | Both exemplars | All public members and constants |
| Cross-reference comment style | FR-CS-062–063 | Appendix C §C.2 | `XC-001-001` comment on `Update` |
| ProfilerMarker | FR-CS-070 | Appendix C §C.2 | `s_updateMarker` + `using (…Auto())` |
| `float` throughout | FR-CS-071 | Appendix C §C.2 | `float dt`, `state.Velocity` |

---

## 3.9 Edge Cases (Rule-Application Carve-Outs)

These carve-outs narrow the applicability of Spec #20 rules. Each entry states the
scope, the rule modification, and the required comment marker.

---

### 3.9.1 Generated Code

Unity-generated partial classes, asset-import scripts, and code produced by
`dotnet build` source generators are **excluded** from Spec #20 in full. They do not
require file headers, version-history blocks, or naming compliance.

*Required marker:* None (generated files should not be manually annotated).

*Configuration:* Generator configuration is tracked in `src/CLAUDE.md` when coding
begins. In-project hand-written wrappers around generated types **MUST** conform to
all Spec #20 rules.

---

### 3.9.2 Third-Party Imports

Vendored third-party source files are included as-is and are excluded from Spec #20.
In-project wrapper types that adapt third-party code for use in game-state assemblies
**MUST** fully conform. The wrapper, not the vendored code, is the Spec #20 boundary.

*Required marker:* A comment at the top of the wrapper file:
`// Third-party wrapper — Spec #20 applies to this file, not to the vendored source.`

---

### 3.9.3 Editor-Only and Offline Tooling Code

Level editors, debug UI, and offline content-authoring scripts **SHOULD** conform to
all Spec #20 style and documentation rules. The allocation rules in §3.3 **MAY** be
relaxed for code that runs offline and never touches the game loop.

*Required marker:* `// §3.9.3 offline-tooling — allocation rules relaxed`

---

### 3.9.4 Test Fixtures

Test fixtures are split into three categories with different relaxations:

**Determinism-harness tests** (tests exercising Spec #16 / Spec #19 determinism
contracts) **MUST** follow §3.4 in full. No relaxation. These tests are part of the
deterministic-correctness guarantee and must not introduce non-determinism.

**General unit tests** (logic, formula, edge-case coverage) **MUST** conform to
naming, documentation, and §3.4 banned-API rules. Allocation rules (§3.3) **MAY** be
relaxed in test bodies (setup, assertion, teardown) with a comment citing §3.9.4.

**Property-based / fuzz tests MAY** use a non-deterministic source *for seed
selection only*, provided the executed test body routes through `SplitMix64` with the
recorded seed and the seed is logged on failure.

*Required marker for general unit test allocation relaxation:*
`// §3.9.4 general-unit-test — allocation rules relaxed in test body`

*Required marker for property-based / fuzz tests using a non-deterministic seed source:*
`// §3.9.4 property-based — non-deterministic seed source; SplitMix64 routes test body with recorded seed`

---

### 3.9.5 Benchmark / Micro-Perf Scaffolds

Benchmark files **MAY** use `System.Diagnostics.Stopwatch` and other APIs that appear
in Appendix D category "det-banned", provided:

1. The file is explicitly marked `// benchmark-only` in its header.
2. The file's `.asmdef` is excluded from the game-state assembly reference graph.
3. No production game-logic code imports the benchmark assembly.
4. The benchmark `.csproj` **MUST NOT** reference
   `Microsoft.CodeAnalysis.BannedApiAnalyzers`. The package operates per-project at the
   symbol level: if the benchmark project references the analyzer, the seed entries from
   Appendix D §D.1 fire inside the benchmark assembly and the carve-out is voided.
   Assembly-level isolation alone is insufficient; the analyzer reference must also be
   absent from the benchmark project file.

These files are not subject to the zero-allocation rule; they are measurement
infrastructure, not gameplay code.

*Required marker:* `// benchmark-only — §3.9.5: det-banned APIs permitted in this
file; excluded from game-state assembly graph; BannedApiAnalyzers not referenced.`

---

## 3.10 Constants Catalogue

Spec #20 is a meta-specification. It declares **no physical constants** and introduces
no numeric values that require `[GT]`, `[EST]`, `[FIXED]`, `[DERIVED]`, `[CROSS]`, or
`[CROSS-PENDING]` tags.

The tag vocabulary itself is governance metadata owned by root `CLAUDE.md` — "Constant
Tags". This section is retained per the CLAUDE.md 9-section template (KD-3 in §1.3).
For a spec that does carry a substantive constants catalogue (e.g., Deterministic
Simulation #16), the per-tag region ordering defined in §3.2.3 and §4.2 applies.

---

## 3.11 Version History

| Version | Date | Author | Notes | Reviewer |
|---|---|---|---|---|
| 1.0 | May 7, 2026 | Claude Code | Initial authoring from `outline-detailed.md` v1.3 §SECTION 3. All eleven subsections present. Appendix D cited by category name in §3.3.2 and §3.4.2; no symbol lists duplicated. | — |
| 1.0.1 | May 11, 2026 | Claude Code | Adversarial review fixes: (a) §3.2.1 [CROSS] tag-table row restored to verbatim CLAUDE.md text — missing phrase "without modification" added (closes audit finding H-01); (b) §3.9.4 added required marker for property-based / fuzz tests with non-deterministic seed source (closes L-04); (c) §3.9.5 added criterion #4 requiring benchmark `.csproj` to omit the `BannedApiAnalyzers` package reference (closes M-B — assembly-level isolation alone is insufficient). | — |
| 1.1 | August 17, 2026 | Claude Code | **`ERR-020-002` + `ERR-020-003` adopted by owner decision.** §3.5.2 replaced: the three-gameplay-layer box (which placed 14 of the 35 assembly folders — leaving 21 undecided; figures re-derived August 17, 2026 by counting the retired box, see the 1.2 row — and left the stale empty `UI (Stage 1+ — not specified yet)` row) becomes the **ten-tier order** covering all 35, derived from the `.asmdef` reference graph and re-verified at adoption — 0 upward references, 105 downward, 38 intra-tier, graph acyclic. Adds **FR-CS-046a** (intra-layer references permitted, intra-layer cycles not), the tier-is-a-ceiling rule (#44 Discipline as the worked case), the explicit test-assembly exclusion, and — closing `ERR-020-003` — an arrow label (`──►` reads "is available to") plus the root `CLAUDE.md` sentence verbatim, so both files state one rule in one vocabulary. Header corrected: it read `Version 1.0 / Status DRAFT` against a §3.11 row at 1.0.1 and a SPEC_INDEX status of APPROVED. | — |
| 1.2 | August 17, 2026 | Claude Code | **Adversarial-review findings H4 + H7.** H4: the 1.1 row above originally said the retired three-gameplay-layer box "placed 19 of the 35 assembly folders"; the true figure is **14** (8 Physics + 4 Mechanics + 2 AI, `UI` row empty), leaving 21 undecided — corrected in place, **re-derived by counting the retired box** (`git show 0e78d381~1`) rather than rescaled from the earlier 31-assembly error-log count, which is how the wrong 19 arose. H7: §3.5.2 gains the **placement rule for new assemblies** — a commit adding a production `.asmdef` MUST amend the table in the same commit, and a tier is derived (lowest tier strictly above every referenced assembly) unless a lower seating is stated with its reason — enforced mechanically by the new `tools/assembly-tier-check.py`, which parses the table rather than duplicating it and re-runs the adoption verification on every invocation. **⚠️ ANNOTATED (v1.4, August 18, 2026): this row is INCOMPLETE of its own commit** — the same commit also rescoped §3.3.4 from "the UI layer" to the Presentation and Client tiers (FR-CS-067's mechanics), rewrote §3.7.1's scoping sentence off the retired three-layer wording, rewrote the §3.5.2 adoption-verification paragraph (the 105 + 38 partition became 105/38/5 of 148, naming the five Infrastructure-sourced references), and changed the tier-2 *Why this tier* cell's rationale; none was recorded until this annotation and the 1.4 row below. Left in place per the annotate-don't-rewrite convention. | — |
| 1.3 | August 17, 2026 | Claude Code | **Adversarial-review findings L1 + L2, both re-verified against the `.asmdef` reference graph.** L1: the tier-2 (`tactical-instructions`) and tier-5 (`player-database`) "Why this tier" cells stated their consumer sets as exhaustive facts that were false — eleven assemblies above tier 2 do not reference `tactical-instructions` (`player-database`, all six Management assemblies, both Presentation assemblies, `client-app`, `match-client-unity`) and `living-world` (Management) does not reference `player-database`. Both cells recast as permission ("may be referenced by … and everything above") plus a separately-stated today's-consumers list, so the two claims cannot drift apart again. L2: §3.5.2's heading ("Layer Order and Dependency Arrows" → **"Tier Order and Dependency Arrows"**), its §3.5.1 forward-reference ("layer-order … rules below" → "tier-order … rules below"), its intra-tier paragraph ("Intra-layer references are permitted; intra-layer cycles are not" → "Intra-tier"), and its FR-CS-047 sentence ("propagate upward through the layer order" → "tier order") standardised on **tier**, matching FR-CS-046a in §2.2.5 and §5.4.5 item 1, both of which already said "tier" *(⚠️ CORRECTED at v1.4, August 18, 2026: the §5.4.5 half of this claim was FALSE — item 1's checkbox title still read "**Layer order** —" until section-5.md v1.0.3 standardised it; §2.2.5's FR-CS-046a did already say "tier")*. `git grep -n '3.5.2 Layer Order'` found two prose citations of the old heading text in `docs/tracking/spec-error-log.md` (§4430, §4622) — neither is a markdown anchor link (no generated `#325-layer-order…` anchor is referenced anywhere in the tree), so nothing breaks; `spec-error-log.md` is outside this pass's owned-file list and is left for its own citation-refresh pass. The retired three-gameplay-layer wording quoted historically in §3.7.1 and in the 1.1/1.2 rows above is left as "layer" deliberately — it names the box this order replaced, not the current vocabulary. | — |
| 1.4 | August 18, 2026 | Claude Code | **Adversarial-review findings H8 + H10 (reviewed round), plus one Medium.** H8: §3.5.2's placement rule **contradicted the table it governs for 27 of the 33 ordered seatings** — "the tier is derived, not chosen: … the lowest tier strictly above every assembly it references, unless a lower seating is stated in the table with its reason" mandated 8 seatings HIGHER than any exception covered (e.g. `player-database` derives to 1, seated 5; a new Management assembly reading only `player-database` would have been mandated into Composition), allowed the 19 seated LOWER only via a "stated … with its reason" clause that only tier 0's cell satisfied, and was **unsatisfiable** for the four assemblies whose highest reference is tier 9 (derived tier 10 does not exist). Restated as a **bound plus a justified choice**: seating at or below a referenced assembly's tier is forbidden (intra-tier permitted per FR-CS-046a), and within that bound the tier is a design choice justified in the *Why this tier* cell — verified against all 35 seatings (0 upward references, 38 intra-tier, every row's third cell non-empty). The rule's tool-enumeration sentence now also names the FR-CS-046b checks `tools/assembly-tier-check.py` gained the same day (it previously skipped every Infrastructure-sourced reference unchecked — reviewed finding H9, whose spec half lands in section-2.md v1.3). H10 (this file's half): the 1.2 row is annotated in place as incomplete of its own commit (four unrecorded changes, enumerated there), and the 1.3 row's false "§5.4.5 … already said 'tier'" claim is corrected in place. Medium: §3.7.1 rescoped from "every production assembly in the §3.5.2 tier order" — which excluded the two Infrastructure assemblies, since FR-CS-046 says they acquire no tier — to "every production assembly under `src/`", Infrastructure included. | — |
| 1.5 | August 18, 2026 | Claude Code | **Reviewed-findings pass H1 + M1 (+ four Lows), spec halves.** H1: §3.5.2's "enforced mechanically" sentence claimed an enforcement that did not exist — nothing ran `tools/assembly-tier-check.py` (no CI step, not in `run-gate.sh`, no hook), so an unamended table stayed green, exactly the `ERR-020-002` drift condition. The tool is now WIRED: the `Spec hygiene checks` job in `.github/workflows/ci.yml` runs it on every push and pull request, and the sentence now states that, enumerates the checks the tool actually performs (including the new ones below), and scopes what stays review — same-commit atomicity (CI sees trees, not commits) and the *adequacy* of a *Why this tier* justification (the tool checks the cell is non-empty only, closing the half-mechanical overclaim). M1 (tool v1.2, spec side): the out-of-band Infrastructure set is now asserted **by name** against FR-CS-046b's own list in §2.2.5 — previously one character of drift in the tier cell ("—" → "0" or "10") emptied the infra set and PASSED with both FR-CS-046b checks silently disabled (mutation-proved); the §3.5.2 preamble now also states the row is covered-not-ordered and must never be folded into the numbered order, retiring the wording that invited exactly that. Lows: the one-production-`.asmdef`-per-top-level-folder constraint the tool enforced but no spec stated is written into the placement rule; **gameplay tiers** defined once in the preamble (tiers 1–4 — the tier-5 cell had parenthesised it as three tiers while the tier-6 cell counted four) and the tier-5 cell recast on the defined term; §3.5.4's decision tree de-"layer"ed ("cross-tier notification", "producer in a lower tier", "Intra-tier or downward call" — "layer order" is undefined since v1.3); §3.3.4's heading renamed "UI / Non-Loop Allocation Budget" → "Presentation / Client (Non-Loop) Allocation Budget", matching the body FR-CS-067 rescoped at v1.2, and its trailing "UI code / UI method" phrasing aligned. | — |
| 1.6 | August 18, 2026 | Claude Code | **Adversarial-review round-6 findings H6 + H7.** H6: §3.2.1 — introduced as reproducing root `CLAUDE.md`'s tag table "verbatim as a citation" — had five rows against the root table's six: `[CROSS-PENDING]` (root `CLAUDE.md` line 128, verified August 18, 2026) was missing, and with it the tag was unknown to #20 anywhere, making all 218 `docs/specs/` occurrences formal FR-CS-017 violations of an APPROVED spec. The row is now reproduced verbatim; the source note records the re-retrieval and the un-honoured §9.4 re-approval trigger 1; §3.2.3 gains the storage-class row (transitional pre-state of `[CROSS]` — normally a spec-side tag; a code declaration follows `[CROSS]`'s storage class); the §3.2.3 region-ordering line and §3.10's own vacuous-tag enumeration extended to six. H7: §3.2.3 gains the **const-mirror carve-out** (extends ERR-020-004) — the base `[CROSS]` → `public static readonly` rule forbade the compiler-enforced `public const` mirror shape that §4.2's ERR-020-004 carve-out cites as compliant (`DisciplineConstants.CardKindYellow` et al., 19 declarations tree-wide, re-derived August 18, 2026 from the `[CROSS]`-tagged `public const` declarations whose initializers reference the owning catalogue's symbol), so #20 certified as compliant a declaration its own MUST forbade. Resolved in the spec: symbol-referencing compile-time-constant mirrors MAY be `public const` (value identity is compiler-enforced; no divergence risk), literal-initialized mirrors never qualify (the five TODO-tick-rate declarations and `DisciplineConstants.LeagueCompetitionKey` remain non-conformant), and naming MAY keep either PascalCase or the source's ALL_CAPS identifier (both live in the tree: 10 PascalCase / 9 ALL_CAPS among the 19). FR-CS-022's row in section-2.md v1.4 carries the same carve-out. | — |
| 1.7 | August 18, 2026 | Claude Code | **Adversarial-review round-7 finding H1.** §3.2.3's `[CROSS]` const-mirror carve-out (landed at v1.6) stated its naming arm as "keep PascalCase **or** reuse the source's `ALL_CAPS` identifier unchanged", and cited "10 PascalCase / 9 ALL_CAPS among the 19" as evidence that all 19 conform. Only **three** of the nine reuse the source name (`TEAM_COUNT`, `ATTRIBUTE_MIN`, `ATTRIBUTE_MAX`); the other six RENAME — `MatchAnalyticsConstants.PITCH_LENGTH_M`/`PITCH_WIDTH_M`/`GOAL_WIDTH_M` add the unit suffix their `BallPhysicsConstants.Pitch` sources lack, and `RESTART_KIND_THROW_IN`/`_GOAL_KICK`/`_CORNER` mirror `RestartType` enum members, whose identifiers are not `ALL_CAPS` at all and so could not be reused unchanged even in principle. Under the rule as written those six remained FR-CS-022 violations while the carve-out's own count called them conforming — the overclaim shape v1.6 filed H7 against, reproduced one revision later. Naming arm restated as "PascalCase, **or** an `ALL_CAPS` identifier consistent with the owning catalogue's `[FIXED]` convention", with the three/six split written out so the rule and its evidence agree. | — |
| 1.8 | August 18, 2026 | Claude Code | **Adversarial-review round-7 findings M1 + M5 + M6, and L4.** M1: `ERR-020-006` and `ERR-020-007` were cited nowhere in the spec they patch — every prior #20 ERR is cited at its fix site, but round-6's text said only "round-6 finding H6/H7". Both ids now cited in place: §3.2.1's source note (`ERR-020-006`) and the §3.2.3 const-mirror carve-out heading (`ERR-020-007`). M5: §3.2.3's per-tag region-ordering line cited `FR-CS-025` as its authority; verified against §2.2.2 (`grep -n 'FR-CS-025 |' section-2.md`) that FR-CS-025 governs catalogue file NAMING only (`<SpecName>Constants.cs`) and says nothing about region ordering — re-cited to §4.2 directly. M6: the §3.2.1 source note offered "the tag stood at 218 occurrences (`grep -rn 'CROSS-PENDING' docs/specs/ \| wc -l`, August 18, 2026)" as proof of a figure that command no longer reproduces (245 today; every subsequent citation of the tag, including this row, keeps raising it) — re-derived against the pre-fix commit instead (`git grep -c 'CROSS-PENDING' 9b841d1^ -- docs/specs \| awk -F: '{s+=$NF} END {print s}'` → 218) and labelled explicitly as the pre-fix figure; the note's "honoured now" claim about §9.4 trigger 1 is corrected to name when the trigger's full re-verification mandate was actually run (round-7 M2, `section-9-approval-checklist.md`). L4: the `[CROSS]` row's Naming cell read a bare "PascalCase" while the carve-out qualifying it was signalled only in the Notes cell — Naming cell now reads "PascalCase (see const-mirror carve-out)". | — |
| 1.9 | September 2, 2026 | Codex | **A3.1a governance amendment draft.** Adds §3.5.6–3.5.7 for stable component identity, overload-safe canonical selectors, typed ownership/activation contracts, lifecycle-edge evidence, closed runtime-surface accounting, alternate and bypass paths, and explicit plus compiler-generated static initialization. The approved §3.5.2 dependency taxonomy and arrow semantics are unchanged. This draft is not approved; A3.4 reapproval remains required. | PENDING — A3.4 |
| 1.10 | September 2, 2026 | Codex | **A3.1a review correction.** Expands §3.5's declared FR range and target length to include FR-CS-074–081 and removes the asymmetric TOC sub-bullets. Restores plan v0.34's strict post-baseline classification failure, positive test-classification inputs, and closed-world/absence-proof guards, including the blind-spot-fixture precondition and known-path limit. Aligns bypass mechanics with Governance FR-AG-025's "prohibited or explicitly classified" wording. The draft remains unapproved pending A3.4. | PENDING — A3.4 |
| 1.11 | September 2, 2026 | Codex | **A3.1a automated-review correction.** Defines the exact binding vocabulary and resolution targets for every ownership/path string, and states the frozen schema-v1/reference-semantics-v2.1 boundary honestly: shape acceptance is not cross-registry resolution and cannot support a Machine blocker before A4. Defines `not-applicable` plus the exact `na_fields` pairing rules so absent lifecycle/testhost phases are representable without using prose placeholders. No schema, executable semantics, or enforcement changed; the draft remains unapproved pending A3.4. | PENDING — A3.4 |
| 1.12 | September 2, 2026 | Codex | **A3.1a lifecycle-binding clarification.** Removes the undefined “lifecycle `surface_id`” and “lifecycle-owner `surface_id`” qualifiers. A non-N/A activation/update/teardown value now resolves first as an exact runtime-surface `surface_id`, then as the same dependency-graph identifier with `kind: lifecycle`; the two registries' roles are explicit and mechanically testable. No schema, executable semantics, or enforcement changed; the draft remains unapproved pending A3.4. | PENDING — A3.4 |
| 1.13 | September 7, 2026 | Codex | **D4/#40 T0/T1a seating, review-corrected in place before merge.** Adds `club-finances` (#40) to Tier 7 Management in the same landing as its production `.asmdef`. The `player-database` current Management-consumer note remains five consumers while the denominator moves six→seven because `club-finances` deliberately defers its #27 edge to T2; current non-consumers are `living-world` and `club-finances`. No dependency-direction rule or A3.1a governance semantics change. | — |
| 1.14 | September 12, 2026 | Codex | **D5/#31 T0 seating.** Adds `transfers` (#31) to Tier 7 Management in the same landing as its production `.asmdef`. The `player-database` current Management-consumer note moves five-of-seven → six-of-eight because `transfers` has a live #27 read edge; current non-consumers remain `living-world` and `club-finances`. The new assembly's #40 reference is intra-tier and its ProjectConstants reference is downward to Foundation; no dependency-direction rule or A3.1a governance semantics change. | — |
| 1.15 | September 21, 2026 | OpenAI | **PR #407 current-main reconciliation.** Corrects the maintained Data-tier consumer note after #40 T2a had already activated `club-finances` → `player-database` on September 11: seven of eight Management assemblies now consume #27, with only `living-world` not doing so. Tier-7 seating is unchanged; no dependency-direction or A3.1a governance semantics change. | — |
| 1.16 | September 28, 2026 | OpenAI | **Localization #49 L1 seating.** Adds `localization` (#49) to Tier 9 Client in the same commit that adds `src/localization/localization.asmdef`. The production assembly is dependency-free, so this adds no upward edge; the L1 reverse-reference lock rejects unauthorized production consumers until L3B deliberately narrows it for the approved sibling boundary adapter. No other tier membership changes. | — |
| 1.17 | 2026-10-06 | — | Record consumed P5b client fixture/tactic and session analytics dependencies; ordered taxonomy and simulation boundary unchanged. | — |

| 1.18 | October 8, 2026 | — | Record consumed P5b localization/clock/choice edges and exact built-in UGUI package evidence; simulation bans and tier rules unchanged. | — |
| 1.19 | October 10, 2026 | — | **`ERR-020-008` — language-version mechanics activated.** §3.1.3 no longer treats the certified platform as a placeholder. FR-CS-008 is active, and the working ceiling is C# 9.0: the value the Linux gate already compiles with, on the same tree the pinned Unity editor compiles. Post-C# 9.0 syntax is excluded. The Linux gate does not compile the Unity-only `TacticalDirector.MatchClientUnity`, so for that assembly the ceiling is recorded as review-enforced (PR #495 Codex review). The exact Unity 6000.4.9f1 ceiling is recorded as unknown, so raising the ceiling needs host evidence first. The FR-CS-009 Records row gains the `IsExternalInit` prerequisite for positional records and `init` accessors; no assembly in the repository defines that type. Header correction: the header still read v1.17 / October 6 although a v1.18 row existed; both header fields now match this row. This is an erratum against the approved baseline. It does not approve or activate the separate A3.1a/A3.1b amendment, and it does not include the separately pending owner-reviewed verification amendment (direct `.asmdef` verification, final-head Unity compile requirement). | — |
| 1.20 | November 2, 2026 | Codex | **PR #527 / `ERR-020-008` verification amendment.** Distinguishes the C# 9.0 working ceiling from uncollected host compiler arguments. Unity compilation governs feature compatibility. Preserves the positional-record/init prerequisite without banning plain record classes, and introduces no separate top-level-statements ban. Keeps the MatchClientUnity Linux exclusion and mandatory review. A3.1a remains pending A3.4. | — |
| 1.21 | December 4, 2026 | — | **`ERR-020-008` D5 closure (PR #572).** The pinned host's compiler argument is recorded (`-langversion:9.0` in all 127 compiler response files of a clean Unity 6000.4.9f1 compile; evidence `host-d5-langversion-cd0d41d1-20261204`) and signed off by Anton Zymin as Platform Certification owner on December 4, 2026 (PR #572). §3.1.3's D5 paragraph now records the closure in place of the open trigger. Ceiling unchanged. |
| 1.22 | December 18, 2026 | Codex | Seat the UI Toolkit components and Editor-only gallery in tier 9. Authored as v1.21 on November 30, 2026 on `codex/ui-toolkit-t1`; renumbered when the branch was merged with main, whose v1.21 (`ERR-020-008` D5 closure) landed first. | — |
| 1.23 | December 22, 2026 | — | Seat Competition Structure #43 in tier 7. Discipline references its shared league id. | — |
| 1.24 | December 23, 2026 | — | Seats Human Systems #33 in Management and records its read of the Data tier. Authored as v1.21 on `codex/human-systems-t0`; renumbered when the branch was merged with main, whose v1.21 and v1.22 landed first. Renumbered from v1.23 at the merge with PR #600, whose v1.23 comes first; the Management and Data rows now list both assemblies. | — |

---

*End of Section 3 — Code Standards & Style Guide Specification #20*
*System XI — Specification #20 of 20 | Stage 0: Physics Foundation*
