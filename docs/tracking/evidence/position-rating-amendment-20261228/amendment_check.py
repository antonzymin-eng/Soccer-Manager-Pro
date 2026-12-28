"""Checks the numbers in docs/tracking/position-rating-amendment-draft.md. Created December 28, 2026.

Purpose: apply the draft's exact whole-number rules (rating, starting attributes, familiarity draws, selection) to
invented squads. It is not the game's code and not a measurement of the game. Standard library only, under a minute.
Run: python3 -I amendment_check.py > output.txt
"""
import itertools, random, statistics as st

A = ('Pace Acceleration Agility Balance Strength Stamina Passing Technique Finishing LongShots Dribbling Crossing Heading '
     'Decisions Vision Composure Anticipation WorkRate Aggression Positioning Reflexes Handling Aerial OneVsOne Throwing '
     'Kicking Tackling Marking Concentration Teamwork FirstTouchAbility').split()
P = 'GK LB RB CB DM CM LM RM AM LW RW ST'.split()
ROW = dict(GK='GK', LB='FB', RB='FB', CB='CB', DM='DM', CM='CM', LM='WM', RM='WM', AM='AM', LW='W', RW='W', ST='ST')
PLANNED = {
 'GK': (0,1,2,1,1,0,1,0,0,0,0,0,0,2,0,2,2,0,0,4,5,5,4,4,2,2,0,0,2,0,0),
 'FB': (4,3,2,1,1,4,2,2,0,0,2,3,1,2,1,1,3,3,1,3,0,0,0,0,0,0,4,3,2,2,2),
 'CB': (2,2,1,1,4,1,2,1,0,0,0,0,4,3,0,2,3,1,2,5,0,0,0,0,0,0,5,5,3,1,1),
 'DM': (1,1,1,1,3,3,4,2,0,1,0,0,1,4,2,2,4,3,2,4,0,0,0,0,0,0,4,3,2,3,2),
 'CM': (1,1,1,1,1,4,5,3,1,2,2,0,0,4,4,2,2,3,1,2,0,0,0,0,0,0,2,1,1,3,3),
 'WM': (4,4,2,1,1,4,3,3,1,1,4,4,0,2,2,1,1,3,0,1,0,0,0,0,0,0,1,1,0,2,3),
 'AM': (2,2,2,2,0,2,4,4,3,3,3,0,0,3,5,3,2,1,0,0,0,0,0,0,0,0,0,0,0,1,4),
 'W':  (5,4,3,2,0,2,2,3,3,2,5,3,0,2,2,2,2,1,0,0,0,0,0,0,0,0,0,0,0,0,3),
 'ST': (4,4,2,2,3,1,1,2,5,2,3,0,3,2,1,4,4,0,0,0,0,0,0,0,0,0,0,0,0,0,3)}
UNREAD = [A.index(a) for a in ('Crossing', 'Marking', 'Concentration', 'Teamwork')]
ACTIVE = {r: tuple(0 if i in UNREAD else x for i, x in enumerate(w)) for r, w in PLANNED.items()}
MENTAL = {A.index(a) for a in 'Decisions Vision Composure Anticipation WorkRate Aggression Positioning Concentration Teamwork'.split()}
KEEPING = range(20, 26)
FAM = {}
for line in '''LB 100 60 60 40 30 70 40 20 50 30 10|RB 60 100 60 40 30 40 70 20 30 50 10|CB 60 60 100 65 40 20 20 15 10 10 15
DM 40 40 65 100 85 40 40 50 25 25 10|CM 30 30 40 85 100 55 55 75 40 40 25|LM 70 40 20 40 55 100 70 55 90 65 35
RM 40 70 20 40 55 70 100 55 65 90 35|AM 20 20 15 50 75 55 55 100 70 70 60|LW 50 30 10 25 40 90 65 70 100 80 60
RW 30 50 10 25 40 65 90 70 80 100 60|ST 10 10 15 10 25 35 35 60 60 60 100'''.replace('\n', '|').split('|'):
    m, *v = line.split(); FAM[m] = dict(zip(P, [0] + [int(x) * 10 for x in v]))
