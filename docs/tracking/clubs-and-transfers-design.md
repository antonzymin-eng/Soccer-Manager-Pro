# Clubs and transfers: design proposal

**Created:** December 27, 2026 · **Version:** 0.2\
**Status:** DIRECTION SET by the owner on December 27, 2026 (section 13). The numbers are proposals. No specification or code changes yet.\
**Purpose:** Makes every club run itself: contracts, wages, income, a board that sets the budget, and clubs that buy, sell and bid for your players.\
**Based on:** design 3 of the [game design map](game-design-map.md); gaps G080 to G092 and G110, and part of G099, in the
[gap analysis](football-manager-gap-analysis.md#7-gap-register); the [rating](position-rating-design.md) and [youth](youth-growth-facilities-design.md) designs.
Named managers for every club and the season history come from the [fast simulation design](fast-match-sim-design.md).

## 1. In short

- **Every club follows the same rules,** yours included. The only difference is who decides: you, or the club's own rules.
- **Money matters.** Clubs earn, pay wages every week and can get into trouble.
- **Your board sets the budget** from what the club can afford, and decides how much of a sale you may spend.
- **Clubs bid for your players.** The board can overrule you when an offer is far above a player's value.
- **Players have a say.** They look at the club, their place in the team and the wage, and tell you why they refuse.
- **Contracts really end.** A player you do not renew leaves for free.
- **Foreign clubs keep the market alive.** In a rough model, home clubs almost stop buying from each other without them.

## 2. What is wrong today

| Problem | Effect |
| --- | --- |
| Only you can start a transfer, and only your club has contracts | The other clubs never plan, buy, renew or bid |
| Wages are never paid, most income is off, and debt cannot happen | Money has no meaning |
| Money from a sale can never be spent | Selling is pointless |
| Every club starts with the same money | A strong club is no richer than a weak one |
| Price is close to a straight line, and ignores potential and contract length | No real stars, and teenagers are cheap profit |
| A player accepts any club and any wage, even zero | No reason to be a bigger club |

## 3. The measures everything uses

**Club standing** is one number for each club, from 0 to 1,000. The league starts between 150 and 750, in order of strength (the 16 clubs mirror real strength: [club profile](club-profile-design.md#strength)). After each season it moves a fifth of the way towards
the place just finished: 750 for first, 150 for last, evenly spaced between. *Example:* a club at 450 that wins the league moves to 510.

Standing sets income, the board's target and which players will come. Academy standing stays separate.

**Manager standing** is your name in the game, from 0 to 1,000. It compares your league finishes with what was expected, over your last five seasons:

`standing = 500 + sum of (expected place − final place) × weight`, with weights 30, 24, 18, 12 and 6, newest first

*Example:* three places better than expected in five straight seasons gives 500 + 3 × 90 = 770. Expected place is the club's rank by standing when the season starts. The number
is worked out from the season history each time and never saved, as #54 requires (FR-MC-012 and 013). It covers every manager.

**Board target:** the expected place, or two places higher for an ambitious board. Missing it has no consequence until sackings exist.

## 4. What a player costs

All amounts are in euros.

**Value** doubles for every 1.25 rating points, so good players cost far more than average ones:

`value = 500,000 × 2^((rating − 10) ÷ 1.25) × age × contract`

- **Rating** is his rating in his main position. For young players a share of the room he still has to grow is added, as the club's coaches estimate it: half up to 21, falling evenly to none at 26. The price therefore never jumps on a birthday.
- **Age:** 100% up to 28, then 85, 70, 55, 40, 25 and 12% from 29 to 34, and 5% after that. Values between birthdays are in proportion.
- **Contract:** 70% in the last season, 90% with two left, 100% with three, 105% with four and 110% with five.

**Wage** doubles for every 1.5 points: `wage a year = 150,000 × 2^((rating − 10) ÷ 1.5)`.

| Rating | 7 | 8.5 | 10 (average starter) | 11.5 | 13 |
| --- | ---: | ---: | ---: | ---: | ---: |
| Value | 95,000 | 218,000 | 500,000 | 1,149,000 | 2,639,000 |
| Wage a week | 719 | 1,438 | 2,877 | 5,753 | 11,507 |

*Example:* an 18-year-old rated 8 with potential 11 counts as 9.5, so he is worth 379,000 with three seasons left, not 165,000.

**No price gives away an exact rating.** The rating design hides it behind stars, but anyone could work it back from an exact price. So every price uses somebody's judgement, which can be wrong by up to
half a rating point (section 9): the selling club's for an asking price, your own staff's for the values you see, and the player's own for the wage he asks. Figures are shown to two digits, such as 1.1 million.

**Asking price** is what his club wants, and depends on how much it needs him:

| Spare | In the squad | Starter | Key player, over 1 point better than the team | Club in trouble |
| ---: | ---: | ---: | ---: | --- |
| 80% of value | 100% | 130% | 170% | 85% of the figure to the left |

*Example:* a starter rated 11 with two seasons left is worth 783,000 and costs 1,019,000.

These use stored tables and whole numbers, so every PC gets the same result.

## 5. Money

**Income** each season:

| Part | Amount | Paid |
| --- | --- | --- |
| Equal league share | 600,000 | Monthly |
| Place money | 0 for last to 1,200,000 for first | End of season |
| Gate and sponsors | 2,600,000 at standing 450, doubling every 120 points | Half with home matches, half monthly |

In total a champion at standing 750 earns about 16.5 million, a mid-table club 3.8 million, and a bottom club at 150 1.1 million.

**Costs:** wages every week, and 30% of income for running the club. Later designs replace that share with real costs for staff, facilities and academies.

**Both sides of every deal are posted,** and the fee is paid at once. **Clubs start** with half a season's income in the bank.

**Money above one and a half seasons' income is set aside** for club projects. It does nothing until facilities exist, but it stops rich clubs from collecting money for ever.

## 6. The board

Every club has one of four boards. You see which one before you take the job.

| Board | Share of spare money you may spend | Wage limit, share of income | Overrules you when a bid reaches |
| --- | ---: | ---: | ---: |
| Careful | 40% | 60% | 175% of value |
| Balanced | 60% | 65% | 200% |
| Ambitious | 85% | 72% | 250% |
| Trading, lives from selling | 50% | 60% | 150% |

For comparison, UEFA caps [wages, transfers and agent fees together at 70% of income](https://www.uefa.com/news-media/news/0274-14da0ce4535d-fa5b130ae9b6-1000--explainer-uefa-s-new-financial-sustainability-regulations/)
for clubs in its competitions. The figures here cover wages alone, so they are looser.

**Transfer budget,** set on July 1: `share × (money in the bank − three months of wages)`, never below zero. A fee you pay comes off in full. A sale adds the same share of the fee, but only of the
part above the three-month reserve. That is how the board decides by the club's money (M-3).

*Example:* a balanced club has 3 million in the bank and pays 2.3 million a year in wages. Its budget is 60% × (3,000,000 − 575,000) = 1,455,000. A sale for 1 million adds 600,000.

**A rich club may pay more wages:** a quarter of its money above half a season's income counts as income for the wage limit.

### When the board sells against your wishes (M-9)

You can refuse any bid. The board steps in only if the bid reaches its line, which moves with your standing and the club's money:

`line = board's figure + (your standing − 500) ÷ 20 (in % of value) − 25% if the bank holds less than three months of wages`

*Example:* at a balanced club with standing 770, the line is 200 + 13.5 = 213.5% of value.

- **At most one forced sale a window,** and never one that leaves too few players in his position.
- **The player must still agree** to join the other club.
- **You are told why,** and the fee counts towards your budget as usual.

In the model, a bid on a starter reached the line in 9% of seasons at balanced clubs, 13% at careful, 36% at trading and almost none at ambitious ones.

### When the club is in trouble

A club is in trouble when its bank is below zero, or is on course to be by June 30. Then the board may:

1. sell a player for a fair price, from 85% of his value, as often as it must;
2. set the transfer budget to zero and lower the wage limit;
3. refuse new contracts and signings, and release spare players.

It never signs a player, picks the team or goes below the smallest allowed squad. It first tells you the amount and gives you 14 days to raise it your own way (K-2). The same 14 days pass at every club.

**Selling needs an open window,** and the first version has only the summer one. So the board looks ahead to next June 30 on July 1 and every week while the window is open. The 14 days end at the latest three
days before the window closes, so a sale can still be made. With the window closed, it can only stop spending and release players when that saves money.

If the club still ends the season below zero, the owner covers the debt, and next season starts with no transfer budget. No club goes bankrupt.

## 7. Contracts

- **Every player has one,** with a weekly wage and an end on June 30, one to five seasons away. New careers start with one to four seasons left, spread evenly.
- **Renewing** is possible at any time. The game reminds you on July 1 and January 1 of the last season.
- **On June 30 a contract that ran out ends.** He leaves and joins the free agents.
- **Releasing** a player early costs half of the wages he still has coming.
- **Youth players** sign for three seasons when promoted, at 80% of the normal wage.

**Free agents** can sign for any club on any day, without a fee. What they ask for falls by 10% a month, down to half. After 12 months without a club, or at 34, they leave the game.
Players released from youth groups stay until they are 23, as the youth design says.

## 8. What the player wants

One rule covers signings and renewals. He says yes at 0 or more:

`score = (wage offered ÷ wage asked − 1) × 100 + (club standing − his level) ÷ 5 + role + 5 if he is already there`

- **His level** is `450 + (rating − 10) × 100`, on the same scale as club standing.
- **Role** is +20 if he would start, 0 as a squad player and −20 if he would rarely play.
- **Limits:** he never takes less than 85% of what he asks, and anything above 150% counts as 150%.

*Example:* a player rated 12 has level 650. A club at standing 500 that would start him scores −30 + 20 = −10, so it must pay 10% more than he asks. One rated 14.5 scores −80 + 20 = −60, so he refuses at any wage.

**He always gives his reason:** the club is too small, he would not play enough, or the wage is too low.

**Asking to leave (M-10).** A player may ask when:

- you refuse a bid from a club at least 150 standing points above yours that he wanted to join; or
- he is among your best eleven, but has started under a third of the last 15 matches he was fit for.

He asks at most once a season. If you refuse, he signs no new contract until the reason is gone, and other clubs know he is unsettled: his asking price drops by 15%. Once morale exists, refusing also costs morale.
He never walks out of his contract. The same rule applies at every club.

## 9. How the other clubs decide (M-2)

Each club looks only at its own squad, money, board and manager. In the window every club plans once a week, on its own day. The order is always the same:

1. **Plan:** at least two players for each place in the main plan, a squad of 21 to 25, never below 18.
2. **Renew** players it still wants and can pay, best first.
3. **Promote** youngsters who are already good enough.
4. **Offer** spare players and those it cannot afford.
5. **Buy** where one signing improves the team most for the money. Released players come first if they are as good.
6. **Release** players it has no place for.

**Clubs disagree about players.** Each has its own small error in judging a player, up to half a rating point, which stays the same for a season. Its manager's style also counts. Clubs only bid for players who would come.

**How a bid runs:**

- **Day 1:** clubs decide from the same picture that morning, so nobody gains from going first.
- **Day 2:** the selling club answers all bids for a player together. The highest wins if it meets the price, and the player then decides. If none does, each bidder is told the price the club wants (K-1).
- **Just before a deal is done, everything is checked again:** money, squad places, the window, and whether the player is still there. If a check fails, the deal is off and you are told why. The model broke without this rule.

**Your bids follow the same path,** so the answer comes the next day and not at once.

**On the last day of the window** everything is answered the same day, before it closes at 23:00. A bid for your player then needs your answer that day.

**Bids for your players** stop the calendar (M-7). You can accept, refuse, name a price or mark him "not for sale", which stops bids below the board's line. A bid waits three days, and no answer means no.
In the model a club received about 2.4 bids a season, and seven or more in one season out of ten.

**No pestering:** after three refusals, a club leaves the same player alone for the rest of the window.

## 10. Foreign clubs (M-11)

About 40 invented clubs, each with a name, a country, a standing and a level of money. They play no matches and have no squads until foreign leagues exist.

- **They buy** good players under 30 in the window, usually near his value and now and then far above it. A player sold abroad leaves the league. His record is kept, but he cannot come back in this version.
- **They sell.** Each July 1 a list of about 60 foreign players appears, aged 20 to 31. Those nobody signs disappear when the window closes.
- **At most seven foreign players in a squad.** The real league allows [seven on the pitch, or eight if one has an EU passport](https://suspilne.media/sport/1360582-v-upl-zminili-limit-na-legioneriv-so-vin-oznacae/). A squad limit of seven keeps every team legal without a new selection rule.

## 11. Does it work?

A [rough model](evidence/transfer-market-model-20261227/README.md) ran 30 seasons eight times. It has no matches, injuries or human manager, and simplifies some rules above.

| Check | Proposal | No transfers | No foreign clubs | Half academy effect |
| --- | ---: | ---: | ---: | ---: |
| Gap between the top and bottom four clubs, start 4.8, season 30 | 4.4 | 5.0 | 4.4 | 3.7 |
| Average team level, start 10.3, season 30 | 10.2 | 9.5 | 10.2 | 10.2 |
| Under-21s among first-choice players | 4.2% | 4.3% | 3.6% | 4.0% |
| Bought from home clubs, per club a season | 1.3 | 0 | 0.2 | 1.7 |
| Signed for free, per club a season | 0.7 | 0 | 0.6 | 0.6 |
| Sold abroad, per club a season | 0.5 | 0 | 0 | 0.4 |
| Club-seasons in trouble | 0.9% | 2.8% | 3.2% | 4.8% |

- **Strong clubs stay strong without pulling away.** About 90% of the gap remains. In 30 seasons about four clubs win a title, and one of them wins about half.
- **Academies can keep their full effect.** The youth design planned to halve it once clubs could buy. Halving it loses more of the gap.
- **Foreign clubs must arrive with the buying,** not a step later. Their money is what home clubs then spend.
- **The typical fee between home clubs** is 16% of the buyer's yearly income, and one in ten is above 48%.
- **The middle club lives slightly beyond its income.** Wages take 73% and running costs 30%. Sales, mostly abroad, cover the rest.

## 12. What changes elsewhere

| Part | Change |
| --- | --- |
| **Club decisions** (new, small) | The rules in section 9. It receives values and returns choices, and owns no money, players or contracts |
| #31 Transfers | The largest change. Price (FR-TX-001, 002), next-day answers (003), both sides posted (005), the budget (007, 008), window dates (019), contracts at every club (023, 028), clubs that act without you (024, 025), and a player's consent. The save limit of one club goes |
| #40 Finances | The board sets the budget, not final place alone (FR-FN-003, 004, 006); wages are paid (015); income switched on and set by standing (005) |
| #45 Board | A first small part: the four boards, budget rule, overruling line and trouble. Its confidence score waits. The board returns a decision and changes no money itself (FR-BD-013) |
| #30 Season | Saves club standing; order of June 30 and July 1; carries out each deal; the calendar stops; short-squad rules |
| #28 and #42 | One place for youth players and free agents (S-21) |
| #54 Manager career | Manager standing, worked out from the season history (FR-MC-012, 013) |
| #36 Nations | Nationality is stored when a player is created |
| #46 News | Later. Until then a short list of transfer news is enough |

**Order of work:** 1. standing, contracts and money at every club. 2. The board and club decisions without buying: renew, promote, release and free agents. 3. Prices and the player's say.
4. Buying, bids for your players and foreign clubs together. 5. The 30-season check. 6. The screens.

**What the save must keep.** No rule may read the stored matches of past seasons, because they can be missing (fast simulation design, section 7). So the save itself keeps each manager's expected and final place for five seasons,
and for each player whether he was fit and whether he started in his club's last 15 matches.

**Later:** a winter window and agreements before a contract ends, loans, clauses, agents, payment in parts, fair-play rules, scouting with uncertain ratings, and the hour-by-hour last day.

### How we will know it works

| Check | Pass |
| --- | --- |
| Same rules for all | Swapping which club is yours, with automatic choices, changes nothing |
| Repeatable | The same career gives the same deals after any save and load |
| Money adds up | All money in clubs changes only by income, costs, foreign deals, money set aside and the owner's cover |
| Club gap | At least 80% of its starting size after 20 seasons |
| League level | Within 0.3 of the start over 30 seasons |
| Squads | Always 18 to 25 players, with every position covered |
| Wages | The middle club pays 55% to 80% of its income |
| Trouble | Under 5% of club-seasons, and under 1% need the owner's cover |
| No easy profit | Buying young players and selling them later earns no more than 20% a year on average, in a test that tries only that |
| Bids for you | One to six a season for most clubs |

## 13. Owner decisions

Given on December 27, 2026 (roadmap D-23).

| ID | Question | Decision |
| --- | --- | --- |
| K-1 | Should other clubs tell you the price they want? | **Yes.** It replaces your answer from November, which was no counter figure for PM-3 |
| K-2 | When the club is in trouble, does the board first give you 14 days to raise the money your own way? | **Yes.** The board decides if you do not manage it |
| K-3 | Do you see the type of board before you take a job? | **Yes** |

## 14. Critique

- **This is the largest design so far.** It changes many approved rules in #31 and #40, so its specification work is large too.
- **The model is simpler than the design.** It leaves out the player's score in section 8, haggling, requests to leave, your standing and the 12 positions. It uses a rougher rule for who refuses. The 30-season check must be run again on the real game.
- **The money is invented.** I found no reliable figures for income or wages in the Ukrainian league. Only the shares matter for balance, not the amounts.
- **The market depends on foreign money.** If foreign clubs buy too much or too little, home trading grows or dries up. That number needs the most care.
- **Trouble is rare for clubs run by the rules.** You will meet it mainly by your own mistakes, or after several bad seasons.
- **You still know a lot.** Until scouting exists you see a value for every player in the league, only slightly blurred. The errors in prices and wages are not in the model.
- **One club winning about half of all titles may feel dull.** Some real leagues are like that, but you may want it closer.
- **Window dates are not settled.** The real summer dates for Ukraine were not found. July 1 to August 31 is a placeholder.

## Version history

| Version | Date | Notes |
| --- | --- | --- |
| 0.2 | December 27, 2026 | The owner agreed K-1 to K-3 as suggested. After reading all the designs together: blurred prices, trouble while the window is closed, same-day answers on the last day, and what the save must keep. |
| 0.1 | December 27, 2026 | First draft, for owner review |
