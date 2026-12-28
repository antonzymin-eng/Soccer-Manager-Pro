# Path to Playable — Implementation Roadmap

**Last Updated:** December 28, 2026 — v1.35: D-25 records the approval of the rating and positions amendment, and the wider spread of youngsters.

**Last Updated (prior):** December 28, 2026 — v1.33: D-18 and D-19 are on main with D-20 to D-23, and the After PM-2 list points to the agreed build order. No decision changed.

**Last Updated (prior):** December 27, 2026 — v1.32: D-23 records the owner's answers on clubs, transfers and skipping ahead.

**Last Updated (prior):** December 26, 2026 — v1.31: D-22 records the owner's decisions on tactics and team in careers.

**Last Updated (prior):** December 26, 2026 — v1.30: D-21 records eight more owner decisions. The game design map now says what must be ready before PM-3 is built.

**Last Updated (prior):** December 26, 2026 — v1.29: D-20 records the owner's PM-3 order in two parts and four product decisions. PM-2 is unchanged.

**Last Updated (prior):** December 25, 2026 — v1.28: Owner decisions D-18 and D-19. After PM-2 and before PM-3's transfer screens, a fast match sim replaces the quick-sim for every unwatched career match and produces full player and team analytics ([design](fast-match-sim-design.md)). D-19 sets how daily time, training load, people and rivalries work around the matches ([design](career-world-design.md)). The owner played the PM-2 build to matchday 5 ([notes](pm2-owner-play-notes.md)); checklist item 4 stays open without a verdict.

**Last Updated (prior):** December 23, 2026 — v1.27: Owner decision: the match highlights viewing mode joins the depth phase's presentation tranche ([draft design](../design/ux-match-highlights.md)). PM-2 and PM-3 scope and the order of the depth phase (D-15) are unchanged.

**Last Updated (prior):** December 24, 2026 — v1.26: C6's backlog count reflects #43's assembly. Its one review finding stays deferred, now to #43 T3.

**Last Updated (prior):** December 22, 2026 — v1.25: Checklist items 2 and 3 are **done at `f87c1915`**: the pinned-host acceptance season and the two-process quit-and-resume both returned `PASS` ([receipt](evidence/host-pm2-accept-f87c1915-20261222/README.md)). PM-2 is **not yet accepted**: owner play (item 4) and S1's participant round (item 5) are open.

**Last Updated (prior):** December 21, 2026 (later) — v1.24: Checklist item 1 is **done**: the owner merged the Squad and Availability screens in PR #595 (`ed642d33`). Items 2 and 3 are next and have no remaining blocker; the acceptance head is the owner's choice. At `ed642d33`, `bash tools/pm2-acceptance/check-driver.sh` gave `HARNESS OK` (exit 0) on Windows Git Bash with .NET SDK 8.0.425, against the rebuilt ClientApp assemblies. It is not a Unity compile, so driver v2.6 is still uncompiled by Unity.

**Last Updated (prior):** December 21, 2026 — v1.23: The pinned-host compile and keyboard checks for the PM-2 Squad and Availability screens pass at `1b7c8810` ([receipt](evidence/host-pm2-1b7c8810-20261221/README.md)). Checklist item 1 closes when the owner merges the candidate.

**Last Updated (prior):** December 21, 2026 — v1.22: The PM-2 Squad and Availability UGUI candidate is under review. Checklist item 1 requires a pinned-host compile and keyboard smoke check.