FAM['GK'] = {p: 1000 if p == 'GK' else 0 for p in P}
assert all(FAM[a][b] == FAM[b][a] for a in P for b in P)
FORM = {'4-4-2': 'GK LB CB CB RB LM CM CM RM ST ST'.split(), '4-3-3': 'GK LB CB CB RB DM CM CM LW ST RW'.split(),
        '4-2-3-1': 'GK LB CB CB RB DM DM LW AM RW ST'.split()}
COUNTS = dict(GK=3, LB=2, RB=2, CB=4, DM=1, CM=3, LM=1, RM=1, AM=1, LW=1, RW=1, ST=3)


def ability(a, pos, fam=1000, w=None):
    """Section 3: 0 to 10,000, whole numbers, rounded down, never below 0."""
    w = (w or ACTIVE)[ROW[pos]]; f = 1000 - (1000 - fam) * 500 // 1000; s = sum(w)
    n = sum(x * v * (f if i in MENTAL else 1000) for i, (x, v) in enumerate(zip(w, a))) - 1000 * s
    return max(0, n) * 10000 // (s * 19000)


def points(x): return 1 + x * 19 / 10000


def levels(row):
    """One starting value for each weight 0 to 5: rising with the weight, average player as near 11.00 as possible, then nearest to weight + c."""
    w = ACTIVE[row]; s = sum(w); c = 11 - sum(x * x for x in w) / s; best = None
    for off in itertools.product((-1, 0, 1), repeat=6):
        v = [round(c + k) + o for k, o in enumerate(off)]
        if any(v[k] > v[k + 1] for k in range(5)) or not all(1 <= x <= 20 for x in v): continue
        miss = abs(sum(x * v[x] for x in w) / s - 11)
        key = (max(0, round(miss - .1, 6)), sum((v[k] - c - k) ** 2 for k in range(6)), miss, v)
        if best is None or key < best: best = key
    return best[3]


LEVEL = {r: levels(r) for r in ACTIVE}
def start(pos):
    r = ROW[pos]; v = LEVEL[r]; w = PLANNED[r]
    if pos == 'GK': return [v[w[i]] if w[i] or i in KEEPING else (8 if i < 6 else 3) for i in range(31)]
    return [3 if i in KEEPING else v[w[i]] for i in range(31)]
START = {p: start(p) for p in P}


SKILL = {k: [A.index(a) for a in v.split()] for k, v in dict(
    Speed='Pace Acceleration', Air='Heading Strength', Running='Stamina WorkRate', Passing='Passing Vision Technique', Dribbling='Dribbling Agility FirstTouchAbility',
    Shooting='Finishing LongShots', Reading='Decisions Anticipation Positioning', Tackling='Tackling Aggression', Stopping='Reflexes OneVsOne',
    Claiming='Handling Aerial', Feet='Passing Kicking Throwing').items()}
SHAPES = dict(GK='Stopping Claiming Feet Reading', FB='Speed Air Running Passing Dribbling Reading Tackling', CB='Speed Air Passing Reading Tackling',
    DM='Speed Air Running Passing Reading Tackling', CM='Speed Running Passing Dribbling Shooting Reading Tackling', WM='Speed Running Passing Dribbling Shooting Tackling',
    AM='Speed Running Passing Dribbling Shooting Reading', W='Speed Running Passing Dribbling Shooting Reading', ST='Speed Air Passing Dribbling Shooting Reading')


ROUNDS = 2


