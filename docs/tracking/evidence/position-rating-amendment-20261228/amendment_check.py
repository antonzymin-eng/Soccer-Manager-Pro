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
    Shooting='Finishing LongShots', Reading='Decisions Anticipation Positioning', Tackling='Tackling Marking Aggression', Stopping='Reflexes OneVsOne',
    Claiming='Handling Aerial', Feet='Passing Kicking Throwing').items()}
SHAPES = dict(GK='Stopping Claiming Feet Reading', FB='Speed Air Running Passing Dribbling Reading Tackling', CB='Speed Air Passing Reading Tackling',
    DM='Speed Air Running Passing Reading Tackling', CM='Speed Running Passing Dribbling Shooting Reading Tackling', WM='Speed Running Passing Dribbling Shooting Tackling',
    AM='Speed Running Passing Dribbling Shooting Reading', W='Speed Running Passing Dribbling Shooting Reading', ST='Speed Air Passing Dribbling Shooting Reading')


def make(rng, main, delta=0, shaped=True, weak=None):
    x = list(START[main]); own = SHAPES[ROW[main]].split()
    up = rng.randrange(len(own)); down = rng.randrange(len(own) - 1); down += down >= up      # one strength, one different weakness
    if weak: down = own.index(weak); up += up == down and (1 if up == 0 else -1)
    minus = 2 + rng.randrange(3)
    if shaped:                                                       # the weakness is made up in full by the strength, then by his other skills
        w, bad = ACTIVE[ROW[main]], SKILL[own[down]]; lost = 0
        for i in bad: x[i] -= minus; lost += w[i] * minus
        good = [i for i in SKILL[own[up]] if w[i] and i not in bad]; rest = [i for i in range(31) if w[i] and i not in good and i not in bad]
        for group, most in ((good, 4), (rest, 2)):
            for _ in range(most):
                for i in group:
                    if lost >= w[i]: x[i] += 1; lost -= w[i]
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


def solve(sq, form):
    """Best total for eleven places (Hungarian method); a keeper in the outfield or the reverse is used only when it cannot be avoided."""
    n, m, INF = 11, len(sq), 10 ** 12
    c = [[(0 if (x[0] == 'GK') == (pos == 'GK') else 10 ** 6) - ability(x[1], pos, x[2][pos]) for x in sq] for pos in FORM[form]]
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
    r = [0] * 11
    for j in range(1, m + 1):
        if p[j]: r[p[j] - 1] = j - 1
    return r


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
gap = [(max(ability(x[1], p, x[2][p]) for p in P[1:]) - own(x)) * 19 / 10000 for x in out]
print('   outfield players better somewhere else: %.1f%%, by a quarter of a point %.1f%%, by half a star (0.75 points) %.1f%%' % tuple(100 * mean(z > t for z in gap) for t in (0, .25, .75)))
k = [sum(f >= 750 for f in x[2].values()) - 1 for x in out]
print('   other positions known (75%% or more): none %.0f%%, one %.0f%%, two %.0f%%, three or more %.0f%%' % tuple(100 * mean(z == i if i < 3 else z > 2 for z in k) for i in range(4)))
print('   attributes held at the 1 or 20 limit: %.2f%%' % (100 * mean(z in (1, 20) for x in pool for z in x[1])))
print('\n5. Selection, 210 squads at strengths -3 to +3')
sqs = [squad(rng, d) for d in range(-3, 4) for _ in range(30)]
for f in FORM:
    es = [solve(s, f) for s in sqs]; fam = [s[i][2][p] for s, e in zip(sqs, es) for i, p in zip(e, FORM[f])]
    same = all(total(s, e, f) == total(t, solve(t, f), f) for s, e in list(zip(sqs, es))[::5] for t in [rng.sample(s, len(s))])
    print('   %-8s average %.2f points; starters below 70%% familiarity %.1f%%; shuffled squad gives the same total: %s' % (f, points(mean(total(s, e, f) for s, e in zip(sqs, es)) / 11), 100 * mean(z < 700 for z in fam), same))
s = [x for x in squad(rng) if x[0] != 'GK']; e = solve(s, '4-4-2')
print('   no keeper left: a %s goes in goal, rated %.1f points' % (s[e[0]][0], points(ability(s[e[0]][1], 'GK', 0))))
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
for name, weak, shaped in (('no strength or weakness', None, False), ('any strength and weakness', None, True), ('weak in the air', 'Air', True), ('slow', 'Speed', True)):
    c = [make(rng, 'CB', 0, shaped, weak)[1] for _ in range(6000)]; q = [points(ability(a, 'CB')) for a in c]
    print('   %-26s' % name + ', '.join('%s %.1f' % (z, mean(a[A.index(z)] for a in c)) for z in ('Heading', 'Strength', 'Positioning', 'Tackling', 'Pace'))
          + '; rated %.2f, spread %.2f' % (mean(q), st.pstdev(q)))
print('\n10. Weighted attributes across all new outfield players: one standard deviation inside a position')
for name, shaped in (('without', False), ('with', True)):
    c = [make(rng, p, 0, shaped)[1] for p in P[1:] for _ in range(300)]
    k = [st.pstdev([c[(j * 300) + n][i] for n in range(300)]) for j, p in enumerate(P[1:]) for i in range(31) if ACTIVE[ROW[p]][i] >= 3]
    print('   %-8s %.2f points' % (name, mean(k)))
