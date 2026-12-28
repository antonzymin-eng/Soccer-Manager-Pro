# Rating and positions: specification amendment draft

**Created:** December 28, 2026 · **Version:** 0.6\
**Status:** APPROVED by the owner on December 28, 2026 (roadmap D-25). Part 1 is being built. Each specification changes when its code lands, so the approved specifications still hold until then. Reviewed three times before approval (section 11).\
**Purpose:** Gives the exact text that would change in the approved specifications to build the [rating and positions design](position-rating-design.md) (design 1 of the [game design map](game-design-map.md)).\
**Changes:** #27 Player data, #28 Growth, #30 Season, #31 Transfers, short references in #36, #42, #44 and #47, and the [lineup design](lineup-selection-design.md). Error-log numbers are given when each part lands.\
**Figures:** from a [check script](evidence/position-rating-amendment-20261228/README.md) that applies these exact rules to invented squads. It is not the game.

## 1. What approval would mean

The text lands in two parts. Each part changes its specification and its code together, and each needs a Unity run on your PC.

| Part | Content | Effect on saves |
| --- | --- | --- |
| 1 | Twelve positions, familiarity, one rating, new-player creation, growth and prices on that rating, stars on screen, team selection, short squads and the transfer cover rule | Older careers stop loading |
| 2 | Mental attributes drop at kick-off for players out of position | Careers keep loading |

Matches saved partway never load in a newer build of the game. That is already so today and does not change.

Selection was a separate part before. It has to come with the new players: the old rule, which picks by the average of all 31 attributes, would leave almost every bench without a keeper and start too few centre backs.

