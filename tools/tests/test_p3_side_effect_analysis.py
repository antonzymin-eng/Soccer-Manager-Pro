"""
File:    tools/tests/test_p3_side_effect_analysis.py
Created: 2026-12-12
Spec:    docs/tracking/p3-side-effect-preregistration.md v0.4 §3–§5; Code Standards #20
Purpose: Lock the preregistered P-3 analysis: seed list and hash, Student-t critical values,
         D pairing (worked example), the five-row verdict order, the two-look stopping rule and
         the incomplete-pair rules.
"""

from __future__ import annotations

import importlib.util
import pathlib
import sys
import unittest

_PATH = pathlib.Path(__file__).resolve().parents[1] / "p3_side_effect_analysis.py"
_SPEC = importlib.util.spec_from_file_location("p3_side_effect_analysis", _PATH)
p3 = importlib.util.module_from_spec(_SPEC)
sys.modules[_SPEC.name] = p3  # dataclasses resolve annotations through sys.modules
_SPEC.loader.exec_module(p3)


def _summary(seed: int, swap: int, home: int, away: int, sh: int = 10, sa: int = 10) -> str:
    return f"  SUMMARY seed={seed:016X} swap={swap} home={home} away={away} shotsH={sh} shotsA={sa}\n"


def _run(look: int, d_values, incomplete=()):
    """Builds SUMMARY text whose pair D equals each given value (unswapped carries it all)."""
    seeds = p3.look_seeds(look)
    text = ""
    declared = []
    it = iter(d_values)
    for seed in seeds:
        if seed in incomplete:
            declared.append(seed)
            continue
        d = next(it)
        g = int(round(d * 2))  # (g - 0) + (0 - 0) over 2 = d
        text += _summary(seed, 0, 5 + g, 5) + _summary(seed, 1, 5, 5)
    return p3.analyze(look, p3.parse_summaries(text), declared)


class SeedsTests(unittest.TestCase):
    def test_seed_list_matches_preregistered_hash_and_endpoints(self):
        seeds = p3.planned_seeds()
        self.assertEqual(144, len(seeds))
        self.assertEqual(0x2F7FE1DAE798E276, seeds[0])
        self.assertEqual(0x42ED650DCFA28C14, seeds[47])
        self.assertEqual(48, len(p3.look_seeds(1)))
        self.assertEqual(seeds, p3.look_seeds(2))
        self.assertTrue(set(seeds).isdisjoint(p3.EXCLUDED_SEEDS))


class StudentTTests(unittest.TestCase):
    def test_critical_values_match_preregistration(self):
        self.assertAlmostEqual(2.685, p3.t_quantile(0.995, 47), places=3)
        self.assertAlmostEqual(2.073, p3.t_quantile(0.98, 143), places=3)

    def test_cdf_is_symmetric_and_centred(self):
        self.assertAlmostEqual(0.5, p3.t_cdf(0.0, 10), places=12)
        self.assertAlmostEqual(1.0, p3.t_cdf(2.0, 10) + p3.t_cdf(-2.0, 10), places=12)
        self.assertAlmostEqual(0.975, p3.t_cdf(2.228, 10), places=3)  # textbook t(0.975, 10)


class PairingTests(unittest.TestCase):
    def test_worked_example_from_section_4(self):
        # Pilot seed 0F1E2D3C4B5A6978: 10-2 unswapped, 3-6 swapped -> D = +2.5.
        a = p3.MatchSummary(0x0F1E2D3C4B5A6978, 0, 10, 2, 29, 7)
        b = p3.MatchSummary(0x0F1E2D3C4B5A6978, 1, 3, 6, 16, 22)
        self.assertEqual((2.5, 8.0), p3.pair_d(a, b))  # shots: ((29-7)+(16-22))/2

    def test_conflicting_duplicates_are_rejected_identical_ones_allowed(self):
        seed = p3.look_seeds(1)[0]
        same = _summary(seed, 0, 2, 1) * 2
        self.assertEqual(1, len(p3.parse_summaries(same)))
        with self.assertRaises(p3.AnalysisError):
            p3.parse_summaries(_summary(seed, 0, 2, 1) + _summary(seed, 0, 3, 1))


