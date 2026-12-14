#!/usr/bin/env bash
# File:    tools/p3-run-look.sh
# Created: 2026-12-14 (from the look-1 as-run copy in docs/tracking/evidence/p3-side-effect-20261212/)
# Purpose: P-3 look runner (docs/tracking/p3-side-effect-preregistration.md §8). Exit status: the
#          analyzer's (0 decision, 2 input/integrity error, 3 paused); 4 if a batch failed twice and
#          the analyzer nonetheless returned 0 (cannot happen with the pinned analyzer, kept as a guard);
#          2 for any provenance-gate failure before a match runs.
# Plays the planned seeds of one look in bounded batches from a clean, freshly built checkout of
# the measured SHA, records provenance, and passes ONLY this run's complete batch logs to the
# pinned analyzer. Usage: p3-run-look.sh <look> <measured-worktree> <script-checkout> <out-root>
set -euo pipefail

LOOK="$1"; MEASURED="$2"; SCRIPTS="$3"; OUTROOT="$4"
EXPECTED_SHA="d59866c4b19b68ce24afb04cfeb02f0acda1db8a"
EXPECTED_SCRIPT_SHA256="320aeb2982a8c170a606d5f0322d86cfeeecf07ec39d24979e2a00a7b053d561"
BATCH=4
PARALLEL=4

OUT="$OUTROOT/p3-look${LOOK}-$(date -u +%Y%m%dT%H%M%SZ)"
[ -e "$OUT" ] && { echo "output dir exists: $OUT" >&2; exit 2; }
mkdir -p "$OUT/logs" "$OUT/trx" "$OUT/failed"

ANALYZER="$SCRIPTS/tools/p3_side_effect_analysis.py"
TESTPROJ="$MEASURED/src/match-engine/tests/match-engine-tests.gen.csproj"
TESTDLL="$MEASURED/src/match-engine/tests/bin/Release/net8.0/TacticalDirector.MatchEngine.Tests.dll"
ENGINEDLL="$MEASURED/src/match-engine/tests/bin/Release/net8.0/TacticalDirector.MatchEngine.dll"

# ── Provenance gates: fail closed before any match runs ─────────────────────────────────────
ACTUAL_SHA="$(git -C "$MEASURED" rev-parse HEAD)"
[ "$ACTUAL_SHA" = "$EXPECTED_SHA" ] || { echo "measured checkout is $ACTUAL_SHA, not $EXPECTED_SHA" >&2; exit 2; }
[ -z "$(git -C "$MEASURED" status --porcelain --untracked-files=no)" ] || { echo "measured checkout has tracked changes" >&2; exit 2; }
SCRIPT_SHA256="$(sha256sum "$ANALYZER" | cut -d' ' -f1)"
[ "$SCRIPT_SHA256" = "$EXPECTED_SCRIPT_SHA256" ] || { echo "analyzer hash $SCRIPT_SHA256 is not the pinned one" >&2; exit 2; }
[ -f "$TESTDLL" ] || { echo "no Release build at $TESTDLL" >&2; exit 2; }
TESTDLL_SHA="$(sha256sum "$TESTDLL" | cut -d' ' -f1)"
ENGINEDLL_SHA="$(sha256sum "$ENGINEDLL" | cut -d' ' -f1)"

{
  echo "look=$LOOK"
  echo "measured_checkout=$MEASURED"
  echo "measured_sha=$ACTUAL_SHA"
  echo "measured_tracked_changes=none"
  echo "script_checkout=$SCRIPTS"
  echo "script_checkout_sha=$(git -C "$SCRIPTS" rev-parse HEAD)"
  echo "analyzer_sha256=$SCRIPT_SHA256"
  echo "test_dll_sha256=$TESTDLL_SHA"
  echo "engine_dll_sha256=$ENGINEDLL_SHA"
  echo "test_dll_mtime_utc=$(date -u -r "$TESTDLL" +%Y-%m-%dT%H:%M:%SZ)"
  echo "dotnet_sdk=$(dotnet --version)"
  echo "host=$(uname -srm); nproc=$(nproc)"
  echo "batch_size=$BATCH parallel_jobs=$PARALLEL"
  echo "started_utc=$(date -u +%Y-%m-%dT%H:%M:%SZ)"
} > "$OUT/provenance.txt"

