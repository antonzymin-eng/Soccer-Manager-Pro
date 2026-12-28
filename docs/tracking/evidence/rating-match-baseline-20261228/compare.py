"""Summary and comparison of the 40 rating baseline matches. Created December 28, 2026.

Purpose: the match check of docs/tracking/position-rating-amendment-draft.md, section 9.
Run: python3 -I compare.py before.csv              summary of one run
     python3 -I compare.py before.csv after.csv    match-by-match comparison and verdict, using RANGES
"""
import csv, math, statistics as st, sys
MEASURES = {
    'goals a match': lambda r: r['homeGoals'] + r['awayGoals'],
    'shots a match': lambda r: r['homeShots'] + r['awayShots'],
    'yellow cards a match': lambda r: r['yellows'],
    'red cards a match': lambda r: r['reds'],
    'keeper passes completed, %': lambda r: 100 * (r['homeKeeperCompleted'] + r['awayKeeperCompleted']) / (r['homeKeeperPasses'] + r['awayKeeperPasses']),
}
NOTES = {   # reported, not judged
    'keeper passes a match': lambda r: r['homeKeeperPasses'] + r['awayKeeperPasses'],
    'outfield passes a match': lambda r: r['outfieldPasses'],
    'outfield passes completed, %': lambda r: 100 * r['outfieldCompleted'] / r['outfieldPasses'],
    'home goals less away goals': lambda r: r['homeGoals'] - r['awayGoals'],
    'stronger club, goals less weaker club': lambda r: (r['homeGoals'] - r['awayGoals']) * ((r['homeStrength'] > r['awayStrength']) - (r['homeStrength'] < r['awayStrength'])),
}
RANGES = {   # PROPOSED December 28, 2026, before any code of part 1; they need the owner's approval
    'goals a match': (7.5, 13), 'shots a match': (30, 44), 'yellow cards a match': (.5, 2), 'red cards a match': (0, .5),
    'keeper passes completed, %': (55, 67),
}
se = lambda v: st.stdev(v) / math.sqrt(len(v))


def read(path):
    rows = [{k: v if k in ('seed', 'ballPathHash') else int(v) for k, v in r.items()} for r in csv.DictReader(open(path))]
    assert [r['match'] for r in rows] == list(range(40)), 'all 40 matches are needed'
    return rows


a = read(sys.argv[1])
if len(sys.argv) == 2:
    print('%-38s %7s %7s %7s %7s %7s' % ('', 'mean', 'st.err', 'lowest', 'middle', 'highest'))
    for n, f in {**MEASURES, **NOTES}.items():
        v = [f(r) for r in a]; print('%-38s %7.2f %7.2f %7.1f %7.1f %7.1f' % (n, st.mean(v), se(v), min(v), st.median(v), max(v)))
    k = [sum(r[x] for r in a) for x in ('homeKeeperPasses', 'awayKeeperPasses', 'homeKeeperCompleted', 'awayKeeperCompleted')]
    print('all keeper passes together: %d of %d completed, %.1f%%' % (k[2] + k[3], k[0] + k[1], 100 * (k[2] + k[3]) / (k[0] + k[1])))
else:
    b = read(sys.argv[2]); assert [(r['seed'], r['home'], r['away']) for r in a] == [(r['seed'], r['home'], r['away']) for r in b]
    print('identical matches: %d of 40' % sum(x['ballPathHash'] == y['ballPathHash'] for x, y in zip(a, b)))
    stop = []
    for n, f in {**MEASURES, **NOTES}.items():
        d = [f(y) - f(x) for x, y in zip(a, b)]; m = st.mean(f(r) for r in b); s = se(d); z = st.mean(d) / s if s else 0.
        out = n in RANGES and not RANGES[n][0] <= m <= RANGES[n][1]; far = n in MEASURES and abs(z) > 2.5
        if out or far: stop.append(n)
        print('%-38s %7.2f -> %7.2f  %+5.1f standard errors%s%s' % (n, st.mean(f(r) for r in a), m, z, '  OUT OF RANGE' if out else '', '  MOVED TOO FAR' if far else ''))
    print('STOP AND REPORT: ' + ', '.join(stop) if stop else 'PASS')
