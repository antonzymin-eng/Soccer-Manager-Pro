# Pinned-host compiler language version — Spec #20 D5 (`cd0d41d1`)

**Captured:** December 4, 2026, 19:47–19:48 UTC.\
**Created:** December 4, 2026.\
**Purpose:** Record the C# language-version argument that the pinned Unity 6000.4.9f1 editor passes to its
compiler, read from the compiler response files of a real compile. This is the host evidence that
[`spec20-unity-language-evidence`](../../open-issues.md#spec20-unity-language-evidence) and
[`certification-platform.md`](../../certification-platform.md#pin-rationale) ask for before Spec #20 §7.5 D5 can
close. Closing D5 also needs Platform Certification owner sign-off, which this directory does not contain.\
**Host:** the owner's Windows 11 machine, Unity 6000.4.9f1 (f7258d6eebbe), Mono. This is the certified host.\
**Source:** `cd0d41d1` (main after PRs #568–#571). `source-identity.txt` gives the tree hashes, times and exit code.\
**Integrity:** `SHA256SUMS` covers every other file in this directory and is verified by
`tools/dotnet-ci/check_evidence_manifests.py`.

## Result

| Check | Result |
| --- | --- |
| Compile at `cd0d41d1`, empty `Library` | `Tundra build success` (1,150 of 1,203 items), **0 `error CS`**, exit 0, only the three known warnings |
| Compiler actions in the build graph | 127 `csc.dll` actions: the 75 `TacticalDirector.*` assemblies (one per tracked `.asmdef`) and 52 Unity or package assemblies |
| Language-version argument | **`-langversion:9.0` in all 127 response files**, exactly once per file. No other value occurs. |
| Second response file (`.rsp2`) | Empty for all 75 project assemblies; one `/pathmap` argument for each of the 52 others. None carries a language-version argument. |
| Project-level overrides | None: no tracked `.rsp` file, `additionalCompilerArguments: {}` in `ProjectSettings.asset`, and no `.asmdef`, `.asmref`, `Packages` or `ProjectSettings` file mentions a language version |
| Compiler | `Editor/Data/DotNetSdkRoslyn/csc.dll`, Roslyn 4.3.1 (FileVersion 4.300.122.52613), run by the editor's bundled `NetCoreRuntime/dotnet.exe` |

The measured argument equals the project's C# 9.0 working ceiling (Spec #20 FR-CS-008 / §3.1.3), so the ceiling
and the host compiler's setting agree. Roslyn 4.3.1 itself accepts newer language versions; C# 9.0 is the version
Unity passes, not the compiler's maximum. No assembly overrides it.

### Example: `TacticalDirector.MatchEngine`

The build graph (`Library/Bee/1900b0aE.dag.json`) runs:

```text
"…\6000.4.9f1\Editor\Data\NetCoreRuntime\dotnet.exe" exec "…/6000.4.9f1/Editor/Data/DotNetSdkRoslyn/csc.dll"
  /nostdlib /noconfig /shared
  "@Library/Bee/artifacts/1900b0aE.dag/TacticalDirector.MatchEngine.rsp"
  "@Library/Bee/artifacts/1900b0aE.dag/TacticalDirector.MatchEngine.rsp2"
```

Line 446 of `Library/Bee/artifacts/1900b0aE.dag/TacticalDirector.MatchEngine.rsp` is `-langversion:9.0`. The `.rsp2`
is empty. `csc-invocation.txt` has the unabridged action.

## Method

A new full git worktree at `cd0d41d1` had no `Library`. `Assets/Scripts` was made a directory junction to the
worktree's own `src`, as in earlier host runs. Before the compile, the tracked tree was searched for compiler
overrides (table above). `Unity.exe -batchmode -nographics -quit` then compiled the project. Afterwards a script
read every `csc.dll` action from the build graph, opened each `.rsp` and `.rsp2` it passes, and asserted exactly one
language-version argument per `.rsp` and none per `.rsp2`.

The owner's open Editor was not used, and Unity MCP was not used. No EditMode run was made: this directory
records compiler arguments, not test results.

| File | What it is |
| --- | --- |
| `source-identity.txt` | Commit and tree hashes, worktree layout, the override search, times and exit code |
| `compile.txt` | Excerpt of the compile log: build summary, error and warning counts |
| `langversion-by-assembly.tsv` | One row per `csc.dll` action: assembly, owner, response-file path, line and value of the language-version argument, the file's SHA-256, and the kind of `.rsp2` |
| `csc-invocation.txt` | The full `TacticalDirector.MatchEngine` compiler action, the compiler's path, version and SHA-256 |
| `compiler-rsp.tar.xz` | All 127 `.rsp` files byte for byte as Unity wrote them; their SHA-256s are in the table |

The response files contain no user-profile paths, so they are retained unredacted. The `.rsp2` files hold the
worktree path, so they are summarized rather than retained.

## What this does not cover

- **Owner sign-off.** D5 closes only after the Platform Certification owner signs off on this evidence.
- **Other Unity revisions.** The value is measured for 6000.4.9f1. A Unity upgrade must repeat this check under
  the platform file's maintenance rule.
- **Player builds.** Only the editor's script compile was examined. No player build ran here, so the player
  compile's arguments are not recorded.

## Version History

| Version | Date | Notes |
| --- | --- | --- |
| 1.0 | December 4, 2026 | Created: clean compile at `cd0d41d1`; `-langversion:9.0` in all 127 compiler response files; no overrides. |