class VerdictRuleTests(unittest.TestCase):
    @staticmethod
    def _est(mean, low, high):
        return p3.Estimate(n=144, mean=mean, sd=1.0, t=0.0, crit=2.0, ci_low=low, ci_high=high)

    def test_rows_in_order(self):
        self.assertEqual(p3.REPLICATED, p3.verdict(self._est(0.6, 0.1, 1.1)))
        self.assertEqual(p3.REVERSED, p3.verdict(self._est(-0.6, -1.1, -0.1)))
        # CI inside (0, 0.5): row 3 wins over row 4.
        self.assertEqual(p3.REAL_BELOW, p3.verdict(self._est(0.25, 0.1, 0.4)))
        self.assertEqual(p3.NEGLIGIBLE, p3.verdict(self._est(0.0, -0.4, 0.4)))
        self.assertEqual(p3.INCONCLUSIVE, p3.verdict(self._est(0.1, -0.3, 0.6)))

    def test_replicated_needs_the_pilot_direction(self):
        self.assertNotEqual(p3.REPLICATED, p3.verdict(self._est(-0.6, -1.1, -0.1)))


class LookRuleTests(unittest.TestCase):
    def test_look1_stops_on_replication(self):
        r = _run(1, [2.0, 1.0, 3.0, 2.5, 1.5, 2.0] * 8)
        self.assertEqual(p3.REPLICATED, r.raw_verdict)
        self.assertTrue(r.decision.startswith("STOP at look 1"))

    def test_look1_real_but_small_continues(self):
        # Low variance, mean 0.3: CI excludes 0 but the mean is below 0.5 -> not a stop.
        r = _run(1, [0.0, 0.5, 0.5] * 16)
        self.assertEqual(p3.REAL_BELOW, r.raw_verdict)
        self.assertTrue(r.decision.startswith("CONTINUE"))

    def test_look1_incomplete_pair_forbids_a_stop(self):
        seeds = p3.look_seeds(1)
        r = _run(1, [2.0, 1.0, 3.0] * 16, incomplete={seeds[5]})
        self.assertEqual(p3.REPLICATED, r.raw_verdict)
        self.assertTrue(r.decision.startswith("CONTINUE"))
        self.assertEqual(3, len(r.sensitivity))

    def test_look2_incomplete_final_sample_is_inconclusive(self):
        seeds = p3.look_seeds(2)
        r = _run(2, [2.0, 1.0, 3.0] * 48, incomplete={seeds[10]})
        self.assertEqual(p3.REPLICATED, r.raw_verdict)
        self.assertIn(f"FINAL: {p3.INCONCLUSIVE}", r.decision)

    def test_more_than_two_incomplete_pauses(self):
        seeds = p3.look_seeds(2)
        r = _run(2, [1.0] * 141, incomplete={seeds[0], seeds[1], seeds[2]})
        self.assertTrue(r.paused)
        self.assertIsNone(r.raw_verdict)

    def test_undeclared_missing_pair_is_an_error(self):
        seeds = p3.look_seeds(1)
        text = "".join(_summary(s, 0, 1, 1) + _summary(s, 1, 1, 1) for s in seeds[:-1])
        with self.assertRaises(p3.AnalysisError):
            p3.analyze(1, p3.parse_summaries(text))

    def test_unplanned_seed_is_an_error(self):
        seeds = p3.look_seeds(1)
        text = "".join(_summary(s, 0, 1, 1) + _summary(s, 1, 1, 1) for s in seeds)
        text += _summary(0x0F1E2D3C4B5A6978, 0, 10, 2)  # an archived pilot seed
        with self.assertRaises(p3.AnalysisError):
            p3.analyze(1, p3.parse_summaries(text))


if __name__ == "__main__":
    unittest.main()

# VERSION HISTORY
# | Version | Date       | Author | Notes                                     |
# | 1.0     | 2026-12-12 | —      | Locks for the preregistered P-3 analysis. |
