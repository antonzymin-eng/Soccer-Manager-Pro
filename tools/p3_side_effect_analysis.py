#!/usr/bin/env python3
"""
File:    tools/p3_side_effect_analysis.py
Created: 2026-12-12
Spec:    docs/tracking/p3-side-effect-preregistration.md v0.4 (APPROVED) §3–§5; Code Standards #20
Purpose: Preregistered analysis for the P-3 home-side (slot 0) scoring-effect test. Committed
         before look 1 runs, as §5 requires. It implements the preregistration exactly and decides
         nothing the document does not already decide:
           - regenerates the 144 fresh SplitMix64 seeds and checks their SHA-256 (§3);
           - pairs each seed's unswapped and swapped matches into D, the slot-0 goal difference
             averaged over both orientations (§4);
           - applies the five-row verdict rule and the two-look stopping rule (§5);
           - applies the incomplete-pair rules (§5 integrity rules).

Input:  text containing the pilot instrument's SUMMARY lines (PilotShotGkTraceTests.
        PilotShotGkTrace_Report, TD_PILOT_TRACE=1), for example
            SUMMARY seed=2F7FE1DAE798E276 swap=0 home=4 away=3 shotsH=17 shotsA=12
        "home" is engine slot 0 and "away" slot 1 in both orientations.

Usage:
    python3 tools/p3_side_effect_analysis.py seeds --look 1            # TD_PILOT_SEEDS value
    python3 tools/p3_side_effect_analysis.py analyze --look 1 out/*.txt
    python3 tools/p3_side_effect_analysis.py analyze --look 2 out/*.txt --incomplete SEED[,SEED]

Exit status: 0 when a verdict or a "continue to look 2" decision was produced; 2 for an input or
integrity error (nothing is decided); 3 when the run is paused (more than two incomplete pairs).
"""

from __future__ import annotations

import argparse
import hashlib
import json
import math
import re
import sys
from dataclasses import dataclass, field
from typing import Dict, Iterable, List, Optional, Sequence, Tuple

# ── Preregistered constants (p3-side-effect-preregistration.md v0.4) ─────────────────────────

MEASURED_MAIN_SHA = "d59866c4b19b68ce24afb04cfeb02f0acda1db8a"  # §8, recorded 2026-12-12

SEED_ROOT = 0x5033202612110001
SEED_COUNT = 144
SEED_LIST_SHA256 = "5eabe7944dfc539f4e43a54a988972c4fd238e11e8b28681ac7c0329475c7dd0"
EXCLUDED_SEEDS = frozenset({
    0x0F1E2D3C4B5A6978, 0x00000000D1A6D05E, 0x1, 0xABCDEF12, 0x99887766, 0x5A5A5A5A,
    0x0123456789ABCDEF, 0x1111111111111111, 0x2222222222222222, 0x3333333333333333,
    0xDEADBEEFCAFEBABE, 0x0F0F0F0F0F0F0F0F, 0x123456789ABCDEF0, 0x5EED000000000003,
    0xA5A5A5A5A5A5A5A5, 0xC0FFEE0000000001,
})

LOOK_PAIRS = {1: 48, 2: 144}
LOOK_ALPHA = {1: 0.01, 2: 0.04}            # two-sided; 99% CI at look 1, 96% at look 2
PRACTICAL_THRESHOLD = 0.5                   # goals/match, either direction
MAX_INCOMPLETE_BEFORE_PAUSE = 2

REPLICATED = "Replicated"
REVERSED = "Reversed"
REAL_BELOW = "Real but below the practical threshold"
NEGLIGIBLE = "Negligible"
INCONCLUSIVE = "Inconclusive"
LOOK1_STOPS = (REPLICATED, REVERSED, NEGLIGIBLE)

_MASK64 = 0xFFFFFFFFFFFFFFFF
_SUMMARY = re.compile(
    r"SUMMARY seed=([0-9A-Fa-f]{16}) swap=([01]) home=(\d+) away=(\d+) shotsH=(\d+) shotsA=(\d+)")


class AnalysisError(Exception):
    """Input or integrity failure: the analysis must not produce a verdict."""


# ── §3 seeds ──────────────────────────────────────────────────────────────────────────────────

def _splitmix64(state: int) -> Iterable[int]:
    # Python mirror of Spec #16 SplitMix64: no UL suffix; products masked to 64 bits.
    while True:
        state = (state + 0x9E3779B97F4A7C15) & _MASK64
        z = state
        z = ((z ^ (z >> 30)) * 0xBF58476D1CE4E5B9) & _MASK64
        z = ((z ^ (z >> 27)) * 0x94D049BB133111EB) & _MASK64
        yield z ^ (z >> 31)