SEEDS="$(python3 "$ANALYZER" seeds --look "$LOOK")"
echo "$SEEDS" | tr ',' '\n' > "$OUT/planned-seeds.txt"
mapfile -t ALL < "$OUT/planned-seeds.txt"
# Look 2 plays only seeds 49–144; look 1's 48 pairs are retained, not replayed (§5).
if [ "$LOOK" = "2" ]; then ALL=("${ALL[@]:48}"); fi

# ── Jobs: one per (orientation, batch) ──────────────────────────────────────────────────────
: > "$OUT/jobs.txt"
for SWAP in 0 1; do
  for ((i = 0; i < ${#ALL[@]}; i += BATCH)); do
    BATCH_SEEDS="$(IFS=,; echo "${ALL[*]:i:BATCH}")"
    printf '%s %02d %s\n' "$SWAP" "$((i / BATCH))" "$BATCH_SEEDS" >> "$OUT/jobs.txt"
  done
done

run_job() {
  local swap="$1" idx="$2" seeds="$3" attempt="$4"
  local name="swap${swap}-batch${idx}"
  local log="$OUT/logs/${name}.log"
  [ "$attempt" = "2" ] && log="$OUT/logs/${name}.retry.log"
  set +e
  TD_PILOT_TRACE=1 TD_PILOT_SWAP="$swap" TD_PILOT_SEEDS="$seeds" \
    dotnet test "$TESTPROJ" -c Release --no-build --no-restore \
      --filter "FullyQualifiedName~PilotShotGkTrace_Report" \
      --logger "console;verbosity=detailed" --results-directory "$OUT/trx/${name}.a${attempt}" \
      > "$log" 2>&1
  local rc=$?
  set -e
  local expected; expected="$(echo "$seeds" | tr ',' '\n' | grep -c .)"
  local got; # A batch with zero output must count as 0, not abort the retry under pipefail.
  got="$( { grep -oE "SUMMARY seed=[0-9A-F]{16} swap=${swap} " "$log" || true; } | sort -u | wc -l)"
  if [ "$rc" -eq 0 ] && [ "$got" -eq "$expected" ]; then
    echo "$name attempt=$attempt ok summaries=$got"
  else
    mv "$log" "$OUT/failed/"
    echo "$name attempt=$attempt FAILED rc=$rc summaries=$got/$expected"
  fi
}
export -f run_job
export OUT TESTPROJ

xargs -P "$PARALLEL" -L 1 bash -c 'run_job "$0" "$1" "$2" 1' < "$OUT/jobs.txt" | tee "$OUT/status.txt"

# One retry per failed batch, sequentially (§5: a failure is re-run once before diagnosis).
# grep returns 1 on an empty failure list; under pipefail that must not abort the run.
{ grep "FAILED" "$OUT/status.txt" || true; } | while read -r name _; do
  swap="${name#swap}"; swap="${swap%%-*}"; idx="${name##*batch}"
  seeds="$(awk -v s="$swap" -v b="$idx" '$1==s && $2==b {print $3}' "$OUT/jobs.txt")"
  run_job "$swap" "$idx" "$seeds" 2
done | tee -a "$OUT/status.txt"

# The build must not have changed under the run.
[ "$(sha256sum "$TESTDLL" | cut -d' ' -f1)" = "$TESTDLL_SHA" ] || { echo "test DLL changed during the run" >&2; exit 2; }
echo "finished_utc=$(date -u +%Y-%m-%dT%H:%M:%SZ)" >> "$OUT/provenance.txt"

# ── Analysis: only this run's complete logs ─────────────────────────────────────────────────
(cd "$OUT/logs" && sha256sum *.log) > "$OUT/raw-log-digests.txt"
# A batch that failed its retry stays failed: count batches whose LAST attempt failed.
PERMANENT_FAILS="$(awk '{st[$1]=$3} END {n=0; for (k in st) if (st[k] ~ /FAILED/) n++; print n}' "$OUT/status.txt")"
set +e
if [ "$LOOK" = "1" ]; then
  python3 "$ANALYZER" analyze --look 1 "$OUT"/logs/*.log > "$OUT/analysis.txt" 2>&1
  RC=$?
else
  echo "look 2 analysis needs the retained look-1 logs passed alongside; run the analyzer manually" > "$OUT/analysis.txt"
  RC=0
fi
set -e
echo "analyzer_exit=$RC permanent_batch_failures=$PERMANENT_FAILS" >> "$OUT/analysis.txt"
echo "OUT=$OUT"
cat "$OUT/analysis.txt"
if [ "$RC" -ne 0 ]; then exit "$RC"; fi
if [ "$PERMANENT_FAILS" -ne 0 ]; then exit 4; fi
exit 0
