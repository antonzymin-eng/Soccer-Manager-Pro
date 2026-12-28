"""Rough model of ageing for docs/tracking/youth-growth-facilities-design.md. Created December 28, 2026.

Purpose: follow one average player in each position from 24 to 38 under the proposed ageing rule, on the proposed rating.
It is not the game's code and not a measurement of the game. Standard library only.
Run: python3 -I ageing_model.py > ageing_output.txt
"""
import importlib.util, io, contextlib, os
here = os.path.dirname(os.path.abspath(__file__))
spec = importlib.util.spec_from_file_location('check', os.path.join(here, 'amendment_check.py'))
c = importlib.util.module_from_spec(spec)
with contextlib.redirect_stdout(io.StringIO()): spec.loader.exec_module(c)

FAST = {c.A.index(a) for a in 'Pace Acceleration Agility Stamina'.split()}
SLOW = {c.A.index(a) for a in 'Balance Strength'.split()}
EARLY, LATE, MIND = .035, .10, .15
ramp = lambda age, start, years: max(0., min(1., (age - start) / years))


def change(i, age, drop, x):
    """Points a year for one attribute now at x, without the growth a young player still has."""
    if i in FAST | SLOW: return -x * (EARLY * ramp(age, 26, 2) + LATE * ramp(age, drop, 2)) * (.5 if i in SLOW else 1)
    if i in c.MENTAL: return MIND if age >= 26 else 0
    return -.20 * ramp(age, 33, 2)


def path(pos, drop):
    a = [float(x) for x in c.START[pos]]; out = {}
    for m in range(24 * 12, 38 * 12 + 1):
        if m % 12 == 0:
            w = c.ACTIVE[c.ROW[pos]]; g = lambda s: sum(a[i] for i in s) / len(s)
            out[m // 12] = (sum(x * y for x, y in zip(w, a)) / sum(w), g(FAST), g(SLOW), g(c.MENTAL))
        a = [max(1., min(20., x + change(i, m / 12, drop, x) / 12)) for i, x in enumerate(a)]
    return out


AGES = (24, 26, 28, 30, 32, 33, 34, 35, 36, 37, 38)
print('1. Rating by age, average player, turning point at 32 (keepers 35)')
print('      ' + ' '.join('%5d' % a for a in AGES) + '   best at')
for p in 'GK LB CB DM CM LM AM LW ST'.split():
    r = path(p, 35 if p == 'GK' else 32); top = max(r, key=lambda k: r[k][0])
    print('   %-2s ' % p + ' '.join('%5.1f' % r[a][0] for a in AGES) + '   %d' % top)
print('\n2. The same left winger with an early, normal and late turning point: rating, then speed (Pace, Acceleration, Agility, Stamina)')
for d in (30, 32, 34):
    r = path('LW', d); print('   %d  ' % d + ' '.join('%5.1f' % r[a][0] for a in AGES) + '\n       ' + ' '.join('%5.1f' % r[a][1] for a in AGES))
r = path('CB', 32); print('\n3. Centre back, turning point 32: speed, strength and balance, mental')
for k, n in ((1, 'speed'), (2, 'strength'), (3, 'mental')): print('   %-9s' % n + ' '.join('%5.1f' % r[a][k] for a in AGES))

print('\n4. 80 created players in each position, their own turning points (30 to 34, keepers 33 to 37)')
print('      third year after the turning point against the two years before: how many times faster speed falls; speed at 35, share of its level at 24')
rng = c.random.Random(16)
def one(pos, a, drop):
    a = [float(x) for x in a]; out = {}
    for m in range(24 * 12, 40 * 12 + 1):
        if m % 12 == 0: out[m // 12] = (sum(a[i] for i in FAST) / 4, sum(x * y for x, y in zip(c.ACTIVE[c.ROW[pos]], a)) / sum(c.ACTIVE[c.ROW[pos]]))
        a = [max(1., min(20., x + change(i, m / 12, drop, x) / 12)) for i, x in enumerate(a)]
    return out
for name, delta in (('average club', 0), ('weakest', -3)):
    line = []; over = []
    for p in 'GK LB CB DM CM LM AM LW ST'.split():
        b = f = s35 = s24 = 0
        for _ in range(80):
            d = 30 + rng.randrange(5) + (3 if p == 'GK' else 0); r = one(p, c.make(rng, p, delta)[1], d)
            b += (r[d - 2][0] - r[d][0]) / 2; f += r[d + 2][0] - r[d + 3][0]; s35 += r[35][0]; s24 += r[24][0]; over.append(max(v[1] for v in r.values()) - r[26][1])
        line.append('%s %.1f, %.1f, %.0f%%' % (p, f / b, s35 / 80, 100 * s35 / s24))
    print('   %-13s' % name + '; '.join(line)); print('      highest rating after 26 is above the one at 26 by %.2f on average, %.2f at most' % (sum(over) / len(over), max(over)))
