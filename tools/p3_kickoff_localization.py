#!/usr/bin/env python3
"""
File:    tools/p3_kickoff_localization.py
Created: 2026-12-12
Spec:    docs/tracking/p3-side-effect-preregistration.md §6.1 (P-3 localization step 1); Code Standards #20
Purpose: Descriptive analysis of the K0/K1 first-half kick-off arms, committed before the run. It
         applies §6.1 exactly:
           - validation gate: K0 full-time scores must equal look 1's SUMMARY scores (all 96);
           - every match's designated taker must belong to the arm's kick-off team;
           - per seed: H_K0 and H_K1 (first-half slot-0 minus slot-1 goals, mean over orientations),
             s = (H_K0 + H_K1) / 2 and k = (H_K0 − H_K1) / 2, each with mean, SD and a 95% t interval;
           - the §6.1 reading rule;
           - second-half differences, descriptive only.

Usage:
    python3 tools/p3_kickoff_localization.py --look1-summaries <summaries.txt> <P3LOC logs...>
Exit status: 0 with a reading; 2 for an input, integrity or validation-gate failure.
"""

from __future__ import annotations

import argparse
import importlib.util
import math
import pathlib
import re
import sys
from typing import Dict, List, Sequence, Tuple

_HERE = pathlib.Path(__file__).resolve().parent
_spec = importlib.util.spec_from_file_location("p3_side_effect_analysis", _HERE / "p3_side_effect_analysis.py")
p3 = importlib.util.module_from_spec(_spec)
sys.modules[_spec.name] = p3
_spec.loader.exec_module(p3)

_LOC = re.compile(
    r"P3LOC seed=([0-9A-F]{16}) swap=([01]) kickoff=([01]) taker=(-?\d+) takerTeam=(-?\d+) "
    r"htHome=(-?\d+) htAway=(-?\d+) ftHome=(\d+) ftAway=(\d+)")

Key = Tuple[int, int, int]  # (seed, swap, kickoff)


class LocalizationError(Exception):
    """Input, integrity or validation-gate failure: no reading is produced."""


def parse_loc(text: str) -> Dict[Key, Tuple[int, int, int, int, int]]:
    found: Dict[Key, Tuple[int, int, int, int, int]] = {}
    for m in _LOC.finditer(text):
        key = (int(m.group(1), 16), int(m.group(2)), int(m.group(3)))
        val = (int(m.group(5)), int(m.group(6)), int(m.group(7)), int(m.group(8)), int(m.group(9)))
        _, ht_h, ht_a, ft_h, ft_a = val
        # A score is valid only if both halves were captured: 0 <= HT <= FT for each team.
        if not (0 <= ht_h <= ft_h and 0 <= ht_a <= ft_a):
            raise LocalizationError(f"invalid half-time/full-time scores {ht_h}-{ht_a} / {ft_h}-{ft_a} for {key}")
        if key in found and found[key] != val:
            raise LocalizationError(f"conflicting results for {key}")
        found[key] = val
    return found


def describe(values: Sequence[float]) -> Tuple[float, float, float, float]:
    n = len(values)
    mean = sum(values) / n
    sd = math.sqrt(sum((v - mean) ** 2 for v in values) / (n - 1))
    half = p3.t_quantile(0.975, n - 1) * sd / math.sqrt(n)
    return mean, sd, mean - half, mean + half


def excludes_zero(lo: float, hi: float) -> bool:
    return lo > 0 or hi < 0


