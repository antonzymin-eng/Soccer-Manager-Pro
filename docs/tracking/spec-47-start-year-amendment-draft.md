# Spec #47: career start year (amendment draft)

**Created:** December 24, 2026
**Last Updated:** December 24, 2026
**Version:** 0.3
**Status:** APPLIED December 24, 2026 under ERR-047-001. The owner approved the §4 wording and the baseline-year rule. **The [Spec #47 section files](../specs/new-game-setup-db-editor/outline.md) are now authoritative** and win over §4 here. Nothing is implemented. This file stays as the decision record and as planning input for historical starts (§7; OD-4 and OD-5 are open).
**Purpose:** give every career a start year, shown as a season label such as "2026/27", and reserve the save field before Spec #47's authored-database format is first written.

## 1. Problem

- The #47 outline says the spec owns the "start point", but no requirement, data structure or test defines one. `NewGameConfig` carries a seed, club count, managed club and authored flag.
- A career's only time facts are `SeasonState.SeasonNumber` (0-based) and the world day. The client shows "Season 1, day 7".
- A custom database for 1992 therefore has nowhere to say it starts in 1992.
- The authored block has no code yet. Adding the field now costs nothing. Adding it after the block ships costs an `AUTHORED_DB_SAVE_FORMAT_VERSION` bump.

## 2. Scope

**In:** one integer start year per career, the season-year formula, its storage and its label.

**Out:**

- **Calendar dates.** See §6: the season cycle is not 365 days.
- **Era rules.** The start year does not select Laws of the Game, finances, competitions or attributes. A historical start is an authored database with a start year, played under the current rules. §7 covers what era rules would take.
- **Birth years** and any other date derived from the start year.
- **Single-year labels** ("2026") for leagues played within one calendar year. This can be added later as a display option.

## 3. Owner decisions

| ID | Question | Status | Decision |
|---|---|---|---|
| OD-1 | Where does the start year live? | **DECIDED December 24, 2026** | Custom start years come from databases made in the editor, so authored careers store the year in the #47 block. Generated careers use one fixed constant. No generated save changes, so FR-ED-012 and KD-7 still hold. |
| OD-2 | What year do generated careers start in? | **DECIDED December 24, 2026** | One baseline year, set when the game ships, depending on whether that is early or late in the year. The value is open until then. |
| OD-3 | Is the age drift in §6 acceptable for a label? | **DECIDED December 24, 2026** | Yes, for now, as a recorded limitation. |
| OD-4 | Which historical starts ship? | **OPEN** | The owner wants a few, at turning points from the 1980s on. Candidates are in §7.1. |
| OD-5 | Do historical starts get period rules? | **OPEN** | Recommendation: ship them with current rules first, and treat period rules as a separate later spec (§7.2). |

**Setting the baseline year (OD-2).** Rule, approved by the owner December 24, 2026: use the start year of the season in progress on release day or, in the close season, of the season about to begin. A March 2028 release would use 2027; a July 2028 release would use 2028. Until release the constant holds a provisional 2026. Changing it relabels existing generated careers, which is acceptable only while saves are breakable (roadmap D-10). Fix it at the release-readiness checkpoint (D-14) and do not change it in later patches.

## 4. Text applied to Spec #47

Applied with the formula as #47 §3.7 and the tests as §5.11. Applying it also added XC-047-019, a note in §4.4 for the case where T2 keeps a reader for older saves, and small edits to existing #47 sentences the new rules would have contradicted.

### 4.1 Section 1: new key decision

> **KD-8: The start year is a label, not a clock.** Each career has one start year, fixed at genesis. An authored career takes it from its database; a generated career takes `GENERATED_CAREER_START_YEAR`. Season years are derived from it and `SeasonNumber`, and are never stored. No simulation code reads it.

### 4.2 Section 2: new requirements

| FR | Requirement | Level | KD |
|---|---|---|---|
| FR-ED-033 | `AuthoredDatabase` MUST carry a `StartYear`. It MUST be supplied explicitly; no value means "unset". | MUST | KD-8 |
| FR-ED-034 | `StartYear` MUST lie in `[START_YEAR_MIN, START_YEAR_MAX]`. The `AuthoredDatabase` constructor MUST enforce this, so authoring and decode share one gate. | MUST | KD-8 |
| FR-ED-035 | A generated career MUST use `GENERATED_CAREER_START_YEAR` and MUST NOT write a start year to its save frame. | MUST | KD-7, KD-8 |
| FR-ED-036 | The start year MUST NOT change during a career. On resume, an authored career MUST read it from the authored block and never fall back to the generated constant. | MUST | KD-8 |
| FR-ED-037 | No simulation, generation or season code may read the start year. It MUST NOT enter a seed, draw, tick, age or finance calculation. | MUST | KD-8 |
| FR-ED-038 | Every displayed season year MUST come from FM-ED-05. | MUST | KD-8 |
| FR-ED-039 | A database shipped with the game MUST use the same format, gates and load path as a player-authored one. There MUST be no separate historical-start path. | MUST | KD-1, KD-8 |

**Data structure.** Add to `AuthoredDatabase`:

```csharp
public readonly int StartYear;   // calendar year in which season 0 starts (FR-ED-033/034)
```

`NewGameConfig` does not change. FR-ED-022 does not change either: the setup flow does not collect a start year.

**Clarify FR-ED-017.** `SquadFileLoader.Parse` remains the sole authority for everything #27's format carries. `StartYear` is not in that format, so FR-ED-034 is its first gate, not a second one. The key MUST NOT be added to #27's squad grammar.

**New failure mode.**

| ID | Condition | Response |
|---|---|---|
| F9 | `StartYear` out of range, at authoring or decode. | Fail loud. Never clamp, and never substitute the generated constant. |

### 4.3 Section 3: season-year formula (FM-ED-05)

```
SeasonStartYear(startYear, seasonNumber) = checked(startYear + seasonNumber)
SeasonEndYear(startYear, seasonNumber)   = checked(startYear + seasonNumber + 1)
```

| Term | Unit | Valid range |
|---|---|---|
| `startYear` | calendar year | `[1000, 8999]` |
| `seasonNumber` | completed seasons, 0-based | `>= 0`; a negative value throws |
| result | calendar year | `>= 1000`; `int` overflow throws |

The default label is the four-digit start year, a slash, then the end year modulo 100 as two digits.

| Start year | `seasonNumber` | Label |
|---|---|---|
| 2026 | 0 | 2026/27 |
| 2026 | 5 | 2031/32 |
| 1999 | 0 | 1999/00 |
| 1992 | 8 | 2000/01 |
| 999 or 9000 | any | rejected (F9) |

The formula takes two integers and adds no assembly reference to `GameSetup`. It lives in a new `src/game-setup/SeasonYear.cs` (§4.2 file layout of the spec).

### 4.4 Section 4: root and client

- **New game:** the root takes the year from the authored database, or from the constant for a generated game.
- **Resume:** the same branch, keyed on `hasAuthoredDb`. This belongs with the resume-path fix already recorded in #47 §7.5.
- **Label:** #38 shows it in place of "Season N" and routes it through #49. The world day display stays.
- **Save-slot list:** the slot sidecar is read without opening the save, so it needs the start year too. Write it for every career at T2 and bump `CAREER_SLOT_META_FORMAT_VERSION` in the same commit. That adds no new incompatibility, because T2's planned `SEASON_SAVE_FORMAT_VERSION` bump already makes older slots Incompatible. If T2 instead keeps a reader for older saves, as #43 did for v8, their sidecars need the same treatment. A current-layout sidecar without the key is invalid.

### 4.5 Section 5: new tests

| ID | Test |
|---|---|
| T-ED-U-012 | FM-ED-05 reproduces every accepted row in the §4.3 example table. |
| T-ED-U-013 | FM-ED-05 throws on a negative `seasonNumber` and on overflow. |
| T-ED-U-014 | `StartYear` accepts 1000 and 8999 and rejects 999 and 9000. |
| T-ED-I-016 | An authored career starting in 1992 is saved, its source file deleted, then resumed. It still shows 1992/93, and 1993/94 after one season roll. |
| T-ED-I-017 | The slot list shows the same label as the resumed career, for one authored and one generated career. |
| T-ED-ID-005 | A generated career's save frame is byte-identical with and without the start-year feature. |
| T-ED-DET-005 | Two databases differing only in `StartYear` produce identical leagues, results and tables over a full season and a season roll. Their saves differ only in the authored block. |
| T-ED-FAIL-010 | Decoding an out-of-range `StartYear` throws (F9). |
| T-ED-I-018 | Every database shipped with the game loads through the player-authored path and starts a career (FR-ED-039). |

T-ED-DET-005 is the enforcement of FR-ED-037. T-ED-I-016 uses a year that is not the generated constant, so a fallback to the constant cannot pass.

### 4.6 Section 7: phases

| Phase | Work |
|---|---|
| T0 | Constants, FM-ED-05 and its unit tests |
| T1 | `StartYear` in `AuthoredDatabase` and its codec; label for generated careers |
| T2 | Authored block composed into the save; authored label, resume and slot list |
| T3 | Start-year field in the editor screen, pre-filled with the generated constant |

Shipped historical databases need T2, not T3: the data layer can be used without the editor screen (FR-ED-005). Players need T3 to make their own.

The field MUST be in the codec before any build writes an authored block. #47 §7.1 puts that at T2, while #30 Appendix B says the flag lands at #47 T1. ERR-030-062 resolved that mismatch in favour of T2.

### 4.7 Appendix A: new constants

| Constant | Value | Unit | Tag | Notes |
|---|---|---|---|---|
| `GENERATED_CAREER_START_YEAR` | 2026 (provisional) | calendar year | `[FIXED]` | OD-2: final value set at the D-14 checkpoint. Not a tuning value, because changing it relabels existing generated careers. |
| `START_YEAR_MIN` | 1000 | calendar year | `[FIXED]` | Smallest four-digit year. |
| `START_YEAR_MAX` | 8999 | calendar year | `[FIXED]` | Keeps labels at four digits for 1,000 seasons. |

The range rejects malformed values such as 0, 26 or 20026. It makes no claim about football history.

### 4.8 Appendix B: authored block

Add one row after the nation pins:

| # | Field | Type | Notes |
|---|---|---|---|
| 8 | `StartYear` | `i32` | Range-checked on decode (F9). |

The row goes last so existing row citations stay valid. `AUTHORED_DB_SAVE_FORMAT_VERSION` stays at 1 because no build has written the block. If one has by the time this is applied, bump it.

## 5. Effect on other specs

| Spec | Effect |
|---|---|
| #30 Season loop | None. The authored block is opaque to the frame, and `SeasonNumber` is only read. |
| #27 Squad data | None. The squad text format does not change. |
| #38 / #49 UI and localization | New label text at #47 T1. No contract change. |
| #16 Determinism | None. No stream, tag, ordinal or draw. |
| #50 Save migration | None beyond the authored version it already registers. |

## 6. Known limitation: the label and player ages drift apart

A season cycle is `(rounds - 1) × DaysBetweenRounds + SeasonBreakDays`, with defaults of 7 and 56 days. Players age one year per 365 days. The year label moves by one each season regardless.

| Clubs | Rounds | Cycle (days) | Player ageing over 10 seasons |
|---|---|---|---|
| 10 | 18 | 175 | 4.8 years |
| 20 (default) | 38 | 315 | 8.6 years |
| 32 (maximum) | 62 | 483 | 13.2 years |

Example: in the default league, a player aged exactly 20 at the start of 2026/27 is 28 at the start of 2036/37, not 30.

The drift exists today. A year label makes it easier to notice, most of all in small or large custom leagues. This is also why the draft excludes calendar dates.

## 7. Historical starts

This section is planning input, not proposed spec text.

### 7.1 Candidate starts (OD-4)

A start is always the beginning of a league season.

| Start | Turning point | Check |
|---|---|---|
| 1985/86 | English clubs banned from European competition after Heysel | From general knowledge; confirm before use |
| **1992/93** | First Premier League season (22 clubs, August 1992) and the first under the back-pass rule | Confirmed [1][2] |
| 1995/96 or 1996/97 | Bosman ruling, December 15, 1995: free transfers at contract end and no EU player quotas | Confirmed [3] |
| 1998/99 | First season after the 1998 World Cup | From general knowledge; confirm before use |

- **1991 or the Premier League:** the league was founded on February 20, 1992 [1], so the matching start is 1992/93, not 1991/92.
- **Starting at the 1998 World Cup** is a different feature. It needs national teams (#36, no code) and knockout competitions (#43 deep tier, no code). 1998/99 is the club-season equivalent.

**Recommended first database: 1992/93.** It covers two turning points at once.

**Constraints on content**

- **Size:** a 22-club league with 23 to 25 players per club is 506 to 550 players. At 31 attributes each, that is about 15,700 to 17,050 ratings to research and check.
- **Competitions:** careers currently run one league of at most 32 clubs. A pyramid, cups and European competition need further #43 work.
- **Rights:** the [art direction](../design/art/art-direction-v1.md) §4.5 keeps clubs, people and competitions fictional until rights are explicit. A shipped historical database with real names conflicts with that. Take legal advice before research starts. Without rights, the fallback is fictional names over era-like squads.

### 7.2 Period rules and styles (OD-5)

This does not need a new engine. Several rules are single values or comparisons today. The larger cost is calibration.

| Aspect | Engine today | Work for a period version |
|---|---|---|
| Points for a win | `WinPoints` is configurable (3) but is one value for the whole process | Small: a per-career value |
| Level with the last defender | Level counts as onside in `OffsideEvaluator` | Small: a rule switch |
| Substitutions | Fixed constants: 5 substitutes, 3 windows, 7 on the bench | Small to medium: per-match limits |
| Back-pass to the keeper | **Not modelled** (#11 §3.1). No offence exists for a keeper handling a team-mate's pass, as before 1992 | None for pre-1992. The modern rule is what is missing |
| Keeper holding the ball | Fixed eight-second limit | Medium: older rules differed in kind |
| Foreign-player limits | No nationality data until #36 | Medium, after #36 |
| Free transfers after Bosman | Contracts expire, but an expired player stays and can still be sold | Little for pre-Bosman, which is closer to today. Modern free transfers are the missing part (#31) |
| Team styles | Tempo, pressing, passing, line height, zonal or man-oriented marking; formations 4-4-2, 4-3-3 and 4-2-3-1 | Medium: era presets are data, but 3-5-2 and sweeper systems need new formations and roles |
| Speed, fitness, pitches, fouling | One set of tuned constants | **Large:** each era needs its own measured targets and calibration |

The missing back-pass rule and free transfers affect the modern baseline too, whatever is decided about eras.

**Recommendation**

1. Ship the first historical database with period squads and current rules, and say so on the start screen.
2. Later, write a separate "rules profile" spec covering the small rows: points, level offside and substitutions. A database would name its profile explicitly. The start year must still not select it (KD-8).
3. Leave era-specific physical calibration out until the modern match engine is itself calibrated (roadmap D-08, D-17).

A rules profile changes match results, so it must be saved with the career and included in match snapshots. That is why it needs its own spec.

**Sources**

1. [Premier League history](https://www.premierleague.com/en/history) and [Foundation of the Premier League](https://en.wikipedia.com/wiki/Foundation_of_the_Premier_League)
2. [Back-pass rule](https://en.wikipedia.org/wiki/Back-pass_rule)
3. [Bosman ruling (MoneyWeek)](https://moneyweek.com/419027/15-december-1995-the-bosman-ruling-transforms-the-economics-of-football)

These were read as search summaries only. Check primary sources before authoring content.

## 8. Application record

- ERR-047-001 applied §4 to the #47 section files; ERR-030-062 corrected #30 Appendix B.
- `open-issues.md` tracks the §6 limitation as `season-year-age-drift`.
- Roadmap D-14 now includes setting the baseline year.
- Implementation follows the existing #47 schedule, which the roadmap defers past PM-3.

## Version history

| Version | Date | Change |
|---|---|---|
| 0.3 | December 24, 2026 | Wording and baseline-year rule approved and applied to Spec #47. |
| 0.2 | December 24, 2026 | OD-1 to OD-3 decided. Baseline year is now set at release. Adds FR-ED-039, T-ED-I-018, OD-4, OD-5 and §7 on historical starts and period rules. |
| 0.1 | December 24, 2026 | Initial proposal. |
