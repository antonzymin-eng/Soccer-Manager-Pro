# Pinned-host Unity validation — PR #602 head `1598497c`

**Captured:** December 27, 2026, 03:27–03:41 UTC.\
**Created:** December 27, 2026.\
**Purpose:** The host evidence PR #602 (match highlights design and the substitution message fix) owed before merge: a Unity 6000.4.9f1 compile, and EditMode for the ClientApp assembly, at the branch head.\
**Host:** the owner's Windows 11 machine, Unity 6000.4.9f1 (f7258d6eebbe), Mono, batch mode. This is the certified host. The owner's Editor and checkout were not used.\
**Source:** `1598497c1f012f81c5e7b955cba4e18c9e1c3190` (`src` tree `4e6ff26a`), which contains `main` at `de90eb0f`. `source-identity.txt` gives every tree hash, the worktree layout, and run times and exit codes.\
**Integrity:** `SHA256SUMS` covers every other file in this directory and is verified by `tools/dotnet-ci/check_evidence_manifests.py`.

## Result

| Check | Result |
| --- | --- |
| Compile, empty `Library` | `Tundra build success`, **0 `error CS`**, 82 `TacticalDirector.*` assemblies, only the six known warnings, none in `src/client-app` (`compile.txt`) |
| EditMode, `TacticalDirector.ClientApp.Tests` (whole assembly) | 330: 325 passed / **0 failed** / 5 skipped (opt-in diagnostics) |

Both Unity processes exited 0. Nothing was rerun. `TD_HIGHLIGHT_DIAGNOSTIC` was unset.

Against the December 26 host run of the same assembly (`../host-pr600-300b69f9-20261226/`), no existing case changed
result or disappeared. The PR adds eight cases: seven substitution-message cases, all passing, and the new
`S0HighlightDiagnosticTests`, which is the fifth skip.

## What this run does not show

- **The messages on screen.** EditMode checks their text through the client's presenter. Nobody looked at them in a
  running player, and the wording still needs owner approval.
- **The highlight measurement on Unity.** `S0HighlightDiagnosticTests` was skipped, so the draft's highlight counts and
  viewing times remain Linux figures.
- **Speed above 10×.** The Unity player's sustained speed at 20× and 30× is still unmeasured.
- **Save-byte neutrality (T-CP-NEU-001).** That test is compiled only outside Unity, which is why Linux has one more
  pass (326).
- **The other assemblies' tests, and a player build.** The assemblies compiled, but only `ClientApp.Tests` ran.

## Files

| File | Content |
| --- | --- |
| `source-identity.txt` | Commit, tree hashes, worktree layout, run times and exit codes |
| `compile.txt` | Unity version, build summary, assembly count and warnings |
| `editmode-summary.txt` | Command, totals, skips, the added cases, and the comparisons with December 26 and with Linux |
| `editmode-clientapp-results.xml.xz` | The full NUnit 3.5 XML of the run |
| `run-editmode.sh.txt` | The script that ran the EditMode assembly, the same as in the PR #601 receipt |

Host paths in every file are replaced by `<worktree>` and `<log-dir>`.
