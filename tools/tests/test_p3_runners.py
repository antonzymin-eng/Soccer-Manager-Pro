"""
File:    tools/tests/test_p3_runners.py
Created: 2026-12-14
Spec:    docs/tracking/p3-side-effect-preregistration.md §5, §6.1, §8; Code Standards #20
Purpose: Controlled exit-status checks for tools/p3-run-look.sh and tools/p3-run-localization.sh
         (Codex review of 99cf23c). A fake `dotnet` on PATH emits complete or deliberately incomplete
         instrument output, so the real runner control flow, provenance gates and analyzers run
         without playing matches. Checked: a clean run exits 0; a batch that fails twice makes the
         analyzer reject the input and the runner exit 2 (never 0). Skipped when the measured commit
         is not in the local object store (e.g. a shallow CI clone) or bash/git are unavailable.
"""

from __future__ import annotations

import os
import pathlib
import shutil
import stat
import subprocess
import tempfile
import textwrap
import unittest

ROOT = pathlib.Path(__file__).resolve().parents[2]
MEASURED = "d59866c4b19b68ce24afb04cfeb02f0acda1db8a"
LOOK1_SUMMARIES = ROOT / "docs/tracking/evidence/p3-side-effect-20261212/summaries.txt"

FAKE_DOTNET = textwrap.dedent(r'''
    #!/usr/bin/env python3
    import os, re, sys, pathlib
    args = sys.argv[1:]
    if args[:1] == ["--version"]:
        print("8.0.0-fake"); sys.exit(0)
    if args[:1] == ["build"]:
        proj = pathlib.Path(args[1]).resolve().parent
        out = proj / "bin/Release/net8.0"; out.mkdir(parents=True, exist_ok=True)
        (out / "TacticalDirector.MatchEngine.Tests.dll").write_bytes(b"fake")
        (out / "TacticalDirector.MatchEngine.dll").write_bytes(b"fake")
        print("Build succeeded."); sys.exit(0)
    if args[:1] == ["test"]:
        drop = os.environ.get("FAKE_DROP_SEED", "")
        empty = os.environ.get("FAKE_EMPTY_SEED", "")
        seeds_env = os.environ.get("TD_PILOT_SEEDS") or os.environ.get("TD_P3_SEEDS") or ""
        if empty and empty in seeds_env.split(","):
            sys.exit(0)  # a batch that runs but prints no result at all
        if os.environ.get("TD_PILOT_TRACE") == "1":
            swap = os.environ["TD_PILOT_SWAP"]
            for s in os.environ["TD_PILOT_SEEDS"].split(","):
                if s != drop:
                    print(f"  SUMMARY seed={s} swap={swap} home=2 away=1 shotsH=3 shotsA=2")
        elif os.environ.get("TD_P3_LOC") == "1":
            swap, ko = os.environ["TD_P3_SWAP"], os.environ["TD_P3_KICKOFF"]
            ft = {}
            for line in open(os.environ["FAKE_LOOK1"]):
                m = dict(re.findall(r"(\w+)=(\w+)", line))
                ft[(m["seed"], m["swap"])] = (m["home"], m["away"])
            for s in os.environ["TD_P3_SEEDS"].split(","):
                if s == drop:
                    continue
                h, a = ft[(s, swap)]
                print(f"  P3LOC seed={s} swap={swap} kickoff={ko} taker=3 takerTeam={ko} "
                      f"htHome=0 htAway=0 ftHome={h} ftAway={a}")
        sys.exit(0)
    sys.exit(0)
''').lstrip()


def _available() -> bool:
    if shutil.which("bash") is None or shutil.which("git") is None:
        return False
    probe = subprocess.run(["git", "-C", str(ROOT), "cat-file", "-e", MEASURED + "^{commit}"],
                           capture_output=True)
    return probe.returncode == 0


