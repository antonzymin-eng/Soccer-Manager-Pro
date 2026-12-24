# System XI — Match highlights: Gate A audit and draft design

**Created:** December 23, 2026\
**Last Updated:** December 24, 2026\
**Version:** 0.8\
**Status:** GATE A RECORDED; GATE B DRAFTED; GATE C SKETCHED. Owner direction accepted December 23, 2026 (§8): depth phase. Corrected after advisor and Codex reviews (§10). Not approved for implementation\
**Purpose:** audit and design a Match View mode in which the match runs on and only its highlights are
drawn, with an adjustable highlight level (owner request, December 23, 2026).\
**Execution authority:** [`ux-detailed-plan.md`](ux-detailed-plan.md) §5 (Gates A–J) and §13 (a new
navigation or action returns to Gates A/B) ·
**Client contract:** [`interactive-unity-client-design.md`](../tracking/interactive-unity-client-design.md) §6.4 ·
**Tracking:** [`open-issues.md`](../tracking/open-issues.md#match-highlights-request)

## 1. Request and boundary

The owner asked for match viewing that is not the full match: play continues, highlights are the only
graphical representation, and their frequency is adjustable, similar to Football Manager 27. FM is a
reference for the idea, not a contract. FM27's exact options were not confirmed.

**In scope:** a viewing mode of the live Match View. **Out of scope:** post-match highlight reels, slow
motion, camera cuts, the #48 commentary corpus, any change to match outcomes, and watching a
coach-delegated match (D-P7-6 DC-09 excludes joining or spectating one).

**Where it can be used.** Only the standalone match client plays a live match today. Under roadmap D-11
interactive career matches wait for the staff system, so career matches gain this mode only after that.
`match-client-web` stays Full match only.

## 2. Gate A — capability classification

Audited at `84eb8a3`. Labels are `ux-detailed-plan.md` §3.

| # | Element | Classification | Evidence |
|---|---|---|---|
| R1 | Goals, cards | `LIVE` | `GoalAwardedEvent`, `CardIssuedEvent` on the per-tick tap (`MatchEngine.TickLedgerRecord<T>`). The scoring team is reliable. `Scorer` is the last settled holder: it can be −1 or name the wrong player, including an opponent. No reliable scorer identity exists |
| R2 | Shots | `LIVE` on the tap | `ShotExecutedEvent` (0x01) with `DistanceToGoal`. It carries no outcome and no origin. 40–51 per match (§3) |
| R3 | Keeper contacts | `LIVE` on the tap; a **save** is `DESIGNABLE` | `SaveAttemptedEvent` (0x14) is a hand contact or a missed attempt, including failed cross claims. It is not a save (§3) |
| R4 | Chance quality | `FUTURE-BLOCKED` | `XgLocationModel` coefficients are illustrative. In four matches conversion did not rise between the 0.20–0.30 and ≥ 0.30 bands (36% and 35%). The sample is small and affected by the keeper-rush defect: xG is unproven as a filter, not shown to be useless |
| R5 | Per-tick frames | `DESIGNABLE` | `LiveMatchStreamer.CaptureFrame` builds an immutable frame every tick but keeps only the latest |
| R6 | Score, clock, period and restart banner at the moment shown | `DESIGNABLE` | Carried by `LiveMatchFrame` |
| R7 | Statistics at the moment shown | `FUTURE-BLOCKED` | `SessionMatchAnalytics.Publish()` builds the newest tick on demand and keeps no history (§5.4) |
| R8 | Commentary between highlights | `FUTURE-BLOCKED / SPEC-ONLY` | #48 has no assembly. An event list from R1–R3 is `DESIGNABLE` |
| A1 | Choose the viewing level | `FUTURE-BLOCKED` | No control or `IntentKind`. It is playback state, never a `ManagerCommand` (client design §6.4) |
| A2 | Run faster than 10× between highlights | `FUTURE-BLOCKED` | `MatchViewerConstants.MaxLiveSpeedMultiplier` is 10; the Unity player's ceiling is **unmeasured** (§6) |
| A3 | Tactics and substitutions during play | `LIVE` | `ManagerCommandQueue`, unchanged |
| A4 | Remember the last level | `FUTURE-BLOCKED` | No player-preference store exists in `src/` |
| C1 | Second per-tick observer | `FUTURE-BLOCKED` | `SetPostTickObserver` is set-once and `SessionMatchAnalytics` holds it; its own contract says later consumers compose there |
| C2 | Rendering and focus | `FUTURE-BLOCKED / HOST-UNVERIFIED` | No binding exists. The mixed Match View reruns full Gate J after a renderer change (plan §13) |

**Cannot appear, because the engine has no such event:** penalties, disallowed goals and woodwork.

**Spec contradiction, not fixed here.** #37 §1.4 says the engine publishes no shot or save event, and Appendix D
defers statistics for that reason. Shot counts and keeper contacts are now derivable. On-target and xG over
shots are not. The ERR should cover #37 §1.3, §1.4, KD-1, §7.2, Appendices B and D, and the
`MatchStatline.cs` comment. This mode does not depend on it.

**Gate A result:** no phantom action. A2 is the hard dependency.

## 3. What a real match contains

Four full matches (324,000 ticks each) on the S0 demo squads at `84eb8a3`. Linux .NET 8, non-certifying.
Method, rule and seed table are in Appendix A. Columns run in seed order `9E37…`, `5A5A…`, `11`, `22`.

| Level | Drawn | Highlights per match | Mean | Drawn play at 1×, mean (range) |
|---|---|---|---:|---|
| Key | goals, red cards (straight or second yellow) | 9, 16, 18, 17 | 15 | 3.5 min (2.1–4.2) |
| Extended | Key + keeper contacts from a shot + shots from 16.5 m or closer | 15, 21, 21, 20 | 19 | 5.5 min (3.9–6.7) |
| Comprehensive | Extended + all shots | 32, 37, 34, 24 | 32 | 10.2 min (8.6–11.7) |

A keeper contact counts only within 3 s of a shot by the other team.

- **Raw save attempts are the wrong trigger.** Of 86 events, 30 had no shot in the previous 10 s, 11 came
  within 1 s before a goal, and 9 repeated within 1 s. Listing them as "Save" would be false.
- **A recent shot does not prove a save.** The engine publishes the same event when a keeper spills or parries an aerial
  claim, and nothing in it says which happened. Of 48 touches within 3 s of an opposing shot, 37 had no other published touch or
  stoppage in between and 11 did. One of the 48 was an aerial claim, and it is among the 11. §7 uses this test.
- **Extended needs near misses.** Goals, red cards and save attempts alone left the closest shot in the data
  (4.4 m) undrawn. The distance trigger fixes that. It is a candidate definition, not a tuned one: 4 of the 54
  shots with xG ≥ 0.30 are still undrawn, all from further out.
- **A goal must be its own trigger.** Two of the 59 goals had no shot in the previous 10 s.
- **These matches are not normal football.** They average 14.8 goals and 46 shots, against roughly 2.7 and 25 in
  the real game, and well above this engine's own figure of about 10 goals
  ([open issue](../tracking/open-issues.md#pm2-quick-sim-scale-mismatch)). The
  [keeper-rush defect](../tracking/open-issues.md#gk-rush-on-shot) distorts the save trigger directly.
- **When goals reach a normal rate, Key's problem reverses.** It would show about 3 highlights, with about
  45 s of real time between them at 30×. Extended cannot be projected. Re-measure every level then, and do not tune before.

## 4. The core rule: the simulation runs a fixed lead ahead of the screen

A highlight is known only when its event happens, but it must be shown from the build-up. So in a
highlights level the simulation runs a constant **lead** ahead of what is shown.

`s` is the simulated tick and `p` the shown tick. `K` is the set of triggers for the level with `T ≤ s`, minus
skipped ones.

```
start(T) = max(T − PRE, first tick of T's half)
end(T)   = min(T + POST, last tick of T's half)
drawn(p) = some T in K has  start(T) ≤ p ≤ end(T)
        or some A, B in K have  end(A) < p < start(B)  and  start(B) − end(A) − 1 ≤ BRIDGE
rate(p)  = drawn(p) ? selected playback speed : gap speed
```

Triggers are kept back to `p − POST − BRIDGE`, so the rule needs no memory of earlier results.

**Half limits.** A clip stays inside the half its trigger belongs to. There are exactly two halves: from the first tick of the match,
and from the first tick whose period is the second half. The `KickOff` restart cue must **not** be used for this: the engine
also emits it on every goal tick, which would start each goal's clip at the goal and remove its build-up. If a clip ends one half and
another starts the next, play is simply drawn straight through.

**Each transport step** follows from `s`, `p`, the target lead `L` (0 for Full match, otherwise `LEAD`), user pause and
whether the engine has ended:

1. **Paused:** neither tick moves.
2. **Fill** (engine not ended, `s < p + L`): simulate one tick, unpaced; the screen holds. Stop and pause are checked, and
   the tick gate released, after every tick.
3. **Drain** (`p < s`, and the engine has ended or `s > p + L`): show the next stored frame, paced. The engine does not tick.
4. **Steady:** simulate one tick and show one frame, paced.

Fill happens at kick-off, after a restore and on Full match → highlights. Drain happens at full time and on
highlights → Full match. The engine never ticks past the tick on which the match first ended; otherwise the final digest
would differ from Full match. The automatic full-time pause applies when the *shown* frame has ended.

| Constant | Tag | Start value | Range |
|---|---|---:|---|
| `PRE` lead-in | `[GT]` | 10 match seconds | 5–15 |
| `POST` follow-through | `[GT]` | 4 match seconds | 2–8 |
| `BRIDGE` | `[GT]` | 5 match seconds | 0–10 |
| Gap speed | `[GT]` | 30 × real time | > 10, up to a separate gap cap (§7) |
| `LEAD` = PRE + BRIDGE | `[DERIVED]` | 15 match seconds | never configured |

Loading refuses `PRE + BRIDGE > 15` match seconds, the lead the owner accepted (§8 Q2). `LEAD ≥ PRE` is enough to miss no
highlight; bridging needs exactly `PRE + BRIDGE`.

**Worked example.** At 60 ticks/s a goal at tick 100,000 is drawn from 99,400 to 100,240. When 99,400 is shown the
simulation is at 100,300. The next trigger is at 101,000 and its lead-in starts at 100,400. The 159 undrawn ticks between
them (2.65 s) are within `BRIDGE`, so play is drawn straight through.

**Checked.** Replaying the recorded events, revealing each trigger only once `T ≤ s`, drew exactly the intended ticks in all four
matches at every level. A transport model with kick-off, four mid-match level changes and full time showed every tick
once, in order, and simulated exactly 324,000. This checks the rule and the steps, not an implementation. The half
limits left every clip in the four matches unchanged, and drew the intended ticks for made-up goals on, just before and
just after the boundary. Skip was not exercised.

**The goal moment is unsolved.** On the goal tick the engine puts the ball on the centre spot, so the frame at `T` never shows
it in the net, and `POST` shows restart play. Gate D must define this, for example by holding frame `T − 1`. Ten of the
59 goal lead-ins also contain another restart, where the ball jumps.

## 5. Consequences

1. **Full match keeps today's publication, pacing and pause path.** The trigger recorder still runs there, so a later
   switch has its history. It runs after the statistics aggregator with its own fault latch; neither can disarm the other.
2. **Match outcome is unaffected.** The same *tick-stamped* command log gives the same digest at every level. The same clicks
   do not, because they land on different ticks. Nothing enters the snapshot: no schema change, no RNG.
3. **Requests are handled at `s`,** up to 15 match seconds after the moment shown. That is about half a second of waiting
   between highlights at 30×, and up to 15 s of real time during one at 1×. Commands are serviced during a drain through the
   existing off-tick pass, so they do not wait for it to finish.
   - A **mentality** change is only *staged* when handled. The engine starts using it on its next tactical tick, normally within
     0.1 match seconds. So 15 match seconds bounds the handling, not the effect. A change handled after the last tactical tick before
     full time is acknowledged but never used; Full match has the same limit.
   - A **substitution** is only *accepted* then. As in Full match, it waits for the next eligible stoppage, can be cancelled by a red
     card, and is dropped at full time. So 15 match seconds does **not** bound when the player comes on. The lead also costs
     something extra: a stoppage already simulated but not yet shown is missed, so the manager can ask before a throw-in appears on
     screen and still have to wait for the one after it.
   - **Owner condition on the lead (December 23, 2026):** the player can always tell whether a substitution is waiting for a stoppage,
     has happened, or expired at full time. The client now does this in Full match (`substitution-outcome-copy`):
     `ClientChangeRecord.EndReason` stores the cause, and each case has its own text. This mode reuses that text and only has to
     delay it to the shown tick.
4. **Nothing shown may be newer than `p`.** Known surfaces that read `s` today:

   | Surface | Rule |
   |---|---|
   | Mentality outcome and any refusal, with reason text and minute | The row reads "Pending" until `p` reaches the tick it was handled |
   | Current mentality: match header, score strip, and the "current" value in the Mentality dialog | The newest change handled at or before `p`, so it changes together with its row |
   | Mentality and Substitution buttons, and their "request pending" reasons | Unlock on the receipt. This shows only that a request was handled, never its outcome |
   | Substitution choices, remaining-substitution limit and the reasons for both | Use the shown frame and the *shown* status of each request. A refused request therefore keeps both players reserved, and still counts towards the limit, until `p` reaches the refusal. Freeing them at once could reveal an unseen red card |
   | Substitution progress | Two separate steps. "Pending" becomes "Accepted" (waiting for the next eligible stoppage) when `p` reaches the acceptance tick. It then ends as "Applied", or as "Not applied" naming the sent-off player or full time, only when the *shown* frame proves it. `ClientChangeRequests.ObserveFrame` already does this if given the shown frame |
   | `Streamer.IsPaused` | Means user pause, or full time *shown* |
   | Statistics, including "incomplete through minute N" | The observer builds one publication per match second and keeps `LEAD` in seconds + 1 (16). The screen picks the newest one not after `p` |
   | `MatchSession.CurrentTick` and `MatchEnded` | Not for display |
   | Event list and screen-reader announcements | Released at `p`. A save row is released later, at `T` + 2 s (§7) |

   **Shown state is separate from request state.** The client keeps the newest handled tactic internally and builds the next command
   on it. Building on the shown value would undo a change that is handled but not yet shown. Today `ClientChangeRequests` holds one
   value and one status for both uses, so this split is new work.

   `TryGetLatestFrame` returns the newest *published* frame, which here is the shown one, so #38 needs no amendment.
5. **One named exception:** tactical input closes when the engine ends, up to 15 match seconds before full time is
   shown. It needs its own lock reason: "Changes are closed for the rest of this match." The leak is small because full time is a
   fixed tick.
6. **Full time:** the match drains to its last frame. The report action then becomes available; nothing navigates by itself.
7. **Fill is visible.** 900 ticks take about 0.1 s on Linux, but up to 1.5 s at the only proven Unity rate. Gate D needs a
   "Preparing highlights" state.
8. **Failure.** If the trigger recorder or the shared observer faults, the client drains to Full match and says so.
9. **Saves.** A save captures `s`; no engine state at `p` exists. It can hold a goal the player has not seen. A restored match starts
   with `p = s`, fills, and has an empty event list. A future save control must say this or drain first. No production code
   saves mid-match today.
10. **Key gives itself away.** Nearly every Key highlight is a goal, so the pitch appearing announces one. Test at Gate G.
11. **Memory is small:** 900 frames are about 0.6 MB.

## 6. Speed budget

| Level | At 10× between highlights | At 20× | At 30× |
|---|---:|---:|---:|
| Commentary only | 9.0 min | 4.5 min | 3.0 min |
| Key | 12.2 min | 7.8 min | 6.4 min |
| Extended | 14.0 min | 9.7 min | 8.3 min |
| Comprehensive | 18.2 min | 14.2 min | 12.8 min |

Means of the §3 matches with highlights at 1×, assuming the gap speed is sustained. For comparison, Full match takes 90 min at 1× and
9 min at 10×. Whether the mode is worthwhile at a given gap speed is an owner decision once the host speed is known.

- Linux ran these matches at 38–43 s each, four at once: about 125–140× real time, with a trivial observer.
- **30× is unproven in Unity.** The development player delivered 601–602 ticks/s at 10×, but that was the pace limit, so it
  is only a lower bound.
- The certified 0.2328 ms median must not be turned into a ceiling. It covers 600 kick-off ticks of `RunTick` alone, and AI runs on
  only one tick in six. Before J-05 the same conversion predicted about 27× and the player delivered about 5–10×.
- **Measure before Gate C:** the pinned development player, real statistics observer attached and one publication built per match
  second, at least 60 s mid-match, asking for more than it can reach. Report sustained ticks/s, frame p99 and garbage collection. The
  unpaced variant of `S0SimThroughputDiagnosticTests` is a preliminary instrument, not the deciding one.

## 7. Gate B — task flow (draft)

- **Entry:** Match View → **Match viewing** control beside playback speed. Also offered in Tactics Setup, so the
  first highlight is not missed.
- **Goal:** follow and manage a match in a few minutes without missing what decided it.
- **Levels:** Full match · Comprehensive · Extended · Key · Commentary only, from most to least shown.
- **Between highlights:** the pitch is not drawn (owner request). Score, clock, match progress and the event
  list fill the space. Tactics, substitutions, statistics and pause stay in the same places.
- **During a highlight:** the normal pitch at the selected 1×/3×/5×/10× speed. In these levels the speed control sets
  highlight speed only and is labelled that way.
- **Event list, at every level:** goals, cards, substitutions, half-time and derived saves.
  - **Goals name the team only,** until a reliable scorer identity exists (R1).
  - **Saves.** A contact gets a row only if it came within 3 s after a shot by the other team, is not labelled `Missed`, and no
    goal follows within 2 s; repeats within 1 s are one row, named by the first. The row reads **Save** only if nothing published
    between that shot and the contact shows another touch or a stoppage: no pass, header, other shot, earlier keeper contact,
    possession gain, restart, goal or half-time. Otherwise it reads **Keeper contact**. The same tick needs care: keeper
    contacts and headers happen before shots and possession changes, so a shot on the contact's own tick came after it, and a
    header on that tick counts as another touch.
  - **Known limit of "Save".** The engine publishes nothing for an uncontrolled first touch or a body deflection. In the four
    matches 4 of the 37 contacts that pass had such a touch; none was an aerial claim. A save from a deflected shot is still a save, so
    this is accepted, but an aerial claim after an unpublished touch could still be mislabelled. Ruling that out needs the engine
    to publish which kind of attempt it was. That changes the event, and the digest, so it needs its own #11 change.
  - **When the row appears.** It appears when the shown tick reaches `T` + 2 s, or at full time
    shown if that is sooner, and is listed at its contact time. This is the same at every level. Full match has no lead, so it cannot
    know earlier. With a lead it could, but a contact shown without its save row would then give away the goal.
  - **Player names** (cards, saves) come from the roster just before the event: the frame at `T − 1`, plus any
    substitution published earlier on the same tick. The frame at `T` is wrong, because the engine awards a goal or card and
    then makes waiting substitutions at the restart on that same tick.
- **Skip this highlight:** marks every trigger in the current drawn block as skipped. Its result still appears in the
  list. Triggers learned later are unaffected.
- **Blocked paths:** before the first frame and at full time the control is unavailable with a reason; a
  failure switches to Full match with a message (§5.8).
- **Back/leave:** unchanged from S0.
- **Completion:** full time shown, then the existing Post-Match Report action.

**Gate C sketch.** The pitch area keeps its size in both states, so nothing moves when a highlight starts.

```
┌ Rowan Town 1 – 0 Brooks City   63:24  Second half ─────────────┐
│ ┌ pitch area ────────────────────────┐ ┌ rail ───────────────┐ │
│ │  between highlights:               │ │ Pause  Speed 1×     │ │
│ │  63' Save — Brooks keeper          │ │ Viewing: Extended ▾ │ │
│ │  58' Yellow card — Dale            │ │ Mentality           │ │
│ │  41' GOAL — Rowan Town             │ │ Substitution        │ │
│ │  ▓▓▓▓▓▓▓▓▓▓▓▓▓▓░░░░░░░  63'        │ │ ▸ Match statistics  │ │
│ └────────────────────────────────────┘ └─────────────────────┘ │
└────────────────────────────────────────────────────────────────┘
```

Gate D must cover: fill and drain; the goal moment; screen-reader announcements (goals only, to avoid flooding); no
flashing transition and a reduced-motion variant; the first drawn frame snapping instead of blending from fast play;
focus staying put when a highlight starts; 200% text; and a highlight starting while a dialog is open.

**Proposed code split** (names are proposals; no API exists):

| Piece | Home | Content |
|---|---|---|
| Highlight rule and trigger recorder | `match-client-core` | §4 rule; recorder composed with `SessionMatchAnalytics`. The assembly needs new references to `EventSystem`, `ShotMechanics` and `GoalkeeperMechanics`; check them with `tools/assembly-tier-check.py` |
| Transport step and frame store | `match-viewer` streamer | One synchronous step shared by the paced loop and the tests. The rate comes from a plain delegate, so `match-viewer` does not reference `match-client-core` and stays playback-only |
| Gap-speed cap | `MatchViewerConstants` | Separate from `MaxLiveSpeedMultiplier`, which the browser client and the speed ladder also use |
| Level and rule constants | `MatchClientConstants` | §4 table |
| View | client presenter and Unity binding | Reads the shown frame only |

- **Pacing:** every rate change starts a new timing epoch and discards any backlog. Today's loop assumes constant speed: going from
  30× to 1× without this would put the thread to sleep for minutes. `EffectiveTicksPerSecond` reports the shown rate, because the
  renderer interpolates with it.
- **Rate function:** runs on the pacing thread, outside the streamer's `_lock`. An exception or an out-of-range value is latched and handled as a
  failure (§5.8), never thrown into the loop.
- **Threads:** triggers are written and read on the simulation thread. The screen gets a copy. Lock order stays tick gate, then adapter gate.
  A level change is a request applied between steps.

**Tests this needs.** Each is also run once against a deliberately broken version and must fail.

| Test | Must assert |
|---|---|
| Drawn ticks | The exact set, including ticks that must *not* be drawn; triggers near kick-off, both sides of half-time and full time; a goal keeps its full build-up despite its own `KickOff` cue; Skip |
| Real match | Every goal in the ledger is drawn at every highlights level. Trigger extraction and list teams are mirrored home and away |
| Determinism | Through the transport step, with a non-empty log including a substitution and level changes mid-match and at full time: equal digest **and** equal final tick at every level. Control: moving one command changes the digest |
| No spoilers | With a goal, card, substitution, mentality change, refused command and full time inside the lead, each §5.4 surface is unchanged before `T` and updated after it. That includes the header mentality, the dialog's current value, the substitution choices and the remaining limit. Case: a substitution refused because of an unseen red card frees neither player early |
| Overlapping requests | A second mentality change sent while the first is handled but not yet shown keeps every other setting of the first. The header then shows each change in turn. One handled after the last tactical tick is acknowledged and never becomes active |
| Save or keeper contact | A saved shot reads "Save". A shot followed by an unrelated cross that the keeper spills reads "Keeper contact", as do contacts after each other kind of published touch. Same-tick orderings are covered. Mirrored home and away |
| Event list | The save row appears at `T` + 2 s in Full match, in highlights, across a switch to Full match inside those 2 s, and at full time; never when a goal follows. A yellow card with a substitution on the same tick names the booked player |
| Substitutions | Accepted and executed show as separate steps; one accepted and never executed reads "Not applied", naming full time, only once full time is shown, and one cancelled by a red card gives that reason instead; one asked for after an unseen stoppage waits for the next |
| Progress | The shown tick never goes back, never stalls outside pause and fill, and reaches the last tick |
| Pacing | A 30× → 1× change does not oversleep; a slow host does not rush the start of a highlight; Stop returns promptly |
| Configuration | `PRE + BRIDGE > 15` s, out-of-range values and a gap speed above its cap are refused at load |
| Failure | Injected between and during highlights; both the recorder and the statistics fault are covered |
| Full match | Published frames are identical to today's |

## 8. Owner decisions

Anton Zymin accepted all four recommendations on December 23, 2026 ("I agree with your recommendations").
They settle direction. The advisor review then changed what Extended contains (§3); the five levels stand.
They do not approve the provisional constants (§4), the code split (§7) or implementation.

| # | Question | Decision |
|---|---|---|
| Q1 | When is it built? | Depth phase, presentation tranche, alongside #48. The depth phase follows PM-3; its order is still roadmap D-15. The mode has no use in career matches before the staff system, and the goal rate makes Key crowded today. Take the §6 host measurement earlier if a host slot is free |
| Q2 | Is a change landing up to 15 match seconds after the moment shown acceptable? | Yes. Removing it means cutting the build-up or rewinding. Reconfirmed December 23, 2026 with the substitution effect stated: one can miss a stoppage already simulated but not yet shown, wait for the next, and near full time not happen (§5.3). Condition: the player can tell waiting, made and expired apart |
| Q3 | Are these five levels right, and which is the default? | Yes; default Full match, then remember the last choice |
| Q4 | Does the first version need real commentary (#48)? | No. Start with the event list; #48 fills the same space later |

## 9. Next steps

1. ~~Owner answers §8.~~ Done December 23, 2026.
2. ~~Independent review.~~ Done December 23, 2026 (§10).
3. Unity host speed measurement (§6). Gate C layout can start after it.
4. After the keeper-rush fix and the depth-phase goal-rate recapture, re-run the Appendix A instrument on more seeds and squad
   pairs, with sides swapped (it takes seeds today; squad pairs and sides need adding). Then settle Extended's definition and the constants.
5. Gates C–I, with the contract amendment to the client design (§5 phase, §6.4 wording) before code.

**#48 dependency.** As approved, #48 would spoil this mode: its feed view returns the newest transcript lines, and its
audio cues are emitted from the live tap at `s`. Before the two are composed, the feed needs a through-tick and cues must be
released at the shown tick. #48 has no assembly, so amend it with its T0 landing, not now.

## 10. Reviews — December 23, 2026

Two read-only advisors reviewed v0.2 (integrity: 4 High, 11 Medium, 8 Low; evidence: 4 High, 7 Medium, 5 Low). The evidence counts used
here were recomputed by script. Main corrections:

- the rule now defines kick-off, level changes and full time; as written, v0.2 would have stopped 15 s before full time;
- "save attempt" is no longer treated as a save, and Extended gains a near-miss trigger;
- the 72× Unity estimate and the claim that the mode needs 30× to be worthwhile are withdrawn;
- four more spoiler surfaces, saves, pacing, #48 and failure isolation are covered;
- the seed columns in §3 were in the wrong order, and most of the test plan could have passed with the feature broken.

**One departure from the advice:** the integrity review had commands wait during a drain. This draft services them through the
existing off-tick pass instead, which avoids a delay of up to 15 s.

**Codex review of PR #602, December 23, 2026: four findings, all confirmed in source and fixed in v0.4.** Goals now name the team
only; the save row has a defined release tick; a substitution's acceptance and execution are separate; and clips are limited by the
half, not by the `KickOff` cue. Checking them found two more: cards had the same naming fault as goals, and releasing save rows
early would have given goals away.

**Second review of PR #602, December 24, 2026: four findings, all confirmed in source and fixed in v0.8.** Codex found that the
current mentality would be shown before its own feedback row, that a recent shot does not prove a save, and that a handled mentality
change is not yet an active one. Checking the first found the same leak in the substitution choices and limit. The measurement is now
a committed instrument (Appendix A); it reproduced every §3 count and time except the xG figures, which it does not measure.

## Appendix A — measurement method

The instrument is `src/client-app/tests/S0HighlightDiagnosticTests.cs`. It is skipped unless its environment variable is set:

```
TD_HIGHLIGHT_DIAGNOSTIC=all bash tools/dotnet-ci/run-gate.sh --fast --test-filter "FullyQualifiedName~S0HighlightDiagnostic"
```

`all` runs the four seeds below, which are hexadecimal; a comma-separated list runs others. It builds
`S0DemoFixture.CreateApproved()` with Balanced mentality and the seed replaced, attaches one observer through
`MatchSession.AttachTickObserver`, and calls `TickOnce()` until `MatchEnded`. It then applies the §3 triggers and the §4 clip, half and
bridge rules, and the §7 save test. Two test-only engine seams check the save test against the truth: the keeper's claim state
and the touch trace. The rule itself uses published events only.

The first measurement (v0.1–v0.7) used an uncommitted program. The instrument gives the same scores, counts and drawn times. It does
not repeat two of that program's results: the xG figures (§2 R4, §3) and the tick-by-tick check of the §4 rule and transport model.

| Seed | Score | Shots | Save attempts | Yellow/red cards | s |
|---|---|---:|---:|---:|---:|
| `9E3779B97F4A7C15` | 4–5 | 40 | 18 | 0/1 | 41.8 |
| `5A5A5A5A` | 3–12 | 51 | 27 | 0/1 | 38.3 |
| `11` | 6–12 | 50 | 21 | 2/0 | 43.1 |
| `22` | 6–11 | 42 | 20 | 2/0 | 41.5 |

`S0DemoFixture` passes `gkHeadingEnabled: false`, but the engine enables keepers by default and `MatchSession` only
ever switches them on, so keepers were active. A repeat with `true` gave the same events in all four matches and
is not counted as extra evidence.

| Seed | Touches within 3 s of an opposing shot | "Save" | "Keeper contact" |
|---|---:|---:|---:|
| `9E3779B97F4A7C15` | 10 | 6 | 4 |
| `5A5A5A5A` | 15 | 13 | 2 |
| `11` | 12 | 10 | 2 |
| `22` | 11 | 8 | 3 |

These counts are before the "no goal within 2 s" and "repeats within 1 s" conditions of §7.

## Version history

| Version | Date | Notes |
|---|---|---|
| 0.8 | December 24, 2026 | Second PR #602 review (§10): shown and internal request state separated, "Save" needs an unbroken link to the shot, mentality handling separated from activation, measurement instrument committed. No change to levels, constants or counts. |
| 0.7 | December 23, 2026 | Use the substitution text now shipped in the client instead of draft wording (§5.3, §5.4, tests). No design change. |
| 0.6 | December 23, 2026 | Owner condition on the lead: substitution waiting, made and expired must be distinguishable; adds separate end reasons (§5.3, §5.4, tests). |
| 0.5 | December 23, 2026 | Owner reconfirmed the 15-second lead with its effect on substitutions stated (§8 Q2). No design change. |
| 0.4 | December 23, 2026 | Codex review corrections (§10): team-only goals, save-row release, substitution steps, half limits, name source. No change to levels, constants or counts. |
| 0.3 | December 23, 2026 | Advisor review corrections (§10): transport steps, stateless rule, revised Extended, spoiler surfaces, speed evidence, test plan, next steps. |
| 0.2 | December 23, 2026 | Record the owner's answers to §8; correct the depth phase's position (after PM-3, not directly after PM-2). No design change. |
| 0.1 | December 23, 2026 | Initial Gate A audit, four-match measurement, fixed-lead rule, draft Gate B, Gate C sketch, owner questions. Not independently reviewed. |
