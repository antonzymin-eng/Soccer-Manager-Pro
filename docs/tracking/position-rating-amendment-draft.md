# Rating and positions: specification amendment draft

**Created:** December 28, 2026 · **Version:** 0.2\
**Status:** PROPOSED. Not approved, not reviewed by anyone else, and nothing here is implemented.\
**Purpose:** Gives the exact text that would change in the approved specifications to build the [rating and positions design](position-rating-design.md) (design 1 of the [game design map](game-design-map.md)).\
**Changes:** #27 Player data, #28 Growth, #30 Season, #31 Transfers, and the [lineup design](lineup-selection-design.md). Error-log numbers are given when each part lands.\
**Figures:** from a [check script](evidence/position-rating-amendment-20261228/README.md) that applies these exact rules to invented squads. It is not the game.

## 1. What approval would mean

The text lands in three parts. Each part changes its specification and its code together, and each needs a Unity run on your PC.

| Part | Content | Effect on saves |
| --- | --- | --- |
| 1 | Twelve positions, familiarity, one rating, new-player creation, growth and prices on that rating, stars on screen | Older careers stop loading |
| 2 | Best eleven for the formation actually played, bench, short squads, cover rule for transfers | Careers keep loading. Matches saved partway stop loading |
| 3 | Mental attributes drop at kick-off for players out of position | Same as part 2 |