def planned_seeds() -> List[int]:
    """The 144 preregistered seeds, in order, after the SHA-256 check (§3)."""
    seeds: List[int] = []
    for v in _splitmix64(SEED_ROOT):
        if v and v not in EXCLUDED_SEEDS and v not in seeds:
            seeds.append(v)
        if len(seeds) == SEED_COUNT:
            break
    text = "".join(f"{v:016X}\n" for v in seeds)
    digest = hashlib.sha256(text.encode("ascii")).hexdigest()
    if digest != SEED_LIST_SHA256:
        raise AnalysisError(f"seed list SHA-256 {digest} does not match the preregistered {SEED_LIST_SHA256}")
    return seeds


def look_seeds(look: int) -> List[int]:
    if look not in LOOK_PAIRS:
        raise AnalysisError(f"look must be 1 or 2, got {look}")
    return planned_seeds()[:LOOK_PAIRS[look]]


# ── Student t (no SciPy) ──────────────────────────────────────────────────────────────────────

def _betacf(a: float, b: float, x: float) -> float:
    # Continued fraction for the regularized incomplete beta function (modified Lentz).
    tiny = 1e-300
    qab, qap, qam = a + b, a + 1.0, a - 1.0
    c, d = 1.0, 1.0 - qab * x / qap
    d = tiny if abs(d) < tiny else d
    d = 1.0 / d
    h = d
    for m in range(1, 400):
        m2 = 2 * m
        aa = m * (b - m) * x / ((qam + m2) * (a + m2))
        d = 1.0 + aa * d
        d = tiny if abs(d) < tiny else d
        c = 1.0 + aa / c
        c = tiny if abs(c) < tiny else c
        d = 1.0 / d
        h *= d * c
        aa = -(a + m) * (qab + m) * x / ((a + m2) * (qap + m2))
        d = 1.0 + aa * d
        d = tiny if abs(d) < tiny else d
        c = 1.0 + aa / c
        c = tiny if abs(c) < tiny else c
        d = 1.0 / d
        delta = d * c
        h *= delta
        if abs(delta - 1.0) < 1e-15:
            break
    return h


def _betainc(a: float, b: float, x: float) -> float:
    if x <= 0.0:
        return 0.0
    if x >= 1.0:
        return 1.0
    lbeta = math.lgamma(a + b) - math.lgamma(a) - math.lgamma(b)
    front = math.exp(lbeta + a * math.log(x) + b * math.log(1.0 - x))
    if x < (a + 1.0) / (a + b + 2.0):
        return front * _betacf(a, b, x) / a
    return 1.0 - front * _betacf(b, a, 1.0 - x) / b


def t_cdf(t: float, df: int) -> float:
    tail = 0.5 * _betainc(df / 2.0, 0.5, df / (df + t * t))
    return 1.0 - tail if t >= 0 else tail


def t_quantile(p: float, df: int) -> float:
    """Upper quantile for p in (0.5, 1) by bisection."""
    lo, hi = 0.0, 100.0
    for _ in range(200):
        mid = (lo + hi) / 2.0
        if t_cdf(mid, df) < p:
            lo = mid
        else:
            hi = mid
    return (lo + hi) / 2.0


def sign_test_p(positive: int, negative: int) -> float:
    """Two-sided exact binomial sign test; ties are excluded by the caller."""
    n = positive + negative
    if n == 0:
        return 1.0
    k = min(positive, negative)
    tail = sum(math.comb(n, i) for i in range(k + 1)) / (2 ** n)
    return min(1.0, 2.0 * tail)


# ── §4 pairing ────────────────────────────────────────────────────────────────────────────────

@dataclass(frozen=True)
class MatchSummary:
    seed: int
    swap: int
    home: int
    away: int
    shots_home: int
    shots_away: int


def parse_summaries(text: str) -> Dict[Tuple[int, int], MatchSummary]:
    """Parses SUMMARY lines. Identical repeats are allowed; conflicting ones are an error
    (the engine is deterministic, so two different results for one seed/orientation mean the
    runs did not use the same tree or configuration)."""
    found: Dict[Tuple[int, int], MatchSummary] = {}
    for m in _SUMMARY.finditer(text):
        s = MatchSummary(int(m.group(1), 16), int(m.group(2)), int(m.group(3)), int(m.group(4)),
                         int(m.group(5)), int(m.group(6)))
        key = (s.seed, s.swap)
        if key in found and found[key] != s:
            raise AnalysisError(f"conflicting results for seed {s.seed:016X} swap={s.swap}: "
                                f"{found[key]} vs {s}")
        found[key] = s
    return found


