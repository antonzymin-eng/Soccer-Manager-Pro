#!/usr/bin/env bash
# File:    tools/p3-run-localization.sh
# Created: 2026-12-14 (from the step-1 as-run copy in docs/tracking/evidence/p3-localization-step1-20261212/)
# Purpose: P-3 localization step 1 runner (p3-side-effect-preregistration.md §6.1). Exit status: the
#          analysis's (0 reading, 2 input/integrity/validation-gate error); 4 if a batch failed twice
#          and the analysis nonetheless returned 0; 2 for any provenance-gate failure before a match runs.
#          The instrument hash below is v1.1 (fails on a missed half-time capture).
# Clean worktree at the measured SHA + ONLY the step-1 instrument file, fresh Release build,
# bounded batches over (orientation, kick-off arm), one retry per failed batch, provenance, and
# analysis of this run's logs only. Usage: p3-run-loc.sh <script-checkout> <out-root>
set -euo pipefail

SCRIPTS="$1"; OUTROOT="$2"
EXPECTED_SHA="d59866c4b19b68ce24afb04cfeb02f0acda1db8a"
INSTRUMENT_REL="src/match-engine/tests/P3KickoffLocalizationTests.cs"
EXPECTED_INSTRUMENT_SHA256="586b7ac797757f92b37b67009b186ffb5dcd7ebdf625724d1f97994d4d060b55"
BATCH=4
PARALLEL=4

OUT="$OUTROOT/p3-loc1-$(date -u +%Y%m%dT%H%M%SZ)"
[ -e "$OUT" ] && { echo "output dir exists: $OUT" >&2; exit 2; }
mkdir -p "$OUT/logs" "$OUT/trx" "$OUT/failed"
W="$OUT/worktree"

# ── Measured tree: clean worktree + the instrument file only ────────────────────────────────
git -C "$SCRIPTS" worktree add --detach "$W" "$EXPECTED_SHA" >/dev/null
[ "$(git -C "$W" rev-parse HEAD)" = "$EXPECTED_SHA" ] || { echo "wrong worktree SHA" >&2; exit 2; }
cp "$SCRIPTS/$INSTRUMENT_REL" "$SCRIPTS/$INSTRUMENT_REL.meta" "$W/src/match-engine/tests/"
[ "$(sha256sum "$W/$INSTRUMENT_REL" | cut -d' ' -f1)" = "$EXPECTED_INSTRUMENT_SHA256" ] || { echo "instrument hash mismatch" >&2; exit 2; }
CHANGED="$(git -C "$W" status --porcelain --untracked-files=all)"
EXPECTED_CHANGED="$(printf '?? %s\n?? %s.meta' "$INSTRUMENT_REL" "$INSTRUMENT_REL")"
[ "$CHANGED" = "$EXPECTED_CHANGED" ] || { echo "unexpected worktree changes: $CHANGED" >&2; exit 2; }
(cd "$W" && python3 tools/dotnet-ci/generate_projects.py >/dev/null \
  && dotnet build src/match-engine/tests/match-engine-tests.gen.csproj -c Release -v q > "$OUT/build.log" 2>&1)
grep -q "Build succeeded" "$OUT/build.log" || { echo "build failed" >&2; exit 2; }

TESTPROJ="$W/src/match-engine/tests/match-engine-tests.gen.csproj"
TESTDLL="$W/src/match-engine/tests/bin/Release/net8.0/TacticalDirector.MatchEngine.Tests.dll"
TESTDLL_SHA="$(sha256sum "$TESTDLL" | cut -d' ' -f1)"
ANALYZER="$SCRIPTS/tools/p3_kickoff_localization.py"
{
  echo "step=P-3 §6.1 localization step 1"
  echo "measured_sha=$EXPECTED_SHA"
  echo "worktree_changes=only $INSTRUMENT_REL (+ .meta)"
  echo "instrument_sha256=$EXPECTED_INSTRUMENT_SHA256"
  echo "script_checkout_sha=$(git -C "$SCRIPTS" rev-parse HEAD)"
  echo "analysis_sha256=$(sha256sum "$ANALYZER" | cut -d' ' -f1)"
  echo "p3_analyzer_sha256=$(sha256sum "$SCRIPTS/tools/p3_side_effect_analysis.py" | cut -d' ' -f1)"
  echo "test_dll_sha256=$TESTDLL_SHA"
  echo "dotnet_sdk=$(dotnet --version)"
  echo "host=$(uname -srm); nproc=$(nproc)"
  echo "batch_size=$BATCH parallel_jobs=$PARALLEL"
  echo "started_utc=$(date -u +%Y-%m-%dT%H:%M:%SZ)"
} > "$OUT/provenance.txt"