**Your answers of December 28, 2026 (roadmap D-24):** prices read the new rating from part 1; new players vary within their position, so a short centre back is still a good one (section 4); and mental attributes keep
improving while physical ones fall, faster after a personal turning point. The last rule belongs to the [growth design](youth-growth-facilities-design.md#ageing-y-16), and part 1 gets a first step towards it (section 5).

**Seven things differ from the rating design:**

| # | Finding | What this draft does |
| --- | --- | --- |
| A-1 | New players get different attributes, so the plain average prices use falls from about 10 to 8.5, and to 7.0 for keepers. Prices would drop with it | Prices read the new rating from part 1. Age, potential and the other price changes still wait for PM-3 part 2. Agreed |
| A-2 | Attributes with no weight in a position cost nothing. An ageing player would lose those first and never decline, and growth could add them for free | Until the growth step Y2, growth touches only attributes with weight in his main position, and decline only his physical ones |
| A-3 | The design's model gave strikers lower Finishing than Pace, because of how it rounded | Starting attributes now always rise with the weight |
| A-4 | Marking, Crossing, Concentration and Teamwork would have started low even for players who need them | They start at the level of their planned weight. They still count for nothing until matches read them |
| A-5 | Keepers would get 13 in Reflexes and Handling, against 14 today, and strikers 13 in Finishing as now but less Pace. Goals can move already in part 1 | The match check runs after every part, not only parts 2 and 3 |
| A-6 | New players varied only by random noise, so a type such as a short centre back never appeared | Every new player gets one strength and one weakness, and the strength makes up for the weakness |
| A-7 | With that variety, 16% of outfield players rate better in another position, against the design's limit of 10%. Nearly all of these are neighbouring positions and tiny gaps | The check now measures the gap: under 2% may be better elsewhere by half a star. The script gives 0.5% |

## 2. #27: positions and familiarity (part 1)

**FR-SQ-007, replace with:**

> `PitchPosition` is `{GK=0, LB=1, RB=2, CB=3, DM=4, CM=5, LM=6, RM=7, AM=8, LW=9, RW=10, ST=11}`, byte-stable and append-only. `PlayerPosition` `{Goalkeeper=0, Defender=1,
> Midfielder=2, Forward=3}` stays as the group a position belongs to and is always derived: GK is Goalkeeper; LB, RB and CB are Defender; DM, CM, LM, RM and AM are Midfielder; LW, RW and ST
> are Forward. Neither type is positioning-ai's `RoleId`.

**FR-SQ-008, replace with:**

> `PlayerRecord` carries `{PlayerId, FirstName, LastName, Age, MainPosition, Familiarity, Attributes}`. `Position` is a read-only property giving the group of `MainPosition`.

**New FR-SQ-027 (MUST):**

> `PositionFamiliarity` holds one whole number from 0 to 1000 for each `PitchPosition`, as a value type with no shared array, so copying a record copies it. The main position is always
> 1000. Between GK and any other position it is always 0. A record that breaks either rule is refused where it is built or loaded.

**KD-4, add:**

> A formation place maps to a `PitchPosition` in the match engine, never in this layer (lineup design KD-L1).

**§2.2.5, change:** `[DERIVED]` `PITCH_POSITION_COUNT = 12` is new. `POSITION_COUNT = 4` stays and counts groups.

**New Appendix E, `BaseFamiliarity`, `[GT]`:** the starting table in the design's appendix, times ten. It is the same in both directions.

## 3. #27: the rating (part 1)

**New FR-SQ-028 (MUST):**

> `PlayerAbility.At(attributes, position, familiarity)` is the only rating of a player in a position. It is a pure whole-number function from 0 to 10,000. Selection, #28's
> `CurrentAbility`, #31's prices and the stars on screen all use it. No result is ever decided by it.

**New §3.6:**

```text
f        = 1000 - (1000 - familiarity) * MENTAL_LOSS_PERMILLE / 1000        # 500 to 1000
m[i]     = f for the nine mental attributes, 1000 for the rest
S        = sum(w[i])                                                         # weights for the position, 0 to 5
n        = sum(w[i] * a[i] * m[i]) - 1000 * S
ability  = max(0, n) * 10000 / (S * 19000)                                   # rounded down
points   = 1 + ability * 19 / 10000                                          # the same number on the 1 to 20 scale, for reading only
```

| Input | Unit | Range |
| --- | --- | --- |
| `a[i]` | attribute points | 1 to 20 |
| `familiarity`, `f`, `m[i]` | thousandths | 0 to 1000 |
| `w[i]` | none | 0 to 5; every position has at least one above 0 |
| `ability` | none | 0 to 10,000 |

The nine mental attributes are Decisions, Vision, Composure, Anticipation, Work Rate, Aggression, Positioning, Concentration and Teamwork. All products are 64-bit.

*Worked example:* a centre back with 10 in everything, except 15 in Tackling, Positioning, Strength and Heading. At CB, S = 40 and n = 1000 × (40 × 10 + 18 × 5) − 40,000 = 450,000,
so ability = 450,000 × 10,000 ÷ 760,000 = 5921.

| Used at | Familiarity | Ability | Points |
| --- | ---: | ---: | ---: |
| CB | 1000 | 5921 | 12.25 |
| DM | 650 | 4967 | 10.44 |
| LB | 600 | 4912 | 10.33 |
| ST | 150 | 4545 | 9.64 |

**New constants:** `MENTAL_LOSS_PERMILLE = 500` `[GT]`. `PositionWeights` `[GT]`, `[12][31]`: the design's appendix, with left and right sharing a row. `PLANNED_WEIGHT_ATTRIBUTES` `[FIXED]`:
Crossing, Marking, Concentration and Teamwork. Their weights are listed but read as 0 until the simulation careers use reads them. Switching one on is its own approved change, and moves every rating.

**Stars on screen**, half a star to five, use only this ability:

> `halves = clamp(6 + floor(((A - M) * 76 + 15000) / 30000), 1, 10)`, where A is the player's ability and M is the average ability of your current best eleven in their places. Exact ability is never shown, and lists sort by
> halves, then by name.

One star is 1.5 points, or about 790 of ability. *Example:* A = 6100 and M = 5450 give 6 + floor(64,400 ÷ 30,000) = 8 halves, or four stars.

## 4. #27: creating players (part 1)

**FR-SQ-012, replace with:**

> `RosterGenerator.Generate(rng, streamIndex, clubId, count)` draws exactly `FIELDS_PER_PLAYER = 46` values per player through one reservation: 5 for identity, 31 for attributes, 7 for familiarity, 3 for his strength and weakness.

**FR-SQ-012a, change:** `PlayerPosition[]` becomes `PitchPosition[]` and 36 becomes 46. The position draw still runs and is thrown away.

**FR-SQ-014, replace with:**

> A `[12][31]` table of starting attributes (`[GT]`, Appendix C) replaces the base mean and the position bias when a player is created. `AttributeBaseMean` stays for `CreateDefault`. An attribute is `Clamp(start + shape + jitter, 1, 20)`, with the existing jitter of −4 to +4 and `shape` from FR-SQ-030.
> Within a position, a higher weight never has a lower starting value. The average player of every position rates 11 points in it, within 0.2.

**§3.2, change these draws:**

```text
draw 3        position : (PitchPosition) DrawBounded(12)
draw 5 + i    attribute: Clamp(StartingAttributes[position][i] + shape[i] + jitter, 1, 20)
draw 36       learned  : r = DrawBounded(100); n = 0 if r < 5, 1 if r < 50, 2 if r < 85, else 3
draw 37 + 2k  pick     : u64, for k = 0, 1, 2
draw 38 + 2k  value    : 750 + DrawBounded(201)
draw 43       strength : DrawBounded(number of skills listed for the position)
draw 44       weakness : DrawBounded(that number - 1), then + 1 if it is at or after the strength
draw 45       size     : 2 + DrawBounded(3)
```

The seven familiarity draws are always made. For a goalkeeper, or once k reaches n, they are thrown away. Otherwise:

1. Take the positions with starting familiarity from 400 to 899 that are not yet picked, in enum order. If there are none, stop.
2. Let `t = pick % (sum of their starting familiarity)`. Walk the list, subtracting each one's familiarity from t, and stop at the first where t is smaller than it.
3. His familiarity there becomes the larger of what he has and `value`.

*Worked example:* a striker can learn AM, LW and RW, at 600 each. Draw 36 gives 60, so he learns two. The first pick gives t = 700 of 1800, which is LW, and value 90 makes it 840.
The second gives t = 100 of 1200, which is AM, and value 10 makes it 760. RW stays at 600.

**New FR-SQ-030 (MUST), strength and weakness:**

> Every created player has one strength and one weakness, both from his position's list. The weakness lowers its attributes. The strength raises others until the same weight has been won back, so on average neither changes
> how good he is in his position. Both are used only to create him and are not stored.

| Skill | Attributes | Skill | Attributes |
| --- | --- | --- | --- |
| Speed | Pace, Acceleration | Reading | Decisions, Anticipation, Positioning |
| Air | Heading, Strength | Tackling | Tackling, Marking, Aggression |
| Running | Stamina, Work Rate | Stopping | Reflexes, One Vs One |
| Passing | Passing, Vision, Technique | Claiming | Handling, Aerial |
| Dribbling | Dribbling, Agility, First Touch | Feet | Passing, Kicking, Throwing |
| Shooting | Finishing, Long Shots | | |

| Position | Skills, in draw order |
| --- | --- |
| GK | Stopping, Claiming, Feet, Reading |
| LB, RB | Speed, Air, Running, Passing, Dribbling, Reading, Tackling |
| CB | Speed, Air, Passing, Reading, Tackling |
| DM | Speed, Air, Running, Passing, Reading, Tackling |
| CM | Speed, Running, Passing, Dribbling, Shooting, Reading, Tackling |
| LM, RM | Speed, Running, Passing, Dribbling, Shooting, Tackling |
| AM, LW, RW | Speed, Running, Passing, Dribbling, Shooting, Reading |
| ST | Speed, Air, Passing, Dribbling, Shooting, Reading |

`shape` starts at 0 for every attribute. Then:

1. Lower each attribute of the weakness by `size`, and let `lost` be the sum of `size × weight` over them.
2. Go through the strength's attributes in table order, up to four times. Skip those with no weight. Raise one by 1 and take its weight from `lost`, if `lost` is at least that weight.
3. Do the same, up to twice, with all his other weighted attributes in `AttrIdx` order, leaving out the weakness. Anything still in `lost` is dropped.

*Worked example, a short centre back:* weakness Air, size 3, strength Reading. Heading and Strength have weight 4 each, so both fall from 12 to 9 and `lost` is 24. The first round of Reading (weights 3, 3 and 5) wins back 11,
and the second 11 more. The last 2 goes to Pace. He starts from Heading 9, Strength 9, Decisions 13, Anticipation 13, Positioning 15 and Pace 11, before the random −4 to +4.

| Centre backs in the script, averages | Heading | Strength | Positioning | Pace | Rating |
| --- | ---: | ---: | ---: | ---: | ---: |
| No strength or weakness | 12.0 | 12.0 | 12.9 | 10.0 | 11.0 |
| Weak in the air | 9.0 | 9.0 | 13.4 | 11.9 | 11.0 |
| Slow | 12.7 | 12.5 | 13.1 | 7.0 | 11.0 |

The game has no height or jumping attribute yet. Heading matches work out a player's leap from Strength, Balance and Heading, so weak in the air already means a lower leap. When height arrives (S-13 in the map), it must agree with this skill.

**Also change in §3.2:** the paragraph saying the clamp never acts. It now does, for about 8% of attributes, nearly all of them keeping skills of outfield players and outfield skills of keepers.

**Appendix C, replace with the starting attributes:**

| Attribute | GK | LB, RB | CB | DM | CM | LM, RM | AM | LW, RW | ST |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Pace | 8 | 13 | 10 | 9 | 9 | 12 | 10 | 13 | 12 |
| Acceleration | 9 | 11 | 10 | 9 | 9 | 12 | 10 | 11 | 12 |
| Agility | 9 | 10 | 8 | 9 | 9 | 11 | 10 | 11 | 9 |
| Balance | 9 | 9 | 8 | 9 | 9 | 9 | 10 | 10 | 9 |
| Strength | 9 | 9 | 12 | 11 | 9 | 9 | 8 | 8 | 11 |
| Stamina | 8 | 13 | 8 | 11 | 12 | 12 | 10 | 10 | 9 |
| Passing | 9 | 10 | 10 | 12 | 13 | 11 | 12 | 10 | 9 |
| Technique | 3 | 10 | 8 | 10 | 11 | 11 | 12 | 11 | 9 |
| Finishing | 3 | 8 | 8 | 8 | 9 | 9 | 11 | 11 | 13 |
| Long Shots | 3 | 8 | 8 | 9 | 10 | 9 | 11 | 10 | 9 |
| Dribbling | 3 | 10 | 8 | 8 | 10 | 12 | 11 | 13 | 11 |
| Crossing | 3 | 11 | 8 | 8 | 8 | 12 | 8 | 11 | 8 |
| Heading | 3 | 9 | 12 | 9 | 8 | 8 | 8 | 8 | 11 |
| Decisions | 9 | 10 | 11 | 12 | 12 | 11 | 11 | 10 | 9 |
| Vision | 3 | 9 | 8 | 10 | 12 | 11 | 12 | 10 | 9 |
| Composure | 9 | 9 | 10 | 10 | 10 | 9 | 11 | 10 | 12 |
| Anticipation | 9 | 11 | 11 | 12 | 10 | 9 | 10 | 10 | 12 |
| Work Rate | 3 | 11 | 8 | 11 | 11 | 11 | 9 | 9 | 8 |
| Aggression | 3 | 9 | 10 | 10 | 9 | 8 | 8 | 8 | 8 |
| Positioning | 12 | 11 | 13 | 12 | 10 | 9 | 8 | 8 | 8 |
| Reflexes | 13 | 3 | 3 | 3 | 3 | 3 | 3 | 3 | 3 |
| Handling | 13 | 3 | 3 | 3 | 3 | 3 | 3 | 3 | 3 |
| Aerial | 12 | 3 | 3 | 3 | 3 | 3 | 3 | 3 | 3 |
| One Vs One | 12 | 3 | 3 | 3 | 3 | 3 | 3 | 3 | 3 |
| Throwing | 9 | 3 | 3 | 3 | 3 | 3 | 3 | 3 | 3 |
| Kicking | 9 | 3 | 3 | 3 | 3 | 3 | 3 | 3 | 3 |
| Tackling | 3 | 13 | 13 | 12 | 10 | 9 | 8 | 8 | 8 |
| Marking | 3 | 11 | 13 | 11 | 9 | 9 | 8 | 8 | 8 |
| Concentration | 9 | 10 | 11 | 10 | 9 | 8 | 8 | 8 | 8 |
| Teamwork | 3 | 10 | 8 | 11 | 11 | 11 | 9 | 8 | 8 |
| First Touch Ability | 3 | 10 | 8 | 10 | 11 | 11 | 12 | 11 | 11 |

**Values by weight:**

| Weight | GK | LB, RB | CB | DM | CM | LM, RM | AM | LW, RW | ST |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 0 | 8 | 8 | 8 | 8 | 8 | 8 | 8 | 8 | 8 |
| 1 | 9 | 9 | 8 | 9 | 9 | 9 | 9 | 9 | 9 |
| 2 | 9 | 10 | 10 | 10 | 10 | 11 | 10 | 10 | 9 |
| 3 | 11 | 11 | 11 | 11 | 11 | 11 | 11 | 11 | 11 |
| 4 | 12 | 13 | 12 | 12 | 12 | 12 | 12 | 11 | 12 |
| 5 | 13 | 13 | 13 | 13 | 13 | 13 | 12 | 13 | 13 |

A keeper's outfield skills with no weight start at 3, or 8 if physical. An outfield player's six keeping skills start at 3.

**§3.5 and Appendix D, worked example:** the same draws, with draw 3 giving 11 (ST) and all of `shape` left at 0 for clarity. Pace 12 + 4 = 16, Acceleration 12 + 0 = 12, Finishing 13 + 3 = 16, Dribbling 11 + 2 = 13.

**FR-SQ-018, change:** the `position` key takes a `PitchPosition` name. Group names are refused. An omitted position is CM. A new optional key per position, such as `familiarity.DM = 650`, takes 0 to 1000 and must obey
FR-SQ-027. An omitted one takes the starting table's value.

**League template (`SquadPositionCounts`):** GK 3, LB 2, RB 2, CB 4, DM 1, CM 3, LM 1, RM 1, AM 1, LW 1, RW 1, ST 3. The groups stay 3, 8, 7 and 5. `ROSTER_STREAM_VERSION` becomes 2.

## 5. #28: growth, decline and replacements (part 1)

**§3.2, replace the definition of `CurrentAbility` with:**

> `CurrentAbility` is #27's `PlayerAbility.At(attributes, MainPosition, 1000)`. #28 has no rating formula of its own.

`ComputeCA` and its use of the position bias are deleted. `ABILITY_MAX` stays 10,000.

**§3.1.2, replace the first two sentences with:**

> `TrySpendOnePoint` considers only attributes with weight 1 or more in the player's main position, from the highest weight to the lowest. `DrainOnePoint` considers only the physical ones among them, and takes from the
> one with the highest value. Ties go to the lowest `AttrIdx`. If none is above 1, nothing changes. Age never lowers a mental or technical attribute.

*Why:* spending on an attribute with no weight would not move ability, so the ceiling could never stop it, and draining one would cost an old player nothing.

**This is only a first step to the ageing you asked for.** Decline stays at one point a year, so it is hardly noticeable, and mental attributes do not yet rise after 24. The full rule replaces it at Y2, together with growth,
because older players who last longer and youngsters who grow faster must be balanced against each other.

**§3.2, "Recorded limitation", change:** one point at the highest weight now adds 46 to 69 ability, depending on position, instead of about 53. Eight growth years add roughly 370 to 550, not 421. The conclusion is unchanged.

**FR-PG-010, replace "its retiree's position" with:** "its retiree's `MainPosition`, one of twelve".

**§3.3, draw order, add:** attributes use #27's starting table. Potential stays at index 36. The seven familiarity draws follow at 37 to 43 and the three for strength and weakness at 44 to 46, with #27 §3.2's rules, so `PROGRESSION_REGEN_FIELDS` becomes 47.
`REGEN_STREAM_VERSION` becomes 2. The undrawn index 3 stays undrawn.

**§3.5, save layout, replace `u8 position` with:** `u8 mainPosition, u16 familiarity[0..11]`. `PROGRESSION_SAVE_FORMAT_VERSION` becomes 2. An undefined position, a number above 1000 or a breach of FR-SQ-027 is refused,
when writing and when reading. Version 1 careers are refused with the existing message (D-10).

## 6. #31: prices and cover

**§3.1 `ValuePlayer`, replace the quality input with (part 1):**

> `value = (10000 + 19 * CurrentAbility) * ValuePerRatingPoint * AgeCurvePermille(age) / (10000 * 1000)`

*Worked example:* everything at 10 and peak age gives ability 4736, so (10,000 + 89,984) × 10,000 × 1000 ÷ 10,000,000 = 99,984, against 100,000 today.

**FR-TX-029, replace with (part 2):**

> A transfer that would leave the releasing club with fewer than eighteen players, or with fewer than one goalkeeper, four defenders, four midfielders or two forwards by group, MUST return the ordinary
> no-mutation outcome `SquadDepleted`, decided before any staging.

*Why:* today this rule leans on team selection refusing an incomplete squad. Part 2 removes that refusal, so the rule must state the cover itself. The numbers are the ones a 4-4-2 needs today.

## 7. Picking the team (part 2)

**FR-SQ-026, replace with:**

> `LineupSelection.Pick(squad, positions[11])` is one pure function in player-database, used by the match engine, the season and later the fast simulation. It MUST choose, in this order:
>
> 1. the fewest goalkeepers outside goal and outfield players in goal;
> 2. then the highest total of `PlayerAbility.At` over the eleven places.
>
> It sorts players by `PlayerId` before solving and uses one fixed method, so the same players always give the same eleven whatever order they are listed in. Fewer than eighteen players is refused.

**The bench, seven places, in this order:** the best remaining goalkeeper, if any; the best remaining defender, midfielder and forward by group, if any; then the best left over. "Best" is ability in the main position, ties by lowest `PlayerId`.

**Lineup design, replace:**

| Rule | New text |
| --- | --- |
| KD-L1 | Each formation place maps to one `PitchPosition` in the match engine. It follows the place's role, except that the two wide AM places of a 4-2-3-1 are LW and RW, and a centre forward is ST. A role with no mapping is refused |
| KD-L2 | Selection is #27 FR-SQ-026 for the eleven places of the team's own kick-off formation |
| KD-L3 | No place is ever left empty by a missing line. Only a squad below eighteen is refused |
| KD-L4 | The player in the GK place is the goalkeeper for the match, whatever his main position |

**Which formation:** `ConfigureSquads` picks for the formation each team is set to use. If that changes before kick-off, the pick is made again. Restoring a match uses the kick-off formation already stored in the snapshot,
so the snapshot layout does not change. `SNAPSHOT_SCHEMA_VERSION` still goes up by one in parts 2 and 3: restoring picks the team again, so an older saved match would otherwise load with different players or attributes. Clubs without a tactic use 4-4-2 until design 2 lands.

**#30 §3.4 and F9, change the trigger:**

> The back-fill runs only while fewer than eighteen players are available. A missing line, a goalkeeper included, no longer triggers it. The order is unchanged: injured players first, by shortest recovery, then the suspended
> under the existing search, now ranked by ability. Even with everyone back, fewer than eighteen is refused as before.

`CanFieldStartingEleven` becomes that count. It keeps its name and stays the only test. The August 17 decision to keep eighteen stands.

**Old quick simulation:** it keeps the plain average of the eleven, now the newly picked eleven, until the fast simulation replaces it. #33's expected result does the same. Across the league's strongest and weakest clubs the gap in that average shrinks from about 6.0 to 5.7.

## 8. At kick-off (part 3)

**New FR-SQ-029 (MUST):**

> When a player takes a place, at kick-off, as a substitute or on restore, each of his nine mental attributes becomes `max(1, (a * f + 500) / 1000)` for that place, with `f` from §3.6. This happens once, on the canonical attributes,
> before any part of the match reads them. At familiarity 1000 nothing changes. The stored player never changes.

*Worked example:* a centre back with 15 Positioning, used up front at familiarity 150: f = 575, and (15 × 575 + 500) ÷ 1000 = 9.

A substitute takes the place of the man he replaces. A player keeps the place he started in for the whole match, even if the shape changes. That is a limit to lift with design 2.

## 9. Checks before each part is accepted

| Check | Pass |
| --- | --- |
| Worked examples in this document | Exact, in unit tests |
| Same squad in any order | Same eleven and bench |
| Average new player | 11 points in every position, within 0.2 (10.9 to 11.1 in the script) |
| Centre backs created weak in the air | Rated the same as other centre backs, within 0.1 |
| Outfield players better somewhere else by half a star or more | Under 2% (0.5% in the script) |
| Outfield players who know another position | At least 95% (97% in the script) |
| Starters below 70% familiarity, nobody missing | Under 5% (2.4% to 4.0% in the script, so 4-4-2 is close) |
| Ageing players over 20 simulated years | No mental or technical attribute falls, and ability falls with every point lost |
| Save, load, continue, for careers and for matches saved partway | Same result as without saving. Matches saved before the part are refused |
| Goals, shots, cards, and keepers' passing in the full engine | Measured before and after each part on the same seeds. Outside the current range means stop and report, not tune (KD-W1) |
| Thirty automatic seasons | No refusal and no crash |

Recorded test results that depend on player creation or selection are renewed once per part, and each renewal says why.

## 10. Critique

- **Nothing here has been measured in a match.** The script shows that the rules are consistent, not that they give good football.
- **Players at a club are close together.** The spread inside a position is 0.7 points, so half the first eleven shows exactly three stars. The design's model added a general quality step per player, which the game does not have. Real variety should come from the youth
  and growth work. If the stars look flat before then, adding that step is a small change.
- **Every player is specialised to the same degree.** There are no all-rounders or extreme specialists beyond what the random part gives.
- **The rating cannot see a bad mix.** A slow centre back rates the same as a quick one, and only matches show what he costs. That is right for the design, but computer clubs will not notice either.
- **Keepers' feet get worse.** Technique and First Touch start at 3. If their passing falls too far in the match check, those starting values are the first thing to raise.
- **Selecting an outfield player in goal** will look odd, but it happens only when no goalkeeper is available.
- **Ageing stays too mild until Y2,** and part 1's play-through will show it.
- **Switching on the four waiting attributes later moves every rating** by up to 0.15 points for an average player.
- **Part 1 is large.** It touches about 20 source files and at least as many test files, because `Position` stops being something code can set.

## Version history

| Version | Date | Notes |
| --- | --- | --- |
| 0.2 | December 28, 2026 | Owner's answers (D-24): prices on the rating from part 1, a strength and a weakness for every new player, decline only in physical attributes. The "better elsewhere" check measures the gap |
| 0.1 | December 28, 2026 | First draft, for review |
