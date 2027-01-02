#!/usr/bin/env bash
# tools/pm2-acceptance/check-driver.sh
# Created: December 12, 2026
# Purpose: Linux check of the PM-2 acceptance driver (CareerAcceptanceProbe.cs.txt) before a host booking.
#          It compiles the driver under C# 9 against the real ClientApp, SeasonSave and Discipline
#          assemblies with small working Unity stubs (driver-check/UnityStubs.cs.txt), then runs a harness
#          that must see: in-order standings pass; swapped rows, a gap in the positions and a page
#          that starts at 9 each fail; a resume-b run with no fresh manual-3 save reports FAIL; and a season
#          roll that did not happen fails while a real one passes (v2.2); and a hidden cell, a transparent
#          cell and a row no scroll position reveals fail, while a tall page that scrolling reveals passes (v2.3).
#          v2.5 adds: rows laid out bottom to top fail; a truncated heading gives INCOMPLETE; a flagged cell is
#          captured where it renders; and a matchday that does not advance a real autosave ends the run.
#          v2.11 adds: a table in another column arrangement fails, and the player's arrangement is set aside and restored.
#          v2.12 adds: a refused run, a game closed early and a start without -probeDir all leave that arrangement in place.
#          The client assemblies are rebuilt incrementally on every run, and the commit is printed.
#          Not a Unity compile: Unity API signatures and the real screen layout are checked only on the host.
# Usage:   bash tools/pm2-acceptance/check-driver.sh      (exit 0 = HARNESS OK)
set -euo pipefail
ROOT="$(git -C "$(dirname "$0")" rev-parse --show-toplevel)"
HERE="$ROOT/tools/pm2-acceptance"
BIN="$ROOT/src/client-app/tests/bin/Release/net8.0"
# Always regenerate and build (incrementally), so HARNESS OK describes this checkout's assemblies and never a
# stale build from an earlier revision (Codex review of e45acfb, P3).
python3 "$ROOT/tools/dotnet-ci/generate_projects.py" >/dev/null
dotnet build "$ROOT/src/client-app/tests/client-app-tests.gen.csproj" -c Release -v q -nologo >/dev/null
DIRTY="$(git -C "$ROOT" status --porcelain -- src tools/pm2-acceptance | wc -l | tr -d ' ')"
echo "driver check at $(git -C "$ROOT" rev-parse HEAD) (uncommitted paths under src/ and tools/pm2-acceptance/: $DIRTY)"
WORK="$(mktemp -d)"
trap 'rm -rf "$WORK"' EXIT
cp "$HERE/CareerAcceptanceProbe.cs.txt" "$WORK/Probe.cs"
cp "$HERE/driver-check/UnityStubs.cs.txt" "$WORK/UnityStubs.cs"
cp "$HERE/driver-check/Harness.cs.txt" "$WORK/Harness.cs"
cp "$HERE/driver-check/HarnessResume.cs.txt" "$WORK/HarnessResume.cs"
{
  echo '<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><TargetFramework>net8.0</TargetFramework>'
  echo '<OutputType>Exe</OutputType><LangVersion>9.0</LangVersion><Nullable>disable</Nullable></PropertyGroup><ItemGroup>'
  for f in "$BIN"/TacticalDirector.*.dll; do
    case "$f" in *Tests*) ;; *) echo "<Reference Include=\"$(basename "$f" .dll)\"><HintPath>$f</HintPath></Reference>" ;; esac
  done
  echo '</ItemGroup></Project>'
} > "$WORK/driver-check.csproj"
dotnet build "$WORK/driver-check.csproj" -v q -nologo
dotnet run --project "$WORK/driver-check.csproj" --no-build
