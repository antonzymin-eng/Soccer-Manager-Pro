# Spec #47: career start year (amendment draft)

**Created:** December 24, 2026
**Last Updated:** December 24, 2026
**Version:** 0.1
**Status:** PROPOSED. Not approved, not normative, not implemented. Spec #47 stays unchanged until the owner approves this text and it is applied to the section files.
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
- **Era rules.** The start year does not select Laws of the Game, finances, competitions or attributes. An era is a custom database that also sets a start year.
- **Birth years** and any other date derived from the start year.
- **Single-year labels** ("2026") for leagues played within one calendar year. This can be added later as a display option.

## 3. Owner decisions

| ID | Question | Recommendation | Alternative |
|---|---|---|---|
| OD-1 | Where does the start year live? | **Authored careers store it in the #47 block. Generated careers use one fixed constant.** No generated save changes, so FR-ED-012 and KD-7 still hold. | Store it in #30's `SeasonState` for every career. This lets a player choose a year for a generated world, but needs a `SEASON_STATE_FORMAT_VERSION` bump and a #30 amendment. ERR-030-009 and ERR-030-021 already queue a bump on that block, so it could share theirs. |
| OD-2 | What year do generated careers start in? | **2026**, matching the 2026/27 Laws edition the engine's goalkeeper rules target. | Any other year. It must be fixed before the label ships, because changing it relabels existing generated careers. |
| OD-3 | Is the age drift in §6 acceptable for a label? | **Yes, as a recorded limitation.** | Align the season cycle to 365 days first. That is separate #30 work with effects on #28 player ageing. |

OD-1 can be revisited cheaply only while saves are breakable (roadmap D-10). After the release-readiness checkpoint (D-14), moving the field needs migration.

The rest of this draft assumes the recommendations.

## 4. Proposed text for Spec #47

IDs below were unused in the #47 folder on December 24, 2026. Check them again when applying.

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

T-ED-DET-005 is the enforcement of FR-ED-037. T-ED-I-016 uses a year other than 2026 so a fallback to the constant cannot pass.

### 4.6 Section 7: phases

| Phase | Work |
|---|---|
| T0 | Constants, FM-ED-05 and its unit tests |
| T1 | `StartYear` in `AuthoredDatabase` and its codec; label for generated careers |
| T2 | Authored block composed into the save; authored label, resume and slot list |
| T3 | Start-year field in the editor screen, pre-filled with the generated constant |

The field MUST be in the codec before any build writes an authored block. #47 §7.1 puts that at T2, while #30 Appendix B says the flag lands at #47 T1. Resolve that mismatch when applying this text.

### 4.7 Appendix A: new constants

| Constant | Value | Unit | Tag | Notes |
|---|---|---|---|---|
| `GENERATED_CAREER_START_YEAR` | 2026 | calendar year | `[FIXED]` | OD-2. Not a tuning value: changing it relabels existing generated careers. |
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

## 7. Applying this draft

1. The owner decides OD-1 to OD-3 and approves the wording.
2. File the #47 error-log entry with an ID allocated at that time.
3. Apply §4 to the #47 section files in one commit, with version-history rows, and update the outline's "start point" wording to match.
4. Record the §6 limitation in `open-issues.md`.
5. Implementation follows the existing #47 schedule, which the roadmap defers past PM-3. This draft does not bring it forward.

## Version history

| Version | Date | Change |
|---|---|---|
| 0.1 | December 24, 2026 | Initial proposal. |