@unittest.skipUnless(_available(), "measured commit or bash/git not available")
class P3RunnerExitStatusTests(unittest.TestCase):
    def setUp(self):
        self.tmp = pathlib.Path(tempfile.mkdtemp(prefix="p3runner-"))
        fake_bin = self.tmp / "bin"
        fake_bin.mkdir()
        fake = fake_bin / "dotnet"
        fake.write_text(FAKE_DOTNET)
        fake.chmod(fake.stat().st_mode | stat.S_IXUSR)
        self.env = dict(os.environ, PATH=f"{fake_bin}{os.pathsep}{os.environ['PATH']}",
                        FAKE_LOOK1=str(LOOK1_SUMMARIES))
        self.worktrees = []

    def tearDown(self):
        for w in self.worktrees:
            subprocess.run(["git", "-C", str(ROOT), "worktree", "remove", "--force", str(w)], capture_output=True)
        subprocess.run(["git", "-C", str(ROOT), "worktree", "prune"], capture_output=True)
        shutil.rmtree(self.tmp, ignore_errors=True)

    def _measured_worktree(self) -> pathlib.Path:
        w = self.tmp / "measured"
        subprocess.run(["git", "-C", str(ROOT), "worktree", "add", "--detach", str(w), MEASURED],
                       check=True, capture_output=True)
        self.worktrees.append(w)
        out = w / "src/match-engine/tests/bin/Release/net8.0"
        out.mkdir(parents=True)
        (out / "TacticalDirector.MatchEngine.Tests.dll").write_bytes(b"fake")
        (out / "TacticalDirector.MatchEngine.dll").write_bytes(b"fake")
        return w

    def _run(self, args, drop=None, empty=None):
        env = dict(self.env)
        if drop:
            env["FAKE_DROP_SEED"] = drop
        if empty:
            env["FAKE_EMPTY_SEED"] = empty
        return subprocess.run(["bash"] + args, cwd=ROOT, env=env, capture_output=True, text=True, timeout=600)

    def test_look_runner_exits_0_when_every_batch_succeeds(self):
        w = self._measured_worktree()
        r = self._run([str(ROOT / "tools/p3-run-look.sh"), "1", str(w), str(ROOT), str(self.tmp)])
        self.assertEqual(0, r.returncode, r.stdout[-2000:] + r.stderr[-2000:])
        self.assertIn("permanent_batch_failures=0", r.stdout)

    def test_look_runner_exits_nonzero_when_a_batch_fails_twice(self):
        w = self._measured_worktree()
        r = self._run([str(ROOT / "tools/p3-run-look.sh"), "1", str(w), str(ROOT), str(self.tmp)],
                      drop="2F7FE1DAE798E276")
        self.assertEqual(2, r.returncode, r.stdout[-2000:] + r.stderr[-2000:])
        self.assertIn("permanent_batch_failures=2", r.stdout)  # both orientations of batch 00

    def test_look_runner_survives_a_zero_output_retry(self):
        w = self._measured_worktree()
        r = self._run([str(ROOT / "tools/p3-run-look.sh"), "1", str(w), str(ROOT), str(self.tmp)],
                      empty="2F7FE1DAE798E276")
        self.assertEqual(2, r.returncode, r.stdout[-2000:] + r.stderr[-2000:])
        self.assertIn("attempt=2 FAILED rc=0 summaries=0/4", r.stdout)
        self.assertIn("permanent_batch_failures=2", r.stdout)

    def test_localization_runner_survives_a_zero_output_retry(self):
        r = self._run([str(ROOT / "tools/p3-run-localization.sh"), str(ROOT), str(self.tmp)],
                      empty="2F7FE1DAE798E276")
        self.assertEqual(2, r.returncode, r.stdout[-2000:] + r.stderr[-2000:])
        self.assertIn("attempt=2 FAILED rc=0 results=0/4", r.stdout)
        self.assertIn("analysis_exit=2", r.stdout)

    def test_localization_runner_exits_0_when_every_batch_succeeds(self):
        r = self._run([str(ROOT / "tools/p3-run-localization.sh"), str(ROOT), str(self.tmp)])
        self.assertEqual(0, r.returncode, r.stdout[-2000:] + r.stderr[-2000:])
        self.assertIn("validation gate", r.stdout)

    def test_localization_runner_propagates_analysis_rejection(self):
        r = self._run([str(ROOT / "tools/p3-run-localization.sh"), str(ROOT), str(self.tmp)],
                      drop="2F7FE1DAE798E276")
        self.assertEqual(2, r.returncode, r.stdout[-2000:] + r.stderr[-2000:])
        self.assertIn("analysis_exit=2", r.stdout)


if __name__ == "__main__":
    unittest.main()

# VERSION HISTORY
# | Version | Date       | Author | Notes                                                   |
# | 1.0     | 2026-12-14 | —      | Exit-status checks for the P-3 runners (fake dotnet). |
# | 1.1     | 2026-12-14 | —      | Codex re-review: zero-output retry must not abort either runner. |
