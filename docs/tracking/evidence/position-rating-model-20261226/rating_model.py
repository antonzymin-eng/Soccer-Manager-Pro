"""Rough model for docs/tracking/position-rating-design.md. Created December 26, 2026.

Purpose: test the proposed positions, weights, suitability and team selection on generated squads.
It is not the game's code and not a measurement of the game. Standard library only.
Run: python3 rating_model.py > output.txt
"""
import random, statistics as st

A = ('Pace Acceleration Agility Balance Strength Stamina Passing Technique Finishing LongShots Dribbling Crossing '
     'Heading Decisions Vision Composure Anticipation WorkRate Aggression Positioning Reflexes Handling Aerial OneVsOne '
     'Throwing Kicking Tackling Marking Concentration Teamwork FirstTouch').split()
IX = {a: i for i, a in enumerate(A)}
GKA = range(20, 26)
P = 'GK LB RB CB DM CM LM RM AM LW RW ST'.split()
ROW = dict(GK='GK', LB='FB', RB='FB', CB='CB', DM='DM', CM='CM', LM='WM', RM='WM', AM='AM', LW='W', RW='W', ST='ST')
#      Pac Acc Agi Bal Str Sta Pas Tec Fin LSh Dri Cro Hea Dec Vis Com Ant WRa Agg Pos|Ref Han Aer 1v1 Thr Kic|Tac Mar Con Tea FTo
W = {
 'GK': (0, 1, 2, 1, 1, 0, 1, 0, 0, 0, 0, 0, 0, 2, 0, 2, 2, 0, 0, 4, 5, 5, 4, 4, 2, 2, 0, 0, 2, 0, 0),
 'FB': (4, 3, 2, 1, 1, 4, 2, 2, 0, 0, 2, 3, 1, 2, 1, 1, 3, 3, 1, 3, 0, 0, 0, 0, 0, 0, 4, 3, 2, 2, 2),
 'CB': (2, 2, 1, 1, 4, 1, 2, 1, 0, 0, 0, 0, 4, 3, 0, 2, 3, 1, 2, 5, 0, 0, 0, 0, 0, 0, 5, 5, 3, 1, 1),
 'DM': (1, 1, 1, 1, 3, 3, 4, 2, 0, 1, 0, 0, 1, 4, 2, 2, 4, 3, 2, 4, 0, 0, 0, 0, 0, 0, 4, 3, 2, 3, 2),
 'CM': (1, 1, 1, 1, 1, 4, 5, 3, 1, 2, 2, 0, 0, 4, 4, 2, 2, 3, 1, 2, 0, 0, 0, 0, 0, 0, 2, 1, 1, 3, 3),
 'WM': (4, 4, 2, 1, 1, 4, 3, 3, 1, 1, 4, 4, 0, 2, 2, 1, 1, 3, 0, 1, 0, 0, 0, 0, 0, 0, 1, 1, 0, 2, 3),
 'AM': (2, 2, 2, 2, 0, 2, 4, 4, 3, 3, 3, 0, 0, 3, 5, 3, 2, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 4),
 'W':  (5, 4, 3, 2, 0, 2, 2, 3, 3, 2, 5, 3, 0, 2, 2, 2, 2, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 3),
 'ST': (4, 4, 2, 2, 3, 1, 1, 2, 5, 2, 3, 0, 3, 2, 1, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 3)}
assert all(len(w) == 31 for w in W.values())
FULL = W
UNREAD = [IX[a] for a in ('Crossing', 'Marking', 'Concentration', 'Teamwork')]   # no match code uses these today (G015)
W = {k: tuple(0 if i in UNREAD else v for i, v in enumerate(w)) for k, w in FULL.items()}
# suitability per mille for a player whose main position is the first name; left side only, mirrored for the right
_S = '''LB RB 600|LB CB 600|LB DM 400|LB CM 300|LB LM 700|LB RM 400|LB AM 200|LB LW 500|LB RW 300|LB ST 100
CB DM 650|CB CM 400|CB LM 200|CB AM 150|CB LW 100|CB ST 150|DM CM 850|DM LM 400|DM AM 500|DM LW 250|DM ST 100
CM LM 550|CM AM 750|CM LW 400|CM ST 250|LM RM 700|LM AM 550|LM LW 900|LM RW 650|LM ST 350|AM LW 700|AM ST 600
LW RW 800|LW ST 600'''
MIR = dict(LB='RB', RB='LB', LM='RM', RM='LM', LW='RW', RW='LW')
S = {(p, p): 1000 for p in P}
for e in _S.replace('\n', '|').split('|'):
    a, b, v = e.split(); v = int(v)
    for x, y in ((a, b), (MIR.get(a, a), MIR.get(b, b))): S[x, y] = S[y, x] = v