def pair_d(unswapped: MatchSummary, swapped: MatchSummary) -> Tuple[float, float]:
    """(D goals, D shots): slot-0 minus slot-1, averaged over both orientations (§4)."""
    d_goals = ((unswapped.home - unswapped.away) + (swapped.home - swapped.away)) / 2.0
    d_shots = ((unswapped.shots_home - unswapped.shots_away)
               + (swapped.shots_home - swapped.shots_away)) / 2.0
    return d_goals, d_shots


# ── §5 verdict ────────────────────────────────────────────────────────────────────────────────

@dataclass
class Estimate:
    n: int
    mean: float
    sd: float
    t: float
    crit: float
    ci_low: float
    ci_high: float


def estimate(values: Sequence[float], alpha: float) -> Estimate:
    n = len(values)
    if n < 2:
        raise AnalysisError("at least two completed pairs are needed")
    mean = sum(values) / n
    var = sum((v - mean) ** 2 for v in values) / (n - 1)
    sd = math.sqrt(var)
    se = sd / math.sqrt(n)
    crit = t_quantile(1.0 - alpha / 2.0, n - 1)
    t = mean / se if se > 0 else (math.inf if mean != 0 else 0.0)
    half = crit * se
    return Estimate(n, mean, sd, t, crit, mean - half, mean + half)


def verdict(est: Estimate, threshold: float = PRACTICAL_THRESHOLD) -> str:
    """The §5 five-row rule; the first matching row wins."""
    excludes_zero = est.ci_low > 0.0 or est.ci_high < 0.0
    if excludes_zero and est.mean >= threshold:
        return REPLICATED
    if excludes_zero and est.mean <= -threshold:
        return REVERSED
    if excludes_zero:
        return REAL_BELOW
    if est.ci_low > -threshold and est.ci_high < threshold:
        return NEGLIGIBLE
    return INCONCLUSIVE


@dataclass
class LookResult:
    look: int
    planned: int
    completed: int
    incomplete: List[int]
    goals: Optional[Estimate] = None
    shots: Optional[Estimate] = None
    sign_positive: int = 0
    sign_negative: int = 0
    sign_p: float = 1.0
    raw_verdict: Optional[str] = None
    decision: str = ""
    sensitivity: Dict[str, str] = field(default_factory=dict)
    paused: bool = False


def analyze(look: int, summaries: Dict[Tuple[int, int], MatchSummary],
            declared_incomplete: Sequence[int] = ()) -> LookResult:
    """Applies §5 to the planned seeds of one look. Every planned pair must be either complete
    or declared permanently incomplete (after diagnosis); anything else is an error, so a partial
    run can never be analysed by accident."""
    plan = look_seeds(look)
    planned_set = set(plan)
    all_planned = set(planned_seeds())

    for (seed, _swap) in summaries:
        if seed not in all_planned:
            raise AnalysisError(f"seed {seed:016X} is not a preregistered P-3 seed")
    declared = set(declared_incomplete)
    for seed in declared:
        if seed not in planned_set:
            raise AnalysisError(f"declared incomplete seed {seed:016X} is not planned for look {look}")

    goals: List[float] = []
    shots: List[float] = []
    incomplete: List[int] = []
    for seed in plan:
        a, b = summaries.get((seed, 0)), summaries.get((seed, 1))
        if a is not None and b is not None:
            if seed in declared:
                raise AnalysisError(f"seed {seed:016X} is declared incomplete but has both results")
            dg, ds = pair_d(a, b)
            goals.append(dg)
            shots.append(ds)
        elif seed in declared:
            incomplete.append(seed)
        else:
            raise AnalysisError(
                f"planned seed {seed:016X} has no complete pair: finish running it, or declare it "
                f"permanently incomplete after the re-run and diagnosis (§5 integrity rules)")

    result = LookResult(look, len(plan), len(goals), incomplete)
    if len(incomplete) > MAX_INCOMPLETE_BEFORE_PAUSE:
        result.paused = True
        result.decision = (f"PAUSED: {len(incomplete)} permanently incomplete pairs (> "
                           f"{MAX_INCOMPLETE_BEFORE_PAUSE}). No verdict from this run (§5).")
        return result

    alpha = LOOK_ALPHA[look]
    result.goals = estimate(goals, alpha)
    result.shots = estimate(shots, alpha)
    result.sign_positive = sum(1 for d in goals if d > 0)
    result.sign_negative = sum(1 for d in goals if d < 0)
    result.sign_p = sign_test_p(result.sign_positive, result.sign_negative)
    result.raw_verdict = verdict(result.goals)

    if incomplete:
        lo, hi = min(goals), max(goals)
        result.sensitivity = {
            "excluded": result.raw_verdict,
            f"incomplete set to observed minimum ({lo:+.1f})":
                verdict(estimate(goals + [lo] * len(incomplete), alpha)),
            f"incomplete set to observed maximum ({hi:+.1f})":
                verdict(estimate(goals + [hi] * len(incomplete), alpha)),
        }

    if look == 1:
        if incomplete:
            result.decision = "CONTINUE to look 2 (an incomplete pair forbids a look-1 stop)."
        elif result.raw_verdict in LOOK1_STOPS:
            result.decision = f"STOP at look 1: {result.raw_verdict}."
        else:
            result.decision = f"CONTINUE to look 2 (look-1 result {result.raw_verdict} is not a stop)."
    else:
        if incomplete:
            result.decision = (f"FINAL: {INCONCLUSIVE} (permanently incomplete final sample; "
                               f"the complete-pair result {result.raw_verdict} is a sensitivity analysis only).")
        else:
            result.decision = f"FINAL: {result.raw_verdict}."
    return result


