# Match Engine — Wiring Backlog

> **Created:** August 4, 2026
> **Status:** AUDIT — a finding list, not a design. No spec is opened here and no `[GT]` is proposed.
> **Owning doc:** `match-engine-design.md` (the composition root this audit measures).
> **Purpose:** Enumerate every subsystem surface that is built, tested, and reachable from the
> match engine's assembly graph but has **no production caller** — the code that exists and never
> runs. Produced because four such surfaces were found by accident while answering questions about
> goalkeeper behaviour, and nobody had ever gone looking.

---

> **UPDATED December 14, 2026 (W13 merge-commit audit against main `d59866c`), v1.58:** Documentation only.
> - **W13 is merged, not branch-local.** `git log origin/main -- src/match-engine/MatchEngineConstants.cs`
>   puts the default flip (`35a8a7f`, OD-2, schema 29 → 30) and the F5–F10 fixes (`70aa11d`) on main through
>   PR #562 (merge `2f513fbc`, November 23, 2026). Follow-ups on main: PR #564 (`2d89e45a`, November 24;
>   W13.2 schemes, §10 protocol, pinned-host receipt), PR #563 (`4e3c9605`, November 24; `ERR-002-001`
>   amendment, a tracking agent leaves DECELERATING at the tracked speed) and PR #566 (`f829720a`,
>   November 24; [120-match re-measurement](evidence/w13-flip-remeasurement-20261124/README.md)). Earlier
>   W13 stages: PR #545 (`c7ec1131`) and PR #547 (`d290d844`, which also carries the W13.0 review fixes `fd73de7`). The W13 heading, its branch-dated
>   subsection markers and sequence row 9 now cite these merges.
> - **Still open for W13** ([open issues](open-issues.md#w13-defender-marking)): the
>   [loose-ball knockdown](open-issues.md#w13-loose-ball-knockdowns) owner decision; the general
>   [launch and walking acceleration](open-issues.md#agent-launch-walk-acceleration) entry; stand-off
>   calibration under KD-W1; completion of the current-schema §10 capture; and the #434 player-control
>   blocker, which the flip did not discharge.
> - **W3 / row 7** now point at the latest #441 record, [§6.12](header-reachability-441-counters.md#612-contact-regression-and-live-play-measurement--december-8-2026) (December 8; PR #577,
>   merge `78445940`), instead of the §6.7 November 20 rerun.
> - **#434 part (i):** the "Draft PR #543 awaits" sentence in W3's #434 scope paragraph is annotated:
>   PR #543 merged as `75485fc` (November 16, 2026).
> - No wiring, spec, `[GT]`, schema or RNG change.

> **UPDATED (prior) December 12, 2026 (status sync to main `7463566`), v1.57:** Documentation only.
> - **W13:** the default-on switch merged to main in PR #562 (`2f513fb`, November 23, 2026). The v1.56
>   note below called the branch unmerged; that is superseded. The pinned-host check closed with PR #564's
>   receipt at `e6fe2224` ([receipt](evidence/host-w13fu-e6fe2224-20261124/README.md)). Still open: the
>   §10 capture, stand-off calibration under KD-W1, the loose-ball knockdown finding and the #434
>   player-control blocker ([open issue](open-issues.md#w13-defender-marking)). The W13 sequence row
>   and §2 "Still open" list are updated to match.
> - **Sequencing (§5):** calibration is off the PM-2 path. PM-2 keeps the current quick-sim constants
>   and discloses the D-17 scale and D-09 shape limitations; the governed refit is a depth-phase item.
> - **#441 (W3's Head side):** two contact-reachability repairs merged. PR #574 (December 4,
>   `ERR-010-006`) keeps Heading attempts live through the contact window. PR #577 (December 8,
>   `ERR-010-007`) forecasts header arrivals and schedules takeoff. #577's pinned Unity rerun at `657de028`
>   passed, and its opt-in census found 2 executed outside-range headers in 6 matches
>   ([receipt](evidence/host-err010007-35f4cc93-20261207/README.md)). **#441 stays open** on aerial
>   positioning and contest frequency
>   ([measurement record](header-reachability-441-counters.md#612-contact-regression-and-live-play-measurement--december-8-2026)).
>   W3 stays WIRED BUT DORMANT until that evidence exists.
> - **W9** keeps all three gates: #441 resolved, D-06 (the `ActionType` encoding decision), and the
>   composure-noise rebaseline that ordinal 8 forces.
> - **E5 (FR-PO-052):** the post-J-05 re-baseline ran December 4–5, 2026 on the pinned host (PR #576,
>   merged December 7; [receipts](evidence/host-e5-1ba25e03-20261204/README.md)). Future re-baselines stay
>   scheduled as per-tick cost moves. PR #580's perception cache merged after this baseline.
> - KD-W1 is unchanged.

> **UPDATED (prior) November 21, 2026 (W13 blockers fixed; default flipped ON), v1.56:** W13-F5..F10 fixed on branch
> `claude/laughing-knuth-rj7vec` (unmerged): Agent Movement #2 §3.5.3.1 tracking command (`ERR-002-001`),
> #8 §3.5.6 tracking MOVE (`ERR-008-029`), #14 Step 8a tackle reconciliation (`ERR-014-010` amendment 2) and
> §3.13.1 contact floor (`ERR-014-012`); snapshot schema 29 → 30. `MarkMovementEnabled` now defaults to `true`
> (OD-2). The 120-match off/on measurement is retained ([evidence](evidence/w13-flip-measurement-20261121/README.md)).
> Results, per match, off → on:
> - goals −16 to −17%;
> - tackle attempts ×2.3;
> - collision knockdowns +49% (new issue);
> - #434 formation / Duty sensitivity reduced for F433 but not for F4231 or Duty.
>
> Pinned Unity, frozen lane and calibration are still open.

> **UPDATED (prior) November 20, 2026 (ERR-010-005 review: KD-7 latch), v1.55:** The trigger's episode latch now
> clears only when the ball is possessed, lands or leaves that agent's range, so a ball turning back
> cannot re-commit the same agent (PR #559 review P2). Census and trajectories unchanged; the v1.54
> physical-identity wording below is narrowed to position, velocity and score.

> **UPDATED (prior) November 20, 2026 (#441 trigger selection fix, ERR-010-005), v1.54:** The Stage-0 header
> trigger no longer commits a player the ball is moving away from. On the six frozen seeds, commits
> fall 1,765 → 142 and passer self-commits 1,600 → 3; prepared and executed Head contacts stay at 0, so
> W3 remains wired but dormant. Ball and agent position and velocity after every tick, and the scores (2–3, 1–4, 8–1, 3–5, 4–8, 4–5), are bit-identical pre/post on all six seeds; the snapshot digests differ, and the probe does not establish which serialized fields (Heading attempt state, the KD-7 latch) account for that. No new constant, so KD-W1 is not engaged.
> [#441 counters §6.8](header-reachability-441-counters.md#68-post-fix-rerun--err-010-005-approach-condition-november-20-2026).

> **UPDATED (prior) November 20, 2026 (W8 C sequence status), v1.53:** Sequence row 8 now records
> W8 C and its paired measurement as complete. The October #441 note is a single quote.

> **UPDATED (prior) November 20, 2026 (#441 current-main diagnosis), v1.52:** The [post-C rerun](header-reachability-441-counters.md#67-current-main-rerun--november-20-2026)
> found one missed arrival, a stride-aligned early failure and a composed experimental off-stride
> header. #441 remains open and gates W9.

> **UPDATED (prior) November 19, 2026 (status sync: #434, #440 and W13 merged), v1.51:** PR #543 (#434 kickoff formation/Duty) merged November 16 (`75485fca`). PR #547 (W13.1 and W13.1c; mark movement switched OFF by default) merged November 16 (`d290d844`). PR #544 (#440 Stage A) and PR #549 (A′, `ERR-014-011`) merged November 19 UTC (`ea631129`, `a78a9a7a`). Documentation only: no engine, spec, `[GT]`, schema or RNG change. Still open: the W13 default flip (OD-2; W13-F5, F6, F7 and F9 block it), W13's §10 measurement and W13-F10; #434's player-control blocker, whose diagnosis has no recorded result; #440's B′ decisions D2, D4 and D6.

> **UPDATED (prior) November 18, 2026 (#440 A′ characterized and Unity-validated), v1.50:** Six-seed before/after characterization (D1, descriptive, `docs/tracking/evidence/ball-loose-a-prime-char-20261118/`): same-frame carrier regain 24/24 before (`7ccc847f`) → 0/29 after (`e3029d1a`); every knocked ball moving at frame end (median 1.90 m/s). First-regain bins after: f+1..3 7, f+4..12 9, f+13..24 2, f+25..60 1, no regain in the window 10, censored 0; cumulative f+24 18/29. The fence mostly defers the carrier's regain rather than turning the ball over (tackler acquisitions 9 → 3); reported, not gated. Pinned-host Unity 6000.4.9f1 at `e3029d1a` (`docs/tracking/evidence/host-a-prime-e3029d1a-20261118/`): compile 0 `error CS`; MatchEngine 1,075 passed / 0 failed / 17 skipped / 1 inconclusive (the standing tackle-share case), DefensiveAI 153 / 0 / 28; all 14 `MatchEngineBallLooseReleaseTests` and 19 `TackleOutcomeResolverTests` pass. W2 stays wired and active.

> **UPDATED (prior) November 18, 2026 (#440 A′ implemented, `ERR-014-011`), v1.49:** A′ (#440, owner decision D1) is implemented on branch `claude/440-a-prime`, `ERR-014-011` filed and resolved in the same commit. A `BALL_LOOSE` tackle used to leave the ball at rest at the carrier's feet, and he re-took it in the same frame (37 of 37 Stage A episodes). #14 §3.6.5.8 now knocks the ball with `0.6·max(c, 2.0 m/s)·n + 0.5·v_c` (n tackler→carrier, c closing speed; three un-calibrated `[GT]` plus a 0.01 m `[FIXED]` facing fallback) and fences the carrier out of first touch, loose pickup and keeper hand contact for that frame. The fence is a frame-local mask cleared at Input, every restart and Events entry; never serialized; no schema, RNG, draw-site or draw-order change. W2 stays wired and active; the change is behavioural by design. The D1 six-seed characterization and pinned-host Unity run are still to do.

> **UPDATED (prior) November 18, 2026 (#440 owner decision D1; PR #544 merges main `4cdb4823`), v1.48:** Owner decision D1 (November 18, 2026) cuts #440 to A′: a geometry-derived BallLoose knock plus the one-frame carrier fence, accepted by correctness tests only. The Stage B 48-run experiment, its 25% caps and the fixed 2.5 m/s knock are withdrawn; Stage A's observer and evidence are the before-baseline. See [design v1.6](w-440-ball-loose-design.md#owner-decision-d1--november-18-2026). The branch-local #440 v1.41–v1.44 entries below are kept as history.

> **UPDATED (prior) November 16, 2026 (W13 merges main `3871c9ac`), v1.47:** W13's branch-local v1.41–v1.46 entries and main's #434 v1.41–v1.46 entries are both kept below, newest first. #434 (PR #543) is now on main beneath W13; W13.1 still ships switched OFF, and the W13 section's open items (F5–F10, §10 measurement, OD-2) are unchanged.

> **UPDATED (prior) November 13, 2026 (W13 landing checks), v1.46:** W13.0 D1/D2 are recorded as merged to main (PR #545, `c7ec1131`). On `6491de79` (W13 merged with main `39de4662`): six-seed full-match switch-off digests equal main on every tick, armed control differs ([six-seed full-match switch-off comparison](evidence/w13-switch-off-neutrality-20261113/README.md), non-certifying .NET 8.0.425); pinned Unity compile and MatchEngine / DefensiveAI / DecisionTree EditMode 0 failures ([pinned-host receipt](evidence/host-w13-6491de79-20261113/README.md)). Frozen-lane identity and §10 remain open; the default stays off.

> **UPDATED (prior) November 12, 2026 (movement feedback review), v1.45:** Promote the already-recorded stale tackle limitation to W13-F9 and a dedicated open issue, with the actual-tick reproduction attached to ERR-014-010. Add W13-F10 for unresolved mirror asymmetry, blocking tight-floor calibration; qualify F5 speed caps, F6 gameplay impact and deterministic rerun independence. No production fix, new parameter, schema or approval change.

> **UPDATED (prior) November 12, 2026 (W13.1c final pass), v1.44:** **Corrected-rig re-measurement of the W13.1c mark pace tier; NO production behaviour change, no new constant.** The marking rig left each teleported man's cached `Speed` / movement state stale (the scripted man ran his own AI inside every physics step), so the v1.43 numbers and the home / away asymmetry are superseded: peak marker-to-man gap home / away 2.6 m/s 2.73 / 2.78 m, 3.5 m/s 2.73 / 2.78 m, 5.0 m/s 3.09 / 3.13 m — an **uncorrected, phase-dependent lag**, plan target 3.0 m not met at 5.0 m/s (regression coverage only). Follow-ups **W13-F5** (goalward runner: still GROUNDED 19 / 40 strides, not only a rig artefact), **W13-F6** (gate flapping + OscillationGuard locks at any jog-band speed), **W13-F7** (stationary-man orbit) and **W13-F8** (1.0 m `TightMarking` stand-off at body contact) each **block the default flip (OD-2)**; the candidate real fix (Agent Movement #2 arrival braking / target-speed command, or a gate position term) is an owner decision. The `RotateVelocityToward` assert was a rig artefact (whole suite strict, none emitted). Probe digests unchanged. See W13 below.

> **UPDATED (prior) November 12, 2026, v1.43:** **W13.1c review (High): the "mark pace tier" resolution did not hold in the jog band and is amended (`ERR-008-028`).** The always-on speed tier made a marker overshoot and orbit a 2.6–3.5 m/s man (peaks 8–10 m); the tier now applies only while the marker is slower than his man, which removes the overshoot but leaves a stable lag (peak 1.36–4.39 m; the plan's 3.0 m is not met for home runs). A man running at his goal-side marker collides with him and leaves the marker GROUNDED (rig, descriptive, `[Explicit]`): **open, follow-up W13-F5, blocks the default flip (OD-2).** Probe digests unchanged. See W13 below.

> **UPDATED (prior) November 12, 2026, v1.42:** **W13.1 (mark movement, switched OFF by default) and W13.1c (mark pace tier) are landed on branch `claude/great-sagan-rpcmhp`, **unmerged** (W13.1 commits `7bee32d`, `3e42e76`, `af1aa4d`; review fixes `c57c035`, `68ceb7e` — pushed; W13.1c `1be7609` and this close-out are local, not pushed).** `ERR-014-010` (+ review amendment), `ERR-008-027`, `ERR-021-010`, `ERR-008-028`; `ERR-008-026` is an intentionally-unused tombstone. Validation is the non-certifying Linux gate only; frozen-lane identity and §10, Unity compile and stand-off calibration are pending; the default flip (OD-2) is a separate owner decision. Plan: [w-defender-marking-wiring-plan.md](w-defender-marking-wiring-plan.md).

> **UPDATED (prior) November 10, 2026, v1.46:** #543 review follow-up adds [per-team scoring](evidence/formation-duty-20261109/README.md#characterization), allocation coverage and a [named player-control blocker](open-issues.md#formation-duty-player-control-blocker). Diagnosis is explicitly HOLD for Opus's single design; no new trace analysis or game code. Owner will run final-head Unity validation. Player-facing controls remain blocked until marking movement is fixed and validated; current preset/API reachability is acknowledged.

> **UPDATED (prior) November 10, 2026, v1.45:** #434 kickoff formation/Duty is implemented in [draft PR #543](https://github.com/antonzymin-eng/Soccer-Manager-Pro/pull/543), with [90-match characterization and exact six-seed C0 identity](evidence/formation-duty-20261109/README.md). Full local gate passes; material non-default scoring changes are descriptive and require owner review. The pinned Unity host remains pending, so this is not a landed/certified item. #440 is separate; no Stage B fix is authorized.

> **UPDATED (prior) November 10, 2026, v1.41:** **W13 opened — Defensive AI #14's mark assignment moves no defender (cross-references C10).** W13.0 (two live #14 defects, `ERR-014-008` / `ERR-014-009`) is **landed on branch `claude/great-sagan-rpcmhp`, **unmerged** (commits `b91a8ce` D1, `5d99fa0` D2, `fd73de7` review fixes; the branch has been pushed; it is not merged)**; W13.1 (the wiring, switched off by default) is **not started**. Validation is the non-certifying Linux gate only; frozen-lane characterization, digest adoption and pinned-Unity validation are pending. Plan: [w-defender-marking-wiring-plan.md](w-defender-marking-wiring-plan.md).

> **UPDATED (prior) November 10, 2026, v1.44 (branch-local #440 accepted protocol revisions):** [Design v1.5](w-440-ball-loose-design.md) records the owner reply accepting G2 through f+60, f+24 descriptive, twelve fixed seeds / 48 runs, the retained 30 pooled complete-window floor and a 50% per-team review warning. It fixes the expanded seed list before results and retains mandatory review after any pass. Pooled 25% caps, C mechanism/policy/new parameter and source/run freeze remain pending; no Stage B code/capture. Stage A definitions/results and governing Unity target 210ede77 are unchanged.

> **UPDATED (prior) November 10, 2026, v1.43 (branch-local #440 protocol review):** [Design v1.4](w-440-ball-loose-design.md) proposes pooled-only 25% gates and f+1..f+24 carrier-return window, with geometric caveats and descriptive time-to-regain distribution through f+60. Team/seed and f+1..f+3 reports are descriptive; no team quota. Proposed 30 pooled coverage floor can end inconclusive. No gameplay/capture or approval; C/D and state audit remain as before. Exact-source CI 210ede77 is green; Unity remains pending.

> **UPDATED (prior) November 10, 2026, v1.42 (branch-local #440 design follow-up):** [Design v1.3](w-440-ball-loose-design.md) proposes option C as a measured experiment, not a shipping decision: 25% / 25% ceilings, f+1..f+3, fixed denominators/censor/coverage rules and stop/report/no tuning. Static audit requires an identically zero frame-local fence at save/off-tick boundaries or serialization/schema bump. D is fallback only. No new game code/capture; owner approval remains required before Stage B.

> **UPDATED (prior) November 10, 2026, v1.41 (branch-local #440 Stage A):** [Draft PR #544](https://github.com/antonzymin-eng/Soccer-Manager-Pro/pull/544) measures main, independently of unmerged #434. [Census](evidence/ball-loose-stage-a-20261110/README.md): 37/37 tackle-frame carrier regains, all passive pickup; enabled/disabled and independent-main streams match exactly. Full local gate passes. #440 stays open: fix, proposed parameter and scoped no-regain policy require the owner decision in [design v1.2](w-440-ball-loose-design.md). No gameplay/spec/GT/schema change; pinned Unity remains pending.

> **UPDATED (prior) November 9, 2026, v1.43:** The documentation-only [#434 preflight
> v1.2](w-434-formation-duty-preflight.md) corrects a false claim: formation translation is
> new consumer-side work, not an existing method. Its C0–C9 plan isolates Duty by side,
> includes both teams on F4231, conditions base-reference reuse on source/probe evidence,
> and separates hard correctness stops from football metrics with no established numeric
> acceptance bands. P1–P4, the budget and slot-table acknowledgment remain pending.

> **UPDATED (prior) November 9, 2026, v1.42:** The documentation-only [#434 preflight
> v1.1](w-434-formation-duty-preflight.md) includes all eight production formation reads,
> full F442-to-F433/F4231 slot mappings and a proposed non-default six-seed characterization
> matrix. It compares split-row and contiguous count-prefixed v29 encodings, conditionally
> preferring the latter with an explicit append-only-procedure exception. P1–P4 and acceptance
> of the disclosed mapping tradeoff remain owner decisions; no gameplay or #440 change.

> **UPDATED (prior) November 9, 2026, v1.41:** The owner approved narrowing #434 part (i) to
> kickoff-only formation plus live Duty routing; in-match formation switching is a separate
> follow-up. The documentation-only [#434 preflight](w-434-formation-duty-preflight.md)
> records the production-read inventory and proposes the kickoff boundary, mid-match request
> policy, v29 encoding and default-tactics comparison. Those implementation decisions remain
> pending. No gameplay, schema, RNG, tuning or #440 change is made by this preflight.

> **UPDATED (prior) October 20, 2026 (local #441 candidate), v1.40:** The corrected six-seed
> arrival census records one geometric passage among 36,961,525 overlapping hypothetical
> starts. Neither witness start is selectable under the existing 10 Hz/first-eligible-start
> contract on the observed trajectories. A one- or two-physics-frame delayed take-off remains
> a possible #10 timing-contract change, without composed contact proof. The initial local
> zero remains withdrawn. The [post-C rerun](header-reachability-441-counters.md#67-current-main-rerun--november-20-2026) supersedes this pre-C
> status for current sequencing. October definitions, limits and preserved
> evidence: [#441 counters §6.4–§6.5](header-reachability-441-counters.md#64-run-3--october-20-2026-corrected-local-arrival-census)
> and [evidence package](evidence/header441-reachability-20261020/README.md).

> **UPDATED October 18, 2026 (UTC), v1.38:** W8 B and the owner-approved own-release law/avoidance landed in PR #511 (`c0ffd0d2`); final-head CI `a43bbc1c` and governing Unity `e58577de` met. C remains separate. Post-law B digests are adopted; exact physical-touch/team keeper-release follow-up is a required B→C measurement, not a closed balance question.

> **UPDATED October 15, 2026 (v1.37):** W8 B is implemented and measured on the local branch: 348 voluntary CONTACTs, no inherited drops or new DT races; same-keeper hand interruption 24 → 155 stays separate. The claim-observation correction is tested without changing its predicate. Fresh full CI and final-head Unity validation remain pending; [results](w8-b-implementation-results.md).

> **UPDATED (prior) October 11, 2026 (v1.36):** First #441 result (measurement lane run `38104571610` at PR #497 head
> `0eb36aa8`, replica check 0). Over the six seeds there were 1,861 commits, 0 executed and 1,841 `PositionedPoorly`.
> A trajectory-height head finds 0 timing-valid contacts, so Heading #10's static-height search is not the cause.
> The commit trigger is: 96% of commits fire on a low ball rising past the agent (95% below 1.0 m), and the jump
> starts the same frame. In 1,816 of 1,841 the forecast closest pass is before the contact window (on the take-off
> frame in 1,721). Over the observed jump the ball never comes within 1 m horizontally in 1,528, and at its closest
> horizontal approach it is above the head band in 1,740. These are closest-pass measures, not apex positions.
> Not measured: missed genuine aerial arrivals and launch origin.
> #441 stays open and still precedes W9; KD-W1 holds. Record: `header-reachability-441-counters.md` v0.4 (since advanced to v0.27) §6.
>
> **UPDATED (prior) October 10, 2026 (v1.35):** #441 counters landed, observation only: an internal, null-by-default
> `HeadingMechanics` observer and the env-gated `header-reachability` measurement-lane instrument, with a
> per-frame snapshot-digest identity gate. They split `PositionedPoorly` into aerial-check vs no-contact-frame,
> test the shipped static-head prediction against trajectory-head counterfactuals, and record miss geometry and
> arrival timing (`header-reachability-441-counters.md`). **No result yet**; #441 stays open and still precedes W9.
> No gameplay, `[GT]`, schema or RNG change.
>
> **UPDATED (prior) October 10, 2026 (v1.34):** Owner decisions D-03/D-04/D-05 are taken, so the pre-B
> freeze (roadmap step 6) has no pending decision. D-03: a `Recovering` keeper stays unable to claim,
> rush or dive (#11 §3.1.1 note). D-04: the W2 tackle-foul cooldown bypass is retained. D-05: #440 and
> a re-authored, split #434 are included and land after B→C (see the W3 section). None of these
> changes engine behavior before B.
>
> **UPDATED (prior) October 9, 2026 (v1.33):** Current landing order and pending owner decisions are in
> `path-to-playable-roadmap.md` §5.1. W2 is active and W3 is wired but Head reachability remains
> owned by #441. W8 B's approved contract and merged #466 substrate exist; the substrate Unity
> compile condition is met, while live B wiring/feedback/telemetry/identity obligations remain.
> Substitutions precede pre-B only if the frozen-driver census shows relevant requests; schema
> versions are allocated in landing order. #7/#8/#11 reaction corrections gate W10, not B;
> #3's AgentPosition documentation correction has no blocking consumer. Career/client development
> continues in parallel, with Unity-affecting landings sharing one host. The selected PM-2 anchor
> needs its own current quick-sim capture/fit and explicit shape disposition. No gameplay,
> calibration or normative-spec amendment is authorized by this scheduling update.
>
> **UPDATED September 25, 2026 (v1.32):** W8 investigation is decision-gated at `docs/tracking/w8-goalkeeper-distribution-decision.md`: current IFAB Law 12 (2026/27) is eight seconds + opponent corner kick; the pre-2025/26 six-second law awarded an opponent indirect free kick, while the repo's forced ROLL is a separate project policy; #21 policy input is incomplete; #11/DT producer ownership hits the ordinal-8 boundary; the hand-only law clock conflicts with the broader engine stall guard; FR-GK-043/F-05 have live implementation gaps; #11 §3.8.3–§3.8.4 names a phantom Pass Mechanics contract (`PassIntent` / `ConsumePassIntent` / `DeliveryKind`); and the current #11 distribution path emits an event without a real Pass Mechanics executor. No W8 gameplay code or `[GT]` change is authorized until the four owner decisions and preregistration land.
>
> **UPDATED (prior) September 25, 2026 (v1.31):** PR #439 post-delete evidence reconciliation records the successful exact-head atomic deletion of all 16 `evidence/pr439-*` refs, the maintained 15-row cited-run ledger, and final green post-merge `main` CI run `36080899633`. Deleted branch names remain provenance backed by `docs/tracking/evidence/pr439-ref-archive/`; W3 remains **wired but dormant**, with #441 and #440 unchanged. No gameplay, spec, schema, RNG or `[GT]` change.
>
> **UPDATED (prior) September 23, 2026 (v1.30):** PR #447 completes the W3/#439 durable evidence archive: exact pre/final six-seed W3 tables, **39** exact branch-history blob snapshots covering all **16/16** live `evidence/pr439-*` refs, **26** cited workflow-run heads, ref/disposition ledgers, and a dedicated archive/live verifier plus workflow. The verifier requires the live remote ref set/heads and every introduced non-deletion branch-history blob state to match the committed archive. All 16 refs are classified `deletable` but remain `delete_now=false`; PR #447 performs and authorizes no deletion. W3 remains **wired but dormant**; #441 and #440 are unchanged.
>
> **UPDATED (prior) September 23, 2026 (v1.29):** PR #447 begins durable W3 evidence archival. `docs/tracking/evidence/pr439-w3/` now preserves the six-seed structural pre-W3 comparator and final landing rerun plus exact run/artifact/production provenance and attribution limits; `docs/tracking/evidence/pr439-ref-archive/` records all 16 live `evidence/pr439-*` heads with an observation time. Phase 1 does **not** authorize deletion: branch-exclusive history, cited-run heads, explicit dispositions and a live-ref completeness verifier remain required. W3 remains **wired but dormant**; #441 and #440 are unchanged.
>
> **UPDATED (prior) September 23, 2026 (v1.28):** W3 lands via PR #439 as **wired but dormant**. The #442/#443 six-seed W2 test contract reached `main` as merge `6876c5c1…` and was merged into #439 without rebasing (merge `9668643c…`, via merge-only PR #444); every cited W3 evidence SHA remains in branch history. PR #439's review-closure commits `16233d1`/`bab4cd4` add `ERR-010-004` (Heading #10 contact buffer default/floor raised from 16 to `MAX_AGENTS` so W3's 22-agent same-frame fan-out fits; overflow still fails closed) and `ERR-011-014` (possession acquisition and restart awards hard-cancel live `ClaimIntent` state immediately). Frozen six-match corpus rerun `35925236129` on production head `bab4cd41…` (identical instrument and seeds) reproduces run `35814050060` at `f40f0853…` exactly — all 264 per-seed and aggregate counters, so the W3 figures below stand for the landing head. The six-seed tackle corpus reproduces the pinned #439 evidence arm exactly: `Won=3 Loose=12 Foul=2 Missed=73 dispossessions=3`. The W3 row status and classification below are otherwise unchanged; #441 still owns Head reachability and #440 remains deferred.
>
> **UPDATED (prior) September 23, 2026 (v1.27):** Owner classification for PR #439 is **W3: wired but dormant**. Production `AGENT_BALL` fan-out and the keeper Hand path are live; the frozen six-match run `35814050060` at production SHA `f40f0853909cc2a42190023fea1da72d25409b12` recorded 215,083 fan-out events, 1,297 claim-eligibility episodes, 1,164 registered participants / 1,164 Hand-contact resolutions and 753 successful keeper claims, but **zero contested Hand-vs-Head arbitrations**. Issue #441 owns the remaining Head-reachability boundary: its frozen localization run `35887487201` recorded 1,811 committed HeaderIntents → 1,811 jump starts → 18 intents ever assigned a predicted contact frame → **0 prepared Head contacts / 0 executed headers**. This leaves W3's contest plumbing wired and test-proven while production Head participation is dormant upstream in Heading #10; #441 remains open to distinguish opportunity/geometry from prediction-to-contact realization. No gameplay `[GT]` change is implied.
>
> **UPDATED (prior) September 22, 2026 (v1.25):** The frozen #435 post-W2 source-complete characterization is now result-bearing and durably recorded at `docs/tracking/evidence/foul-card-six-seed/`. Run `35765635130` / job `106874328764` measured exact landed `main` SHA `c56e5e1adff4e240b54c9abbb5ebea9c0290f65e`: **8.33 fouls / 0.83 cautions / 0.167 total dismissals per 90**, split **42 collision + 8 tackle** across six matches, with **42 priced-candidate identity checks / 0 mismatches**. The two tackle-during-cooldown counters were both zero, but eight tackle fouls provide insufficient exposure to disposition the known bypass; the owner decision remains open. This is baseline characterization only: #435 §5's envelope is not applied as a certification result here, no `[GT]` moves, and KD-W1 still blocks the final fit while W3, W8, W9 and W10 remain Class-A work. Continue the authoritative wiring order and rerun the same frozen corpus after every #435 §8 invalidator.
>
> **UPDATED (prior) September 21, 2026 (v1.24):** Post-PR #433 sequencing advances into the foul/card calibration phase by **freezing the measurement contract first** at `docs/tracking/foul-card-w3-w9-preregistration.md`. No result-bearing calibration run has been observed and no gameplay `[GT]` moved. The preregistration makes the post-W2 diagnostic source-complete (collision/referee vs already-adjudicated W2 tackle fouls), freezes six full-match seeds, and requires the same foul/card census across W3/W9 plus their shared `AGENT_BALL` contact-feed effects. KD-W1 remains unchanged: W3, W8, W9 and W10 are still unwired, so current-head measurement may characterize the stream but the final constant fit waits for the complete engine; after a listed invalidation trigger the rule is **remeasure, do not widen**.

## 0. Why this document exists, and the rule it establishes

Seven consecutive `§5.Z` match-realism passes fitted `[GT]` constants against the composed engine.
Every one of those fits was made against a machine with dormant subsystems in it. That is not
merely a calibration inefficiency — it is a **diagnostic** hazard:

> The measured shot conversion is ~18% against football's ~11%. That reads as "the shot model is
> too generous." At least part of it is "no keeper has ever narrowed an angle, and no defender has
> ever made a tackle." A realism pass aimed at the shot model would have chased the wrong lever and
> left behind a `[GT]` that later has to be un-tuned.

**KD-W1 — the `[GT]` freeze.** Do not land a `[GT]` change governing a subsystem that is not fully
wired. Defect fixes, instruments, and measurement are unaffected and should continue freely;
constants wait for the calibration pass that follows this backlog.

**KD-W2 — scope.** This audit covers the match engine and the assemblies it composes only. The 22
approved specs with no `src/` assembly are a different problem, tracked in
`path-to-playable-roadmap.md`, and are explicitly out of scope here.

---

## 1. Method

Three passes, each of which found things the others missed:

1. **Comment sweep** — grep for self-declared deferrals (`intentionally not called`, `zero
   production call sites`, `Stage 1 deliverable`, `not plumbed`). High precision, low recall: it
   only finds gaps someone knew about and wrote down.
2. **Call-graph sweep** — for every `public` method on every type in the 18 assemblies the engine
   references, count production (non-test) callers across the whole tree. Zero callers ⇒ candidate.
   This is the pass that found the tackle gap, which no comment records.
3. **Manual triage** — every candidate read in source to separate a genuine dormant capability from
   an internal helper, a redundant setter, or a test seam.

Scripts: `scratchpad/audit*.py` (not committed — the finding list below is the deliverable).

### 1.1 What this method CANNOT see

The sweep detects **method-level** dormancy: nothing calls X. It is blind to the more common and
more expensive failure — **gate-level** dormancy, where the call site exists and executes but its
condition is almost never true. Those surfaces look perfectly wired to a call-graph scan.

At least one is already known and measured (§3 below, C1: #12 commits `InPoss` on **9.5%** of
final-third samples, so every phase-gated mechanism in #13/#14/#15 is starved). That was found by
runtime instrumentation during §5.Z.24, not by any static analysis, and there is no reason to
believe it is the only one.

**Therefore this backlog is a floor, not a ceiling.** A second detection pass — an env-gated
instrument counting how often each phase gate and trigger condition actually fires over a match —
should run before the calibration pass, and belongs on this board as item **W12**.

---

## 2. Class A — dormant capability (no production caller)

Ordered by measured or expected impact on match realism. "Evidence" cites the declaration site; in
every case the whole-tree production caller count is zero.

### W1 — The goalkeeper never comes off his line — ✅ **WIRED August 4, 2026**
**Evidence (as filed):** `goalkeeper-mechanics/GoalkeeperMechanics.cs:281` `CommitRushIntent`.
The engine called `CommitSaveIntent` and only `CommitSaveIntent`.

**Landed:** `MatchEngine.TryCommitRushIntents` (fired from `DriveGkHeadingTactical`, *before* the
tactical tick — the rush is a 10 Hz state-machine input, unlike the 60 Hz-consumed header) over a
new pure `GkHeadingIntentSource.RushArmed`. **The keeper comes out to reduce the shooting angle**,
and the predicate is built from that sentence: the only thing that keeps him home is a team-mate
already **goal-side** of the ball inside the shot corridor — a defender merely *chasing* the carrier
narrows nothing and does not stop him — while **how far** he comes out is #11 §3.7.0's
attribute-driven `ComputeRushCommitDistanceM` (`OneVsOne` / `Composure` / fatigue), not an engine
range. For a loose ball the locked target is an **intercept race solve**, not the ball's current
position, because KD-15 locks the target at commit. Skipped whenever `SaveArmed` holds for the same
keeper: a ball driving at the goal is a save, not a rush, and without that exclusion a shot would
send the keeper charging out while the ERR-011-007 lead gate still held the dive. Deliberately
**not** a Decision Tree action — `ActionType.SAVE = 7` is the last ordinal that fits the 3-bit
composure-noise field, so an eighth would force the same digest rebaseline that defers W9. **No new
engine state** (#11's own serialized `_rushIntentActive` is the latch, read through new `GetState` /
`HasActiveRushIntent` accessors), so no schema bump.

**What it surfaced: two spec defects.** **`ERR-011-010`** — §3.7 delegated the rush DECISION to
Decision Tree #8, which has no goalkeeper model and structurally cannot acquire one, so the condition
belonged to nobody and the method sat uncalled for ten weeks; and because the "when" was delegated,
the spec never said what a keeper is *deciding* either — **the first cut of this trigger guessed
wrong**, using a last-man test that keeps the keeper home in exactly the situation he exists for.
New §3.7.0 takes the decision back and states the model. **`ERR-011-009`** — a rush that REACHED its
target had no exit. Both fixed spec-and-code in the same commit; see §3 of the owner doc.

**Measurement NOT run.** No .NET SDK in the authoring environment (the agent proxy denies the
installer), so neither the gate nor the new `GkRushDiagnosticTests` instrument executed. Owner doc
`docs/tracking/gk-rush-trigger-design.md` §6 carries the command and the honest status.

**Owner doc:** `docs/tracking/gk-rush-trigger-design.md`.

Everything downstream of the trigger is built and works: `GoalkeeperRushDispatch.UpdateRushFrame`
genuinely advances the keeper toward a locked target and writes the position back to the movement
array; the `Rushing → OneOnOne → Smothered` transitions exist with abort reasons, a 1v1 trigger
radius, a smother radius, and telemetry. The `RushIntent` is even serialized into the snapshot.
Only the trigger condition is missing.

**Consequence (as filed):** every one-on-one in the game was a stationary keeper on his line waiting
to dive. This was the single most likely contributor to the conversion gap, and the cheapest to
close. Whether closing it moved the conversion gap is **unmeasured** — see above.

### W2 — No player had ever made a tackle — **ACTIVE IN PRODUCTION September 16, 2026; P-W6-1 STALL BLOCKER CLEARED**
**Evidence:** three independent dormant links in one chain — **four**, on re-verification.
- `defensive-ai/DefensiveAITick.cs:358` — `GetTackleIntentRequests` is populated every tick and read
  by nobody. The class doc says so outright: *"all output surfaces are populated at Stage 0 but
  integration with the match orchestrator and Decision Tree #8 occurs at Stage 1 (KD-16)."*
- `match-engine/MatchEngine.cs:7248` and `:7321` — **both** collision-query adapters hardcode
  `public bool GetAndClearTackleFlag(int agentId) => false;`. **(The `:6721` / `:6789` cited in v1.0
  were already stale when written and are now GK snapshot deserialization.)** The two adapters are the
  PASS and the SHOT adapter, so `shot-mechanics/ShotExecutor.cs:414`'s interrupt is equally dead — this
  entry named only the pass side.
- Consequently `pass-mechanics/PassExecutor.cs:408`'s §3.8.5 tackle-interrupt branch, and the
  `CancelReason.TackleInterrupt` outcome it raises, are **unreachable code**.
- **Fourth link, not previously recorded:** `PassCancelledEvent` / `ShotCancelledEvent` have **no
  production subscriber**, so even a working flag produces no possession consequence.

**Consequence, restated and sharpened:** `RunFirstTouch` gate 1 refuses any possessed ball and nothing
else writes `_possessingAgentId` away from a controlled carrier, so the engine has exactly **two**
turnover mechanisms — the carrier kicks it and a team-mate fails to receive, and a foul restart.
**A player in control cannot be dispossessed, at all, under any pressure.** That is a missing football
mechanism rather than a churn imbalance, and it is the real content of W2.

**⚙️ BUILT AND SHIPPING DISABLED — owner decision, August 12, 2026.** The mechanism is complete and locked; `TackleContactRadiusM` ships at **0**, so no challenge resolves. **Why:** with the challenge live, `sim_match_engine_inposs_gate` collapsed to 0.501 against its 0.70 bound — it passed at baseline. Measured: tackles OFF gives 0.975/0.966 on the two scenario seeds; tackles ON collapses ONE of them, and which one moves with the contact radius. The collapsing run had **three** decisive tackles, so it is a **stall**, not a rate effect. Root cause NOT isolated; the leading candidate is **W6** — possession is a flag and the ball is unattached, so the two reclaim paths are mutually exclusive and a ball between them is reclaimed by nobody, which a tackle is the first mechanic to deliberately create. **Disabled rather than held red** because this predicate is the only detector of the 0.24-class collapse and W4/W12 land on this branch: held red on an un-isolated cause it could no longer catch a NEW regression of the same class (ERR-030-014 one layer up). Recorded as overridden: KD-7a's tripwire waits on the tackle being WIRED and radius-0 is behaviourally unwired, so the next dispersion capture stays pre-tackle. **Arming is one constant** once the wedge is closed, at `LooseBallPickupRadiusM` so a knocked-loose ball is always reachable by the challenge that produced it. Everything downstream is live and locked BOTH ways (#41 FR-MD-027 posture). Full attribution in `tackle-wiring-design.md` §3.4/§3.4.1.

**POST-W6 P-W6-1 MEASUREMENT — stall blocker cleared September 15, 2026; production remains disabled.** Actions run `35047291977`, job `104639783769`, checked out exact merged W6 head `e4335f7ff059deb483b1aaa534f2190fd3762008` and armed the challenge only through the test seam at `LooseBallPickupRadiusM` (1.0 m). The two governed seeds were evaluated independently in both mirrored views: `0x0F1E2D3C4B5A6978` = **0.983 / 0.983** over 14,751 samples; `0x1A2B3C4D5E6F7081` = **0.985 / 0.985** over 14,203 samples. All four shares satisfy the unchanged strict predicate `> 0.70`. The strongest like-for-like comparison is the pre-W6 1.0 m run in `tackle-wiring-design.md` §3.4: **0.369 / 0.963**. W6 therefore removes the known tackle-created possession stall at the intended activation radius under the governed corpus. This clears **P-W6-1 only**; it is not a release-calibration verdict, does not calibrate the ten tackle-outcome `[GT]`s, and does not satisfy the separate W12 material-effect hypothesis. The required same-head/same-seed control is now complete in run `35096793576`: armed repeats `0.983/0.983` and `0.985/0.985` with `0/0` exits, while disarmed records `0.530/0.530` and `0.979/0.979` with expected `1/1` exits. The exact paired artifacts and their hashes are archived under `docs/tracking/evidence/w2/`.

**PRODUCTION ACTIVATION — September 16, 2026.** The shipping fallback is now `LooseBallPickupRadiusM` rather than `0`, and the composed suite exercises that production value directly. The durable contract is relational (`> 0`, `<= LooseBallPickupRadiusM`), with both violations fail-loud on the production catalogue path; explicit zero remains only for test/measurement negative controls. No tackle outcome/cooldown `[GT]` was calibrated, foul/card calibration remains separate, and no T-DA-DET-005 credit is claimed.

**POST-#416 SIX-SEED REVALIDATION — landed September 20, 2026 (PR #429).** The preregistered six-seed corpus rechecks the historical settled-possession stall after the #416 perception/controlled-ball correction. Governing baseline run `35389373818` and result run `35389986678` are preserved by provenance; all six production seeds clear their frozen non-vacuity floors and strict possession-phase-share predicate. The disarmed control also clears the same predicate, so the result is deliberately bounded to **stall/non-vacuity revalidation**, not W2 efficacy, tackle-outcome calibration, or foul/card calibration. Durable repository record: `docs/tracking/w2-six-seed-evidence-preregistration.md` and `docs/tracking/evidence/w2-six-seed/{README.md,artifact-SHA256SUMS,baseline-counts-and-floors.tsv,provenance.txt,w2-six-seed-results.tsv}`. Per-arm TRX/detailed logs remain Actions-retained evidence only. No new measurement was required during reconciliation because current `main` introduced no overlapping change to the seven #429 final-diff paths.

**W2 NOW GATES THE FOUL/CARD CALIBRATION — owner sequencing decision, August 15, 2026.** The open foul/card entry (`open-issues.md`) measured **fouls 35.0 / yellows 5.0 / reds 1.00 per 90** on August 13 against football's ~22 / ~3.5 / ~0.25 — fouls and yellows both ~67% above their own July-26 post-balance-pass figures, drifted by C1's phase reclassification. The decision is **arm W2 first, then calibrate once**, rather than fitting `FoulCallProbability` to today's numbers. The reason is this item: today's foul population is **pre-tackle**, and arming the challenge routes ~47 challenges per team per 90 into the same single foul-candidate slot, so a fit landed now would be re-fitted immediately while its intermediate value sat in the tree looking calibrated. That is KD-W1 read literally — do not land a `[GT]` governing an unwired subsystem — and the July-26 pass is the counter-example that makes it concrete: it fitted correctly against the contact stream of its day, C1 moved that stream, and nobody re-measured for four months. **What this makes W2, in sequencing terms:** it is no longer only the next wiring item, it is the precondition for the most load-bearing open realism item in the project, since #44 now turns cards into suspensions and a 4× red rate is a 4× suspension rate. The `sim_match_engine_inposs_gate` wedge above (leading candidate: W6) is therefore in the way of a calibration pass as well as of the tackle itself.

**Gate history for this item.** The whole-tree gate reads `MatchEngine.Tests` 459/3/11. Beyond the inherited `sim_match_engine_close_chance`, **`sim_match_engine_inposs_gate` regressed to 0.501 against its 0.70 bound** — it passed at the pre-change baseline. Measured attribution: with tackles OFF both scenario seeds read 0.975/0.966; with tackles ON one seed collapses, and WHICH seed collapses moves with the contact radius. The collapsing run had **three** decisive tackles, so it is a **stall**, not a rate effect. The on-ball share and the pass-in-flight latch share fall together and the ball is traced loose-live-and-never-possessed for 400 ticks after the challenge — the leading candidate is **W6** (possession is a flag, the ball is not attached) surfacing under the first mechanic that deliberately creates a contested loose ball. Two precedents fit and the choice is the owner's: hold red (the `close_chance` precedent) or ship the challenge disabled at `TackleContactRadiusM = 0` (the FR-MD-027 precedent, measured to restore 0.975/0.966). **Widening the 0.70 bound is explicitly not among them.** Full attribution table in `tackle-wiring-design.md` §3.4.

**MEASURED (August 12, 2026)** — `TackleIntentDiagnosticTests` (`TD_TACKLE_DIAGNOSTIC=1`), 3 seeds ×
90 min, both defending teams separately, counted in possession episodes. Per defending team per match:
**681.7 defending episodes, 310.2 with an outfielder within 3 m of the carrier, 178.8 within 1.5 m,
97.2 with an intent naming the carrier, and 65.3 with a COMMIT naming the carrier** — against football's
~15–17 tackle attempts per team per 90. **The gate supplies ~4× what is needed, so W2 is a RESOLUTION
problem: not a producer problem, and not dead upstream.** This is the C1 question asked *before* the
wiring instead of after it, which is what §1.1 books as W12; the instrument and the raw output are
committed (`docs/tracking/corpus-data/w2-tackle-intent-census-2026-08-12.txt`).

**Two predictions the investigation made were refuted by the measurement** — recorded because both were
plausible enough to have shaped the design: the FR-DA-010 presser exclusion is **not** the bound
(`poolElig` 310.0 against the 3 m population's 310.2, presser 0.5), and `MarkAssigner`'s ball-blindness
is a fidelity gap rather than a precondition (31% of eligible episodes still yield an intent).

**What had been open was the wiring itself**, and it was gated on one governance decision rather than on
any engineering: **the tackle outcome model had no owner.** #14 stops at intent by design (KD-6:
*"#8 mediates dispatch; #3 owns contact physics"*); #8 structurally cannot mediate (`ActionType.SAVE = 7`
is the last ordinal that fits the 3-bit composure-noise field — the W9 ceiling); #3 defers slide-tackle
collision to **Stage 2** (§7.2.1) and never landed the `TackleContactFlag` amendment that **#5 §4.4.2
flagged as XC-4.4-02, "Blocking — requires Collision System amendment"**, which #5 was APPROVED around
with no ERR filed. Full analysis and the ten settled constraints on any resolution are in
**`docs/tracking/tackle-wiring-design.md`**.

**LANDED August 12, 2026** (`fc8f81f2`) — new **#14 §3.6.5 "Tackle Outcome Resolution"** takes the
decision back into the spec that owns the players, on the W1 precedent (#11 §3.7.0 took the keeper's
rush-commit distance back for the stated reason *"how far he comes out is a property of the keeper"*;
whether a defender wins a challenge is, by the same sentence, a property of the defender and the
carrier). `ERR-014-006` filed and resolved the same commit. A Stage-0 tackle is **not** a physics contact
(#3 defers slide-tackle collision to Stage 2) and **not** a Decision Tree action (`ActionType` ordinal 8
overflows the 3-bit composure-noise field, the W9 ceiling) — it is an abstract attribute duel between the
two players, producing one of **four** outcomes: `MISSED` / `BALL_WON` / **`BALL_LOOSE`** / `FOUL`.
`BALL_LOOSE` is an owner decision: a won/missed-only model has no way to express the commonest result of
a challenge — the ball going somewhere neither player controls — and folding that into `BALL_WON` would
make every successful tackle a clean turnover.

New `src/defensive-ai/TackleOutcome.cs`, `TackleDuelInputs.cs`, `TackleOutcomeResolver.cs` (ten new `[GT]`
+ one `[FIXED]` numerical ceiling, all **un-calibrated per KD-W1**), plus `src/defensive-ai/Tests/TackleOutcomeResolverTests.cs`
(12 pure resolver locks), `src/match-engine/tests/MatchEngineTackleTests.cs` (7 composed engine locks) and
`src/match-engine/tests/TackleIntentDiagnosticTests.cs` (the census instrument, now a modified file rather
than a new one). `MatchEngine.cs` wires the resolver at the COMMIT contact gate — the contact radius went
**1.5 → 2.5 m**, re-derived from what COMMIT means (#14 §3.6.1: a *lunge*, the extended-leg case #3 §7.2.1
describes for its own Stage-2 slide tackle), **not fitted to a target** — publishes `ContactType.SLIDE_TACKLE`
for the first time, and routes a tackle foul through the **existing single foul-candidate slot** under
KD-F4 strongest-wins (`ApplyFoulIfCaptured` does not re-judge it; #14 §3.6.5 already priced the challenge).
`SNAPSHOT_SCHEMA_VERSION` **20 → 21** (per-agent tackle flag + challenge cooldown; the four outcome
counters are excluded, proof at the write site). `DOMAIN_TAG_DEFENSIVE_AI` (0x1A) gets its **first draw
site anywhere in `src/`** — the tackle draw is keyed, not reserved. **Correction (September 16): this does NOT satisfy or unblock T-DA-DET-005**; that deferred #14 test requires `DefensiveAITick`'s own `DeterministicRngService` path, whereas W2 derives its keyed draw in `MatchEngine`. The
`match-flow.card-severity` draw order **MOVES by design** (the foul branch now draws on ticks that
previously had none). **No digest invariance is claimed anywhere in this landing.** `Tackling` gains its
first consumer anywhere in the tree; `Marking` still has none. Surfaced and fixed in the same commit:
FM-08's CONTACT-time possession-loss log was `LogError`("Race condition") — accurate only while an
ordering accident was the sole way to lose the ball mid-windup; a tackle makes it an ordinary football
event, so it is now `LogWarning` with corrected wording.

Tests: 12 pure resolver locks (partition, monotonicity, the P1 continuity requirement, the `[FIXED]`
ceiling's numerical guarantee, the §3.6.5.7 worked example) + 7 composed engine locks (asserting a
**ceiling** as well as a floor, since the failure mode of a new turnover source is too many rather than
too few) — all green at the landing commit. **GATE PASSED for W2 (August 12, 2026):** whole-tree build 0 errors / 0 warnings, quarantine empty, 32 suites; `MatchEngine.Tests` **461 passed / 1 failed / 11 skipped** (38 m 2 s). The single failure is `sim_match_engine_close_chance`, the inherited owner-held-red predicate that also fails at the pre-change baseline `4b9271c` — so the branch is at its baseline red state and W2 adds no new failure. Baseline was 451/1/10; the +10 passed are W2 locks and the +1 skipped is the env-gated census instrument. — a whole-tree gate was running at
the time this entry was written. ⟨PLACEHOLDER — operator to fill in: build errors/warnings, per-suite
pass/fail/skip counts (especially `DefensiveAI.Tests`, `MatchEngine.Tests`), quarantine state, and
PASS/FAIL verdict once the run completes.⟩

**Two Class-B items filed from the investigation stay open**, not fixed here per scope: **C9** (a #13
press-role holder is within 3 m of the ball carrier in 0.5 episodes of ~310 — the W12 class) and **C10**
(`DefensiveAgentSnapshot.HasBall` written every stride, read by nothing — the C5 class in a second
assembly). Full account: `docs/tracking/tackle-wiring-design.md`, #14 `docs/specs/defensive-ai/section-3.md`
§3.6.5, `docs/tracking/spec-error-log.md` `ERR-014-006`. **Next in sequence: W4** (keeper perception),
**then W12** (the gate-firing instrument).

### W3 — Keepers never claim crosses — ⚠️ **WIRED BUT DORMANT (landed via PR #439; Head reachability owned by #441)**
**As filed:** `GoalkeeperMechanics` cleared the duel buffer every frame, registered no production
participants, and never called `ResolveHandContactDuel`; the shared `AGENT_BALL` feed was likewise
not reaching the required consumers.

**Current branch state:** MatchEngine now publishes the read-only production `AGENT_BALL` fan-out,
commits real keeper `ClaimIntent` episodes, and composes #10 Head geometry with #11 Hand geometry.
Focused/composed tests prove both contest outcomes. The W6 Resolve-time Controlled-ball reattachment
repair found during this work is separate gameplay behavior and remains explicitly attributed as such.

**Production reachability evidence:** frozen six-seed run `35814050060` at production SHA
`f40f0853909cc2a42190023fea1da72d25409b12` recorded 215,083 fan-out events, 1,297 claim-eligibility
episodes, 1,164 registered participants, 1,164 resolved Hand-contact events, and 753 successful keeper
claims. Those 1,164 resolutions were **not contested Hand-vs-Head duels**: each contained only the
keeper participant, so the production corpus reached **zero contested arbitrations**. The contested
path is proven through the composed seam only.

The matched pre-W3 arm (run `35815761065`, exact baseline `876a3343319050187c2a5505b18cb32fc3d0f89d`)
and post-W3 arm both have `headerContacts=0`; that zero predates W3. Issue #441 now owns the Head-side
reachability diagnosis. Its frozen localization run `35887487201` on production parent `f40f085…`
recorded **1,811 HeaderIntent commits → 1,811 jump starts → 18 ever-predicted contacts → 0 prepared
Head contacts → 0 executed headers**, with 1,793 `PositionedPoorly` and 16 `MistimedEarly` terminal
failures. This proves W3 arbitration is downstream of the first complete zero but does not yet decide
whether the remaining cause is opportunity/geometry or Heading #10's prediction-to-contact realization.

The corrected October 20 local #441 census finds one geometric passage; its two witness starts
fall outside selection under the existing 10 Hz/first-eligible-start contract on those observed
trajectories. A #10 change delaying take-off by one or two physics frames remains possible, but
the witnesses prove geometry only, not a prepared or executed contact. The first local zero is
withdrawn. Delivery, positioning and the contact/start contract still require investigation.
[#441's definitions and result](header-reachability-441-counters.md#64-run-3--october-20-2026-corrected-local-arrival-census)
and [preserved evidence](evidence/header441-reachability-20261020/README.md) bound this reading.
The November 20 [current-main rerun](header-reachability-441-counters.md#67-current-main-rerun--november-20-2026)
found one different strict arrival after W8 C, #434 and #440 A′. Its stride-aligned start failed early
in live replay, while an experimental off-stride start executed the header. The latest record is
[#441 §6.12](header-reachability-441-counters.md#612-contact-regression-and-live-play-measurement--december-8-2026)
(December 8, 2026; PR #574 merged as `1af9a9a`): the pinned-host Unity census at PR #577's head
`657de028` (December 8, before its merge as `78445940`; the merge differs from that head only under
`docs/`, with `src/` and `tools/` identical) played six matches and recorded four attempts committed at a horizontal distance beyond `HeaderTriggerRangeM`, two of which became prepared contacts and then executed headers (seeds `0x0000000000000001` and `0x0000000099887766`). #441 stays open on aerial positioning
and contest frequency, and gates W9.

**Owner decision recorded September 23, 2026:** classify W3 **wired but dormant**. The Hand path and
cross-claim plumbing are live; production Head participation is dormant upstream and remains owned by
**#441**. `successfulKeeperClaims=753` still has no common pre-W3 comparator, and foul/slide-tackle
movements remain characterization only, not attributed W3 effects. #440 remains deferred to a separate
gameplay PR; no gameplay `[GT]` calibration is authorized here.

**Owner decision D-05, October 10, 2026:** #440 and #434 are both **included** and both land **after
the W8 B→C comparison**, before the D-08 PM-2 anchor, each as its own measured landing. #440 and the
behavior-changing #434 parts never land inside an A→B or B→C window. #440 is a spec+code landing against #14 §3.6.5 (`BALL_LOOSE` must not behave
like `MISSED`). #434 is re-authored on current `main`, not merged from the stale draft, and split into
(i) formation and Duty routing, (ii) live `ScoreDiff` routing and (iii) the sent-off
`ActiveOutfieldCount` exclusion. The single exception: part (i) may land earlier, including inside a
window, only with digest-identity evidence at default tactics on the frozen seeds; otherwise it waits
for B→C. The owner has placed part (i) in PM-2 scope; PM-2 inclusion of
(ii) and (iii) remains a D-08 question. Packet: `pre-b-decision-packets.md`.

**Owner-approved scope reduction, November 9, 2026:** part (i) now selects positioning's
formation at kickoff and keeps it fixed for the match, retaining FR-PA-039. Duty still routes
per player throughout. In-match formation switching and formation-dependent lineup selection
remain separate follow-ups. The [preflight](w-434-formation-duty-preflight.md) v1.4
preserves owner acceptance of P1–P4, no numeric bands, the lineup limitation and the
120-match fallback. [Implementation evidence](evidence/formation-duty-20261109/README.md)
records full Linux validation, six-seed C0 exact identity and all 90 primary matches.
World-state v29 restores the selected catalogue before state. Draft PR #543 awaits
owner football review and pinned Unity compile/whole-assembly validation. *(v1.58: PR #543 merged
to main as `75485fc`, November 16, 2026.)* #434 parts
(ii)/(iii) remain excluded from PM-2. #440 Stage A is independent and has no gameplay fix.

**Preflight review revision, November 9, 2026:** v1.1 expands the retained F442 identity/lineup
limitations, dispositions the `SquadRating` reads, and proposes non-default formation/Duty
characterization in addition to default identity. Two v29 encodings and their maintenance costs
are presented for P3. The original documentation commit's Linux functional and Markdown-link CI
jobs passed; this is not gameplay implementation or owner acceptance of P1–P4.

**Second preflight review revision, November 9, 2026:** v1.2 identifies the missing explicit
formation conversion, with live-input fallback and invalid-save tests/amendment work. It
replaces the characterization proposal with one-sided mirrored Duty and both-F4231 contrasts,
conditional inert-base reuse and explicit budgets. Non-default football metrics are descriptive
unless numerical bounds are approved before capture; no measurement or gameplay change is claimed.

**Durable evidence pointer:** `docs/tracking/evidence/pr439-w3/` preserves the result-bearing six-seed tables and run/artifact provenance. Its pre-W3 W3-specific zeros are explicitly structural placeholders, not measured activity; the table delta is not a pure W3 effect because the landing state also contains the W6 reattachment correction, #442/#443 merge and review-closure gameplay fixes. `docs/tracking/evidence/pr439-ref-archive/` preserves all 16 evidence-ref histories plus cited-run/ref/disposition ledgers. On 2026-09-25 all 16 `evidence/pr439-*` refs were deleted by the authorized exact-head atomic cleanup; `ref-disposition.tsv` records all 16 rows as `delete_now=true`, while `run-heads.tsv` remains the 15-row cited-run ledger. Deleted ref names remain provenance and their histories are retained in the archive.

### W4 — The keeper is never unsighted — ✅ **WIRED September 13, 2026 (PR #403)**
**Evidence:** `match-engine/GkHeadingIntentSource.cs:33` `SaveArmed` is four lines of pure geometry
(ball loose, within range of the goal line, closing, above a minimum speed). Reaction latency is a
flat constant scaled by Reflexes.

A real, tested `OcclusionFilter` is live in the perception system —
`perception-system/PerceptionSystem.cs:396`, `BallPerceptionEvaluator.cs:71-74` — but at Stage 0 that
filter is **opponent-only** and explicitly skips the observer's team-mates (`OcclusionFilter.cs`, OQ-1).
That distinction matters for a goalkeeper because his own defenders are a primary source of screens.

> **⚠️ CORRECTED September 10, 2026 (v1.14) — read this before designing W4.** As filed, this entry
> closed *"The keeper is simply not on that path."* **That is false, and it is the kind of false that
> sends an implementer at the wrong seam.** The keeper **is** already processed by the perception
> heartbeat: `MatchEngine.cs:3074` runs `_perception.OnHeartbeat` over the full `SQUAD_SIZE`, keepers
> included (keeper index == team id, `MatchEngine.cs:922`), and `BallPerceptionEvaluator` computes a
> ball-visibility result for him every heartbeat. **No new keeper heartbeat/path is required.** PR #390
> review also caught that the first v1.14 wording overreached by calling W4 purely downstream: the
> existing occlusion primitive omits same-team screens, and the current goalkeeper reaction latch
> cannot be restarted by a same-episode deflection. W4 is therefore an integration problem spanning
> **perception semantics, downstream consumption, and tick/reaction ordering**. The five constraints
> below are the actual content of W4. No sequencing changed by this correction.

**Five constraints any W4 design must resolve explicitly.** None were visible while the entry read
"not on that path", and several make the obvious implementation a *regression* or an incomplete fix:

1. **Occlusion is not `BallVisible`.** `FilteredView.BallVisible` is `range AND FoV AND
   not-occluded` (`BallPerceptionEvaluator.cs:60-76`). The FoV term is taken against
   `AgentState.FacingDirection`, which for a keeper is `AUTO_ALIGN` — velocity direction, else the
   vector to his movement target, else unchanged when he is stopped
   (`AgentMovementSystem.cs:454-465`). A keeper is dispatched `MOVE_TO_POSITION` at the
   #12-composed GK slot (`MatchEngine.cs:4665-4670`); settled on that slot his velocity is ~0 and the
   fallback degenerates, so his facing is whatever it last was — **not** ball-directed. Base FoV
   half-angle is 80° (`PerceptionConstants.cs:57-65`, floor 60°). A keeper who last shuffled laterally
   has a shot from in front of goal at ~90° separation, i.e. **outside the cone**. Gating the save on
   `BallVisible` would therefore blind keepers to ordinary *unobstructed* shots while presenting as a
   working occlusion feature. W4 must either consume an appropriate occlusion term independently, or
   establish a keeper-facing contract first. **How often this bites is UNMEASURED** — it is a W12a
   question and one of the reasons W12a is worth taking first.
2. **Both call sites precede the perception heartbeat.** `SaveArmed` has **two** production callers,
   not one: `MatchEngine.cs:3311` (the DT-emitted-SAVE gate inside `RunMechanicsAI`, entered at
   `:3046`) and `MatchEngine.cs:4461` (the W1 rush exclusion inside `TryCommitRushIntents`, reached
   from `DriveGkHeadingTactical` at `:3072`). Both run **before** `_perception.OnHeartbeat` at
   `:3074`, so a view read at either site is the **previous** heartbeat — 100 ms stale at 10 Hz, the
   same order as the reaction latency W4 exists to model. The staleness is at least *uniform* across
   the two sites. W1 chose its side of that boundary deliberately (the rush is a 10 Hz state-machine
   input); the ordering must be re-decided in the open, not inherited by accident.
3. **Raw threat geometry stays shared; visibility deliberately does not.** The W1 safety invariant is
   narrower than v1.14 stated: both consumers must agree on whether the ball is a raw goal-bound
   save threat, so `GkHeadingIntentSource.SaveArmed` remains the shared geometry and the rush veto.
   Only the Decision Tree's `SAVE` availability adds keeper visibility through
   `KeeperPerceptionGate.SaveAvailable`. Applying LOS to the rush exclusion would be a regression:
   an unsighted keeper would become eligible to charge at a goal-bound ball. The final W4 design
   therefore shares the raw predicate and intentionally splits only at the perception layer.

4. **Friendly screens are absent upstream.** `OcclusionFilter.IsOccluded` explicitly skips an
   occluder when `agentAttrs[occluderId].TeamId == observerTeamId`; its own class contract says
   "Opponents only at Stage 0" and names teammate shadow cones as deferred OQ-1. A keeper screened by
   his centre-back is therefore *not* represented by today's perception result, even though the keeper
   is on the heartbeat. W4 must explicitly choose ownership: either a keeper-specific all-body
   line-of-sight/occlusion input, or a deliberate resolution of #7 OQ-1 that broadens perception
   semantics. It must **not** silently make every agent treat team-mates as occluders as a side effect
   of fixing goalkeeper visibility.
5. **A deflection needs an explicit new-threat/reaction-reset seam.** Ball perception has no
   recognition-latency episode (`BallPerceptionEvaluator` explicitly exempts the ball from `L_rec`).
   `GoalkeeperMechanics.OnThreatArmed` is a no-op while `_shotDetectedTickMs[gkIndex] > 0`, while
   `OnShotExecutedEvent` is the path that overwrites the stamp for a newly struck shot. Agent-ball
   deflections flow through `CollisionSystem.ProcessAgentBall` / `BallCollisionHandler` and do not
   produce that goalkeeper shot event. Therefore a body deflection during an already-live save episode
   cannot restart the reaction window today. W4 must pin the producer/event (or equivalent explicit
   signal), its ordering relative to collision/perception/save evaluation, the stamp overwrite/reset
   rule, snapshot/determinism consequences, and a regression test that distinguishes a deflection from
   an unchanged flight.

**Resolved September 13, 2026.** PR #399 landed the pure all-body LOS primitive and the explicit
applied-deflection signal. PR #403 consumes them: `RunMechanicsAI` sets DT `SaveAvailable` through
`KeeperPerceptionGate.SaveAvailable` against the live current-frame body set; the independent W1
rush veto remains raw `SaveArmed`; `CollisionSystem.UpdateCollisions` OR-reduces only actual
`BallCollisionHandler` flight changes into a transient per-call result; and `RunResolvePhase`
consumes that result immediately, evaluates the **post-deflection** flight, and calls the dedicated
`GoalkeeperMechanics.OnThreatDeflected` only for the newly threatened keeper when the post-deflection
threat is currently visible. That method overwrites the detection / required-reaction stamp without
setting `_shotEventPending`, so a deflection is a changed threat rather than a fake new shot. The
ordinary `OnThreatArmed` path is likewise visibility-owned: a screened raw threat still vetoes RUSH
but does not bank reaction time before reveal. No pending deflection latch, `CollisionEvent` ABI change,
snapshot-schema bump, RNG stream, or draw-order change. Canonical Perception sent-off asymmetry remains
separately tracked by #401. Regression locks: `CollisionDeflectionFeedbackTests`,
`GoalkeeperConversionTests.OnThreatDeflected_OverwritesArmingStamp_WithoutShotPending`, and
`MatchEngineKeeperPerceptionW4Tests` (screened DT SAVE + non-vacuous raw-rush-veto case).


### W5 — The pressing AI's pass-event trigger never fires — ✅ **WIRED September 11, 2026 (PR #398)**
**Pre-fix evidence:** `PassEventRing.Push` had no production caller; `PressingAITick` read a permanently empty ring.

**Resolved:** `MatchEngine` subscribes to #5 `PassAttemptEvent` at boot and pushes CONTACT only into the opposing ring. The first review correction kept the event world-frame but used an impossible 60 Hz-event-tick == 10 Hz-heartbeat equality. Final `ERR-013-011` carries the 60 Hz current tick and inclusive window start on `PressingSnapshot`; at AI tick `N`, only `[N-AI_PHASE_STRIDE,N)` can start dwell because Resolve/Events follows AI. A qualifying discrete pass latches only until #13's required two-heartbeat dwell commits; the retained event cannot restart a later dwell. Positive EventBus→next-stride→commit coverage proves the accepting path; stale/boundary locks prove recency. v22 byte layout is unchanged.

**Measured post-#398 consequence:** the ring is no longer empty. In the matched three-seed corpus, `latestPass` rises **0 → 141,491 team-heartbeats** and BACKWARD_PASS rises **0 → 1,827 raw / 2,770 committed**. Active (140), InvariantRejected (139,309), NoPrimaryPresser (84), Disengaged (1,890), Pressing-AI Cooldown (22,671), and all three scorelines are exactly unchanged. `primaryAssigned` **21,800 → 21,803** while WeakReceiver raw/committed moves **141,379/141,414 → 141,376/141,411**: the +3/−3 shift is positive selection-path wiring evidence, not an observed gate-outcome change. `latestPass` counts heartbeats with a retained ring event, not discrete passes; raw BACKWARD_PASS may also include pending dwell continuation.

### W6 — `BallStateType.Controlled` production possession — ✅ **WIRED September 15, 2026 (PR #412)**
**Pre-fix evidence:** `BallCollision.SetBallControlled` had no production caller and MatchEngine possession was a flag rather than a kinematic constraint; a claimed ball could settle independently of its keeper and tackle-created loose-ball recovery could stall.

**Resolved:** genuine open-play possession now enters `BallStateType.Controlled` through first-touch/interception, loose-ball pickup, tackle ball-won, and goalkeeper possession. `MatchEngine.DriveControlledBallToPossessor()` is the single attachment funnel: it runs after locomotion/keeper/heading Physics and, after the PR #439 correction, again immediately after Resolve-time Collision #3 agent-agent position correction. Outfield carriers use ball-rest height while goalkeeper control preserves claim/contact height. Non-kick releases leave Controlled explicitly; restart-taker designation remains a stationary placed ball and therefore is not treated as a physical tackleable carrier. The Resolve reconciliation is unconditional and therefore applies to the default engine and to keeper/outfield holders; it can change trajectories/digests wherever collision separation moves a physical carrier even though it adds no saved field or RNG draw.

**Review closure:** the recovered `_tackleCooldown` P2 ages elapsed cooldown before the physical-carrier gate. W6 also exposed a keeper-carry consequence: the review corpus recorded 2/17 held claims carried through the keeper's own goal line. `0c065b38` constrains only a Controlled goalkeeper at the defended goal plane before ball attachment, preserving Agent Movement's general exterior buffer and ordinary loose/kicked-ball goal adjudication; `3e00cd4c` locks both goal planes and recovery kinematics. Focused W6 tests are 9/9 green and the composed keeper-claim scenario is 1/1 green.

**PR #439 post-closeout correction:** W3's larger live-claim population exposed a separate, older W6 phase-order hole: Physics attached the ball, then Resolve collision separation could move the still-controlling holder and leave the ball one frame behind. The fix reuses the same attachment funnel after collision writeback. It is not a W3 mechanism and is not feature-flag scoped. PR #439 therefore carries a mixed W3 + W6 trajectory change; its frozen-corpus evidence must describe that combined landing state rather than attributing every delta to W3.

**Downstream boundary (historical W6 landing):** W6 itself did **not** change the close-chance disposition: it moved the sampled trajectory population but did not change the DRIBBLE direction scorer. That September 15 statement is now superseded only as policy by the September 20 owner retirement of the held-red exception. The W6 attribution remains historical evidence; no close-chance seed, floor, or scorer changed in the retirement.

### W7 — The AI manager never picks a kickoff preset — ✅ **WIRED September 11, 2026 (PR #398)**
**Pre-fix evidence:** `match-engine/ManagerAdaptation.cs:250` `ApplyKickoff` had no caller. Its own doc says
*"Call BEFORE the first RunTick."* The mid-match half **is** wired
(`MatchEngine.cs:2510–2514` — `ManagerDecisionGate.DecisionDue` → `RunDecisionPoint`).

**Resolved:** `MatchSession.BootEngine` now calls `ManagerAdaptation.ApplyKickoff` after manager configuration and before tick 1, passing `MatchSetup` team tactics as the human baseline. AI teams therefore select and seed the #26 kickoff preset without a later setup write overwriting it; human teams retain their authored baseline. The AI path is first-tick digest-locked against the explicit reference composition, and the neutral/no-manager path is separately locked byte-identical to the prior two-`SetTeamTactic` boot despite identity player-tactic staging. `SelectKickoffPreset` consumes no RNG, so draw order is unchanged.

**Consequence:** #26's FR-TP-004 boot path is dead. An AI-managed team starts every match on the
human baseline tactic and can only ladder away from it mid-match.

### W8 — Goalkeeper distribution

**B LANDED October 18, 2026 (UTC), PR #511, merge `c0ffd0d2`.** All six policy producers,
canonical #5 CONTACT/W5/Resolve feedback, hand-only DT suppression, pending foot-action interruption,
F-05 restore behavior and all #466 identity/feedback obligations are wired and validated. Final-head
Linux CI passed at `a43bbc1c`; governing Unity compile/host checks passed at source-equivalent
`e58577de`. The legacy event-only distribution approximation is retired. The owner-approved
own-release law and feet-only avoidance landed in the same PR.

[Results v1.5](w8-b-implementation-results.md) adopt the six post-law fingerprints as B→C baseline.
The 14-window pre-law control-only proxy and 12 post-law restricted-spell windows have incomplete
team/touch attribution; the owner accepts landing B and requires exact physical touches and shot/goal
teams in both B→C arms. No new balance conclusion, calibration or match rerun is claimed.

**C LANDED November 6, 2026, PR #542, merge `d4b026aa`.** The eight-second/corner law,
snapshot v28 and paired Linux B→C comparison are complete ([results](w8-c-implementation-results.md)).
Pinned Unity compile and whole MatchEngine EditMode passed at `fdbbff5a`: 939 passed / 0 failed /
16 skipped / 1 existing inconclusive ([host receipt](evidence/host-w8c-fdbbff5a-20261106/README.md)).

**Still open:** the recorded LongKick trajectory/recovery follow-ups and D-07 keeper-avoidance
residual ([open issue](open-issues.md#d07-keeper-avoidance)). D-07 general outside-area handling
itself landed in PR #515 (`1a3b4271`). Current ordering belongs to roadmap §5.1a.

### W9 — DT-emitted HEADER
**Status (v1.57, December 12, 2026):** still blocked on all three gates: #441 resolved (open after the
PR #574 and #577 repairs), owner decision D-06, and the composure-noise rebaseline below.
Already recorded in OPEN ISSUES. Headers are triggered by an engine-side proximity heuristic, not
decided by the tree. Blocked on `ActionType` ordinal 8 overflowing the 3-bit composure-noise field,
which forces a rebaseline — a real cost, and the reason it has not been done.

### W10 — Attribute-modulated save commit
Already recorded in OPEN ISSUES. The save's *existence* is attribute-driven; its *quality at commit*
is not.

### W11 — `TargetIntent` was serialized state with no reader — ✅ **RESOLVED August 9, 2026 (`ERR-010-002`)**
**Evidence (as filed):** `HeaderIntent.TargetIntent` (`heading-mechanics/HeaderIntent.cs:36`) was
written by the only producer (`MatchEngine.TryCommitHeaderIntents`), clamped by
`HeadingMechanics.ClampToPitch` (`HeadingMechanics.cs:100`), serialized
(`MatchEngine.cs:6846–6848`), restored (`MatchEngine.cs:6898`) — and read by **no formula anywhere
in the tree**.

**The detection gap this exposes is NOT resolved.** This is the inverse of the phantom-interface
rule this project already tracks (root `CLAUDE.md`, "Interface Design Principle" — don't write
interfaces against unspecified systems): here the interface existed and was fully plumbed on the
write side, and nothing consumed it. §1's v1.0 audit method counts *methods with no caller*; C5
(§3 below) extended that to *fields with no reader*. Neither catches a field that is written,
clamped, serialized, restored **and never read** — every one of those five steps looks exactly like
production wiring to both passes, and `TargetIntent` passed every check this document runs, right up
until today. Recommend this class — "serialized field with no formula reader" — be added as an
explicit check when **W12** (the gate-firing instrument, §1.1/§5) is built; this one needs a static
sweep, not a runtime one.

**Resolved:** `ERR-010-002` (`spec-error-log.md`) gave `TargetIntent` its first reader — new #10
§3.5.1 + `HeadingAim.cs` (a ballistic launch solve) and the producer half
`GkHeadingIntentSource.HeaderAimTarget`. See the corrected **C7** entry below for what the live
symptom actually was — not the fixed aim point itself, which never reached a formula, but the pure
specular reflection that filled its place.

**Consequence (as filed):** for the entire life of the engine's heading integration, every header
was a passive mirror of the incoming ball — `TargetIntent` computed a real aim point and it changed
nothing downstream. Resolved as of `ERR-010-002`; the detection gap that let it ship unnoticed is
not.

### W13 — Defensive AI #14's mark assignment never moves a defender — ⚠️ **W13.0 MERGED (PR #545, `c7ec1131`); W13.1 AND W13.1c MERGED (PR #547, `d290d844`, November 16, 2026); BLOCKERS F5–F10 FIXED AND DEFAULT FLIPPED ON, MERGED (PR #562, `2f513fbc`, November 23, 2026); W13.2 AND PINNED-HOST CHECK MERGED (PR #564, `2d89e45a`); `ERR-002-001` AMENDMENT MERGED (PR #563, `4e3c9605`); RE-MEASUREMENT RECORDED (PR #566, `f829720a`); OPEN: LOOSE-BALL KNOCKDOWN DECISION, LAUNCH/WALKING ACCELERATION, CALIBRATION UNDER KD-W1, §10 CAPTURE, #434 PLAYER-CONTROL BLOCKER (v1.58)**
**Evidence (plan §1.1, verified at main `d4b026aa`):** #14 assigns MAN_MARK / INTERCEPT_RUNNER / COVER_GK_ZONE every 10 Hz stride, but its assignments reach gameplay only through tackle intents (`TackleIntentEvaluator`, the assigned opponent within 3 m) and the trap's demotion of DEFENSE-line marks. The per-agent `GetAssignment` has no production caller, the team `MarkDirective` is read by nothing but a `TestOnly_` seam, and `MarkAssignment.TargetPosition` has no reader outside `defensive-ai` except the serializer. No invariant (1 back-line ZONAL, 2 ≤ 4 MAN_MARK, 3 20 m) constrains anything that moves today. **C10** (§4: `MarkAssigner` is ball-blind) is the same finding from the tackle side; no earlier item covered movement. The highest prior item was W12, so this is W13.

**W13.0 — D1 (`b91a8ce`) and D2 (`5d99fa0`) merged to main in PR #545 (`c7ec1131`, November 10, 2026); the review fixes (`fd73de7`) are on branch `claude/great-sagan-rpcmhp`, unmerged.** *(v1.58: `fd73de7` (`fd73de7746cf`) merged to main in PR #547, `d290d844`, November 16, 2026, through that merge's second parent.)* Two live defects found while verifying the plan: **D1 `ERR-014-008`** (the away team's #14 defended the wrong goal: `DefendsX0(teamId)` against a snapshot already in the defending team's canonical frame) and **D2 `ERR-014-009`** (retained marks kept their commit-time `TargetPosition`, blinding Invariant 3). Both were fixed with their spec text (#14 §1/§2/§3/§5) and tests; KD-W1 exempts defect fixes. D-05 (no behaviour-changing landing inside an open A→B / B→C window) was **not verified** from this checkout (the plan's OD-1 says to check `path-to-playable-roadmap.md` at commit time); the owner approved landing W13.0 first. **Validation to date is the non-certifying Linux `dotnet-ci` gate only.** Pending hand-offs, none run: the frozen-lane (SDK 8.0.426 / CLR 8.0.32) six-seed characterization and digest adoption (plan §9 ④, owner decision), and the pinned Unity 6000.4.9f1 compile and EditMode validation (`src/CLAUDE.md`).

**Review item L3 (known limitation, not fixed):** `DefensiveAITick` computes tackle intents (Step 6) before the trap (Step 7) and Invariant 3 (Step 8), so a COMMIT can be published for a mark demoted in the same tick — more often now that Invariant 3 measures the live distance. Fix candidates (demote first, or drop intents for demoted marks) change tackle exposure again, so they follow the measurement.

**Review item L7 — behavioural shifts to measure (do not tune):** away-team threat ranking / mark targets, INTERCEPT_RUNNER eligibility, last-man and COVER_GK_ZONE, coverage depth and the COMMIT / JOCKEY / HOLD mix, trap arming and step-up, Invariant 1/2 demotion order; both teams: Invariant 3 on the live distance inside a dwell lock, immediate release of a mark on a sent-off / absent target; downstream, the away tackle rate and foul / card exposure. **Every measurement taken before W13.0 is confounded for the away team** (#543 traces, #440 windows, the W2 tackle census, any home-versus-away comparison); re-capture before reading a stratum difference (plan rule R5).

**W13.1 and W13.1c — landed on branch `claude/great-sagan-rpcmhp`, **unmerged** (W13.1 commits `7bee32d`, `3e42e76`, `af1aa4d`; review fixes `c57c035`, `68ceb7e` — pushed; W13.1c `1be7609` and this close-out are local, not pushed).** *(v1.58: superseded. All six commits are on main through PR #547, `d290d844`, November 16, 2026; the default-OFF statement below was superseded by the PR #562 flip.)* Behind `MatchEngineConstants.MarkMovementEnabled` (`Config.GetBool("match-engine", "MarkMovementEnabled", false)`, **default OFF, engine-wide**): #14 `MarkTargetComposer` (goal-side point at an un-calibrated 2.0 m stand-off, 1.0 m with the agent's #21 `TightMarking`; COVER_GK_ZONE passthrough; no target for ZONAL, a stale tick, a missing or inactive man, or a team in possession), gated Invariant 4 (one marker per opponent; with the switch active the invariant order is 1 → 3 → 4 → 2, otherwise exactly the old 1 → 2 → 3), `TacticalContext.HasMarkTarget` / `MarkTarget` / `MarkTargetSpeed`, the #8 MOVE override (pitch-clamped, no depth adjustment) and PRESS priority-2 skip for marking agents, and the W13.1c pace tier (a mark-point MOVE paces at the larger of its distance tier and the man's speed tier, `JogEnter` / `SprintEnter`, no new constant). Spec + code together: #14 §1–§6 / Appendix A (new §3.13.1, FR-DA-038 / 039), #8 §2.2.6 / §3.1.7.2 / §3.1.8.2 / §3.5.6, #21 §2.2.2 / §3.4. No schema, RNG or domain-tag change; no new serialized state. **Switch-off identity evidence (non-certifying, Linux SDK 8.0.133):** the env-gated `TD_MARK_IDENTITY_PROBE=1` six-seed snapshot digests at frame 18,000 are **identical** between the W13.0 tip `f64729d`, the W13.1 tip, the review-fix tip and the W13.1c tip: seed `0x0123456789ABCDEF` `3CAD6A39B3E087A2A78807692CB63DB34F120DD4330F2BF69F08137608AB8BC0`; `0x1111111111111111` `FB6717A39DDA03ABE898E15692B224E2D4D55721C021A6D892AE676E5E4EEAF5`; `0x2222222222222222` `99AA9073DBF048DC5D1489F49AF0B5F6D1E70861E0A862CBCFFAD09F5A5E8D1E`; `0x3333333333333333` `04447EE6D6D411E0F0C62CEEA353067AE5DCCC5AA88EE921232C4D04FCD7C216`; `0xDEADBEEFCAFEBABE` `D968089D888FEC524B97F6AE47EA24194BC92259590EF780C842A1C09F481A1C`; `0x0F0F0F0F0F0F0F0F` `E010223EEDCD40F5B5ADC00D0E48F7BD987DCF7456229468B8EB09B1AB64337A`. This is evidence on one toolchain, not a frozen-lane or certified result. **Gates (non-certifying Linux, SDK 8.0.133, NOT the frozen lane):** W13.0 baseline 4,505 passed / 0 failed / 225 skipped; after W13.1 + review fixes 4,582 / 0 / 226; after W13.1c **4,606 passed / 0 failed / 226 skipped** (`bash tools/run-tests-local.sh --pr`, PASSED; Defensive AI 148 / 28, Decision Tree 161 / 4, Match Engine 977 / 17; the +1 skip is the env-gated identity probe, and the two `[Explicit]` descriptive cases are not counted). `tools/doc-consistency-check.py` PASS; `tools/recurring-defect-lint.py` at the f64729d baseline (123 errors).

**Not done / not verified:** the pinned Unity 6000.4.9f1 compile and EditMode validation; the frozen-lane (SDK 8.0.426 / CLR 8.0.32) six-seed full-match identity of the switch-off build against the W13.0 tip and the §10 football measurement (60 armed matches); calibration of the 2.0 m / 1.0 m stand-offs (un-calibrated `[GT]`, KD-W1). **`MarkMovementEnabled` stays default OFF; flipping it is a separate owner decision (OD-2) that follows §10, and the player-facing Formation / Duty controls stay blocked until then.** The F4231 kickoff test and the #543 `MatchEngineFormationDutyTests` re-run wait for #543 to merge.

**Known limitations (recorded, not fixed):** (1) tackle intents are computed before the trap and the invariants, so an agent demoted by Invariant 3 or 4 may still issue a tackle intent in that stride when armed (extension of the W13.0 L3 note); (2) *(withdrawn, final pass)* the `RotateVelocityToward` degenerate-velocity assert the marking rig tripped was a rig artefact — the teleported man's cached `Speed` / state was stale; with the rig corrected the whole suite runs strict and emits none (archived in `open-issues-resolved.md`); (3) **pace tier (ERR-008-028, amended twice):** the first W13.1c version applied the man's speed tier unconditionally and made a marker overshoot and orbit a 2.6–3.5 m/s man (peaks 8–10 m); it now applies only while the marker is slower than his man, which removes the overshoot but leaves an **uncorrected, phase-dependent lag** — corrected-rig peak marker-to-man gap, home / away, man accelerating at 2 m/s² for 60 strides, 2.0 m stand-off: 2.6 m/s 2.73 / 2.78 m, 3.5 m/s 2.73 / 2.78 m, 5.0 m/s 3.09 / 3.13 m (v1.43's table was taken on a contaminated rig); the plan's "≤ 3.0 m" is not met at 5.0 m/s, and those two cases pass with the gate reverted so they are regression coverage only; the tests assert goal-side from stride 2 and a gap below `MoveJogThreshold` (6.0 m), not the peaks; the earlier "mark lost at stride 54" was Invariant 3; (3a) **W13-F6 — BLOCKS THE FLIP:** the gate compares speed MAGNITUDES (not the along-run component) with no hysteresis, so the command flips WALK / JOG at any jog-band speed and trips Agent Movement's OscillationGuard (>6 transitions/s ⇒ 0.5 s lock): 2.6 m/s 32 / 59 flips, 4 lock entries, 23 locked strides; 3.5 m/s 37 flips, 3 locks, 15 locked strides; 5.0 m/s 13 flips, 0 locks (`Descriptive_RunnerEnvelope_PeaksCommandFlipsAndGuardLocks`, `[Explicit]`); (3b) **W13-F5 — BLOCKS THE FLIP:** a man running toward the defended goal at his goal-side marker collides with him and the marker is GROUNDED (speed 0.00) for 19 of 40 strides on the corrected rig (minimum gap 0.68 / 0.50 m, ends 6–10 m behind; `Descriptive_GoalwardRunner_MarkerStateAndContact`, `[Explicit]`; not only a rig artefact); (3c) **W13-F7 — BLOCKS THE FLIP:** the marker orbits a stationary man's mark point (constant 2.20 m/s, 0.01–0.86 m from the point over the last 15 of 60 strides; `Descriptive_StationaryMan_MarkerSettlingAndSeparation`, `[Explicit]`; predates W13.1c); (3d) **W13-F8 — BLOCKS FLIPPING WITH `TightMarking`:** the 1.0 m tight stand-off is at body contact — against a 2.6 m/s runner the marker sits 0.82–0.84 m away, level, and is not goal-side on 54 of 60 strides away / 1 of 60 home; against a stationary man 0.82–1.11 m, goal-side 12 / 15 home and 4 / 15 away; the static `TightMarking_UsesTheTightStandoff` test (composed target position) still passes; the tight runner cases are descriptive only; a constant / contact-aware floor / goal-side criterion change is a calibration / owner decision (KD-W1); **candidate real fix for F5–F7 (owner decision): an Agent Movement #2 arrival-braking / target-speed command, or a position term / latch in the gate (a new un-calibrated dial) — not invented here**; (4) a marker leaves his man for a loose ball in reach (descriptive: INTERCEPT 20 of 20 decisions, both teams); (5) the switch is config-level, engine-wide (both teams) and not serialized, so a restored engine must be re-armed (OD-11, locked by test); (6) per-team `MarkingScheme` is W13.2, not built.

**Remaining W13 follow-ups (not started):** **W13-F5** the goalward-runner collision (still GROUNDED 19 / 40 strides on the corrected rig, min gap 0.68 / 0.50 m, ends 6–10 m behind; diagnose in the engine with a free-running attacker; **blocks the default flip**); **W13-F6** the gate's WALK / JOG flapping and OscillationGuard locks at any jog-band speed (**blocks the default flip**); **W13-F7** the stationary-man orbit (**blocks the default flip**); **W13-F8** the 1.0 m `TightMarking` stand-off at body contact (**blocks flipping with `TightMarking`**; calibration / owner decision); the real fix for F5–F7 and the residual pace-tier lag is an Agent Movement #2 arrival-braking / target-speed command or a gate position term — an owner decision; **W13.2** per-team `MarkingScheme` (a #21 field and a world-schema bump after #543's v29); **W13-F1** `MarkTargetEntityId` (ERR for the #14 §7.2 / #21 §3.5 stage conflict); **F2** between-lines pickup (only if §10 shows residual exposure); **F4** trap step-up after the D4 unit fix — the plan defines no F3. Formation / Duty player controls stay blocked until the default flip (OD-2). The §3 retained-trace diagnosis is a hand-off to the #543 owner's agent and does not block code.

**Additional tracked follow-ups (November 12 review):** **[W13-F9](open-issues-resolved.md#w13-stale-tackle-after-demotion)** promotes the stale-request limitation above to an explicit default-flip blocker; attach fix/replay evidence to the existing ERR-014-010 record, not a duplicate ERR. **[W13-F10](open-issues-resolved.md#w13-mirror-asymmetry)** tracks unexplained home/away differences and blocks using the F8 probe data to set the tight-marking floor. Existing [F5](open-issues-resolved.md#w13-goalward-runner-collision), [F6](open-issues-resolved.md#w13-gate-flapping-guard-locks), [F7](open-issues-resolved.md#w13-stationary-man-orbit) and [F8](open-issues-resolved.md#w13-tight-standoff-body-contact) remain their owning issue records; movement planning links them instead of creating a parallel status register. See their dated review qualifications.


**Blockers fixed and default flipped ON — November 21, 2026 (branch `claude/laughing-knuth-rj7vec`; merged to main in PR #562, `2f513fbc`, November 23, 2026 — flip commit `35a8a7f`, F5–F10 commit `70aa11d`).**

- **F5 / F6 / F7** — `ERR-002-001` + `ERR-008-029`. A mark-point MOVE is now one Agent Movement #2 §3.5.3.1 *tracking*
  command: the point's velocity as feed-forward plus arrival braking within the controlled floor, extrapolated at
  60 Hz from the 10 Hz command (≤ 0.2 s). The W13.1c walk / jog tier is withdrawn. Corrected rig, both teams:
  - 0 command changes and 0 guard locks; was 32 / 59 flips and 4 locks at 2.6 m/s.
  - Peak gap 2.17 m at 2.6 / 3.5 / 5.0 m/s; was 2.73–3.13 m.
  - Goalward runner: 0 / 40 GROUNDED strides; was 19 / 40.
  - Stationary man: the marker settles at 0.00 m/s, 0.05 m from the point; he used to orbit at 2.20 m/s.

  A first 0.1 s staleness limit dropped the feed-forward on the sixth frame of every stride. That alone left 2–3
  guard locks per run; 0.2 s removed them.
- **F8** — `ERR-014-012`. The stand-off is floored at the two hitbox radii + 0.1 m. A tight marker is goal-side 15 / 15
  against a stationary man and on every stride against a 2.6 m/s runner; was 4 / 15 and 6 / 60 away.
- **F9** — `ERR-014-010` amendment 2. #14 Step 8a reconciles tackle requests with the final assignments. Not
  switch-gated.
- **F10** — explained. Mirror rounding was amplified by the flip and the orbit. Home and away are now
  stride-identical, except where bodies touch.

**November 23 follow-up.** Tight goalward contact is resolved. W13.2 activates per-team marking
schemes, and the six-seed frozen same-schema identity check passed. Distance tuning is deferred
under KD-W1. The current-schema §10 capture and descriptive pilots are tracked in the
[W13 follow-up validation](w13-follow-up-validation.md).

The former `[Explicit]` descriptions are now asserted regressions in `MatchEngineMarkingTests`.
`MarkMovementEnabled` defaults to **true** (OD-2).

**Flip measurement** ([evidence](evidence/w13-flip-measurement-20261121/README.md); descriptive, non-certifying Linux,
6 seeds × #434 C0–C9 × off / on; per-match means, off → on):

| Metric | Off | On |
|---|---|---|
| Goals, home | 6.37 | 5.27 |
| Goals, away | 4.90 | 4.13 |
| Shots | | +16 to +24% |
| Tackles missed | 10.7 | 24.8 |
| Tackle fouls | 0.53 | 1.12 |
| Grounded agent-ticks | | +55% |
| Guard-lock entries | | −21% |

#434 sensitivity (changed team's goals against C0):

| Case | Off | On |
|---|---|---|
| F433 home | ×2.70 | ×1.33 |
| F433 away | ×2.05 | ×0.87 |
| F4231 home | ×1.56 | ×2.10 |
| all-Attack home | ×2.89 | ×3.33 |

New finding [`w13-loose-ball-knockdowns`](open-issues.md#w13-loose-ball-knockdowns): collision knockdowns rise from
1,884 to 2,799 per match. Most happen with the ball loose, when both teams compose mark points.

**Still open (updated v1.58, December 14, 2026; source: [open issues](open-issues.md#w13-defender-marking)):**
- the [loose-ball knockdown finding](open-issues.md#w13-loose-ball-knockdowns), an owner decision;
- [general launch and walking acceleration under tracking](open-issues.md#agent-launch-walk-acceleration)
  (opened November 23 in the W13 review);
- stand-off calibration (KD-W1; after W9/W10 and the loose-ball marking decision);
- completion of the current-schema §10 capture;
- the #434 player-control blocker (not discharged).

*Closed since this list was first written:* the pinned Unity compile and EditMode run (PR #564's
receipt at `e6fe2224`); switch-off identity on the pinned runtime (November 23, six seeds); W13.2,
activated November 23 and merged in PR #564 (`2d89e45a`); the `ERR-002-001` DECELERATING-exit
amendment (PR #563, `4e3c9605`) and the 120-match post-#563 re-measurement (PR #566, `f829720a`).


---

## 3. Class B — wired but starved (gate-level dormancy)

Not found by this audit's method — carried here from measured evidence in `§5.Z.24` and
`close-chance-creation-design.md` because they belong on the same board and are, in effect, larger
dormancy than anything in Class A.

- **C1 — ✅ FIXED August 8, 2026 (`ERR-012-011`).** #12 committed `InPoss` on 9.5% of final-third
  samples (7.5% when re-measured at the fix, the corpus having moved under the -021/-022/-023
  shot-lane chain), because `PossessionOwnerEntityId >= 0` is false for the entire flight of every
  pass. Phase now classifies from TEAM possession — the on-ball carrier's team, else the intended
  receiver of a pass in flight — composed by the orchestrator over a new `_passInFlightReceiverId`
  latch (`SNAPSHOT_SCHEMA_VERSION` 19 → 20). No new `[GT]`: the latch expires by reusing
  `RunFirstTouch`'s own receding predicate.
  **This entry called C1 "probably the highest-value item in this document" and that claim was
  wrong — the pre-implementation council refuted it, and the correction outlives the fix.** The
  starvation is real, but the three consumers it was supposed to unblock cannot use what it
  delivers: `TacticalContext.HasAttackIntent` is written by the engine and **read by no production
  code anywhere**, so #15 is inert regardless of its gate; #13's `PressDirective.PrimaryTargetPosition`
  and `PressAssignment.TargetPosition` have **no consumer outside `pressing-ai`** (only the `Role`
  label reaches #14's hold-shape pool), so more-correct pressing still steers nobody; and the one
  large behavioural lever C1 does pull is #12's own `PullFactor` table, whose `InPoss` column is
  LESS advanced than `TransToAtk` for every attacking role (ST 0.60 vs 0.75, AM 0.50 vs 0.60) —
  so the fix was predicted to push the deepest composed slot FURTHER from goal, not nearer.
  C1's real value is that the phase label is now correct and the `InPoss` column becomes
  exercisable for the first time — a precondition for the calibration pass, not a creation fix.
  **The named creation lever remains C4.** Two new Class-A items fell out of this and are listed
  below.
  **The predicted cost is now QUANTIFIED (bisect, August 10, 2026; recorded August 17 —
  `close-chance-creation-design.md` §11).** Over 18 paired seeds × 90 minutes, C1's effect on the
  final-third dribble cosine is **−0.189 ± 0.038 (t = −5.05), 16 of 18 seeds down** — the shift
  arriving entirely at `e1480ee` and nowhere else along the chain, with the trees either side of it
  bit-identical on all 18. That is the "further from goal, not nearer" prediction above, measured.
  For contrast the -021/-022/-023 shot-lane chain — the suspect the Acceptance-3 row named — moves
  the same metric by **−0.027 ± 0.039 (t = −0.70, 8 up / 10 down)**, i.e. not at all directionally.
  **The historical close-chance failure was attributable to C1's mechanism, not to bound tuning.**
  That causal result still stands: the sweep predates W2 and explains the old regression, not today's
  absolute value. Exact September 20 retirement evidence now passes at meanCosine −0.038 /
  goalwardShare 0.496 with the original floors unchanged, and the owner has retired the held-red
  exception. A future trajectory-moving failure must be investigated anew rather than assumed to be
  either C1 recurrence or a reason to rebaseline.
- **C2 — #15's TRANSITION branch never republishes per-agent intents**, so `GetIntent` serves stale
  ones for the whole transition window.
- **C5 — `TacticalContext.HasAttackIntent` has no production consumer** (found at C1, Aug 8, 2026).
  The engine writes it every AI stride from `_attacking[t].GetIntent(i)`; nothing reads it. This is
  the SECOND lock on #15's door and the larger of the two — the phase gate was only the first.
  Class A by the audit's own definition; it was missed because the method counts *public methods
  with no caller*, and this is a *field with no reader*.
- **C6 — `GkHeadingWorldAdapter.ApplyKick` is not reachable from any test** (found at C1, Aug 8,
  2026). Headers and keeper parry/deflect/spill all strike the ball through it. Pure-function tests
  do not construct an engine; the `MatchEngineGkHeading*` tests and scenarios stop at *intent
  committed*; `GkRushTriggerTests` moves the keeper without a strike; and the only paths that
  plausibly reach it (`GkSaveDiagnosticTests`, `GkContactRateDiagnosticTests`) are env-gated and end
  in `Assert.Pass(…)`, so they cannot fail. There is no counter on that adapter and no seam that
  forces a contact frame. Not dormancy — reachability — but the same blind spot: nobody would notice
  if it stopped working.
- **C3 — `RunParameters.RunTriggerTick` is inert**, because run params are regenerated every
  heartbeat.
- **C7 — NO AGENT CAN RECEIVE A BALL OUT OF THE AIR, and 44% of final-third passes are aerial**
  (measured August 9, 2026; `close-chance-creation-design.md` §10.3). `RunFirstTouch` gate 2 and
  `RunLooseBallPickup` both refuse any ball whose centre height exceeds
  `FirstTouchConstants.GroundControlHeight` = `BallPhysicsConstants.Possession.ControlHeight` =
  **0.5 m**, on the stated grounds that "a higher ball is a Heading Mechanics (#10) event, not
  Stage 0". **CORRECTION (Aug 9, 2026, same day): the "heading is opt-in" half of this entry as
  first written was WRONG** — `EnableGkHeading` has been default-ON since July 27, 2026
  (`MatchEngine.cs:821` sets it unconditionally) and heading state is serialized in the v18
  snapshot block, so Phase 2 is largely done and the root `CLAUDE.md`'s "opt-in" wording is stale
  too. The measured consequence below is unaffected, because the real gap is sharper than
  "heading is off": a header **redirects** the ball and never grants possession, `HeadingMechanics`
  exposes no control/trap/chest entry point at all, and `TryCommitHeaderIntents` fires only for the
  single nearest outfield agent within **1.5 m**, once per airborne episode, always aimed at a fixed
  point (opponent goal X, pitch-width/2) and never at a team-mate. DT-emitted HEADER is deferred
  behind the 3-bit
  `ActionType` ordinal ceiling. **CORRECTION (Aug 10, 2026): the fixed-aim-point half of this entry
  named the symptom and mis-stated the mechanism.** The **value** was right; the fixed target was
  not the operative defect, because `TargetIntent` reached NO formula anywhere in the tree (see the
  new **W11** above) — the outgoing direction was pure specular reflection about
  `normalize(ballPosition − headCentre)`, so a header was a passive mirror and the player had no
  influence on direction at all, fixed point or otherwise. A defender clearing in his own box did
  not aim 90 m at the far goal; he headed the ball back the way it came. Fixed August 9, 2026 as
  `ERR-010-002`. The **"never at a team-mate" half stands and is still open** — it needs W9.
  **Measured consequence over 6 seeds × 90 min, 891 final-third
  passes: Lofted completes 1% (n=221), Cross completes 1% (n=171), against Ground 41% (n=441) and
  ThroughBall 28% (n=58).** Overall final-third completion 23%, interceptions 53%. An aerial
  delivery only becomes receivable after it lands and rolls, by which point the intended receiver
  is a mean of 19.0 m away. A cross is football's primary route into the penalty area and here it
  is a 1% pass. **This is the largest measured item in this backlog** and it is the head of
  `close-chance-creation-design.md` §10.4's corrected order. Its scope is the same
  `CollisionConsumer` AGENT_BALL duel fan-out + DT-emitted HEADER already carried as the open
  remainder of the #10/#11 engine integration — this entry supplies the measurement that ranks it.

- **C8 — The header commit has no head-height gate.** `MatchEngine.TryCommitHeaderIntents`
  (`MatchEngine.cs:3814+`) commits a header whenever the ball is loose and `bp.z >=
  HeaderTriggerMinBallHeightM` (**0.5 m**). But the header taker's head only occupies roughly
  **2.0–2.6 m** during the §3.2 eligibility window: apex = commit + `round(JUMP_PHASE_DURATION_MS *
  JUMP_APEX_FRACTION / FRAME_MS)` = +20 frames, window `[apex − 9, apex + 6]` from
  `MaxEarlyToleranceMs` 140 / `MaxLateToleranceMs` 90, and `JumpReachM` = `JUMP_REACH_BASE_M` 2.20 +
  attribute terms. A knee-high loose ball at 0.6 m therefore commits a header that cannot possibly
  connect.

  **Consequence:** `FailureCause.PositionedPoorly` is emitted whenever
  `HeadingEligibility.FindContactFrame` returns −1 **for any reason**, so it conflates "he was 4 m
  away horizontally" with "the ball was 1.8 m below his head" — and `positionedPoorly` is 97–99% of
  the 963 measured failed headers (`close-chance-creation-design.md` §10.6). Which of the two
  dominates has never been measured; **UNMEASURED**. It is cheaper than, and upstream of, the
  "attack the ball" mechanism the council refuted (note under §5 below) — and it cannot stall play,
  because it only ever REDUCES commits.

- **C9 — a #13 press-role holder is almost never within 3 m of the ball carrier** (found August 12,
  2026, by the W2 census, which was not looking for it). Measured over 3 seeds × 90 min, both defending
  teams: of ~310 episodes per team per match in which an outfielder came within 3 m of the carrier, the
  nearby man carried `PrimaryPress` or `CoverShadow` in **0.5** of them. #13's whole purpose is to send
  someone at the man on the ball. Either press roles are rarely assigned, or the designated presser
  never arrives — the census does not discriminate, and it should not be assumed to be either. **This is
  gate-level dormancy of exactly the class §1.1 says a static sweep cannot see**, and it was found by
  accident while measuring something else, which is the argument for building **W12** rather than
  trusting this list to be complete. Not a W2 defect and deliberately not fixed there.

- **C10 — `DefensiveAgentSnapshot.HasBall` is written and read by nothing.** The engine populates it
  every stride (`MatchEngine.cs:3348`) and `MarkAssigner` — the one consumer that would want it —
  contains **zero** ball references, so #14's mark assignment selects its target with no model of who
  has the ball. Same class as **C5** (`TacticalContext.HasAttackIntent`), in a second assembly, and
  missed by the v1.0 method for the same reason: the sweep counts methods with no caller, and this is a
  field with no reader.

- **C4 — #8 §3.1.3 cannot pass to a place, only to a player** — one PASS candidate per visible
  teammate at that teammate's *current* position. No pass into space, no through-ball to a run, no
  cross to an arriving header. A generator change, not a `[GT]`. **DEPRIORITIZED August 9, 2026:**
  `close-chance-creation-design.md` §7 item 1 called this "the real bound"; §10 retracts that
  ranking. C7 above and the box-geometry bound (§10.2) both sit ahead of it, and C7 makes landing
  C4 first actively harmful — the engine already plays 171 crosses per corpus into space at a 1%
  completion rate, so a candidate type that plays *more* balls into space adds to that bucket.
  Note also that its executor-side half is **not** missing: `PassExecutor` Path A
  (`ResolveSpaceTargetedAimPoint`) is fully implemented and merely has no producer.

---

## 4. Class C — small, lifecycle, or non-defects

Recorded so a later sweep does not re-litigate them.

| Surface | Assessment |
|---|---|
| `HeadingMechanics.CancelIntent` | No interrupt path exists. Becomes load-bearing when W2 lands (a tackle should cancel a header). |
| `RecognitionLatencyTracker.RemoveEntity` | Per-pair state is never reclaimed on expiry or substitution. Bounded arrays, so a leak in accuracy, not memory. Low. |
| `ShoulderCheckScheduler.ClearBlindSideState` | Window-close cleanup never runs. Same class as above. Low. |
| `AttackingAITick.GetSnapshot` | Observation accessor. Not a gap. |
| `CoverShadowCurve.ComputeCurveEffectiveness` | Telemetry-only. Not a gap. |
| `DecisionTree.SetMatchSeed` | **Not a defect** — the seed is supplied at construction (`MatchEngine.cs:829`). Redundant setter; delete or leave. |
| `BallCollision.ApplyGoalPostCollision`, most of `BallPhysicsCore` / `AgentLocomotion` / `PassTargetResolver` | Internal helpers driven by their own assembly's orchestrator. Correctly wired. **CORRECTION (Aug 9, 2026): this row is wrong for `PassTargetResolver.ResolveSpaceTargetedAimPoint`**, which `ResolveAimPoint` reaches only when `TargetAgentId == -1`, and no producer in `src/` ever sets that. It is dormant Class-A, not a correctly-wired helper; it acquires its first producer if C4 lands. The v1.0 sweep counted methods with no caller and missed it because the method *has* a caller — on a branch nothing can take. |
| `HeadingEligibility.cs:54-56`'s "must have left the ground" gate | Reads `CurrentState != AgentMovementState.GROUNDED && != STUMBLING` as "the agent is airborne", but `agent-movement/AgentMovementState.cs:14-36` defines `GROUNDED` as **"Agent knocked down. Full recovery required"** — not "on the ground". A standing, upright, running player already satisfies the gate, so it is effectively a no-op: there is no aerial/jump agent state in `#2` at all, and `AgentState.Position` is 2-D — the entire jump is synthetic head-Z inside `HeadingMechanics`. Assessment: a cross-spec semantic collision (#2 defines the term, #10 misreads it), not a wiring gap. A separate ERR candidate against #10; deliberately **not** folded into `ERR-010-002`. Changes what any future header-contact fix is a fix *of*. |

---

## 5. Proposed sequence

**Current landing coordination:** [roadmap §5.1](path-to-playable-roadmap.md#51-current-implementation-lanes-and-decision-register--october-9-2026)
owns parallel lanes, the one-host queue and decisions. The table below retains historical wiring
order and evidence; its old W2 activation/KD-7a notes are dated records, not current blockers.
Current engine path is pre-B freeze → B/A→B evidence → C/B→C evidence, then included fidelity
landings. PM-2 keeps the current quick-sim constants and discloses the engine/quick-sim scale
mismatch (D-17) and the shape limitation (D-09); there is no refit before PM-2. The governed
calibration and refit belong to the depth phase (v1.57). #441 precedes W9; W10 also waits for
the #7/#8/#11 reaction contract corrections. Substitutions are a census-dependent edge, and
the #3 field documentation correction has no blocking consumer. The PM-2 anchor decision can
select a subset of later fidelity work; final complete-engine calibration still obeys KD-W1.

Each item is *wire + fix whatever the wiring surfaces*. Measurement and instruments are encouraged
throughout; `[GT]` landings are frozen per KD-W1 until the final pass.

| Order | Item | Rationale |
|---|---|---|
| 1 | ~~**W1** keeper rush trigger~~ ✅ **WIRED Aug 4, 2026; MEASURED Aug 12** | Whole subsystem existed; a trigger-condition problem. Surfaced `ERR-011-010` + `ERR-011-009`. **Its owed measurement is discharged** — 23–46 rush intents per match against a pre-W1 baseline of exactly 0 by construction, keepers 9.1–14.1 m off their line, no `ERR-011-009` re-stall (`gk-rush-trigger-design.md` §6). The CONVERSION effect §6 was ultimately for is still unmeasured. |
| 2 | ~~**C1** the `InPoss` gate~~ ✅ **FIXED Aug 8, 2026** (`ERR-012-011`) | Cheap, and the phase label was simply wrong. But the "unblocks #13/#14/#15" rationale was refuted before implementation — see the C1 entry: two of the three consumers are inert for reasons the gate does not touch. Re-measurement is the deliverable, not a creation gain. |
| 3 | ~~**W2** tackles~~ ✅ **WIRED Aug 12, 2026** | **Four**-link chain, not three. Measured before building: the gate supplied ~4× football's tackle rate, so this was a RESOLUTION problem, not a producer one. Governance question resolved by `ERR-014-006`: new #14 §3.6.5 takes the outcome model back on the W1 precedent, a four-outcome (`MISSED`/`BALL_WON`/`BALL_LOOSE`/`FOUL`) abstract attribute duel, ten new `[GT]` un-calibrated per KD-W1. Surfaced **C9**, **C10**. **GATE PASSED for W2 (August 12, 2026):** whole-tree build 0 errors / 0 warnings, quarantine empty, 32 suites; `MatchEngine.Tests` **461 passed / 1 failed / 11 skipped** (38 m 2 s). The single failure is `sim_match_engine_close_chance`, the inherited owner-held-red predicate that also fails at the pre-change baseline `4b9271c` — so the branch is at its baseline red state and W2 adds no new failure. Baseline was 451/1/10; the +10 passed are W2 locks and the +1 skipped is the env-gated census instrument. — see the W2 entry above. |

| 4 | ~~**W4** keeper perception~~ ✅ **WIRED Sep 13, 2026** (PR #403) | Live all-body LOS now gates DT `SAVE` without contaminating the W1 raw-`SaveArmed` rush veto; real body deflections restart reaction timing in the same Resolve call through a dedicated non-shot seam. No new serialized state or event ABI. W12 subsequently landed as sequence row 5. |
| 5 | ~~**W12** gate-firing instrument~~ ✅ **LANDED Sep 14, 2026** (PR #410) | Pre-#398 runtime census + separate unread-serialized-field sweep are recorded; the pass feed is dark before W5 by measurement, not inference. |
| 6 | ~~**W5**~~ / ~~**W7**~~ / ~~**W6**~~ ✅ **WIRED Sep 15, 2026** | W5/W7 are landed and W6 now gives open-play possession a physical Controlled carrier/attachment/release path. W6 itself did not arm W2. The separately pre-registered P-W6-1 run and same-head/same-seed disarmed control are complete and clear the historical stall blocker; only the separate production activation change remains before the post-W2 calibration pass. |
| 7 | **W3** + AGENT_BALL fan-out — **WIRED BUT DORMANT** | PR #439 is landed; do not rebuild the fan-out. #441 owns Head-contact reachability before W9. The latest record is [#441 §6.12](header-reachability-441-counters.md#612-contact-regression-and-live-play-measurement--december-8-2026) (December 8, 2026): the pinned-host Unity census at PR #577's head `657de028` (December 8, before its merge as `78445940`; the merge differs from that head only under `docs/`, with `src/` and `tools/` identical) played six matches and recorded four attempts committed at a horizontal distance beyond `HeaderTriggerRangeM`, two of which became prepared contacts and then executed headers (seeds `0x0000000000000001` and `0x0000000099887766`). #441 stays open on aerial positioning and contest frequency. The November 20 [post-C rerun](header-reachability-441-counters.md#67-current-main-rerun--november-20-2026) is historical. |
| 8 | **W8 B → C** ✅ **LANDED**, then **W9**, **W10** | B landed in PR #511. W8 C landed November 6 in PR #542, with the law change and paired B→C measurement complete. See the [roadmap §5.1](path-to-playable-roadmap.md) for the remaining W9/W10 gates and the [W8 C results](w8-c-implementation-results.md) for the measurement. |
| 9 | **W13** defender-marking wiring — **W13.0 / W13.1 / W13.1c MERGED (PR #545 `c7ec1131`; PR #547 `d290d844`); blockers F5–F10 fixed and the default flipped ON, merged in PR #562 (`2f513fbc`, November 23, 2026); W13.2 per-team schemes merged in PR #564 (`2d89e45a`); follow-ups PR #563 (`4e3c9605`) and PR #566 (`f829720a`) merged** | It is a behaviour-changing landing outside any open A→B / B→C window: W8 C has landed. The flip measurement is retained. The pinned-host check closed with PR #564's receipt, and the pinned runtime reproduced switch-off identity on November 23 ([evidence](evidence/w13-follow-ups-20261123/README.md)). Still open (v1.58): the loose-ball knockdown owner decision (`w13-loose-ball-knockdowns`), general launch and walking acceleration (`agent-launch-walk-acceleration`), stand-off calibration (KD-W1), completion of the current-schema §10 capture, and the #434 player-control blocker. |
| — | **then, in the depth phase,** governed calibration and quick-sim recapture/refit | Complete-engine calibration stays under KD-W1. **Not on the PM-2 path (D-17, v1.57):** the PM-2 A4a check failed on November 24, 2026; PM-2 keeps the current quick-sim constants and discloses the scale mismatch (D-17) and the shape limitation (D-09). The single governed recapture/refit and lock is a depth-phase item ([roadmap §5.1a](path-to-playable-roadmap.md#51a-working-sequence-to-early-access--november-2-2026)). |
> **W2's ARMING gates two separate held decisions, and is itself blocked by a third, un-isolated
> finding — recorded August 17, 2026 with the owner's decision pass, corrected same-day (L11).** This
> is a sequencing fact, not a new item, and it belongs in the sequence table's line of sight. The first
> two wait ON arming; the third is the reason arming has not happened, so it does not belong beside
> them as a third thing arming gates:
>
> 1. **Foul/card calibration** — held since August 15; today's 35.0 fouls / 5.0 yellows / 1.00 reds per
>    90 measure a pre-tackle contact stream (`foul-discipline-balance-design.md` §7 item 3 — renumbered from `2a` at that file's v1.2, `2a.` not being a valid ordered-list marker). Since #44,
>    the suspension rate is derived from that number.
> 2. **KD-7a, the round-resolution successor distribution** — `league-bootstrap-design.md` S7 condition
>    4 requires a **post-arming** capture, because the second moment of scorelines is exactly the
>    statistic tackle wiring moves. Held August 17; neither adopted nor rejected.
>
> **The historical arming blocker is now cleared under P-W6-1.** Before W6, arming at the intended
> 1.0 m radius collapsed one governed seed to 0.369. Against exact post-W6 head `e4335f7f`, the same
> measurement-only arm produces 0.983/0.983 and 0.985/0.985 by seed, all above the unchanged `> 0.70`
> predicate. That evidence clears the known stall blocker; it does not itself calibrate the live tackle
> population or the ten un-calibrated tackle-outcome `[GT]`s.
>
> Read together, W4 → W12 → W6 → P-W6-1 is complete. Before production activation, retain a like-for-like
> post-W6 disarmed control on the same head/seeds, then land activation as a separate reviewed change.
> The already-recorded sequence remains **arm W2 first, then calibrate fouls/cards once**.

C2/C3/C4 are folded into whichever item touches their assembly; C4 in particular is the recorded
next lever on close-chance creation and is large enough to want its own pass.

**Note (2026-08-09).** `close-chance-creation-design.md`'s "attack the ball"
ranking has now been withdrawn, re-ranked, and withdrawn again, and this note tracks the full
sequence so the two documents cannot drift out of sync a third time:

1. **§10.7 — withdrawn.** The pre-implementation council convened for `ERR-010-002`
   (`advisor-integrity` + `advisor-evidence`) refuted §10.6's candidate ordering, which had ranked
   "attack the ball — move a player to a ball's predicted arrival point" as the first lever: the
   ranking rested on a proximity census that is an instrument artifact (ball-to-agent distance
   measured ground-inclusive against an episode gate that guarantees > 0.5 m, so the near buckets were
   structurally unreachable and the published 0% was the instrument reporting its own gate — full
   derivation in §10.7). **C8** above and the vertical half of `HeadingEligibility.FindContactFrame`'s
   frozen head-height sweep were recorded as the two cheaper, upstream candidates ahead of it.
2. **§10.8 — re-ranked to first.** A corrected instrument (Report C5b, v1.4), asked the same 3-D
   question without the height-floor artifact, reached the same 0%-within-contact-distance conclusion
   by a sound route, and §10.8 re-ranked "attack the ball" first on that corrected evidence. This
   landing was **not** back-propagated into this backlog at the time, which is what let the two
   documents disagree.
3. **§10.10 — withdrawn again, and this time on a report that was already in hand.** Report C5d — the
   cross landing-point census, measured in §10.8's own run and not read until §10.10 — found an
   attacker within 5 m of a cross's landing point in ~96–99% of episodes, the opposite of §10.8's
   headline. §10.8's Series 1 was built on 1,081 pooled episodes against only 392 aerial final-third
   passes, a bimodal distribution masked by its mean. §10.10 also finds the mechanism §10.8 proposed
   to build already exists and is live at `OptionGenerator.cs:822`
   `GenerateInterceptCandidate` (#8 §3.1.9 INTERCEPT) — so the §10.6/§10.8 claim that nothing moves a
   player toward the ball's arrival point is **false**; what is true is narrower (Z-blind perception,
   a 1.5 s horizon frozen under KD-W1, and no instrument measuring whether INTERCEPT is ever
   generated or selected). **C5d's 31 m mean landing distance (30.8 m home / 32.2 m away) points at
   C4 — the delivery, not pursuit:** the penalty area is 16.5 m deep, and crosses are landing at
   roughly twice that from goal with an attacker already there, which is exactly the shape of "#8
   cannot pass to a place" rather than "nobody chases the ball". No new lever is ranked in §10.10;
   the ranking stands **withdrawn**, matching this backlog's own C7/C8 ordering below, which never
   adopted §10.8's re-ranking in the first place.

**Standing rule, so this cannot drift again:** this backlog's own item ordering (§5 table below) is
authoritative for wire-order, and any change to the "attack the ball" ranking in
`close-chance-creation-design.md` must be reflected in this note **in the same commit** that changes
it there. See `close-chance-creation-design.md` §10.10 for the C5d measurement and its VERSION
HISTORY v2.1 entry for the record of this update.

---

## 6. What this changes elsewhere

- **`CLAUDE.md`** — KD-W1 (the `[GT]` freeze) needs to sit beside the match-realism-pass entry, or
  it will be forgotten.
- **`.claude/skills/match-realism-pass`** — currently encodes measure → localize → ladder → land.
  The ladder step is premature for any target whose subsystem is unwired. Needs a gate at the top:
  *is the subsystem this touches fully wired? If not, this is a wiring task, not a realism pass.*
- **OPEN ISSUES** — W3/W9/W10 restate items already filed under the GK/Heading entry; W6 restates
  §5.Z.23 item (c); C1–C4 restate §5.Z.24's remainder. They are consolidated here rather than
  re-filed. The §5.Z.23 `pointQuality` owner decision is **parked**, not resolved — and the parking
  condition is the close-range **conversion** comparison on identical seeds that
  `gk-rush-trigger-design.md` §6 still owes (owner decision ratified August 17, 2026, KD-CC6a),
  NOT W1's landing or its rush anatomy: W1 landed August 4 and its anatomy WAS measured
  August 12, 2026, but the §4 ladder's refusal was measured against a keeper who never left his
  line, so re-deciding before the conversion pair exists risks paying for a fix to a problem that
  has already changed shape. *(Corrected August 18, 2026, reviewed finding H-B — as written at 1.0
  this read, present-tense, "W1 changes the contact geometry that decision turns on … a problem
  about to change shape", which published an already-satisfied release condition.)*

---

## Version History

| Version | Date | Author | Notes |
|---|---|---|---|
| 1.58 | 2026-12-14 | — | W13 merge-commit audit against main `d59866c`, documentation only: W13 heading, branch-dated subsection markers and sequence row 9 cite PR #545 `c7ec1131`, #547 `d290d844`, #562 `2f513fbc`, #564 `2d89e45a`, #563 `4e3c9605`, #566 `f829720a`, and the W13.0 review fixes `fd73de7` via #547; W13 open list adds the launch/walking acceleration entry and the loose-ball owner decision; W3 and row 7 point at #441 §6.12 (PR #577 `78445940`) and state the census condition and timing; PR #543 merge `75485fc` annotated. No wiring, spec or `[GT]` change. |
| 1.57 | 2026-12-12 | — | Status sync to main `7463566`, documentation only: W13 switch merged (PR #562) and pinned-host check closed (PR #564); W13 sequence row and §2 open list made current (W13.2 merged); §5 calibration taken off the PM-2 path per D-17; #441 repairs PR #574 / #577 recorded, #441 open; W9's three gates restated; E5 re-baseline dated. No wiring or `[GT]` change. |
| 1.56 | 2026-11-21 | — | W13 blockers F5–F10 fixed (`ERR-002-001`, `ERR-008-029`, `ERR-014-010` amendment 2, `ERR-014-012`); `MarkMovementEnabled` default flipped to true; 120-match flip measurement recorded; open-issue links repointed to the archive; sequence row 9 updated. |
| 1.55 | 2026-11-20 | — | ERR-010-005 review P2: KD-7 latch cleared only on possession, landing or leaving range; physical-identity wording narrowed. Census unchanged. |
| 1.54 | 2026-11-20 | — | ERR-010-005 (#441): header trigger skips an agent the ball is moving away from; commits 1,765 → 142, executed still 0. W3 status unchanged. |
| 1.53 | 2026-11-20 | — | Record W8 C and its paired measurement as complete in sequence row 8. Join the October #441 note into one quote. |
| 1.52 | 2026-11-20 | — | Point W3 and the landing sequence at the post-C #441 result in §6.7, with the October result retained as historical evidence. #441 remains a W9 prerequisite. |
| 1.51 | 2026-11-19 | — | Status sync: #434 (PR #543), W13.1/W13.1c (PR #547) and #440 A′ (PRs #544, #549) recorded as merged; W13 heading updated. Documentation only. |
| 1.50 | 2026-11-18 | — | #440 A′: D1 six-seed characterization (0/29 same-frame regains; regain mostly deferred, reported not gated) and pinned-host Unity pass recorded. |
| 1.49 | 2026-11-18 | — | #440 A′ implemented (ERR-014-011): geometry knock + same-frame carrier fence; correctness tests; characterization and Unity pending. |
| 1.48 | 2026-11-18 | — | #440 D1: cut to A′ (geometry knock + one-frame fence, correctness acceptance); Stage B experiment and caps withdrawn. PR #544 merged with main; branch-local #440 v1.41–v1.44 rows kept. No code. |
| 1.47 | 2026-11-16 | — | Merge main `3871c9ac` into W13: both histories kept; W13's v1.41–v1.46 rows are branch-local W13. No status or design change. |
| 1.46 (branch-local W13) | 2026-11-13 | — | W13 landing checks: W13.0 status corrected to merged (PR #545); switch-off full-match neutrality vs main (non-certifying) and pinned Unity host receipt at `6491de79` recorded. No design change. |
| 1.45 (branch-local W13) | 2026-11-12 | — | Promote the stale-request limitation to F9 under ERR-014-010; track unresolved mirror asymmetry as F10 and hold tight-floor calibration; qualify F5/F6 evidence without changing gameplay. |
| 1.44 (branch-local W13) | 2026-11-12 | — | **W13.1c final pass (documentation, tests, one read-only test seam; no production behaviour change, no new constant):** corrected-rig re-measurement (peaks 2.73 / 2.78, 2.73 / 2.78, 3.09 / 3.13 m; "uncorrected, phase-dependent lag"); follow-ups W13-F5 (re-stated), **W13-F6 / F7 / F8** added, F5–F8 each block the default flip (OD-2); degenerate-velocity assert withdrawn as a rig artefact; candidate real fix recorded as an owner decision; six-seed probe digests unchanged. |
| 1.43 (branch-local W13) | 2026-11-12 | — | **W13.1c review (High) — `ERR-008-028` amended:** the unconditional speed tier overshot / orbited jog-band men; now only while the marker is slower than his man (overshoot removed, lag up to 4.39 m remains, plan 3.0 m not met for home runs, asserted bound `MoveJogThreshold` 6.0 m + goal-side). Goalward-runner collision (marker GROUNDED) recorded as W13-F5 and an open issue, blocking the flip; JogEnter-boundary no-hysteresis, the stride-54 cause (Invariant 3) and the asserted bounds recorded. |
| 1.42 (branch-local W13) | 2026-11-12 | — | **W13.1 and W13.1c landed on branch `claude/great-sagan-rpcmhp`, unmerged; the wiring ships switched OFF** (`ERR-014-010`, `ERR-008-027`, `ERR-021-010`, `ERR-008-028`). Six-seed switch-off digests at frame 18,000 equal the W13.0 tip (non-certifying Linux). Follow-ups W13.2 / F1 / F2 / F4 open; frozen-lane identity, §10, Unity compile, calibration and the flip pending. Known limitations and the degenerate-velocity assert recorded. |
| 1.46 | 2026-11-10 | — | #543 owner review: per-team headline, player-control blocker, scoped allocation coverage/raw requests; diagnosis held for Opus, owner Unity pending. |
| 1.45 | 2026-11-10 | — | #434 implemented/measured: 90 primary matches, exact default identity, full Linux gate pass; pinned Unity and normal owner review pending. |
| 1.41 (branch-local W13) | 2026-11-10 | — | **W13 opened (cross-references C10); W13.0 landed on branch `claude/great-sagan-rpcmhp`, unmerged** (`ERR-014-008` / `ERR-014-009`); W13.1 not started. Review L3 (intents computed before the demotion invariants) and the L7 shifts to measure recorded; every pre-fix measurement is confounded for the away team. Linux gate only; frozen-lane and pinned-Unity validation pending. |
| 1.44 (branch-local #440) | 2026-11-10 | — | Owner accepts f+60/12 seeds/48 runs/30 pooled complete windows/50% team warning and review after a pass; design v1.5 freezes reproducible seeds. C/caps/policy/parameter/run freeze still pending; no code/capture. |
| 1.43 (branch-local #440) | 2026-11-10 | — | Branch-local #440 proposed protocol: extended carrier window, pooled-only gates, censored first-regain reports; no new code/capture or approval. |
| 1.42 (branch-local #440) | 2026-11-10 | — | Branch-local #440 design v1.3: bounded C proposal, conditional save/off-tick fence audit; D fallback only, owner stop before Stage B. |
| 1.41 (branch-local #440) | 2026-11-10 | — | Branch-local #440 Stage A census complete; observer neutrality, 37 immediate re-picks, local gate pass. No gameplay fix; owner mechanism/parameter/policy and Unity pending. |
| 1.44 | 2026-11-09 | — | #434 P1–P4 and slot limitation accepted in-session; runtime/spec/tests authored, full validation/capture pending. No #440 change. |
| 1.43 | 2026-11-09 | — | #434 preflight v1.2: new formation-translation work correctly identified, conditional base reuse, C0–C9 matrix, explicit budget and stop-versus-characterization distinction. Decisions remain pending; no gameplay change. |
| 1.42 | 2026-11-09 | — | #434 preflight v1.1: eight-read inventory, full slot-risk disclosure, non-default characterization, encoding alternatives, initialization/client/provenance corrections and prior-commit CI receipts. Gameplay decisions remain pending. |
| 1.41 | 2026-11-09 | — | Records owner-approved kickoff-only #434 scope and documentation-only preflight. Kickoff boundary, mixed requests, v29 encoding and comparison contract are proposals awaiting owner decisions. No gameplay implementation or #440 change. |
| 1.40 | 2026-10-20 | — | Local #441 candidate: corrected six-seed arrival census and bounded witness classification linked to the preserved package. No selectable witness under the existing 10 Hz/first-eligible-start contract on observed trajectories; delayed take-off remains a possible #10 timing-contract change without composed contact proof. Initial zero withdrawn; #441/W9 open. Develop independently of C, land after its measurement. D-05 and D-07 landed status unchanged. |
| 1.39 | 2026-10-18 | — | D-07 option A landed in PR #515 (merge 1a3b4271); removed from the still-open list; six-seed census 0 D-07 free kicks; keeper-avoidance residual tracked in open-issues. C and calibration remain separate. |
| 1.38 | 2026-10-18 | — | W8 B / own-release implementation landed in #511; final-head CI/host met, post-law baseline adopted; exact touch/team follow-up required in both B→C arms. C/D-07 and calibration remain separate. |
| 1.37 | 2026-10-15 | — | W8 B local branch wiring and evidence pointer recorded; governing final-head Unity validation, C law correction and LongKick trajectory follow-up remain open. |
| 1.36 | 2026-10-11 | — | First #441 result recorded (run `38104571610`, PR #497 head `0eb36aa8`): 1,861 commits → 0 executed; timing-valid trajectory-head counterfactual 0/1,841, so not a #10 realization problem; commits fire on low rising balls already passing the agent (opportunity problem at the commit trigger). #441 stays open; no behavior, `[GT]`, schema or RNG change. |
| 1.35 | 2026-10-10 | — | #441 observation-only counters landed (`HeadingMechanics` v1.10 observer, `HeaderReachabilityDiagnosticTests` v1.0, `header-reachability` instrument, definitions in `header-reachability-441-counters.md` v0.1). No run yet; no behavior, `[GT]`, schema or RNG change. |
| 1.34 | 2026-10-10 | — | Records owner decisions D-03 (Recovering stays ineligible), D-04 (tackle-foul cooldown bypass retained) and D-05 (#440 and a re-authored, split #434 included after B→C; #434 formation/Duty in PM-2 scope). No pre-B behavior change; no `[GT]` or code change. |
| 1.33 | 2026-10-09 | — | Synchronizes W8 substrate/compile and W3 reachability status; points current parallel ordering to roadmap §5.1, with single-host queue, census-dependent substitution edge, landing-order schemas, W10 contract gates and selected PM-2 quick-sim anchor. KD-W1 and pending decisions unchanged. |
| 1.32 | 2026-09-25 | — | **W8 decision-gate investigation.** Adds the pointer to `w8-goalkeeper-distribution-decision.md` and records that W8 first needs an explicit current-vs-legacy Laws edition decision (current IFAB Law 12 is eight seconds + opponent corner kick, not six-second forced release) and has four unresolved pre-preregistration contract groups: hand-only Law-12 authority versus the broader engine stall guard; producer/RNG policy versus the DT ordinal-8 ceiling; FR-GK-043/F-05 forced-release/receiver-validation defects; #11 §3.8.3–§3.8.4's phantom `PassIntent` / `ConsumePassIntent` / `DeliveryKind` contract; and a missing faithful Pass Mechanics executor/pass-registration seam behind the currently event-only #11 distribution path. No gameplay, approved-spec, schema, RNG or `[GT]` change. |
| 1.31 | 2026-09-25 | — | **PR #439 evidence-ref post-delete reconciliation.** Records the successful 16-ref atomic deletion and the final green `main` CI run `36080899633`, corrects the durable-evidence pointer to the 15-row cited-run ledger, and keeps deleted branch names as provenance backed by `pr439-ref-archive/`. No gameplay, spec, schema, RNG or `[GT]` change. |
| 1.28 | 2026-09-23 | — | **W3 landing close-out (PR #439).** W3 row heading now reads landed via PR #439 (classification unchanged: wired but dormant, #441 owns Head reachability). Records #443 merge `6876c5c1…`, the non-rebase merge of `main` into #439 (`9668643c…`, via PR #444), review-closure gameplay fixes ERR-010-004 / ERR-011-014, the corpus rerun `35925236129` at `bab4cd41…` that reproduces `35814050060` exactly (264/264 counters), and the W2 reproduction `Won=3 Loose=12 Foul=2 Missed=73 dispossessions=3`. Repairs the 1.27/1.26 table rows, which were joined on one line by a literal `\n`. No gameplay `[GT]` change. |
| 1.27 | 2026-09-23 | — | **Owner classification recorded: W3 wired but dormant.** #441 is the named Head-reachability owner. Corrected W3 production counters to the raw-log-verified 215,083 fan-out / 1,297 eligibility / 1,164 Hand participants-resolutions / 753 claims and linked #441's 1,811 commits → 18 predicted → 0 prepared/0 executed localization. No gameplay or `[GT]` change. |
| 1.26 | 2026-09-23 | — | **W3 result-bearing status correction.** PR #439 production fan-out/keeper-claim plumbing executes, but run 35814050060 at `f40f085…` reached 1,164 single-keeper Hand-contact resolutions and zero contested Hand-vs-Head production arbitrations. Contested arbitration remains composed-test-proven; headerContacts is zero both pre/post; the keeper-claim counter has no common baseline. W3 classification remains an explicit owner decision rather than being silently marked complete. |
| 1.25 | 2026-09-22 | — | **Frozen #435 source-complete post-W2 characterization recorded.** Run 35765635130/job 106874328764 pinned exact landed main c56e5e1a: 50 fouls (8.33/90), 5 cautions (0.83/90), 1 total dismissal (0.167/90), source split 42 collision + 8 tackle, 42 priced-identity checks/0 mismatches. Both tackle/cooldown counters were zero but are explicitly non-dispositive; owner bypass-semantics decision remains open. Durable evidence + fail-closed parser added; no GT/calibration change. W3/W8/W9/W10 and #435 invalidation/rerun obligations unchanged. |
| 1.24 | 2026-09-21 | — | **Foul/card + W3/W9 preregistration frozen before results.** New `foul-card-w3-w9-preregistration.md` fixes the six-full-match corpus, source-complete live discipline accounting, W3/W9 before/after evidence and invalidation/remeasurement rules. No result observed, no `[GT]` moved, no KD-W1 exception; final calibration still follows the remaining Class-A wiring. |
| 1.23 | 2026-09-20 | — | **Owner retires the close-chance held-red exception.** Exact retirement evidence run `35344056248` passes at meanCosine −0.038 / goalwardShare 0.496 against unchanged floors −0.16 / 0.42. The test returns to the ordinary sweep; no seed, predicate, bound, `[GT]`, W2 behavior, or calibration changes. Historical C1/W6 attribution remains evidence, while future trajectory-moving failures are treated as fresh sensitivity. |
| 1.22 | 2026-09-20 | — | **Post-#416 W2 six-seed revalidation closeout.** Frozen six-seed production and disarmed-control evidence is now durable; all production seeds clear the preregistered stall/non-vacuity checks, but the healthy disarmed arm prevents an efficacy claim. Production activation remains unchanged; tackle-outcome/cooldown `[GT]`s, T-DA-DET-005, and foul/card calibration remain separate. |
| 1.21 | 2026-09-16 | — | **W2 production activation.** Shipping fallback `0` → `LooseBallPickupRadiusM`; production contract `> 0` / `<= reclaim radius` is fail-loud; shipping-default composed locks replace the disabled-default posture. Outcome `[GT]`s/cooldown unchanged; foul/card calibration remains separate; no T-DA-DET-005 credit. |
| 1.20 | 2026-09-16 | — | **Post-W6 paired-control closeout.** Same-head/same-seed run `35096793576` validates armed `0.983/0.983`, `0.985/0.985` with clean exits against a disarmed negative control `0.530/0.530`, `0.979/0.979` with expected non-zero exits; exact artifacts and hashes are archived under `docs/tracking/evidence/w2/`. Production W2 remains disabled pending the separate activation change; ten tackle-outcome `[GT]`s remain uncalibrated; T-DA-DET-005 remains inactive. |
| 1.19 | 2026-09-15 | — | **Post-W6 P-W6-1 stall blocker cleared; W2 still ships disabled.** Exact W6 head `e4335f7f` with measurement-only 1.0 m arming yields per-seed mirrored shares `0.983/0.983` and `0.985/0.985`, all above unchanged `> 0.70`; the pre-W6 same-radius comparison was `0.369/0.963`. Production activation is deliberately separate and awaits the like-for-like post-W6 disarmed control. The foul/card sequence remains arm first, calibrate once. |
| 1.18 | 2026-09-15 | — | **W6 WIRED (PR #412).** Genuine open-play possession now produces physical `BallStateType.Controlled`, follows the carrier, and releases explicitly; restart pseudo-possession remains stationary. Keeper-held goal-plane carry defect closed at the central attachment seam with two-plane regression coverage. Recovered tackle-cooldown P2 closed. Four Class-A items remain: W3, W8–W10. W2 remains shipping-disabled pending the pre-registered post-W6 measurement; owner-held close-chance RED unchanged. |
| 1.17 | 2026-09-14 | — | **W12 post-#398 evidence repaired and closed.** Exact retained Actions archives plus a mechanical reconciliation checker replace the bad transcription; matched gate outcomes and scorelines are unchanged while the W5 pass feed and BACKWARD_PASS are live. W5 stale “ring permanently empty” consequence corrected in place. W6 post-wire measurement pre-registered on normalized exit shares/falsifiers; PR #412 tackle-cooldown P2 explicitly separated from Pressing AI `Cooldown`. W6 remains next. |
| 1.16 | 2026-09-14 | — | **W12 LANDED (PR #410) and PR #398 reconciled onto that mainline.** W12 records the pre-#398 gate-firing baseline plus the separate unread-serialized-field sweep; the pre-#398 #13 pass feed is zero by measurement. W5/W7 remain merge-gated on the post-#398 W12 comparison. Sequence advances to W6 after that comparison passes; remaining Class-A items are W3, W6, W8–W10. |
| 1.15 | 2026-09-13 | — | **W4 WIRED (PR #403).** DT `SAVE` availability is now raw `SaveArmed` plus current-frame all-body physical LOS through `KeeperPerceptionGate`; the W1 rush exclusion intentionally remains raw `SaveArmed`, correcting v1.14 constraint 3 from a too-broad one-predicate rule to the actual shared-geometry invariant. Collision System surfaces only actually-applied AGENT_BALL flight changes as transient per-call feedback; Match Engine consumes it in the same Resolve phase, evaluates post-deflection threat geometry, and `GoalkeeperMechanics.OnThreatDeflected` overwrites reaction timing for the visible post-deflection threat without setting the shot-event latch; screened raw threats accrue no reaction credit. Added composed screened-SAVE/raw-rush-veto, collision applied-vs-overlap, reveal-timing, and GK reaction-reset locks. No new cross-tick state, `CollisionEvent` ABI, snapshot schema, RNG stream or draw order. #401 remains separate. Sequence row 4 is closed; W12 is next. |
| 1.14 | 2026-09-10 | — | **W4's evidence was factually wrong and is corrected before merge; PR #390 review then narrowed the first correction where it overreached. Documentation only; no sequencing changed.** As filed since v1.0 the entry closed *"The keeper is simply not on that path."* Direct source read refutes it: `MatchEngine.cs:3074` runs `_perception.OnHeartbeat` over the full `SQUAD_SIZE` including both keepers, so no new keeper heartbeat is needed. The first v1.14 draft then called W4 purely a downstream-consumption/tick-order problem; Codex review correctly found two missing upstream/state seams. `OcclusionFilter` is **opponent-only** at Stage 0 and skips same-team agents (OQ-1), so friendly-defender screens are absent from current perception; and `GoalkeeperMechanics.OnThreatArmed` refuses to overwrite a live `_shotDetectedTickMs`, while collision deflections do not produce `OnShotExecutedEvent`, so same-episode deflections cannot restart the reaction window. W4 now carries **five** explicit constraints: (1) `BallVisible` bundles FoV with occlusion while keeper facing is not reliably ball-directed; (2) both `SaveArmed` callers precede the perception heartbeat and would read the previous 100 ms view; (3) both callers must share one predicate; (4) ownership/scope of friendly-screen occlusion must be explicit rather than silently broadening #7 for every agent; (5) deflection/new-threat producer, reaction-stamp overwrite/reset, ordering, snapshot/determinism and tests must be pinned. The §5 row-4 ordering is deliberately **untouched**; a revision of the order (and the W12a/W12b split) is a separate pending decision. No `[GT]` moved, no code changed, no schema/RNG change. |
| 1.13 | 2026-08-18, later | — | **Reviewed-findings pass, part of one High (H-B), documentation only.** §6's `pointQuality` note corrected: it still framed the parking condition present-tense as W1 changing the contact geometry ("a problem about to change shape"), which published an already-satisfied release condition — W1 landed August 4 and its rush anatomy was measured August 12, 2026. The note now states the surviving condition: parked until the close-range CONVERSION comparison on identical seeds exists (`gk-rush-trigger-design.md` §6's still-owed pre/post pair), per the August 17, 2026 owner decision (KD-CC6a). The same H-B fixed the twin stale framings at `open-issues.md`'s owning record headline and `CLAUDE.md`'s index bullet. |
| 1.12 | 2026-08-18 | — | **Reviewed-findings pass, one Low (L2), documentation only.** §5's "attack the ball" note (added at 1.4, rewritten at 1.5, both 2026-08-09) was headed "Note (Aug 10, 2026; updated 2026-08-09)" — a date this file's own version history does not support: the note's content (the §10.7 → §10.8 → §10.10 sequence) matches v1.5's description exactly, and both the note's first appearance (v1.4) and its rewrite (v1.5) are dated 2026-08-09; no version row anywhere in this file, and no dated correction in `close-chance-creation-design.md`'s own version history, touches this note on August 10. Corrected to a single "Note (2026-08-09)." No sequence changed, no `[GT]` moved, no code changed, no gate run. |
| 1.11 | 2026-08-17, later | — | **Reviewed-findings pass, two Lows, both fixed.** **L6:** the 1.10 row below had been inserted BELOW 1.9 in this newest-first table (the sequence ran 1.9, 1.10, 1.8, 1.7 …); moved above 1.9, where it belongs by date and by version order. **L11:** the 1.10 row and the §5 blockquote note it added both claimed W2's arming "gates three separate held decisions … each cite W2 independently" — false of item 3, the un-isolated `sim_match_engine_inposs_gate` collapse to 0.501 against its 0.70 bound: that finding is the reason arming is BLOCKED, not something arming unblocks. Both corrected in place to state two held decisions gated on arming (foul/card calibration, KD-7a) with the inposs stall named separately as arming's own blocker (leading candidate W6). No sequence changed, no `[GT]` moved, no code changed, no gate run — documentation only. |
| 1.10 | 2026-08-17 | — | **§5 gains a note recording that W2's ARMING gates two separate held decisions, and is itself blocked by a third, un-isolated finding.** ⚠️ Corrected 2026-08-17, later (1.11, L11) — this row originally said arming "gates three separate held decisions … each cite W2 independently", which was false of item 3. As corrected: no item added, no sequence changed. The foul/card calibration (held Aug 15) and KD-7a's successor distribution (held Aug 17 — `league-bootstrap-design.md` S7 condition 4 requires a post-arming capture) both wait ON arming. Separately, arming itself is blocked: the un-isolated `sim_match_engine_inposs_gate` stall (leading candidate W6, sequence position 6) is why `TackleContactRadiusM` still ships at 0, not a third thing arming gates. Recorded so the path W4 → W12 → W6 is read as unblocking both held decisions rather than as the next wiring chore. |
| 1.9 | 2026-08-15 | — | **Owner sequencing decision recorded on W2: it now gates the foul/card calibration.** The August-13 re-measurement (fouls 35.0 / yellows 5.0 / reds 1.00 per 90 vs football's ~22 / ~3.5 / ~0.25, fouls and yellows ~67% above their own July-26 post-balance figures) will NOT be fitted against today's engine. The call is arm W2 first, then calibrate once, because today's foul population is pre-tackle and arming the challenge routes ~47 challenges per team per 90 into the same single foul-candidate slot — KD-W1 read literally, with the July-26 pass as the counter-example (fitted correctly against the contact stream of its day; C1 moved that stream and the fit drifted unnoticed). Consequence for this backlog's own ordering: W2 is now the precondition for the most load-bearing open realism item, not merely the next wiring item, since #44 turns cards into suspensions. No `[GT]` moved, no code changed, no gate run — documentation only. |
| 1.9 | 2026-08-17 | — | **C1's close-chance cost QUANTIFIED, and the shot-lane chain refuted as its cause.** The C1 entry (§3) predicted the fix would push the deepest composed slot further from goal because the `InPoss` `PullFactor` column is less advanced than the `TransToAtk` column it replaced; an 18-seed paired bisect measures that prediction at **−0.189 ± 0.038 (t = −5.05), 16 of 18 seeds down**, arriving entirely at `e1480ee` with the trees either side bit-identical on all 18. The -021/-022/-023 shot-lane chain — the suspect the `close-chance-creation-design.md` Acceptance-3 row named and handed to KD-W1 — moves the same metric by **−0.027 ± 0.039 (t = −0.70, 8 up / 10 down)**, so it has no directional effect and that hand-off has nothing to act on. `sim_match_engine_close_chance` is therefore failing on a **mechanism**, not on a bound-tuning question — the same conclusion §10.9 of that document reached from the post-C1 side and the owner confirmed at v1.6, reached independently from the opposite direction. Measured August 10, 2026 on `claude/shot-lane-regression-bisect-vflxc2`, which never merged; ported here. **Currency: every tree in the sweep predates the W2 tackle wiring (v1.8 / `ERR-014-006`)** — the controlled attributions stand, the absolute figures are not today's `main`. Full measurement: `close-chance-creation-design.md` §11 (v2.3). No `[GT]` moved, no code changed — documentation only. |
| 1.8 | 2026-08-12 | — | **W2 WIRED.** New #14 §3.6.5 "Tackle Outcome Resolution" (`ERR-014-006`, filed and resolved same commit `fc8f81f2`) takes the tackle outcome decision back into the spec that owns the players, on the W1 precedent. A Stage-0 tackle is an abstract attribute duel — not a physics contact (#3 defers to Stage 2), not a DT action (the ordinal-8 ceiling) — with **four** outcomes: `MISSED` / `BALL_WON` / **`BALL_LOOSE`** / `FOUL`, `BALL_LOOSE` at owner direction so a successful challenge does not have to mean a clean turnover. New `TackleOutcome.cs` / `TackleDuelInputs.cs` / `TackleOutcomeResolver.cs` (ten `[GT]` + one `[FIXED]`, un-calibrated per KD-W1); `MatchEngine.cs` wires it at the COMMIT contact gate, re-derived (not fitted) from 1.5 → 2.5 m on what COMMIT means (a lunge); a tackle foul enters the existing single foul-candidate slot rather than a second authority; `ContactType.SLIDE_TACKLE` gets its first producer. `SNAPSHOT_SCHEMA_VERSION` **20 → 21**. `DOMAIN_TAG_DEFENSIVE_AI` (0x1A) gets its first draw site anywhere in `src/`, un-blocking #14's T-DA-DET-005; the `match-flow.card-severity` draw order **moves by design**; **no digest invariance claimed**. FM-08's CONTACT-time possession-loss log corrected from `LogError`("Race condition") to `LogWarning`. Tests: 12 pure resolver locks + 7 composed engine locks, all green at the landing commit. **GATE PASSED for W2 (August 12, 2026):** whole-tree build 0 errors / 0 warnings, quarantine empty, 32 suites; `MatchEngine.Tests` **461 passed / 1 failed / 11 skipped** (38 m 2 s). The single failure is `sim_match_engine_close_chance`, the inherited owner-held-red predicate that also fails at the pre-change baseline `4b9271c` — so the branch is at its baseline red state and W2 adds no new failure. Baseline was 451/1/10; the +10 passed are W2 locks and the +1 skipped is the env-gated census instrument. — a whole-tree gate was in flight when this row was written. §5's W2 row marked WIRED; next in sequence is **W4** (keeper perception), then **W12**. |
| 1.7 | 2026-08-12 | — | **W2 measured before being built, and the measurement refuted two of the investigation's own predictions.** Per defending team per match (3 seeds × 90 min, episodes not strides, teams never pooled): 681.7 defending episodes, 310.2 with an outfielder inside 3 m of the carrier, 97.2 with an intent naming him, **65.3 with a COMMIT** — ~4× football's ~15–17 tackle attempts, so **W2 is a RESOLUTION problem, not a producer problem and not dead upstream**, and the C1 shape does not repeat. Refuted: the FR-DA-010 presser exclusion is not the bound (presser 0.5 of 310), and `MarkAssigner`'s ball-blindness is a fidelity gap rather than a precondition. **W2's evidence list corrected** — it is a FOUR-link chain (`PassCancelledEvent`/`ShotCancelledEvent` have no production subscriber), the two hardcoded adapters are the PASS and SHOT adapters so #6's windup interrupt is equally dead, the `:6721`/`:6789` line numbers were stale, and the consequence is sharper than recorded: **no path anywhere dispossesses a controlled carrier**, so the engine has exactly two turnover mechanisms. **Two new Class-B items filed:** **C9** — a #13 press-role holder is within 3 m of the ball carrier in 0.5 episodes of ~310, on a subsystem whose purpose is to send someone at the ball; found by accident while measuring something else, which is the argument for **W12**. **C10** — `DefensiveAgentSnapshot.HasBall` is written every stride and read by nothing, the C5 class in a second assembly. **W1's measurement debt is discharged** (§5 row 1). **Wiring NOT landed:** blocked on one governance decision — the tackle outcome model has no owner, #14 stopping at intent by design, #8 barred by the 3-bit ordinal ceiling, and #3 deferring to Stage 2 while never landing the XC-4.4-02 amendment #5 was APPROVED around. `tackle-wiring-design.md` v1.1 carries the analysis, ten settled constraints, and three verified-free ERR ids. |
| 1.6 | 2026-08-11 | — | **Owner call landed on half of C1's gate-failure note (§5 table row 2 / the open-issues.md entry this backlog does not restate).** `sim_match_engine_close_chance` — one of the two predicates C1 drove red — is CONFIRMED: hold red, do not rebaseline a third time; queued for the KD-W1 calibration pass in §5's own sequencing rather than fitted around piecemeal. Formal record: `close-chance-creation-design.md` §10.9 item 6 (v2.2); mirrored in `open-issues.md` and root `CLAUDE.md`'s OPEN ISSUES index per the standing same-commit cross-reference rule below. `sim_match_engine_shot_outcomes`'s `fast-balls-deflect-off-bodies` reachability predicate — the other half of that gate failure — is untouched by this call and stays open; the branch stays red by design and the §5 wire-order (W2 next) is unchanged. No `[GT]` moved, no code changed, no gate run — documentation only. |
| 1.5 | 2026-08-09 | — | **§5's "attack the ball" note rewritten to record the full sequence, not just the withdrawal.** `close-chance-creation-design.md` §10.10 (Report C5d, the cross landing-point census — an attacker within 5 m of a cross's landing point in ~96–99% of episodes) withdraws §10.8's re-ranking of "attack the ball" to first, which this backlog's §5 note had never adopted in the first place — the two documents had been in conflict since §10.8 landed without a corresponding update here. The note now states all three steps (§10.7 withdrawn → §10.8 re-ranked → §10.10 withdrawn again), records that C5d's ~31 m mean landing distance points at **C4** (the delivery) rather than pursuit, and that the mechanism §10.8 proposed already exists and is live (`OptionGenerator.cs:822` `GenerateInterceptCandidate`). Adds a standing same-commit cross-reference rule so the two documents cannot drift again. No code changed in this revision; §5's table ordering (C7/C8 ahead of the withdrawn ranking) is unchanged — it never needed correcting. |
| 1.4 | 2026-08-09 | — | **Four findings from today's `ERR-010-002` landing and the pre-implementation council that preceded it.** **W11 filed and resolved same-day**: `HeaderIntent.TargetIntent` was written, clamped, serialized, and restored, and read by NO formula — the inverse of the phantom-interface rule this project tracks, and a class the v1.0 method (no-caller methods) and C5 (no-reader fields) both miss, because every one of TargetIntent's five steps looked like production wiring. Resolved by `ERR-010-002`; **the detection gap is not** — recommended as an explicit check for **W12**. **C8 filed** (new Class B): the header commit has no head-height gate — `TryCommitHeaderIntents` fires above 0.5 m while the head occupies ~2.0–2.6 m during the eligibility window, so `FailureCause.PositionedPoorly` (97–99% of 963 measured failures) conflates two unrelated causes; **UNMEASURED**, cheap, upstream, and cannot stall play. **C7 corrected in place**: the "always aimed at a fixed point … never at a team-mate" defect was mis-stated — the fixed target never reached a formula at all, so the header was pure specular reflection with no player influence on direction whatsoever; fixed as `ERR-010-002`. The "never at a team-mate" half stands, still open, needs W9. **One new Class-C row**: `HeadingEligibility.cs:54-56`'s "must have left the ground" gate reads `AgentMovementState.GROUNDED`, which `#2` defines as "knocked down," not "on the ground" — a cross-spec semantic collision, not a wiring gap; filed as a separate ERR candidate against #10, deliberately not folded into `ERR-010-002`. **Also**: a note under §5 records that the same council refuted `close-chance-creation-design.md` §10.6's "attack the ball" ranking as resting on an instrument artifact (§10.7) — withdrawn, not replaced; C8 and `FindContactFrame`'s frozen-head-height vertical half are the two cheaper candidates recorded ahead of it. No code changed in this revision. |
| 1.3 | 2026-08-08 | — | **C7 filed, and it is the largest measured item in this document** — no agent can receive a ball above 0.5 m (`RunFirstTouch` gate 2 and `RunLooseBallPickup` both refuse it, heading being deferred out of Stage 0), and 44% of final-third passes are aerial: measured over 6 seeds × 90 min, **Lofted completes 1% (n=221) and Cross 1% (n=171)** against Ground 41% and ThroughBall 28%, with overall final-third completion 23%, interceptions 53%. **C4 deprioritized** on the same measurement — `close-chance-creation-design.md` §7 item 1's "the real bound" claim is retracted in §10, and landing C4 first would add to a bucket that already completes 1%. **One Class-C row corrected**: `PassTargetResolver.ResolveSpaceTargetedAimPoint` is dormant Class-A, not a correctly-wired helper — the v1.0 sweep missed it because the method has a caller on a branch nothing can take. No code changed in this revision. |
| 1.2 | 2026-08-08 | — | **C1 fixed** (`ERR-012-011`) — #12 §3.0 classifies phase from TEAM possession; the engine gains a pass-in-flight receiver latch (`SNAPSHOT_SCHEMA_VERSION` 19 → 20), no new `[GT]`. **This document's own claim that C1 was "probably the highest-value item" is retracted in place**, refuted by the pre-implementation council: the gate is real but two of the three consumers it was meant to unblock are inert for unrelated reasons, and the third lever (#12's `PullFactor` `InPoss` column) is LESS advanced than the `TransToAtk` column it replaces, so the fix was predicted to move the shape slightly AWAY from goal. C1's value is a correct label plus a first-time-exercisable `InPoss` column for the calibration pass. **Two new Class-A items filed from the same investigation**: **C5** `TacticalContext.HasAttackIntent` is written by the engine and read by no production code (the second, larger lock on #15's door — missed by the v1.0 method because it counts methods with no caller, not fields with no reader), and **C6** `GkHeadingWorldAdapter.ApplyKick` is not reachable from any test. Next in sequence is **W2**, tackles. |
| 1.1 | 2026-08-04 | — | **W1 wired** (`docs/tracking/gk-rush-trigger-design.md`) — `CommitRushIntent` has a production caller for the first time. Surfaced and fixed **two** spec defects: `ERR-011-010` (§3.7 delegated the rush decision to Decision Tree #8, which cannot make it — so the condition had no owner for ten weeks, and the spec never said what the keeper was deciding; new §3.7.0 states it, and the keeper comes out to REDUCE THE SHOOTING ANGLE, so a chasing defender does not keep him home and the distance is his own attributes) and `ERR-011-009` (a rush that reached its target had no §3.1.1 exit, so a swept loose ball stranded the keeper in `Rushing` for the rest of the match). Measurement not run — no .NET SDK in the authoring environment. Nine Class-A items remain; the next in sequence is **C1**, the `InPoss` gate. |
| 1.0 | 2026-08-04 | — | Initial audit. Three-pass sweep over the 18 assemblies the match engine references; 10 Class-A dormant capabilities, 4 Class-B starved gates carried from §5.Z.24, 7 Class-C non-defects. Establishes KD-W1 (`[GT]` freeze) and KD-W2 (scope). |