for p in P[1:]: S['GK', p] = S[p, 'GK'] = 0
assert len(S) == 144
KNOW = [IX[a] for a in 'Decisions Vision Composure Anticipation WorkRate Aggression Positioning Concentration Teamwork'.split()]
LOSS = 500        # per mille lost from the nine mental attributes at familiarity 0
KNOWS = 750       # per mille: from here on he "knows" the position
EXTRA = (5, 45, 35, 15)   # percent of outfield players who start with 0, 1, 2 or 3 personally learned positions


def base(main): return {p: S[main, p] for p in P}


def familiarity(rng, main):
    f = base(main)
    if main == 'GK': return f
    n = rng.choices(range(4), EXTRA)[0]; near = [p for p in P[1:] if 400 <= f[p] < 900]
    for _ in range(n):
        if not near: break
        p = rng.choices(near, [f[x] for x in near])[0]; near.remove(p); f[p] = max(f[p], rng.randint(KNOWS, 950))
    return f


def effective(a, s, loss=None):
    f = 1000 - (1000 - s) * (LOSS if loss is None else loss) // 1000
    return [v * f // 10 if i in KNOW else v * 100 for i, v in enumerate(a)]   # hundredths of a point


def rating(a, fam, pos, loss=None):
    """Hundredths of a point on the 1 to 20 scale, whole numbers only."""
    w = W[ROW[pos]]; e = effective(a, fam[pos], loss)
    return sum(x * y for x, y in zip(w, e)) // sum(w)


TARGET = 11.0
def profile(pos):
    """Average generated value for each attribute, so that every position rates TARGET at its own position."""
    w = W[ROW[pos]]; n = sum(w); out = [i for i in range(31) if (i in GKA) == (pos == 'GK') or w[i]]
    c = TARGET - sum(x * x for x in w) / n
    return [c + w[i] if i in out else 8.0 if i < 6 else 10.0 if i in UNREAD and pos != 'GK' else 3.0 for i in range(31)]


def level(pos):
    """Rounds the profile, then moves single attributes by one until the position rates TARGET as closely as whole numbers allow."""
    x = [round(v) for v in profile(pos)]
    miss = lambda y: abs(rating(y, base(pos), pos) - TARGET * 100)
    while True:
        best = min(((miss(x[:i] + [x[i] + d] + x[i+1:]), W[ROW[pos]][i], i, d) for i in range(31) for d in (-1, 1) if W[ROW[pos]][i]))
        if best[0] >= miss(x): return x
        x[best[2]] += best[3]


PROF = {p: level(p) for p in P}


def use_all_attributes():
    global W, PROF
    W = FULL; PROF = {p: level(p) for p in P}


TEMPLATE = dict(GK=3, LB=2, RB=2, CB=4, DM=1, CM=3, LM=1, RM=1, AM=1, LW=1, RW=1, ST=3)
F = {'4-4-2': 'GK LB CB CB RB LM CM CM RM ST ST'.split(), '4-3-3': 'GK LB CB CB RB DM CM CM LW ST RW'.split(),
     '4-2-3-1': 'GK LB CB CB RB DM DM LW AM RW ST'.split()}
GROUP = dict(GK='G', LB='D', RB='D', CB='D', DM='M', CM='M', LM='M', RM='M', AM='M', LW='F', RW='F', ST='F')
OLD = {'4-4-2': 'GDDDDMMMMFF', '4-3-3': 'GDDDDMMMFFF', '4-2-3-1': 'GDDDDMMMMMF'}


def squad(rng, delta=0):
    sq = []
    for p, n in TEMPLATE.items():
        for _ in range(n):
            q = rng.randint(-1, 1)
            sq.append((p, [max(1, min(20, PROF[p][i] + q + delta + rng.randint(-3, 3))) for i in range(31)], familiarity(rng, p)))
    return sq


def best_eleven(sq, form):
    """Best total rating: exact assignment (Hungarian method) of players to the eleven places."""
    n, m = 11, len(sq); INF = 10**9
    c = [[-(rating(a, fam, pos) if (mp == 'GK') == (pos == 'GK') else -10**6) for mp, a, fam in sq] for pos in F[form]]
    u, v, p, way = [0]*(n+1), [0]*(m+1), [0]*(m+1), [0]*(m+1)
    for i in range(1, n+1):
        p[0] = i; j0 = 0; mn = [INF]*(m+1); used = [False]*(m+1)
        while True:
            used[j0] = True; i0 = p[j0]; d = INF; j1 = 0
            for j in range(1, m+1):
                if not used[j]:
                    cur = c[i0-1][j-1] - u[i0] - v[j]
                    if cur < mn[j]: mn[j] = cur; way[j] = j0
                    if mn[j] < d: d = mn[j]; j1 = j
            for j in range(m+1):
                if used[j]: u[p[j]] += d; v[j] -= d
                else: mn[j] -= d
            j0 = j1
            if p[j0] == 0: break
        while j0: j1 = way[j0]; p[j0] = p[j1]; j0 = j1
    r = [0]*11
    for j in range(1, m+1):
        if p[j]: r[p[j]-1] = j-1
    return r


def greedy(sq, form):
    r = []
    for pos in F[form]:
        r.append(max((k for k in range(len(sq)) if k not in r and (sq[k][0] == 'GK') == (pos == 'GK')),
                     key=lambda k: (rating(sq[k][1], sq[k][2], pos), -k)))
    return r


def old_eleven(sq, form, order=None):
    r = []
    for g in OLD[order or form]:
        r.append(max((k for k in range(len(sq)) if k not in r and GROUP[sq[k][0]] == g), key=lambda k: (sum(sq[k][1]), -k)))
    return r


def eleven_rating(sq, e, form): return sum(rating(sq[k][1], sq[k][2], pos) for k, pos in zip(e, F[form])) / 1100


def stars(r, middle):
    return max(.5, min(5, int((3 + (r - middle) / 1.5) * 2 + .5) / 2))


def main():
    rng = random.Random(26)
    print('1. Average player, by main position (rows), rated at each position (columns)')
    print('main  ' + ' '.join('%5s' % p for p in P))
    pool = {p: [x[1] for _ in range(400) for x in squad(rng) if x[0] == p][:400] for p in P}
    for m in P: print('%-5s ' % m + ' '.join('%5.1f' % (st.mean(rating(a, base(m), p) for a in pool[m]) / 100) for p in P))
    alls = [(m, a) for m in P[1:] for a in pool[m]]
    print('average profile at its own position: %.2f to %.2f' % tuple(f(rating(PROF[p], base(p), p) / 100 for p in P) for f in (min, max)))
    print('\n2. Before personal positions: outfield players who rate higher at some other position than their own: %.1f%% (%.1f%% if familiarity is ignored)' % tuple(
        100 * st.mean(max(rating(a, base(m), p, l) for p in P[1:]) > rating(a, base(m), m) for m, a in alls) for l in (500, 0)))
    sp = [st.pstdev([rating(a, base(m), m) / 100 for a in pool[m]]) for m in P]
    print('   spread of ratings inside a position, one standard deviation: %.2f to %.2f points' % (min(sp), max(sp)))

    print('\n3. Team selection, 600 squads: average rating of the eleven in its places')
    sqs = [squad(rng, d) for d in (-3, -2, -1, 0, 1, 2, 3) for _ in range(86)][:600]
    for f in F:
        opt, gr, old, stk = [], [], [], []; out = []; diff = []
        for s in sqs:
            o = best_eleven(s, f); opt.append(eleven_rating(s, o, f)); gr.append(eleven_rating(s, greedy(s, f), f))
            od = old_eleven(s, f); old.append(eleven_rating(s, od, f)); stk.append(eleven_rating(s, old_eleven(s, f, '4-4-2'), f))
            out.append(sum(s[k][0] != pos for k, pos in zip(o, F[f]))); diff.append(len(set(o) - set(od)))
        print('  %-8s best %.2f | one place at a time %.2f (worse in %2.0f%% of squads) | today, right shape %.2f | today, always 4-4-2 %.2f | '
              'players changed %.1f | played away from main position %.1f' % (f, st.mean(opt), st.mean(gr), 100 * st.mean(a - b > .001 for a, b in zip(opt, gr)),
              st.mean(old), st.mean(stk), st.mean(diff), st.mean(out)))

    ps = [(x, s) for s in sqs for x in s if x[0] != 'GK']
    kn = [sum(x[2][p] >= KNOWS for p in P) - 1 for x, _ in ps]
    print('\n   Outfield players who know (75%% or more) no other position: %.0f%%, one: %.0f%%, two: %.0f%%, three or more: %.0f%%' % tuple(100 * st.mean(k == i if i < 3 else k > 2 for k in kn) for i in range(4)))
    print('   Outfield players who rate higher somewhere than in their main position: %.0f%%' % (100 * st.mean(max(rating(x[1], x[2], p) for p in P[1:]) > rating(x[1], x[2], x[0]) for x, _ in ps)))
    for f in F:
        v = [s[k][2][pos] for s in sqs[::4] for k, pos in zip(best_eleven(s, f), F[f])]
        print('   %-8s automatic picks: starters at 90%% familiarity or more %.0f%%, below 70%% %.1f%%, below 50%% %.1f%%' % (f, 100 * st.mean(x >= 900 for x in v), 100 * st.mean(x < 700 for x in v), 100 * st.mean(x < 500 for x in v)))

    print('\n4. A group is missing (4-4-2, average clubs): rating of the eleven')
    av = [squad(rng) for _ in range(150)]
    full = st.mean(eleven_rating(s, best_eleven(s, '4-4-2'), '4-4-2') for s in av); print('  full squad %.2f' % full)
    for name, gone in (('no strikers', {'ST'}), ('no forwards at all', {'ST', 'LW', 'RW'}), ('no centre backs', {'CB'}), ('no full backs', {'LB', 'RB'})):
        r = [[x for x in s if x[0] not in gone] for s in av]
        print('  %-20s %.2f' % (name, st.mean(eleven_rating(s, best_eleven(s, '4-4-2'), '4-4-2') for s in r)))

    print('\n5. Strength of the penalty: a centre back used elsewhere, and how often teams still use a player out of position')
    global LOSS
    for l in (0, 250, 500, 750):
        LOSS = l
        print('  loss %3d: CB at DM %.1f, at LB %.1f, at ST %.1f | places filled away from main position in 4-3-3: %.1f of 11' % (
            l, *[st.mean(rating(a, base('CB'), p) for a in pool['CB']) / 100 for p in ('DM', 'LB', 'ST')],
            st.mean(sum(s[k][0] != pos for k, pos in zip(best_eleven(s, '4-3-3'), F['4-3-3'])) for s in av)))
    LOSS = 500

    print('\n6. Club strength: average eleven by the strength given at the start')
    for d in (-3, 0, 3):
        t = [squad(rng, d) for _ in range(80)]
        print('  %+d: new rating %.2f, plain average of 31 %.2f' % (d, st.mean(eleven_rating(s, best_eleven(s, '4-4-2'), '4-4-2') for s in t),
              st.mean(sum(sum(s[k][1]) for k in old_eleven(s, '4-4-2')) / 341 for s in t)))

    ex = [10] * 31
    for n in ('Tackling', 'Positioning', 'Strength', 'Heading'): ex[IX[n]] = 15
    print('\n7. Worked example: all attributes 10, but Tackling, Positioning, Strength and Heading 15; main position centre back')
    for q in ('CB', 'LB', 'DM', 'ST'):
        w = W[ROW[q]]; e = effective(ex, S['CB', q])
        print('  %-3s %.2f = %d / %d; mental attributes at 10 count as %.2f, Positioning as %.2f' % (q, rating(ex, base('CB'), q) / 100, sum(x * y for x, y in zip(w, e)), sum(w), e[IX['Decisions']] / 100, e[IX['Positioning']] / 100))


    print('\n8. Stars: 3 stars = average of the best eleven, one star = 1.5 rating points, rounded to halves')
    own, other, gap = [], [], []
    for s in av:
        e = best_eleven(s, '4-4-2'); m = eleven_rating(s, e, '4-4-2')
        for k, x in enumerate(s): (own if k in e else other).append(stars(rating(x[1], x[2], x[0]) / 100, m))
    for n, v in (('first eleven', own), ('others in the squad', other)):
        print('  %-20s ' % n + ' '.join('%.1f:%2.0f%%' % (h / 2, 100 * st.mean(x == h / 2 for x in v)) for h in range(1, 11)))
    print('  a typical starter of a club 3 points stronger: %.1f stars, 3 points weaker: %.1f' % (stars(14.6, 11.6), stars(8.6, 11.6)))

    print('\n9. Morale, per mille, played out of position in a match every 7 days (fades 5% a day, cap 200)')
    for name, fam in (('CB at ST', 150), ('CB at LB', 600), ('LB at LW', 500), ('CM at DM', 850)):
        for who, rel, skill in (('good', 900, 900), ('neutral', 500, 500), ('poor', 100, 100)):
            hit = -(max(0, 700 - fam) * (2000 - rel - skill) // 10000)
            x = 0; low = []
            for _ in range(10):
                x = max(-200, x + hit); low.append(x)
                for _ in range(7): x = -(-x * 950 // 1000)
            print('  %-9s %-8s one match %4d, after 5 in a row %4d, after 10 %4d' % (name, who, low[0], low[4], low[9]))


main()
use_all_attributes()
print('\n' + '=' * 60 + '\nTHE SAME, once a match uses all 31 attributes\n' + '=' * 60)
main()
