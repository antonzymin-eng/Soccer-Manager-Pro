"""
File:    tools/tests/test_p3_kickoff_localization.py
Created: 2026-12-12
Spec:    docs/tracking/p3-side-effect-preregistration.md §6.1; Code Standards #20
Purpose: Lock the P-3 step-1 analysis: validation gate, taker check, s/k decomposition and reading.
"""

from __future__ import annotations

import importlib.util
import pathlib
import sys
import unittest

_PATH = pathlib.Path(__file__).resolve().parents[1] / "p3_kickoff_localization.py"
_SPEC = importlib.util.spec_from_file_location("p3_kickoff_localization", _PATH)
loc = importlib.util.module_from_spec(_SPEC)
sys.modules[_SPEC.name] = loc
_SPEC.loader.exec_module(loc)
p3 = loc.p3


def _build(h0: int, h1: int, ko_taker_team=None, break_gate=False):
    """Every seed: K0 first half slot0 leads by h0 (both orientations), K1 by h1; second half 0-0."""
    look1_text, loc_text = "", ""
    for seed in p3.look_seeds(1):
        for swap in (0, 1):
            ft0 = (5 + h0, 5)
            look1_text += f"SUMMARY seed={seed:016X} swap={swap} home={ft0[0] + (1 if break_gate else 0)} away={ft0[1]} shotsH=1 shotsA=1\n"
            for ko, h in ((0, h0), (1, h1)):
                team = ko if ko_taker_team is None else ko_taker_team
                loc_text += (f"P3LOC seed={seed:016X} swap={swap} kickoff={ko} taker=3 takerTeam={team} "
                             f"htHome={5 + h} htAway=5 ftHome={5 + h} ftAway=5\n")
    return loc.parse_loc(loc_text), p3.parse_summaries(look1_text)


class KickoffLocalizationTests(unittest.TestCase):
    def test_worked_example_decomposition(self):
        # H_K0 = +1, H_K1 = +1 for every seed -> s = +1, k = 0: kick-off ruled out.
        out = loc.analyze(*_build(1, 1))
        self.assertIn("s = (H_K0 + H_K1)/2  slot/direction: mean +1.000", out)
        self.assertIn("k = (H_K0 - H_K1)/2  kick-off: mean +0.000", out)
        self.assertIn("DECISION: investigate step 2", out)

    def test_validation_gate_fails_on_any_mismatch(self):
        with self.assertRaises(loc.LocalizationError):
            loc.analyze(*_build(1, 1, break_gate=True))

    def test_missed_half_time_capture_is_rejected(self):
        text = ("P3LOC seed=2F7FE1DAE798E276 swap=0 kickoff=0 taker=3 takerTeam=0 "
                "htHome=-1 htAway=-1 ftHome=3 ftAway=1\n")
        with self.assertRaises(loc.LocalizationError):
            loc.parse_loc(text)

    def test_half_time_above_full_time_is_rejected(self):
        text = ("P3LOC seed=2F7FE1DAE798E276 swap=0 kickoff=0 taker=3 takerTeam=0 "
                "htHome=4 htAway=0 ftHome=3 ftAway=1\n")
        with self.assertRaises(loc.LocalizationError):
            loc.parse_loc(text)

    def test_reports_paired_margin_and_decision_wording(self):
        out = loc.analyze(*_build(1, 1))
        self.assertIn("|s|/2 - |k| (paired margin of the rule, sign-aligned to the point estimates): mean +0.500", out)
        self.assertIn("DECISION: investigate step 2", out)

    def test_reversed_kickoff_counts_against_the_margin(self):
        # H_K0 = 0, H_K1 = 4 -> s = +2, k = -2: |s|/2 - |k| = -1 (not s/2 - k = +3).
        out = loc.analyze(*_build(0, 4))
        self.assertIn("sign-aligned to the point estimates): mean -1.000", out)
        self.assertIn("DECISION: examine the kick-off sequence first", out)

    def test_taker_must_match_the_arm(self):
        with self.assertRaises(loc.LocalizationError):
            loc.analyze(*_build(1, 1, ko_taker_team=0))


if __name__ == "__main__":
    unittest.main()

# VERSION HISTORY
# | Version | Date       | Author | Notes                               |
# | 1.0     | 2026-12-12 | —      | Locks for the P-3 step-1 analysis.  |
# | 1.1     | 2026-12-14 | —      | Missed/impossible score rejection; paired margin; decision wording. |
# | 1.2     | 2026-12-14 | —      | Reversed k counts against the sign-aligned margin. |