def make(rng, main, delta=0, shaped=True, weak=None):
    x = list(START[main]); own = SHAPES[ROW[main]].split()
    up = rng.randrange(len(own)); down = rng.randrange(len(own) - 1); down += down >= up      # one strength, one different weakness
    if weak: down = own.index(weak); up = rng.randrange(len(own) - 1); up += up >= down       # the same even draw, seen from the weakness
    size = 2 + rng.randrange(3)
    if shaped:                                                       # the strength rises and the weakness falls by size; his other skills settle the difference
        w = ACTIVE[ROW[main]]; good, bad = SKILL[own[up]], SKILL[own[down]]
        for i in good: x[i] += size
        for i in bad: x[i] -= size
        owed = size * (sum(w[i] for i in bad) - sum(w[i] for i in good)); step = 1 if owed > 0 else -1
        for _ in range(ROUNDS):
            for i in range(31):
                if w[i] and i not in good and i not in bad and abs(owed) >= w[i]: x[i] += step; owed -= step * w[i]
    a = [max(1, min(20, max(1, min(20, z + rng.randrange(9) - 4)) + delta)) for z in x]
    f = dict(FAM[main]); near = [p for p in P if 400 <= f[p] < 900]
    roll = rng.randrange(100); n = 0 if roll < 5 else 1 if roll < 50 else 2 if roll < 85 else 3
    for k in range(3):
        pick, value = rng.getrandbits(64), 750 + rng.randrange(201)      # always drawn, used only when k < n
        if main == 'GK' or k >= n or not near: continue
        t = pick % sum(FAM[main][p] for p in near)
        for p in near:
            if t < FAM[main][p]: break
            t -= FAM[main][p]
        near.remove(p); f[p] = max(f[p], value)
    return main, a, f


def squad(rng, delta=0): return [make(rng, p, delta) for p, n in COUNTS.items() for _ in range(n)]


def assign(c):
    """Lowest total cost for the rows, one column each (Hungarian method, whole numbers of any size)."""
    n, m, INF = len(c), len(c[0]), 10 ** 60
    u, v, p, way = [0] * (n + 1), [0] * (m + 1), [0] * (m + 1), [0] * (m + 1)
    for i in range(1, n + 1):
        p[0], j0, mn, used = i, 0, [INF] * (m + 1), [False] * (m + 1)
        while True:
            used[j0] = True; i0, d, j1 = p[j0], INF, 0
            for j in range(1, m + 1):
                if not used[j]:
                    cur = c[i0 - 1][j - 1] - u[i0] - v[j]
                    if cur < mn[j]: mn[j], way[j] = cur, j0
                    if mn[j] < d: d, j1 = mn[j], j
            for j in range(m + 1):
                if used[j]: u[p[j]] += d; v[j] -= d
                else: mn[j] -= d
            j0 = j1
            if p[j0] == 0: break
        while j0: j1 = way[j0]; p[j0] = p[j1]; j0 = j1
    r = [0] * n
    for j in range(1, m + 1):
        if p[j]: r[p[j] - 1] = j - 1
    return r


def choose(players, places, ids):
    """Section 7: highest total, then the smallest sorted ids, then the smallest ids in place order. Returns indices into players."""
    n = len(players); o = sorted(range(n), key=lambda k: ids[k]); m = len(places); base = n ** m
    return [o[k] for k in assign([[(-ability(players[k][1], pos, players[k][2][pos]) * 2 ** n - 2 ** (n - 1 - rank)) * base + rank * n ** (m - 1 - q)
                                   for rank, k in enumerate(o)] for q, pos in enumerate(places)])]


def solve(sq, form, ids=None):
    """A main-position keeper in goal, the best assignment of the others to the ten places. ids default to the order in the list."""
    ids = ids or list(range(len(sq)))
    g = [k for k, x in enumerate(sq) if x[0] == 'GK']; f = [k for k, x in enumerate(sq) if x[0] != 'GK']
    keeper = min(g, key=lambda k: (-ability(sq[k][1], 'GK'), ids[k]))
    return [keeper] + [f[k] for k in choose([sq[k] for k in f], FORM[form][1:], [ids[k] for k in f])]


def total(sq, e, form): return sum(ability(sq[k][1], pos, sq[k][2][pos]) for k, pos in zip(e, FORM[form]))


