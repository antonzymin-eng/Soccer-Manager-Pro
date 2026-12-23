# System XI — Match highlights: Gate A audit and draft design

**Created:** December 23, 2026\
**Last Updated:** December 23, 2026\
**Version:** 0.2\
**Status:** GATE A RECORDED; GATE B DRAFTED; GATE C SKETCHED. Owner answered §8 on December 23, 2026: depth phase. Not independently reviewed; not approved for implementation\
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

## 2. Gate A — capability classification

Audited at `84eb8a3`. Labels are `ux-detailed-plan.md` §3.

| # | Element | Classification | Evidence |
|---|---|---|---|
| R1 | Goals, cards | `LIVE` | `GoalAwardedEvent`, `CardIssuedEvent` on the per-tick tap (`MatchEngine.TickLedgerCount` / `TickLedgerRecord<T>`) |
| R2 | Shots | `LIVE` on the tap | `ShotExecutedEvent` (0x01, Tier A). Observed 40–51 per match (§3). **Contradicts #37 §1.4** (see below) |
| R3 | Save attempts | `LIVE` on the tap | `SaveAttemptedEvent` (0x14, Tier A). Observed 18–27 per match (§3) |
| R4 | Chance quality | `FUTURE-BLOCKED` | `XgLocationModel` coefficients are illustrative. Every observed shot scored at least 0.12, so it does not separate good chances from poor ones |
| R5 | Per-tick frames | `DESIGNABLE` | `LiveMatchStreamer.CaptureFrame` builds an immutable frame every tick but keeps only the latest |
| R6 | Score, clock and period at the moment shown | `DESIGNABLE` | Carried by `LiveMatchFrame`; correct if the HUD reads the shown frame, not the newest one |
| R7 | Statistics at the moment shown | `DESIGNABLE` | `SessionMatchAnalytics.Publish()` reports the newest simulated tick, which would reveal a goal before it is shown (§5.4) |
| R8 | Commentary between highlights | `FUTURE-BLOCKED / SPEC-ONLY` | #48 `CommentaryRecorder` has no assembly. A plain event list from R1–R3 is `DESIGNABLE` now |
| A1 | Choose the viewing level | `FUTURE-BLOCKED` | No control, setting or `IntentKind`. It is playback state, never a `ManagerCommand` (client design §6.4) |
| A2 | Run faster than 10× between highlights | `FUTURE-BLOCKED` | `MatchViewerConstants.MaxLiveSpeedMultiplier` is 10; the Unity player's real ceiling is **unmeasured** (§6) |
| A3 | Tactics and substitutions during play | `LIVE` | `ManagerCommandQueue`, unchanged |
| C1 | Second per-tick observer | `FUTURE-BLOCKED` | `SetPostTickObserver` is set-once and `SessionMatchAnalytics` holds it. New consumers must compose there, not add a second engine tap (#48 F6) |
| C2 | Rendering and focus | `FUTURE-BLOCKED / HOST-UNVERIFIED` | No binding exists. The mixed Match View reruns full Gate J after a renderer change (plan §13) |

**Spec contradiction, not fixed here.** #37 §1.4 says the engine publishes no shot and no save event, and its
Appendix D defers shots and on-target statistics for that reason. The tap carries both. §1.4 needs an
ERR against #37 before those statistics are designed. This mode does not depend on that correction,
because it reads the events and not #37's statistics.

**Gate A result:** no phantom action. The one hard dependency is A2.

## 3. What a real match contains

Four full matches (324,000 ticks each) on the S0 demo squads at `84eb8a3`, through `MatchSession.TickOnce`
with an attached observer. Linux .NET 8, non-certifying, seeds `9E3779B97F4A7C15`, `5A5A5A5A`, `11`, `22`.
Method and rule code are in Appendix A.

| Level | Shown | Highlights per match | Mean | Drawn play at 1× (mean, range) |
|---|---|---|---:|---|
| Key | goals, red cards | 18, 17, 16, 9 | 15 | 3.5 min (2.1–4.2) |
| Extended | Key + save attempts | 24, 21, 26, 21 | 23 | 6.7 min |
| Comprehensive | Extended + all shots | 36, 25, 40, 36 | 34 | 11.4 min |

(10 s lead-in, 4 s after, gaps of 5 s or less bridged, 15 s lead; §4.)

- **The three levels separate on event type alone.** No chance-quality score is needed, so R4 does not
  block Extended.
- **Key is crowded because the engine scores too much:** 9–18 goals in these four matches. The recorded
  corpus figure is about 10 per match ([open issue](../tracking/open-issues.md#pm2-quick-sim-scale-mismatch)).
  Do not tune levels or windows against this goal rate.
- **A goal must be its own trigger.** Two of the 59 goals had no shot in the previous 10 s, so following
  shots alone would miss goals.
- Four seeds on one squad pair show feasibility. They are not calibration.

## 4. The core rule: the simulation runs a fixed lead ahead of the screen

A highlight is known only when its event happens, but it must be shown from the build-up. So in a
highlights level the simulation stays a constant **lead** ahead of what is shown:

```
s = simulated tick        p = shown tick        s = min(p + LEAD, last tick)
highlight(p) = a known trigger T has  T − PRE ≤ p ≤ T + POST
            or p is in a gap of ≤ BRIDGE after a highlight, with the next one already known
speed(p)   = highlight(p) ? selected playback speed : gap speed
```

Only triggers with `T ≤ s` are known. Therefore **LEAD ≥ PRE + BRIDGE is required**, not a preference.

| Constant (all provisional, `[GT]` when catalogued) | Start value | Unit, range |
|---|---:|---|
| `PRE` lead-in | 10 | match seconds, 5–20 |
| `POST` follow-through | 4 | match seconds, 2–8 |
| `BRIDGE` | 5 | match seconds, 0–10 |
| `LEAD` `[DERIVED]` = PRE + BRIDGE | 15 | match seconds |
| Gap speed | 30 | × real time, > 10, bounded by A2 |

**Worked example.** At 60 ticks/s, a goal at tick 100,000 gives a highlight from 99,400 to 100,240. When
99,400 is shown the simulation is at 100,300, so the goal has been known for 300 ticks. The next save is
at 101,000: its highlight starts at 100,400, a gap of 160 ticks (2.7 s). That is within `BRIDGE`, so play
is drawn straight through.

**Checked against the recorded matches.** With `LEAD = PRE`, no highlight tick was missed at any level. With
a lead 5 s shorter, 18,000 to 47,000 ticks were missed across the four matches, depending on the level. Without bridging,
Comprehensive had 11 gaps under 5 s, some of about 1 s, where the pitch would flash off and on; with it, none.

**Why not "simulate to the end of the highlight, hold, then play it back"?** That needs a rewind, a held
state distinct from a user pause, and separate handling when highlights overlap. The fixed lead only
moves forward and has no states. Overlaps merge by themselves.

## 5. Consequences

1. **Full match is unchanged.** Its lead is 0 and it takes the existing path.
2. **Match outcome is unaffected.** Levels change pacing and drawing only: no RNG, no snapshot field, no
   command. The same tick-stamped command log must give the same digest at every level (test in §7).
3. **Manager changes land up to 15 match seconds after the moment shown,** because they apply at `s`. That
   is about half a second of waiting between highlights, and up to 15 s of real time during one at 1×. A
   substitution may also execute at a later stoppage than the one on screen. The control says when it takes effect, and
   the outcome message appears when that moment is shown.
4. **Nothing may read ahead of the shown tick.** Score, clock, restart banner, event list, statistics,
   substitution outcomes and full time all follow `p`. Statistics use the newest publication whose
   through-tick is not after `p`: one publication per match second, kept for the length of the lead. Any surface
   reading the newest frame or `Publish()` directly is a spoiler defect.
5. **Pause** stops both ticks. Commands accepted while paused apply at `s`.
6. **Full time:** when the engine ends, `p` runs on to the last tick, then the report opens. Tactical input
   closes when the engine ends, even though play is still being shown. The reason text must not reveal the
   end early: "Changes are closed for the rest of this match."
7. **Changing level mid-match.** Full → highlights: simulate the lead first (900 ticks, about 0.1 s at the measured Linux
   rate). Highlights → Full: hold the simulation until the screen catches up. Between highlights
   levels nothing moves.
8. **Observer failure.** The streamer disarms a faulting observer. Triggers would then stop silently and
   the match would look empty, so the client must switch to Full match and say so.
9. **Memory is small.** Frames are already allocated each tick; keeping 900 of them is about 0.6 MB
   (697 B per tick measured, all allocations included).

## 6. Speed budget

| Level | At 10× between highlights | At 30× between highlights |
|---|---:|---:|
| Commentary only | 9.0 min | 3.0 min |
| Key | 12.2 min | 6.4 min |
| Extended | 15.0 min | 9.5 min |
| Comprehensive | 19.3 min | 14.0 min |

Means of the §3 matches, highlights drawn at 1×. With a 10× gap speed, Key takes longer than watching the full
match at 10× (9 min), so **the mode is not worth shipping without a gap speed well above 10×.**

- Linux ran these matches at 38–43 s each, four at once: about 125–140× real time.
- The pinned Unity host is **not measured** above 10×. Its certified median tick is 0.2328 ms, which would
  allow about 72×; the AI ticks cost more, so the real ceiling is lower.
- **First implementation task: measure sustained ticks/s in the Unity development player with pacing off,
  and frame time while it runs.** If it cannot hold 30×, the gap speed drops or the engine work in
  the headless-throughput entry in [open-issues.md](../tracking/open-issues.md) comes first.

## 7. Gate B — task flow (draft)

- **Entry:** Match View → **Match viewing** control beside playback speed. Also offered in Tactics Setup, so the
  first highlight is not missed.
- **Goal:** follow and manage a match in a few minutes without missing what decided it.
- **Levels:** Full match · Comprehensive · Extended · Key · Commentary only. Order is most to least shown.
- **Between highlights:** the pitch is not drawn (owner request). Score, clock, match progress and the event
  list fill the space, and tactics, substitutions, statistics and pause stay available in the same
  places.
- **During a highlight:** the normal pitch, at the selected 1×/3×/5×/10× speed. The speed control sets
  highlight speed only and is labelled that way in these levels.
- **Skip:** "Skip this highlight" moves on at gap speed. Its result still appears in the event list.
- **Blocked paths:** before the first frame and at full time the control is unavailable with a reason; an
  observer failure switches to Full match with a message (§5.8).
- **Back/leave:** unchanged from S0.
- **Completion:** full time shown, then the existing Post-Match Report.

**Gate C sketch.** The pitch area keeps its size in both states, so nothing moves when a highlight starts.

```
┌ Rowan Town 1 – 0 Brooks City   63:24  Second half ─────────────┐
│ ┌ pitch area ────────────────────────┐ ┌ rail ───────────────┐ │
│ │  between highlights:               │ │ Pause  Speed 1×     │ │
│ │  63' Save — Brooks keeper          │ │ Viewing: Extended ▾ │ │
│ │  58' Yellow card — Dale            │ │ Mentality           │ │
│ │  41' GOAL — Fox  1–0               │ │ Substitution        │ │
│ │  ▓▓▓▓▓▓▓▓▓▓▓▓▓▓░░░░░░░  63'        │ │ ▸ Match statistics  │ │
│ └────────────────────────────────────┘ └─────────────────────┘ │
└────────────────────────────────────────────────────────────────┘
```

Gate D must cover: the event list as a screen-reader announcement (goals only, to avoid flooding), no
flashing transition and a reduced-motion variant, focus staying put when a highlight starts, 200% text, and
a highlight starting while a substitution or mentality dialog is open.

**Proposed code split** (names are proposals; no API exists):

| Piece | Home | Content |
|---|---|---|
| Highlight rule | `match-client-core` | Pure function of known triggers, `p`, level and constants (§4) |
| Trigger list | composed with `SessionMatchAnalytics` | Reads R1–R3 once per tick from the existing tap |
| Frame delay line and per-tick rate | `match-viewer` streamer | Publishes the frame `LEAD` ticks old and takes its rate from a supplied function, so it does not reference `match-client-core`; Full match keeps today's path |
| Level and gap constants | `MatchClientConstants` | §4 table |
| View | client presenter and Unity binding | Reads the shown frame only |

**Tests this needs:** no missed highlight tick for a scripted trigger list, home and away; same command log
gives an identical digest at every level; no surface shows a value newer than `p`; the shown tick never
goes back, including on a level change; `LEAD < PRE + BRIDGE` is refused at load; observer failure
falls back to Full match.

## 8. Owner decisions

Anton Zymin accepted all four recommendations on December 23, 2026 ("I agree with your recommendations").
They settle direction. They do not approve the provisional constants (§4), the code split (§7) or implementation.

| # | Question | Decision |
|---|---|---|
| Q1 | When is it built? | Depth phase, presentation tranche, alongside #48. The depth phase follows PM-3; its order is still roadmap D-15. The mode has no use in career matches before the staff system, and the goal rate makes Key crowded today. Take the §6 host measurement earlier if a host slot is free |
| Q2 | Is a change landing up to 15 match seconds after the moment shown acceptable? | Yes. Removing it means cutting the build-up or rewinding |
| Q3 | Are these five levels right, and which is the default? | Yes; default Full match, then remember the last choice |
| Q4 | Does the first version need real commentary (#48)? | No. Start with the event list; #48 fills the same space later |

## 9. Next steps

1. ~~Owner answers §8.~~ Done December 23, 2026.
2. Independent adversarial review of §§2–7.
3. Unity host speed measurement (§6).
4. Gates C–F, then a contract amendment to the client design (§5 phase, §6.4 wording) before code.

## Appendix A — measurement method

A scratch .NET 8 console program, not added to `src/`. It builds `S0DemoFixture.CreateApproved()` with
Balanced mentality and the seed replaced, attaches one observer through `MatchSession.AttachTickObserver`,
calls `TickOnce()` until `MatchEnded`, and writes a row for every shot, save attempt, goal and card. One
process per match, because `EventBus` is process-static.

| Seed | Score | Shots | Save attempts | Yellow/red cards | s |
|---|---|---:|---:|---:|---:|
| `9E3779B97F4A7C15` | 4–5 | 40 | 18 | 0/1 | 41.8 |
| `5A5A5A5A` | 3–12 | 51 | 27 | 0/1 | 38.3 |
| `11` | 6–12 | 50 | 21 | 2/0 | 43.1 |
| `22` | 6–11 | 42 | 20 | 2/0 | 41.5 |

`S0DemoFixture` passes `gkHeadingEnabled: false`, but the engine enables keepers by default and `MatchSession` only
ever switches them on, so keepers were active. A repeat with `true` gave the same events in all four matches and
is not counted as extra evidence.

The rule was replayed over those event ticks, revealing each trigger only once `T ≤ s`:

```python
# tr = sorted trigger ticks for the level; PRE, POST, BRIDGE, LEAD in ticks (60 per match second)
for p in range(1, END + 1):
    s = min(p + LEAD, END)
    known = [T for T in tr if p - POST <= T <= s]
    shown = any(T - PRE <= p for T in known)
    if shown: last_end = p
    elif prev: shown = any(p < T - PRE <= last_end + BRIDGE + 1 for T in known)
    highlights += shown and not prev; drawn_ticks += shown; prev = shown
```

"Missed" ticks are those inside a trigger's `[T − PRE, T + POST]` that the rule did not draw.

## Version history

| Version | Date | Notes |
|---|---|---|
| 0.2 | December 23, 2026 | Record the owner's answers to §8; correct the depth phase's position (after PM-3, not directly after PM-2). No design change. |
| 0.1 | December 23, 2026 | Initial Gate A audit, four-match measurement, fixed-lead rule, draft Gate B, Gate C sketch, owner questions. Not independently reviewed. |