def report(r: LookResult) -> str:
    lines = [
        "P-3 side-effect analysis (p3-side-effect-preregistration.md v0.4)",
        f"measured main SHA: {MEASURED_MAIN_SHA}",
        f"look {r.look}: planned pairs {r.planned}, completed {r.completed}, "
        f"permanently incomplete {len(r.incomplete)}"
        + (" (" + ", ".join(f"{s:016X}" for s in r.incomplete) + ")" if r.incomplete else ""),
    ]
    if r.goals is not None:
        g, s = r.goals, r.shots
        conf = int(round((1 - LOOK_ALPHA[r.look]) * 100))
        lines += [
            f"primary D (goals/match, slot 0 minus slot 1): mean {g.mean:+.3f}, SD {g.sd:.3f}, "
            f"t {g.t:+.3f} (critical {g.crit:.3f}), {conf}% CI [{g.ci_low:+.3f}, {g.ci_high:+.3f}]",
            f"sign test: {r.sign_positive} positive / {r.sign_negative} negative, two-sided p {r.sign_p:.4f}",
            f"secondary D (shots/match, exploratory, no decision): mean {s.mean:+.3f}, "
            f"{conf}% CI [{s.ci_low:+.3f}, {s.ci_high:+.3f}]",
            f"verdict rule on complete pairs: {r.raw_verdict}",
        ]
        for name, v in r.sensitivity.items():
            lines.append(f"sensitivity ({name}): {v}")
    lines.append(r.decision)
    return "\n".join(lines)


def _parse_seed_list(text: str) -> List[int]:
    return [int(x.strip(), 16) for x in text.split(",") if x.strip()]


def main(argv: Optional[Sequence[str]] = None) -> int:
    parser = argparse.ArgumentParser(description=__doc__.split("\n\n")[0])
    sub = parser.add_subparsers(dest="cmd", required=True)
    p_seeds = sub.add_parser("seeds", help="print the planned seeds for a look as a TD_PILOT_SEEDS value")
    p_seeds.add_argument("--look", type=int, required=True, choices=(1, 2))
    p_an = sub.add_parser("analyze", help="apply the preregistered analysis to SUMMARY output files")
    p_an.add_argument("--look", type=int, required=True, choices=(1, 2))
    p_an.add_argument("--incomplete", default="",
                      help="comma-separated hex seeds declared permanently incomplete after diagnosis")
    p_an.add_argument("--json", action="store_true", help="emit a JSON result instead of text")
    p_an.add_argument("files", nargs="+")
    args = parser.parse_args(argv)

    try:
        if args.cmd == "seeds":
            print(",".join(f"{s:016X}" for s in look_seeds(args.look)))
            return 0
        text = ""
        for path in args.files:
            with open(path, encoding="utf-8") as fh:
                text += fh.read() + "\n"
        result = analyze(args.look, parse_summaries(text), _parse_seed_list(args.incomplete))
    except AnalysisError as exc:
        print(f"ERROR: {exc}", file=sys.stderr)
        return 2

    if args.json:
        payload = {
            "measured_main_sha": MEASURED_MAIN_SHA, "look": result.look, "planned": result.planned,
            "completed": result.completed, "incomplete": [f"{s:016X}" for s in result.incomplete],
            "paused": result.paused, "raw_verdict": result.raw_verdict, "decision": result.decision,
            "sensitivity": result.sensitivity, "sign_positive": result.sign_positive,
            "sign_negative": result.sign_negative, "sign_p": result.sign_p,
            "goals": result.goals.__dict__ if result.goals else None,
            "shots": result.shots.__dict__ if result.shots else None,
        }
        print(json.dumps(payload, indent=2, sort_keys=True))
    else:
        print(report(result))
    return 3 if result.paused else 0


if __name__ == "__main__":
    sys.exit(main())

# VERSION HISTORY
# | Version | Date       | Author | Notes                                                                 |
# | 1.0     | 2026-12-12 | —      | Preregistered P-3 analysis, committed before look 1 (prereg §5, §8). |