rng = random.Random(28); mean = st.mean
print('1. Worked example: 10 in everything, 15 in Tackling, Positioning, Strength and Heading; main position CB')
ex = [15 if a in ('Tackling', 'Positioning', 'Strength', 'Heading') else 10 for a in A]
for q in ('CB', 'DM', 'LB', 'ST'): print('   %s at familiarity %4d: ability %d, %.2f points' % (q, FAM['CB'][q], ability(ex, q, FAM['CB'][q]), points(ability(ex, q, FAM['CB'][q]))))
print('\n2. Starting value for each weight, 0 to 5, and the average player')
for r, v in LEVEL.items():
    p = next(q for q in P if ROW[q] == r); x = ability(START[p], p)
    print('   %-2s %s  ability %d, %.2f points; with all 31 attributes switched on %.2f; plain average of 31 %.2f' % (r, v, x, points(x), points(ability(START[p], p, 1000, PLANNED)), sum(START[p]) / 31))
print('\n3. Starting attributes'); print('   %-17s ' % '' + ' '.join('%3s' % p for p in P))
for i, a in enumerate(A): print('   %-17s ' % a + ' '.join('%3d' % START[p][i] for p in P))
pool = [x for _ in range(300) for x in squad(rng)]; out = [x for x in pool if x[0] != 'GK']
own = lambda x: ability(x[1], x[0])
print('\n4. New players at an average club')
print('   ability in own position by position: ' + ' '.join('%s %.2f' % (p, points(mean(own(x) for x in pool if x[0] == p))) for p in P))
print('   spread (one standard deviation) %.2f points; lowest %d, highest %d of 10,000' % (st.pstdev([points(own(x)) for x in pool]), min(map(own, pool)), max(map(own, pool))))
away = lambda x: (max(ability(x[1], p, x[2][p]) for p in P[1:]) - own(x)) * 19 / 10000
share = lambda v, t: 100 * mean(z > t for z in v)
gap = [away(x) for x in out]; weakest = [away(x) for _ in range(150) for x in squad(rng, -3) if x[0] != 'GK']
print('   outfield players better somewhere else: %.1f%%, by a quarter of a point %.1f%%, by half a star (0.75 points) %.1f%%' % tuple(share(gap, t) for t in (0, .25, .75)))
print('   half a star, worst position: %.1f%%; at the weakest clubs: any amount %.1f%%, a quarter %.1f%%, half a star %.1f%%'
      % (max(share([g for g, x in zip(gap, out) if x[0] == p], .75) for p in P[1:]), *(share(weakest, t) for t in (0, .25, .75))))
k = [sum(f >= 750 for f in x[2].values()) - 1 for x in out]
big = {p: [away(make(rng, p)) for _ in range(2000)] for p in P[1:]}
print('   with 2,000 players in each position: a quarter of a point %.1f%%, half a star %.1f%%; a quarter by position: ' % tuple(100 * mean(z > t for v in big.values() for z in v) for t in (.25, .75))
      + ' '.join('%s %.0f%%' % (p, share(v, .25)) for p, v in big.items()) + '; half a star, worst %.1f%%' % max(share(v, .75) for v in big.values()))
print('   other positions known (75%% or more): none %.0f%%, one %.0f%%, two %.0f%%, three or more %.0f%%' % tuple(100 * mean(z == i if i < 3 else z > 2 for z in k) for i in range(4)))
lim = lambda v: 100 * mean(z in (1, 20) for x in v for z in x[1])
print('   attributes at 1 or 20: %.1f%% at an average club, %.1f%% at the weakest, %.1f%% at the strongest' % (lim(pool), *(lim([x for _ in range(60) for x in squad(rng, d)]) for d in (-3, 3))))
print('\n5. Selection, 210 squads at strengths -3 to +3')
sqs = [squad(rng, d) for d in range(-3, 4) for _ in range(30)]
for f in FORM:
    es = [solve(s, f) for s in sqs]; fam = [s[i][2][p] for s, e in zip(sqs, es) for i, p in zip(e, FORM[f])]
    same = True
    for s, e in list(zip(sqs, es))[::5]:
        o = rng.sample(range(len(s)), len(s)); same &= [o[k] for k in solve([s[k] for k in o], f, o)] == e
    print('   %-8s average %.2f points; starters below 70%% familiarity %.1f%%; same eleven, same places when shuffled: %s' % (f, points(mean(total(s, e, f) for s, e in zip(sqs, es)) / 11), 100 * mean(z < 700 for z in fam), same))
