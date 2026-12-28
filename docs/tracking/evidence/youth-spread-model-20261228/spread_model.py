"""Rough model behind the wider spread of youngsters in docs/tracking/youth-growth-facilities-design.md. Created December 28, 2026.

Purpose: rerun the 30-season youth model on the new rating and the new ageing rule, and compare ways to spread arrivals.
It reuses youth_model.py and ageing_model.py from the neighbouring evidence folders and replaces only how players arrive, start and age.
It is not the game's code: no transfers, injuries, matches, training or playing time. Standard library only.
Run: python3 -I spread_model.py > output.txt
"""
import contextlib, importlib.util, io, os, random, statistics as st, sys
from multiprocessing import Pool
here = os.path.dirname(os.path.abspath(__file__))


def load(name, *path):
    spec = importlib.util.spec_from_file_location(name, os.path.join(here, '..', *path)); m = sys.modules[name] = importlib.util.module_from_spec(spec)
    with contextlib.redirect_stdout(io.StringIO()): spec.loader.exec_module(m)
    return m


y = load('youth', 'youth-growth-model-20261226', 'youth_model.py')
a = load('ageing', 'position-rating-amendment-20261228', 'ageing_model.py')
y.PB = [1] * 4                                   # every position now averages 11
KINDS = [['GK'], ['LB', 'LB', 'CB', 'CB'], ['DM', 'CM', 'CM', 'CM', 'LM', 'LM', 'AM'], ['LW', 'LW', 'ST', 'ST', 'ST']]


def curve(pos, drop):
    """Yearly change of rating from 26, for an average player."""
    r = a.path(pos, drop); return [r[k + 1][0] - r[k][0] if 26 <= k < 38 else 0 for k in range(24, 39)]


AGEING = {(p, d): curve(p, d) for g in KINDS for p in set(g) for d in ((33, 34, 35, 36, 37) if p == 'GK' else (30, 31, 32, 33, 34))}


class P: __slots__ = ('p', 'a', 'r', 'pot', 'ret', 'r0', 'a0', 'h', 'src', 'age')


def body(r, p): return AGEING[r.choice(KINDS[p]), 30 + r.randrange(5) + (3 if p == 0 else 0)]


def grow(q, E=1.):
    for _ in range(4):
        if q.pot > q.r: q.r += (q.pot - q.r) * y.R * E * y.g(q.a) / 4
        if q.a >= 26: q.r += q.age[min(14, int(q.a) - 24)] / 4
        q.a += .25
    q.h.append((q.a, q.r))


def quality(r, s, o, exc):
    """Points above the average club's average potential, for a club s points from average."""
    z = r.gauss(0, max(.4, o['sd'] + o['wide'] * s))
    if r.random() < exc: z += r.uniform(1.5, 3.5)
    return o['mean'] * s + z, z


def newcomer(r, p, age, base, s, o, exc):
    q = P(); up, z = quality(r, s, o, exc); room = max(.6, 2.9 + .55 * z + r.gauss(0, .6))
    q.p = p; q.a = age; q.pot = min(19, base + 1 + up); q.r = max(1, q.pot - room); q.r0 = q.r; q.a0 = age; q.ret = y.ret(r, p); q.h = []; q.src = 1; q.age = body(r, p)
    return q


def senior(r, p, age, dl):
    q = P(); ad = 11 + dl + r.gauss(0, .7); room = (1 + r.random() * 3) * (y.rem(age) / y.rem(16.5)); q.age = body(r, p)
    q.p = p; q.a = age; q.pot = ad + .2 * room; q.r = ad - .8 * room if age < 26 else ad + sum(q.age[2:int(age) - 24]); q.r0 = q.r; q.a0 = age; q.ret = y.ret(r, p); q.h = []; q.src = 0
    return q


y.P, y.grow, y.newcomer, y.senior = P, grow, newcomer, senior
pct = lambda v, x: sorted(v)[int(x * len(v))]
OPTIONS = [('A today\'s design: everyone shifted equally', dict(mean=1., sd=.8, wide=0.)),
           ('B wide everywhere, everyone shifted equally', dict(mean=1., sd=1.4, wide=0.)),
           ('C half the shift, spread grows with the academy', dict(mean=.5, sd=1.2, wide=.25)),
           ('D two thirds of the shift, spread grows less', dict(mean=.65, sd=1.2, wide=.2)),
           ('E a third of the shift, spread grows most', dict(mean=.35, sd=1.2, wide=.3)),
           ('F as D, but wider at every club', dict(mean=.65, sd=1.4, wide=.2)),
           ('G as F, with the spread growing less', dict(mean=.7, sd=1.4, wide=.15))]
if __name__ == '__main__':
    with Pool() as pl:
        for name, w in OPTIONS:
            if name[0] != 'A': print(flush=True)
            o = y.calib(dict(ramp=1., exc=.02, **w), pl); y.rep(name, o, pool=pl)
            r = random.Random(3); print('   arrivals: potential, 5th / middle / 95th / 99th in 100, and share below the average club\'s middle')
            for label, s in (('weak 200', -2.5), ('average 450', 0), ('strong 700', 2.5)):
                v = [newcomer(r, 2, 16.8, o['base'], s, o, .02 * (1 + s / 4)) for _ in range(40000)]; pot = [q.pot for q in v]; now = [q.r for q in v]
                print('     %-12s %s | on arrival %s | %.0f%%' % (label, ' '.join('%.1f' % pct(pot, x) for x in (.05, .5, .95, .99)), ' '.join('%.1f' % pct(now, x) for x in (.05, .5, .95)), 100 * st.mean(x < o['base'] + 1 for x in pot)))
