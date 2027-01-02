# System XI — S0 Binding Contracts

**Created:** October 3, 2026\
**Last Updated:** December 29, 2026\
**Version:** 0.17\
**Status:** REVIEWED IMPLEMENTATION CONTRACT — TO BUILD; Gate I PASS (journey §14.11). W13.2 setup amendment owner-approved November 23, 2026.\
**Purpose:** complete the S0-I-001/002/003 implementation inputs for the owner-approved directions.\
**Journey authority:** [S0 packet §14](ux-s0-pm1-journey.md#14-gate-i--p5b-implementation-handoff)\
**Execution authority:** [detailed plan](ux-detailed-plan.md) §5, Gates I/J

## 1. Authority and audited boundary

This is a reviewed client implementation contract against audited `main`
`3429fafdf998eaeee9b63bfb356c68c02679d761` (#477). It implements no API, fixture,
catalogue or screen. The owner approved distinct demo squads, 100–200% text size and
the client formatter on October 3 (journey §14.10). That approval supplies direction;
the concrete allocations passed final handoff review in journey §14.11. APPROVED specs remain
authoritative. Exact class/file names below are proposed landing names, not existing symbols.

**W13.2 setup amendment, November 23, 2026.** Asked directly whether to add the home
marking-scheme selector and its four labels to S0 Tactics Setup, the owner replied,
“Approve the selector and labels.” The selector sets Home's kickoff scheme and offers
Mixed (default), Zonal, and Man-oriented. The four approved roles appear in the base
copy register below.

Audited source: `MatchSetup` accepts both squads; `MatchSession.BootEngine` calls
`ConfigureSquads`; engine `LineupSelector` selects the XI/bench; `PlayerIdsByAgentId`
copies identity at boot/fixture cadence. `LiveMatchStreamer.TickOnce` drains commands,
runs the engine and observer, captures the frame under `_tickGate`, then publishes it
under `_lock`. `LiveAgentCue` carries discipline, bench-origin and keeper cues but no
player id. `MatchRoster`/`RosterShirtNumbers` supply slot ordinals. `ILocalizer` exists;
`Localizer`/`TemplateCatalogue` do not. #49 FR-LC-019 records a read-only presentation
settings boundary, without an implemented options store or a scale notification.

The four screens, five navigation moves, current immediate-substitution semantics,
command-outcome adapter and analytics-health contract stay in journey §§14.2–6.

## 2. S0-I-001 — demo fixture and synchronized identity

### 2.1 Immutable content and engine selection

P5b owns **TO BUILD `S0DemoFixture` revision 1**, in gate-compiled client content,
consumed by the setup builder in the same landing. It provides two `Squad` values
and a player-id lookup for authored demo shirt metadata. Home/Away remain the team
display names; no real club affiliation is implied. The following synthetic players
have owner-approved names; they are synthetic fixture content, not professional-player data.

**Name-list approval:** Anton Zymin replied “Approved” on October 3, 2026 at
21:06:28 America/Los_Angeles (October 4, 04:06:28 UTC), directly answering the
request to approve these 36 demo names at PR #478 head
`96f16ba9d7f5b87210ab23796d8c8ea5dddcda38`. The table is unchanged from that head.
All names are short; separate long-name, pseudo-text and 200% stress fixtures remain
required. Final handoff review passed in journey §14.11; runtime proof remains due.

Each row is a squad-local record index, never a pitch/bench command index. Home
`ClubId = 1`, away `ClubId = 2`; derive each id with #27's existing
`clubId * PlayerDatabaseConstants.CLUB_SQUAD_SIZE + localIndex` rule. Age is 25;
canonical attributes use `PlayerAttributes.CreateDefault()` (31 attributes at 10,
weak foot at 3). Position is the exact `PlayerPosition` enum below. Names are
`FirstName`/`LastName` in the existing records; only shirt metadata is new client content.
The shared defaults intentionally avoid an additional tuning pass or roster RNG draws.

| Local index | Position | Home first / last name | Away first / last name | Authored shirt (both teams) |
|---|---|---|---|---:|
| 0 | Goalkeeper | Alex / Rowan | Casey / Brooks | 1 |
| 1 | Defender | Ben / Calder | Drew / Ellis | 2 |
| 2 | Defender | Chris / Vale | Evan / Reed | 3 |
| 3 | Defender | Daniel / North | Finn / Hayes | 4 |
| 4 | Defender | Eli / Mercer | Gray / Nolan | 5 |
| 5 | Midfielder | Felix / Arden | Hugo / Wells | 6 |
| 6 | Midfielder | George / Lane | Isaac / Cole | 7 |
| 7 | Midfielder | Henry / Moss | Jamie / Quinn | 8 |
| 8 | Midfielder | Ian / Parker | Kai / Foster | 9 |
| 9 | Forward | Jordan / Bell | Leo / Marsh | 10 |
| 10 | Forward | Kit / Dawson | Morgan / Blake | 11 |
| 11 | Goalkeeper | Liam / Hart | Noah / Finch | 12 |
| 12 | Defender | Miles / West | Owen / Stone | 13 |
| 13 | Defender | Nico / Hale | Perry / Ward | 14 |
| 14 | Midfielder | Oliver / Shaw | Remy / Cross | 15 |
| 15 | Midfielder | Pat / Linden | Sam / Rivers | 16 |
| 16 | Forward | Robin / Ash | Taylor / Dale | 17 |
| 17 | Forward | Theo / Fox | Will / Heath | 18 |

The engine remains the only lineup selector. Do not derive a pitch or bench address
from these rows or shirts, or invoke a parallel selection algorithm in the client.
Validate unique ids across the pair, complete/nonblank names, valid attributes/positions,
and one positive, unique shirt per player within each team before session creation.
Copy mutable `PlayerRecord` values into the admitted fixture; expose no mutable content
to a presenter. Actual engine boot must prove that the fixture fills its required XI
and seven bench places. Configuration failures are developer/content admission failures,
not a new player-facing retry path. No squad editor, roster generation or save UI is added.

Keep seed 1, home Human, away AI/default profile, heading disabled and the existing
Balanced tactic with only the chosen home Mentality changed (journey §14.2).
Names/shirts do not enter gameplay. Supplying squads changes the setup and can change
simulation outcomes despite identical numeric defaults. Gate J records fixture revision,
content SHA-256, setup/head and repeatability, and compares that setup with the former
no-squad setup at the same seed/manager/tactic/heading inputs. Report changes; do not tune
gameplay or replace the frozen engine corpus as part of this UI landing.

### 2.2 Published identity and ownership

| Carrier / producer | Required fields and publication rule | Consumer |
|---|---|---|
| TO BUILD session boot roster descriptor | Copy `PlayerIdsByAgentId()` once after configured engine boot and before playback. Retain the team/bench-origin-to-player-id entries and fixture identity; do not treat the full mapping as permanently one-to-one. Arrays are privately owned immutable copies. | setup/session composition → host-free roster presenter; bench candidates |
| TO BUILD scalar engine observation | A read-only `AgentPlayerId(agentId)` observation over `_slotPlayerIds` for valid on-pitch slots, consumed only by the frame capturer under the tick gate. No allocation, writes, selection or change notification. Land producer and consumer together. Preserve the boot-only copy accessor's cadence. | `LiveMatchStreamer.CaptureFrame` |
| TO BUILD per-agent frame cue | Extend `LiveAgentCue` with the current `PlayerId`, sampled with its existing position/discipline/bench/keeper cues in the same captured frame. Neutral matches retain `NO_PLAYER_ID`; zero remains a valid id. Update every cue constructor/test producer explicitly. | `LiveFrameLatch` → host-free identity/render projection |
| TO BUILD resolved presentation identity | Session-scoped team id, command slot, player id, first/last name, authored shirt and current frame keeper/substitute cues; name/shirt lookup is immutable content. Pitch marker number and chooser label resolve from this same identity. | pitch, outgoing chooser, retained request records, report history |

The descriptor is a boot input, not a new live getter for Unity. A new session always
gets a new descriptor, latch and presenter. The UI acquires one accepted frame and
uses it throughout a presentation refresh; it never pairs a live engine copy or boot
occupant with cues from another tick. No additional mutable occupant store is admitted.
Extend the existing projection to use authored player shirts for the S0 fixture;
retain slot-ordinal behavior explicitly for neutral reference clients. `MatchRoster`'s
constant team metadata remains valid; its cached slot shirt is not S0 player metadata.
Do not globally change the browser reference client's identity policy incidentally.

Identity is discrete, never interpolated. If a slot's previous/current frame player ids
differ, use the current identity and snap that slot's position to the current sample
rather than blending two different players. At unchanged identity keep the existing
interpolation behavior. Sent-off/keeper/substitute decisions use that current frame.

An outgoing option's payload remains the engine's zero-based on-pitch slot. An incoming
payload remains the zero-based bench index; its player id comes from the boot descriptor,
and its displayed bench number is index + 1. Exclude used bench indices using current
`AgentCues.BenchSlot`, sent-off/replaced outgoing slots and the existing cap; do not
deduplicate by player id, because a used player's bench-origin id remains in the engine.

### 2.3 Pending, Applied and replacement

At Submit snapshot the resolved outgoing and incoming identities beside the full command
payload in the local request record. These immutable names/shirts label that request
through Pending/Applied/Refused/Not applied and report entry; later occupants cannot
rewrite history. Revalidate staging against the latest accepted frame before dispatch.
No predictive identity replacement occurs on selection, enqueue or Pending.

Applied comes from the driver log (§14.5). Current pitch/chooser identity changes only
when the accepted frame carries the engine's new occupant. A log may be observed before
its corresponding frame: keep the old current occupant until that frame arrives, while
showing the evidenced outcome with the request's retained identities. Do not patch the
frame or invent a second identity owner to erase that interval. Refusal/send failure
changes no occupant. Missing/mismatched identity in an admitted S0 fixture is an integration
failure to fix before acceptance, not permission to fabricate a name or borrow a slot shirt.

I-Q09/I-Q14 at J must exercise home/away mapping, used bench-origin duplication, keeper
replacement, skipped/repeated frames, immutable old request labels and a second fresh
session. The identity landing consumes every new read surface in that same landing.

## 3. S0-I-002 — read-only presentation scale

P5b/#38 owns **TO BUILD `S0PresentationConfiguration`**, passed at shell construction
to host-free presenters/layout decisions and thin Unity bindings. Its scale is a finite
`float` multiplier in inclusive [1.0, 2.0], default 1.0; 1.5 and 2.0 are required QA
points. Reject invalid supplied configuration at composition;
do not silently clamp or infer it from display zoom. Freeze it for the shell lifetime.
This consumes FR-LC-019's read-only boundary locally without implementing Wave-8 option
content or contrast/input-assist settings. Never send scale to the sim.

**Options (owner request, December 29, 2026).** The career Main Menu's Options pop-up offers 100, 125, 150,
175 and 200%. The choice is stored as a whole percentage in PlayerPrefs, under `SystemXI.TextSize`. It is a
client setting and never part of a save. Choosing Done with a new size stores it and reloads the scene. That
disposes the old shell, with its views and generated sprites, and constructs a new one; the scale of a running
shell never changes. At composition the stored percentage is used only when it is one of the five offered
sizes. Otherwise the scene's authored scale applies, so a missing or edited setting cannot stop the client.
No #49 notification is used.

For base text size `b` (client units) and scale `s` (unitless), apply `b * s` consistently:
e.g. 16 at 1.5 yields 24, and 16 at 2.0 yields 32. Keep text autoshrink off; do not cancel
the selected scale to make a panel fit. Measure laid-out text with the packaged fonts.
Padding/row heights must accommodate that measured text and the focus ring.

| Surface | Binding/reflow contract |
|---|---|
| MM / TS | Scale headings, instructions, Mentality names/effects, reasons and actions. Wrap labels; setup choices and Start/Back stay reachable with vertical scroll. No truncation of the selected effect. |
| MV header / playback | Scale team/score/period/minute/speed/current-value/reason text. Wrap context rows; preserve score/state and report/playback actions. Hide unavailable clock/score as already mapped. |
| Pitch | The pitch keeps its aspect ratio and world coordinates and is framed between the bar and the bottom strip. Every player is a circle on the rendered position, never displaced. Circles follow the text size and the window size up to 3.5 m of pitch; below 22 px all numbers are hidden together. The strip gives a player's full description on hover or focus. |
| MV drop-downs and windows / history / statistics | Scale action/reason/outcome/header/table text. Drop-downs stay inside the window and scroll. The three window columns stack when the measured width cannot fit them. Wrap names/outcomes, keep retained disclosures and focus, and use a shared Home/Away table snapshot. |
| Both modals | Scale title, option/name/shirt/bench labels, effects, comparison, reasons, Submit/Cancel. Content scrolls inside the viewport; focused control scrolls into view. Full-viewport backdrop blocks the background regardless of content height. |
| PR | Scale result/score/health/table/partial disclosure/Return. Wrap and scroll; Return stays outside partial disclosure. |

At 100% and 1920×1080 / 2560×1440 retain H's whole-pitch-without-scroll target;
1366×768 permits vertical scroll. Enlarged/expanded text may scroll at any size.
No horizontal clipping, hidden primary action, focus-ring overlap or inaccessible modal
commit is acceptable. Reflow preserves journey §14.3's logical order and focus target;
frame refresh never resets scroll/disclosure. Display zoom is a separate recorded input.
Gate J verifies all three dimensions at 100/150/200%, expanded pseudo text, long names,
all states and both modals with actual fonts; H's browser evidence is not that result.

## 4. S0-I-003 — copy schema and fixed formatting context

### 4.1 Composition and validation

P5b owns **TO BUILD `S0CopyRole`, role schema and `S0CopyFormatter`** in gate-compiled
client code, consumed by all four presenters. The composition injects one L2 `ILocalizer`,
admitted immutable content and number-format provider for the entire shell. Initial shipped
content uses `LocaleId.BaseLocale` (`en`) and the single read-only provider
`NumberFormatInfo.InvariantInfo`, fixed for the shell lifetime and recorded in evidence.
No platform-culture lookup or provider fallback is required for S0; never parse
`LocaleId.Value` as a platform culture name. Future selected locales need an explicit locale-to-provider
admission mapping and valid base coverage before admission; no locale menu is added.

Each role has exactly one `ui.s0.*` key and one argument schema below. Static roles have
no arguments. Dynamic roles resolve the complete pattern with `ILocalizer.Resolve`,
then format with the bound provider. Resolved label/name strings are arguments, never
keys; format them once, not recursively. No `Render` request, producer tag, RNG draw or
English sentence assembly is used. Name components occupy distinct string arguments so
authored patterns can order them. A formatter receives typed values, not an untyped
caller-supplied format string. Status words are in each complete outcome pattern; separate
status badges must use the matching status key and never replace the sentence's status.

Client build lint validates every authored selected/base S0 pattern before publication:
exact required argument-index set (reordering/repetition allowed), escaped braces,
and permitted specifiers. Strings allow `{i}` only; nonnegative integers allow `{i}`
or `{i:D}`; display floats allow `{i:F1}`. No alignment/padding specifier or arbitrary
format is admitted. Zero-argument labels may contain only escaped literal braces.
Missing/extra indices, mismatched specifiers, malformed braces or missing base roles
fail the content build; a rejected candidate is never published. Absent translations
are allowed with valid base coverage and use L2's KD-5 fallback. Runtime invalid-pattern
retry is not allocated: `Resolve` exposes neither provenance nor a base lookup.
Client schemas/tests do not become dependencies of generic `localization`.

### 4.2 Static role/key register

All keys in this table have the prefix `ui.s0.`. Every listed suffix is a separate
zero-argument role and key; slash-separated entries below are exact suffix → base-copy
pairs, not runtime alternatives. System XI remains brand text. Diagnostic exception
messages, prototype controls/captions and synthetic/captured-data warnings do not ship.

| Copy family | Exact suffix → base label |
|---|---|
| headings | `heading.menu` → From the touchline; `heading.setup` → Tactics Setup; `heading.report` → Post-Match Report; `heading.changes` → Home team changes; `heading.statistics` → Match statistics |
| entry/context | `context.menu` → Manage the home side in one demo match. The opponent is AI-managed.; `context.setup` → You manage Home. Away is AI-managed.; `context.mentality_choice` → Home Mentality — choose one |
| setup marking | `context.marking_scheme` → Home marking scheme — choose one; `marking.mixed` → Mixed; `marking.zonal` → Zonal; `marking.man_oriented` → Man-oriented |
| navigation | `action.demo` → Play a demo match; `action.start` → Start match; `action.back` → Back; `action.report` → View match report; `action.return` → Return to main menu |
| playback | `action.slower` → Slower; `action.pause` → Pause; `action.resume` → Resume; `action.faster` → Faster |
| staging | `action.mentality` → Change Mentality; `action.substitution` → Make substitution; `action.submit` → Submit change; `action.cancel` → Cancel; `action.close` → Close; `action.compare` → Compare all seven Mentalities; `dialog.mentality` → Change Home Mentality; `dialog.substitution` → Make Home substitution |
| fields/tags | `field.requested_mentality` → Requested Mentality; `field.outgoing` → Outgoing home player; `field.incoming` → Incoming bench player; `tag.current` → Current; `tag.requested` → Requested |
| staging instructions | `context.submit` → Choose a change, then submit it. Your team changes only when you see Applied.; `context.substitution` → Choose a player by name and shirt number, then an unused bench player. The substitution waits for the next eligible stoppage; with no windows left in the first half, it waits for half-time. |
| state | `state.waiting` → Waiting for first frame; `state.clock_waiting` → Clock awaiting first frame; `state.first_half` → First half; `state.second_half` → Second half; `state.full_time` → Full time; `state.paused` → Paused; `state.score_unavailable` → — |
| identity | `team.home` → Home; `team.away` → Away; `team.home_short` → H; `team.away_short` → A; `identity.goalkeeper` → goalkeeper |
| outcomes | `status.pending` → Pending; `status.applied` → Applied; `status.refused` → Refused; `status.not_applied` → Not applied; `status.send_failure` → Send failure; `heading.feedback` → Change request feedback |
| availability | `reason.waiting` → Match starting — controls unavailable until the first frame.; `reason.ended` → Match ended — playback and team changes are unavailable.; `reason.slowest` → Already at real time — slower is unavailable.; `reason.fastest` → Already at the fastest speed — faster is unavailable.; `reason.mentality_pending` → Mentality request pending — another request is unavailable until resolved.; `reason.substitution_pending` → Substitution request pending — another request is unavailable until resolved.; `reason.substitution_cap` → All substitutions used.; `reason.no_pair` → No legal outgoing player and unused bench player pair is available.; `reason.keeper_out` → Unavailable — a goalkeeper can only be replaced by a goalkeeper.; `reason.keeper_in` → Unavailable — a goalkeeper can only come on for the goalkeeper.; `reason.keeper_on_way` → Unavailable — a replacement goalkeeper is already on the way.; `reason.choice_changed` → This choice is no longer available. Choose an available player.; `reason.resume` → Resume to apply pending requests. |
| disclosures/end state | `action.partial` → Partial statistics — incomplete |
| statistics labels | `statistics.column` → Statistic; `statistics.goals` → Goals recorded; `statistics.possession` → Possession %; `statistics.territory` → Territorial %; `statistics.fouls` → Fouls; `statistics.yellow` → Yellow cards; `statistics.red` → Red cards; `statistics.offsides` → Offsides; `statistics.corners` → Corners; `statistics.throw_ins` → Throw-ins; `statistics.goal_kicks` → Goal kicks; `statistics.substitutions` → Substitutions; `statistics.xg` → Expected goals (xG); `statistics.caption` → Match statistics; `statistics.loose_ball` → Possession shares include loose-ball time; the two teams need not total 100%. |
| pitch/context | `pitch.waiting` → Pitch appears after the first frame.; `pitch.description` → Home attacks right, away attacks left. A white outline marks a substitute. |
| home result | `result.win` → Win; `result.draw` → Draw; `result.loss` → Loss |
| match action (December 28, 2026) | `action.watch` → Watch match; `action.simulate` → Simulate; `action.windows` → Windows; `action.changes` → Team changes; `action.statistics` → Statistics; `action.arrange` → Arrange; `action.move_up` → Move up; `action.move_down` → Move down; `action.move_left` → Move to the left; `action.move_middle` → Move to the middle; `action.move_right` → Move to the right; `action.hide_window` → Hide this window; `action.reset_windows` → Reset all windows |
| match context (December 28, 2026) | `context.windows_all` → Every window is shown. |
| match window (December 28, 2026) | `window.home_formation` → Home formation; `window.home_lineup` → Home line-up; `window.home_statistics` → Home statistics; `window.home_bench` → Home substitutes; `window.away_formation` → Away formation; `window.away_lineup` → Away line-up; `window.away_statistics` → Away statistics; `window.away_bench` → Away substitutes; `window.events` → Match events |
| match heading (December 28, 2026) | `heading.lineups` → Line-ups |
| match formation (December 28, 2026) | `formation.f442` → 4-4-2; `formation.f433` → 4-3-3; `formation.f4231` → 4-2-3-1 |
| match lineup (December 28, 2026) | `lineup.shirt` → No.; `lineup.player` → Player; `lineup.status` → Status; `lineup.goalkeeper` → Goalkeeper; `lineup.yellow` → Yellow card; `lineup.sent_off` → Sent off; `lineup.came_on` → Came on; `lineup.available` → Available |
| match event (December 28, 2026) | `event.minute` → Minute; `event.text` → Event; `event.none` → No goals, cards or substitutions yet. |

Mentality mapping is exhaustive over the existing seven-value enum, not enum ordinal
arithmetic or raw `ToString()`. Each row supplies two static roles under `ui.s0.`:

| Enum value | `mentality.<suffix>` label | `effect.<suffix>` base sentence |
|---|---|---|
| VeryDefensive | `very_defensive` → Very Defensive | `very_defensive` → Least risk in on-ball choices; deepest defensive line. |
| Defensive | `defensive` → Defensive | `defensive` → Less risk in on-ball choices; deeper defensive line. |
| Cautious | `cautious` → Cautious | `cautious` → Slightly less risk in on-ball choices; slightly deeper defensive line. |
| Balanced | `balanced` → Balanced | `balanced` → Standard risk in on-ball choices and standard defensive line. |
| Positive | `positive` → Positive | `positive` → Slightly more risk in on-ball choices; slightly higher defensive line. |
| Attacking | `attacking` → Attacking | `attacking` → More risk in on-ball choices; higher defensive line. |
| VeryAttacking | `very_attacking` → Very Attacking | `very_attacking` → Most risk in on-ball choices; highest defensive line. |

### 4.3 Dynamic role/key register

All keys again have prefix `ui.s0.`. `S` = resolved label or authored name string;
`I` = nonnegative integer; `F` = finite display float. Minute uses journey §14.4's
physics-tick helper. Speeds use the existing ladder; caps/bench counts use owner constants.
For identity below `P = (team label S, first name S, last name S, shirt I)`; a `P`
expands to four arguments, never an opaque string assembled by Unity.

| Suffix / consumer | Argument indices/types | Complete base pattern |
|---|---|---|
| `setup.ready` | 0 Mentality S | Ready to start with {0}. |
| `mentality.current` | 0 Mentality S | Current Mentality: {0} |
| `mentality.choice` | 0 Mentality S, 1 effect S | {0} — {1} |
| `scoreline` | 0 home I, 1 away I | {0} – {1} |
| `minute` | 0 minute I | Minute {0} |
| `speed` | 0 rung I | Speed {0}× |
| `speed_paused` | 0 rung I | Speed {0}× • Paused |
| `identity.player` | 0–3 P | {0}: {1} {2} — shirt {3} |
| `identity.player_keeper` | 0–3 P, 4 keeper label S | {0}: {1} {2} — shirt {3} — {4} |
| `identity.bench` | 0–3 P, 4 displayed bench I | {0}: {1} {2} — shirt {3} — bench slot {4} |
| `identity.bench_keeper` | 0–3 P, 4 displayed bench I, 5 keeper label S | {0}: {1} {2} — shirt {3} — bench slot {4} — {5} |
| `window.show` | 0 S | Show {0} |
| `lineup.name` | 0–1 S | {0} {1} |
| `lineup.join` | 0–1 S | {0}, {1} |
| `event.incomplete` | 0 I | Match events stopped at minute {0}. Later goals, cards and substitutions are not listed. |
| `event.goal` | 0 S | {0}: goal |
| `event.yellow` | 0–2 S | {0}: yellow card for {1} {2} |
| `event.red` | 0–2 S | {0}: {1} {2} sent off |
| `event.substitution` | 0–3 S | {0}: {1} {2} on for {3} |
| `pitch.marker` | 0 shirt I | {0} |
| `pitch.player_description` | 0–3 P | {0}: {1} {2} — shirt {3}. |
| `pitch.substitute_description` | 0–3 P | {0}: {1} {2} — shirt {3}. Applied substitute. |
| `pitch.keeper_description` | 0–3 P | {0}: {1} {2} — shirt {3}. Goalkeeper. |
| `pitch.keeper_substitute_description` | 0–3 P | {0}: {1} {2} — shirt {3}. Goalkeeper. Applied substitute. |
| `substitutions.used` | 0 used I, 1 cap I | Substitutions used: {0} / {1} |
| `feedback.earlier` | 0 earlier count I | Earlier change feedback ({0}) |
| `result.home` | 0 home result S | Full time — Home result: {0} |
| `statistics.incomplete_live` | 0 cutoff minute I | Statistics stopped at minute {0}. The match continues; these figures are incomplete. |
| `statistics.incomplete_final` | 0 cutoff minute I | Statistics incomplete — stopped at minute {0}. Final score remains available. |
| `statistics.partial_caption` | 0 cutoff minute I | Partial statistics — stopped at minute {0} — incomplete, not full-match totals. |
| `value.integer` | 0 statistic I | {0:D} |
| `value.decimal` | 0 statistic F | {0:F1} |
| `value.percentage` | 0 already-projected percentage F | {0:F1}% |

Outcome keys have complete sentences, not concatenated status/detail fragments.
Mentality keys take `0 Mentality S`, plus `1 minute I` only for Applied.
Home-only substitution keys take these **flat typed arguments** from the immutable
identity components captured at submission: `0 outgoing first name S`, `1 outgoing
last name S`, `2 outgoing shirt I`, `3 incoming first name S`, `4 incoming last name S`,
`5 incoming shirt I`, `6 displayed bench I`, plus `7 minute I` only for Applied.
No preformatted `identity.player` result is nested in an outcome pattern. Translators
can independently order both players' name components and every numeric field; no
repeated team prefix is needed in the home-team change context. Caches retain the
typed components and final role output without rewriting old request identities.

| Suffix | Complete base pattern |
|---|---|
| `feedback.mentality_pending` | Pending — Mentality: {0} — waiting to be applied. |
| `feedback.mentality_pending_paused` | Pending — Mentality: {0} — waiting; resume to continue. |
| `feedback.mentality_applied` | Applied — Mentality: {0} at minute {1}. |
| `feedback.mentality_refused` | Refused — Mentality: {0} — current Mentality unchanged. |
| `feedback.mentality_not_applied` | Not applied — Mentality: {0} — match ended before it could apply. |
| `feedback.mentality_send_failure` | Send failure — Mentality: {0} — request could not be sent; current Mentality unchanged. |
| `feedback.substitution_pending` | Pending — {0} {1} (shirt {2}) → {3} {4} (shirt {5}, bench slot {6}); waiting to be applied. |
| `feedback.substitution_pending_paused` | Pending — {0} {1} (shirt {2}) → {3} {4} (shirt {5}, bench slot {6}); waiting; resume to continue. |
| `feedback.substitution_accepted` | Accepted — {0} {1} (shirt {2}) → {3} {4} (shirt {5}, bench slot {6}); waiting for the next eligible stoppage. |
| `feedback.substitution_accepted_paused` | Accepted — {0} {1} (shirt {2}) → {3} {4} (shirt {5}, bench slot {6}); waiting for the next eligible stoppage; resume to continue. |
| `feedback.substitution_applied` | Applied — {0} {1} (shirt {2}) → {3} {4} (shirt {5}, bench slot {6}) at minute {7}. |
| `feedback.substitution_refused` | Refused — {0} {1} (shirt {2}) → {3} {4} (shirt {5}, bench slot {6}); substitution count unchanged. |
| `feedback.substitution_refused_cap` | Refused — {0} {1} (shirt {2}) → {3} {4} (shirt {5}, bench slot {6}); all substitutions are used; substitution count unchanged. |
| `feedback.substitution_refused_ended` | Refused — {0} {1} (shirt {2}) → {3} {4} (shirt {5}, bench slot {6}); the match had ended; substitution count unchanged. |
| `feedback.substitution_refused_keeper` | Refused — {0} {1} (shirt {2}) → {3} {4} (shirt {5}, bench slot {6}); a goalkeeper can only be replaced by a goalkeeper; substitution count unchanged. |
| `feedback.substitution_refused_sent_off` | Refused — {0} {1} (shirt {2}) → {3} {4} (shirt {5}, bench slot {6}); the outgoing player has been sent off; substitution count unchanged. |
| `feedback.substitution_refused_unavailable` | Refused — {0} {1} (shirt {2}) → {3} {4} (shirt {5}, bench slot {6}); one of these players is no longer available; substitution count unchanged. |
| `feedback.substitution_refused_windows` | Refused — {0} {1} (shirt {2}) → {3} {4} (shirt {5}, bench slot {6}); no substitution windows are left; substitution count unchanged. |
| `feedback.substitution_not_applied` | Not applied — {0} {1} (shirt {2}) → {3} {4} (shirt {5}, bench slot {6}); the request was cancelled or the match ended before it could apply. |
| `feedback.substitution_not_applied_ended` | Not applied — {0} {1} (shirt {2}) → {3} {4} (shirt {5}, bench slot {6}); the match ended before it could apply. |
| `feedback.substitution_not_applied_sent_off` | Not applied — {0} {1} (shirt {2}) → {3} {4} (shirt {5}, bench slot {6}); the outgoing player was sent off. |
| `feedback.substitution_send_failure` | Send failure — {0} {1} (shirt {2}) → {3} {4} (shirt {5}, bench slot {6}); request could not be sent; substitution count unchanged. |

**Gate J copy approval:** Anton Zymin replied “approve all” on October 28, 2026 at
12:10:36 America/Los_Angeles (19:10:36 UTC), directly answering a request to approve the nine
roles added in v0.7: `reason.keeper_out`, `reason.keeper_in`, `reason.keeper_on_way` (§4.2) and
the six `feedback.substitution_refused_*` rows above. The base copy is approved exactly as drafted
here and as shipped in `src/client-app/S0ScreenContent.cs` at PR #518 head `e4a0dec9`. Four optional
rewordings offered with the request were not adopted. This approves wording only; the J-04 visual
acceptance and the rest of Gate J remain due.

**Substitution outcome copy (v0.12, December 23, 2026) — wording APPROVED December 27, 2026.** Four roles are added:
`feedback.substitution_accepted`, `_accepted_paused`, `_not_applied_ended` and `_not_applied_sent_off`. A request reads
Pending until the engine accepts it, then Accepted until a stoppage. Accepted keeps the Pending badge, because nothing has
changed on the pitch. The generic `feedback.substitution_not_applied` row stays for a request that left the engine queue with no
observed cause. The owner asked for the fix on December 23, 2026. Anton Zymin approved the wording on December 27, 2026 (UTC),
replying “Yes” to “Do you approve this wording?”. The question quoted the new endings and described the paused one as also
telling the player to resume. The base copy stays exactly as drafted above and as in `src/client-app/S0ScreenContent.cs` at
PR #602 head `7b09a604`. This approves wording only; the messages have not been viewed in a running player.

Base-copy example: “Pending — Ben Calder (shirt 2) → Miles West (shirt 13, bench slot 2);
waiting to be applied.” This is a planned formatting fixture, not an executed outcome.
I-Q16 must cover every substitution outcome role, a translation pattern that reorders
each player's first/last names and shirt independently, and the Applied minute. Build
fixtures require indices 0–6 (0–7 for Applied), allow repetition, and reject a missing
name/number index, an extra index or a numeric specifier on a name. Name strings
containing braces remain literal argument data, never a second pattern to parse.
Use the fixed invariant provider in every S0 fixture; locale-provider mapping remains later work.

Accessible names match visible controls, using the same cached role output. Read-only
pitch descriptions use the complete name/shirt/cue roles; glyph-only status is forbidden.
Pointer hover/selection and the single keyboard pitch entry (journey §9.3, owner decision
October 8, 2026) only display a description; inspection never stages or dispatches a request.
This defines semantic text inputs, not an unimplemented Unity screen-reader bridge.
Presentation notifications, if consumed by the real binding, use these same outcome/state
roles; do not ship the prototype's separate unregistered announcement sentences.

### 4.4 Formatting lifetime and shipped-content proof

Resolve/cache static labels once per shell. Each presenter caches dynamic labels by
role and typed argument values; update only on actual argument changes. Formatting,
boxing and argument-array construction stay off unchanged render frames. Match teardown
clears identities, outcomes, match/report format caches and disclosure/focus state;
shell teardown additionally discards menu/setup caches and the formatting context.
No context replacement or revision signal is assumed. Do not retain one match's names
or outcome labels in the next match.

S0 client build lint validates the in-memory/compiled base catalogue inputs and the
published representation if packaging changes them. I-Q16 records matching validation,
package and loaded-content SHA-256 identities through the actual shell composition path.
For compiled content, identify the loaded package/build and canonical role/key/pattern
manifest derived from that package; a separate synthetic in-memory fixture is not proof
of which content shipped. This allocates client evidence tooling, not a new L2 external
loader. Separate negative fixtures prove malformed authored locale rejection, missing
base rejection and selected-key absence with KD-5 fallback. The client's S0 coverage
proof cannot close #49 ERR-049-005 for unrelated admitted static keys.

## 5. Consumed landing sequence and review matrix

| Landing | Producer + real consumer | Required evidence / boundary |
|---|---|---|
| Gate I contract/reference PR (#478) | This contract → journey component/QA mapping and implementer review | Technical review PASS at e8ffd89, journey §14.11. Main release follows landing of the recorded verdict; no runtime or merge approval. |
| #49 L2 | Generic immutable in-memory catalogue + `ILocalizer` implementation → its seam behavior tests; P5b later consumes the named implementation | Owning plan §6 and approved #49 FR-LC-007–011; KD-5; full ERR-049-005 construction coverage or owner-approved terminal-result fix and executable proof. No client schema in core, external files, locale release, a11y store or live locale replacement. |
| #470 shell foundation after I release | Existing shell foundation decisions → Unity roots | Refresh onto then-current main, close tracking, fresh CI and pinned Unity 6000.4.9f1 compile on PR head before merge. Foundation does not claim complete S0 screens/localization. |
| P5b lifecycle/identity slice | Authored fixture + engine observation/frame cue + session roster descriptor → setup/session, pitch and chooser/feedback identity projections | The shell coordinator consumes `MatchSessionLifecycle.CreateSession` / `Current` / `ClearSession`; the pitch renderer `MatchClientBehaviour` gains the TO BUILD `Attach(MatchSession)` / detach binding (journey §14.2). Remove internal/opt-in demo ownership. Land new identity producers with consumers, boot/substitution/reset tests and pinned compile. Do not introduce another unconsumed lifecycle prerequisite before the authorized binding. |
| P5b copy/scale/screens slice | L2 localizer + admitted S0 content/provider/configuration → formatter, all four presenters and Unity bindings | Full §4 schema/build admission/cache/package proof, §3 reflow; live command and analytics adapters from journey §§14.5–6. May combine with the preceding slice; localized screens wait for L2. |
| Gate J / remaining B8/B9b/B10 acceptance | Real client → I-Q01–19, actual host/cert evidence | Compile on exact PR heads before merge; actual controls, keyboard, identity, observer fault, all scales and glyph fallback, repeat match, cert evidence. CI shim/browser images do not replace this lane. |

### 5.1 Affected H/reference reconciliation

The following is the reviewed **implementation delta** from approved H v0.2 at
`a1044d5`. Approved sources, 23 image pairs, original walkthrough and actual G/H
approval records are preserved byte-for-byte. This draft changes no image approval.

| Approved reference | Reviewed reconciliation / Gate-J obligation |
|---|---|
| H substitution dialog and live Applied example, shirt 4 → 14 | Layout, staging and outcome semantics retained. Replace illustrative shirt-only options with §2's actual first/last name, authored shirt and bench identity. Incoming shirts are player metadata; a particular bench index is not automatically shirt 14. §3 requires complete wrapped/scrolled labels; I-Q09/16 proves actual mapping/layout at J. |
| H pitch markers / substitute legend | Shirt number inside the circle without an H/A prefix (owner decision J-08); the team key is the circle next to each team name. Keep an explicit substitute cue. Resolve shirt by current frame player id; complete name/shirt/cue text uses §4, without slot-number fallback. New occupant snaps as §2.2 specifies. |
| H long-name/pseudo and 200% stress views | Remain geometry references. The admitted S0 range is now 100–200%; real player labels, provider and font metrics consume §§2–4. Label/reflow contract reviewed at I; I-Q16/17 supplies runtime proof. |
| H synthetic analytics and omitted Substitutions row | Production adds the already-allocated #37 Substitutions row and drops prototype/capture qualifiers; frame score and Goals recorded remain distinct, faults retain explicit cutoff wording (journey §14.6). |
| G/H no-name and unallocated-maximum notes | Historical prototype limitations, superseded for the S0 target by the October 3 choices and this proposed contract. They are not a reason to defer S0 names to S1 or certify Unity scaling from browser exports. |

**Final review: PASS**, journey §14.11, reviewed PR #478 head e8ffd89 on October 4.
All three contracts and the complete journey mapping provide the required product behavior.
The owner-approved names and reference-delta dispositions need no revised H exports for
handoff; approved sources/images and approval records remain unchanged. This does not
approve an unseen named-player image or prove runtime layout/identity. S0-I-001/002/003
handoff decisions are complete; production consumers and I-Q01–19 remain TO BUILD/PLANNED.
Main's #470 Gate-I release follows #478 landing; fresh CI, exact-head pinned Unity compile
and the remaining client/host acceptance obligations still apply. No merge is authorized.

## Version history

| Version | Date | Notes |
|---|---|---|
| 0.1 | October 3, 2026 | Initial S0 binding-contract review draft against main 3429fafd: authored distinct-squad fixture, frame identity/bench/history publication, fixed 100–200% scale/reflow, static/dynamic typed copy register, fixed number-format context, L2/client consumption and packaging evidence, affected reference matrix. No source, approved assets, implementation proof or gate pass. |
| 0.2 | October 3, 2026 | PR #478 review corrections: flat typed substitution name/shirt/bench/minute arguments and planned I-Q16 reordered/negative build fixtures; one invariant S0 number-format provider; Attach assigned to the pitch renderer while the shell consumes lifecycle methods. Explicit acceptance of the proposed name list remains due. I IN PROGRESS; #470 blocked; no source, approved evidence or gate-pass change. |
| 0.3 | October 3, 2026 | Records Anton Zymin's explicit approval of the unchanged 36-name fixture list at 96f16ba. Separate long-name/pseudo/200% stress coverage remains required. Final contract/reference review remains due; I IN PROGRESS, #470 blocked, QA planned; no runtime, image or merge approval inferred. |
| 0.4 | October 4, 2026 | Final technical handoff review PASS recorded in journey §14.11 at e8ffd89; all three contracts/reference deltas reviewed. Main release follows #478 landing; implementation, Gate-J QA and exact-head Unity evidence remain due. No approved source/image or prior history change. |
| 0.5 | October 8, 2026 | Records Anton Zymin's October 8 decision to ship keyboard pitch player inspection (PR #489): pitch descriptions are read-only rather than noninteractive, shown on pointer or the single keyboard pitch entry of journey §9.3. Role register, copy and content hash unchanged. |
| 0.6 | October 15, 2026 | Match Flow §6.2.6 (PR #505): `context.substitution` says a request waits for the next eligible stoppage (half-time when no window is left in the first half), and `feedback.substitution_not_applied` covers a cancelled request as well as full time. No key, argument signature or binding changed. |
| 0.7 | October 21, 2026 | Gate J owner decisions of October 20, 2026 (J-01, J-02): three availability roles (`reason.keeper_out`, `reason.keeper_in`, `reason.keeper_on_way`) for goalkeeper-mismatched bench choices, and six `feedback.substitution_refused_*` rows (cap, ended, keeper, sent_off, unavailable, windows) naming the engine-typed refusal, each with the existing `SSISSII` signature. Register 141 → 150 roles. Base copy drafted for the owner's wording approval at Gate J. |
| 0.8 | October 28, 2026 | Records Anton Zymin's October 28 approval of the v0.7 base copy for all nine Gate J roles (three `reason.keeper_*`, six `feedback.substitution_refused_*`), unchanged. No key, argument signature, copy text or content hash changed. Visual acceptance and the remaining Gate J conditions are still due. |
| 0.9 | October 28, 2026 | Owner decision of October 28 (record `p5b-real-client-acceptance.md` §10): a control that opens content in place keeps one title with a ▸/▾ state glyph. The Match View statistics toggle shows `heading.statistics` instead of `action.statistics_open` / `action.statistics_close`, and the earlier-feedback and comparison toggles gain the glyph. Binding only: no key, signature, copy text or content hash changed; `action.statistics_open` stays registered but is no longer shown. |
| 0.10 | October 28, 2026 | Owner decisions of October 28 (record `p5b-real-client-acceptance.md` §11), copy approved by Anton Zymin in the same reply: `action.partial` becomes the report disclosure title “Partial statistics — incomplete” (was “Show partial statistics — incomplete”), shown with the ▸/▾ glyph in both states, so `action.statistics_close` is no longer shown; new `action.close` → Close for the pop-up Close control. A pop-up also closes on a click outside its frame. Register 150 → 151 roles; the catalogue content hash changes accordingly. No argument signature changed. |
| 0.11 | November 23, 2026 | Explicit owner approval for the Home marking-scheme selector and its four base-copy roles. Register 151 → 155 roles. |
| 0.12 | December 23, 2026 | Owner-requested substitution message fix: four `feedback.substitution_*` roles separate accepted from pending and name why a request was not applied, each with the existing `SSISSII` signature. Register 155 → 159 roles; the content hash changes. Wording pending owner approval. |
| 0.13 | December 27, 2026 | Owner approval of the four v0.12 substitution messages recorded. No key, copy, signature or binding changed; register stays at 159 roles. |
| 0.14 | December 28, 2026 | Owner request of December 28: round players, a pitch that fills the window with drop-downs, and movable windows when a match is simulated without watching. Adds the match action, heading, window, formation, line-up and event roles; `pitch.marker` is the bare shirt number; `speed`, `speed_paused` and `pitch.description` are shorter; ten roles without a use are gone. Register 159 → 194 roles; the content hash changes. **Wording pending owner approval.** |
| 0.15 | December 29, 2026 | PR #607 second review: `event.incomplete` says when the match events stopped after an observer fault. Register 194 → 195 roles; the content hash changes. **Wording pending owner approval,** with v0.14. |
| 0.16 | December 29, 2026 | Owner approval, given by the owner on December 29: the wording added or changed in v0.14 and v0.15, and the dark blue and yellow team circles. The owner also asked that the circles later follow the uniforms of the teams that play ([open-issues.md](../tracking/open-issues.md#team-uniform-colours)). No role changes. |
| 0.17 | December 29, 2026 | §3: the Main Menu Options pop-up, its PlayerPrefs setting and the scene reload replace "not an options menu" and "no persistence" (owner request; PR #607 fourth review). The scale stays fixed for the life of a shell. No S0 text role changed. |