low = [(p, s[i][0]) for d in range(-3, 4) for _ in range(150) for s in [squad(rng, d)] for i, p in zip(solve(s, '4-4-2'), FORM['4-4-2']) if s[i][2][p] < 700]
print('   4-4-2 again with 1,050 more squads: below 70%% familiarity %.1f%%; of those, playing as a striker %.0f%%' % (100 * len(low) / 11550, 100 * mean(p == 'ST' for p, m in low)))
bad = 0
for _ in range(300):                                                  # against every possible choice; coarse attributes make ties common
    ps = [(m, [rng.choice((8, 12))] * 31, FAM[m]) for m in rng.choices(P[1:], k=6)]; pl = rng.choices(P[1:], k=3); ids = rng.sample(range(50), 6)
    best = min(itertools.permutations(range(6), 3), key=lambda c: (-sum(ability(ps[k][1], q, ps[k][2][q]) for k, q in zip(c, pl)), sorted(ids[k] for k in c), [ids[k] for k in c]))
    bad += list(best) != choose(ps, pl, ids)
print('   300 small cases against every possible choice: %d wrong' % bad)
swaps = []
for s in sqs[::3]:                                                    # leave one outfield player out, then add him back
    e = set(solve(s, '4-4-2')); k = rng.choice([k for k, x in enumerate(s) if x[0] != 'GK']); o = [z for z in range(len(s)) if z != k]
    b = {o[z] for z in solve([s[z] for z in o], '4-4-2', o)}; swaps.append(len(b - e)); assert k in e or b == e
print('   adding one player to %d squads never moves out more than %d other' % (len(swaps), max(swaps)))
print('\n6. Club strength: gap between the average eleven of clubs at -3 and +3')
g = {d: [(s, solve(s, '4-4-2')) for s in sqs[(d + 3) * 30:(d + 4) * 30]] for d in (-3, 3)}
new = {d: mean(points(total(s, e, '4-4-2') / 11) for s, e in v) for d, v in g.items()}; plain = {d: mean(sum(s[i][1]) / 31 for s, e in v for i in e) for d, v in g.items()}
print('   new rating %.2f; plain average of 31, used by the old quick simulation, %.2f' % (new[3] - new[-3], plain[3] - plain[-3]))
print('\n7. Stars at an average club: 3 = average of the best eleven, one star = 1.5 points')
star = lambda x, mid: max(.5, min(5, int((3 + (x - mid) / 1.5) * 2 + .5) / 2)); a, b = [], []
for s in [squad(rng) for _ in range(60)]:
    e = solve(s, '4-4-2'); mid = points(total(s, e, '4-4-2') / 11)
    for i, x in enumerate(s): (a if i in e else b).append(star(points(own(x)), mid))