**Last Updated (prior):** December 20, 2026 — v1.21: Career-lane item 4: UI Toolkit T1 used both host sessions without meeting its exit ([session 2 receipt](evidence/host-t1-80bfac6c-20261220/README.md)). Under [§4.1 rule 4](ui-toolkit-presentation-design.md#41-pm-2-dependency-and-fallbacks) the season screens not yet built proceed in UGUI, and rule 5 keeps them there through PM-2 acceptance. T1 continues off the PM-2 path. The owner accepts the release by merging the receipt.

**Last Updated (prior):** December 12, 2026 (later) — v1.20: Checklist items 2 and 3 now have a [host runbook](pm2-acceptance-host-runbook.md) for one booking, with acceptance driver v2.6 (revised after Codex's reviews of `4e736d8`, `5f0be99`, `e45acfb`, `458d740`, `6ceb5f3` and `8e6dead`), which reads back the on-screen standings and runs a two-process quit-and-resume. Two host-free locks landed in `ClientApp.Tests`: an in-process `ManagedThroughEngine` resume and FR-SN-007 order on the rendered standings cells. No item is marked done; final-head acceptance stays open.

**Last Updated (prior):** December 12, 2026 — v1.19: Status sync to main `7463566`. PM-2 stays the next milestone. The December 10 pinned-host Career Home season at `239fdead` and the Linux cross-process resume probe are recorded as evidence. The 114 minutes is one measured run, and the 1.5–2× allowance is kept. Final-head acceptance stays open. New PM-2 acceptance checklist: remaining screens, final-head run with visible tie-break ordering, Unity quit-and-resume, owner play and S1's two participants. The season-end board verdict is recorded as a gap in the Unity run only; the Linux session probe checked it. T0b merged and T1 is the next UI gate; no T1 session is recorded without a receipt. PM-1 credits the accepted S0 demo and keeps team and formation selection open. E5 is dated, with future re-baselines kept. The C# version check is complete. The #441 repairs (PRs #574 and #577) are recorded, #441 stays open, and W9 keeps all three gates. §8 follows D-17. No decision changed.

**Last Updated (prior):** December 9, 2026 — v1.18: The PM-2 join now states D-17's condition (current quick-sim constants, scale mismatch stated as a known limitation) instead of the mean bar it replaced; step 11 already did. Flagged by the shot → goalkeeper review. No decision changed.

**Last Updated (prior):** November 30, 2026 — v1.17: The owner approved T0b at `e9a21326`. The #38 and master plan §3.4 amendments take effect on landing. Mixed Match View remains gated at T4.

**Last Updated (prior):** November 30, 2026 — v1.16: T0b text passed technical review and awaits owner approval. The branch proposes amendments to #38 and master plan §3.4. Mixed Match View remains gated at T4.

**Last Updated (prior):** November 30, 2026 — v1.15: UI Toolkit T0a reached a go/no-go in host session 2: **Go** for screens built wholly in UI Toolkit, so the career lane is not released to UGUI. T0b is next. Shared focus with UGUI on one screen is not yet shown and gates T4 only.

**Last Updated (prior):** November 24, 2026 (later) — v1.14: Owner decision D-17. The quick-sim keeps its current constants; the engine/quick-sim scale mismatch is a known PM-2 limitation; no refit before PM-2. Engine lane item 4 is closed.

**Last Updated (prior):** November 24, 2026 — v1.13: Engine lane item 4 ran and FAILED. With the shipped constants, KD-8's mean bar fails on the PM-2 engine (~10 goals/match), and the authorized refit also fails because of KD-7's `LambdaMax` clamp. No refit landed; owner decision ([open issue](open-issues.md#pm2-quick-sim-scale-mismatch)).

**Last Updated (prior):** November 20, 2026 — v1.12: Record the #44 T3 implementation and its fixture outcome contract.

**Last Updated (prior):** November 20, 2026 — v1.11: Record owner decision D-16: UI Toolkit becomes the client rendering technology for menus and management screens, with UGUI kept for the match pitch and effects-heavy pieces. The migration starts now, alongside PM-2 (Q1); the #38 amendment and the remaining questions are open in the [UI Toolkit presentation design](ui-toolkit-presentation-design.md).

**Last Updated (prior):** November 20, 2026 — v1.10: C3's Career Home standings are paged for keyboard reach at 200% (the #551 fix), after a second pinned-host run at `52d1f000` found them unreachable by keyboard. C3 row updated.

**Last Updated (prior):** November 20, 2026 — v1.9: Step 9 and the engine lane now cite the [post-C #441 diagnosis](header-reachability-441-counters.md#67-current-main-rerun--november-20-2026). #441 remains open and gates W9.

**Last Updated (prior):** November 20, 2026 — v1.8: C4 complete. Career startup checks 6–8 passed on the pinned host ([`52d1f000`](evidence/host-52d1f000-20261120/README.md)) and the tracked scene now starts with Career on. C4 row updated.

**Last Updated (prior):** November 19, 2026 — v1.7: C3 records the latest completed round scores and aligned league standings with goal difference. Pinned-host layout and Play checks remain open.

**Last Updated (prior):** November 19, 2026 — v1.6: Status sync. #434 (PR #543) merged November 16 and #440 A′ (PRs #544, #549) merged November 19 (UTC); step 3 is complete. The step 4 quick-sim check now waits only on career-lane item 5 (#44 T3). Step 3 updated.

**Last Updated (prior):** November 19, 2026 — v1.5: C3 schedule compiled, played and keyboard-checked on the pinned host; the 200% reach gap is fixed by fixture-list paging. Squad screens and the startup scene's remaining UX checks stay open. C3 row updated.

**Last Updated (prior):** November 19, 2026 — v1.4: C4 career shutdown cancellation merged (PR #550) and accepted on the pinned host; its open issue is archived. Career startup stays opt-in pending the startup checks. C4 row updated.

**Last Updated (prior):** November 19, 2026 — v1.3 — Reconciles C3 and C4 with PR #550 startup and shutdown changes. C3 records the schedule candidate and the remaining host and UX checks.

**Last Updated (prior):** November 19, 2026 — v1.2 — C3 fixture list and calendar implemented in the opt-in Career Home view. Pinned Unity validation and squad screens remain open.

**Last Updated (prior):** November 18, 2026 — v1.1: #440 A′ six-seed characterization (0/29 same-frame regains after, 24/24 before; regain mostly deferred, reported not gated) and pinned-host Unity pass recorded on PR #549. Step 3 updated.

**Last Updated (prior):** November 18, 2026 — v1.0: #440 A′ implemented on branch `claude/440-a-prime` (`ERR-014-011`, #14 §3.6.5.8): geometry knock plus same-frame carrier fence, correctness tests passing; D1 characterization and pinned Unity pending. Step 3 updated.

**Last Updated (prior):** November 18, 2026 — v0.99: #440 owner decision D1 cuts #440 to A′ (geometry-derived BallLoose knock plus one-frame carrier fence, correctness acceptance only); the Stage B 48-run experiment and its caps are withdrawn. PR #544 merges main; its branch-local v0.93 entry is kept. Step 3 updated; scope and order otherwise unchanged.

**Last Updated (prior):** November 16, 2026 — v0.98: PR #539 merges main `75485fca` (PR #543); both histories kept, the PR's duplicate v0.89–v0.94 labels are branch-local #539 records. Scope, order and status unchanged.

> **November 10 — #434 implemented and measured (v0.94):** [Draft PR #543](https://github.com/antonzymin-eng/Soccer-Manager-Pro/pull/543) implements kickoff-only formation/Duty. [Evidence](evidence/formation-duty-20261109/README.md): all six default pairs are exact after approved structural layout alignment; 90 primary matches and the full Linux gate pass. Non-default football metrics are descriptive with material scoring changes; owner review and pinned Unity validation remain open. Formation-aware lineup selection/runtime switching remain follow-ups. #440 stays independent and requires its Stage A owner decision before any gameplay fix.

> **November 12 — W8 C closeout (v0.93):** W8 C merged in PR #542 on November 6 as `d4b026aa`, with its paired Linux comparison complete and pinned-host Unity checks passed at `fdbbff5a`: **939 passed / 0 failed / 16 skipped / 1 existing inconclusive** ([receipt](evidence/host-w8c-fdbbff5a-20261106/README.md)). Step 8 and engine-lane item 2 now record that closeout; the November 6 outstanding-host note below is superseded.
> **November 10 — #440 Stage A complete (v0.93, branch-local):** [Draft PR #544](https://github.com/antonzymin-eng/Soccer-Manager-Pro/pull/544) measures main independently of #434. [Evidence](evidence/ball-loose-stage-a-20261110/README.md): exact observer neutrality, 37/37 passive same-frame carrier regains, complete endpoint/censor accounting and full Linux gate pass. This is not a gameplay landing. Fix mechanism, proposed parameter and scoped no-regain policy await owner decision; pinned Unity remains pending.

> **November 6 — W8 C implementation authored (v0.92):** snapshot v28 and the law/restore/feet-guard implementation are in the [C validation record](w8-c-implementation-results.md). Pinned-host compile and whole MatchEngine EditMode remain open; this is not C closeout.

> **November 5 — roadmap v0.97:** client plan v0.42 citation sync; scope/order/status unchanged.

> **November 5 — roadmap v0.95:** PM-3 transfer and finance screens (D-13): Gate A audit and design recorded (`ux-s2-transfers-finances.md`; owner answers: estimated value, no autosave after a transfer, no counter figure) and the host-free client half landed (client design §5-P8). The Unity pages follow the P7b host compile.

> **November 5 — Pre-C re-review (v0.91):** Merge main #537 without losing either evidence set (37 registered directories). The shared analysis rule 1.1 excludes abstract BallLoose outcomes and censors follow-up at the recorded full-time whistle as well as capture end; all 126 release decisions and 12 selected windows remain unchanged. Unity CI skips downloading this capture while retaining other LFS payloads. The two same-frame opponent receptions remain a C football-realism review question. Capture and frozen analysis policy are unchanged.

> **November 4 — roadmap v0.94:** D-13 partly decided by the owner: clubs start with a transfer budget (ERR-040-004, landed), PM-3 includes transfer and finance screens, and the regen drift is measured (`career-drift` instrument; the genesis strength gap halves in ~11 seasons and is gone by ~23–24). Content, competitions, exclusions, the regen fix and revenue tiers remain pending.

> **November 4 — roadmap v0.93:** at the owner's request the parked D-P7-6 draft (v0.11) gains §11, 14 unreviewed items carried forward from the superseded parallel draft on `claude/eloquent-dijkstra-o8q4gh` (`148a01a`). Still PARKED; no scope or ordering change.

> **November 4 — roadmap v0.92:** the owner confirmed the D-11 answers quoted in D-P7-6 §2.1/§2.2 and parked the D-P7-6 technical draft (v0.10 = v0.9 content, status PARKED). No re-review or revision until #34 T0 is scheduled. PM-2 scope and ordering unchanged.

> **November 4 — roadmap v0.91:** following failed D-P7-6 AR-3, the owner deferred both interactive career matches and coach delegation until staff ships. PM-2 retains Career Home engine-backed round resolution; #34 stays in its later tranche. The deferred contract uses queued simulation-thread coach policy and deterministic opponent-profile variety. v0.9 proposes the review fixes; independent re-review/technical approval remain due. Client design v0.36 and the S1 task authority follow the revised PM-2 scope.

> **November 4 — roadmap v0.90:** canonical D-P7-6 v0.8 restores explicit replay/finalizer/drain acceptance locks and records owner-answer provenance plus author self-review. Independent adversarial review and final technical approval remain due. The existing opt-in career shutdown wait is indexed in open issues.

> **November 4 — roadmap v0.89:** D-11 records confirmed selected-coach delegation, same-match completion, adaptive opponent, no in-match save and finish/save/exit. Canonical amendment v0.7 remains PROPOSED. P7b opt-in binding code exists; pinned-host acceptance remains due. Recruitment is deferred.

> **November 4 — Pre-C review closeout (v0.90):** Retain all per-tick digest bytes in the committed LFS capture; pointer-only hygiene checks verify strict LFS reference OIDs without bulk downloads. Portable replay/rebuild commands and analysis rule 1.1 are frozen before C. Abstract BallLoose tackle outcomes are excluded from physical touches; all 126 release decisions and 12 selected windows remain identical. Both same-frame clearings are explained by executor-before-first-touch ordering. [Reviewed control](evidence/pre-c-control-20261104/README.md). No gameplay change or new full-match capture.

> **November 4 — Pre-C control complete (v0.89):** Linux .NET control at `1d3cebf3` reproduces all six adopted post-law W8 B digests in both plain and observed runs. The source/runtime/configuration and exact-touch/team observer are frozen; all six full digest, ball and event streams match. [Evidence](evidence/pre-c-control-20261104/README.md). W8 C is the next engine item.

> **November 3 — consolidated roadmap v0.88:** PRs #532/#533/#534 reconciled with main #535. The current sequence is the November 3 ratified revision below; D-11 uses the November 2 no-mid-match-save amendment. D-P7-6 v0.6 remains PROPOSED. The #526 host technical gap is resolved; its process exception is archived.

> **November 3 — §5.1a ordering ratified (v0.87):** Anton Zymin ratified the revised §5.1a work sequence. It is now the ordering authority; the §5.1 step table keeps exit criteria and history. Contracts it names (for example D-P7-6) still need their own approval, and the parked Early Access list stays parked (D-14).

> **November 3 — no Early Access planned (v0.86):** the owner decided D-14 (no Early Access at this time; release work parked until a release-readiness checkpoint), D-08 (PM-2 engine = W8 C + #434/#440; W9/W10 do not block PM-2), D-09 (ERR-030-034's shape gap recorded as a known PM-2 limitation), D-10 extended (saves breakable until that checkpoint) and D-13 reframed as PM-3 product scope. §5.1a is revised: PM-2 and PM-3 are owner-played milestones, then a depth phase (order D-15, decided at PM-2). The November 2 after-PM-2 Early Access list is parked, not deleted.

> **November 3 — #526 post-merge host validation done (v0.85):** Unity 6000.4.9f1 compile of PR #526's final head `ea84be27` passed with 0 `error CS`, and EditMode had 0 failures (207 passed, 4 opt-in skips). Its `src`, `Packages`, `ProjectSettings` and `Assets` trees are identical to `4bcc2ae`. Evidence: [`host-ea84be27-20261103`](evidence/host-ea84be27-20261103/README.md).

> **Historical record, November 2 — §5.1a ratified; D-11 amended; D-P7-6 amendment draft (v0.85, branch-local #534):** Anton Zymin ratified [§5.1a](#51a-working-sequence-to-early-access--november-2-2026) as the ordering authority; the §5.1 step table is kept as the record of steps 1–12. **D-11 amended the same day:** PM-2 managed fixtures are interactive, but there are **no mid-match saves**; quitting a match abandons it and returns to Career Home with the round unplayed, and the starting eleven stays automatic. The D-P7-6 technical contract is now a PROPOSED #30 amendment draft, [`d-p7-6-interactive-career-match-amendment-draft.md`](d-p7-6-interactive-career-match-amendment-draft.md) v0.6 (historical; no save-format change).

> **November 2 — working sequence to Early Access (v0.84; ordering PROPOSED, owner decisions recorded):** main is `4bcc2ae` (PRs #526, #527, #529 and #530 merged; no file difference from `9be7963`). Register corrections: **D-10 is DECIDED** (October 18, saves breakable through PM-3, as `interactive-unity-client-design.md` §5-P7 already recorded). New owner decisions **D-11** (PM-2 managed fixtures are interactive; unfinished matchdays resume) and **D-12** (short client-only host slots between W8 C engine jobs) are recorded as decided; **D-13** (Early Access release scope) is pending. [§5.1a](#51a-working-sequence-to-early-access--november-2-2026) records the parallel engine and career lanes, the PM-2 join and the post-PM-2 release sequence as a **proposal pending owner ratification**; it changes no approved contract and authorizes no gameplay or tuning. **First host job:** #526's post-merge validation (Unity compile at `4bcc2ae` plus `HeaderReachabilityDiagnosticTests` and `S0MovementDiagnosticTests`); no host receipt yet covers its seven-line observation hook in `MatchEngine.cs`.

> **October 30 — PR #521 merge (v0.83):** The #31 T1/T2 and #28 boundary landings are retained alongside main's D6/D-10 decision, Gate-J acceptance and W8 C spec application. Duplicate earlier version labels in the version history are preserved branch-local records.

> **October 30 — W8 C spec application (v0.82, specified, not implemented):** ERR-011-021 (with back-props ERR-005-003 in #5 and ERR-021-008 in #21, which re-cite #11 §3.8.4's 480-frame predicate) writes the approved eight-second offence into [#11 §3.8.5](../specs/goalkeeper-mechanics/section-3.md#385-hand-control-clock-and-law-12-offence-w8-c-err-011-021) (FR-GK-028 replaced, FR-GK-043 retired, `GK_HAND_CONTROL_MAX_FRAMES` = 480 `[FIXED]`, §5 tests T-5.1.10.1–13, and the section 4 accessor and host-seam rows), the [restart contract §5.3](match-flow-completion-design.md#53-goalkeeper-hand-control-over-eight-seconds--w8-c) and Match Engine design item 19. **Next for step 8:** the C implementation landing (next available snapshot schema, feet-only legacy guard, exact-boundary/mirrored/restore fixtures, B→C measurement in both arms, final-head pinned-host compile).

> **October 30 — W8 C wording approved (v0.81):** Anton Zymin approved the [C Law-12 contract](w8-c-law12-amendment-draft.md) v0.5 on October 29, 2026 (UTC) with its recommended eligibility rule: every live hand episode that #11 §3.1.4 has not sanctioned is timed, and holding past 480 frames gives the opponents a corner. That also bounds the one outside hold D-07 leaves legal (catch inside, body outside), so the legacy 360-frame guard becomes feet-only with no hand exception. Step 8's approved-contract and D-07 prerequisites are met. **Next:** apply the approved text to #11, Match Engine, the restart contract and the test contracts with their ERR entries; C implementation follows that landing.

> **October 30 — S0 Gate J ACCEPTED (v0.80):** PR #520 merged as `642294d1` at 02:05 UTC, landing J-05: the 10× rung delivers 601–602 sim ticks/s in the development player (target 600). With the B8/B10 re-capture and uninterrupted I-Q15 pass on the H v0.2 skin, the owner's wording approval and J-04 acceptance already met, the Gate-J technical verdict is PASS, and the owner signed off on October 30 ([record](p5b-real-client-acceptance.md) v0.15 §19). B9b's host acceptance is met; E5 (FR-PO-052 re-baseline) stays open.

> **October 28 — host evidence scope (v0.79, owner-ratified October 28, 2026):** per-PR pinned-host evidence is graded in §5.1 (D-01a, *Host evidence scope per PR*): a Unity compile on every source-affecting final head, EditMode filtered to the changed assemblies, whole-MatchEngine EditMode only for engine behaviour/layout changes. It is not a broad EditMode run on every PR.

> **October 22 — Gate J fixes landed on `client/p5b-host-acceptance` (v0.78):** the owner's October 20 decisions are implemented and pass on the pinned host: J-01 (goalkeeper-mismatched choices greyed out with a reason), J-02 (a refusal names its engine-typed reason; the button is kept) and J-04 (H v0.2 skin, whole-pitch view, statistics in the rail). Gate J is a technical CONDITIONAL PASS: still due are the B8/B10 re-capture on the new skin, one clean I-Q15 pass, the owner's wording approval and acceptance. J-05 is PR #520 ([record](p5b-real-client-acceptance.md) v0.2).

> **October 19 — P5b real-client run; B8/B10 captured; Gate J technical FAIL (v0.77):** real-client I-Q01–19 ran on the pinned host at main `c95e27ba` ([record](p5b-real-client-acceptance.md)). One High defect, keyboard arrows crashing the client (J-03), is fixed on `client/p5b-host-acceptance`. The B8/B10 render-loop capture passes the owner budget (Mono development player, p99 ≤ 16.7 ms): no frame over budget in any of eight conditions, 202–275 FPS. Gate J fails technically on two substitution-contract gaps left by #505 (J-01 keeper pairs, J-02 Law 3 windows). Owner items J-04 (visual) and J-05 (10× delivers about 5.5×) remain.

> **October 19 — C3/C4 host-free career shell (v0.76):** **C3/C4 host-free career shell landed on `feat/c3-c4-career-shell` (not yet merged).** `interactive-unity-client-design.md` v0.30, now v0.48, §5-P7 is the roadmap §6 item 2 governance and records the owner's October 18 product decisions: club-only new game, autosave + 3 manual slots with direct Continue, day-granular progress, no mandatory blockers, and **D-10: saves are breakable through PM-3** (#50 stays parked). `client-app` gains three career screens, eight guarded career moves, `CareerProgress`, `CareerSession`, `CareerSaveSlots`, `SeasonCommandDispatcher` and the Career Home / New Career / Load Career sources; `ui-framework` gains ERR-038-005 (`IntentKind` 4–6, `IntentRouting`). No sim reach. Remaining: P7b UGUI binding and pinned-host compile, the #30 interactive managed-fixture seam (D-P7-6), S1 Gates B–I.

> **October 18 — D-07 landed (v0.74):** PR #515 merged `1a3b4271`. The [six-seed census](evidence/d07-six-seed-census-20261018/README.md) records 0 D-07 free kicks and reproduces all six adopted post-law B digests byte for byte, so D-07 does not move the B→C comparison digests on that corpus. Keeper hand avoidance remains an [open residual](open-issues.md#d07-keeper-avoidance).

> **October 18 — D-07 governing host met (v0.73):** PR #515 head `a7800579` compiles in Unity 6000.4.9f1 and passes on the pinned host: whole MatchEngine assembly 826 passed / 0 failed (16 env-gated skips, 1 existing inconclusive), including all 52 D-07 cases; GoalkeeperMechanics 107 passed / 27 existing skips ([host record](evidence/host-d07-a7800579-20261018/README.md)). PR CI is green at that head. Landing remains.

> **October 18 — D-07 option A selected (v0.72):** general outside-area goalkeeper handling is implemented on this branch before W8 C, including hand contacts and carried exits. Opponents receive a DFK at the ball/contact position; [#11 §3.1.4](../specs/goalkeeper-mechanics/section-3.md#314-outside-area-handling-d-07-option-a) and [restart contract §5.2](match-flow-completion-design.md#52-general-outside-area-goalkeeper-handling--d-07-option-a). Existing v27 pending state is reused. Linux regression evidence is supplementary; pinned Unity-host validation and landing remain required. Historical B anchors below are unchanged; freeze the chosen post-D-07 comparison anchor before C measurement.

> **October 18, 2026 (UTC) — W8 B landed (v0.71):** PR #511 merged as `c0ffd0d25c5d17699397c5eb30252aa344db266c` after final-head CI passed at `a43bbc1c` ([run 39063246052](https://github.com/antonzymin-eng/Soccer-Manager-Pro/actions/runs/39063246052)). Governing Unity validation remains the source-equivalent `e58577de` host record. **Roadmap step 7 is landed.** The six post-law digests at `751b1143`, with reproduction recorded in `a43bbc1c`, are the adopted B→C Linux baseline; see [landing and follow-up](w8-b-implementation-results.md). Exact touch/team follow-up is required in both B→C arms. C wording remains unapproved; D-07's option A decision is recorded above.


> **Created:** July 25, 2026
> **Status:** ROADMAP (meta-planning — the same governance class as
> `management-layer-spec-roadmap.md`). This document designs no system. It sequences **already-approved
> specifications and already-converged design supplements** into the shortest defensible path from
> today's state to a build a person can sit down and play. It changes no `SPEC_INDEX.md` row and
> opens no new numbered spec.
> **Purpose:** The companion to `management-layer-spec-roadmap.md`. That document answers *"which
> specs to author, in what order."* This one answers *"which code to land, in what order, to reach a
> playable build"* — and records the hard constraints that ordering has to respect.
> **Scope boundary:** implementation sequencing only. Where a work item needs governance that does
> not exist yet, this document names the gap and the **minimum** governance that closes it (§6) —
> it does not pre-empt that authoring.

---

## 0. The finding that motivates this document

**Historical motivation (July 25, 2026), not a current implementation inventory.**
The zero-assembly claims below describe the starting point. The current sequencing and
decision register are in §5.1; the dated landing rows retain their evidence.

The project has run a specification-first strategy to a measurable position:

| Layer | Specified | Implemented |
|---|---|---|
| Match engine + tactical layer (#1–#26) | ✅ 41 approved specs | ✅ ~110k lines, 321 engine tests, deterministic save/restore/season-save |
| Squad data #27 / progression #28 | ✅ | #27 built; **#28 T0 only** (draw-free core, unwired, behaviour-neutral) |
| **#29, #30, #31, #32, #33, #34, #37, #38, #40, #41, #43, #44, #49** | ✅ **APPROVED** | **no assembly exists** |

`src/` contains no `season-competition-loop`, no `training-system`, no `transfers`, no `finances`,
no `analytics`, no `discipline`, no UI screens. #30's own §9 checklist records it plainly:
*"Layer built — **NOT STARTED**."*

Thirteen approved specs (~13,000 spec lines) sit at zero implementation. At the spec→code ratios
this project actually realises (#22: 1,338→6,636; #21: 1,187→2,878; #12: 3,416→6,607 — call it
2–5×), that is **30–60k lines of unwritten code**. Meanwhile the question a playable build answers —
*is this game any good* — has never once been asked.

This roadmap is the shortest path to asking it.

---

## 1. What "playable" means — the milestone ladder

"Playable" is not one thing. Pinning it into a ladder is what makes the sequencing decidable, because
each rung has a different blocker profile.

### PM-1 — **Playable Match**
> Launch the client, choose two teams, set a formation and team instructions, kick off, watch the
> match render in real time, make a tactical change and a substitution while it runs, and read a
> post-match report with the score and match statistics.

**Exit criteria (testable):**
- A `MatchSetup` is producible from UI input (not hardcoded).
- Live tactical change + substitution apply through the P2 tick-stamped command channel.
- Post-match screen renders a `MatchAnalyticsResult` (#37).
- ~~The P6 closed-loop scenario passes: same `MatchSetup` + same command log ⇒ digest-identical runs.~~
  ✅ **MET 2026-08-03** — `match-client-command-log-replay` (plus a command-free control run that must
  diverge, so the criterion cannot be satisfied by a channel that does nothing) and
  `match-client-save-restore-replay`, both on the #19 `ScenarioRunner`, host-free and gate-checked.
  Note this is the *determinism* criterion only: the three above it still need UI.

**Status (v1.19, December 12, 2026):** The S0 Unity demo passed S0 Gate J, and the owner accepted it on
October 30, 2026 ([acceptance record](p5b-real-client-acceptance.md#19-gate-j-accepted-v015) §19). It
supports live Mentality changes, substitutions and a post-match report. PM-1 as worded above stays open
on team and formation selection: S0 offers no player-facing team or formation choice, and player-facing
formation and Duty controls remain blocked by scoring sensitivity
([open issue](open-issues.md#formation-duty-player-control-blocker)). This status line does not mark
any further exit criterion met.

### PM-2 — **Playable Season**
> Start a new game against a generated league, see a fixture list and a league table, advance
> day-by-day to the next fixture, play (or quick-resolve) each round, watch the table update, serve
> card suspensions, finish a 38-round season, and save/resume mid-season.

**November 4 owner scope amendment (D-11):** PM-2 uses Career Home round resolution and its
result/table feedback. Interactive career Match/Tactics/Report routes and coach delegation wait
until staff ships; the standalone PM-1 interactive journey remains separate.

**Exit criteria:**
- A season completes end-to-end from Career Home with the managed fixture engine-simulated.
- Save mid-season → quit → resume is byte-identical to the uninterrupted run (the #30 T1 contract).
- League table tie-breaks, board objectives, and suspensions are live.

**Status (v1.25, December 22, 2026): host acceptance run passed; PM-2 is not accepted until owner play and S1.**
- **Season through the Unity client, at `239fdead` only.** On the pinned host, a built Win64 player at
  PM-2 branch head `239fdead` (which contains main at `78445940`) ran one 38-matchday season. A scratch
  driver clicked the real UGUI Career Home buttons in the production `ManagedThroughEngine` mode. The
  season rolled into Season 2. It recorded 62 bans for 55 players at all 20 clubs, and 116 ban-matches
  served with the player not fielded. No suspended player was fielded. Career Home showed the board
  target and its live status. The run took 114 minutes
  ([receipt](evidence/host-pm2-239fdead-20261210/README.md)). This is evidence for that revision. It is
  not final-head acceptance, and later merges (for example PR #580's perception cache) are not covered.
- **Save/resume below the UI.** A Linux probe of the session layer saved after round 3, resumed in a
  fresh process in `ManagedThroughEngine`, and matched an uninterrupted run byte for byte after
  round 6. A negative control fails as intended. The probe is non-certifying and runs outside CI. It does
  not exercise Unity save/load or quit ([evidence](evidence/pm2-checks-20261210/README.md)).
- **Acceptance run at `f87c1915` (v1.25, December 22, 2026).** On the pinned host, a built Win64 player completed
  a 38-matchday season with the on-screen table matching the save and FR-SN-007 after every matchday, all
  three tie-break keys shown, 67 bans, no suspended player fielded, and the roll into Season 2. Quit-and-resume
  through two player processes gave a byte-identical save. The whole EditMode suite had 0 failures
  ([receipt](evidence/host-pm2-accept-f87c1915-20261222/README.md)). This supersedes the
  two bullets above for final-head acceptance, for that head only.
- **Open:** owner play and S1's participant round (§5.1a checklist items 4 and 5).

### PM-3 — **Playable Career**
> Roll into a second season with squads that changed: players aged and progressed, some retired,
> regens arrived, a training focus was set, injuries happened, a transfer window ran.

**Exit criteria:**
- `RollToNextSeason` is restartable and multi-season continuous (#30 T3).
- #28 progression is wired to the world tick; minimal #29/#40/#41/#31 land as identity-extended tiers.
- **Order (D-20):** two parts, each ending with an owner play-through. Steps and contents are in the [game design map](game-design-map.md) section 5.

**This roadmap targets PM-2 as the primary objective.** PM-1 is a prerequisite rung, PM-3 is the
first depth increment. PM-2 is where the game becomes answerable as a game.

---

## 2. The floor that already exists

Non-trivial, and it changes the shape of the remaining work. Recorded so nothing here gets rebuilt:

| Capability | Where | State |
|---|---|---|
| Full 90-minute match simulation | `src/match-engine/` (19,587 lines) | ✅ 321 tests; match flow complete (restarts, fouls/cards, offside, subs, half/full time) |
| Determinism + save/restore | `deterministic-sim`, `MatchSaveManager`, `SeasonSaveManager` | ✅ certified on the pinned host; round-trip byte-identity locked |
| Season **file** root | `src/season-save/` | ✅ world + optional in-progress match, one file, version-gated sub-blobs |
| Roster generation | `player-database/RosterGenerator.Generate(…, count)` and `Generate(…, PlayerPosition[])` | ✅ deterministic, 25-player club squads; the supplied-position overload (FR-SQ-012a, ERR-027-002) guarantees a fieldable squad |
| Lineup selection, attribute projection | `LineupSelector`, `PlayerAttributeProjection` | ✅ |
| Watchable match (web) | `match-viewer/` — HTML replay + `LiveMatchServer` live viewer | ✅ observer-neutral, digest-locked |
| **Manager command channel** | `src/match-client-core/` — `ManagerCommandQueue`, `MatchClientDriver`, tick-stamped log, `MatchSession` | ✅ **P0 + P2 landed 2026-07-24**, host-free, CI-gated |
| **Input-determinism lock (the PM-1 exit criterion)** | `src/match-client-core/` — `MatchSession.TickOnce/CaptureSave/RestoreFrom`, `TickStampedCommandReplay`, the two §5-P6 closed-loop scenarios | ✅ **head-less half of P6 landed 2026-08-03**, host-free, CI-gated. Same `MatchSetup` + same log ⇒ digest-identical; save@N → restore → replay == uninterrupted; and a command-free control run must diverge |
| Unity render skin | `src/match-client-unity/` | ⛔ asmdef only — P4–P5 + the on-host half of P6, host-gated |

**The single most under-appreciated asset is `RosterGenerator`.** It means a playable league needs no
database editor and no authored data — see C3. *(Realised July 25, 2026 as `LeagueBootstrap` — A3.)*

---

## 3. Two tracks, run in parallel

The work splits cleanly on one line: **does it need a Unity host?**

- **Track S — Simulation & loop (host-free).** #30, #37, #44, the league bootstrap. Every item
  compiles and tests under the `tools/dotnet-ci` Linux shim gate on every push. **No external
  blocker.** This track alone reaches *PM-2-sim* — a season fully playable head-lessly.
- **Track C — Client & presentation.** Unity client P1/P3 and #38 T0 are host-free; **P4–P6 are
  host-gated** and cannot be verified without access to the pinned Windows 11 / Unity 6000.4.9f1 host.

**They must run in parallel, and Track S must not wait on Track C.** The single worst outcome
available is blocking the season loop — which has no blocker — behind a Unity host that does.

Development and host-free checks remain parallel; Unity-affecting **landings** share the owner's
single Windows 11 / Unity 6000.4.9f1 host. Host-free development is not an exemption from the
final-PR-head Unity compile requirement. The operational queue is in §5.1; its use does not wait
for the separate, non-blocking licensed-CI decision.

---

## 4. Hard constraints discovered while sequencing

These are quantified findings, not cautions. Each one changes the plan.

### C1 — Full-fidelity season simulation is infeasible. The round-resolution model is critical path.
Historical sizing from the certified baseline (`kickoff-multi-second.cert.md`:
**p50 = 0.4768 ms/tick**) and
`MATCH_TICKS_TOTAL = 324,000`:

- One full match was estimated at **154 s** (~2.6 min) of compute.
- A 20-club league season = 38 rounds × 10 fixtures = **380 matches**, originally estimated at
  **16.3 worker-hours**.

> **Correction October 9, 2026:** the original claim that these are universal **lower bounds**
> is disproved by the August A4a capture's measured **~90 s/match**, below 154 s. Extrapolating
> a short certified tick benchmark did not establish a full-match runtime floor across workloads
> and platforms. The measured capture gives ~5 worker-hours for 198 matches; re-measure the
> selected current engine before scheduling (§5.1). Parallel elapsed time is a separate quantity.

So "simulate every fixture with the real engine" is not a slow option — it is not an option. #30's
KD-9 `AdvanceAndPlayNextRound` already specifies the answer (managed fixture through a real
`MatchEngine`, the rest through a **round-resolution model**), but the sizing makes the requirement
sharp: for a round to resolve in under a second, the quick-sim budget is **≲ 10 ms/match** — a
a ~9,000× gap even at August's measured ~90 s/match. That is a *statistical resolution model*,
not a fast-forwarded engine, and it is on
the critical path to PM-2, not an optimisation after it.

### C1a — The quick-sim needs a calibration corpus, and the corpus costs compute.
If the round-resolution model's score distribution does not agree with the engine's, the league table
will feel wrong in a way no unit test catches. Calibrating it requires a corpus of **engine-simulated**
matches across varied squad strengths. The August core capture measured ~90 s/match, so 198
matches cost **~5 worker-hours**, before pilot, acceptance depth and later engine costs. This is
parallelisable; budget each selected anchor's capture explicitly (A4a), using current throughput
and KD-8's recapture triggers. The original ~9 h sizing used C1's disproved lower-bound premise.

> **Note December 25, 2026 (D-18):** this applies to the quick-sim only. The fast match sim that replaces it is tuned to real football figures, and is compared
> with the engine in its phase P6.

### C2 — Unity host access is an external blocker on P4–P6, and it is back on the critical path.
The `match-client-unity` README and `interactive-unity-client-design.md` both record it: no Unity host
exists in the build/CI environment, so the render skin is verified only at a cert run.

**Amended August 3, 2026.** The fallback this constraint named was real and was taken — the browser
surface reached PM-1 on July 27 with no host at all. The owner has since decided the shipping UI is
Unity (see the B6 supersede note), so the fallback no longer removes the block; it only means the block
was never allowed to stall the project, which is what a good fallback buys. Two facts now govern:

1. **The host block is an access question, and access exists.** `certification-platform.md` v1.4, now v1.6
   ✅ PINNED — the July 19, 2026 certification cleared it. What does *not* exist is a Unity host in
   **CI**, and that is not going to change: `tools/dotnet-ci` is a Linux shim gate by construction.
2. **So the exposure is coverage, not feasibility**, and it is bounded by how much logic sits in
   `MonoBehaviour`s. Keep the render skin logic-free (B6 note) and the uncovered surface is binding
   code, which a cert run genuinely does verify. Let logic leak into it and the uncovered surface is
   behaviour, which a cert run verifies only for the paths someone thought to click.

Budget a cert-host slot per P4/P5 landing rather than one at the end. A skin that is only exercised
once, at the end, is the never-compiled-surface trap this repo has already hit seven times.

### C3 — No roster world exists — and `RosterGenerator` closes it without #47.
Nothing today produces a league of clubs. The roadmap assigns this to **#47 (New-Game Setup & DB
Editor, Wave 7, unauthored)**. But #47's *editor* is not what playability needs — playability needs
*a league to exist*. `RosterGenerator.Generate(rng, streamIndex, clubId, count)` already produces
deterministic 25-player club squads. A thin `LeagueBootstrap` over it (A3) yields a 20-club league
from the world seed in a few hundred lines, and **defers #47 entirely** past PM-3. Authoring a
database editor before anyone has played a season is the wrong order.

### C4 — Save-migration debt (#50) activates the moment saves matter.
#50 is parked in Wave 8 on the reasoning that pre-ship format bumps need no migration path. That
reasoning holds exactly until a save exists that someone would be upset to lose. PM-2 creates that
save. **Decide explicitly at the PM-2 exit:** either declare saves breakable through PM-3 (fine, and
cheap — say so in the build), or pull #50 forward. Do not let it be decided by accident.

### C5 — Every unimplemented spec carries defect latency; budget for it.
This project's own record: **ERR-024-001** (#24's Appendix A row keys matched no slot in any family
table — the whole overlay catalogue was a structural no-op, found at T0 *after* PASS-1 review had
checked lane geometry); **ERR-017-002** (#17 specified `Publish`/`Subscribe` overloads distinguished
only by generic constraint — illegal C#; six files implemented it verbatim and the production event
assembly had never compiled); the June-12 first full-tree compile finding *eight* never-compiled
surfaces. Expect **1–3 ERR-class findings per T-phase landing** against a spec that has never been
compiled against. That is not a reason to delay — it is the reason to *start*, and a reason to keep
the per-landing adversarial-review discipline on **code**.

### C6 — Spec hardening does not precede the assembly.

**The rule.** A spec with no `src/` assembly is **not** hardened ahead of its own T0 landing.
Findings against such a spec are RECORDED — in the review that found them and in the spec's §7 —
and DISCHARGED at T0, in the same commit as the code they govern. A spec that *does* have an
assembly is hardened now, on its own, spec + code + test in one commit.

**Why the split, and why "record" is not "ignore".** The remediation doctrine this project already
runs on (`football-judgment-proxy-review.md` §6.3) requires *spec section and code patched in the
same commit*, and this project's standard for a landed fix is a test that **fails when the fix is
reverted** — the question that found AR pass 6's Medium in the #29/#41 chain. Against a spec with no
assembly both halves are unexecutable: there is no code to patch and no suite to fail. What ships
instead is edited prose with nothing enforcing it, which is this project's most persistent defect
class — most recently the `ERR-008-021`/`-022` chain, where **three consecutive hand-derived
verification claims were falsified the first time the code was executed**.

**And reading does not find the defects that matter here.** C5's own list is the evidence:
`ERR-017-002` (an APPROVED spec required overloads distinguished only by generic constraint —
illegal C#, implemented verbatim in six files, the production assembly never compiled);
`ERR-024-001` (an entire overlay catalogue was a structural no-op, past PASS-1 review); the June-12
first full-tree compile finding *eight* never-compiled surfaces; `ERR-030-014` (every match a 0–0
deadlock for months, past a green 600-tick capstone). Each survived spec review and died on first
execution. Hardening prose buys nothing against that class; compiling and running it buys
everything — which is C5's point restated as a sequencing rule.

**Third reason — `[GT]`s.** P5 / KD-W1 already forbids landing a tuned constant that governs an
unwired subsystem. A constant written into a spec that has no assembly at all is strictly worse: it
is a guess the calibration pass must rewrite, and it accrues `[CROSS]` / `[CROSS-PENDING]`
citations in consuming specs before it has ever produced a number.

**What C6 is NOT.** It is not "implement all 20 assembly-less specs first." §6 defers fourteen of
them past PM-3 on purpose, and §10 is explicit that finishing the specification set is not this
roadmap's job. The implementation order is unchanged — it stays this document's. C6 governs only
where hardening work *attaches*: **inside the landing, never ahead of it.**

**Standing consequence for the live backlog.** Four specs carrying itemized findings in the
football-judgment proxy review still have no `src/` assembly — **#34, #36, #46, #54**. They hold
**five** of the review's **27 open findings**. #43 now has an assembly (T0–T2), but its one finding is
about the T3 knockout tie-break, which has no code yet, so it stays deferred until T3. #31 leaves this class with its PR #407 T0 landing and
discharges both deferred findings in code + spec + tests. The other **21** findings remain the workable
queue today.

---

## 5. The roadmap

### 5.1 Current implementation lanes and decision register — October 9, 2026 (evidence anchor refreshed October 10)

The ratified §5.1a sequence governs order (November 2 original ratification; November 3 revised
sequence ratification, v0.87). The step table below keeps exit criteria and history; the decision register stays live. It supersedes the serial 95-step and 12-step
conversation plans, not the approved contracts in the owning documents. The numbered rows express
dependencies, not a requirement to finish an entire row before starting the next. Track S career
work and Track C client work continue alongside the measured match-engine lane. No gameplay,
approved-spec amendment, calibration, or owner decision is authorized by this scheduling update.

**Evidence anchor (refreshed October 10, 2026):** production `main` is `ad64d02` (PR #494). PR #492
recorded 0 Unity compile errors but **1,025 passed / 6 failed / 3 skipped** on `93de60f6`. PR #494
fixed all six failures, and its pinned-host run at `3927a13b` is **1,064 passed / 0 failed /
3 ignored** across the eight affected EditMode assemblies
([evidence](evidence/host-clean-editmode-20261009/README.md)). Steps 1 and 2 below are therefore
done. #466's compile condition
was already met at `5d112bab` on October 7; its exactly-once feedback, F-05 telemetry and real
`PassWorldAdapter.IsGoalkeeperOfTeam` test obligations remain. These are not a passing EditMode gate.

| Step / lane | Work and owning document | Blocking dependencies | Exit criterion |
|---|---|---|---|
| 1 / governance | ✅ **Done** (#492 merged; this roadmap synchronized to post-#494 `main`). Review #492, then synchronize this roadmap and owning records | #492 review and required checks | Compile-pass/EditMode-fail evidence and current sequencing agree |
| 2 / verification | ✅ **Done October 9, 2026 (PR #494).** Repair four structural test root lookups using `TestContext.CurrentContext.TestDirectory`; investigate two SeasonSave timeouts; retain sentinels, non-vacuity and assertions | Final-head host slot under D-01a; independent of spec-only PRs, D-02 and licensed-CI D-01b | Six previously failing cases and the applicable full EditMode suite pass with pinned commit/NUnit evidence |
| 2a / blocking engine defect | ✅ **Done October 13, 2026 (PR #500, merge `3974b78b`).** ERR-001-007 goal-frame OutOfPlay correction, same-commit #1 back-propagation and pre-fix failing locks landed | D-01a pinned-host checks met; this defect no longer blocks new baseline/calibration capture | Both-goal/half progress, full-crossing restart and restore locks pass; Unity 6000.4.9f1 compile has 0 errors and the unchanged inposs gate passes at tested source head `c1ad3043` (evidence committed at final PR head `409b0dd1`). Both six-seed corpora (.NET and Unity) audited in both halves: no sampled OutOfPlay rows or stall candidates. Sampling after tick 3,600 cannot exclude stalls shorter than approximately 10–20 s. [Evidence README v1.4](evidence/goal-frame-state-ordering-20261012/README.md) |
| 3 / specifications | ◑ **Mostly landed October 10, 2026:** `ERR-008-025` (#8 §3.1.13), `ERR-011-019` (#11 §3.2.1), `ERR-003-009` (#3 FR-03), the narrowed #20 drift erratum `ERR-020-008` and `ERR-007-005` (#7 §3.2.7 `OcclusionFilter.IsOccludedByAnyAgent`, the #7 half of the #7/#8 W10 gate). **Still open:** the #19/#20 normative verification amendment, and the `certification-platform.md` C# row. Split #20 historical drift from proposed #19/#20 normative rules; land bounded #7/#8/#11/#3 corrections | Consumer-specific gates below; normative amendments require D-02 sign-off | Each correction names wording, source evidence, replacement and acceptance; no new rule is represented as approved |
| 4 / substitutions | ✅ **Landed with PR #505 (October 15, 2026).** [Match-flow §6](match-flow-completion-design.md) approved October 13; serialized requests (schema v25), stoppage execution with Law 3 windows, client outcomes and the save format v3 off-tick overlay implemented, with all thirteen §6.5 locks | Approved execution contract and final-head host slot; **not** a pre-B prerequisite: the census found no affected requests (October 10, 2026) | No mid-play roster replacement; exactly-once execution/cancellation and restore tests; host compile passes |
| 5 / client and career | Finish [P5b host acceptance](p5b-screens-validation.md), B8/B9b/B10/Gate J; start C3/C4 governance and season/new-game UI; finance T3b2's final-head host compile is closed (PR #503 merged October 15; amounts default off, enablement a separate decision), progression, training/medical and transfers | Their own contracts and host slots; revised substitution behavior gates only affected acceptance cases | Client evidence closes; career work advances without waiting for W8–W10/calibration |
| 6 / engine baseline | ✅ **Frozen October 13, 2026 at `3974b78`** ([w8-stage-a-baseline-results.md](w8-stage-a-baseline-results.md), last section; `evidence/pre-b-anchor-3974b78-20261013/`): Linux .NET lane, frozen `520ba31c` W8 instrument, per-tick stall check clean. Step 2a is closed; settle pre-B behavior scope, land any selected pre-B changes independently, then freeze latest pre-B anchor | ~~D-03/D-04/D-05~~ decided October 10, 2026 with no pre-B behavior change; any relevant invalidator (substitution census done October 10: no affected requests) | Frozen seeds, outcome counts and fingerprints; baseline includes only the agreed pre-B behavior set |
| 7 / W8 B | ✅ **Landed October 18, 2026 (UTC), PR #511, merge `c0ffd0d2`.** Six-policy canonical distribution and approved own-release law/avoidance; A→B, LongKick and restricted-spell records retained | Final-head Linux CI `39063246052` passed at `a43bbc1c`; pinned Unity `e58577de` met; #466 obligations closed; **no #7/#8 reaction gate** | Post-law six digests adopted as B→C baseline; exact keeper-release touch/team follow-up remains a C measurement requirement |
| 8 / W8 C | ✅ **Landed November 6, 2026, PR #542, merge `d4b026aa`.** #11 Law-12 hand-control offence and snapshot v28; [implementation and paired comparison](w8-c-implementation-results.md) complete | Step 7, approved C contract, D-07 and re-handling dispositions met; exact touch/team comparison complete. Pinned-host compile and whole MatchEngine EditMode passed at `fdbbff5a`: 939 passed / 0 failed / 16 skipped / 1 existing inconclusive ([receipt](evidence/host-w8c-fdbbff5a-20261106/README.md)) | Exact-boundary/area/restart/restore locks, compile and isolated B→C evidence complete |
| 9 / engine fidelity | Use the [post-C #441 diagnosis](header-reachability-441-counters.md#67-current-main-rerun--november-20-2026) to resolve Heading reachability before W9; implement W9 and W10 in their governed order | W9: resolved #441, D-06, and the composure-noise rebaseline that `ActionType` ordinal 8 forces ([backlog W9](match-engine-wiring-backlog.md#w9--dt-emitted-header)). W10: #7/#8/#11 reaction corrections and closed B→C evidence. The engine lane below records the D-05 landings of #434 formation/Duty and #440 A′ | Included behavior is reachable, tested and separately attributable |
| 10 / engine and quick-sim | Freeze the **D-08 selected PM-2 engine anchor**, complete its included calibration, then recapture A4a/refit under [KD-7/KD-7a/KD-8](league-bootstrap-design.md) | Selected scope complete; D-09 shape disposition; declared compute slot | Current corpus, mean/shape verdicts, governed model and deterministic locks match that anchor. **Revised November 3, 2026 (D-08/D-09/D-14):** before PM-2, only a recapture and KD-8 mean-bar check (refit only on failure); the freeze, governed refit and D-09 resolution move to the depth phase. **Ran November 24, 2026: FAILED; D-17 keeps the current constants and records the scale mismatch as a known PM-2 limitation** |
| 11 / PM-2 | C3/C4 converge: new game, fixtures, Career Home round resolution and result feedback, table/suspensions/board objectives, 38 rounds and save/resume | Client/season criteria in §1; D-08/D-09 and fit valid for selected anchor (revised November 3: mean bar passes on the PM-2 engine, D-09 shape limitation stated; **amended November 24 by D-17:** the mean-bar condition is replaced by a stated engine/quick-sim scale-mismatch limitation); final-head host acceptance | Existing playable-season criteria pass; D-10 save-compatibility decision is recorded |
| 12 / PM-3 and maintenance | Multi-season progression, finances, training, medical, transfers, retirement/regeneration; localization/#488 and #19 A3.4 continue in parallel | Owning career contracts and host slots; release evidence follows acceptance | Multi-season acceptance, then stability/performance evidence; release evidence is parked by D-14 (November 3, 2026) |

The [November 20 #441 rerun](header-reachability-441-counters.md#67-current-main-rerun--november-20-2026) used #526's integrated
diagnostics on main after W8 C, #434 and #440 A′. One missed arrival had a geometric witness
on a tactical stride. The composed stride-aligned replay failed early. An experimental
off-stride start produced a header. #441 remains open and gates W9. The [October pre-C
census](header-reachability-441-counters.md#64-run-3--october-20-2026-corrected-local-arrival-census)
remains historical evidence.

**#441 update (v1.19, December 12, 2026).** Two contact-reachability repairs have merged: PR #574
(December 4, `ERR-010-006`) keeps Heading attempts live through the contact window, and PR #577
(December 8, `ERR-010-007`) forecasts header arrivals and schedules takeoff. #577's pinned Unity rerun at
`657de028` passed, and the opt-in census found 2 executed outside-range headers in 6 matches
([receipt](evidence/host-err010007-35f4cc93-20261207/README.md)). **#441 stays open** on aerial
positioning and contest frequency ([measurement record](header-reachability-441-counters.md#612-contact-regression-and-live-play-measurement--december-8-2026)). W9 still needs all three gates: #441
resolved, D-06, and the composure-noise rebaseline.

**Step 7 landing — October 18, 2026 (UTC):** PR #511 merged as `c0ffd0d25c5d17699397c5eb30252aa344db266c` after final-head CI passed at `a43bbc1c` ([run 39063246052](https://github.com/antonzymin-eng/Soccer-Manager-Pro/actions/runs/39063246052)). Governing Unity validation remains the source-equivalent `e58577de` host record. **Roadmap step 7 is landed.** Runtime trees match the validated host source; the seven EventSystem failures remain a separate live issue. The post-law baseline and limitations are owned by [results v1.5](w8-b-implementation-results.md).

**B→C measurement obligation:** retain the adopted post-law B baseline and reproduce it with the new read-only instrument before interpreting C. Record every actual touch at exact frame/order and the shooter/scoring team in both arms; repeat the keeper-release follow-up with identical 507-frame selection and 600-frame windows. Historical totals are 50/47 goals and 9/6 in fourteen pre-law control-only proxy windows versus 8/6 in twelve post-law restricted-spell windows; team split and exact pre-law touch timing are not recoverable. See [measurement contract](w8-goalkeeper-distribution-decision.md#bc-keeper-release-follow-up-requirements).

**Specification gates.** #7/#8 correct the actual `KeeperPerceptionGate` → `SaveAvailable`
producer path and preserve raw save geometry for the rush veto; they gate **W10**. #11 §3.2.1's
reaction-text correction **landed October 10, 2026**, section 3 **v0.18**, `ERR-011-019`:
`OnThreatDeflected`, visibility-owned fallback and screened-clear behavior are documented.
The condition to land that correction before C is **done**. Draft C from PR #511's head or after
its merge, and reconcile #511's shared #11 version/history rows before C review. D-07 is required
at C closeout, not for drafting. The reaction correction is a W10 gate already met; it is not a
behavioral prerequisite for C. The #3 `AgentBallCollisionData.AgentPosition` documentation gap
(the agent center, separate from the contact point) is **closed**: FR-03 landed October 10, 2026
(`ERR-003-009`) and §4.2.4/§4.5.1/§8.3 landed October 18, 2026 (`ERR-003-010`). It had no blocking
consumer. Do not reopen already-completed #13 work.

**#19/#20 split.** The drift PR covers FR-CS-008's stale inactive language-version claim,
related §§3/5/7 text and ERR-020-008; the certified-platform record needs cross-references only.
A separate owner-reviewed normative amendment covers direct `.asmdef` verification, NUnit
ownership in #19, a `TD_*` exception limited to test assemblies, observation-only instrumentation,
and the final-head Unity compile requirement per PR. Keep that verification requirement in one
owning spec with references elsewhere. Host scheduling stays in this roadmap; the optional
licensed-CI decision does not gate repairs or belong to the normative amendment's approval path.
This roadmap does not approve those rules or imply unbuilt analyzers/profiling exist.
**Update (v1.19):** the pinned host's C# language-version check is complete. Spec #20 D5 was resolved
December 4, 2026 (`ERR-020-008` D5 closure, PR #572), and FR-CS-008 keeps its C# 9.0 working ceiling
([§7.5](../specs/code-standards/section-7.md#75-deferred-decisions-tracker)).

**Single-host operational queue (D-01a; owner-ratified October 10, 2026).** Prepare reviews and Linux
checks before booking the host. First repair the known red EditMode cases (done: PR #494); next prioritize ready landings that open or close
an isolated engine-evidence window; then take ready client/career landings in request order.
Reserve a client/career slot in each agreed host cycle so engine work cannot starve that lane.
Anton owns bookings and any priority override. Anton Zymin ratified this queue as written on
October 10, 2026. It is a roadmap operating rule for already-authorized work, not a new spec rule. Test repairs
may be prepared and booked now without waiting for D-02 or D-01b. Batch distinct PR checkouts in
one host session, but retain evidence at **each PR's actual final head**; a combined checkout or
later `main` build does not certify untested heads. Substitutions, test repairs, P5b changes, C3/C4,
W8 B/C, W9 and W10 all enter this queue.

**Host evidence scope per PR (clarified October 28, 2026, v0.79; ratified by Anton Zymin October 28, 2026).** The
words "compile/test" and "applicable evidence" had been read as a broad EditMode run on every final
head. That can cost hours per PR: the MatchEngine `shot_speed` scenario took 39 m 29 s in Unity
against 12 m 14 s on Linux (`evidence/host-matchengine-editmode-20261011/`), and the Linux PR gate
already runs every suite on every push. What a final head owes the host is graded:

1. **Every source-affecting head** (it changes anything under `src/`, `Packages/`, `ProjectSettings/`
   or `Assets/`, including a merge of `main` that does): Unity 6000.4.9f1 compile after a forced
   recursive reimport, 0 `error CS`, by the procedure in `docs/agent-guides/coding-reference.md`
   (*Unity editor compile*). This is the September 12 owner decision and is not reduced.
2. **Filtered EditMode, same heads:** only the test assemblies of the assemblies the PR changes, plus
   any Unity-sensitive suite the change touches (loopback sockets, Unity allocation measurement, UGUI
   binding). These are the cases where Unity has disagreed with Linux before (#489, #506). For
   `MatchEngine.Tests`, run only the fixtures covering the changed files unless item 3 applies.
3. **Whole-assembly MatchEngine EditMode:** only when the PR changes simulation behaviour or
   snapshot/save layout, or opens or closes an engine-evidence window. Client, career, tooling and
   test-only changes outside the engine do not owe it.
4. **No host run:** a head whose `src/`, `Packages/`, `ProjectSettings/` and `Assets/` trees are
   byte-identical to an already-evidenced head of the same PR
   (`git diff --quiet <evidenced> <head> -- src Packages ProjectSettings Assets`) carries that
   evidence forward. Doc-only, evidence-only and CI-only pushes therefore need no new booking.

A full EditMode run across all assemblies stays useful once per host cycle on `main`, to catch
cross-assembly drift; it is not a per-PR gate. A PR or its owner may still ask for more than this
minimum.

**Licensed Unity CI (D-01b; non-blocking).** Anton may decide licensing/cost/governance whenever
useful; no booking, repair, landing or milestone waits on that choice. Continue using the existing
host and required per-PR evidence meanwhile. CI is not assumed capacity and does not automatically
replace real-client acceptance/profiling. Scheduling priorities remain here, not in #19/#20.

**Isolation and schema allocation.** Census the frozen W8 and foul/card drivers for substitution
requests before deciding ordering. **Census done October 10, 2026: zero requests.** None of the four
frozen drivers can reach `SubstitutePlayer`, and the engine never calls it, so the edge below is removed.
This is a source-level census; a run-time counter would confirm it. Zero relevant requests removes the substitution → pre-B edge;
nonzero requests require inclusion before baseline or a separately approved attribution plan.
Whichever substitution/B/C landing first changes durable layout takes the next free snapshot
version (v25 is taken by the PR #505 substitution queue, so the next free one is v26); later landings rebase, allocate from the landed tree and rerun codec,
restore, replay and schema locks. Never reserve v25/v26 by calendar. Digests are fingerprints,
not cross-schema equality tests. A behavior-affecting merge during an A→B or B→C window invalidates
that comparison; independent client/career/documentation work can continue with neutrality evidence
where relevant. Activating keeper action suppression or receiver validation is measured behavior,
even if dormant query scaffolding was landed earlier.

**PM-2 anchor and capture budget.** D-08 chooses exactly which engine landings/calibrations PM-2
ships; it need not include every later W8/W9/W10 or realism improvement. Freeze that chosen anchor
before its expensive corpus capture, then refit once for the milestone. A later engine invalidator
reopens the affected capture/fit before shipping that newer engine; it does not force a capture
after every development PR. Start from the measured August **198 × ~90 s = ~5 worker-hours**,
plus pilot, W/D/L depth, required extra samples and any added cost from engine wiring since August.
The earlier **~8.6 worker-hour** estimate came from C1's disproved 154 s lower-bound claim and
is superseded. Compute work is not host elapsed time: August used four workers (~1.4 h elapsed).
Re-measure current throughput and declare workers/platform under the applicable acceptance
contract; historical timing is not a current guarantee. Fitting an existing corpus is cheap.
Mean fitting cannot close ERR-030-034's dispersion/shape failure or establish the separate draw-deficit mechanism.

**Decision register.** Entries are **pending owner decisions**, not approvals, except D-01a, which
the owner ratified on October 10, 2026. Anton Zymin (project owner) is the decision owner; the implementing agent
prepares the source-backed options, cost and evidence. Packets for D-03, D-04 and D-05 are in
[`pre-b-decision-packets.md`](pre-b-decision-packets.md); the owner decided all three on October 10, 2026. Where a decision blocks work, deadlines
name that event because host dates are not booked yet;
record an actual host date when booking, rather than inventing one here. Record each decision in
the owning document and link it here before the blocked landing/capture/closeout proceeds.

| ID | Decision / decision owner | Blocking deadline | Record owner |
|---|---|---|---|
| D-01a | Anton: ratify/adjust the interim operational host queue | **RATIFIED October 10, 2026** by Anton Zymin, as written in the queue paragraph above; the host-evidence scope paragraph (v0.79) **RATIFIED October 28, 2026** by Anton Zymin, as written | This roadmap and host bookings/evidence; scheduling does not amend #19/#20 |
| D-01b | Anton: optional licensed Unity CI posture | **No blocking deadline:** repairs and subsequent landings continue on the pinned host | CI licensing/cost/governance record linked here; final-head compile requirement alone belongs in the owning spec |
| D-02 | Anton: explicit sign-off on proposed #19/#20 normative amendments | Before step 3 normative amendments land | Owning spec approval/version records |
| D-03 | Anton: `Recovering` claim/save eligibility; no cooldown tuning by this decision | **DECIDED October 10, 2026:** a `Recovering` keeper stays unable to claim, rush or dive (option A); cause-split is a D-08 candidate after W8 B | #11 Section 3 v0.19 §3.1.1 note and the open Recovering issue |
| D-04 | Anton: retain or correct W2 foul-cooldown policy | **DECIDED October 10, 2026:** tackle-foul bypass retained (a whistled foul stops play); no invalidator | `foul-discipline-balance-design.md` v1.5 KD-F3 and #435 preregistration §2.1 |
| D-05 | Anton: include/defer #434/#440 and place included landings before B or after B→C | **DECIDED October 10, 2026:** both included, after B→C; #434 re-authored and split; its formation/Duty part is in PM-2 scope | Engine backlog v1.34; included work before its selected final anchor |
| D-06 | Anton: W9 ActionType/encoding representation | Before step 9 W9 implementation/landing | #8/#10 and engine serialization contract |
| D-07 | Anton: outside-area handling implementation or explicit governed deferral | **DECIDED October 18, 2026: option A**, implement general outside-area handling before C ships | #11 §3.1.4 / match-flow §5.2; contacts and carried exits give an opponents' DFK; PR #515 CI green and governing host met at `a7800579` ([record](evidence/host-d07-a7800579-20261018/README.md)); **landed** merge `1a3b4271` |
| D-08 | Anton: PM-2 engine anchor, included gameplay/calibration and realism closure scope | **DECIDED November 3, 2026:** the PM-2 engine is W8 C plus the #434 formation/Duty part and #440 (D-05). #441, W9 and W10 follow but do not block PM-2. With no Early Access planned (D-14), PM-2 is not a frozen release anchor: before PM-2 only a recapture and KD-8 mean-bar check runs (refit only if it fails), and the governed final calibration, recapture and lock move to the depth phase (§5.1a) | This roadmap; KD-W1 still governs any tuning and is amended before newly authorized tuning |
| D-09 | Anton: quick-sim shape/model treatment under KD-7a/KD-8 | **DECIDED November 3, 2026:** ERR-030-034's distribution-shape gap is **recorded as a known PM-2 limitation, not a blocker**. PM-2 acceptance states it (no silent PASS); it is resolved with the governed final recapture in the depth phase. KD-7a stays HELD; no model family or acceptance bar changes | [League-bootstrap supplement](league-bootstrap-design.md) v1.12 and ERR-030-034 |
| D-10 | Anton: breakable saves through PM-3 or pull #50 migration forward | **DECIDED October 18, 2026: saves are breakable through PM-3**; #50 stays parked (`interactive-unity-client-design.md` §5-P7, D-P7-5). This row read as pending until November 2, 2026. **EXTENDED November 3, 2026:** saves stay breakable until the release-readiness checkpoint (D-14), not only through PM-3. Replacing this with a compatibility policy and minimal #50 support is an explicit decision taken at that checkpoint | #50/save contract and client disclosure |
| D-11 | Anton: career-match interactivity, staff dependency and save scope | **DECIDED November 2, revised November 3–4, 2026:** **PM-2 keeps existing Career Home engine-backed round resolution. Interactive career matches and coach delegation are deferred together until the staff system ships; do not bring forward a minimal #34 slice.** The deferred target offers Play or real selected-coach whole/remainder simulation, irreversible delegation and normal finish/save/exit, with no saving during a match and Home saving before/after it on the same day. Automatic XI and injury-dependent eligibility remain. Coach policy runs on the simulation thread/shared command queue; adaptive opponents use deterministic Aggressive/Pragmatic/Balanced variety (replacing fixed archetype 0). Session records remain domain-owned and committed once. These product/staging decisions do not approve the [technical draft](d-p7-6-interactive-career-match-amendment-draft.md), which is **PARKED** (v0.9 technical content plus an unreviewed §11 carry-forward list) until #34 T0 is scheduled; independent re-review and owning amendments follow unparking. | Client design §5-P7; #30 round/finalizer, #26/#34 selected staff, #41 medical, #44 discipline, #38/client lifecycle |
| D-12 | Anton: client-only host use during the W8 C window | **DECIDED November 2, 2026:** short client-only compile/acceptance slots run between W8 C engine jobs, in isolated worktrees, with the pinned Linux measurement inputs untouched; timed performance runs keep exclusive machine time. Operates the existing D-01a queue and B→C neutrality rule; no new exception | This roadmap and host bookings/evidence |
| D-13 | Anton: **PM-3 product scope** (reframed November 3, 2026; formerly *Early Access release scope*): content (generated vs authored database, #47), leagues, cups, promotion/relegation (#43), deliberate exclusions; plus the recorded career-integrity choices ([genesis transfer budget](open-issues-resolved.md#genesis-transfer-budget), [transfer counterparty ledger](open-issues.md#transfer-counterparty-ledger), [regen club strength](open-issues.md#regen-club-strength)) and finance revenue-tier enablement | **Partly decided November 4, 2026:** (1) clubs get a starting transfer budget — **done**, ERR-040-004 (genesis ceilings = the zero-prize base, 100,000 / 50,000); (2) **PM-3 includes transfer and finance screens** (today neither the client nor the Unity code calls `SubmitTransferBid` or shows finances, so a "transfer window ran" was invisible to the player); (3) the regen question is **measured** ([evidence](evidence/career-drift-20261104/README.md): the genesis strength gap keeps 79% at season 5, 56% at season 10, ~0 by season 23–24; genesis squads lack a youth discount too). A read-only check found nothing reads AI clubs' finances, so the one-sided counterparty ledger can stay the interim through PM-3. **Still pending, before PM-3 implementation:** content, competitions/promotion (#43 T2 only if wanted as gameplay; its T0/T1 is behaviour-neutral), exclusions, the regen fix shape and revenue-tier enablement. **UPDATE December 26, 2026 (D-20):** the one-sided ledger ends in part 2, before any AI club buys; the regen fix shape is the approved youth design; revenue and wages are switched on in part 2; content is 16 generated clubs in real Ukrainian towns. Still pending: competitions and exclusions. Platforms and languages move to the D-14 checkpoint | A written PM-3 scope record linked here; the integrity choices in their open-issues entries |
| D-14 | Anton: public release (Early Access) | **DECIDED November 3, 2026: no Early Access is planned at this time.** Release work is parked until a release-readiness checkpoint the owner calls: external alpha and closed beta, #39 packaging and release engineering, store/legal/notices, release candidate, D-10 replacement and #50, platforms and languages, and #49 localization/accessibility beyond approved contracts. §5.1a keeps the November 2 list as the starting draft | This roadmap §5.1a |
| D-15 | Anton: order of the depth-phase tranches after PM-3 | **Pending; decide at PM-2** (November 3, 2026) | This roadmap §5.1a |
| D-16 | Anton: client UI rendering technology and visual quality bar | **DECIDED November 20, 2026:** the client moves to **UI Toolkit** (UXML/USS) for menus and management screens; **UGUI stays** for the match pitch and effects-heavy match-day pieces; the two coexist in one scene. Reason: the owner judged the current UGUI screens well below modern-game quality, and UI Toolkit suits a table- and form-heavy management game and the HTML/CSS mock-ups. The owner approved the renderer amendments separately in T0b. The visual target remains open in the design supplement. **Timing (Q1) decided the same day: start now, alongside PM-2;** PM-2 season screens not yet built are built in UI Toolkit once T1's components exist. **Fallback rules (Q5) confirmed the same day:** Q2 never blocks T1; a T0a no-go, or no go/no-go after two host sessions, releases those screens to UGUI. **Q6 (same day):** T1 gets the same two-host-session limit, and a released lane stays in UGUI through PM-2 acceptance | [UI Toolkit presentation design](ui-toolkit-presentation-design.md); [#38 §7.2](../specs/ui-client-framework/section-7.md#72-the-unity-rendering-binding-unity-host-gated) and [master plan Amendment 02](../planning/master-plan-amendment-02-ui-rendering.md) record the owner-approved T0b amendments |
| D-17 | Anton: PM-2 quick-sim treatment after the failed KD-8 mean-bar check | **DECIDED November 24, 2026 (Anton Zymin):** the quick-sim keeps its current constants (1.2325 / 0.2162 / 0.4996, ~2.7 goals/match at balanced strength). There is no refit and no `LambdaMax` change, and the goal-rate cause is not hunted before PM-2. Reason: the engine still lacks finished defensive systems (marking calibration, goalkeeper recovery, claiming and others), so any fit to it would be invalidated by the next of those landings, and fitting it now would copy a temporary ~10 goals/match into every league table. The engine/quick-sim scale mismatch is a **known PM-2 limitation**, stated at PM-2 acceptance beside D-09's shape gap: the managed club's engine-played matches score far more than the rest of the league until those systems are finished. This replaces step 11's condition that the mean bar passes on the PM-2 engine. The governed recapture and refit stay in the depth phase (D-08). Measurement stays open under KD-W1, and a defect found in the meantime is fixed as a defect. | [Open issue](open-issues.md#pm2-quick-sim-scale-mismatch); [check artifact](round-resolution-corpus-pm2-check.md) |
| D-18 | Anton: how career matches nobody watches are simulated | **DECIDED December 25, 2026 (Anton Zymin):** (1) every unwatched match uses a new fast match sim, **including the owner's own**, so no career match uses the full engine until interactive career matches arrive (D-11); (2) both sims are tuned to real football figures separately, which replaces KD-8's fit to the engine for the new sim; (3) saves keep every player's match statistics; (4) it is built after PM-2 and before PM-3's transfer screens; (5) it must produce the advanced analytics used in the real world for player and team analysis and comparison; (6) saves keep every match event of the current season, for every club; (7) its results and data must be very close to the full engine's; (8) teams change formation and behaviour with the score, what is at stake in the league and live results elsewhere; (9) match data is kept for five to ten seasons (ten proposed: five in full, five lighter), then season totals and an analyst report, and a retired player keeps only season totals; (10) each manager's style and preferences shape the team in a match; (11) an analytics agency in scouting supplies past data and older analyst reports; (12) a manager keeps a personal shortlist across jobs and can ask the new club's scouts to update it; (13) rival managers are people who move between clubs and take their style with them; (14) every match has a kick-off time. **Not yet decided:** the constants, a slower speed target than C1's 10 ms, and the specification amendments in the design's [amendment table](fast-match-sim-design.md#amendments). Item 7 cannot be met until the full engine's scoring fault (D-17) is fixed. A match, or the rest of one, that the player hands to a coach (D-11) stays in the full engine, as the owner confirmed under DC-03 and DC-Q4, so item 1 covers matches never opened interactively; the owner can reopen this, and engine speed matters again when D-11 is built. When interactive matches arrive, an opponent uses its own manager's style from People in place of D-11's three-archetype variety (from S-12). PM-2 is unchanged: FR-SN-013b, D-09 and D-17 stand until those amendments are approved. | [Fast match simulation design](fast-match-sim-design.md) |
| D-19 | Anton: how the career around the matches works | **DECIDED December 25, 2026 (Anton Zymin):** (1) time passes within a day when needed, with an hourly transfer deadline day; (2) training is planned by the week, with up to two sessions a day; (3) matches, training, tiredness and injuries affect each other; (4) managers and all staff are people in one shared system who change clubs; (5) clubs, nations and managers have rivalries, some from the start and others that appear and fade. **Not yet decided:** the numbers, the order against PM-3 and the depth phase (D-13, D-15), a new rivalries specification, and the amendments in the design's [amendment table](career-world-design.md#9-what-has-to-change). PM-2 is unchanged. | [Career world design](career-world-design.md) |
| D-20 | Anton: PM-3 order, team choice, club decisions and club money | **DECIDED December 26, 2026:** (1) PM-3 is **split into two parts**, each ending with an owner play-through: rating, dates, match record, fast simulation, saved tactics and team choice first; contracts, money, youth, growth and AI club transfers second. (2) **The manager picks the eleven**, with automatic selection as a helper; this replaces DC-07 once its design is agreed. (3) AI clubs share **one set of decision rules, run separately by each club**, never jointly. (4) What a club may spend from sales is **its board's decision, depending on the club's finances**, so wages and income are switched on in part 2. (5) **Contracts really expire.** (6) The youth and growth direction is approved: Y1 in part 1, Y2 to Y4 in part 2. Each design still needs owner approval, and each specification its amendment, before code | [Game design map](game-design-map.md) sections 5 and 6; [youth design](youth-growth-facilities-design.md) v0.4 |
| D-21 | Anton: career rules and priority | **DECIDED December 26, 2026:** quality, few bugs and depth come before an early date, so PM-3 is not cut to save time. A season takes about 5 to 8 hours. Set events always stop the calendar, and the manager approves replacements in his chosen eleven. A board may sell a player against the manager's wishes, depending on the club, the board, the manager's standing and an offer well above value; in financial trouble it may take any financial decision. An unhappy player can ask to leave but not walk out. Foreign clubs buy and sell in a simple form before foreign leagues exist. A sacked manager's career goes on. | [Game design map](game-design-map.md) section 6 (M-6 to M-13); readiness in section 8 |
| D-22 | Anton: tactics and team in careers | **DECIDED December 26, 2026:** (1) the manager may choose a formation in careers once the fast match sim passes the balance test in the design; the November 10 block on formation and Duty controls stays for the full engine, and on Duty everywhere. (2) Up to three saved plans, with a switch when losing or winning. (3) Roles and instructions for single players wait for the step after. | [Tactics and team design](tactics-and-team-design.md) sections 4, 8 and 9 |
| D-23 | Anton: clubs, transfers and skipping ahead | **DECIDED December 27, 2026:** (1) other clubs tell the manager the price they want, which replaces the November 5 choice of no counter figure for PM-3. (2) In financial trouble the board first gives the manager 14 days to raise the money. (3) The type of board is shown before a job is taken. (4) When skipping ahead, the assistant may answer for the manager if this is switched on; it is off by default and still stops for the season review. | [Clubs and transfers design](clubs-and-transfers-design.md) section 13; [moving time forward design](moving-time-forward-design.md) section 9 |
| D-24 | Anton: ageing, variety and prices | **DECIDED December 28, 2026:** (1) mental attributes go on improving while physical ones decline, and every player reaches a point after which his physical attributes fall much faster ([growth design](youth-growth-facilities-design.md#ageing-y-16), step Y2). (2) New players vary within their position: a short centre back is weaker in the air but still a good centre back. (3) Transfer prices use the new rating as soon as it is built. (2) and (3) are in the [rating amendment draft](position-rating-amendment-draft.md), which is not yet approved. |
| D-25 | Anton: rating and positions, spread of youngsters | **DECIDED December 28, 2026:** (1) the [rating and positions amendment draft](position-rating-amendment-draft.md) v0.5 is approved, including its three differences from the design: a keeper is always needed, teams are picked for a 4-4-2 until careers choose a formation, and "better in another position" is judged by the size of the gap. Part 1 may be built; the changed specification text lands with its code. (2) A better academy brings more top talents, not a better group overall ([growth design](youth-growth-facilities-design.md) Y-17, step Y3). |

Deferred substitutions now have their execution contract (match-flow §6, approved October 13, 2026),
implemented by PR #505: duplicate requests, dismissal and full-time cancellation, incoming eligibility
and keeper replacement are covered, and the serialized request queue is separate from the transient
`_pendingSub*` event queue. Injured-keeper handling waits for an injury producer (§6.7).
W8 C separately defines elapsed frame 0 as the claim frame: release at elapsed 480 is legal,
qualifying control at 481 is sanctioned before CONTACT. Put the `[FIXED]` constant and worked
example in #11's approved C amendment; do not implement it through this roadmap.

Sequenced by dependency, annotated with owning governance and gate. "Landing" = one T-phase with
tests, adversarial review to convergence, and a green full gate — the project's established unit
(#28 T0 was one landing).

### 5.1a Working sequence to Early Access — November 2, 2026

**Revised November 3, 2026 (v0.86): no Early Access is planned (D-14).** The owner decided D-08, D-09,
D-14 and the D-10 extension and reframed D-13 as PM-3 product scope; the items below are revised to
match. The heading keeps its November 2 wording so existing links resolve.

**Status: RATIFIED November 3, 2026 by Anton Zymin (v0.87).** This ordering, as revised in v0.86, is
now the ordering authority; the §5.1 step table keeps its exit criteria and history. The owner
decisions it relies on (D-08, D-09, D-10, D-11, D-12, D-14) are recorded in the register above;
D-13 and D-15 are pending. Ratifying the ordering does not un-park the D-14 list below. Nothing here
approves a contract, authorizes gameplay or tuning, or
amends KD-W1. Sizes are relative only (S = one bounded landing, M = two or three, L = several coupled
landings or substantial evidence work); no calendar dates are attached until D-13 and D-15 are
decided.

**Shared, now.**

1. **#526 post-merge host validation (S).** ✅ **Done November 3, 2026** at the PR's final head `ea84be27`, whose runtime trees are identical to `4bcc2ae`: 0 `error CS`, 0 EditMode failures ([evidence](evidence/host-ea84be27-20261103/README.md)). `S0MovementDiagnosticTests` holds only an opt-in case, so its measurement did not execute. Original item: Unity 6000.4.9f1 compile at `4bcc2ae` plus EditMode for the
   two changed fixtures (`HeaderReachabilityDiagnosticTests`, `S0MovementDiagnosticTests`), per D-01a
   items 1–2. Item 2's fixture filter is written for `MatchEngine.Tests`; read literally, ClientApp owes
   its whole test assembly, which is cheap, so run that rather than the single fixture (v0.85).
   #526 merged without this record: [resolved process exception](open-issues-resolved.md#pr526-host-evidence-gap). The change
   is a null-by-default observation hook with digest-neutrality locked, so no whole-assembly
   MatchEngine run is owed (item 3). This first host job is complete; the Pre-C control also completed November 4 ([evidence](evidence/pre-c-control-20261104/README.md)). W8 C subsequently landed in PR #542, with its host and paired-comparison evidence complete.
2. **Owner decisions.** D-13 (PM-3 product scope and the integrity choices) before PM-3
   implementation; D-15 (depth-phase order) at PM-2. D-08 is decided (November 3).

**Engine lane (dependency order; independent of the career lane until PM-2).**

1. **Pre-C control (S).** ✅ **Done November 4, 2026** at `1d3cebf3` on Linux .NET SDK 8.0.426 /
   CLR 8.0.32. Source, runtime, configuration and the read-only exact-touch/team instrument are frozen;
   all six adopted post-law B digests reproduce in both arms, with full per-tick digest, ball and event
   equality across 324,000 ticks per seed ([evidence](evidence/pre-c-control-20261104/README.md)). C must
   use this declared lane, instrument and reviewed analysis rule **1.1** for its paired comparison
   (step 8's measurement obligation); `policy-freeze.json` pins the eligibility/window interpretation.
   That rule excludes non-contact BallLoose outcomes and censors follow-up at the recorded full-time
   whistle or capture end; neither correction changes the 126 release decisions or 12 selected windows.
2. **W8 C (L).** ✅ **Done November 6, 2026, PR #542 (`d4b026aa`).**
   [#11 §3.8.5](../specs/goalkeeper-mechanics/section-3.md#385-hand-control-clock-and-law-12-offence-w8-c-err-011-021)
   and [restart contract §5.3](match-flow-completion-design.md#53-goalkeeper-hand-control-over-eight-seconds--w8-c)
   are implemented with snapshot v28, boundary/restore/full-time locks and the isolated Linux B→C
   comparison complete ([record](w8-c-implementation-results.md)). Pinned Unity 6000.4.9f1 compile
   passed with 0 `error CS`; whole MatchEngine EditMode at `fdbbff5a` had 939 passed / 0 failed /
   16 skipped / 1 existing inconclusive ([receipt](evidence/host-w8c-fdbbff5a-20261106/README.md)).
3. **#434 formation/Duty part and #440 (M/L).** Committed by D-05 after B→C; they do not wait for the
   final D-08. Land with separate attribution. **#434: merged November 16, 2026 (PR #543, `75485fca`); player-facing formation/Duty controls stay blocked ([open issue](open-issues.md#formation-duty-player-control-blocker)).** Kickoff-only scope, accepted roster-index limitation and the one-off P4 structural comparison are recorded in [the approved contract](w-434-formation-duty-preflight.md). **#440: Stage A measured in PR #544; owner decision D1 (November 18) cuts the fix to A′, a geometry-derived knock plus a one-frame carrier fence with correctness acceptance only ([design v1.6](w-440-ball-loose-design.md#owner-decision-d1--november-18-2026)). A′ and its #14 §3.6.5.8 amendment (`ERR-014-011`) merged November 19, 2026 (UTC) in PR #549 (`a78a9a7a`), after PR #544; its characterization and pinned Unity run are done. Step 3 is complete.**
4. **Quick-sim check for PM-2 (S/M).** After W8 C, #434/#440 and career-lane item 5 (#44 T3):
   recapture A4a on the PM-2 engine and check KD-8's mean bar; refit the means only if it fails.
   ERR-030-034's shape gap is stated as a known PM-2 limitation (D-09). This is not a freeze.
   **Ran November 24, 2026 on `45d32d1`: FAILED; no refit landed; owner decision required**
   ([artifact](round-resolution-corpus-pm2-check.md), [open issue](open-issues.md#pm2-quick-sim-scale-mismatch)).
   Step 0 passed. With the shipped constants the mean bar fails (χ² 693.9 on 19 dof against 30.1),
   because the engine now scores 10.28 goals/match at balanced strength (August: 2.70). The refit
   D-09 allows also fails (χ² 180.4): 8 of 22 cells sit on KD-7's unfitted `LambdaMax` = 6.0 clamp.
   **Closed by D-17 (November 24, 2026):** the current constants are kept, and the scale mismatch
   is stated as a known PM-2 limitation. There is no refit before PM-2.
5. **#441, then W9/W10 (S/M, then conditional M/L).** See the [#441 post-C diagnosis](header-reachability-441-counters.md#67-current-main-rerun--november-20-2026). A
   gameplay repair needs a failing-before/passing-after composed regression. W9 after #441 and D-06;
   W10 after B→C closes. None of these blocks PM-2 (D-08).
   **v1.19:** the #441 contact-reachability repairs merged in PR #574 (`ERR-010-006`) and PR #577
   (`ERR-010-007`). #441 stays open on aerial positioning and contest frequency (see the #441 update
   under §5.1). W9 needs all three gates: #441 resolved, D-06, and the composure-noise rebaseline that
   `ActionType` ordinal 8 forces.

**Career lane (starts now).**

1. **P7b independent bindings (M).** Career Home, New Career, Load Career, Main Menu entries, screen
   visibility, save-slot states, busy/error handling; long work off the UI thread. Does not wait for
   D-P7-6.
2. **D-P7-6 deferred with staff (L; outside the PM-2 path).** The
   [technical draft](d-p7-6-interactive-career-match-amendment-draft.md) is **PARKED**
   (v0.9 technical content plus an unreviewed §11 carry-forward list; AR-3's proposed fixes unreviewed) until #34 T0 is scheduled. Interactive career play and delegation ship together after #34's real staff
   system and assistant/coach amendments; no early staff slice or interim match Exit is authorized.
   Keep PM-2's existing Home resolution. This item does not gate items 3–5 or PM-2 acceptance.
3. **S1 UX for current PM-2.** Refresh Gate A against P7b and the existing Home round/result/save
   route, then continue Gates B–I with all eight tasks under the amended §7.6/validation protocol.
   Readiness inspection replaces entry to interactive Tactics Setup; Home resolution/result feedback
   is the round loop. Recruitment remains deferred; when resumed, attest both participants before
   Gate F. The later interactive/delegation slice needs its own contract-backed UX delta.
4. **Season screens (M).** Fixture list, calendar, table, squad/selection, availability
   (injury/suspension), board objective, progress controls; not every approved #38 screen.
   **Current (v1.21, December 20, 2026): the career lane is released to UGUI, so the remaining season
   screens proceed in UGUI (note at the end of this item). The D-16 dependency below is historical.**
   **D-16 (November 20, 2026):** season screens not yet built wait for the UI Toolkit T1 components and
   are built once in UI Toolkit; screens already merged are rebuilt in T3. This puts the T0a spike, T0b
   and T1 on the PM-2 path. Owner-confirmed fallbacks (Q5, November 20, 2026): an undecided visual
   target (Q2) does not block T1, which uses provisional tokens; a T0a no-go, or no go/no-go after two
   host sessions, releases these screens to UGUI at once. Owner-added the same day (Q6): T1 gets the same
   two-host-session limit after a T0a go, and a released lane stays in UGUI through PM-2 acceptance
   even if T0a or T1 later succeeds
   ([UI Toolkit presentation design §4.1](ui-toolkit-presentation-design.md#41-pm-2-dependency-and-fallbacks)).
   T0a reached **Go** for screens built wholly in UI Toolkit in host session 2, before any lane
   release. The owner approved the [T0b amendments](ui-toolkit-presentation-design.md#43-t0b-amendment-text-review--november-30-2026) on
   November 30, 2026. The approval gate is cleared. T1 follows landing with its two-host-session
   limit. Mixed Match View focus handoff remains a T4 entry condition.
   **v1.19:** T0b merged November 30, 2026 (PR #571). **T1 is the next UI gate.** Its exit is a component
   gallery captured on the host plus the contrast table at 100% and 200%. No T1 host receipt exists yet,
   so no T1 sessions are recorded as used. The two-host-session fallback to UGUI above applies unchanged.
   **v1.21 (December 20, 2026): the career lane is released to UGUI under rule 4.** T1 host session 1
   (`946767d5`, December 18) and session 2 (`80bfac6c`, December 20) both ended without the exit. Session 2
   confirmed the contrast table for every listed state, but opening the gallery dialog from the keyboard
   throws ([receipt](evidence/host-t1-80bfac6c-20261220/README.md)). Season screens not yet built proceed in
   UGUI, and rule 5 keeps them valid in UGUI through S1 Gate H and PM-2 acceptance. T3 rebuilds them in UI
   Toolkit afterwards. T1 continues off the PM-2 path.
   The December 10 season run used the existing UGUI Career Home. The Squad and Availability UGUI
   screens merged December 21, 2026 (PR #595, `ed642d33`), which completes this item for PM-2. The [season inspection design](interactive-unity-client-design.md#pm-2-season-inspection-screens)
   records the screen ids and pinned-host checks.
5. **#44 T3 (M).** Quick-sim card synthesis for league-wide discipline is implemented in #30.
   This work is independent of D-16 T0a. Cards derive from separate keyed draws on the existing
   `0x22` domain. For a fixed key and XI ratings, the scoreline is identical. Later fixture
   scores can move once a new ban changes the available XI. Already-played outcomes are retained.
   In a 380-fixture Linux comparison against `c7861ed3` (20 clubs, seed `0x5EED1EA6D0DEC0DE`),
   T3 changed two scorelines with discipline wired, and each match kept its original winner.
   The discipline-unwired comparison changed zero scorelines. Reproduce each side with
   `bash tools/quick-sim-card-impact.sh <checkout>` using `c7861ed3` for the base and this branch
   for T3. The CSV hashes are `2775c43979049c2a5a2ffc3f454bcb10c05cfdae780e0caeb48d00273995d1ed`
   (base) and `eb44baaddb6a9ddc8cabc4e9ea470f907eeca31863db8a78bb760f5289c19f24` (T3).
   See [#30 §3.4.1](../specs/season-competition-loop/section-3.md#quick-sim-cards-44-t3).
   **Merge #44 T3 before the PM-2 A4a quick-sim recapture** (engine-lane item 4, formerly step 6)
   and before the depth-phase recapture. The recapture uses an engine baseline containing this
   change.

**Host scheduling.** Per D-01a and D-12: #526 validation completed first; W8 C engine bookings as ready; short
client-only slots between engine jobs in isolated worktrees; the frozen Linux pre-C/B→C captures on
their own lane; timed performance runs with exclusive machine time. Gate J needed three host sessions
(October 19, 22 and 30). The earlier 5.7-hour estimate for 38 paced matches at 10× belongs to the now
DEFERRED interactive career route. Current PM-2 runs rounds on Home without paced viewing; the
historical C1 ~2-minute engine-fixture estimate implies ~76 minutes for 38 rounds before UI/IO time.
That is a planning estimate, not a host receipt; measure actual source/config/runtime and retain the
1.5–2× allowance for repeated runs. Participant usability is one supported round, not a season soak.
**Measured December 10, 2026 (v1.19):** one 38-matchday Career Home season in a built player at
`239fdead`, driven by a script on the pinned host (i5-9300H), took **114 minutes**, about 3.0 minutes per
round including 267 day steps ([receipt](evidence/host-pm2-239fdead-20261210/README.md)). Plan season
acceptance from this single measured run and keep the 1.5–2× allowance. The managed club's matches
averaged about 11 total goals (108 scored and 315 conceded in 38; the D-17 limitation), and later engine changes such as PR #580 can move the time.
A final-head run must measure again. **Measured December 22, 2026 (v1.25):** the acceptance season at `f87c1915`
took **84 minutes**, about 2.2 minutes per round ([receipt](evidence/host-pm2-accept-f87c1915-20261222/README.md)).

**PM-2 join.** Both active lanes complete; a 38-round season through the Unity client with Career
Home engine-backed round resolution, result/table feedback, objectives and league-wide discipline;
deterministic between-round save/resume; the quick-sim's current constants with the engine/quick-sim
scale mismatch stated as a known limitation (D-17, which replaced the mean-bar condition on November 24,
2026) beside the D-09 shape limitation; final-head host acceptance. PM-2 is accepted through owner play plus S1's
participant round. Interactive career matches/delegation do not block it; no external alpha (D-14).

**PM-2 acceptance checklist (v1.19, December 12, 2026).** The December 10 run at `239fdead` is evidence
for that revision ([§1 PM-2 status](#pm-2--playable-season)). Items 1–3 are done; items 4 and 5 are open:
1. ✅ **Remaining season screens — done December 21, 2026.** The owner merged the Squad and Availability
   UGUI screens in PR #595 (`ed642d33`). Their pinned-host compile and keyboard checks at 100% and 200% text
   scale passed at `1b7c8810` ([receipt](evidence/host-pm2-1b7c8810-20261221/README.md)). That run covered
   `ClientApp.Tests` and `SeasonSave.Tests` only. The whole EditMode suite runs in the item 2 booking
   (runbook §4.2).
2. ✅ **Final-head pinned-host acceptance — done December 22, 2026, at `f87c1915`.** Driver result `PASS`, exit code 0:
   38 of 38 on-screen tables match the save and FR-SN-007, with 202 points ties settled by goal difference (174),
   goals for (19) and ClubId (9). The whole EditMode suite ran first: 5,265 cases, 0 failed
   ([receipt](evidence/host-pm2-accept-f87c1915-20261222/README.md)). The driver needed the built-in
   `com.unity.modules.screencapture` module, added in the throwaway worktree only. *Original item:* repeat the Career Home season on the acceptance head. The
   checklist for that run adds **visible tie-break ordering**: the league table on screen orders tied
   clubs by FR-SN-007. The December 10 run checked tie-breaks only below the UI, in the Linux
   session-layer probe.
3. ✅ **Unity quit-and-resume — done December 22, 2026, at `f87c1915`,** with the same player: saved after matchday 5,
   resumed in a new process, and byte-identical to the uninterrupted career after matchday 8
   ([receipt](evidence/host-pm2-accept-f87c1915-20261222/README.md)). *Original item:* on the acceptance build, save mid-season through the client, quit, resume,
   and match an uninterrupted run. The Linux probe does not cover the Unity save/load flow.
4. **Owner play.** Played to matchday 5 on the `f87c1915` build, December 24–25, 2026; 14 findings and no pass or
   fail verdict yet ([notes](pm2-owner-play-notes.md)).
5. **S1 participant round:** two independent participants ([UX detailed plan](../design/ux-detailed-plan.md)
   Gate G).

**How items 2 and 3 were checked (prepared v1.20, December 12, 2026; run December 22, 2026):** the
[PM-2 acceptance host runbook](pm2-acceptance-host-runbook.md) covers both in one booking (about five to six hours
with the 1.5–2× allowance). Driver v2.6 reads every standings page from UGUI after every matchday, in displayed
order and only while each cell renders in the scroll viewport, and checks each page heading and the rows against the autosave and FR-SN-007. It also runs quit-and-resume as two player processes: the client draws a
fresh seed for each new career, so the uninterrupted baseline comes from the process that writes the mid-season
save. Two host-free locks run in CI first: `CareerEngineResumeTests` (an in-process `ManagedThroughEngine` resume,
byte-identical save) and `CareerStandingsOrderTests` (FR-SN-007 on the rendered cells, with points ties settled by
every key).

**Verification gap in the Unity run (recorded, not a PM-2 requirement).** The Linux session-layer probe
checked the season-end board verdict: 13th against a target of 10th gave an unmet objective, and job
security fell from 1,000 to 640 ([evidence](evidence/pm2-checks-20261210/README.md)). The December 10
Unity run showed the live objective and its status but did not check the verdict at the roll. A
dedicated verdict screen is outside the current acceptance criteria; requiring one would be a new
product decision.

**Disclosed PM-2 limitations:** the failed quick-sim mean check and the engine/quick-sim scale mismatch
(D-17), and ERR-030-034's distribution-shape gap (D-09). Interactive career matches and coach
delegation stay deferred until staff ships (D-11).

**After PM-2 (revised December 25, 2026).**

0. **Fast match simulation and player statistics (D-18).** Built before PM-3's transfer screens, in the phases of the
   [design](fast-match-sim-design.md). Its specification amendments need approval first. From the [career world design](career-world-design.md) (D-19), step W1
   ships with its phase P2, and W4a (a set closing hour for the window and the plain shortlist) comes with PM-3's transfers. W4b, the hourly deadline day,
   waits until clubs other than the manager's can bid and buy (#31 T3 and its §7.2 deferrals) and the other club's money is settled. W2 (after P4; its first
   part is some midweek rounds, in the same landing as the new injury formula), W3 (after W2), W4b, W5 and W6 are not scheduled.
   D-20 later split PM-3 into two parts. Its steps, which place the fast simulation, the rating, dates, tactics and transfers in one order, are in the
   [game design map](game-design-map.md) section 5.
1. **PM-3 (owner-played).** Decide D-13 first. Then build multi-season careers on the landed
   retirement/regeneration, transfer and finance foundations, including D-13's selected content and
   integrity choices, and accept several consecutive seasons through the real client with save/resume.
2. **Depth phase (order per D-15).** Tranches, each with its own exit criteria and an owner play
   session, so the work does not grow without reaching playable states:
   - competitions (#43), if not already in PM-3;
   - management layer: #45 board, #42 youth, #46 news/inbox, #35 media (approved; no assemblies);
   - #34 staff in its existing later tranche, then the deferred D-P7-6 interactive/delegation slice
     after unparking the draft, then its re-review, owning amendments, technical approval and
     implementation evidence. It also needs the fast sim's P6 work on the match record, stakes and manager style first, wherever engine realism below falls;
     P6's scoring comparison need not block it;
   - engine realism: perception P2–P4, governed calibration passes under KD-W1, then the single
     governed recapture/refit and lock, resolving D-09 (under D-18 the quick-sim is replaced rather than refitted: the engine and the fast sim are each tuned
     to real figures and compared in the fast sim's phase P6);
   - presentation: #48 match presentation depth, #51 audio, and the match highlights viewing mode
     ([draft design](../design/ux-match-highlights.md); needs a Unity speed measurement above 10×
     before Gate C, and re-measured levels after the keeper-rush fix and goal-rate recapture);
   - performance: E5/FR-PO-052 rebaselining as systems add per-tick cost. The post-J-05 re-baseline
     ran December 4–5, 2026 on the pinned host (PR #576, merged December 7;
     [receipts](evidence/host-e5-1ba25e03-20261204/README.md),
     [certificate](../specs/performance-optimization/baselines/match-engine/kickoff-multi-second.cert.md) v1.3).
     Future re-baselines stay scheduled here as later changes move per-tick cost; PR #580's perception
     cache merged after this baseline.
3. **Release-readiness checkpoint (owner-called; D-14).** Reopen D-10/#50, #39, store/legal, #49
   localization/accessibility, platforms/languages and an external-testing plan, starting from the
   parked list below.

**Parked by D-14 (November 3, 2026): the November 2 after-PM-2 Early Access list,** kept unchanged as
the starting draft for the release-readiness checkpoint. It authorizes no work.

1. Minimal distributable (prepared before PM-2): player build, build identity, install/start
   instructions, save-compatibility warning, feedback route.
2. External alpha immediately after PM-2, under D-10 (saves may break; testers are told).
3. Bounded alpha fixes; then implement D-13's selected content and PM-3 integrity (genesis budget,
   counterparty ledger, regen strength, revenue-tier enablement) on the landed career foundations.
4. Multi-season acceptance through the real client.
5. Replace D-10 explicitly with a release compatibility policy and minimal #50 support (supported
   versions, safe refusal, backups, the promised N→N+1 paths) before wider external testing.
6. Every known defect gets a release disposition (blocker, required fix, or accepted deferral with
   rationale).
7. Closed beta on the packaged build, with durable saves and a migration rehearsal.
8. #39 release engineering plus store, legal and notice work; cheap preparation can start earlier.
9. Feature freeze, stabilization, one pinned release candidate validated as the exact shipping
   binary, then Early Access.

Localization, accessibility and testing-governance work continue only where approved contracts require
them; the rest waits for the release-readiness checkpoint (D-14, November 3, 2026).

### Phase A — Season spine (Track S, host-free, **no external blockers**)

**Historical phase rows:** Phases A–D retain their dated landings, original scopes and evidence.
For current dependencies, exit criteria and pending decisions use §5.1. These rows do not override
the selected PM-2 engine anchor, quick-sim recapture/refit or single-host landing queue.

| # | Work item | Governance | Gate | Depends on |
|---|---|---|---|---|
| **A1** ✅ | **#30 T0 — LANDED July 25, 2026** (97 season-save tests, full gate green; surfaced **ERR-030-010**, see §9 risk row C5).  `SeasonState`, `Fixture`, `FixtureScheduler` (pure `Generate`), `LeagueTableRow`/`LeagueTable` (`ApplyResult` + tie-break `OrderedView`), `SeasonCalendar`, `BoardObjective`/`BoardState`, `MatchResult`, `SeasonViewModel`. New `TacticalDirector.SeasonLoop` assembly. Behaviour-neutral by construction (no orchestrator touched). | #30 §7.1 T0 | shim gate + determinism tests | — |
| **A2** ✅ | **#30 T1 — LANDED July 25, 2026** (135 season-save tests, full gate green; surfaced **ERR-030-011**, see §9 risk row C5). `SeasonStateCodec` (§3.6 / Appendix B sub-blob); `SeasonSaveCodec`/`SeasonSaveBlobs`/`SeasonSaveContents`/`SeasonSaveManager` gain the season block; `SEASON_SAVE_FORMAT_VERSION` **1 → 2**, `SEASON_STATE_FORMAT_VERSION` = 1 first used. World and match blobs byte-untouched (FR-SN-020). | #30 §7.1 T1 | round-trip + fail-loud gates | A1 |
| **A3** ✅ | **League bootstrap — LANDED July 25, 2026** (season-save 141 → 168 tests, player-database 42 → 46, full gate green). `LeagueBootstrap.Generate(worldSeed, clubCount)` → `League`: N clubs (default 20) × 25 **position-coherent** players, deterministic from one world seed via three domain-separated derivations; `Club`/`ClubNameCatalogue` identity; a per-club strength ramp so the table is not 20 identical teams (its *sufficiency* is A4a Step 0's first check); `League` **is** the `ISquadProvider`; `CreateSeason` hands #30 a startable `SeasonState`. Generation is persistence-equivalent — rosters are regenerated from the world seed, not saved — so it is pinned by a golden vector (KD-10), and `WorldStore.WorldSeed` is now readable so a saved career can rebuild its provider. **The #47-minimal substitute (C3), not the editor.** | `league-bootstrap-design.md` (§6 item 1) | determinism + round-trip | A1 |
| **A4** ✅ | **#30 T2 — LANDED July 26, 2026** (season-save 179 → 240 tests (237 passed + the 3 env-gated calibration/diagnostic drivers skipped), incl. the `season-multi-fixture` capstone, full gate green; surfaced **ERR-030-012**, **ERR-030-013** and — via A4a's Step 0 — **ERR-030-014**, see §9). `SeasonLoop` composition root; `AdvanceToNextFixtureDay` (KD-2 fixed tick order, only the world tick live); `AdvanceAndPlayNextRound(ISquadProvider)` (KD-9 — managed fixture through a real `MatchEngine`, the rest via the round-resolution model); the #16 §3.4 back-prop (`DOMAIN_TAG_SEASON_LOOP = 0x22` / `SubsystemOrdinals.SeasonLoop = 84`); the `#19 ScenarioRunner` `season-multi-fixture` capstone. | #30 §7.1 T2 | capstone scenario + two-run determinism | A2, A3 (**not** A4a — see below) |
| **A4a** ✅ **RAN August 12, 2026 — corpus captured, model fitted, and the verdict is TWO-PART: mean agreement PASS (after `ERR-030-033` re-specified the bar, same day), distribution shape FAIL (`ERR-030-034`).** | **Round-resolution calibration corpus. DONE as a run; its verdict is a decision the owner now has evidence for.** KD-8 **Step 0 PASSED** on the current tree (strong-at-home mean margin **+4.000**, strong-away **−3.500**, upsets present; the July-28 record was +7.100 / −4.700, so the extremes have converged as the engine's goal rate fell). Corpus: **198 real 90-minute `MatchEngine` matches**, 11 `dSquad` buckets × 18, ~90 s/match, four processes, ~1.4 h — inside C1a's ~9 h budget. Fitted by least squares: **`QuickSimBaseGoals` 1.35 → 1.2325, `QuickSimGoalRatingSlope` 0.35 → 0.2162, `QuickSimHomeAdvantageRating` 0.30 → 0.4996** — the three parameters stop being provisional after thirteen months of saying so. **Grid-weighted goals/match measured at 3.09.** **⚠️ CORRECTED August 12, 2026 by the goal-rate match-realism pass:** 3.09 is the grid-weighted mean and the grid samples `dSquad` −5…+5 uniformly, which a real season does not. Balanced fixtures (`dSquad ≈ 0`, n=198) give **2.70 ± 0.13 vs football's ~2.7 (0.02σ)**; league-weighted 2.93 ± 0.15 (not significant). **No overshoot, no defect, no `[GT]` moved.** **As first scored, both KD-8 bars read FAIL, neither because the fit is poor — the mean half was re-specified the same day and now reads PASS, leaving the two-part verdict in this row's title (mean agreement PASS, distribution shape FAIL):** **(1) `ERR-030-033` — the ±0.25 per-bucket bar is below the corpus's own noise floor at the depth KD-8 specifies.** 15 of 22 bucket-sides have a standard error on their own mean larger than the entire bar; a perfectly correct model re-scored against a re-run of this corpus would fail too. Resolving ±0.25 needs ~770/bucket ≈ 210 h. **✅ RESOLVED August 12, 2026 — re-specified as KD-8 A1–A5; the same fit now reads mean agreement PASS, and the verdict is reported in two parts (mean PASS, shape FAIL) because the halves fail for unrelated reasons.** The bar and the sample size were set independently and never checked against each other. **(2) `ERR-030-034` — KD-7's Poisson shape cannot express what the engine does.** Poisson fixes variance = mean; the engine is over-dispersed at **z = +5.40** (mean var/mean 1.395, 19 of 22 bucket-sides above 1), so it makes more blowouts and shut-outs and **far fewer draws** — 19.2% against the model's 26.8% at `dSquad ≈ 0`, which is the whole of the 7.6 pp W/D/L miss **⚠️ CORRECTED August 12, 2026 (Fable advisory review, independently reproduced): the causal sentence above is WRONG and would misdirect the fix.** Marginal over-dispersion fattens BOTH tails — more blowouts *and more 0–0s, which are draws* — so it barely moves the draw share. Computed at the fitted bucket-0 lambdas: independent negative-binomial at the measured dispersion gives **26.3%** draws against Poisson's 26.8%, i.e. it closes ~0.5 pp of the 7.6 pp gap. **Dispersion and the draw deficit are substantially INDEPENDENT findings.** The only mixed-Poisson mechanism that cuts draws materially is a shared antithetic swing, and it necessarily implies negative home/away correlation, which this corpus refutes: pooled within-bucket correlation is **+0.044 ± 0.073** (n=198), ~3σ from the ≈ −0.20 such a family predicts. So the draw deficit's mechanism is NOT established and is not expressible by any mixed-Poisson consistent with the measured correlation. Over-dispersion is separately confirmed real and NOT a pooling artifact (within-bucket `dSquad` spread contributes ≤ 0.005 of the ~0.4 excess), and is better specified as `var = μ(1+αμ)`, α ≈ 0.15–0.25, than as a constant 1.395 ratio.. That is a second-moment gap; no value of three mean-shaping parameters closes it. Both recorded, deliberately **not** fixed here — widening a bar to fit its own result stops it being a bar, and changing the distribution family is a KD-7 decision that moves persisted season state **⚠️ CORRECTED August 12, 2026 (Fable advisory review, verified in code): the "moves persisted season state" premise is OVERSTATED.** `SeasonStateCodec` serializes a per-fixture `Played` flag and aggregate `LeagueTableRow` totals — **individual scorelines are folded into the table at resolution and never re-derived from their key afterwards** — so a successor family with no persisted-layout change forces no format bump. Decisive evidence: the A4a refit itself changed all three `[GT]`s, i.e. every future draw in every save, and `SEASON_STATE_FORMAT_VERSION` is still **1**. What KD-7's pin-by-name protects is implementation identity, not save layout. The real cost of a family change is mid-save future-draw drift (already accepted at the refit), the KD-7 revision, and lock updates.. **The corpus is committed, so a re-fit against a new family costs seconds, not hours.** Also landed: the harness gained a **sample-window** knob (`TD_CALIBRATION_SAMPLE_FROM`) so one bucket can be split across processes — KD-8's acceptance bucket previously could only be deepened serially — with locks that a window is exactly the contiguous plan's slice and that adjacent windows tile without overlap; the fitter now emits per-bucket standard errors and the dispersion test, so the verdict is interpretable rather than merely reported; and `RoundResolutionFitLockTests` pins the three constants, the per-bucket table over a fixed 4000-fixture sweep, grid-wide monotonicity, and home advantage isolated at `dSquad = 0`. **Methodology verified rather than assumed:** a slice re-run in isolation reproduced its rows byte-for-byte, and the split ±6 buckets reproduced the sanctioned pilot's own 20 rows exactly. | `league-bootstrap-design.md` KD-7/KD-8 (both now carrying the A4a warning block); artifact + raw rows in `round-resolution-corpus.md` | ✅ Step 0 gate PASSED; fit locked by `RoundResolutionFitLockTests` | **A4b** ✅ |
| **A4b** ✅ **LANDED July 26, 2026** | **Make the match playable — the possession bootstrap. DONE.** It needed **five** seams, not the single kickoff grant sketched below, and four of the five were found by *running* the composed engine, each invisible until the previous fix let play run further: the restart taker award (`ApplyRestart` now takes an `awardedTeam`; taker = nearest non-sent-off agent of that team), the loose-ball pickup for a ball that comes to REST, the DecisionTree loose-ball **collect** (ERR-008-014 — the tree had no action at all that fetches a stationary loose ball), the PASS/SHOOT completion sweep (ERR-008-015 — `NotifyActionComplete` had zero production callers, freezing every agent that passed or shot), and the interrupt deferral that stops a re-plan dispatching into a busy executor. Measured over 6 seeds × 9 min: ball 16.2–17.2 m/s (was 0.00), possession 10.5–20.9% of ticks (was 0%), 262–298 turnovers (was 0), both penalty areas reached, goals scored. Acceptance = the new `match-engine-play-develops` scenario; **every predicate fails on the pre-fix engine**, and `play-still-alive-at-final-tick` caught two stalls that let play run 8–9 minutes before dying. C5 held for the fifth consecutive landing. Full gate green; no `SNAPSHOT_SCHEMA_VERSION` change. **Unblocks A4a and PM-1.** Recorded not fixed: the foul heuristic's ~7 red cards per 9 min (now the top balance item), the interleaved-engine EventBus divergence. ORIGINAL SKETCH: Award possession to a designated agent at kickoff and at every restart, so the Decision Tree has a carrier to act for; from there PASS/SHOOT dispatch, first touch, offside, fouls and goal detection all already exist. Deliberately not folded into A4: it is a behaviour change to the most safety-critical assembly in the tree, it activates a large amount of code that has never run in composition (**C5 at its strongest — budget for several findings**), and it moves every engine digest, so the schema preimage probes and the certified perf baseline need review. **Blocks A4a and PM-1; does not block PM-2-sim.** | `match-engine-design.md` **§5.Z** (Phase H, KD-H1..KD-H5) | ✅ `match-engine-play-develops` — the composed scenario that asserts the ball is **kicked**, possession is held and contested, play is still alive at the final tick, and play reaches both boxes | A4 |
| **A5** ✅ **LANDED July 27, 2026** | **#30 T3 — the season-boundary roll. DONE, and with it Phase A's simulation spine.** `SeasonLoop.RollToNextSeason()` is the KD-6 restartable transform: finalize the table → evaluate the board (job security gained flat when the objective is met, lost **per league position short** when it is not) → (a') #43 and (b') #40 insertion points, declared and empty → derive the next seed through its own domain constant → regenerate the schedule → rebuild the calendar → (d) #28 age advance, empty → reset the table. Pure in the prior `SeasonState`: no clock read, no draw, so a save either side of the boundary restores to the same continuation and two careers from one seed agree on **both** seasons' tables. Everything is computed and validated before any write, and the throwing commit runs before the non-throwing one, so a refused roll leaves the season untouched. **C5's prediction held for the sixth consecutive landing — ERR-030-015: §3.5's pseudocode never rebuilt the calendar**, and a season rolled from it is *permanently unplayable* (the cursor stays at `RoundCount`, so both advance methods throw for the rest of the career). Caught only because the acceptance test plays a **second** season to completion; 9 of the suite's 18 predicates fail against the spec-as-written. Season-save 240 → 261 tests, full gate green. **An adversarial review over the landing then found 1H+3M+2L, all fixed** — headline: `AdvanceDays` bounded the clock only in-season, so walking the close season past the next season's opening day reached a career that could be neither played nor rolled and that saved and reloaded cleanly. A follow-up L moved the calendar shift onto `SeasonCalendar` itself, so one derivation now serves both the roll and that new bound (season-save 261 → 263). | #30 §7.1 T3 | ✅ restartability across a real save file + two-career determinism over two seasons + a rolled season played to completion | A4 |

**Phase A exit — `PM-2-sim`:** a full 38-round season simulates head-lessly, saves and resumes
byte-identically, and rolls into a second season. **No UI yet, no Unity, no external blocker.**

> **REACHED July 27, 2026.** A5's landing closes the last Phase-A item: a full 20-club / 38-round /
> 380-fixture season simulates head-lessly in milliseconds (A4), saves and resumes byte-identically
> mid-sequence (A2), and now **rolls into a second season and plays that one too** (A5) — two careers from
> one seed agreeing on both seasons' final tables. Every clause of the exit criterion is asserted by test.
>
> **What that does and does not claim.** PM-2-sim is a statement about the *loop*, not about the quality of
> what the loop simulates. Two things sit on top of it, both tracked and neither blocking it: the
> round-resolution quick-sim's three parameters were **fitted on August 12, 2026** — `QuickSimBaseGoals`
> 1.35 → 1.2325, `QuickSimGoalRatingSlope` 0.35 → 0.2162, `QuickSimHomeAdvantageRating` 0.30 → 0.4996 —
> and the "provisional, not fitted" warning was removed from their declarations. KD-8's verdict is
> **split**: mean agreement PASS (after `ERR-030-033` re-specified the bar), distribution shape FAIL
> (`ERR-030-034`, over-dispersion at z = +5.40) — the surviving half of roadmap risk row 1, with KD-7a's
> successor HELD pending a post-W2-arming capture. *(Corrected August 17, 2026: this paragraph said the
> parameters were "still provisional, not fitted" and that the corpus "cannot be trusted while the
> engine's goal rate runs several times football's" — both false since August 12; the goal-rate premise
> was itself retracted by the same pass, which measured balanced fixtures at 2.70 ± 0.13 against
> football's ~2.7.)* The managed fixture, though it now genuinely
> plays (A4b), is not yet worth watching for the same reason. A season is *playable and correct*; making
> it *convincing* is the next question.
>
> **§5.Z.17 (July 27, 2026) narrowed that question sharply, and it is worth reading before picking up
> A4a.** §5.Z.15 named the goalkeeper's save as the next lever on the goal rate. Measured, the keepers
> were making **no saves at all** — zero hand contacts over three full matches — for three independent
> reasons, all now fixed. **The goal rate did not move: 15.3 → 15.3** per match against football's ~2.7.
> So the named lever was real, is now spent, and is worth **nothing measurable** on the scoreline. **The residual is the shot side, and
> it is structural:** shots essentially cannot miss the goal (aim is hardcoded 0.732 m inside the post
> and the vertical component of the aim is never read), there is **no crossbar** (every boundary test is
> gated on the ball being below 0.22 m), and there are **no blocked shots**
> (`BallCollisionHandler.OnAgentCollision` is an empty `TODO` that production calls). In football ~30% of
> shots are blocked and ~30% miss; here both are approximately zero. **A4a's blocker is now specific: the
> shot-outcome distribution, not the goalkeeper.**

### Phase B — Playable match client (Track C)

| # | Work item | Governance | Host? |
|---|---|---|---|
| **B1** | ~~**Unity client P1** — richer observation frame~~ **LANDED July 27, 2026.** Per-agent booking/sent-off/substitute cues, per-team substitutions used, the derived `MatchPeriod`, and the last restart (cue + team + tick), carried through `LiveMatchFrame` → `MatchFrameView`. No `SNAPSHOT_SCHEMA_VERSION` change: the engine's restart cue is a **within-tick** field (KD-P1-3) and the cross-tick latch lives in `LiveMatchStreamer`, so nothing new reaches the snapshot. Observer-neutrality re-locked over the whole new surface. | `interactive-unity-client-design.md` §5-P1 | host-free |
| **B2** | ~~**#37 T0**~~ **LANDED July 27, 2026.** New host-free `TacticalDirector.MatchAnalytics` assembly: the four value types (all immutable, all copy-not-wrap, all gated at construction), `MatchAnalyticsConstants`, and the pure `XgLocationModel` + T-AN-XG-* locks (the three §3.3 worked examples pinned, plus the shape properties a Stage-2 refit must preserve). §4.6 CS0104 grep: clean. KD-4 reverse-reference invariant now scanned mechanically. Surfaced **ERR-037-001** (§4.1's reference list omits the Ball Physics reference Appendix A's `[CROSS]` goal-width tag requires). 24 tests. | #37 §7.1 T0 | host-free |
| **B3** | ~~**#37 T1** — the read-only per-tick ledger tap + `MatchAnalyticsAggregator`~~ **LANDED July 27, 2026.** The KD-7 tap is a `TickLedgerSnapshot` the engine fills in the Snapshot phase, after `SerializeLedger` and before the bus resets the tick — **the only moment the records exist and the tick is identified**. It copies rather than indexing the ring, so "current-tick scoped" is structural, and it reuses `SerializeLedger`'s own canonical-order walk (extracted to `EventLedger.BuildCanonicalOrder`), so the digest bytes and the observer see one derivation. `MatchAnalyticsAggregator` implements §3.1–§3.4 with the §3.2 routing table keyed on `EventRegistry.GetOrdinal<T>()` (promoted public) rather than a local ordinal table — no parallel surface to drift. 30 new tests. Surfaced **ERR-037-002**. | #37 §7.1 T1 | host-free |
| **B4** | ~~**Unity client P3** — frame interpolation, follow-ball camera, live-stats accumulator~~ **LANDED July 27, 2026** (two of three; see below). `FrameInterpolator` — speed-aware alpha (an interpolator handed the unscaled tick rate falls further behind the sim every frame at 3×) and blending that **snaps rather than smooths across a discontinuity**: a restart teleports the ball and a substitution swaps who occupies a roster slot, and blending either draws a glide where the truth is a jump. `FollowBallCamera` — dead zone, `1 − e^(−rate·dt)` smoothing (proven frame-rate-independent by step subdivision, not asserted), and a pitch clamp that **centres** when the view is wider than the pitch instead of oscillating between two impossible bounds. 23 new tests. **The third item is deliberately not built:** #37's aggregator (B3) *is* the live-stats accumulator, and a second one in `match-client-core` would be the parallel-surface trap — recorded here rather than silently dropped. | §5-P3 | host-free |
| **B5** | ~~**#38 T0** — framework only~~ **LANDED July 25, 2026** (ahead of B1/B2; the table had not been updated). `NavigationShell`, `IViewModelSource<T>`, `ICommandDispatcher`, `ManagerIntent`, `MatchFrameView` + `MatchViewModelSource`, `MatchTacticsDispatcher`; 39 tests incl. the observer-neutrality digest lock and a mechanical reverse-reference scan. Filed **ERR-038-001/-002/-003**. | #38 (APPROVED) | host-free |
| **B6** | ~~**Renderer — option (b), extend the browser surface**~~ **LANDED July 27, 2026**, governed by the new `browser-match-client-design.md`. **Not** an extension of `LiveMatchServer`, and that is the design: that server's playback-only invariant is load-bearing (the streamer holds the engine, the server holds no engine reference — *disjoint by construction*), and it is what ERR-038-001 and the interactive-client AR-1 H-2 both turn on. So the mutating surface is a new host-free assembly `src/match-client-web/` **above** `match-client-core`, and `match-viewer` keeps its invariant. Three routes, three privileges, asserted against the command queue rather than by inspection: reads cannot change a match; `/playback` changes *when* ticks happen, never what is in them, so it never enters the replay log; `/intent` is the only mutating route and goes through `ManagerCommandQueue`, landing on a tick boundary and in the tick-stamped record. Router and transport are separate types, so every routing decision is a pure function under test and the socket code decides nothing. 34 tests. **RECLASSIFIED August 3, 2026:** the owner reversed B6 to option (a), full Unity UI, so this is no longer the shipping surface — it is retained as the **host-free reference harness**, the only surface that exercises read/playback/intent end to end in CI. Keep it green; do not extend it. See §7's supersede note. | `browser-match-client-design.md` (§6 item 2) | host-free |
| **B7** | ~~**Unity client P4a** — the render model, host-free~~ **LANDED August 3, 2026.** P4 was split on the §7 rule this table already carries: **P4a is every render decision, P4b is the binding.** `PitchViewProjection` (the one documented corner-origin ⇄ centre-origin adapter, both directions — centring is what makes a home position and its away mirror differ only in sign); `PitchMarkings` (the 12-marking IFAB catalogue as shapes, read from the **existing** `MatchViewerConstants` `[FIXED]` values, both ends emitted from one loop over a sign); `MatchRoster` (match-constant per-slot data; the shirt-numbering rule shared with the browser viewer through `match-viewer`'s `RosterShirtNumbers` — the landing had reimplemented it rather than moved it, corrected in the AR pass); `MatchRenderProjection` → `AgentRenderModel`/`BallRenderModel` (positions from the P3 interpolator's buffer, discrete cues from the newest frame, possession ring, ball shadow/lift/capped scale). Colour-free — a palette has no correct answer a test could assert. **Finding (KD-P4a-1):** `LiveMatchStreamer` cached goalkeeper flags at construction as "roster metadata", but `MatchEngine.SubstitutePlayer` rewrites them — so a keeper substitution silently desynchronised the cache, and had been drawing the keeper ring on the wrong player in the browser viewer since B1. The flag moves onto `LiveAgentCue` per tick (the KD-P1-6 extension mechanism's first use), `MatchRoster` deliberately holds none, and `LiveMatchServer` reads the frame cue — fixing the harness with no JSON or script change. **View revised August 4, 2026 (KD-P4a-2, owner call): tilted perspective camera, slightly off centre, and the faked ball-height cues deleted — a tilted camera conveys altitude itself. Adds `PitchCameraRig` and a ray/ground-plane click inverse; removes three `[GT]` dials, two `BallRenderModel` fields and `HeightScale`.** **Adversarially reviewed August 4, 2026 — 1H + 5M + 3L fixed.** The High is a P4a → P4b contract change: `PitchMarking.Rectangle` now normalises its corners, because the end boxes are built goal-line-inwards and the away pair was arriving with descending X — a binding taking `B − A` as an extent would have drawn those two inverted, at one end only, in code the gate cannot compile. | `interactive-unity-client-design.md` §5-P4a | host-free |
| **B8** | **Unity client P4b** — the Unity binding. `MatchClientBehaviour : MonoBehaviour` + prefabs + scene: instantiate one primitive per `PitchMarking` (placed on the ground plane through `PitchViewProjection.ToWorld`), assign transforms from the P4a draw states, map `TeamId` to a palette, and assign the camera's position, look-at and field of view from `PitchCameraRig.ComputePose` — a **tilted perspective** camera per KD-P4a-2, not the orthographic one this row described before August 4. No branch a test would want to reach, and nothing about the framing left to choose here. **Budget a cert-host run for this landing** (§7 / C2). **HOST VERIFICATION PARTIAL, September 13, 2026.** The tracked project now carries `Assets/Scenes/Scene.unity`, with `MatchClientBehaviour` wired to eight placeholder prefabs built to the README §1 contract (`Assets/Prefabs/MatchClient/`) and a pitch surface. On the pinned host, in the 6000.4.9f1 editor, it boots in Play mode with no wiring rejection: 22 markers, 22 possession rings, ball and shadow, 27 marking drawables, and a camera that follows the ball, at about 220 FPS measured in the editor. **Not yet shown:** click-to-select, because `HandleClick` only logs the ground point until P5b routes it to a command; and the budgeted cert-host render-loop capture, since an editor frame rate is not that evidence. The row stays open. **October 19, 2026: render-loop capture PASSED** against the owner budget (Mono development player, p99 ≤ 16.7 ms at 1× and 10×, statistics open and closed, 100% and 200% text; worst p99 11.44 ms, no frame over budget; [record](p5b-real-client-acceptance.md) §4). Click-to-select is outside S0, because I-C08 admits no tactical pitch click; it stays with the first consumer that admits one. | `interactive-unity-client-design.md` §5-P4b | **host** |
| **B9a** ✅ | **Unity client P5a** — the shell's decisions, host-free. **LANDED August 7, 2026.** P5 was split the way P4 was, for the same §12 rule-1 reason: "the UGUI shell" as one host-only phase puts *when a control is available* and *what the speed buttons offer* inside `MonoBehaviour`s the gate cannot compile. `PlaybackSpeedLadder` (the four `[GT]` multipliers as an ordered ladder — opening rung named, stepping clamps rather than wraps, pause deliberately not a rung) and `MatchControlAvailability`/`MatchControlLockReason` (§5-P5's "gate tactical input at full time so a click does not silently no-op", as three states carrying why each is locked; **save stays enabled at full time** per §6.3, and a frameless streamer does **not** resolve to Live — `default(LiveMatchFrame).MatchEnded` is false). One finding: the §5-P0 note requiring `MaxLiveSpeedMultiplier ≥ 10` had nothing enforcing it, so a cap below a step would have shown up as one speed button throwing mid-match — now a load-time pairing check. **Gate not runnable** (no .NET SDK; SDK hosts 403 at the proxy). | §5-P5a | host-free |
| **B9b** | **Unity client P5b — foundation, coordinator and complete screens LANDED on main; host acceptance MET — S0 Gate J ACCEPTED October 30, 2026** ([record](p5b-real-client-acceptance.md) v0.15 §19). *Headline amended October 30; the history below is unchanged.* Earlier headline: host acceptance OPEN. Screens merged October 8 through #489 at `1c8366d` (head `307b145`, CI 37848750594 green; Unity job skipped), before the pinned-host run, so main carried the uncompiled UGUI skin until that run passed. The run's compile passed October 9 at main `93de60f6` (0 errors after the Editor resolved `com.unity.ugui`, Editor-regenerated package lock landed). EditMode first ended Failed on six tracked pre-existing failures, four repo-root locks and two SeasonSave timeouts. After the follow-up it is clean: 1,064 passed / 0 failed, with ClientApp 125/125 and MatchClientCore 183/183 (failed-run [evidence](evidence/host-93de60f6-20261009/README.md); clean-run [evidence](evidence/host-clean-editmode-20261009/README.md), pinned to commit `3927a13b`). #470 foundation merged October 5 at f276f700. The lifecycle/identity/analytics coordinator merged through #482/#485 and passed pinned-host validation October 7 at 5d112bab ([record](p5b-lifecycle-validation.md) v0.5). #49 L2 merged October 8 through #487 at 574b0344. The [screens record](p5b-screens-validation.md) v0.11 covers Main Menu, Tactics Setup, Match View with statistics/playback/home tactical dialogs, and Post-Match Report, composed onto that coordinator. Decisions/requests/content/layout live in gate-compiled ClientApp; the persistent UGUI skin consumes owner availability, speed ladder and five named navigation moves. Full time freezes Match View until explicit report acknowledgement. Review corrections add nonfatal/growable label layout, changed-outcome snapshots, structural refresh and stable history. 3113d82 Linux CI is green; Codex corrections separate anchors from action traversal, focus the first available dialog selector and the current feedback row across repeat matches; keyboard player inspection uses one composite pitch entry with read-only arrows and a committed host-free focus-policy suite; allocation tests now use native Unity constraints with a positive control in Editor and a checked byte counter on Linux; host profiling explicitly covers forced layout at 10×. Host checks now target main. Supplementary tests do not establish Unity/package/font/input/runtime/performance acceptance. **Budget the required cert-host run; B8/B9b/B10/Gate-J acceptance remains due.** **October 19, 2026: real-client I-Q01–19 EXECUTED** ([record](p5b-real-client-acceptance.md)). Lifecycle, outcome, statistics, report, repeat-match, layout-matrix and keyboard cases pass; keyboard passes after the J-03 fix (`S0ScreensBehaviour.cs` v1.7, on `client/p5b-host-acceptance`). **Open:** J-01, the chooser offers keeper↔outfield pairs that the engine always refuses; J-02, substitution entry is not gated on Law 3 windows. Both need owner-approved reason copy; J-02 also needs a windows-used projection on `LiveMatchFrame`. | §5-P5b | **host** |
| **B9c** ✅ | **Unity client — the screen catalogue's home. LANDED August 7, 2026** (owner decision, resolving B9b's blocker). New gate-compiled assembly `src/client-app/` (`TacticalDirector.ClientApp`, references only `ui-framework`) on the `match-engine` composition-root precedent: FR-UI-010 makes a concrete screen set composition, not framework, and composition lives above what it wires. `ClientAppConstants` (four `[FIXED]` ids, 0 never allocated), `ClientScreens`, `ClientScreenFlow` (the five-edge graph as guarded moves over a privately-owned `NavigationShell` — the two Replace edges test-locked by where a later Pop lands; no abandon-match edge, FR-CS-049). 15 tests. §6 item 2's C3 screens inherit the answer by precedent. **GATE-VERIFIED later the same day** (SDK via apt — see v0.19): ClientApp.Tests 15/15 first execution; FR-UI-001 scan fired as designed, `client-app` sanctioned, UiFramework.Tests 50/50; the only red was two `MatchEngine.Tests` scenario locks verified pre-existing at origin/main — re-banded on main by owner call the same evening (`b162a00`, PR #309; resolved at the `80d97c8` merge). | `interactive-unity-client-design.md` §5-P5a / v0.17–v0.18, now v0.48 | host-free |
| **B10** | **Unity client P6, on-host half** — scene boot, 60 FPS, live tactical input through a screen, the FR-PO-052-class render-loop perf capture. The head-less half landed August 3, 2026. Closing this re-establishes `PM-1`'s three screen-facing exit criteria on the shipping surface. **October 19, 2026: on-host checks PASSED**: scene boot, live tactical input through the screens, 202–275 FPS in a Mono development player and the render-loop capture ([record](p5b-real-client-acceptance.md) §4). Owner decision J-05: the 10× rung delivers about 5.5×, because the sim thread is the limit (its per-tick snapshot encode allocates about 35 KB). **October 30, 2026: J-05 LANDED** (PR #520, `642294d1`): 10× delivers 601–602 sim ticks/s with the B8/B10 budget held (worst p99 10.88 ms); S0 Gate J accepted ([record](p5b-real-client-acceptance.md) v0.14 §18, v0.15 §19). | §5-P6 | **host** |

> **August 3, 2026 — what the B6 reversal does to this milestone.** `PM-1` was reached, and reaching it
> is not undone by changing the shipping renderer: what it proved is that the substrate under a renderer
> is complete and correct, and that substrate is unchanged. But **`PM-1` is now demonstrated on a surface
> that is not the product.** The honest statement is that PM-1-the-capability holds while
> PM-1-*in-Unity* is a fresh claim that P4/P5 must re-establish on the pinned host, against the same four
> exit criteria. Do not let the reached-flag below be read as "the Unity client plays a match" — it does
> not exist yet.

**Phase B exit — `PM-1`: REACHED July 27, 2026.** A person can open a browser on the running client
and watch a real match with a live pitch, clock, score, period and restart captions; change a team's
mentality / pressing / passing and see it queued and applied on a tick boundary; substitute; pause,
resume and run at 1–10×; and read live statistics that keep serving after full time. Every clause is
asserted by test.

> **What PM-1 does and does not claim.** It is a statement about the *client*, not about the match it
> shows. The two open realism items are unchanged and neither blocks it: the engine's goal rate runs
> ~4.7× football's, and its home/away scoring asymmetry is ~50× football's home advantage
> (`match-engine-design.md` §5.Z.11/§5.Z.15). A match is now watchable; whether it is *convincing* is
> the next question, and it is a match-engine question rather than a client one.
>
> **Three PM-1 surfaces are deliberately thin, and each is recorded rather than quietly dropped:**
> team selection is `MatchSetup` in code (a new-game screen is C4, and #47's editor is deferred past
> PM-3 by C3); `SetPlayerTactic` returns **501** rather than assembling a per-agent tactic from
> defaults the manager never chose; and the post-match report is the live statistics panel continuing
> to serve after full time, not a dedicated screen — that belongs with C3's navigation work.

**Note on #37's ceiling:** §7.2 records that shots, shots-on-target, xG-over-shots, pass-completion,
tackles and saves all wait on match-engine producers that do not exist (`ShotAttemptedEvent`,
`PassCompletedEvent`, `TackleEvent`, a digest-committed `SaveAttemptedEvent`). PM-1's post-match
report therefore ships with possession, territory, score and heatmaps — **not** a full statline.
Adding the producers is a separate match-engine change with its own review (#37 §7.1 T2). Do not let
it expand Phase B.

### Phase C — Season playable end-to-end

| # | Work item | Governance |
|---|---|---|
| **C1** | ~~**#44 T0/T1** — `TacticalDirector.Discipline` assembly (`DisciplineState`, `DisciplineRules`, `Availability`, constants) + `DisciplineSaveCodec` (`DISCIPLINE_SAVE_FORMAT_VERSION` = 1) composed into #30's season save. Inert until wired.~~ **LANDED August 13, 2026** (with C2, same commit). `src/discipline/` — the 35th production assembly — landed T0+T1 together: `DisciplineState`/`DisciplineRules`/`Availability`/`CardLedgerFold`/`DisciplineEntry`/`IDisciplineTickLedgerTap`/`DisciplineConstants` (**migrated** to `Config.GetInt`, four `// TODO: balance pass` markers) + `DisciplineSaveCodec` (magic-led `DISC`, not version-first — `ERR-044-001`, the fourth instance of the ERR-029-005/ERR-041-009 class, since Appendix B had specified it version-first with no magic). `Discipline.Tests` 81/81, four mutants killed. | #44 §7.1 |
| **C2** | ~~**#44 T2** — live wiring: the tap-fed `CardLedgerFold` (shares B3's #37-class per-tick tap — one tap, two consumers); the **ERR-030-009 filter** at #30's resolve→filter→configure seam; `OnClubFixturePlayed` serving on both resolution paths.~~ **LANDED August 13, 2026** (with C1, same commit). The tap wires exactly as sketched — `MatchEngineDisciplineTap` feeds `CardLedgerFold` off B3's #37-class per-tick ledger tap, one tap, a third consumer. The filter did not wire exactly as sketched: the pre-implementation council found `season-competition-loop/section-3.md` §3.4 (APPROVED, and later than #44) overriding #44's own text on two of five design forks — FR-DC-010's engine-only filter scope contradicted FR-DC-011 and #30 §3.4 (`ERR-044-002`), and #44 §2.3 F5's fail-loud-below-eighteen rule contradicted #30 §2.3 F9's back-fill rule (`ERR-044-003`), which forced `PlayerCareerStates.SelectAvailable` to split into `MarkUnavailable` (a removal set) + the new `AvailabilityComposition` so a second contributor can compose with #41's back-fill without either racing the other. `SEASON_SAVE_FORMAT_VERSION` **5 → 6** (seventh mandatory sub-blob). Draw-free throughout (FR-DC-019) — no RNG stream, no domain tag, no `SubsystemOrdinals` entry, `SNAPSHOT_SCHEMA_VERSION` unchanged at 21. `SeasonLoopDisciplineTests` +14 wiring locks, incl. a real 90-minute engine fixture pairing observer-neutrality with a positive control. **Measured this session:** engine discipline fouls 35.0 / yellows 5.0 / reds 1.00 per 90 vs football's ~22/~3.5/~0.25 (corrects the stale root OPEN ISSUES foul/card entry). **REMAINDER — and it is the honest headline:** in `ManagedThroughEngine` only the managed fixture runs the engine and only engine fixtures generate cards, so suspensions are live for one club in twenty — the human's. **#44 T3 (the #30-owned quick-sim card synthesis) is the named answer** and is not yet scheduled on this roadmap; without it a league table's disciplinary column is a fact about the resolution mode, not about the football. **GATE: <pending — filled at the verdict>.** Full account: `docs/tracking/spec-error-log.md` v2.17. | #44 §7.1 T2 |
| **C3** ◑ | **Season + squad screens** — league table, fixture list, calendar, squad/selection, advance-round. **Governance + host-free half LANDED October 18, 2026** and subsequently merged: `interactive-unity-client-design.md` §5-P7 (v0.30, now v0.48) records the owner's product decisions D-P7-1..5; `client-app` gains Career Home / New Career / Load Career screen ids, eight guarded career moves, the day-granular `CareerProgress` rule against #30's own guards, `SeasonCommandDispatcher` (ERR-038-005: `IntentKind` 4–6), and the revision-cached `CareerHomeSource`. ClientApp.Tests +57 (34 at landing, 23 from the PR 519 and PR 522 review save-slot fixes), UiFramework.Tests +2. **CAREER HOME SCHEDULE:** The opt-in fixture list and weekly world-day calendar read the saved season and use the shared career controls from PR #550. On the pinned host (November 19, 2026) the schedule compiled, ran and passed the keyboard-only task at 100% and, once the fixture list was paged, at 200% ([evidence](evidence/host-ad8d4f80-20261119/README.md)). **ROUND SCORES AND STANDINGS:** After each matchday, Career Home shows the latest completed round’s scores and refreshes the aligned league table, including goal difference. Pinned-host compile, Play and 200% layout checks passed November 20 at `52d1f000`; the standings were then paged for keyboard reach at 200% ([evidence](evidence/host-52d1f000-standings-20261120/README.md)). **REMAINDER for PM-2:** squad screens and the remaining UX validation of the [career startup scene](open-issues.md#career-startup-unity-acceptance), including the round scores and standings layout. D-P7-6 and Career Home → Tactics/Match edges are deferred until staff and do not block PM-2. **UPDATE December 21, 2026 (v1.24):** the squad remainder is closed. Squad and Availability merged in UGUI in PR #595 (`ed642d33`) after pinned-host compile and keyboard checks at `1b7c8810` ([evidence](evidence/host-pm2-1b7c8810-20261221/README.md)). The startup-scene validation named above was archived November 20, 2026. | §5-P7 |
| **C4** ✅ | **New-game flow** — league bootstrap → season start → save slot, wired through the client. **Host-free half LANDED October 18, 2026** with C3: `CareerSession.StartNew` (full #28/#29/#41/#44/#40 composition + autosave), `NewCareerSetup`, `CareerSaveSlots` (autosave + 3 manual, sequence-based Continue, D-10 Incompatible slots), `LoadCareerSource`; resume ≡ uninterrupted locked on state and snapshot bytes. **STARTUP BINDING:** wired November 18, 2026; pinned-host checklist items 1–5 passed November 19 and 6–8 November 20, 2026 ([evidence](evidence/host-52d1f000-20261120/README.md)), and the tracked scene now starts with Career on ([archived issue](open-issues-resolved.md#career-startup-unity-acceptance)). [Shutdown cancellation](open-issues-resolved.md#career-shutdown-main-thread-wait) merged in PR #550 and was accepted on the pinned host November 19, 2026. | §5-P7 |

**Phase C exit — `PM-2`. This is the objective.** A person can start a new game, play a season, and
save it.

### Phase D — Career depth (first increment past the objective)

| # | Work item | Governance |
|---|---|---|
| **D1** ◑ | **#28 T1–T3** — **T1 + T2a LANDED August 8, 2026**: `ProgressionEngine` (the KD-7 sole writer) + `ProgressionSaveCodec` composed into #30's season frame as the seventh mandatory sub-blob (`SEASON_SAVE_FORMAT_VERSION` **4 → 5**), and **slot 1 is LIVE** — `SeasonLoop` gathers #29's `ComputeTrainingInput` batch through the new `PlayerCareerStates.GatherTrainingInputs` and hands it to the FR-PG-021 batch `AdvanceDay`, closing **ERR-029-006**. Mutation-verified (reverting slot 1 fails two locks). **The consequential part is KD-4**: #28's block is now the SERIALIZED roster and `ProgressionSquads` is the one provider every consumer reads through, because `Squad` is immutable and seed-rebuilt, so evolving attributes had nowhere to live — **this retires A3's property that a career is reopenable from the world seed alone**. Four ERRs filed and resolved with it (ERR-028-003 new-game PA is #47 authored data, seeded by a deterministic placeholder so the landing has **no draw site**; ERR-028-004 the save block was specified version-first with the RNG domain tag as its identifier; ERR-028-005 the step had no per-day cursor while #30 runs a fixture day's slots twice; ERR-030-030 five stale null-seam sites). ~~**REMAINDER: the season boundary** (retiree removal + 1:1 regen) and with it the `player-progression.regen` stream promotion (`0x20`/82, KD-B) — deferred deliberately, since §3.5 does not pin how that stream survives a save~~ **season boundary LANDED October 19, 2026** (ERR-028-024 / ERR-028-025): staged `PrepareSeasonBoundary` / `CommitSeasonBoundary` at #30 step (d); regens in the retiree's position with fresh `NextPlayerId` ids; the regen stream is boundary-scoped (seeded from world seed + completed season, no serialized cursor) under the now-live `0x20` / 82. **REMAINDER:** T3's deep curve. Retirement FLAGGING is live (draw-free, part of the daily step). | #28 §7 |
| **D2** ◑ | **#29 minimal** — **T0 LANDED August 5, 2026** as the declared prerequisite of D3 (#41 §4.1 requires a `TacticalDirector.TrainingSystem` reference for `InjuryRiskContribution`, and the assembly did not exist). `src/training-system/`: the value types, the four §3.1–§3.4 entry points, the FR-TR-023 command, the Appendix A catalogue. Draw-free (FR-TR-008) — `_RESERVED_0x21_` / 83 stay reserved. **T1 LANDED August 6, 2026** — `TrainingSaveCodec` + `ClubTrainingStates`, composed into #30's season frame (`SEASON_SAVE_FORMAT_VERSION` 2 → 3); ERR-029-004 filed and resolved, since §4.4 had pinned the blob's posture but never a field of its layout. **T2 LANDED August 6, 2026** — `PlayerCareerStates` in `season-save` owns the per-club set and `SeasonLoop` drives `AdvanceTrainingDay` at **slot 2** on the pre-increment world day; `ProjectMatchEntryFatigue` reaches the engine through a new four-argument `ConfigureSquads` (`AerobicPool = 1 − fatigue`); the FR-TR-025 handoff lands as roster reconciliation at a new (d′) position in `RollToNextSeason`. Behaviour-neutral on the defaults by construction — `Balanced`'s daily load equals `FatigueDailyRecovery` exactly, so the projection is 0 and the match digest chain is identical. **REMAINDER (superseded October 18, 2026: slot 1 went LIVE with D1's T2a on August 8, closing ERR-029-006):** ~~slot 1 only, and it is blocked on D1~~ — **ERR-029-006**: §3.5/§4.3 route the growth input through a batch `#28.AdvanceDay(worldDay, in trainingInputs)` that `PlayerProgression` does not expose (only the per-player `AdvanceDayForPlayer`), and #28 has no wired call site either, so gathering a batch would be a phantom; `ComputeTrainingInput` returns `Neutral` on both branches regardless. **No gate run** (no .NET SDK in the landing environment). | #29 §7 |
| **D3** ◑ | **#41 minimal** — **T0 LANDED August 5, 2026.** `src/injuries-medical/`: the value types, §3.1's recovery-then-draw day step with the KD-6 entry-state gate, the keyed occurrence draw, §3.2's same-draw severity bucketing, §3.4's risk assembly, the Appendix A catalogue. `DOMAIN_TAG_INJURIES_MEDICAL = 0x2A` allocated in code (ERR-041-001 closed); **ordinal 92 deliberately NOT allocated** — #41 registers no cursor stream, so an ordinal would be FR-LW-031's zero-consumer phantom (the ERR-030-012 posture). Surfaced **ERR-041-002**: §2.2/§3.1's `rng.DrawKeyed(...)` names an API `DeterministicRngService` does not expose, and the only implementable alternative is cursor-positioned — which KD-1 forbids — so the draw is a local keyed SplitMix64 derivation and `AdvanceMedicalDay` takes `ulong worldSeed`. **T1 LANDED August 6, 2026** — `MedicalSaveCodec` + `ClubInjuryStates`, composed into #30's season frame alongside #29's; ERR-041-008 filed and resolved, since §4.4's layout never wrote the club id and club identity would have crossed a save boundary positionally. **T2 LANDED August 6, 2026** — `SeasonLoop` drives `AdvanceMedicalDay` at **slot 4**, after #29's so the risk reads the same-day conditioning (ERR-030-002 / KD-6); `IsAvailable` reaches squad selection through `PlayerCareerStates.SelectAvailable` at the pre-declared ERR-030-009 resolve→filter→configure position on BOTH resolution paths, with a depleted-squad rule that presses the least-injured back in until the club can field the formation (asked of the engine's own selector via a new `SquadRating.CanFieldStartingEleven` — a player-count rule cannot see eighteen fit outfielders and no goalkeeper); the FR-MD-025 handoff is the same roster reconciliation as #29's. **The occurrence dial ships OFF** (FR-MD-027) on the fifth AR pass's measurement — ~23% first-day, ~43% half-fatigued, exactly 0 on the default focus — with KD-W1 forbidding a re-tune before the balance pass; both dial positions are locked. ~~**REMAINDER: the balance pass, plus ERR-041-010(b)** — §3.5 sources `MatchLoad` from "#30's fixture result" and #30 has no per-player appearance record; `MatchLoad.None` is passed, inert while the dial is off, and a recompute from the fixture list is not equivalent once the filter changes who played. **No gate run** (no .NET SDK in the landing environment).~~ **Superseded (October 18, 2026 re-verification):** ERR-041-010(b) was closed August 7, 2026 at the balance pass — the per-player appearance record (`AppearanceState`/`AppearanceWindow`, persisted as the `APPR` sub-blob) is written from each resolution's own fielded XIs on both paths after the availability filter and feeds FR-MD-010's `MatchLoad` at slot 4; the occurrence dial moved from OFF to armed as a declared posture at that pass (no production path composes a playable career yet). Re-verified by mutation on the Linux .NET lane: forcing `MatchLoad.None` fails `SeasonInjuryRealismTests.DialOn_ASeasonProducesFootballPlausibleInjuryRates`; deleting the `RecordFixtureAppearances` call fails five `AppearanceRecordTests` cases plus that realism case. **REMAINDER:** `HardContacts` stays 0 (deep tier, KD-3). | #41 §7 |
| **D4** ◑ | **#40 T3b2 IMPLEMENTED October 13, 2026 and MERGED October 15 (PR #503; final-head Unity compile 0 errors, EditMode 572 passed / 0 failed); default off.** `FinanceStep.DailyRevenue` owns checked integer sponsorship and position-based home-fixture amounts; `SeasonFinanceRuntime` supplies settled day/fixture/table facts through existing all-club staging at slot 11a. The sole config-owned `DeepRevenueEnabled` defaults false. Non-zero count/save/restore/retry, final-fixture attribution and delayed-roll locks are executable. T3b1 host compilation was discharged on `93de60f6`; T3b2 final-head host compilation was discharged on `b31eabeb` (PR #503). **REMAINDER:** separate enablement/balance decision; T3c+ stochastic sponsorship variance, FFP/board depth and wage cash-out. | #40 §3.7/§7; [evidence](evidence/finance-t3b2-20261013/README.md) |
| **D5** ◑ | **#31 minimal — T0 IMPLEMENTED by PR #407.** New `src/transfers/` production/test assemblies provide integer valuation, always-on #27 positional scarcity, deterministic Accepted/CounterOffered/Rejected negotiation, contract/window/spend state and atomic manager `SubmitBid`. The two C6-deferred football-judgment findings are discharged. **T2 LANDED October 20, 2026** (career-season-save lane; AR rounds 2-3 the same day: the window closes 38 days after the next opening fixture, independent of when the client rolls (ERR-031-011); the minimal tier leaves the AI counterparty's #40 ledger untouched, an open owner decision; ERR-031-012/013): the production roster port re-homes under stable ids; `SubmitTransferBid` stages against the club's exact #40 value; genesis seeding; the staged roll step (d″); ERR-031-006..010, ERR-030-055/056. A new career cannot BUY until its first settlement, because #40's genesis transfer budget is 0 (see open-issues). **T1 LANDED October 18, 2026** (career-season-save lane): magic-led `XFER` `TransfersSaveCodec` (ERR-031-003) composed into the season frame v8 (ERR-030-054); the loop carries a cloned `TransfersState` through its constructor and `Restore`; coherence at composition/Save/Load; fifth destination guard. **T2 owner blockers resolved October 19, 2026**: bootstrapped squads now hold 23 (ERR-031-004) and PlayerIds are stable across transfers with `NextPlayerId` the single allocator (ERR-031-005) (see the [archived entry](open-issues-resolved.md#transfers-t2-capacity)). **REMAINDER:** T3 personality/CA/staff/wage/multi-day/rival-bid depth. No RNG stream/domain promotion at T0. | #31 §7 |
| **D6** ✅ | **#50 decision** — see C4. **DECIDED October 18, 2026 (owner, D-10): saves are breakable through PM-3.** A `SEASON_SAVE_FORMAT_VERSION` bump rejects older saves; the client lists them as Incompatible and never loads them; #50 stays parked in Wave 8. **Extended November 3, 2026 (D-10):** until the release-readiness checkpoint (D-14). | §6; §5-P7 D-P7-5 |

**Owner-approved #43 T1 exception to D-10.** The v9 reader accepts v8 league saves with matching nested versions. It restores the implicit league binding and writes v9 on the next save. D-10 remains the rule for other format changes. See [client compatibility](interactive-unity-client-design.md).

---

## 6. Governance gaps — the *minimum* that closes them

**Zero new numbered specs are required to reach PM-2.** Everything in Phases A–C is either an
APPROVED spec's own §7 T-phase plan or a converged design supplement. Three items need governance
that does not exist, and in each case a **design note is sufficient** — the precedent is
`lineup-selection-design.md`, `match-save-file-design.md` and `interactive-unity-client-design.md`,
all of which govern shipped code with no numbered spec:

1. ✅ **A3 League bootstrap + A4a calibration corpus** → `docs/tracking/league-bootstrap-design.md`
   (**v1.6**, AR-1..AR-3 converged, AR-4 over the shipped code). Resolves all five required questions:
   club count/identity/naming (KD-2/KD-3), strength distribution (KD-5), world-seed derivation
   (KD-4), the round-resolution model's shape (KD-7), and the calibration methodology (KD-8).
   Explicitly *not* #47 — it authors no editor and defines no new data format (it consumes #27's).
   **A3 is landed; A4a RAN August 12, 2026** — 198 real 90-minute matches captured and committed under
   `docs/tracking/corpus-data/`, all three `[GT]`s re-fitted, KD-8 recording mean agreement PASS and
   distribution shape FAIL. *(Corrected August 17, 2026: this line read "A4a's run is still outstanding",
   contradicting the ✅ RAN row in this same document's item table.)*
2. **C3 Season/squad screens** → extend `interactive-unity-client-design.md` with a P7 (management
   screens) rather than authoring the Wave-7 #38 screens spec. #38 §7.1 already gates each screen on
   its data spec; #30 and #27 are APPROVED, so the gate is satisfied and the screens add no framework
   change (§7.1: *"no framework change per screen"*).
3. **D6 #50 Save Migration** → a decision first, a spec only if the decision goes that way.
4. **A4b make-the-match-playable** *(new, July 26, 2026)* → extend `docs/tracking/match-engine-design.md`
   with a possession-bootstrap phase, rather than opening a numbered spec. The match engine has never been
   a numbered spec — that design note already governs Phases A–G of it, including behaviour changes of this
   class — and the change consumes only surfaces that exist (`_possessingAgentId`, the restart primitive,
   the Decision Tree's carrier branch). The note must decide: which agent receives possession at kickoff and
   at each restart type, whether the grant is a possession assignment or a small imparted velocity, and what
   happens to the engine's digest baselines.

**Deliberately deferred past PM-3:** #47 (editor), #42, #45, #35, #36, #46, #48, #51, #52,
and #43, #32, #34, #33, #49 content. None is on the path to a playable season. One exception (D-18, D-19): #36's nation id and append-only nation catalogue land on
their own with the fast sim's phase P2; the rest of #36 stays deferred.

> **AMENDED December 26, 2026 (D-20).** Small first versions of #42 (youth intake) and #45 (a board that sets the budget from the club's finances) come into PM-3 part 2.
> The rest of both stays deferred.

> **AMENDED for #51 (September 6, 2026) — `docs/planning/path-to-playable-audio-parallel-amendment.md`.**
> The deferral above stands **for the critical path**: #48 and #51 remain out of the PM-2/PM-3 exit
> criteria, and audio must not delay Track S. What the amendment adds is the distinction this line did
> not draw — *"not on the playable-season critical path"* is not *"must not be worked on
> concurrently."* On the September 4, 2026 owner directive authorizing parallel audio / UI / UX /
> localization / art-pipeline work, **#51 T0/T1 and the audio production-pipeline substrate may
> advance as a parallel, non-blocking workstream**, governed by
> `docs/planning/audio-implementation-plan.md`. **#48 gains nothing from this** — it is not authorized
> here, and #51 T2 and the G3 audible slice stay hard-blocked on #48 T0 existing (`D48`), with caption
> rendering blocked on #49 (`D49`). No PM milestone is redefined.

---

## 7. The B6 decision point — renderer

This is the one genuine fork, and it should be taken consciously.

| | **(a) Unity P4–P6** | **(b) Extend the browser client** |
|---|---|---|
| Blocker | Needs pinned-host access; unverifiable in CI | None — `LiveMatchServer` runs in CI today |
| Cost | 3 landings + a cert run | ~2 landings |
| Fidelity | The real target platform; sprites, camera, UGUI | Canvas; adequate for tactics/table/report |
| Risk | Work sits unverified until host access | Throwaway risk *if* the UGUI skin later replaces it |
| Throwaway exposure | — | **Low** — #38's view models + dispatchers are renderer-agnostic; only the render leaf is re-done |

**DECIDED July 25, 2026 — (b) first, (a) after.** The #38 framework contract exists precisely so the
renderer is a leaf. Taking (b) reaches PM-1 and PM-2 with **no external blocker at all**, closes the
"is this fun" loop months earlier, and the UGUI skin then binds an already-proven substrate — which
is exactly what §7.2 of #38 says will happen anyway (*"the rendering is a view over the already-defined
substrate, exactly as `match-viewer`'s live HTML surface was"*). Take (a) when host access is
available, not as a gate on playing the game.

### SUPERSEDED August 3, 2026 — owner decision: **(a) full Unity UI**

> The July 25 entry above is preserved verbatim per this project's convention; it is not wrong about
> what it decided, it is no longer what is being built.

**The forward UI target is the Unity client (P4–P6). The browser client is not the shipping surface.**
This is an owner product decision, not a re-derivation from the table — (b)'s reasoning was about
*time to a playable loop*, and it delivered that; the decision is about *what the game ships as*, which
the table above never weighed.

What the reversal actually costs and does not cost:

- **No code is discarded.** `src/match-client-unity/` is an asmdef and a README — P4 was never started,
  so there is nothing to unwind. `src/match-client-web/` (34 tests) is kept: it is the only surface that
  can exercise the full read/playback/intent loop **in CI on every push**, which the Unity client
  structurally cannot. It is reclassified from *shipping surface* to *host-free reference harness*.
- **The substrate is renderer-agnostic and stays.** #38's view models and dispatchers, `MatchFrameView`,
  `FrameInterpolator`, `FollowBallCamera`, `MatchSession` and the whole P0–P3 + head-less-P6 core are
  in gate-compiled assemblies and are exactly what (a) binds. This is the "renderer is a leaf" property
  the #38 contract was written for, now being used in the direction it was designed for.
- **The host block returns to the critical path.** This is the real cost, and constraint C2 below is
  amended for it. Every P4/P5 line is invisible to `tools/dotnet-ci` (`match-client-unity` is in
  `SHIM_EXCLUDED_ASMDEFS`, correctly — the shim covers `Vector2`/`Vector3`/`Mathf`/`Debug`/`Profiling`,
  value types and statics, not `MonoBehaviour`/`GameObject`/`Camera`, which have no honest head-less
  stand-in). A fake `MonoBehaviour` that never receives a lifecycle would let a render loop that never
  runs report green — the ERR-030-014 failure mode, one layer up. **Do not shim the engine to buy
  coverage.**

### Amended November 20, 2026 — owner decision D-16: UI Toolkit for menus and management screens

> The August 3 entry above still stands: the Unity client is the shipping surface. D-16 changes only
> the rendering technology inside it. Menus and management screens move from UGUI to UI Toolkit;
> UGUI stays for the match pitch and effects-heavy pieces. The "keep logic out of `MonoBehaviour`s" rule
> below applies unchanged to UI Toolkit adapters. See
> [UI Toolkit presentation design](ui-toolkit-presentation-design.md).

**The mitigation that follows from this, and the rule P4 is built under: keep logic out of
`MonoBehaviour`s.** Everything that *decides* — what to draw, where the camera goes, how frames
interpolate, what a click means, what an intent maps to — belongs in plain C# in `match-client-core` /
`ui-framework`, where the gate compiles and tests it. `match-client-unity` should be a thin, logic-free
adapter that assigns `transform.position`, instantiates prefabs, and forwards input events. Then the
unverifiable surface is as small as the platform allows, and the host block costs coverage of *binding*
rather than coverage of *behaviour*. P3 already demonstrates the pattern: the camera and interpolation
math are host-free and test-locked in `match-client-core` today.

---

## 8. Dependency graph

**Historical dependency sketch:** the graph and critical-path text below preserve the original
phase sequencing. Current dependencies are owned by [§5.1](#51-current-implementation-lanes-and-decision-register--october-9-2026-evidence-anchor-refreshed-october-10).
In particular, current PM-2 requires D-08's selected engine anchor, D-09's shape disposition and
D-17's condition to converge with C3/C4 and client acceptance (§5.1a PM-2 join). The A4a check on that
anchor ran November 24, 2026 and failed. D-17 keeps the current quick-sim constants, states the scale
mismatch as a known limitation, and allows no refit before PM-2 (v1.19). The A4a calibration and
"recalibrated quick-sim" nodes below are historical. The old C3 → C4
path alone does not describe today's PM-2 closeout; its original landing-count estimates are history.

```
                       [existing: match-engine · season-save · player-database · match-client-core]
                                                    │
   TRACK S (host-free, unblocked)                    │                    TRACK C
   ───────────────────────────────                   │            ──────────────────────────
   A1 #30 T0 ─┬─► A2 #30 T1 ──┐                     │            B1 P1 frame ──┐
              │               │                      │            B2 #37 T0 ─┬─►B3 #37 T1
              └─► A3 bootstrap─┤                     │            B4 P3 view ─┤
                    └─► A4a ───┤                     │            B5 #38 T0 ──┘
                              ▼                      │                    │
                        A4 #30 T2 ──► A5 #30 T3      │                    ▼
                              │                      │            B6 ⬥ renderer decision
                              │                      │                    │
                              └──────────► PM-2-sim  │                    ▼
                                              │      │                  PM-1
                                              └──────┴────────┬───────────┘
                                                              ▼
                                            C1/C2 #44 ──► C3 screens ──► C4 new-game flow
                                                              │
                                                              ▼
                                                           **PM-2**
                                                              │
                                                              ▼
                                              D1 #28 · D2 #29 · D3 #41 · D4 #40 · D5 #31 ──► PM-3
```

**Critical path to PM-2:** A1 → A2 → A4 → A5 → ~~C1 → C2~~ → C3 → C4, with A3 feeding A4 and Track C
converging at C3. **C1 and C2 LANDED August 13, 2026** (#44 Discipline & Suspensions, C1 T0+T1 +
C2 T2 in one commit) — the critical path now reads A1 → A2 → A4 → A5 → **C3 → C4**, both still open
and both gated on client governance (§6). Roughly **13–16 landings to PM-2** on the critical path
as originally scoped, plus 5–6 on Track C running in parallel; two of those landings are now behind
us.

**Amended July 26, 2026.** A4a is no longer a *predecessor* of A4 — A4 landed with the model's shape
pinned and its numbers provisional, which is the right factoring: the loop does not depend on the fit, only
on the fit being honest about itself. A4a instead sits behind the new **A4b** (make the match playable),
which is now the critical path to **PM-1** and to any calibrated table:

```
   A4 #30 T2 ✅ ──► A4b ⬥ playable match ──► A4a calibration ──► (recalibrated quick-sim)
        │                   │
        └──► A5 #30 T3 ──► PM-2-sim        └──► PM-1 (Phase B's exit becomes reachable)
```

---

## 9. Risks

| Risk | Severity | Mitigation |
|---|---|---|
| Round-resolution model diverges from engine results; league tables feel wrong | **PARTLY RETIRED, PARTLY CONFIRMED — August 12, 2026 (A4a ran)** | The corpus exists and the three parameters are fitted and locked, so the *means* now agree with the engine to a measured tolerance instead of to a guess — that half of the risk is retired and can be re-checked in seconds against the committed rows. **The other half is confirmed and quantified:** the engine's scorelines are over-dispersed relative to the Poisson shape KD-7 specifies (z = +5.40), so a quick-sim table will show **systematically more draws and fewer decisive results** than the same fixtures played through the engine — 19.2% engine draws vs 26.8% modelled at `dSquad ≈ 0`, measured at n = 198. That is exactly this row's failure mode, surviving a fit that did its job, and it needs a model-family decision (`ERR-030-034`), not another calibration. |
| **A production match cannot develop play at all — ball velocity identically zero, possession never granted, every match 0–0 (ERR-030-014)** | **RESOLVED July 26, 2026 (A4b)** | Found by A4a's KD-8 Step 0 pilot, which refused to proceed and thereby saved a ~5 h fit against a table of zeros. Root cause diagnosed to a closed loop between the at-rest kickoff, `RunFirstTouch`'s moving-ball gate, and the possession-gated kick. Fixed by **A4b** the same day — five seams, four found by running the engine (see A4b). PM-1 and A4a unblocked. Evidence: `round-resolution-corpus.md`; fix: `match-engine-design.md` §5.Z |
| The league strength spread is too small to move engine results, so the table is noise regardless of the quick-sim | **High (now TESTABLE — A4b landed)** | `league-bootstrap-design.md` KD-8 **Step 0**: a ~20-match pilot at the ramp extremes runs BEFORE the 9 h corpus; if the extremes are indistinguishable, raise `LeagueStrengthSpread` first rather than fit three parameters to noise |
| A generation change silently invalidates every save (rosters are regenerated from the world seed, not persisted) | **High** | Pinned golden vector (`LeagueBootstrapGoldenVectorTests`, KD-10), verified non-vacuous; a generation change must re-pin in the same commit and is treated as save-breaking |
| Spec-defect latency — T0s surface ERR-class findings against never-compiled specs (C5) | **High (certain)** | Expect 1–3 per landing; keep code-side adversarial review; file ERRs against spec text as the project already does |
| ~~Unity host access never materialises~~ **Retired** — cleared July 19, 2026 (`certification-platform.md` v1.4 ✅ PINNED) | — | Superseded by the row below |
| **The Unity render skin accumulates untested logic, because no CI gate can compile a line of it** (C2, B6 supersede) | **High** — the shipping UI is now Unity (owner decision, Aug 3, 2026), so this surface grows every landing | Keep `match-client-unity` a logic-free adapter: every decision lives in gate-compiled `match-client-core` / `ui-framework`, the `MonoBehaviour` only assigns transforms and forwards input. Budget a cert-host run **per P4/P5 landing**, not one at the end. Do NOT extend the Unity shim to fake `MonoBehaviour`/`GameObject` — a lifecycle-free stand-in makes a dead render loop report green (ERR-030-014's failure mode) |
| The browser client (`src/match-client-web/`, 34 tests) rots now that it is not the shipping surface | Low | Keep it green as the host-free reference harness — it is the only surface that exercises read/playback/intent end to end in CI. If it is ever allowed to fail, delete it deliberately rather than quarantining it |
| Phase B expands to chase the #37 §7.2 deferred producers | Medium | PM-1 ships possession/territory/score/heatmaps; producers are a separate match-engine change |
| Save-migration debt accrues silently once PM-2 saves exist (C4) | Medium | Force the decision at the PM-2 exit gate |
| #30 T2's fixed tick order gets re-pinned by later specs | **Low** | Already mitigated — ERR-030-002/004/006/007/008/009 pre-declared the null seams for #41/#31/#34/#32/#43/#44 |
| A3 bootstrap drifts into #47's data-model territory | Low | Design note explicitly consumes #27's format and defines none |

---

## 10. What this roadmap deliberately does not do

- **It does not finish the specification set.** #35, #36, #39, #42, #45, #46, #47, #48, #50, #51, #52
  and the #38-screens / #49-content slices remain unauthored, on purpose. The roadmap's own text
  already defers two of them (#39: *"do not front-load it"*; #52: *"deliberately deferred"*).
- **It does not deepen any minimal tier.** Every Phase-D item is the identity the deep tier later
  modulates — the discipline every management spec was authored under.
- **It does not touch the match engine's determinism, save, or event architecture.** Those are the
  cross-cutting invariants that genuinely required whole-system foresight, and they are already
  specified, implemented and test-locked. That is precisely why the remaining work can be sequenced
  by playability rather than by dependency fear.

---

## Version History

| Version | Date | Change |
|---------|------|--------|
| v1.35 | December 28, 2026 | D-25: rating and positions amendment approved, wider spread of youngsters. |
| v1.34 | December 28, 2026 | D-24: ageing by kind of attribute, variety among new players, prices on the new rating. |
| v1.33 | December 28, 2026 | PR #603 is merged, so D-18 to D-23 stand together. The After PM-2 list names the build order D-20 set. No decision changed. |
| v1.32 | December 27, 2026 | D-23: asking prices shown, 14 days before the board acts, board type shown, optional assistant while skipping. |
| v1.31 | December 26, 2026 | D-22: formations, saved plans and player instructions in careers. |
| v1.30 | December 26, 2026 | D-21: career rules and the priority of quality over dates. |
| v1.29 | December 26, 2026 | D-20: PM-3 in two parts, manager-picked eleven, per-club decisions, board-set budgets, expiring contracts, youth direction. D-13, the PM-3 section and the deferral list updated to match. First recorded as v1.27. |
| v1.28 | December 25, 2026 | Owner decisions D-18 (fast match simulation with full analytics, before PM-3's transfer screens) and D-19 (daily time, training load, people and rivalries). Checklist item 4 records the owner's play session; no item marked done. The After PM-2 list, C1a and the depth phase's refit wording follow D-18, and D-18 and D-19 point to the designs' amendment tables. #36's nation id and catalogue are excepted from the deferral past PM-3, and midweek rounds are the first part of the career world design's step W2. |
| v1.27 | December 23, 2026 | Owner decision: add the match highlights viewing mode to the depth phase's presentation tranche. No change to PM-2, PM-3 or D-15. |
| v1.26 | December 24, 2026 | C6 backlog: #43 has an assembly; its one finding stays deferred to T3. No order or decision changed. |
| v1.25 | December 22, 2026 | Checklist items 2 and 3 done at `f87c1915` after the pinned-host acceptance run; §1 PM-2 status and the measured season time updated. Items 4 and 5 stay open. No decision, scope or order changed. |
| v1.24 | December 21, 2026 | Checklist item 1 done: Squad and Availability merged in PR #595 (`ed642d33`). Career-lane item 4 and the C3 row are updated to match. `check-driver.sh` reports `HARNESS OK` at `ed642d33`; Unity has still not compiled the driver. Items 2 and 3 are next. No decision, scope or order changed. |
| v1.23 | December 21, 2026 | Checklist item 1: record the passing pinned-host checks for the Squad and Availability candidate at `1b7c8810`; the item closes on merge. |
| v1.22 | December 21, 2026 | Record the Squad and Availability UGUI candidate and keep item 1 open for pinned-host verification. |
| v1.21 | December 20, 2026 | Career-lane item 4: UI Toolkit T1 used both host sessions without its exit; the PM-2 career lane is released to UGUI under presentation design §4.1 rule 4 (rule 5 holds it through PM-2 acceptance). The owner accepts the release by merging the session 2 receipt. The item now opens with the current status, and the D-16 dependency is marked historical. |
| v1.20 | December 12, 2026 | PM-2 checklist items 2 and 3: pointer to the new pinned-host runbook and driver v2.6, and the two host-free `ClientApp.Tests` locks. No item marked done; no decision changed. |
| v1.19 | December 12, 2026 | Status sync to main `7463566`, documentation only. §1 PM-1 and PM-2 status notes. §5.1: the #441 update, W9's three gates in step 9, and the #19/#20 D5 closure. §5.1a: engine-lane item 5, career-lane item 4 (T0b merged, T1 next), the 114-minute measured season, the PM-2 acceptance checklist, the board-verdict verification gap, the disclosed limitations, and the dated E5 re-baseline. §8's PM-2 dependency text follows D-17. No decision, scope or order changed. |
| v1.18 | December 9, 2026 | PM-2 join wording aligned with D-17 (current constants, scale mismatch stated) instead of the replaced mean-bar condition. No decision changed. |
| v1.17 | November 30, 2026 | Record owner approval of the T0b text and distinguish it from landing. |
| v1.16 | November 30, 2026 | Career-lane item 4: record the T0b technical review and pending owner approval, the untimed T0b gate, the T1 timebox and the mixed Match View T4 gate. |
| v1.15 | November 30, 2026 | Career-lane item 4: UI Toolkit T0a result recorded (Go for screens built wholly in UI Toolkit, host session 2; the lane is not released). T0b is next. |
| v1.14 | November 24, 2026 | Owner decision D-17 recorded: the quick-sim keeps its current constants, and the engine/quick-sim scale mismatch is a known PM-2 limitation. Step 10 and step 11 notes amended; engine lane item 4 closed. |
| v1.13 | November 24, 2026 | Engine lane item 4 run: A4a recaptured on `45d32d1`. With the shipped constants, KD-8's mean bar FAILS, and the D-09 refit also fails on KD-7's `LambdaMax` clamp. No `[GT]` moved; owner decision recorded as an open issue. |
| v1.12 | November 20, 2026 | #44 T3 implementation and outcome contract recorded. T3 is independent of UI Toolkit T0a and precedes the PM-2 A4a recapture. |
| v1.11 | November 20, 2026 | Record owner decision D-16 (UI Toolkit for menus and management screens; UGUI for the match pitch) in the decision register and §7; link the new design supplement. Owner answered Q1: the migration starts now, alongside PM-2; career-lane item 4 note records the PM-2 dependency and the owner-confirmed fallbacks (Q5, extended by Q6; PR #560 review). |
| v1.10 | November 20, 2026 | C3: Career Home standings paged for keyboard reach at 200% after the second `52d1f000` run. |
| v1.9 | November 20, 2026 | Step 9 and the engine lane point at the current #441 evidence after W8 C, #434 and #440 A′. W9 still depends on #441. |
| v1.8 | November 20, 2026 | C4 complete: career startup checks 6–8 passed on the pinned host; Career on at startup. |
| v1.7 | November 19, 2026 | Record Career Home round scores and the goal-difference column under C3, with pinned-host validation pending. |
| v1.6 | November 19, 2026 | Status sync: #434 and #440 A′ merged; step 3 complete. |
| v1.5 | November 19, 2026 | C3 schedule validated on the pinned host; fixture list paged for 200% keyboard reach. |
| v1.4 | November 19, 2026 | C4 shutdown cancellation merged and accepted on the pinned host. |
| v1.3 | November 19, 2026 | Integrate the schedule candidate with PR #550 and reconcile C3/C4 validation status. |
| v1.2 | November 19, 2026 | C3 fixture list and calendar implemented in opt-in Career Home. |
| v1.1 | November 18, 2026 | #440 A′ characterization and pinned Unity recorded. |
| v1.0 | November 18, 2026 | #440 A′ implemented (ERR-014-011); characterization and Unity pending. |
| v0.99 | November 18, 2026 | #440 D1: cut to A′; Stage B experiment and caps withdrawn; step 3 updated. PR #544 merges main. |
| v0.98 | November 16, 2026 | Merge remote main `75485fca` (PR #543) into PR #539: both header and version histories kept newest first; the PR's duplicate v0.89–v0.94 labels are branch-local #539 records. Scope, order and status unchanged. |
| v0.94 | November 10, 2026 | #434 implemented/measured in draft PR #543; six-seed default identity, 90 primary captures and full Linux gate pass. Host and owner football review pending; #440 remains separate Stage A. Renumbered from v0.93 when merging main #546 (November 16). |
| v0.93 | November 12, 2026 | Reconcile step 8 and engine-lane item 2 to W8 C / PR #542's completed paired comparison and passing pinned-host run at `fdbbff5a` (939 passed, 0 failed, 16 skipped, 1 existing inconclusive). No gameplay or sequencing decision. |
| v0.93 (branch-local #440) | November 10, 2026 | Branch-local #440 Stage A complete: exact six-seed observer neutrality, 37/37 passive immediate regains and full Linux gate pass; owner and Unity pending. |

| v0.92 | November 6, 2026 | Historical header entry above: W8 C implementation authored with snapshot v28; pinned-host validation was still outstanding at that writing, subsequently completed and merged in PR #542. |
| v0.97 | November 5, 2026 | AR-2 T5: maintained client-design pointers advance to v0.42; owner preflight, projection recovery and test-gap fixes recorded in §5-P8. No scope, order or status change. |
| v0.96 | November 5, 2026 | Citation sync only: `interactive-unity-client-design.md` is now v0.41 (§5-P8 brought up to the reviewed client; ERR-031-016 filed, ERR-038-006 amends #38). No scope, order or status change. |
| v0.95 | November 5, 2026 | Transfer/finance screens: Gate A and design recorded, host-free half landed (§5-P8); Unity pages pending. |
| v0.91 | November 5, 2026 | Merge main #537 and retain both evidence contracts (37 directories); summarize recorded-full-time censoring alongside the BallLoose exclusion; exclude the capture from Unity CI LFS pulls. No capture, frozen-policy or gameplay change. |
| v0.94 (branch-local #539) | November 4, 2026 | D-13 partly decided: starting transfer budget (ERR-040-004), transfer and finance screens in PM-3, regen drift measured; genesis-budget link points at the resolved archive. |
| v0.93 (branch-local #539) | November 4, 2026 | Parked D-P7-6 draft v0.11 gains §11 (carry-forward from `148a01a`); D-11 row and career-lane item 2 pointers made version-neutral. No scope or ordering change. |
| v0.92 (branch-local #539) | November 4, 2026 | Owner confirmed the D-11 answers quoted in D-P7-6 §2.1/§2.2 and parked the D-P7-6 draft (v0.10, status only). D-11 row, career-lane item 2 and the later-tranche bullet point at the parked draft. No ordering or scope change. |
| v0.91 (branch-local #539) | November 4, 2026 | Record failed AR-3 and proposed D-P7-6 v0.9 fixes and owner answers on deferred staff, queued coach policy and varied opponents; interactive career/delegation deferred together until staff; PM-2 Home resolution retained; retain ratified order and restore explicitly historical November 2 draft reference. Client design v0.36. |
| v0.90 (branch-local #539) | November 4, 2026 | D-P7-6 v0.8 lock/provenance/review follow-up and indexed P7b shutdown limitation; client design v0.35. Product choices and implementation status unchanged. |
| v0.89 (branch-local #539) | November 4, 2026 | Record confirmed D-11 delegation/save/exit/medical/discipline choices in the decision register and canonical v0.7 amendment; retain current main ordering and P7b host-validation boundary. |
| v0.90 | November 4, 2026 | Pre-C review closeout: complete digest retention in LFS, pointer-safe hygiene, portable reproduction, rule 1.1 excluding non-contact BallLoose outcomes with unchanged selections, explicit same-frame and coverage limits; no gameplay change. |
| v0.89 | November 4, 2026 | Close engine lane item 1: freeze Pre-C source/runtime/configuration and exact-touch/team observer at `1d3cebf3`; reproduce all six adopted post-law B digests in plain and observed Linux .NET captures; verify full digest/ball/event neutrality and retain raw attribution/order evidence. W8 C implementation and its paired/host validation remain next. |
| v0.88 | November 3, 2026 | Consolidate PRs #532/#533/#534 against main #535: retain revised and ratified no-Early-Access ordering, D-11 no-mid-match-save amendment and D-P7-6 draft v0.6; archive the completed #526 host gap; client design v0.33. Parallel v0.85 records below retain their provenance. |
| v0.87 | November 3, 2026 | **§5.1a ordering RATIFIED** by Anton Zymin. It is now the ordering authority (status paragraph and §5.1 intro updated); the §5.1 step table keeps exit criteria and history. It approves no contract, authorizes no gameplay or tuning, does not amend KD-W1 and does not un-park the D-14 list. D-13 and D-15 remain pending. |
| v0.88 | November 3, 2026 | Consolidate PRs #532/#533/#534 against main #535: retain revised and ratified no-Early-Access ordering, D-11 no-mid-match-save amendment and D-P7-6 draft v0.6; archive the completed #526 host gap; client design v0.33. Parallel v0.85 records below retain their provenance. |
| v0.86 | November 3, 2026 | **No Early Access planned.** Owner decisions: D-14 (no Early Access at this time; release work parked until an owner-called release-readiness checkpoint), D-08 (PM-2 engine = W8 C + #434/#440; #441/W9/W10 do not block PM-2; no PM-2 freeze), D-09 (ERR-030-034 shape gap recorded as a known PM-2 limitation; resolved with the governed final recapture in the depth phase), D-10 extended to the checkpoint, D-13 reframed as PM-3 product scope; D-15 (depth-phase order) pending until PM-2. §5.1a revised: quick-sim check (recapture + mean bar, refit on failure) replaces the PM-2 freeze/refit; PM-3 and a tranche-based depth phase follow; the November 2 after-PM-2 list is parked. §5.1 rows 10–12 and D6 annotated. League-bootstrap supplement v1.12 and client design v0.32 record D-09 and D-10. |
| v0.85 | November 2, 2026 | Delta from branch `claude/eloquent-dijkstra-0i7ahb` after merging #531, whose numbering (D-11 to D-13) and §5.1a are retained unchanged. Adds: the #526 host-evidence-gap open issue link; the ClientApp whole-test-assembly reading of D-01a item 2; and #44 T3's cross-lane dependency (draws on #30's `0x22` stream per FR-DC-019 / #44 §8; lands before engine-lane item 6's capture/refit, which now waits for it). The PM-2 placement of #44 T3 is owner-confirmed. |
| v0.85 (main #535) | November 3, 2026 | §5.1 working sequence, shared item 1: #526 post-merge host validation done at `ea84be27`, with its evidence linked. No ordering or decision change. |
| v0.85 (branch-local #534) | November 2, 2026 | §5.1a ratified by Anton Zymin as the ordering authority (status line, §5.1 intro note, v0.84 blockquote superseded). D-11 amended the same day: no mid-match saves; quitting a match abandons it, round unplayed; automatic starting eleven; the withdrawn "unfinished matchday resumes" wording recorded in the row. Career lane item 2 points to the PROPOSED D-P7-6 #30 amendment draft v0.2 (size back to L; no save-format change); PM-2 join wording updated. |
| v0.84 | November 2, 2026 | Register: D-10 corrected to DECIDED (October 18, matching the client design); D-11 (interactive PM-2 managed fixtures, unfinished-matchday resume) and D-12 (client-only host slots during W8 C) recorded as owner decisions of November 2; D-13 (Early Access scope and the three career-integrity choices) added as pending. New §5.1a: working sequence to Early Access as a PROPOSED ordering pending owner ratification (shared items, engine lane, career lane, host scheduling, PM-2 join, post-PM-2 release sequence). No contract approved, no gameplay or tuning authorized. |
| v0.83 | October 30, 2026 | Merge remote main into PR #521: retain the career lane D1–D5 landings and main's D6/D-10 decision, Gate-J acceptance and approved W8 C spec application. Earlier duplicate version labels below are preserved branch-local history. |
| v0.76 (branch-local #441) | October 20, 2026 | Develop #441 independently of W8 C; land after its measurement, before W9. Link corrected local census and preserved evidence. One geometric passage has no selectable witness under the existing 10 Hz/first-eligible-start contract on observed trajectories; delayed take-off remains a possible #10 change without composed contact proof. Initial zero withdrawn; #441/W9 open. D-05 and landed D-07 status unchanged. |
| v0.82 | October 30, 2026 | W8 C spec application: ERR-011-021 applies the approved wording to #11 (sections 2/3/4/5/7, appendices), the restart contract §5.3 and the Match Engine design, with back-props ERR-005-003 (#5) and ERR-021-008 (#21); code half deferred to the C implementation landing. Review round 4: names ERR-005-003 and ERR-021-008. Review round 5: adds #11 section 4 to the landing. Review round 6 (October 30, 2026): full-time restore contract and the T-5.1.10.7 reset expectation corrected (no version bump). |
| v0.81 | October 30, 2026 | W8 C wording approved by the owner October 29 with the recommended eligibility rule (contract v0.5); step 8 approved-contract and D-07 prerequisites marked met. Spec application and implementation remain. Merge latest main, retaining its v0.80 Gate-J acceptance record and both tracking histories. |
| v0.80 | October 30, 2026 | S0 Gate J accepted: PR #520 (J-05) merged `642294d1`, completing the Gate-J conditions; the owner signed off October 30 ([record](p5b-real-client-acceptance.md) v0.15 §19). B9b headline amended to host acceptance MET; B10 records J-05 landed. E5 stays open. |
| v0.79 | October 28, 2026 | §5.1 D-01a: per-PR host evidence is graded rather than a broad EditMode run — compile on every source-affecting head; EditMode filtered to changed assemblies plus Unity-sensitive suites; whole MatchEngine only for behaviour/layout changes or engine-evidence windows; no host run when the source trees match an evidenced head. Full EditMode once per host cycle on `main`. Ratified by Anton Zymin October 28, 2026. Sequencing/operations only; no spec change. |
| v0.78 | October 22, 2026 | Gate J fixes J-01/J-02/J-04 implemented and host-verified on `client/p5b-host-acceptance`; technical CONDITIONAL PASS pending the B8/B10 re-capture, one clean I-Q15 pass and owner copy approval/acceptance; J-05 in PR #520 ([record](p5b-real-client-acceptance.md) v0.2). |
| v0.77 | October 19, 2026 | Real-client I-Q01–19 run on the pinned host; B8/B10 render-loop capture PASS; J-03 keyboard crash fixed on branch; Gate J technical FAIL on J-01/J-02 with owner items J-04/J-05 ([record](p5b-real-client-acceptance.md)). |
| v0.76 | October 19, 2026 | C3/C4 governance and host-free career shell on `feat/c3-c4-career-shell`; D6/D-10 decided (saves breakable through PM-3). C3, C4 ◑; D6 ✅. |
| v0.82 | October 21, 2026 | D5: #31 T2 AR rounds 4-5 closed (the 5-round budget is spent; the last round had 0 High). The #28 roster mutators are internal. The counterparty ledger stays an open owner decision. |
| v0.81 | October 20, 2026 | D5: #31 T2 AR rounds 2-3 (calendar-anchored window, counterparty-ledger decision recorded as an open issue). |
| v0.80 | October 20, 2026 | D5: #31 T2 landed (production port, bid seam, genesis, roll step (d″)); bootstrap template 3/8/7/5. |
| v0.79 | October 19, 2026 | D1: #28 season boundary landed (ERR-028-024 / ERR-028-025); only T3's deep curve remains. |
| v0.78 | October 19, 2026 | D5: T2's owner blockers decided and landed (ERR-031-004 bootstrap 23 below the cap; ERR-031-005 stable PlayerIds). |
| v0.77 | October 18, 2026 | D5: #31 T1 landed (XFER codec, frame v8); T2 recorded owner-blocked on squad capacity and the id model. |
| v0.76 | October 18, 2026 | Phase D rows D2/D3 corrected (career-season-save lane): D2's slot-1 remainder and D3's ERR-041-010(b) remainder were both closed in August (D1 T2a / the balance pass); D3 records the October 18 mutation re-verification and the `HardContacts` deep-tier residual. No implementation change. |
| v0.75 | October 18, 2026 | §5.1 specification gates: the #3 FR-03 `AgentPosition` line was stale, because `ERR-003-009` landed it October 10. It is now recorded as closed, with `ERR-003-010` completing §4.2.4/§4.5.1/§8.3. Sequencing only. |
| v0.74 | October 18, 2026 | PR #515 merged 1a3b4271; D-07 landed. Six-seed census: 0 D-07 free kicks, all six B digests unchanged. Avoidance residual filed in open-issues. |
| v0.73 | October 18, 2026 | PR #515 review fixes at `a7800579`; PR CI green and pinned-host Unity validation met (MatchEngine 826/0/16 skip/1 inconclusive; GoalkeeperMechanics 107/0/27 skip). Landing remains. |
| v0.72 | October 18, 2026 | Owner selects D-07 option A; implement general outside-area contacts and carries before C, reuse v27 pending state and DFK restart, and retain governing-host/landing and comparison-anchor follow-up. |
| v0.71 | October 18, 2026 | PR #511 merged c0ffd0d2 with final-head CI green and governing host met; step 7 landed; post-law B digests adopted; exact touch/team keeper-release follow-up required in both B→C arms. |
| v0.70 | October 17, 2026 | Resolve both W8 B measurement questions on Linux .NET with the exact frozen instrument; mark the October 10 #11 v0.18 / ERR-011-019 prerequisite done; C drafts follow #511, D-07 at C closeout. Final-head CI and merge remain. |
| v0.69 | October 17, 2026 | — | PR #511 governing Unity closure at e58577de; identical runtime trees on evidence/docs successors. Final Linux CI/merge remain; step 7 not landed. |
| v0.68 | 2026-10-16 | — | PR #511 adds the separately owner-approved own-release law and avoidance; v27 supersedes B v26; post-law B→C anchor and final-head CI/Unity gates remain explicit. |
| v0.67 | October 16, 2026 | PR #511 review: separately track the own-release re-handling Law 12 gap; require its scope/deferral disposition before the B→C baseline freeze. No C approval, gameplay or D-03 change. |
| v0.66 | October 15, 2026 | Step 7 local branch progress: all six policies wired, pending-foot-action interruption included, frozen-anchor evidence linked; final-head Unity validation remains open. |
| v0.65 | October 15, 2026 | PR #510 review: remove the completed T3b2 final-head host check from D4's outstanding work; retain separate enablement/balance and T3c+ work. |
| v0.64 | October 15, 2026 | #40 T3b2 host compile closed: PR #503 merged after its final-head Unity 6000.4.9f1 compile and EditMode run. Step 5 and D4 updated; enabling `DeepRevenueEnabled` stays a separate decision. |
| v0.63 | October 15, 2026 | Step 4 (substitutions) landed with PR #505: match-flow §6 implemented with schema v25 and match save format v3; the next free snapshot version is v26. The deferred-substitution contract paragraph now records the landing. |
| v0.62 | October 14, 2026 | #40 T3b2 amounts implemented with a default-off config gate; step 5/D4 narrow to final-head host validation and separate enablement. Merged with main; retain step 2a close-out and the step 6 anchor freeze. |
| v0.61 | October 13, 2026 | Step 6 pre-B anchor frozen at `3974b78` on the Linux .NET lane: the W8 report is identical to ERR-011-018 except schema-v24 terminal digests, foul/card 49/7/2, no `OutOfPlay` tick on any W8 seed. Step 7 (W8 B) is next on the engine lane; B must be measured on the same lane. |
| v0.60 | October 13, 2026 | PR #502 review: clarify that the stall-audit sampling limitation applies after tick 3,600. Step 2a closure and evidence are unchanged. |
| v0.59 | October 13, 2026 | PR #500 close-out: step 2a done at merge `3974b78b`, with pinned Unity compile/regression/inposs evidence and both-platform, both-half six-seed stall audits linked; retain the sampling limit and remove this defect's baseline/calibration block. |
| v0.58 | October 12, 2026 | PR #500 review: make the post-fix, six-seed/both-platform stall audit an explicit pending step 2a closure check; regression/share passes alone do not establish it. |
| v0.57 | October 12, 2026 | Owner-prioritized step 2a after merged #499: ERR-001-007 frame/state deadlock correction, failing-before locks, final-head pinned Unity compile and inposs gate. It precedes new engine baseline/calibration capture. |
| v0.56 | October 10, 2026 | Step 3 status: #7's `OcclusionFilter.IsOccludedByAnyAgent` text landed as `ERR-007-005` (#7 §3.2.7), so with `ERR-008-025` and `ERR-011-019` all three #7/#8/#11 reaction spec corrections named in step 9 have landed; W10 still waits on closed B→C evidence. Sequencing only. |
| v0.55 | October 10, 2026 | Owner decided D-03 (`Recovering` stays ineligible), D-04 (tackle-foul cooldown bypass retained) and D-05 (#434/#440 included after B→C; #434 formation/Duty in PM-2 scope). None changes behavior before B, so step 6 has no pending decision and freezes current behavior. |
| v0.54 | October 10, 2026 | Decision register links the new D-03/D-04/D-05 option packets (`pre-b-decision-packets.md`). Prepared, not decided; no sequencing change. |
| v0.53 | October 10, 2026 | Step 3 status: the #8/#11/#3 spec-text corrections and the narrowed #20 FR-CS-008 erratum have landed (`ERR-008-025`, `ERR-011-019`, `ERR-003-009`, `ERR-020-008`). #7, the #19/#20 normative amendment and the certification-platform C# row remain open. Sequencing only. |
| v0.52 | October 10, 2026 | Codex review on PR #493: §5.1's evidence anchor still described `93de60f6` as production `main` and left steps 1–2 pending after `main` (#492, #494) was merged in. The anchor is now `ad64d02` with #494's 1,064 / 0 / 3 EditMode result, steps 1–2 are marked done, and the queue's "repair red EditMode first" item is marked done. Sequencing only. |
| v0.51 | October 10, 2026 | D-01a ratified by the owner. Substitution census recorded: zero requests from the four frozen drivers, so the substitution → pre-B edge is removed (step 6 no longer waits on it). Merged `main` (#492/#494); this PR's roadmap rows were renumbered v0.48/v0.49 → v0.49/v0.50 because #494 claimed v0.48. Sequencing only. |
| v0.50 | October 9, 2026 | PR #493 review corrections: operational host queue applies now; licensed CI has no blocking deadline and scheduling stays outside normative specs. Capture budget uses measured ~90 s/match; C1 lower-bound claim is disproved. Historical phase/graph labels point to current PM-2 anchor/refit gates. |
| v0.49 | October 9, 2026 | Consolidated parallel implementation lanes; single-host queue proposal; named spec consumers; census-dependent substitution/schema ordering; selected PM-2 engine anchor/capture budget; owner decision deadlines. Sequencing only, with no gameplay or normative approval. |
| v0.48 | October 9, 2026 | EditMode clean on the pinned host: the shared `TestingStrategy.RepositoryRoot` and two SeasonSave `[Timeout]`s fix the six recorded failures; 1,064 passed / 0 failed / 3 ignored. B9b's compile and EditMode checks are both discharged; real-client I-Q01–19, B8/B9b/B10 and Gate J remain due. Evidence `docs/tracking/evidence/host-clean-editmode-20261009/`. |
| v0.47 | October 9, 2026 | Pinned-host compile and EditMode run of main `93de60f6` (covers #487 L2, #489 screens, #491 T3b1): 0 compile errors after the Editor resolved `com.unity.ugui`; 1,025 passed / 6 failed across two runs (four tracked repo-root locks, two SeasonSave Unity-timeout tests that predate all three PRs; overall status Failed). B9b's compile check is discharged; a passing EditMode run, real-client I-Q01–19, B8/B9b/B10 and Gate J remain due. Evidence `docs/tracking/evidence/host-93de60f6-20261009/`. |
| v0.46 | October 8, 2026 | #40 T3b1 implemented: day-completion slot 11a, zero inputs, sole disabled gate, no finance save cursor. Final-head Unity compile pending; T3b2 amount model remains next. |
| v0.45 | October 8, 2026 | B9b: complete screens merged to main through #489 at `1c8366d` before host acceptance; screens record v0.11 retargets the pinned-host run to main. Host acceptance remains open. |
| v0.44 | October 8, 2026 | Owner approves keyboard pitch inspection: journey v0.36 / binding contracts v0.5 and screens validation v0.10. Host acceptance remains open. |
| v0.43 | October 8, 2026 | Screens validation v0.9: explicit journey §9.3 Match View Tab order and permanent 141-role contract parity test. Host acceptance remains open. |
| v0.42 | October 8, 2026 | Screens validation v0.8: focus-overlay layout exclusion, live comparison tags and complete approved copy; 141-role audit and native QA boundaries recorded. Host acceptance remains open. |
| v0.41 | October 8, 2026 | Screens validation v0.7 restores approved legend/hash while retaining keyboard inspection; native acceptance gates remain open. |
| v0.40 | October 8, 2026 | Screens validation v0.6: composite keyboard pitch inspection and permanent focus-policy/projection regressions; native input/compile/host gates remain open. |
| v0.39 | October 8, 2026 | Screens validation v0.5: Codex keyboard-focus corrections and bounded before/after checks; 3113d82 CI green, corrected-head host/CI acceptance remains due. |
| v0.38 | October 8, 2026 | Screens validation v0.4: native allocation constraints and positive controls for Unity; checked counter retained on Linux. Editor/lock/runtime/performance gates remain open. |
| v0.37 | October 8, 2026 | Screens validation v0.3: ac9a0ac CI green, allocation-counter positive controls and explicit 10× host layout profiling; Unity/runtime gates remain open. |
| v0.36 | October 8, 2026 | PR #489 layout/refresh/history corrections and validation v0.2 pointer; exact-head Unity/cert/product gates remain open. |
| v0.35 | October 8, 2026 | Records L2 merged through #487 and the complete P5b screen candidate/validation procedure; all Unity/cert/product acceptance remains open. |
| v0.34 | October 7, 2026 | Follows L2 v0.7 Codex canonical-base selection fix, 67 supplementary cases and the prior-head standard CI pass; corrected-head CI/pinned Unity still gate L2 landing and P5b screens. |
| v0.33 | October 7, 2026 | Records L2 implementation candidate and targeted evidence; canonical PR/pinned Unity merge gates remain open. P5b screens follow L2 landing; B8/B9b/B10/Gate-J acceptance remains due. |
| v0.32 | October 7, 2026 | B9b records the consumed lifecycle/identity slice (#482, #485) as landed and validated on the pinned host at `5d112bab`, per validation record v0.5. #49 L2 and the four screens come next; B8/B9b/B10/Gate-J acceptance remains due. |
| v0.31 | October 5, 2026 | PR #479 review corrections restore B9b’s remaining screen scope and decision/navigation constraints; implementation plan v0.2 and client-plan pointer v0.28. Foundation landed; full acceptance remains open. |
| v0.30 | October 5, 2026 | Records #470 foundation merged and sequences the consumed lifecycle/identity plan v0.1, then L2-dependent copy/scale/screens. B9b/full journey/host acceptance remains open; client-plan pointer v0.27. |
| v0.29 | October 5, 2026 | B9b records the #470 review fix (inactive-ancestor roots refused in the host-free validator), its Unity compile (0 errors) and ClientApp.Tests 26/26 EditMode run, and the owner's merge-on-green decision. B9b stays open for the full journey and its cert-host run. |
| v0.28 | October 4, 2026 | B9b records the #470 exact-head Unity 6000.4.9f1 compile at db38e211: 0 errors, two deferred CS0618, one pre-existing CS0219; CI run 37243726582 green with the Unity tests job skipped. Foundation merge awaits the owner's call; B9b stays open for the full journey and its cert-host run. |
| v0.27 | October 4, 2026 | Records the #470 foundation candidate refresh after #478 landed Gate I/owner acceptance; B9b remains open for the full journey, with fresh CI and exact-head pinned Unity compile required before foundation merge. Maintained client-plan pointer advances to v0.24. No host/implementation completion inferred. |
| v0.26 | September 10, 2026 | **D4 #40 T1b landing.** The D4 row records the finance sub-blob's composition into #30's `SeasonSaveCodec`, `SEASON_SAVE_FORMAT_VERSION` **6 → 7** (`ERR-030-049`), the required `Save` parameter and restored `SeasonSaveContents.Finances`, `RequireDestinationCarriesNoFinances` as Appendix B.1's fourth destination guard, and the intra-Tier-7 `season-save` → `club-finances` reference. The remainder narrows to T2 (bootstrap, step-(b') wiring, the `SeasonLoop.Restore` resume seam, first #27 consumer) and T3. No PM milestone, exit criterion, phase, constraint or later D-item moved; nothing is pulled forward. Version claimed against `main` at `81c6ae0` — per the v0.25 row's own `ERR-030-025` lesson, that is a check and not a reservation, and it must be re-run at merge. |
| v0.25 | September 8, 2026 | **§6's "deliberately deferred past PM-3" line now carries a pointer to the audio parallel-workstream amendment**, and the amendment is now **ACCEPTED by the owner (September 7, 2026)** (`docs/planning/path-to-playable-audio-parallel-amendment.md` v0.4), documentation only — **no sequencing decision in this document changed**. The line said #48/#51 are deferred and *"none is on the path to a playable season"*, which is still true of the critical path, but it did not distinguish "off the critical path" from "must not be worked concurrently"; the September 4, 2026 owner directive authorizing parallel audio / UI / UX / localization / art-pipeline work made that gap load-bearing. The pointer was added because an amendment living only in `docs/planning/` is unreachable from the document root `CLAUDE.md` routes agents to for implementation order — the amendment existed for two days with nothing here referring to it. #51 T0/T1 and its pipeline substrate may proceed in parallel; **#48 is authorized by none of this**, and #51 T2/G3 stay blocked on #48 T0 (`D48`), captions on #49 (`D49`). No PM milestone, exit criterion, phase or constraint moved. *(Noted in passing, not fixed: this table carries **two v0.21 rows** — August 13 (C1/C2 landing) and August 21 (constraint C6) — a pre-existing duplicate left as written per this table's history convention.)* **Renumbered v0.24 → v0.25 at the merge with `main`:** the audio pointer was authored as v0.24 on a branch while `main` independently claimed v0.24 for the D4 #40 finance landing below — the `ERR-030-025` collision class (a verified identifier is not a reservation, and the check must be re-run at merge), here in the roadmap version table rather than the ERR log. Main's claim takes precedence. |
| v0.24 | September 6, 2026 | **D4 #40 T0 + T1a landing.** Records the implemented finance core and standalone codec, the T1a/T1b correction, and remaining T1b/T2/T3 work; no later D-item is pulled forward. |
| v0.23 | August 18, 2026 | **Doc-consistency pass (v1.2 checker), documentation only.** A3's Governance cell cited `league-bootstrap-design.md` at a pinned **v1.1**, which had drifted six revisions behind (now at v1.7) and would drift again; dropped the version to match the sibling A4a/A4b Governance cells, which cite the same file by section anchor with no version pin. No decision changed, no code touched. |
| v0.22 | August 18, 2026 | **Adversarial-review round-6 corrections (findings H1, H2), documentation only — no decision changed.** **H1:** the A4a row's title still read "BOTH acceptance bars recorded FAILED" — the retracted flat verdict, contradicting the row's own ✅ RESOLVED note, the PM-2-sim block, and the fitter's own output; re-titled to the two-part verdict root `CLAUDE.md` already carries (mean agreement PASS after `ERR-030-033`'s same-day re-specification, distribution shape FAIL, `ERR-030-034`), and the body's "Both KD-8 bars FAIL" lead-in reworded to "as first scored". **H2:** the same row quoted the pooled home/away correlation as "+0.004 ± 0.052 (n=378), ~4σ" — a figure reproducible only by pooling the 180 W/D/L depth rows into the fit corpus, an unsanctioned invocation that also flips the α verdict to DETERMINED and so contradicts the α figures (0.0773/0.1552, 36% single-cell leverage) quoted in the same sentence; corrected to the sanctioned invocation's printed value, **+0.044 ± 0.073 (n=198), ~3σ**, matching `round-resolution-corpus.md`, `spec-error-log.md` and S6 of `league-bootstrap-design.md`. Verified by re-running `tools/round-resolution-fit.py` on the four sanctioned slices with `--wdl-csv`: `-> MEAN: PASS`, `-> SHAPE (W/D/L): FAIL`, `KD-8 acceptance: FAIL (mean PASS, shape FAIL)`, `pooled within-bucket home/away corr = +0.044 +/- 0.073 (n=198)`. The v0.20 row below is left as written per this table's history convention. |
| v0.21 | August 13, 2026 | **C1 and C2 LANDED, together — `src/discipline/` is the 35th production assembly and suspensions are live end to end.** The critical path to PM-2 is now A1 → A2 → A4 → A5 → **C3 → C4** only. C1 (T0+T1) and C2 (T2) landed in one commit rather than sequentially, as C1 predicted: a third consumer of two proven seams (the #37-class per-tick ledger tap from B3; the ERR-030-009 resolve→filter→configure seam from #29/#41's T2). The council changed the design on two of five forks against `season-competition-loop/section-3.md` §3.4, APPROVED and later than #44 (`ERR-044-002` FR-DC-010 vs FR-DC-011/§3.4; `ERR-044-003` #44 F5 vs #30 F9, resolved by splitting `PlayerCareerStates.SelectAvailable` into `MarkUnavailable` + the new `AvailabilityComposition` so a second contributor composes with #41's back-fill), plus `ERR-044-001` (the fourth ERR-029-005/ERR-041-009-class magic-header fix, which also caught a T2 verification failure: Appendix C's "slot 19" worked example was an on-pitch index, not the synthetic post-substitution `Incoming` range). `SEASON_SAVE_FORMAT_VERSION` **5 → 6**; `SNAPSHOT_SCHEMA_VERSION` unchanged (21); draw-free throughout, FR-DC-019. `Discipline.Tests` 81/81; `SeasonLoopDisciplineTests` +14. **REMAINDER named, not scheduled here:** #44 T3, the #30-owned quick-sim card synthesis — without it only the managed club's fixtures generate cards, so suspensions are live for one club in twenty. Measured this session: engine discipline fouls/yellows/reds at 35.0/5.0/1.00 per 90, correcting the root OPEN ISSUES foul/card entry, stale since C1's own Aug-8 phase-classification change moved the upstream contact stream (an irony the pre-implementation council caught before landing, not after). |
| v0.21 | August 21, 2026 | **New constraint C6 — spec hardening does not precede the assembly.** Recorded after a review of a proposed "upgrade every legacy spec first, then implement" pipeline. The rule: a spec with no `src/` assembly is not hardened ahead of its own T0 landing — findings against it are RECORDED and discharged at T0, in the same commit as the code they govern; a spec that has an assembly is hardened now, spec + code + test in one commit. **Three grounds, all already in this document or its evidence base:** the remediation doctrine (`football-judgment-proxy-review.md` §6.3) requires spec + code in the same commit and this project requires a fix to be locked by a test that fails when reverted — both unexecutable with no assembly, leaving edited prose with nothing enforcing it (the `ERR-008-021`/`-022` chain falsified three consecutive hand-derived verification claims on first execution); C5’s own list shows the defects that matter here are found by the compiler and the first run, not by reading; and P5/KD-W1 already refuses `[GT]`s over unwired subsystems, which a spec with no assembly is a fortiori. **C6 is explicitly not "implement all 20 first"** — §6 defers fourteen past PM-3 and §10 disclaims finishing the spec set; the implementation order is unchanged. Live consequence: 6 of the finding-bearing specs have no assembly (#31, #34, #36, #43, #46, #54), holding 8 of the 32 open proxy-review findings, now deferred to their T0 landings; the other 24 are the backlog’s actual queue. Companion landing: `docs/tracking/data-contract-index.md`, a pointer-only entity → owning spec § → assembly index (it restates no field, type or range — the specs remain the sole authority). Doc-only; no `.cs` changed. |
| v0.20 | August 12, 2026 | **A4a RAN — the round-resolution quick-sim is fitted against the engine for the first time, and both KD-8 acceptance bars are recorded FAILED for reasons that are not fit failures.** Step 0 re-run PASSED (+4.000 / −3.500). 198 real `MatchEngine` matches over 11 `dSquad` buckets, ~1.4 h across four processes. Fitted: **`QuickSimBaseGoals` 1.35 → 1.2325, `QuickSimGoalRatingSlope` 0.35 → 0.2162, `QuickSimHomeAdvantageRating` 0.30 → 0.4996**. **A goal-rate measurement worth carrying forward: 3.09/match grid-weighted.** **⚠️ CORRECTED August 12, 2026 by the goal-rate match-realism pass:** 3.09 is the grid-weighted mean and the grid samples `dSquad` −5…+5 uniformly, which a real season does not. Balanced fixtures (`dSquad ≈ 0`, n=198) give **2.70 ± 0.13 vs football's ~2.7 (0.02σ)**; league-weighted 2.93 ± 0.15 (not significant). **No overshoot, no defect, no `[GT]` moved.** Two findings filed: **`ERR-030-033`** — KD-8's ±0.25 per-bucket bar sits below the sampling error of the corpus KD-8 itself sizes (15 of 22 bucket-sides have a larger standard error than the whole bar), so as specified it is unmeetable by any model and needs re-specifying rather than re-running — **RESOLVED later the same day: KD-8 A1–A5 restate it against the corpus's measured precision (per-cell `max(0.25, 2·se)` with ±0.25 kept as a FLOOR, bounded exceedances, a pooled `χ² ≤ χ²₀.₉₅(cells−3)`, an 18/bucket scoreability floor, an n ≥ 250 W/D/L depth pin), and the same fit then reads mean agreement PASS at worst |z| = 2.06, pooled χ² = 16.0 on 19 dof vs 30.1**; **`ERR-030-034`** — the engine's scorelines are over-dispersed relative to KD-7's Poisson shape (z = +5.40), producing far fewer draws than the model can, which is a second-moment gap no mean-shaping parameter closes. **Successor PRE-DECIDED and gated (August 12, 2026): `league-bootstrap-design.md` KD-7a** — NB2 (`var = μ(1+αμ)`) with `NegativeBinomialInverseCdf` pinned by name and algorithm, one uniform per side, sub-streams unchanged, and `α = 0` routing to today's Poisson path verbatim so the successor is a strict superset. **Not adopted**, on four measured gates: α is not determined by this corpus (0.0773 vs 0.1552, one cell carrying 36% of the weighted fit); NB2 closes only ~0.3 pp of the 7.6 pp draw gap; the draw deficit's mechanism is unestablished (the family that would explain it needs negative home/away correlation, measured +0.044 ± 0.073); and the capture predates the defensive wiring that moves second moments. Formerly stated inline and is the surviving half of risk row 1. Both deliberately left as owner decisions. Harness gained a sample-window knob so a single bucket can be deepened in parallel; the fitter now emits per-bucket standard errors and the dispersion test so a verdict is interpretable; `RoundResolutionFitLockTests` pins the result. Two methodology properties were **verified rather than assumed** — a slice reproduces byte-for-byte in isolation, and the split ±6 run reproduced the sanctioned pilot's 20 rows exactly. |
| v0.19 | August 7, 2026, evening | **B9c gate-verified, and the "no SDK in the authoring environment" era is over: `dotnet-sdk-8.0` installs from the Ubuntu apt archive (8.0.129) even though the dot.net installer is proxy-blocked** — owner-surfaced; every future landing should run the gate locally rather than deferring to CI. Gate: build 0 errors; ClientApp.Tests 15/15 on first execution; the FR-UI-001 scan fired on the new assembly as designed (`client-app` sanctioned, UiFramework.Tests 50/50); MatchEngine.Tests 434/2/10 — **both failures verified pre-existing at origin/main `9b8a7b4` by executing exactly those two tests there** (`sim_match_engine_close_chance` meanCosine −0.119 vs −0.10; `sim_match_engine_keeper_contact` deepDiveEarly = 1). Filed as a root OPEN ISSUES entry owned by the realism track (the close-chance and conversion-at-contact surfaces): every CI run on any branch cut from main reports these two until they are fixed or re-banded — the known floor, not a branch regression. PR #310 tracks the B9c branch. |
| v0.18 | August 7, 2026, later same day | **B9b's blocker cleared — the screen-catalogue layering decision resolved by the owner and landed as B9c: new assembly `src/client-app/` above `ui-framework`.** The four screens' `ScreenId` catalogue and `ClientScreenFlow` navigation graph are gate-compiled and test-locked (15 tests), so B9b now binds a fully decided surface: enablement from `MatchControlAvailability`, speeds from `PlaybackSpeedLadder`, navigation from `ClientScreenFlow`. The `match-engine` composition-root precedent carried the decision; `match-client-unity` was rejected as gate-invisible (§12 rule 1). §6 item 2's C3 management screens inherit the same home by precedent when P7 opens them. **No sim reach** — no schema bump, no RNG stream / domain tag / draw site, no behaviour change; nothing existing references the new assembly. **Gate not runnable** in the landing environment (no .NET SDK; CI on push is the compiler), same caveat and resolution as v0.17. |
| v0.17 | August 7, 2026 | **B9 split into B9a / B9b, and B9a (Unity client P5a) LANDED — the shell's decisions extracted host-free.** Same move as B7/B8, for the same reason: §12 rule 1 says every decision the shell makes belongs in a gate-compiled assembly, and "the UGUI shell" as one host-only phase would have put control-enablement and the speed-button set inside `MonoBehaviour`s the CI gate can never compile. `match-client-core` gains `PlaybackSpeedLadder` and `MatchControlAvailability`/`MatchControlLockReason`. **The finding worth carrying forward is small but of a recurring shape here:** the §5-P0 note that `MaxLiveSpeedMultiplier` must be ≥ 10 was prose with nothing enforcing it, and because `SetSpeedMultiplier` fail-louds rather than clamping, a misconfigured cap would have shipped a 10× button that throws mid-match while 1×/3×/5× worked — a partial failure, which is harder to notice than a total one. Now a load-time cross-catalogue pairing check. **This does not move the PM-2 critical path** (`C1 → C2 → C3 → C4` is untouched); it is Track C work that shortens B9b. **No sim reach at all** — no schema bump, no RNG stream, no draw site, no behaviour change, so no scenario, corpus fit or perf baseline is perturbed. **Gate not runnable** in the landing environment (no .NET SDK; `dot.net`, `builds.dotnet.microsoft.com` and `dotnetcli.azureedge.net` all 403 at the agent proxy), so CI on push is the only compiler — the same caveat the #29/#41 T0/T1 landings carried, and the same resolution. |
| v0.16 | August 5, 2026 | **D2 and D3 both moved to ◑ — #29 Training and #41 Injuries & Medical landed T0 assemblies, together.** #41 was the target (the next spec after #29 in this table's Phase-D order); #29 came with it because #41 §4.1 requires a `TacticalDirector.TrainingSystem` reference for the one type it reads, `InjuryRiskContribution`, and that assembly did not exist — so the choice was a whole prerequisite or a stub, and a stub is the phantom class this project refuses. `src/` goes 31 → 33 and the assembly-less-APPROVED-spec count 22 → 20. **Both assemblies are INERT** — nothing constructs either, so nothing about the season loop changes; T1 (two codecs) and T2 (the #30 tick-order wiring) are the remainder, and D2/D3 are not closed. **The finding is ERR-041-002, and it is ERR-030-012's twin reached independently:** #41 §2.2/§3.1 call `rng.DrawKeyed(...)` on `DeterministicRngService`, an API #16 does not expose — and the one shape that *is* implementable against today's service is cursor-positioned, which #41 KD-1 forbids for the same reason #30 §3.4.1 did. Resolved the same way #30 resolved it: a local keyed SplitMix64 derivation, `DOMAIN_TAG_INJURIES_MEDICAL = 0x2A` allocated at the draw site, `SubsystemOrdinals` 92 deliberately left unallocated. **C5 held for the eighth consecutive landing.** **No gate run** — the landing environment has no .NET SDK and the network policy blocks the installer, so two new assemblies are written and never compiled; that is the exact defect class `tools/dotnet-ci` exists to catch, and the first CI run on push is the gate. |
| v0.15 | August 4, 2026 | **P4a adversarially reviewed a second time — 1 High, 4 Medium fixed; row B8 amended.** The High is the one that touches this table: the camera rig decided where the camera goes but not how much it sees, so **B8 would have had to pick a field of view inside the `MonoBehaviour`** — a framing decision in the one place the gate cannot compile, which is the leak the P4a/P4b split exists to close. `PitchCameraPose` now carries `Position` + `LookAt` + `FieldOfViewDegrees`, so B8 assigns three values and chooses nothing. B8's text also still said **orthographic** camera, describing the design the owner reversed on August 4 — corrected, along with placing markings on the ground plane via `ToWorld`. `match-client-core` 129 → 135; **full dotnet gate PASSED, 0 failures**. The post-fix sweep found one further Medium (`PitchMarkingKind.Rectangle` still documented the corner ordering AR pass 1's H-1 guaranteed), fixed, and a third pass over the whole P4a surface then surfaced **no High and no Medium — the review loop is converged**, two Lows fixed. Full dotnet gate on the converged tree: PASSED, 0 failures (30 suites). See `interactive-unity-client-design.md` v0.15. |
| v0.14 | August 4, 2026 | **Unity client view revised to a tilted, slightly off-centre camera (KD-P4a-2, owner call); row B7 amended.** The flat top-down view P4a landed faked ball height with a sprite lift and a capped size ramp; the product view is now FM-style — from above, tilted back from vertical. Taken before B8 (P4b) deliberately: it changes a P4a contract, so it is cheap now and expensive once the binding is built against the flat model. **It shrinks the remaining work rather than growing it** — height becomes a real world axis, so three `[GT]` dials, two `BallRenderModel` fields and `HeightScale` are deleted outright, along with v0.13's M-5 finding. B8 gains two small jobs: place the camera from `PitchCameraRig.ComputePose` via `transform.LookAt`, and turn a click into a ray for `PitchViewProjection.TryGroundHit` (screen position is no longer affine in pitch position, so the old two-line inverse cannot express it). |
| v0.13 | August 4, 2026 | **P4a adversarially reviewed — 1 High, 5 Medium, 3 Low fixed, pass then clean.** Row B7 amended. The High is the only one that touches this table's concerns, because it is a **P4a → P4b contract change**: `PitchMarkings` builds each end box from its goal line *inwards*, so the away penalty area and away goal area were emitted with descending X while the home pair ascended, and `PitchMarking.Rectangle` promised no ordering. A P4b binding taking `B − A` as an extent would have drawn exactly those two inverted — one end only, in a `MonoBehaviour` the gate can never compile, inside the type whose entire purpose is that the skin decides nothing. `Rectangle` now normalises (`A` = min, `B` = max) and B8 may rely on it. B7's shirt-numbering claim is also corrected: the rule was reimplemented in C#, not moved, and the browser viewer's `computeJersey` was still live; both now share `match-viewer/RosterShirtNumbers`. The other Mediums are internal to `match-client-core` (a missing non-finite gate the sibling `MatchFrameView` path already had, `HasBall` no longer derived from a `[GT]` size, boot-time constant validation replacing a silent repair, and two fabricated rationale figures corrected). **Full dotnet gate: PASSED, 0 failures** (whole tree green; all 30 suites reported, quarantine empty) — `match-client-core` 103 → 112, `match-viewer` 41 → 48, `ui-framework` 50 (unchanged), `match-engine` 368 passed / 8 skipped (unchanged; no `match-engine` source is touched by this pass), every other suite unchanged. No new compiler warnings — the five the tree reports are pre-existing CS0649s in `decision-tree`. |
| v0.12 | August 3, 2026 | **Unity client P4a LANDED (new row B7), and B8–B10 opened for the rest of the client.** The v0.11 rule — keep logic out of `MonoBehaviour`s — is now a phase boundary rather than a discipline: P4 splits into **P4a, every render decision, host-free and gate-tested**, and **P4b, the binding**, so what the cert host is asked to verify is binding rather than behaviour. B7 records the landing (coordinate adapter, IFAB marking catalogue as shapes, roster shirt numbering, per-agent and ball draw states — all in `match-client-core`, all reading the *existing* `[FIXED]` geometry rather than restating it). B8/B9/B10 give P4b, P5 and P6's on-host half rows of their own, since the reversal made them the critical path and the table had none. **The landing's finding is a stale cache the roadmap should note:** `LiveMatchStreamer` cached goalkeeper flags as immutable roster metadata, but a substitution rewrites them — so the browser harness had been drawing the keeper ring on the wrong player since B1. Fixed at the source (the flag is a per-tick `LiveAgentCue` field now), which fixes both surfaces. Dotnet gate: PASSED, 0 failures, all 30 suites reported (`match-client-core` 65 → 103, `match-viewer` 39 → 41, `match-engine` 368 passed / 8 skipped, unchanged). |
| v0.11 | August 3, 2026 | **B6 REVERSED by owner decision — the shipping UI is the full Unity client, not the web-hosted viewer.** §7 gains a supersede note (the July 25 entry preserved verbatim), C2 is amended, and the risk register is re-cut: the "Unity host access never materialises" row is retired (cleared July 19, 2026, `certification-platform.md` v1.4 ✅ PINNED) and replaced by the risk that actually applies now — **the render skin accumulates untested logic because no CI gate can compile a line of it.** **Nothing is discarded:** `src/match-client-unity/` is an asmdef + README, so P4 was never started; `src/match-client-web/` (34 tests) is kept and reclassified from shipping surface to **host-free reference harness**, because it is the only surface that exercises read/playback/intent end to end in CI. **The substrate needs no change at all** — #38's view models and dispatchers, `MatchFrameView`, `FrameInterpolator`, `FollowBallCamera`, `MatchSession` and the head-less P6 locks are all gate-compiled and are exactly what a UGUI skin binds; this is the "renderer is a leaf" property #38 was written for, now used in the direction it was designed for. **The one real cost is coverage**, and the rule that bounds it is recorded in both §7 and C2: **keep logic out of `MonoBehaviour`s** — decisions live in `match-client-core`/`ui-framework` where the gate compiles them, and `match-client-unity` stays a logic-free adapter that assigns transforms and forwards input. Explicitly refused: extending the Unity shim to fake `MonoBehaviour`/`GameObject` to buy coverage — the shim covers value types and statics honestly, and a lifecycle-free stand-in would let a render loop that never runs report green, which is ERR-030-014's failure mode one layer up. Cert-host runs are to be budgeted **per P4/P5 landing**, not once at the end. Doc-only; no `.cs` changed. Also fixes a pre-existing structural defect in this table — the header/delimiter rows were separated by a data row, so it did not render as a table; the duplicated `v0.9` version number (two July 27 landings) is left as found, since historical entries are not rewritten. |
| v0.10 | August 3, 2026 | **PM-1's determinism exit criterion is MET — the head-less half of the Unity client's P6 landed** (`interactive-unity-client-design.md` v0.10). Two closed-loop scenarios on the #19 `ScenarioRunner`, host-free and gate-checked every push: same `MatchSetup` + same tick-stamped log ⇒ digest-identical, and save@N → restore → replay the post-N log == the uninterrupted run. Ordering follows §12's argument — `match-client-unity` is shim-excluded, so P4/P5 are invisible to `tools/dotnet-ci` while this is not; the render skin now arrives against an existing determinism lock rather than ahead of one. **The finding worth carrying:** the phase description assumes three verbs `MatchSession` did not have — it could not be advanced head-lessly, saved, or restored — so P6 was three production additions (`TickOnce`, `CaptureSave` on the `ServiceOnce` seam, `RestoreFrom`) plus `TickStampedCommandReplay`, before any scenario could be written. **And the predicate that actually carries the criterion is the control run:** both scenarios pass on a command channel that does nothing, so a third command-free run must DIVERGE in a bounded window — the ERR-030-014 lesson applied to this layer. **PM-1's other three exit criteria are unchanged and still need UI** (a `MatchSetup` from UI input, live changes applied through the channel *from a screen*, a post-match `MatchAnalyticsResult` render); those are P4/P5 on the pinned host. Track-C inventory gains a row. |
| v0.9 | July 27, 2026 | **The shot-outcome distribution pass landed** (`shot-outcome-distribution-design.md` / `match-engine-design.md` §5.Z.18) — the specific blocker the v0.8 note named on A4a. Shots can miss (a true `tan(err)×distance` error cone + the vertical placement/error half made live), the goal has a crossbar (Law 9/10 airborne adjudication), shots are blocked (the agent-ball deflection is live), the shot pressure query is wired, and the goal-visibility gate can fire. Measured: **goals/match 15.3 → 12.3**, goals/shot 0.24–0.29 → 0.14–0.25, deflections 0 → 560–612/match. **A4a stays gated but the gate has moved:** the remaining goal-rate mass is shot VOLUME (59–70/match, ~2.5× football — DT selection / possession churn), shot SPEED (means 7–10 m/s vs ~25 — #6 `VFloor`/`VCeiling` × #8 `PowerIntent` shaping), and the keeper's catch/parry conversion. Those are the named next levers; each is a `[GT]`/selection balance pass with the measurement instruments now in place. |
| v0.9 | July 27, 2026 | **Phase B is complete and `PM-1` is REACHED.** B3 (#37 T1), B4 (Unity client P3) and B6 (the browser client) landed; the table's B5 row was corrected — #38 T0 had landed on July 25, ahead of B1/B2. **B3's tap is the design point:** it is filled in the Snapshot phase, after `SerializeLedger` and before the bus resets the tick — the only moment the records exist AND are identified with a tick — and it reuses `SerializeLedger`'s own canonical-order walk, so the digest bytes and the observer cannot drift apart. Surfaced **ERR-037-002** (§3.4 states the territorial split as two strict inequalities and then requires it to be total; both fail at exactly `x == L/2`, which a kickoff sits on for many consecutive ticks). **B4 built two of its three items and refused the third:** #37's aggregator already IS the live-stats accumulator, and a second one in `match-client-core` would be the parallel-surface trap. **B6's finding is that the obvious implementation was the wrong one:** extending `LiveMatchServer` would have handed the spectator surface a mutation channel, which is precisely what ERR-038-001 and the interactive-client AR-1 H-2 rejected; the mutating surface is a new assembly above `match-client-core` instead. It also needed a genuinely new seam — #37's every-tick contract cannot ride the pre-tick hook, which is set-once and also fires from `ServiceOnce()` where no tick advances — so `LiveMatchStreamer` gains a read-only post-tick observer that **disarms and latches** on failure rather than killing the sim thread. Governed by the new `browser-match-client-design.md`. Full gate green throughout; match-analytics 24 → 54, match-client-core 22 → 45, new match-client-web 34. **Next: Phase C (#44 discipline, then the season and new-game screens) — the objective, PM-2.** |
| v0.8 | July 27, 2026 | **A5 LANDED — Phase A is complete and `PM-2-sim` is REACHED.** `SeasonLoop.RollToNextSeason()`: the KD-6 restartable boundary transform, pure in the prior `SeasonState`, with the (a') #43 / (b') #40 / (d) #28 insertion points declared and empty. Two careers from one seed now agree on both seasons' tables, and a save taken at the boundary restores to the same continuation. C5 held for the sixth consecutive landing — **ERR-030-015**: §3.5's pseudocode never rebuilt the calendar, so a season rolled from it was permanently unplayable; caught only by an acceptance test that plays a *second* season to completion. Season-save 240 → 263 tests, full gate green (including the adversarial-review pass over the landing: 1H+3M+2L, all fixed). **Next on this track: A4a is still gated — not on compute, but on the engine's goal rate (~4.7× football's), because a corpus fitted now would calibrate the quick-sim to reproduce that.** |
| v0.7 | July 26, 2026 | **A4b LANDED — the match is playable; ERR-030-014 closed.** Five seams, four of them found by running the composed engine one after another (each invisible until the previous fix let play run further): the restart taker award, the loose-ball pickup, the DecisionTree loose-ball collect (ERR-008-014), the PASS/SHOOT completion sweep (ERR-008-015), and the interrupt deferral. Locked by the new `match-engine-play-develops` acceptance scenario, whose every predicate fails on the pre-fix engine. **A4a and PM-1 unblocked**; A4a is now the next item (re-run KD-8 Step 0, ~33 min — it may still refuse, since playing and discriminating by squad strength are different questions). New top balance item: the foul heuristic issues ~7 red cards per 9 minutes. See `match-engine-design.md` §5.Z. |
| v0.6 | July 26, 2026 | **A4 (#30 T2) LANDED** — the `SeasonLoop` composition root, the KD-2 fixed day-advance order (only the world tick live), whole-round resolution routed by a new `RoundResolutionMode` dial, the keyed `RoundResolutionModel` quick-sim, the `DOMAIN_TAG_SEASON_LOOP = 0x22` back-prop at its first draw site, and the `season-multi-fixture` capstone. Season-save 179 → 240 tests (237 passed + 3 env-gated drivers skipped), full gate green. C5's prediction held for the fourth consecutive landing, and this time it produced the most consequential finding on the track: **ERR-030-012** (§4.5's registered cursor stream contradicts §3.4.1's keyed-draw requirement — realized as a keyed derivation; `SubsystemOrdinals.SeasonLoop` deliberately NOT allocated, since an ordinal with no stream is the FR-LW-031 phantom), **ERR-030-013** (§4.6's "records the `MatchResult` in `SeasonState`" is unimplementable — §2.2/Appendix B have no outcome collection), and **ERR-030-014** — found by executing A4a's KD-8 Step 0 pilot: **every engine match finishes 0–0 because a production match never puts the ball in motion at all**. New item **A4b** (kickoff/restart possession grant) now precedes A4a on the critical path; A4a is blocked upstream of itself, with its harness, fitter and re-run recipe committed. |
| v0.5 | July 25, 2026 | **A3 (league bootstrap) LANDED** — `LeagueBootstrap` / `League` / `Club` / `ClubNameCatalogue` / `LeagueBootstrapConstants` in `TacticalDirector.SeasonSave` (+ a `PlayerDatabase` asmdef reference), and an additive supplied-position `RosterGenerator.Generate` overload. Governed by the new `league-bootstrap-design.md` (AR-1 1H+2M+2L → AR-2 1M+1L → AR-3 CONVERGENCE → AR-4 over the code 2M+3L). Season-save 141 → 168 tests, player-database 42 → 46, full gate green. C5's prediction held in a new form: the H finding was found *at design time* rather than after landing — uniform position draws make ~3% of bootstrapped squads unable to field a back four, which `LineupSelector` refuses fail-loud, so a 20-club league would have failed to start *by seed*. §6 item 1 is closed; **A4a's methodology is designed, its ~9 h run is not done.** |
| v0.4 | July 25, 2026 | **A2 (#30 T1) LANDED** — the season save/restore path: `SeasonStateCodec` over the Appendix B layout, the frame gaining a third sub-blob, `SEASON_SAVE_FORMAT_VERSION` 1 → 2, and `Save`/`Load` gaining the season (FR-SN-021). Season-save tests 112 → 135, full gate green. C5's prediction held for the second consecutive landing: implementation surfaced **ERR-030-011** (§3.6's `EncodeSeason` pseudocode omitted `ManagedClubId`, which Appendix B row 3a requires; Appendix B row 11's `f32/u8` job security pinned to the integer per-mille the code carries), filed and patched same commit. A code self-review also closed an encode/decode asymmetry in the T0 `SeasonState` constructor (an empty schedule with an unset calendar was constructible but not decodable). |
| v0.3 | July 25, 2026 | Adversarial-review corrections: engine test count 306 → 321 (both occurrences); C1's per-match / per-season figures relabelled **lower bounds** — they multiply the certified *median* per-tick cost by the tick count, but wall-clock tracks the *mean* and p99 = 2.5669 ms, so the true cost is higher (the infeasibility conclusion only strengthens). |
| v0.2 | July 25, 2026 | **B6 renderer decision taken: option (b)** — extend the existing browser client; Unity P4–P6 follows when host access exists. **A1 (#30 T0) LANDED** — the season value types, fixture scheduler, league table, calendar, board, match-outcome payload, season state and view model, with 77 new tests (season-save 20 → 97) and the full gate green. C5's prediction held on the first landing: implementation surfaced **ERR-030-010** (§3.1's parity venue rule vs the §3.7 / Appendix C worked tables), filed and patched same commit. |
| v0.1 | July 25, 2026 | Initial roadmap: PM-1/PM-2/PM-3 milestone ladder with testable exit criteria; existing-floor inventory; Track S / Track C split; five quantified constraints (C1 season-sim infeasibility at ~16.3 h/season and the ≲10 ms quick-sim budget; C1a the ~9 h calibration corpus; C2 the host block and the browser fallback; C3 `RosterGenerator` deferring #47; C4 save-migration debt; C5 spec-defect latency); Phase A–D work breakdown anchored to each spec's own §7 T-phase plan; the §6 finding that zero new numbered specs are required to reach PM-2; the B6 renderer decision point with a recommendation; dependency graph; risk register. |
| v0.92 | November 6, 2026 | W8 C implementation authored in snapshot v28; link its validation record. Required pinned-host compile/whole MatchEngine EditMode and C closeout remain open. No sequencing or gameplay authority change. |