def analyze(loc: Dict[Key, Tuple[int, int, int, int, int]],
            look1: Dict[Tuple[int, int], "p3.MatchSummary"]) -> str:
    seeds = p3.look_seeds(1)
    lines: List[str] = []
    for seed in seeds:
        for swap in (0, 1):
            for ko in (0, 1):
                if (seed, swap, ko) not in loc:
                    raise LocalizationError(f"missing match seed={seed:016X} swap={swap} kickoff={ko}")
                taker_team = loc[(seed, swap, ko)][0]
                if taker_team != ko:
                    raise LocalizationError(f"seed={seed:016X} swap={swap} kickoff={ko}: taker is on team {taker_team}")
            # Validation gate (§6.1): K0 reproduces look 1 exactly.
            _, _, _, ft_h, ft_a = loc[(seed, swap, 0)]
            ref = look1.get((seed, swap))
            if ref is None or (ref.home, ref.away) != (ft_h, ft_a):
                raise LocalizationError(
                    f"validation gate failed: seed={seed:016X} swap={swap} K0 full time {ft_h}-{ft_a} "
                    f"vs look 1 {None if ref is None else (ref.home, ref.away)}")
    extra = set(loc) - {(s, w, k) for s in seeds for w in (0, 1) for k in (0, 1)}
    if extra:
        raise LocalizationError(f"{len(extra)} unplanned results present")

    def half_d(seed: int, ko: int, second: bool) -> float:
        total = 0.0
        for swap in (0, 1):
            _, ht_h, ht_a, ft_h, ft_a = loc[(seed, swap, ko)]
            total += ((ft_h - ht_h) - (ft_a - ht_a)) if second else (ht_h - ht_a)
        return total / 2.0

    h0 = [half_d(s, 0, False) for s in seeds]
    h1 = [half_d(s, 1, False) for s in seeds]
    s_comp = [(a + b) / 2.0 for a, b in zip(h0, h1)]
    k_comp = [(a - b) / 2.0 for a, b in zip(h0, h1)]
    sh0 = [half_d(s, 0, True) for s in seeds]
    sh1 = [half_d(s, 1, True) for s in seeds]

    lines.append("P-3 localization step 1 (p3-side-effect-preregistration.md §6.1) — descriptive")
    lines.append("validation gate: K0 full-time scores equal look 1 for all 96 matches: PASS")
    lines.append("every designated taker belongs to its arm's kick-off team: PASS")
    for name, vals in (("H_K0 first half (slot 0 kicks off)", h0), ("H_K1 first half (slot 1 kicks off)", h1),
                       ("s = (H_K0 + H_K1)/2  slot/direction", s_comp),
                       ("k = (H_K0 - H_K1)/2  kick-off", k_comp),
                       ("second half K0 (descriptive)", sh0), ("second half K1 (descriptive)", sh1)):
        m, sd, lo, hi = describe(vals)
        lines.append(f"{name}: mean {m:+.3f}, SD {sd:.3f}, 95% CI [{lo:+.3f}, {hi:+.3f}]")

    sm, _, slo, shi = describe(s_comp)
    km, _, klo, khi = describe(k_comp)

    # Paired margin of the §6.1 rule |k| < |s|/2, sign-aligned to the point estimates:
    # m_i = sgn(s̄)·s_i/2 − sgn(k̄)·k_i, so mean(m) = |s̄|/2 − |k̄| exactly (a reversed k counts
    # against the margin, not for it). The interval is conditional on those signs. It shows how
    # firmly the data support the decision; the decision itself uses the point estimates.
    sgn_s = 1.0 if sm >= 0 else -1.0
    sgn_k = 1.0 if km >= 0 else -1.0
    margin = [sgn_s * sv / 2.0 - sgn_k * kv for sv, kv in zip(s_comp, k_comp)]
    mm, msd, mlo, mhi = describe(margin)
    lines.append(f"|s|/2 - |k| (paired margin of the rule, sign-aligned to the point estimates): "
                 f"mean {mm:+.3f}, SD {msd:.3f}, 95% CI [{mlo:+.3f}, {mhi:+.3f}]")
    if excludes_zero(slo, shi) and abs(km) < abs(sm) / 2:
        reading = ("DECISION: investigate step 2 (mirrored fixtures) next; the kick-off sequence is not "
                   "prioritized (point estimates: s excludes 0 and |k| < |s|/2). This does not establish "
                   "that kick-off is minor: see the paired margin.")
    elif excludes_zero(klo, khi) and abs(km) >= abs(sm) / 2:
        reading = ("DECISION: examine the kick-off sequence first, then step 2 "
                   "(k excludes 0 and |k| >= |s|/2).")
    else:
        reading = "DECISION: neither rule applies; both components reported; step 2 runs."
    lines.append(reading)
    return "\n".join(lines)


def main(argv: Sequence[str] = None) -> int:
    ap = argparse.ArgumentParser(description=__doc__.split("\n\n")[0])
    ap.add_argument("--look1-summaries", required=True)
    ap.add_argument("files", nargs="+")
    args = ap.parse_args(argv)
    try:
        with open(args.look1_summaries, encoding="utf-8") as fh:
            look1 = p3.parse_summaries(fh.read())
        text = ""
        for f in args.files:
            with open(f, encoding="utf-8") as fh:
                text += fh.read() + "\n"
        print(analyze(parse_loc(text), look1))
    except (LocalizationError, p3.AnalysisError) as exc:
        print(f"ERROR: {exc}", file=sys.stderr)
        return 2
    return 0


if __name__ == "__main__":
    sys.exit(main())

# VERSION HISTORY
# | Version | Date       | Author | Notes                                                      |
# | 1.0     | 2026-12-12 | —      | P-3 §6.1 step-1 descriptive analysis, committed before run. |
# | 1.1     | 2026-12-14 | —      | Codex review: reject missed/impossible scores (0 <= HT <= FT per team); report the paired s/2 - k interval; phrase the result as a decision about what to investigate next. |
# | 1.2     | 2026-12-14 | —      | Codex re-review: the paired margin is sign-aligned to the point estimates, so its mean is |s|/2 − |k| (s = 2, k = −2 gives −1, not +3). |