for n, v in (('first eleven', a), ('everyone else', b)): print('   %-14s' % n + ' '.join('%.1f:%2.0f%%' % (h / 2, 100 * mean(z == h / 2 for z in v)) for h in range(1, 11)))
print('\n8. One attribute point at the highest weight adds this much ability: ' + ' '.join('%s %d' % (r, max(w) * 10000 // (sum(w) * 19)) for r, w in ACTIVE.items()))
print('\n9. Centre backs, 6,000 of each: average attributes and ability')
for name, weak, shaped in (('no strength or weakness', None, False), ('any strength and weakness', None, True), ('not weak in the air', 'other', True), ('weak in the air', 'Air', True), ('slow', 'Speed', True)):
    c = [make(rng, 'CB', 0, shaped, rng.choice(['Speed', 'Passing', 'Reading', 'Tackling']) if weak == 'other' else weak)[1] for _ in range(6000)]; q = [points(ability(a, 'CB')) for a in c]
    print('   %-26s' % name + ', '.join('%s %.1f' % (z, mean(a[A.index(z)] for a in c)) for z in ('Heading', 'Strength', 'Positioning', 'Tackling', 'Pace'))
          + '; rated %.2f, spread %.2f' % (mean(q), st.pstdev(q)))
print('\n10. Weighted attributes across all new outfield players: one standard deviation inside a position')
for name, shaped in (('without', False), ('with', True)):
    c = [make(rng, p, 0, shaped)[1] for p in P[1:] for _ in range(300)]
    k = [st.pstdev([c[(j * 300) + n][i] for n in range(300)]) for j, p in enumerate(P[1:]) for i in range(31) if ACTIVE[ROW[p]][i] >= 3]
    print('   %-8s %.2f points' % (name, mean(k)))
print('\n11. Prices at peak age, 9,400 for each point: before 102,900 outfield and 107,700 keepers (average attribute with today\'s position bonus)')
print('   now outfield %.0f, keepers %.0f' % (9400 * mean(points(own(x)) for x in out), 9400 * mean(points(own(x)) for x in pool if x[0] == 'GK')))


def mix(x):
    """SplitMix64, one step."""
    m = 0xFFFFFFFFFFFFFFFF; z = (x + 0x9E3779B97F4A7C15) & m
    z = ((z ^ (z >> 30)) * 0xBF58476D1CE4E5B9) & m; z = ((z ^ (z >> 27)) * 0x94D049BB133111EB) & m
    return z ^ (z >> 31)


def grow(a, pos, pid):
    """Section 5: seven yearly points from 17 to 24 on the birthday, as in a new game, each to the attribute picked by player and day."""
    w = ACTIVE[ROW[pos]]; a = list(a)
    for y in range(17, 24):
        t = mix((pid << 32) + 365 * y) % sum(w); i = 0
        while t >= w[i]: t -= w[i]; i += 1
        while a[i] == 20 or not w[i]: i = (i + 1) % 31
        a[i] += 1
    return a


print('\n12. Growth from 17 to 24 in part 1, 3,000 players each: the weakness stays')
for pos, weak, at in (('CB', 'Air', 'Heading'), ('LB', 'Speed', 'Pace'), ('ST', 'Shooting', 'Finishing')):
    v = {k: [make(rng, pos, 0, True, z)[1] for z in (weak if k == 'weak' else rng.choice([q for q in SHAPES[ROW[pos]].split() if q != weak]) for _ in range(3000))] for k in ('weak', 'others')}
    print('   %s %-10s' % (pos, at) + '; '.join('%s %.1f to %.1f' % (k, mean(x[A.index(at)] for x in u), mean(grow(x, pos, n)[A.index(at)] for n, x in enumerate(u))) for k, u in v.items()))
g = {r: mean(ability(grow(x, p, n), p) - ability(x, p) for n in range(2000) for x in [make(rng, p)[1]]) / 7 for r in ACTIVE for p in [next(q for q in P if ROW[q] == r)]}
print('   ability gained for each point: ' + ' '.join('%s %.0f' % z for z in g.items()))
worst = {}; place = 0                                                 # real ids: club x 25 + place in the squad, 400 clubs, average starting attributes
for p, n in COUNTS.items():
    w = ACTIVE[ROW[p]]; got = [0] * 31
    for club in range(400):
        for k in range(n):
            pid = club * 25 + place + k; b = grow(START[p], p, pid); got = [z + b[i] - START[p][i] for i, z in enumerate(got)]
    worst[p] = max(abs(z / sum(got) - w[i] / sum(w)) for i, z in enumerate(got)); place += n
print('   largest gap between the share of points an attribute gets and its share of the weights: %.1f percentage points' % (100 * max(worst.values())))
t = mix((177 << 32) + 7300); print('   worked example: player 177 aged 7,300 days, centre back: SplitMix64 gives %d, t = %d of 40' % (t, t % 40))
