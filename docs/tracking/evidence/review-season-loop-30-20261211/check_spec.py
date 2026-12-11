#!/usr/bin/env python3
"""Season Loop #30 spec audit (December 11, 2026): programmatic checks of spec text against code.

Created: December 11, 2026. Purpose: reproduce the audit's spec-text findings mechanically.
Run from the repository root: python3 -I docs/tracking/evidence/review-season-loop-30-20261211/check_spec.py
Exit code 0 always; the output is the evidence. Read-only.
"""
import re
import sys
from math import comb
from pathlib import Path

ROOT = Path.cwd()
SPEC = ROOT / "docs/specs/season-competition-loop"
SRC = ROOT / "src/season-save"


def read(p):
    return p.read_text(encoding="utf-8")


def section(title):
    print("\n== " + title)


# 1. §3.4.1 quick-sim card arithmetic (verified claims, not findings).
section("§3.4.1 quick-sim card arithmetic")
py, pr = 0.045, 0.008
print("yellows/fixture 22*pY =", round(22 * py, 3), "(spec 0.99)")
print("reds/fixture    22*pR =", round(22 * pr, 3), "(spec 0.176)")
print("38-start yellows      =", round(38 * py, 2), "(spec 1.71)")
p5 = 1 - sum(comb(38, k) * py ** k * (1 - py) ** (38 - k) for k in range(5))
print("P(>=5 yellows | 38)   =", round(p5, 4), "(spec 'about 2.7%')")

# 2. Appendix C schedule vs the §3.1 pseudocode (identity permutation).
section("Appendix C vs §3.1 circle method")
ids = [10, 11, 12, 13]
m = len(ids)
ring = list(ids)
first = []
for rnd in range(m - 1):
    for i in range(m // 2):
        a, b = ring[i], ring[m - 1 - i]
        first.append((rnd, a, b) if rnd % 2 == 0 else (rnd, b, a))
    ring = [ring[0], ring[-1]] + ring[1:-1]  # index 0 pinned, others rotate one step
second = [(r + m - 1, aw, h) for (r, h, aw) in first]
sched = sorted(first + second)
appc = {0: [(10, 13), (11, 12)], 1: [(12, 10), (11, 13)], 2: [(10, 11), (12, 13)],
        3: [(13, 10), (12, 11)], 4: [(10, 12), (13, 11)], 5: [(11, 10), (13, 12)]}
got = {}
for r, h, a in sched:
    got.setdefault(r, []).append((h, a))
ok = all(sorted(got[r]) == sorted(appc[r]) for r in appc)
print("pseudocode reproduces Appendix C:", ok)

# 3. Constants in code with no row anywhere in the #30 spec set.
section("SeasonLoopConstants members absent from every #30 spec file")
spec_text = "".join(read(p) for p in SPEC.glob("*.md"))
code = read(SRC / "SeasonLoopConstants.cs")
names = sorted(set(re.findall(r"(?:const|static readonly)\s+\w+\s+(\w+)\s*=", code)))
aliases = {"WinPoints": "WIN_POINTS", "DrawPoints": "DRAW_POINTS", "LossPoints": "LOSS_POINTS",
           "DomainTagSeasonLoop": "DOMAIN_TAG_SEASON_LOOP"}
for n in names:
    if n not in spec_text and aliases.get(n, "\0") not in spec_text:
        print("  not in #30 spec:", n)

# 4. FR-SN-021 'single normative copy' vs the code's Save parameter list.
section("FR-SN-021 Save signature vs SeasonSaveManager.Save")
mgr = read(SRC / "SeasonSaveManager.cs")
sig = re.search(r"public static void Save\(\s*(WorldStore world.*?)\)\s*\{", mgr, re.S).group(1)
code_params = [p.strip().split()[-1] for p in sig.split(",")]
s2 = read(SPEC / "section-2.md")
spec_sig = re.search(r"`Save\((world, season[^`]*)\)`", s2).group(1)
spec_params = [p.strip() for p in spec_sig.split(",")]
print("code :", len(code_params), code_params)
print("spec :", len(spec_params), spec_params)
print("in code, not spec:", [p for p in code_params if p not in spec_params])

# 5. Section 3 heading collisions.
section("Duplicate headings in section-3.md")
heads = re.findall(r"^## (\d+\.\d+) ", read(SPEC / "section-3.md"), re.M)
print("duplicated:", sorted({h for h in heads if heads.count(h) > 1}))

# 6. Stale text probes (line numbers for the reader).
section("Stale-text probes")
probes = [
    ("section-1.md", "nothing\nin #30 is built yet"),
    ("section-1.md", "nothing in #30 is built yet"),
    ("section-3.md", "records the event in season state"),
    ("section-2.md", "TransfersState"),
    ("appendices.md", "mirror of `SubsystemOrdinals.SeasonLoop`"),
    ("appendices.md", "`DEFAULT_OBJECTIVE_POSITION` | `[GT]` | (per-club)"),
    ("section-5.md", "save mid-roll"),
]
for f, needle in probes:
    text = read(SPEC / f)
    idx = text.find(needle)
    line = text[:idx].count("\n") + 1 if idx >= 0 else None
    print(f"  {f}: {needle!r} -> {'line ' + str(line) if line else 'absent'}")
ordinal_in_code = any("84" in l and "SeasonLoop" in l
                      for l in read(ROOT / "src/deterministic-sim/DeterministicSimConstants.cs").splitlines())
print("  SubsystemOrdinals.SeasonLoop = 84 present in code:", ordinal_in_code)
lg = read(SRC / "League.cs")
print("  League.DefaultObjective:", re.search(r"DefaultObjective\(\) => (.*);", lg).group(1))
sys.exit(0)