**Your answers of December 28, 2026 (roadmap D-24):** prices read the new rating from part 1; new players vary within their position, so a short centre back is still a good one (section 4); and mental attributes keep
improving while physical ones fall, faster after a personal turning point. The last rule belongs to the [growth design](youth-growth-facilities-design.md#ageing-y-16), and part 1 gets a first step towards it (section 5).

**What differs from the rating design:**

| # | Finding | What this draft does |
| --- | --- | --- |
| A-1 | New players get different attributes, so the plain average prices use falls from about 10 to 8.5, and to 7.0 for keepers. Prices would drop with it | Prices read the new rating from part 1. Agreed. To keep starting budgets worth the same, one rating point is priced at 9,400 instead of 10,000. A new outfield player at peak age then goes from about 102,900 to 103,200, and a keeper from 107,700 to 103,600 |
| A-2 | Attributes with no weight in a position cost nothing. An ageing player would lose those first and never decline, and growth could add them for free | Until the growth step Y2, growth touches only attributes with weight in his main position, and decline only his physical ones. Growth is also spread over them by weight. Always raising the most important one would soon cure a new player's weakness |
| A-3 | The design's model gave strikers lower Finishing than Pace, because of how it rounded | Starting attributes now always rise with the weight |
| A-4 | Marking, Crossing, Concentration and Teamwork would have started low even for players who need them | They start at the level of their planned weight. They still count for nothing until matches read them |
| A-5 | Keepers would get 13 in Reflexes and Handling, against 14 today, and strikers 13 in Finishing as now but less Pace. Goals can move already in part 1 | The match check runs after both parts |
| A-6 | New players varied only by random noise, so a type such as a short centre back never appeared | Every new player gets one strength and one weakness of the same size |
| A-7 | With that variety, 15% of outfield players rate better in another position, against the design's limit of 10%. Most of these are neighbouring positions and tiny gaps | The check now measures the gap: under 10% by a quarter of a point, and under 2% by half a star. The script gives 6.9% and 0.5%. Wide midfielders are highest at 12%, nearly always as wingers |
| A-8 | The design puts an outfield player in goal when no keeper is fit. The old quick simulation, which uses the plain average, would then rate the team *higher*, and in a full match nobody could replace him | Until the fast simulation replaces the old one, a team still needs one keeper. If all are out, one comes back early, and only keepers are considered. Today injured outfield players could come back first for no reason. With eighteen players available, a shortage in any other line no longer brings anyone back |
| A-9 | The design picks for the formation really played. No career can choose a formation yet (D-22), and the match is set up before a formation change could reach it | Part 1 picks for a 4-4-2, as today. Design 2 passes in the formation and your own team |

## 2. #27: positions and familiarity (part 1)

**FR-SQ-007, replace with:**

> `PitchPosition` is `{GK=0, LB=1, RB=2, CB=3, DM=4, CM=5, LM=6, RM=7, AM=8, LW=9, RW=10, ST=11}`, byte-stable and append-only. `PlayerPosition` `{Goalkeeper=0, Defender=1,
> Midfielder=2, Forward=3}` stays as the group a position belongs to and is always derived: GK is Goalkeeper; LB, RB and CB are Defender; DM, CM, LM, RM and AM are Midfielder; LW, RW and ST
> are Forward. An undefined value throws. Neither type is positioning-ai's `RoleId`.

**FR-SQ-008, replace with:**

> `PlayerRecord` carries `{PlayerId, FirstName, LastName, Age, MainPosition, Familiarity, Attributes}`. `Position` is a read-only property giving the group of `MainPosition`. `CreateDefault` is a CM with CM's
> starting familiarity.

**New FR-SQ-027 (MUST):**

> `PositionFamiliarity` holds one whole number from 0 to 1000 for each `PitchPosition`, as a value type with no shared array, so copying a record copies it. The main position is always
> 1000. Between GK and any other position it is always 0. `Squad`'s constructor refuses a record that breaks either rule or has an undefined main position (`ArgumentException`, new F6), and the squad-file reader
> and the career save refuse it with their own errors. An empty record is therefore refused too, because its familiarity in goal is 0.

**KD-4, add:**

> A formation place maps to a `PitchPosition` in the match engine, never in this layer (lineup design KD-L1).

**§2.2.5, change:** `[DERIVED]` `PITCH_POSITION_COUNT = 12` is new. `[FIXED]` `ABILITY_MAX = 10000` moves here from #28, which then takes it as `[CROSS]`. `POSITION_COUNT = 4` stays and counts groups.

**New Appendix E, `BaseFamiliarity`, `[GT]`:** the starting table in the design's appendix, times ten. It is the same in both directions.

## 3. #27: the rating (part 1)

**New FR-SQ-028 (MUST):**

> `PlayerAbility.At(attributes, position, familiarity)` is the only rating of a player in a position. It is a pure whole-number function from 0 to 10,000. Selection, #28's
> `CurrentAbility`, #31's prices and the stars on screen all use it. No full match is ever decided by it.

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

Input outside these ranges is refused (`ArgumentOutOfRangeException`).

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
Crossing, Marking, Concentration and Teamwork. Their weights are listed but read as 0 until the simulation careers use reads them. Switching one on is its own approved change.

**When a weight or a starting value changes later,** every rating moves and new players differ, so `ROSTER_STREAM_VERSION` and `REGEN_STREAM_VERSION` go up by one. Careers keep loading, because ability is worked out again on load (section 5).

**Stars on screen**, half a star to five, use only this ability:

> `halves = clamp(6 + floor(((A - M) * 76 + 15000) / 30000), 1, 10)`, where A is the player's ability in his main position and M is the total ability of your club's best eleven in their places (section 7) divided by 11, both rounded down. The
> eleven is picked from the whole squad, so injuries do not move the stars. Exact ability is never shown, and lists sort by halves, then by name.

One star is 1.5 points, or about 790 of ability. *Example:* A = 6100 and M = 5450 give 6 + floor(64,400 ÷ 30,000) = 8 halves, or four stars.

## 4. #27: creating players (part 1)

**FR-SQ-012, replace with:**

> `RosterGenerator.Generate(rng, streamIndex, clubId, count)` draws exactly `FIELDS_PER_PLAYER = 46` values per player through one reservation: 5 for identity, 31 for attributes, 7 for familiarity, 3 for his strength and weakness.

**FR-SQ-012a, change:** `PlayerPosition[]` becomes `PitchPosition[]` and 36 becomes 46. The position draw still runs and is thrown away.

**FR-SQ-014, replace with:**

> A `[12][31]` table of starting attributes (`[GT]`, Appendix C) replaces the base mean and the position bias when a player is created. `AttributeBaseMean` stays for `CreateDefault`. An attribute is `Clamp(start + shape + jitter, 1, 20)`, with the existing jitter of −4 to +4 and `shape` from FR-SQ-030.
> Within a position, a higher planned weight never has a lower starting value. The average player of every position rates 11 points in it, within 0.2.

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

> Every created player has one strength and one weakness, both from his position's list. The strength raises its attributes and the weakness lowers its own by the same number of points. His other skills then move slightly, so that on
> average neither changes how good he is in his position. Both are used only to create him and are not stored.

| Skill | Attributes | Skill | Attributes |
| --- | --- | --- | --- |
| Speed | Pace, Acceleration | Reading | Decisions, Anticipation, Positioning |
| Air | Heading, Strength | Tackling | Tackling, Aggression |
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

`shape` starts at 0 for every attribute. All weights here are the active ones, so the four waiting attributes read as 0. Then:

1. Raise each attribute of the strength by `size` and lower each attribute of the weakness by `size`.
2. Let `owed = size × (sum of the weakness's weights − sum of the strength's weights)`.
3. Go through all his other attributes that have a weight, in `AttrIdx` order, twice. If `owed` is positive and at least the attribute's weight, raise it by 1 and take the weight off `owed`. If `owed` is negative and at least that far below 0,
   lower it by 1 and add the weight. Anything left is dropped.

*Worked example, a short centre back:* weakness Air, strength Reading, size 3. Heading and Strength fall from 12 to 9. Decisions and Anticipation rise from 11 to 14, and Positioning from 13 to 16. The weights are 8 against 11, so `owed` is
3 × (8 − 11) = −9. Pace, Acceleration, Agility, Balance, Stamina and Passing (weights 2, 2, 1, 1, 1 and 2) each fall by 1, which settles it. He rates exactly as before, 5263, until the random −4 to +4 is added.

| Centre backs in the script, averages | Heading | Strength | Positioning | Pace | Rating |
| --- | ---: | ---: | ---: | ---: | ---: |
| No strength or weakness | 12.1 | 12.0 | 13.0 | 10.0 | 11.0 |
| Weak in the air | 9.0 | 9.0 | 13.8 | 11.1 | 11.0 |
| Slow | 12.5 | 12.2 | 13.7 | 7.0 | 11.0 |

No skill holds a waiting attribute. Switching one on also decides whether it joins a skill.

The game has no height or jumping attribute yet. Heading matches work out a player's leap from Strength, Balance and Heading, so weak in the air already means a lower leap. When height arrives (S-13 in the map), it must agree with this skill.

**Also change in §3.2:** the paragraph saying the clamp never acts. About 8% of attributes at an average club now sit at 1 or 20, and 18% at the weakest clubs. Nearly all are keeping skills of outfield players and
outfield skills of keepers. The remainder rule's bias stays below 2⁻⁵⁰ for every new bound, instead of 2⁻⁵⁹.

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

**Also change in #27, so no old rule is left standing:**

| Place | Change |
| --- | --- |
| §1.1, KD-4, §1.5, §2.2.2 | Two types: twelve positions and four derived groups |
| §2.2.5, §4.3, §6, Appendix A | 36 draws become 46, the stream version becomes 2, and the new constants are listed |
| §3.3, `PositionAttributeBias` | Deleted, with its tests. The starting table and `PositionWeights` replace it |
| §3.4 | The `position` and `familiarity` keys above |
| §5 | Rows for FR-SQ-027, 028 and 030, and for FR-SQ-029 in part 2. The budget test locks 46 |
| §7.1, §7.2, FR-SQ-025 | Selection moves here, and the place-to-position map stays in the match engine |

## 5. #28: growth, decline and replacements (part 1)

**§3.2, replace the definition of `CurrentAbility` with:**

> `CurrentAbility` is #27's `PlayerAbility.At(attributes, MainPosition, 1000)`. #28 has no rating formula of its own.

`ComputeCA` and its use of the position bias are deleted. `ABILITY_MAX` stays 10,000 and is owned by #27.

**FR-PG-004, replace its last clause with:** "respecting the `PotentialAbility` ceiling; decline MUST follow the drain order of §3.1.2."

**§3.1.2, replace the whole paragraph with:**

> `TrySpendOnePoint` considers only attributes with weight 1 or more in the player's main position. Let `S` be the sum of those weights and `t = SplitMix64((PlayerId << 32) + his age in days) % S`, in unsigned 64-bit numbers. Walk them in `AttrIdx` order, subtracting each weight from `t`, and stop
> at the first whose weight is larger than what is left of `t`. If that attribute is at 20, or raising it would take ability above `PotentialAbility`, try the next one in the list, going round once. If none is left, the point is lost (F1).
>
> `DrainOnePoint` looks at Pace, Acceleration, Agility and Stamina, leaving out any with no weight in his main position, and lowers the one with the highest present value, ties by lowest `AttrIdx`. When every one it may lower is at 1, it does the same with
> Strength and Balance. When those are at 1 too, nothing changes. Age never lowers a mental or technical attribute.

*Why:* spending on an attribute with no weight would not move ability, so the ceiling could never stop it, and draining one would cost an old player nothing. Every position has weight in at least two of the first four.
The growth rule needs no draw and nothing saved. Across many players each attribute gets points in proportion to its weight, within about one percentage point in the script. There, centre backs weak in the air go from 9.1 to 9.8 in Heading between 17 and 24,
and the others from 12.7 to 13.4.

*Worked example:* player 177, a centre back, gets a point at 7300 days old. SplitMix64((177 << 32) + 7300) = 29996496751600927, and the remainder after dividing by 40 is 7. Pace, Acceleration, Agility and Balance take 6 of that, so Strength gets the point.

**§3.1, pseudocode, change:** `TrySpendOnePoint` also takes the age in days, which the daily step already has.

**This is only a first step to the ageing you asked for.** Decline stays at one point a year, so it is hardly noticeable, and no attribute rises after growth ends at 26. The full rule replaces it at Y2, together with growth,
because older players who last longer and youngsters who grow faster must be balanced against each other.

**§3.4, retirement, change:** decline no longer lowers Anticipation, Positioning and Composure, so a player's retirement day no longer moves earlier with age. New players' three values now depend on position, from 27 in total for a wide midfielder to 34
for centre backs and defensive midfielders, who retire about half a year later. The paragraph with the average of −38 days, T-PG-RET-005 and the decline half of T-PG-RET-009 are restated with the values measured when the code lands.

**§3.2, "Recorded limitation", change:** one point now adds 34 to 46 ability on average, depending on position, instead of about 53. Eight growth years add roughly 270 to 370, not 421. The conclusion, that growth is hardly noticeable, is unchanged until Y2.

**FR-PG-010, replace "its retiree's position" with:** "its retiree's `MainPosition`, one of twelve".

**§3.3, draw order, add:** attributes use #27's starting table. Potential stays at index 36. The seven familiarity draws follow at 37 to 43 and the three for strength and weakness at 44 to 46, with #27 §3.2's rules, so `PROGRESSION_REGEN_FIELDS` becomes 47.
`REGEN_STREAM_VERSION` becomes 2. The undrawn index 3 stays undrawn.

**§3.5, save layout, replace `u8 position` with:** `u8 mainPosition, u16 familiarity[0..11]`, and delete `currentAbility`. Ability is worked out from the attributes on load, so gate 7 goes, and with it the recorded problem that changing one weight
would make every career refuse to load. If a change lifts someone above his potential, he keeps his attributes and stops growing. `PROGRESSION_SAVE_FORMAT_VERSION` becomes 2. An undefined position, a number above 1000 or a breach of FR-SQ-027 is refused,
when writing and when reading. Version 1 careers are refused with the existing message (D-10).

**Also change in #28:** the comment on `CurrentAbility` in §2.2; the end of §3.2's first paragraph, which calls it a saved cache; §3.5's list of eight value gates, now seven, and its open question about gate 7; §4.2 and §4.3; T-PG-CA-001 to 003; and the appendix
entries for `ABILITY_MAX`, `PROGRESSION_REGEN_FIELDS` and `REGEN_STREAM_VERSION`.

## 6. #31: prices and cover

**FR-TX-001 and §3.1, replace the quality input with:**

> `ValuePlayer(in PlayerRecord)` is a pure whole-number function of #27's rating in the main position and of age. It reads nothing from #28:
> `value = (10000 + 19 * PlayerAbility.At(attributes, MainPosition, 1000)) * VALUE_PER_RATING_POINT * AgeCurvePermille(age) / (10000 * 1000)`

*Worked examples:* a centre back with 10 in everything at peak age has ability 4736, so (10,000 + 89,984) × 9,400 × 1000 ÷ 10,000,000 = 93,984. One more point in Tackling gives ability 4802 and 95,163. One in Crossing changes nothing. `VALUE_PER_RATING_POINT` becomes 9,400; only this formula uses it.

**Shown prices:** the transfer screens show an estimated value as "about", rounded to 10,000: up for players you could buy, down for your own. They sort by that figure and start the bid at it, so an unchanged bid is never too low to buy or too high to sell because of rounding.
Stars replace the ability number. Otherwise the exact price would give away the exact rating. When clubs name an asking price (PM-3 part 2), it is rounded the same way.

**FR-TX-029, F9 and §3.4 `CanRelease`, replace the test with:**

> A transfer that would leave the releasing club with fewer than eighteen players, or with fewer than one goalkeeper, four defenders, four midfielders or two forwards by group, MUST return the ordinary
> no-mutation outcome `SquadDepleted`, decided before any staging. `HasTransferCover(squad)` in #30 is that test, for sales and purchases alike.

*Why:* today this rule leans on team selection refusing an incomplete squad. Selection no longer does that for most lines, so the rule must state the cover itself. The numbers are the ones a 4-4-2 needs today. New games start at 3, 8, 7 and 5, and a
retired player is replaced in the same position, so no club can start below them.

**Also change in #31:** KD-1, §1, T-TX-VAL-001 and 002 (the two values above), T-TX-DEP-001, §6.2, FR-TX-002 (ability is no longer a later refinement), FR-TX-009's wording of the release gate, `CounterpartyValue`, which
takes the record too, and the entry for `VALUE_PER_RATING_POINT`. In the [transfer screen design](../design/ux-s2-transfers-finances.md): the player rows, sorting and both starting bids. The two messages that say "without a complete starting eleven" say "without enough cover".

## 7. Picking the team (part 1)

**FR-SQ-026, replace with:**

> `LineupSelection` in player-database holds two pure functions.
>
> `Assign(players, places)` gives each place, a `PitchPosition`, a different player. There are at least as many players as places. It MUST choose:
>
> 1. the highest total of `PlayerAbility.At` over the places;
> 2. then, among equal totals, the set of players whose sorted `PlayerId`s come first, comparing the lowest first;
> 3. then the order of `PlayerId`s that comes first, reading the places in formation order.
>
> `Pick(squad, places[11])` puts the main-position goalkeeper with the highest ability in goal, ties by lowest `PlayerId`, and fills the other ten places with `Assign` from the players who are not goalkeepers. It then names the bench. It refuses a
> squad that `CanField` refuses: fewer than eighteen players, no goalkeeper, or fewer than ten others.

These rules leave exactly one right answer, whatever order players are listed in and whatever method finds it. In the script, 300 small cases match a search of every possible choice. The three rules are compared one after the other. Packing them into one 64-bit
number is not allowed, because a normal squad would overflow it.

**The bench, seven places, in this order:** the best remaining goalkeeper, if any; the best remaining defender, midfielder and forward by group, if any; then the best left over. "Best" is ability in the main position, ties by lowest `PlayerId`.

`Assign` works on any number of open places, so design 2 can fill the places you leave empty, and the fast simulation can move players around when the shape changes.

**Lineup design, replace:**

| Rule | New text |
| --- | --- |
| KD-L1 | Each formation place maps to one `PitchPosition` in the match engine. It follows the place's role, except that the two wide AM places of a 4-2-3-1 are LW and RW, and a centre forward is ST. A role with no mapping is refused |
| KD-L2 | Selection is #27 FR-SQ-026 for the eleven places of `STAGE0_FORMATION`, a 4-4-2. Design 2 replaces this with the team's own formation, settled before the match is set up |
| KD-L3 | Only a squad that `CanField` refuses is refused. A shortage of defenders, midfielders or forwards never is |
| KD-L4 | The player picked for the GK place is the goalkeeper. Substitutions keep today's keeper rules |

A match restored from a save picks the same team again from the same squad, as today. A formation chosen in a quick match changes where the eleven stand, not who they are, also as today.

**#30 §3.4 and F9, change the trigger:**

> The back-fill runs only while `CanField` refuses the available players. `SquadRating.CanFieldStartingEleven` calls it and keeps its name. The order is unchanged: injured players first, by shortest recovery, then the suspended under the existing
> search. While no goalkeeper is available, both steps consider goalkeepers only, however many players are available. A squad that has none at all is refused at once with F9's roster message. "Weakest" there now means the lowest ability in the main position.

The August 17 decision to keep eighteen stands, and so does the text saying that counting players alone would be wrong. A club without a fit defender now fields midfielders there, instead of calling back a banned one.

**#30 §3.4, monotonicity lemma, replace the premise and proof with:**

> Adding one player to a squad changes its eleven by at most one player going out. In goal this is plain. For the other ten places it is a known property of best-total assignment: a new player enters, if at all, by one chain of moves that pushes out one player
> at most, and the fixed order for ties acts like tiny differences in ability. So adding a suspended player never lowers the number of suspended starters.
>
> If any single candidate `c` completes the available players `F`, then every completing set contains one player who completes `F` alone. `F` then has at least seventeen players and lacks at most one keeper or one other player. A completing set must contain someone of the missing kind, and he
> alone brings the squad to eighteen with that gap closed. If nobody is missing by kind, any member does. Bringing back a keeper first changes neither argument: with none available, whoever returns must start.

Together these keep the search's result and its loud failure valid as written. The script adds one player to 70 squads and never sees two go out. The code landing repeats the existing 6,858-case comparison with the new rule, and measures the search's
cost figures again.

**Also change:** the other mentions in #30 §3.4 of choosing by line, and #44 §2.3's description of the trigger. All cases of T-SN-DET-004 to 006 stay, and each must still test what it tests today. Their players get exact positions (CB, CM, ST). Two cases need new squads, because strong centre backs and strikers would now fill midfield.
Every player in them has the same value in all attributes:

| Case | Available | Banned | What it must show |
| --- | --- | --- | --- |
| Weak position | GK 20 and 19; LB, CB, CB, RB, LM, RM, ST, ST at 20; six CM at 15 | CM 16, CB 17, CB 17 | Bringing back both centre backs starts nobody banned. Any pair with the midfielder, the weakest of the three, starts him |
| Twelve candidates | GK 20, the same eight at 20, four CM at 16 | CM 17; eleven at 18, CB or ST | 462 of the 792 possible sets start nobody banned, and all of them leave out the midfielder |

`SquadRating.PlayerRating` takes the whole record, because it now needs the main position.

**Old quick simulation:** it keeps the plain average of the eleven, now the newly picked eleven, until the fast simulation replaces it. #33's expected result does the same. Across the league's strongest and weakest clubs the gap in that average shrinks from about 6.0 to 5.6.

**Other places that read positions or the old average:**

| Where | Change |
| --- | --- |
| #47 squad-file writer (§3.1, FR-ED-018, 020) | Writes the twelve names and any familiarity that differs from the starting table, so files still read back the same |
| #36 FR-NT-021 and its §3 pseudocode | National teams rank by ability in the main position instead of the plain average |
| #42 FR-YA-004, §1, §8 | Names `PlayerAbility.At` instead of `ComputeCA`. The rule is unchanged |
| League bootstrap KD-6 | The twelve-position template above. Its length is checked against `PITCH_POSITION_COUNT` |
| Demo match fixture and its binding contract | Its teams get LB, CB, CB, RB, then LM, CM, CM, RM, then ST, ST. Bench: GK, CB, LB, CM, LM, ST, LW. Its content check covers main position and familiarity. The bench order changes, so anything that names a bench number is checked |
| Client | Twelve position names. The four group names stay for filters |
| #27 §1.2.1 | Player creation leaves the list of things a career needs from the old generator, because careers have saved their own players since #28. Club names and club strengths stay on it. So a later change to creation raises `ROSTER_STREAM_VERSION`, in the season code, but not `WORLD_GENERATION_VERSION`, and #50 has no reason to refuse the career |
| Lineup design KD-L5, its test, and the matching sentence in #27 §7.1 | Deleted. A squad listed in formation order is no longer copied as it stands |

## 8. At kick-off (part 2)

**New FR-SQ-029 (MUST):**

> When a player takes a place, at kick-off, as a substitute or on restore, each of his nine mental attributes becomes `max(1, (a * f + 500) / 1000)` for that place, with `f` from §3.6. At familiarity 1000 nothing changes. The stored player never changes.
>
> His place is the one he was picked for. A substitute takes the place of the man he replaces, except that a player who becomes the goalkeeper has the place GK, wherever the man he replaced was playing.

*Worked example:* a centre back with 15 Positioning, used up front at familiarity 150: f = 575, and (15 × 575 + 500) ÷ 1000 = 9.

**Where it happens:** in one function that puts a player on the pitch, writing his attributes, familiarity and place together. All four places in the engine that do this today use it: setting up the squads, restoring the starting eleven, restoring
substitutes, and a substitution. Bench players keep their full attributes and their familiarity. So the drop happens exactly once, and everything in the match that reads attributes afterwards sees it. On restore, the saved goalkeeper marks say who is in goal.

**Matches without squads,** such as the neutral test match, have no positions. There every player counts as fully familiar with every place, on the pitch and on the bench, so nothing changes in them.

A player keeps his place for the whole match, even if the shape changes. That is a limit of the full engine, to lift with design 2.

## 9. Checks before each part is accepted

| Check | Pass |
| --- | --- |
| Worked examples in this document | Exact, in unit tests |
| Same squad in any order | Same eleven in the same places, and same bench. Small squads match a search of every possible choice, and full squads of identical players match a slow reference with unlimited numbers |
| Average new player | 11 points in every position, within 0.2, over 2,000 players per position (10.9 to 11.1 in the script) |
| Centre backs created weak in the air | Heading and Strength at least 3 below the other centre backs on average (3.7 in the script), and rated within 0.1 of them, over 2,000 of each |
| The same after seven years of part 1 growth | Still at least 3 below in Heading (3.6 in the script) |
| Every created player | Each attribute of his strength is 2 to 4 above the starting table before the random part, and each of his weakness 2 to 4 below, unless a limit of 1 or 20 applies |
| Outfield players better somewhere else | Over 2,000 players per position: by a quarter of a point under 10% (6.9% in the script), and by half a star under 2% (0.5%), with no position above 3% (1.0% at worst) |
| Outfield players who know another position | At least 95% (97% in the script) |
| Starters below 70% familiarity, nobody missing | Under 5% in a 4-4-2, over at least 1,000 squads (3.9% in the script) |
| Growth | No attribute passes 20, no point takes ability above potential, and the next attribute is tried when one is blocked. Over 1,000 new-game players per position, each attribute's share of the points is within 3 percentage points of its share of the weights |
| Ageing players over 20 simulated years | No mental or technical attribute falls, speed and stamina go before strength, and ability falls with every point lost |
| Changing one weight in a test build | An existing career still loads, and its ratings follow the new weight |
| A squad with no fit keeper | One keeper comes back, and no outfield player does if seventeen others are available. With no fit defenders but eighteen others, nobody comes back and the team plays |
| Transfers | A club cannot sell its last keeper or go below the cover, on either side of a deal |
| Average outfield price at peak age | Within 2% of today's 102,900, over 2,000 players per position (103,200 in the script) |
| Part 2: every way onto the pitch | The drop happens once at kick-off, on substitution, and after a restore with an out-of-position substitute, for both teams. A keeper who replaces an outfield player after a red card loses nothing. The neutral test match, with a substitution and a restore, plays exactly as before |
| Save, load, continue, for careers and for matches saved partway | Same result as without saving |
| Goals, shots, cards, and keepers' passing in the full engine | Before part 1 is coded, 40 full matches on fixed seeds are recorded, and the acceptable range for each of the four measures is written down for your approval. After each part the same 40 are played again. A move of more than 2.5 standard errors of the difference between the two runs, or out of its range, means stop and report. We do not tune (KD-W1). Forty matches cannot show small changes. The record and the proposed ranges are in the [match baseline](evidence/rating-match-baseline-20261228/README.md) |
| Thirty automatic seasons | No refusal and no crash, and every search result matches the checks above |

Recorded test results that depend on player creation or selection are renewed once per part, and each renewal says why.

## 10. Critique

- **Nothing here has been measured in a match.** The script shows that the rules are consistent, not that they give good football.
- **Players at a club are close together.** The spread inside a position is 0.7 points, so half the first eleven shows exactly three stars. The design's model added a general quality step per player, which the game does not have. Real variety should come from the youth
  and growth work. If the stars look flat before then, adding that step is a small change.
- **Every new player has exactly one strength and one weakness.** All-rounders and extreme specialists come only from the random part.
- **The rating cannot see a bad mix.** A slow centre back rates the same as a quick one, and only matches show what he costs. That is right for the design, but computer clubs will not notice either.
- **Keepers' feet get worse.** Technique and First Touch start at 3. If their passing falls too far in the match check, those starting values are the first thing to raise.
- **Always picking for a 4-4-2 has a cost.** 3.9% of starters know their place less than 70%. The largest group, about four in ten, are wingers and attacking midfielders used as strikers. Design 2 removes this.
- **Ability no longer has its own check for a damaged save.** The game's save list has a checksum that detects any changed file. A save opened directly, as tests do, has none, so a changed attribute there would go unnoticed.
- **Ageing stays too mild until Y2,** and part 1's play-through will show it. A new career's older players also start with young legs, because creation ignores age. Y2 fixes both.
- **Switching on the four waiting attributes later moves every rating** by up to 0.15 points for an average player.
- **Part 1 is large,** and larger now that selection is in it. It touches more than 20 source files and at least as many test files. It can be built in small steps on one branch, but it must reach the main version in one go.

## 11. First independent review

Three reviewers read version 0.2 on December 28, 2026. Combined, they raised nine serious points, listed here with the rest of what changed the draft.

| Finding | Result |
| --- | --- |
| Part 1 without new selection breaks benches and defences, and stars need the best eleven (raised twice) | Selection moved into part 1 |
| The new growth text dropped the limits of 20 and potential | Restored |
| Changing a weight would make every career refuse to load | Ability is no longer saved |
| The price rule contradicted a transfer rule left in place and needed data transfers cannot read | Rewritten on #27's rating, with the old rule replaced |
| Picking again after a late formation change is impossible in the match engine | Removed. A 4-4-2 for now (A-9) |
| A keeper replacing an outfield player was treated as out of position | He has the place GK |
| The short-squad rule contradicted text and a proof left in place | A keeper is still required, and the proof is replaced (A-8) |
| Equal totals could give different elevens | Exact order for ties, checked against every choice |
| Prices gave away exact ratings; one strength in seven was too small to notice; some checks could not fail | Rounded prices, equal-sized strengths, stricter checks |

**Second round, version 0.3, two new reviewers:** no serious points, 13 medium and 9 small. The main changes in version 0.4:

- A missing keeper brings back only keepers.
- Growth no longer cures a new player's weakness.
- One rating point costs 9,400, because the first version of the new prices would have left far fewer players within a starting budget.
- Rounded prices also apply to sorting and starting bids.
- Matches without squads have a rule for the kick-off drop.
- The checks have sample sizes, and the match check says what it can and cannot show.
- The ageing rule in the growth design now takes a share of what a player has, because fixed amounts left ordinary 36-year-olds hardly able to run.

**Third round, version 0.4, one new reviewer:** no serious points, one medium and five small, and otherwise fit for approval. All six are fixed in version 0.5. Two season tests get new squads so that they keep testing the same thing, the growth rule spreads points properly for a new game's
player numbers and birthdays, and two leftover rules in other documents are named. Nobody has reviewed version 0.5 itself.

## Version history

| Version | Date | Notes |
| --- | --- | --- |
| 0.6 | December 28, 2026 | Approved by the owner (D-25). No rule changed. |
| 0.5 | December 28, 2026 | Third review: new squads for two season tests, better spread of growth, a keeper is always brought back first, leftover rules named |
| 0.4 | December 28, 2026 | Second review: growth spread by weight, prices kept level, only keepers return for a missing keeper, clearer checks |
| 0.3 | December 28, 2026 | Rewritten after the first review: two parts instead of three, exact tie rules, keeper required, ability not saved, equal strengths and weaknesses, stricter checks |
| 0.2 | December 28, 2026 | Owner's answers (D-24): prices on the rating from part 1, a strength and a weakness for every new player, decline only in physical attributes. The "better elsewhere" check measures the gap |
| 0.1 | December 28, 2026 | First draft, for review |
