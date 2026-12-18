# Remote branch cleanup disposition

**Created:** October 6, 2026  
**Purpose:** Record deletion candidates, preserve cited provenance, and track retained work branches.  
**Version:** 0.8

**Status:** EXECUTED October 6, 2026 — owner-authorized; both annotated archive tags published and verified; all eight candidate branches deleted; the fourteen retained snapshot refs remain. Deferred-work reviewer assignments remain open. **December 10, 2026:** a second audit of all 33 remote branches authorized seven more deletions, all executed and verified; see [December 10, 2026 audit](#december-10-2026-audit). **December 18, 2026:** the owner authorized deleting `ui-toolkit-t1` and deleted it on GitHub after this session's proxy refused the agent's attempt; the deletion is verified; see [December 18, 2026 deletion](#december-18-2026-deletion).

## Audited snapshot

Repository: `antonzymin-eng/Soccer-Manager-Pro`. Authoritative remote main:
`4103e6204e58542d4c3d5fca676f68b35240cc79`. The snapshot contains 22 branches.
The remote tag inventory was empty when checked. This record proposes eight deletions
(six without a new tag, two only after verified archive tags), with fourteen retained
branches. A branch opened to review this record is outside this snapshot.

The five merged candidates were checked through authoritative GitHub comparisons
against that main OID: each has zero commits ahead and its tip equals the merge-base.
This satisfies the remote/API alternative in the
[branch cleanup rule](../agent-guides/project-reference.md). No local ancestry claim
is made from a shallow checkout.

| Branch | Audited remote head | Disposition / next review |
|---|---|---|
| `BLOCKED-codex/a3.4-reapproval` | `ca344beb585366255f15faacf8ffbdf5ad474738` (October 6 snapshot) | Keep. October 30: user-requested Codex reconciliation merges main `068851a2`, preserves the five original branch-only commits and refreshes both design/review records. Normative work and independent-reviewer assignment remain open; see `a3.4-reapproval-review.md`. |
| `BLOCKED-ui/p5b-shell-foundation` | `509a9f5dc43878d134d4356146bc313ebe8062b5` | Delete after authorization and fresh ancestry/head check; merged PR #470. |
| `claude/fervent-ride-gmknin` | `f7f44b513f5b496ef0d9b2853c2920e49aeb6660` | Archive to annotated tag `archive/fervent-ride-gmknin`, verify remote tag, then delete after authorization; cited provenance, no PR. |
| `codex/spec20-unity-verification-drift` | `97966ddc5c8208a9f4dbd503a054cbf2ffb2cdbc` | Keep: 9 branch-only commits; owner to assign #20 reviewer at the next A3.4/KD-4 modernization review. |
| `codex/trace-variable-in-positioning-ai-system` | `7b39161dbe101805e019bcba1e789b360430c431` | Keep: open draft PR #434; PR author/reviewer resolves its disposition when #434 closes. **Update October 10, 2026:** PR #434 closed unmerged by owner decision D-05 (the work is re-authored on current `main` after W8 B→C, split into three parts). Keep the branch as rewrite reference until the re-authored formation/Duty PR lands, then delete after a fresh head check; the commits also stay reachable as `refs/pull/434/head`. **Update December 10, 2026:** the re-authored PR #543 merged November 16, 2026; the head is unchanged, so the branch is a December 10 deletion candidate. |
| `docs/p5b-lifecycle-identity-plan` | `705b5ff91eec5b98f490e2e53063a773fc647929` | Delete after authorization and fresh ancestry/head check; merged PR #479. |
| `evidence/a1c-green-arm` | `d689f2bfd2823f72fa646c0a3b92a2541fce3657` | Keep: A1c enforcement record explicitly prohibits deletion; project owner must resolve that policy before reconsideration. |
| `evidence/a1c-red-arm` | `d497a4d4c7248acc2d7c935cd7df7480f7956334` | Keep: A1c enforcement record explicitly prohibits deletion; project owner must resolve that policy before reconsideration. |
| `evidence/pr416-close-chance-retirement` | `adcf21bf36c07273f082053d3778693f4075bf2a` | Keep: PR416 ref-disposition ledger marks policy-retained/delete_now=false; project owner must resolve that policy before reconsideration. |
| `evidence/pr416-narrow-rolling-candidate` | `bb501a2128f9efbef5e98bffadb0d98214493e78` | Keep: PR416 ref-disposition ledger marks policy-retained/delete_now=false; project owner must resolve that policy before reconsideration. |
| `evidence/pr416-state-only-preforce-candidate` | `efa2f8946a9a6a8852946b97a8e4c7d55013b0bf` | Keep: PR416 ref-disposition ledger marks policy-retained/delete_now=false; project owner must resolve that policy before reconsideration. |
| `evidence/w8-stage-a-reclaim-split-20260926` | `73ca38bf8b6981a826946984284191d0253a6b84` | Keep: 3 branch-only commits; review reclaim-split harness and evidence before W8 archive cleanup. |
| `localization/l1-core-contracts` | `1b70f0dec10933509c381e3eda77352bd67d01a7` | Delete after authorization and fresh PR-ref check; superseded by #468 from the restart branch; closed unmerged PR #397 retains this exact head. |
| `main` | `4103e6204e58542d4c3d5fca676f68b35240cc79` | Keep: authoritative integration branch. |
| `measure/w8-clock-correction-six-seed-20260926` | `3aea8a4bf84ac2186742c296a2e572db0cfe8f2e` | Keep: 2 branch-only commits; review six-seed clock-correction measurement before W8 archive cleanup. |
| `measure/w8-possession-helper-equivalence` | `ba2c8e5b6022403f008ab3dcaf85ed32f0a435ce` | Keep: 3 branch-only commits; review possession-helper equivalence harness before W8 archive cleanup. |
| `measure/w8-stage-a-baseline` | `b6967b49eabfd836a5a330b90f4f1deaeddfa202` | Keep: 1 branch-only commit; review baseline workflow/evidence before W8 archive cleanup. |
| `measure/w8-stage-a-validation` | `ebc9de047bc141ddb0231bc6843a7aa6e481d348` | Keep: 1 branch-only commit; review validation workflow/evidence before W8 archive cleanup. |
| `ux/s0-gate-i-contract-completion` | `c6c1a105ed277e84ab20c08576f85657544b3726` | Delete after authorization and fresh ancestry/head check; merged PR #478. |
| `ux/s0-gate-i-implementation-handoff` | `15865e0f0e80702a5f12717fc45add2e5c97fe5f` | Delete after authorization and fresh ancestry/head check; merged PR #476. |
| `ux/s0-gate-i-owner-decisions` | `80f6d07aaa7933c8a501d9192bfe10ded078f5d4` | Delete after authorization and fresh ancestry/head check; merged PR #477. |
| `wiring/w12-evidence-repair` | `7dd81a9c842298927ac929d35e8caac12860a365` | Archive to annotated tag `archive/w12-evidence-repair`, verify remote tag, then delete after authorization; cited provenance, no PR. |

The seven deferred work branches (five W8, A3.4, and #20) remain unresolved.
A3.4 now has the user-requested October 30 author reconciliation by Codex; this
does not assign its independent reviewer or constitute reapproval.
The project owner is the disposition decision-maker and must assign a named reviewer
before the respective review trigger above; no independent-reviewer assignment or acceptance is claimed
here. Review each branch for salvage, integration, or archive retention, then update
this ledger before proposing deletion. Keeping them is a deferral, not completion.

A1c retention is owned by
[a1c-enforcement-evidence.md](a1c-enforcement-evidence.md).
PR416 retention is owned by
[ref-disposition.tsv](evidence/pr416-ref-archive/ref-disposition.tsv).

## Provenance archive mapping

| Historical branch | Proposed annotated tag | Required peeled commit |
|---|---|---|
| `claude/fervent-ride-gmknin` | `archive/fervent-ride-gmknin` | `f7f44b513f5b496ef0d9b2853c2920e49aeb6660` |
| `wiring/w12-evidence-repair` | `archive/w12-evidence-repair` | `7dd81a9c842298927ac929d35e8caac12860a365` |

The W12 tip retains ancestor `add310c94adbe0b4f452dfa5ec7108df1a63eab8`.
An authoritative API comparison from that ancestor to the tip returned zero commits
behind, four ahead, and the ancestor itself as merge-base.

The W12 census and checker retain their historical `salvaged_from` branch identifier
verbatim. Do not change
[w12-gate-firing-census.json](evidence/w12/w12-gate-firing-census.json)
or `EXPECTED_SALVAGED_FROM` in
[check_w12_evidence.py](../../tools/dotnet-ci/check_w12_evidence.py).
This ledger and the [W12 manifest](evidence/w12/README.md) explain the intended
branch-to-tag transition. The stale comparison was deliberately not cherry-picked;
retaining provenance does not approve that comparison or restore obsolete bundle files.

Use the following annotation messages verbatim (with normal tagger metadata).

### archive/fervent-ride-gmknin annotation

```text
Archive historical branch claude/fervent-ride-gmknin before branch deletion.
Preserve f7f44b513f5b496ef0d9b2853c2920e49aeb6660 and its history as cited provenance.
Content disposition: corrected H v0.2 incorporates the relevant work; this tag
preserves history and does not reinstate the stale approval claim.

Files citing this commit:
docs/design/s0-high-fidelity/README.md
docs/design/s0-high-fidelity/verify.cjs
docs/design/s0-high-fidelity/evidence/v0.2/walkthrough.json
docs/design/ux-validation-protocol.md
docs/design/ux-s0-pm1-journey.md
docs/tracking/file-manifest.md
docs/tracking/open-issues.md
docs/tracking/CHANGELOG.md

Disposition record: docs/tracking/branch-cleanup-disposition.md
```

### archive/w12-evidence-repair annotation

```text
Archive historical branch wiring/w12-evidence-repair before branch deletion.
Preserve 7dd81a9c842298927ac929d35e8caac12860a365 and ancestor
add310c94adbe0b4f452dfa5ec7108df1a63eab8 as cited provenance.
PR #432 salvaged the census and reconciled the evidence. The stale comparison
was deliberately not cherry-picked; this tag preserves history, not approval.

Files citing these commits or the historical branch:
docs/tracking/evidence/w12/w12-gate-firing-census.json
tools/dotnet-ci/check_w12_evidence.py
docs/tracking/w12-preregistration-reconciliation.md
docs/tracking/evidence/w12/README.md
docs/tracking/w6-controlled-ball-closeout.md
docs/tracking/CHANGELOG.md
docs/tracking/file-manifest.md

Disposition record: docs/tracking/branch-cleanup-disposition.md
```

## Execution gates

1. Obtain the project owner's explicit authorization for the two annotated tags and
   the eight listed candidate deletions. Record the authorization link/date here.
   Land this disposition record and the W12 manifest note before deleting branches.
2. Refresh remote heads and main. Stop for any candidate whose head has changed.
   Repeat authoritative remote/API ancestry comparisons for the five merged branches.
   If using local Git instead, fetch full history and run
   `tools/dotnet-ci/check_branch_ancestry.py` against fresh remote-tracking main;
   a shallow clone or an indeterminate result is not accepted.
3. Recheck that `refs/pull/397/head` on the remote equals
   `1b70f0dec10933509c381e3eda77352bd67d01a7` before localization deletion.
   Confirm PR #397 remains the retained reference for the superseded branch.
4. Create annotated tags at the exact two commit OIDs above using the recorded
   annotation messages, and push those two tag refs explicitly. Do not replace a
   pre-existing tag: inspect and reconcile any collision before continuing.
5. Run `git ls-remote --tags origin` after pushing. For each tag require both its
   published tag-object OID and its `refs/tags/<name>^{}` peeled commit entry.
   The peeled commit must equal the required commit above. Fetch/inspect the tag
   object to confirm it is annotated and has the recorded message. Record the
   observed tag-object OIDs and peeled OIDs here. A locally existing tag alone
   is insufficient; an annotated tag's object OID differs from its commit OID.
6. Delete only the eight table candidates, each conditioned on its expected remote
   head. For Git use the explicit lease form below once per candidate; never use
   wildcard deletion. An equivalent API operation must reject a moved head.
7. Query the remote again: all eight candidate branch refs must be absent; the
   fourteen retained snapshot refs must still exist; both archive tags must still
   peel to the required commits, and PR #397 must retain its recorded head.
   Record actual results and any concurrently moved retained heads. Update the
   status, W12 manifest note, and CHANGELOG with the completed transition.

```bash
git push --force-with-lease=refs/heads/<branch>:<audited-head> origin :refs/heads/<branch>
```

Deletion of the two provenance branches is blocked independently until their
respective tag is verified remotely. Deletion of the six other candidates does not
depend on the archive tags but still requires authorization and its own fresh checks.

## Execution record

| Event | State / evidence |
|---|---|
| Owner authorization | Granted October 6, 2026 by the project owner in Claude Code session <https://claude.ai/code/session_01KpfRDP45frQeE3nmRAtrqi>, covering the two annotated tags and the eight candidate deletions. Recorded after the landing below, not before it as gate 1 asked. |
| Disposition record landed | PR #480 merged October 6, 2026 at main `5cd8ad5869b4954e5aaa4afdece5febf0d1872d8` from head `339aa90c5cd2c5491eb5ad5d9513dcad9eaa08fc` (CI run 37397655542: ten executed jobs green, Unity tests skipped). |
| Pre-execution checks (gates 2–3) | Before the PR #480 merge, on a full-history (non-shallow) fetch: all 22 audited heads unchanged; `tools/dotnet-ci/check_branch_ancestry.py` reported ANCESTOR for all five merged candidates against `refs/remotes/origin/main` at the audited `4103e620`; `add310c9` is an ancestor of the W12 tip (4 commits); `refs/pull/397/head` = `1b70f0dec10933509c381e3eda77352bd67d01a7`; remote tag inventory empty. After the merge and immediately before tag publication, a fresh `ls-remote` showed `main` moved only to the merge commit `5cd8ad58`, a descendant of `4103e620`, so each ancestry result holds for the refreshed main; the 21 non-main audited heads were unchanged, `refs/pull/397/head` was unchanged, and the tag inventory was still empty. The checker itself was not re-run against `5cd8ad58` before deletion; when this record was written it was re-run against `5cd8ad58` with the five audited OIDs and reported ANCESTOR for all five. |
| Archive tag publication and remote verification | Published from the owner's host (the automation session's Git credential is limited to its own branch and received HTTP 403). `archive/fervent-ride-gmknin`: tag object `47e915f2ecbccb6119ed37bfb1c772ca36b0857f`, peeled `f7f44b513f5b496ef0d9b2853c2920e49aeb6660`. `archive/w12-evidence-repair`: tag object `0bbc576e88346cb08316db193c02909cd2343191`, peeled `7dd81a9c842298927ac929d35e8caac12860a365`. Both published tag objects were fetched and inspected: type `tag` (annotated), message bodies byte-identical to the annotations above. |
| Candidate branch deletions | All eight deleted from the owner's host with the per-candidate `--force-with-lease` form above; each reported `[deleted]` and none was rejected. The two provenance branches were deleted only after both tags verified. The PR #480 review branch `docs/branch-cleanup-disposition` (outside the snapshot, merged) was also deleted with an expected-head lease at `339aa90c`. |
| Post-delete remote verification | `git ls-remote origin` after deletion: all eight candidates absent; the thirteen retained non-main refs match their audited heads exactly; `main` = `5cd8ad58` (moved only by the PR #480 merge); 14 branches total; both archive tags peel to the required commits; `refs/pull/397/head` = `1b70f0dec10933509c381e3eda77352bd67d01a7`. No concurrently moved retained head. |
| Deferred-work reviewer assignments | Pending project-owner decision |

## December 10, 2026 audit

Authoritative remote main: `784459405b0459f087cc1ac28ef455aece29474a`. The snapshot holds
33 branches: `main` and 32 others. The checkout was non-shallow
(`git rev-parse --is-shallow-repository` = `false`). Claude Code ran the audit, and Codex
checked it independently against GitHub PR history and main. The project owner authorized
the seven deletions below in the Claude Code session on December 10, 2026.

None of the seven tips is an ancestor of main, so none is deleted on ancestry grounds.
Each is deleted because an exact copy of its tip is retained elsewhere, or because its
content is reachable from main. Where the reason is a main commit,
`tools/dotnet-ci/check_branch_ancestry.py` reported ANCESTOR for that commit against
`refs/remotes/origin/main` at `78445940`.

| Branch | Audited remote head | Reason for deletion |
|---|---|---|
| `review/pr539-restore-mutant-20261105` | `91f95b269b4988ebd883a80c4599df95350dd496` | Test-only mutation kill-check for #539; PR #541 closed. `refs/pull/541/head` equals the head. |
| `claude/vibrant-albattani-p1auer` | `702d84a200c764bea454d418d161a9808b7957f1` | PR #484 closed as superseded by #487 (merged October 8, 2026). `refs/pull/484/head` equals the head. |
| `codex/trace-variable-in-positioning-ai-system` | `7b39161dbe101805e019bcba1e789b360430c431` | The v0.4 retention condition is met: the re-authored PR #543 merged November 16, 2026. `refs/pull/434/head` equals the head. |
| `backup/beautiful-dirac-96f5e0` | `1fefe9a155833512c7c736190a216863157eb17f` | Loopback HTTP lingering-close fix, superseded by #507 (merge `ee37119d`, ANCESTOR). |
| `backup/trusting-wiles-e7422e` | `cab0a49c680db23be9dad06f6e778a863f3bc9f1` | Match-server lingering-close fix, superseded by #507 (merge `ee37119d`, ANCESTOR). |
| `backup/determined-gould-474193` | `ca5fa3f35dcb9c9739ea041b5931ba56e118cf09` | Malformed-GUID check; #526 (merge `9be79639`, ANCESTOR) lists `ca5fa3f3` among its consolidated branches. |
| `backup/stash-4-pre-pr400` | `691b42824260c4f995e0d4a10214d46f790af255` | Stash with no untracked-file parent and no staged changes. All seven changed files are byte-identical to `2c2d3e6c` (ANCESTOR). |

The other 25 branches are kept. Retention owners above (A1c, PR416, the W8 rows) still
apply. The reasons added by this audit are:

- **Unlanded work, no open PR:** `claude/confident-ptolemy-q5kkq1` (PM-2 probes and
  pinned-host evidence, shot/goalkeeper pilot, ERR-006-005/006), `ccr-8bf38eb9-dvp6nz`
  (#7 P1c perception geometry cache and tests; merge held for the pinned host),
  `codex/ui-toolkit-t1` (T1 components and gallery), and `claude/sleepy-mendel-ud1i9z`
  (18 stale design-supplement Status headers, still stale on main).
- **Alternate or unmerged implementations:** `work` at `11e00710` (a #441 implementation
  different from #577), `codex/441-header-reachability` (the 60 Hz cadence experiment;
  #574 landed its lifetime fix), `codex/header-reachability-441` (nine paths differ from
  main, including engine and test code), and `codex/p7b-independent-bindings` (P7b shipped
  through a different design; its presenter, binding tests and notes are not on main).
- **Evidence cited from main or held nowhere else:** `codex/movement-arrival-braking-plan`
  (three links from main), `codex/ui-toolkit-t0a` (the T0a spike cited by host evidence),
  and `codex/w13-frozen-measurements-20261113` (a 669-file checkpoint absent from main).
- **Backups with file versions found on no other remote branch:**
  `backup/stash-0-err-001-007-draft` (untracked `MatchEngineGoalFrameRestartTests.cs` and
  its `.meta`), `backup/stash-1-unity-regen` (`Packages/packages-lock.json`),
  `backup/stash-2-unity-ai-packages` (manifest and lockfile pinning AI Assistant
  2.20.0-pre.1 and AI Inference 2.6.1), and `backup/stash-3-spec40-pre-switch`
  (73 untracked files, 18 versions never on main).

Deletion uses the per-candidate lease form from the October gates, which rejects a moved
head. Branches are never deleted with wildcards.

### December 10 execution record

| Event | State / evidence |
|---|---|
| Record pushed | PR #578 opened with this audit before any deletion. The deletions ran before the PR merged, so this record does not claim the October gate-1 order (land first). |
| Pre-delete check | A fresh `git ls-remote origin` showed all seven audited heads unchanged, `main` at `78445940`, and `refs/pull/541/head`, `refs/pull/484/head` and `refs/pull/434/head` equal to the three closed-PR tips. |
| Deletions | Each branch was deleted with `git push --force-with-lease=refs/heads/<branch>:<audited-head> origin :refs/heads/<branch>`. All seven reported `[deleted]`, and none was rejected. |
| Post-delete check | `git ls-remote origin`: the seven are absent. The 25 retained audited branches, `main` (`78445940`) and this PR's branch match their pre-delete heads exactly, 27 branches in all. The three PR refs still equal the deleted tips. |

## December 18, 2026 deletion

The project owner authorized this deletion in a Claude Code session on December 18, 2026, after
choosing `codex/ui-toolkit-t1` over this rewrite for UI Toolkit T1
([presentation design §4.4](ui-toolkit-presentation-design.md#44-t1-implementation-status)).

| Branch | Audited remote head | Reason for deletion |
|---|---|---|
| `ui-toolkit-t1` | `6bd478d249e4f30c0f4068ae4bc5a784c2c8ca63` | A single-commit rewrite of the T1 components and gallery (`6bd478d2`), superseded by `codex/ui-toolkit-t1`, which merged main `0af83dd2` at `399803a2` and is now at `f8ac60cd`. No pull request was opened, no host session exercised it, and no code from it was carried over. |

**No copy is retained on the remote.** Unlike the December 10 deletions, the head is not an
ancestor of main, no other branch contains it, and no `refs/pull/*/head` holds it. Once the branch
was deleted, `6bd478d2` is reachable only from local clones that fetched it, and GitHub may
garbage-collect it. The owner accepted this when authorizing the deletion. The review of the rewrite is
not recorded in the repository. Its one finding that applies to the retained branch, that Unity's
default runtime theme can outrank the component selectors, is a check in the
[T1 host procedure](../agent-guides/ui-toolkit-t1-host.md#pinned-host-procedure).

### December 18 execution record

| Event | State / evidence |
|---|---|
| Pre-delete check | `git ls-remote origin` on December 18, 2026 showed `refs/heads/ui-toolkit-t1` at the audited head and no `refs/pull/*/head` equal to it. The GitHub API listed no pull request from this branch in any state. |
| Agent attempt | Refused by the session's GitHub proxy: `git push --delete` disconnected on four attempts, and `DELETE git/refs/heads/ui-toolkit-t1` returned HTTP 403. The branch was not deleted. |
| Earlier reports | Two earlier reported deletions had not taken effect on this repository; the cause was not established. At 23:36 UTC `git ls-remote`, `git/matching-refs/heads/ui-toolkit` and the branch list still showed the branch at the audited head. |
| Deletion | **Done:** the owner deleted the branch in the GitHub web interface on December 18, 2026. |
| Post-delete check | **Passed, 23:37 UTC:** `git ls-remote origin refs/heads/ui-toolkit-t1` returns nothing; no remote ref holds `6bd478d2`; `git/matching-refs/heads/ui-toolkit` returns no ref and the branch list omits `ui-toolkit-t1`. The remote holds 28 branches, down from 29. `main` (`0af83dd2`), `codex/ui-toolkit-t1` (`fd8856d9`), `codex/ui-toolkit-t0a` (`b9c17075`) and `claude/zen-dijkstra-tpq2hu` (`fd8856d9`) are unchanged. The other 24 heads were not compared one by one. |

## Version history

| Version | Date | Change |
|---|---|---|
| 0.1 | October 6, 2026 | Initial audited dispositions, annotated archive messages, remote verification and authorization gates; execution pending. |
| 0.2 | October 6, 2026 | PR #480 review correction: W12 annotation adds the W6 pre-registration closeout provenance citation and the CHANGELOG/file-manifest references; execution remains pending. |
| 0.3 | October 6, 2026 | Execution recorded: owner authorization, PR #480 landing, pre-execution checks (ordering against audited and refreshed main stated), published tag-object and peeled OIDs, eight lease-protected deletions and post-delete remote verification. Audited table and gates unchanged. |
| 0.4 | October 10, 2026 | PR #434 closed unmerged under owner decision D-05; `codex/trace-variable-in-positioning-ai-system` kept until the re-authored formation/Duty PR lands, then deleted after a fresh head check. |
| 0.5 | October 30, 2026 | Record user-requested A3.4 author reconciliation with main `068851a2`; preserve the audited snapshot and retention, with independent review and reapproval still open. |
| 0.8 | December 18, 2026 | `ui-toolkit-t1` deletion executed by the owner in the GitHub web interface and verified: the ref is absent, no remote ref holds `6bd478d2`, 28 branches remain. |
| 0.7 | December 18, 2026 | Record the owner-authorized deletion of `ui-toolkit-t1` (`6bd478d2`), the rewrite superseded by `codex/ui-toolkit-t1`. No copy is retained on the remote. The agent's attempt was refused by the session's GitHub proxy; deletion and the post-delete check are pending, by the owner. |
| 0.6 | December 10, 2026 | Add the December 10 audit of all 33 remote branches: seven owner-authorized deletion candidates with audited heads and reasons, and the reasons for keeping the other 25. Mark the #434 retention condition as met. Record the execution: seven lease-protected deletions and the post-delete remote check. |