python3 "$SCRIPTS/tools/p3_side_effect_analysis.py" seeds --look 1 | tr ',' '\n' > "$OUT/planned-seeds.txt"
mapfile -t ALL < "$OUT/planned-seeds.txt"
: > "$OUT/jobs.txt"
for KO in 0 1; do
  for SWAP in 0 1; do
    for ((i = 0; i < ${#ALL[@]}; i += BATCH)); do
      printf '%s %s %02d %s\n' "$KO" "$SWAP" "$((i / BATCH))" "$(IFS=,; echo "${ALL[*]:i:BATCH}")" >> "$OUT/jobs.txt"
    done
  done
done

run_job() {
  local ko="$1" swap="$2" idx="$3" seeds="$4" attempt="$5"
  local name="k${ko}-swap${swap}-batch${idx}"
  local log="$OUT/logs/${name}.log"
  [ "$attempt" = "2" ] && log="$OUT/logs/${name}.retry.log"
  set +e
  TD_P3_LOC=1 TD_P3_KICKOFF="$ko" TD_P3_SWAP="$swap" TD_P3_SEEDS="$seeds" \
    dotnet test "$TESTPROJ" -c Release --no-build --no-restore \
      --filter "FullyQualifiedName~P3KickoffLocalization_Report" \
      --logger "console;verbosity=detailed" --results-directory "$OUT/trx/${name}.a${attempt}" \
      > "$log" 2>&1
  local rc=$?
  set -e
  local expected; expected="$(echo "$seeds" | tr ',' '\n' | grep -c .)"
  local got; # A batch with zero output must count as 0, not abort the retry under pipefail.
  got="$( { grep -oE "P3LOC seed=[0-9A-F]{16} swap=${swap} kickoff=${ko} " "$log" || true; } | sort -u | wc -l)"
  if [ "$rc" -eq 0 ] && [ "$got" -eq "$expected" ]; then
    echo "$name attempt=$attempt ok results=$got"
  else
    mv "$log" "$OUT/failed/"
    echo "$name attempt=$attempt FAILED rc=$rc results=$got/$expected"
  fi
}
export -f run_job
export OUT TESTPROJ

xargs -P "$PARALLEL" -L 1 bash -c 'run_job "$0" "$1" "$2" "$3" 1' < "$OUT/jobs.txt" | tee "$OUT/status.txt"
# One retry per failed batch. (grep returns 1 on an empty list: tolerated, unlike the look-1 runner.)
{ grep "FAILED" "$OUT/status.txt" || true; } | while read -r name _; do
  ko="${name#k}"; ko="${ko%%-*}"; rest="${name#*swap}"; swap="${rest%%-*}"; idx="${name##*batch}"
  seeds="$(awk -v k="$ko" -v s="$swap" -v b="$idx" '$1==k && $2==s && $3==b {print $4}' "$OUT/jobs.txt")"
  run_job "$ko" "$swap" "$idx" "$seeds" 2
done | tee -a "$OUT/status.txt"

[ "$(sha256sum "$TESTDLL" | cut -d' ' -f1)" = "$TESTDLL_SHA" ] || { echo "test DLL changed during the run" >&2; exit 2; }
echo "finished_utc=$(date -u +%Y-%m-%dT%H:%M:%SZ)" >> "$OUT/provenance.txt"
(cd "$OUT/logs" && sha256sum *.log) > "$OUT/raw-log-digests.txt"
PERMANENT_FAILS="$(awk '{st[$1]=$3} END {n=0; for (k in st) if (st[k] ~ /FAILED/) n++; print n}' "$OUT/status.txt")"
set +e
python3 "$ANALYZER" --look1-summaries "$SCRIPTS/docs/tracking/evidence/p3-side-effect-20261212/summaries.txt" \
  "$OUT"/logs/*.log > "$OUT/analysis.txt" 2>&1
RC=$?
set -e
echo "analysis_exit=$RC permanent_batch_failures=$PERMANENT_FAILS" >> "$OUT/analysis.txt"
git -C "$SCRIPTS" worktree remove --force "$W"
echo "OUT=$OUT"
cat "$OUT/analysis.txt"
if [ "$RC" -ne 0 ]; then exit "$RC"; fi
if [ "$PERMANENT_FAILS" -ne 0 ]; then exit 4; fi
exit 0
