# UXP — Presentation, UI/UX, onboarding, saves, editor/modding, platform, online

Repo state: `main` a0275ee, read December 25, 2026. No tests or builds were run. FM claims: [S] = sourced (section 9), [GK] = general knowledge.

## 1. Verdict

- The biggest gap is not graphics. **A career player never sees a match.** Rounds resolve behind a "Working..." label (about 3 minutes per round on the pinned host, D-11) and return one scoreline: no scorers, cards, statistics or report. A watchable match exists, but only as a separate demo.
- The approved presentation specs (#46, #47, #48, #50, #51, #39) have no assemblies. #48 needs less than it looks: goals, cards, offsides and corners are already published.
- Several gaps have **no owner at all**: highlights/skip, replay in the client, "what stops Continue", tutorial, difficulty, delegation outside matches, search/links, in-game editor, modding. Every management screen is also ownerless: #38 says each is "a separate spec" and none has a number.
- Four shared pieces recur: a **saved match record**, **links to a player/club page**, **one settings store**, and an **attention rule**. Built once, they serve most of this list.
- FM parity is not worth chasing in 3D quality, consoles, mobile, online careers or crowd audio before PM-3.

## 2. Gap table

| ID | Gap | FM does | Our approved design | Built / live today | Class | Severity | Size | Recommend |
|---|---|---|---|---|---|---|---|---|
| UXP-01 | Career matches cannot be watched or managed | Every managed match can be watched [GK] | Deferred until staff #34 (roadmap:568, D-11); draft D-P7-6 PARKED | Career uses Home resolution only; Match View reached only from "Play a demo match" | DEFERRED | Critical | XL | PM-3 decision: split *watching* from *managing* (section 7, Q1) |
| UXP-02 | No post-match information in a career: no scorers, cards, stats, report | Full report, ratings, analysis [GK] | #38 §7.1 lists the report as buildable (ui-client-framework/section-7.md:17+); #37 approved | Engine fixture pumps only the #44 discipline tap (SeasonLoop.cs:1996); Home prints one scoreline (CareerScreenText.cs:48). Report exists for the demo | INERT | Critical | M | PM-3 first slice |
| UXP-03 | Match results are lost on load; no past-season tables, honours or records | Permanent history and records [GK] | #30 declines (ERR-030-013); #37 stores nothing (section-1.md:138); #46 stores a bounded inbox only | `MatchOutcomes` is session-only (SeasonLoop.cs:655-680); played fixtures show "Played", no score | NO-OWNER | Major | M | PM-3 |
| UXP-04 | Highlight modes, skip-to-event, instant result | Dynamic, key and other modes; click-through to a clip from a 2D overview [S1] | None. A search for "highlight" in #48, #38 and all UX docs finds no feature | Speeds are pause/1/3/5/10x (PlaybackSpeedLadder.cs). 10x means about 9 minutes per match | NO-OWNER | Critical once UXP-01 lands | L | With UXP-01 |
| UXP-05 | No replay in the client (goal replay, scrub, saved match) | Goal replays with chosen angles [S1] | #48 replays only commentary, and says scrub is the shell's (FR-MP-006) | `MatchReplayRecorder`/`HtmlReplayExporter` have no client caller; a command-log replay exists in `TickStampedCommandReplay.cs` | NO-OWNER | Major | M | Depth, with UXP-04 |
| UXP-06 | No text commentary, event feed or match timeline | Commentary and event feed [GK] | #48 T1/T2; the timeline and heatmap are required by master-plan amendment 02:18 | No #48 assembly. Heatmap bins exist in #37; the client never reads them | UNBUILT | Major | M | Depth; pull the goal/card timeline into UXP-02 |
| UXP-07 | 2D view only, markers and simple camera | 3D plus an improved classic 2D view [S2] | #48 T3 renderer; no graphics spec. 2D is the master-plan Stage 1 target | 2D pitch live in the demo. Full-screen pitch request open, undesigned (open-issues.md:326) | EXCLUDED (3D) | Moderate | XL | Accept 2D; close the full-screen request |
| UXP-08 | No sound at all | Crowd, effects, atmosphere [GK] | #51 approved; ERR-051-001 blocks its T0 | No audio code in `src/`; no `Assets/Audio` | UNBUILT | Moderate | L | Depth; UI, whistle and crowd loop first |
| UXP-09 | Calendar advances one click per day: 267 day clicks plus 38 rounds in the measured season | One Continue button runs to the next event; holiday mode [GK] | D-P7-3 day-granular (interactive-unity-client-design.md:748) | `SeasonLoop.AdvanceToNextFixtureDay` exists; the client calls only `AdvanceDays(1)` | DEFECT (design choice) | Major | S | Close-now |
| UXP-10 | No rule for what should stop Continue (injury, bid, deadline, unanswered item) | Must-respond items halt Continue [GK] | D-P7-4 "none" (:749). #46 has no action or deadline field; #35 answers by default on expiry | None | NO-OWNER | Major | S/M | PM-3 |
| UXP-11 | No inbox | Inbox is the hub; reworked in FM27 [S3] | #46 approved; five sources only: season, media, discipline, board, transfers (section-2.md:83) | None. Home shows one "last action" line, lost on load | UNBUILT | Critical for depth systems | L | PM-3 (match, injury, transfer items) |
| UXP-12 | Inbox has no source for injury, training, scouting, youth, staff, contracts, finance, national team or Living World | All raise items [GK] | Not in `SourceTag`; it is append-only, so extendable | n/a | NO-OWNER | Major | S each | Fix the list before #46 T0 |
| UXP-13 | No player or club profile; own players' attributes are shown nowhere | Profile pages everywhere [GK] | #38 §7.1 "Squad screen"; profile unnamed | Squad rows are name and position (CareerScreenText.cs:68); Transfers adds age, ability, value (:102) | NO-OWNER | Critical | M | PM-3 |
| UXP-14 | No search, links or bookmarks | Search bar [S4]; bookmarks, editable shortcuts [S3] | Command Palette mock-up "REFERENCE ONLY / DEFER" (ux-baseline-evidence.md:162) | `NavigationShell.Push(ScreenId)` takes no subject, so "open player 412" cannot be expressed | NO-OWNER | Major | M | Links PM-3; search Depth; bookmarks Later |
| UXP-15 | No keyboard shortcuts beyond focus movement; no remapping | Remappable [S3] | Bindings left to each journey (ux-shared-system.md:98) | Tab, arrows, Escape via legacy `Input` | NO-OWNER | Minor | S | Depth |
| UXP-16 | Sorting, filtering, comparing players | Dense sortable tables and views [GK] | T1 data table component | `UiDataTable.cs` exists; T3 owns long-table keyboard work. Career lists are text rows | UNBUILT | Major | M | PM-3, UI Toolkit only |
| UXP-17 | No settings screen or store | Preferences [GK] | #38 §4.4.1 owns one store (section-4.md:80); no roadmap item | Not built. Text scale 100-200% works but is a Unity inspector field (S0ScreensBehaviour.cs:33) | UNBUILT / INERT | Major | S/M | Close-now (see section 5) |
| UXP-18 | Accessibility: contrast, colour-blind modes, captions, screen reader | Larger fonts and three scaling levels in FM27 [S5] | Boundary FR-LC-019; content parked by D-14. No screen-reader text anywhere | Focus order, 200% reflow, contrast table: ahead of many games | DEFERRED | Moderate | M | Expose scale now; rest Later |
| UXP-19 | Languages | Many languages [GK] | #49 content tier not promoted | Renderer live, English only. Client font is Unity's built-in legacy font | DEFERRED | Minor before release | L | Later (D-14) |
| UXP-20 | No tutorial or first-season guidance | In-game guidance [GK] | None. Master plan lists a tutorial system (:904) and a numbered document | None | NO-OWNER | Major at release, Minor now | M | Later; contextual help per screen now |
| UXP-21 | No glossary or "why" explanations | Tooltips, FMPedia [GK] | "Explain at point of decision" (ux-experience-architecture §8) | Disabled reasons only | DEFERRED | Moderate | S | Depth, as part of each screen |
| UXP-22 | No difficulty or assistance choice | FM has no difficulty slider; club choice and delegation serve [GK] | One risk-table line (master-development-plan.md:1210) | None | NO-OWNER | Minor | n/a | Accept: reject AI handicapping |
| UXP-23 | No delegation (assistant picks team, training, contracts) | Staff responsibilities [GK] | Match delegation only (D-11), waits for #34 | Automatic XI is forced, not chosen | NO-OWNER | Major | M | With #34 |
| UXP-24 | New career: club only. No manager profile, league size or seed | Full setup, custom clubs, database choice [GK] | #47 FR-ED-022 collects seed, club count and club; D-P7-1 (:746) forbids seed entry | `NewCareerSetup` live | DEFERRED | Moderate | S/M | PM-3 (name and club count) |
| UXP-25 | Save slots: one autosave shared by all careers, three manual, no name or delete. Starting a career overwrites the previous career's only autosave with no confirmation | Many named and rolling saves [GK] | D-P7-2 (:747); master plan promised unlimited (:848) | Live. `StartNew` calls `Autosave()` (CareerSession.cs:145). No "confirm/overwrite" handling found in the client | DEFECT | Major | S | Close-now |
| UXP-26 | Transfers and day steps are not autosaved | Rolling autosave [GK] | D-P8-2, deliberate | CareerSession.cs:296, 340 | EXCLUDED | Moderate | S | Reconsider with UXP-25 |
| UXP-27 | Saves break between builds | Saves normally survive patches [GK] | #50 approved, parked by D-10 (roadmap:567) | Incompatible and damaged saves are refused and shown clearly | DEFERRED | Minor until release | L | Later, but write the origin stamp before any promise |
| UXP-28 | No database editor or custom database | Free pre-game editor [S6] | #47, all clubs or none (FR-ED-010) | Parser exists; no writer | UNBUILT | Moderate | L | T0 writer PM-3; screen Later |
| UXP-29 | No in-game editor | Paid add-on, full-screen in FM27 [S2, S6] | None; search finds only mock-up tooling | None | NO-OWNER | Minor | M | Accept |
| UXP-30 | No modding or Workshop sharing | Workshop and community sites [S6] | Lua and traits as VISION (master-vol-4:631). "Workshop" appears in no document | None | NO-OWNER | Moderate at release | S (files), XL (Lua) | Later: share #47 files, logos, names. Reject scripting |
| UXP-31 | No packaged release, Cloud, achievements | Steam features [GK] | #39 approved, parked by D-14 | None | DEFERRED | Minor now | L | Later |
| UXP-32 | Controller, Steam Deck, console, mobile | PC, PS5/Xbox and mobile editions [S7] | Controller is one master-plan line (:907); no platform spec | Windows only | EXCLUDED | Minor | XL | Accept; 1280x800 layout check only |
| UXP-33 | Online careers, head-to-head | Online play, draft mode [S6] | #52 is a plan, Stage 6; needs #9 | Command queue is lockstep-shaped | EXCLUDED | Minor | XL | Accept |
| UXP-34 | No season-end summary or board verdict | Season review [GK] | Verdict screen outside PM-2 scope (roadmap, "Verification gap") | `SeasonRollOutcome` holds it; client prints "New season started". `JobSecurityPerMille` is projected but never displayed | INERT | Major | S | PM-3 |
| UXP-35 | Living World has no player-visible surface | News and social feeds [GK] | #22 text generator is a producer with no screen, and is not an inbox source | `InteractionTextGenerator.cs` built, no client caller | NO-OWNER | Major | S/M | Depth, via #46 |

## 2b. Screen inventory

The client registers eleven screens (ClientAppConstants.cs:37-67). "Producer" is the system that must supply data.

| Screen | Defined by | Data producer | State |
|---|---|---|---|
| Main menu, New/Load career | S0/S1 UX, client §5-P7 | #30 | Live, UGUI |
| Career Home, table, fixtures, calendar | S1 | #30 | Live, UGUI; no past scores after load |
| Squad list, Availability | Client design | #27, #41, #44 | Live, UGUI; read-only |
| Transfers, Club finances | S2 (Gates A-C draft) | #31, #40 | Live, UGUI; wage bill "not tracked yet" |
| Tactics setup, Match view, Match report | S0 | #21, engine, #37 | Demo only; mentality and marking only |
| Career team selection and tactics | #38 §7.1 (one row) | No career seam for either | None; formation and Duty blocked |
| Player profile, club profile | Nobody | #27, #28, #40, #31 all exist | None |
| Training | Mock-up | #29 exists: `TrySetFocus` has no client caller | None. **Producer without a screen** |
| Season review, job security | Nobody | #30 exists | None. **Producer without a screen** |
| Inbox / news | #46 (no layout) | #46 unbuilt | None |
| Board | Mock-up | #45 unbuilt | None |
| Scouting, shortlist | Mock-up | #32 unbuilt; its shortlist is a ranking, not a saved list | **Screen without a producer** |
| Staff | Mock-up | #34 unbuilt; spec exposes commands but no read model | **Screen without a producer** |
| Dynamics / morale | Squad mock-up tab | #33 unbuilt; exposes `HumanSystemsView`, for relationships | **Screen without a producer** |
| Academy, facilities | View models in #42, #53 | Unbuilt | No layout |
| Competition / cup bracket | World mock-up | #43 has foundations only | No layout |
| League-wide player statistics | Nobody | None: #37 is per match and stateless | **No producer planned** |
| Club history, records | Mock-up | README routes it to #37, which stores nothing | **Phantom producer** |
| Loans, rankings, set pieces, opposition report | Mock-up tabs | No approved minimal-tier producer | **Phantom** |
| Press conference | Nobody | #35 (`ConferenceView`) | No layout |
| Job market, manager profile, unemployed state | Nobody | #54 | No layout. Every career screen assumes a managed club |
| National team | Nobody | #36 | No layout |
| Contract renewal, expiring contracts | Transfers mock-up | #31, managed club only | None |
| Settings, help, credits | UX names settings | #38 store unbuilt | None |
| Editor | #47 T3 | #47 unbuilt | None |

## 3. Enablers

| Enabler | Needed by | Exists? | Who should own it | Duplicate-effort risk |
|---|---|---|---|---|
| **Durable match record** (score, scorers, cards, key stats per fixture; season roll-ups) | UXP-02, 03, 06, 11, 34; #46, #37 totals, #54 finishes, #35 triggers, #39 achievements, #22 ingest | Score only, session-only (SeasonLoop.cs:680) | #30 stores; #37 supplies the statistics | **Very high.** #46 would keep scorelines in its own bounded log, #54 keeps finishes, and a history screen would add a third store |
| **Match event stream** (shots, passes, tackles) | UXP-04, 05, 06, 08; #37 T2, #48, #51 | Partial: goals, cards, offsides, restarts | Match engine, contract from #37 | High if highlights, commentary and statistics each detect chances |
| **Replay record** (seed plus command log) | UXP-05; #48 export, #52, saved matches | In memory: `TickStampedCommandReplay.cs`; position recorder in `match-viewer` | Client match core; version under #50 | High: position replay, #48 transcript and #52 intent log are three formats |
| **Key-moment selector** | UXP-04, 05, 06 (timeline), report | No | #48 (new requirement) | Medium |
| **Subject links** (open screen X for player/club/match Y) | UXP-11, 13, 14; #31, #32, #35, #46, #54 | No: `Push(ScreenId)` only (NavigationShell.cs:99) | #38 | High: each screen would invent its own selected-player state |
| **Attention rule** (what stops Continue, what must be answered) | UXP-09, 10, 11; #31, #35, #41, #45, #54 | No | #46 marks items, client applies | High: one ad hoc stop per system |
| **Client settings store** | UXP-04, 15, 17, 18, 19; #48, #49, #51, #39 | Specified, unbuilt (#38 §4.4.1) | #38, settled | Low if built before the first consumer |
| **Table with sort, filter, compare** | UXP-13, 16; #32, #31, #43, #34, #42 | Component without T3 behaviours | UI Toolkit track | High if any table is extended in UGUI |
| **Delegation policy** | UXP-23; #29, #31, #34, #35, club AI | No | #34, or the proposed club-AI owner | High: the assistant and AI clubs need the same decision code |
| **Portable database identity** | UXP-24, 28, 30; #27, #43, #50 | No | #47 | Medium: now overlaps `PROG` rosters |

### UI work likely to be done twice

1. **UGUI then UI Toolkit.** All eleven screens are UGUI and T2-T4 rebuild them (ui-toolkit-presentation-design.md:85-88, risk 4 at :286). This is accepted for PM-2. The avoidable part is new work: build no further management screen, table feature or visual polish in UGUI after PM-2 acceptance.
2. **UX gates twice.** S1 Gate H images may be approved on UGUI, then T3 needs a Gate J rerun and re-approval. The visual target is still open (Q2, :67), with two candidates.
3. **Notification mechanisms.** Seven exist or are specified: `CareerChange`, autosave error text, in-match change feedback, `UiNotificationCue` (#17, no producer), #46 items, #35's pending queue, and #39/#50 notices. Proposed rule: anything that must survive a load is a #46 item; anything about the player's own click stays local; match moments belong to #48.
4. **Match report.** Demo report, web report and future career report should share one view model.
5. **New-game flow.** #47's `NewGameConfig` overlaps the live `NewCareerSetup`; #47 §7.5 already says bind, not duplicate.
6. **Match watching.** Browser viewer, browser client and Unity client exist. Keep the first two as test tools.

## 4. Ownership conflicts and stale text

1. **Screens have no spec.** #38 §7.1 calls them separate Wave-7 specs. SPEC_INDEX has none, and UX documents say they create no contracts. Authority today is a design supplement. Recommend declaring that route official rather than writing about 20 specs.
2. **Match reports, circular.** #37: persistence is "a #38/#30 concern" (section-1.md:45, :138). #38 holds no sim state (FR-UI-022). #30 refuses for want of a consumer (ERR-030-013). #46 says it can hold report figures only if the root captures them.
3. **#35 and #46 describe one link two ways (wording, not a design clash).** #35 KD-6 (section-1.md:284) says #46's aggregator reads #35 directly. #46 FR-NW-004 forbids any reference; a projector at the `SeasonSave` root reads #35's query and hands over a copy (section-1.md:128-140). Both agree #35 never references #46. Correct #35's wording so nobody builds a direct reference.
4. **ERR-038-005 is used twice.** The number was filed for season intents (spec-error-log.md:1319). The #49 content supplement still plans to file it for "the renderer must apply accessibility options" (localization-content-a11y-design.md:317). That finding was therefore never filed, and nobody owns applying contrast or colour modes.
5. **#48 one-tap rule.** FR-MP-007/008 require joining one #37-owned tap; the built design uses one reader per consumer. #48 §7.5 records it; the requirements still read the old way. #48 section-4.md:51 also still says #51's catalogue is keyed on `CueId`, corrected elsewhere by ERR-048-001.
6. **Settings store.** #51 and #39 still call #38 the "proposed" owner. It is settled.
7. **Mock-up routing is wrong.** Board Room points to #40/#33 (owner is #45); Club History to #37 (README.md:50-51).
8. **#46's founding claim is half out of date.** Results are now kept for the session, though still not saved, so its conclusion holds.
9. **Master-plan amendment 01 says audio and multiplayer were the only two unmapped areas (:5).** Tutorial, controller support, modding, difficulty and highlight viewing are unmapped too.
10. **#47 and #50** both note that saved rosters (`PROG`) undermine their original reasoning.

## 5. Newly found gaps or corrections

- **PM-2 acceptance conflict.** The S1 participant round (roadmap:746) requires testers to "find settings/accessibility" (ux-detailed-plan.md:862). No settings screen exists. The Gate A audit allows a prototype stand-in, but the real build would fail the task. A small text-scale screen fixes both this and UXP-17.
- **"Built" correction:** #49 is partly live: the client renders its text through it.
- **Training is invisible.** Focus is built in #29 and the season loop, but no player can change it.
- **Highlights have a compute floor.** The one measured career season took about 3.0 minutes per round including day steps (roadmap:718, December 10, 2026); the older planning estimate was about 2 minutes per engine match (:715). A highlights mode cannot finish faster than the engine runs on that host without a faster engine. (Inference; the match alone was not timed separately.) This is an engine-performance dependency nobody has recorded for presentation.
- **Goals-only highlights would look odd now:** at about 10-11 goals per match there would be too many. D-17's scale problem affects this feature directly.
- New: autosave overwrite (UXP-25), no subject links (UXP-14), job security hidden (UXP-34), Living World has no surface (UXP-35).

## 6. Order and rules that would change

1. **Now, small, client-only:** advance to next matchday (changes D-P7-3); autosave protection (D-P7-2); settings store with text scale (#38 §4.4.1).
2. **PM-3 base:** durable match record (reopens ERR-030-013, bumps the season-state version; cheap while saves are breakable), then the career match report and season review.
3. **PM-3 screens, UI Toolkit only:** T2/T3, subject links (#38 §3.2 and FR-UI-009/010), player profile, sortable squad, training focus.
4. **#46 T0-T2** after the match record, with sources widened and an action/deadline marker added (`SourceTag`, payload schema, D-P7-4).
5. **Watchable career match,** then key moments, skip and replay (new #48 requirements; D-11 and the parked draft change).
6. **Depth:** commentary, basic audio, search, shortcuts, delegation with #34.
7. **Release checkpoint (D-14):** #50, #39, languages, editor screen, file sharing, tutorial.

\#47's writer (T0) can land at any time and helps D-13's content decision.

## 7. Owner decisions needed

- **Q1.** May a career match be *watched* (view-only, fixed automatic XI) before staff ships? D-11 deferred interaction and delegation together. Watching without control may be a smaller slice, but it still needs a career-to-match route and a rule for leaving early.
- **Q2.** Should results and scorers be saved per fixture, and for how many seasons? I recommend all managed-club matches, plus final tables forever.
- **Q3.** After PM-2, freeze UGUI for new management screens? I recommend yes.
- **Q4.** Approve "no difficulty handicapping" and "no scripting mods" as standing exclusions.
- **Q5.** Are screens governed by UX packets plus the client design, or by numbered specs? I recommend the former.

## 8. Not checked / uncertain

- Official FM pages could not be opened from this session. [S] claims rest on search-result extracts. FM holiday mode, must-respond items, tutorials and delegation are [GK].
- I did not open the UI in Unity or view screenshots. "Live" means registered and bound in code, plus recorded host evidence dated December 10 and 21, 2026.
- I did not verify whether each deep-tier section of #31 (loans) or #43 (rankings) covers the mock-up tabs in detail.
- "No confirmation on autosave overwrite" rests on reading `StartNew` and a search for "confirm" and "overwrit" in the career client files.
- Sizes are relative judgements. I did not audit art asset coverage (kits, crests, portraits) beyond the plan headers.

## 9. Sources

- S1 FM26 match day: https://www.footballmanager.com/fm26/features/where-storytelling-evolves-fm26s-match-day-experience
- S2 FM27 2D view and in-game editor: https://www.footballmanager.com/node/1120 and https://www.footballmanagerblog.org/2026/10/fm27-everything-you-need-to-know.html
- S3 FM27 interface: https://www.footballmanager.com/node/1099 and https://sortitoutsi.net/content/77773/fm27-si-reveals-improved-ui
- S4 FM26 interface: https://footballmanager.com/fm26/features/fm26s-reimagined-user-interface ; criticism worth learning from (too many clicks, pop-ups): https://www.pcgamer.com/games/sports/football-manager-26-review
- S5 FM27 text size: https://sortitoutsi.net/comments/get/903443 (or /903243; the search extract did not say which)
- S6 FM27 editors, Workshop, online: https://www.windowsmode.com/football-manager-27-for-windows/ (secondary guide) and https://support.sega.com/hc/en-gb/articles/29292182363921-How-To (editor, earlier versions)
- S7 FM27 platforms: https://www.gematsu.com/2026/09/football-manager-27-launches-november-10-for-ps5-xbox-series-pc-ios-and-android
