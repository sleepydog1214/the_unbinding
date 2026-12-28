#!/usr/bin/env bash
# Play the Sunken Library into the Twilight Bazaar with key presses only, once per voice and hint path.
# The chapter regressions teleport the captain; this one has to walk, so it catches blocked routes
# and a broken chapter handoff.
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
GODOT_BIN="${GODOT_BIN:-$(command -v godot || command -v godot-mono || true)}"
if [[ -z "$GODOT_BIN" ]]; then
  echo "Godot 4.8 .NET was not found. Set GODOT_BIN to the editor executable." >&2
  exit 1
fi

LOG_DIR="${UNBINDING_REGRESSION_LOG_DIR:-$ROOT/build/regression-logs}"
mkdir -p "$LOG_DIR"

pids=()
for choice in 0 1 2; do
  for hint in 0 1; do
    PLAY_CHOICE=$choice PLAY_HINT=$hint timeout 120 "$GODOT_BIN" --headless --fixed-fps 60 --path "$ROOT" \
      -s "$ROOT/tools/playthrough/library_to_bazaar.gd" >"$LOG_DIR/playthrough-$choice-$hint.log" 2>&1 &
    pids+=($!)
  done
done
for pid in "${pids[@]}"; do wait "$pid" || true; done

# Godot can exit 0 when a script fails to load, so only an explicit PASS line counts.
fail=0
for choice in 0 1 2; do
  for hint in 0 1; do
    log="$LOG_DIR/playthrough-$choice-$hint.log"
    if grep -q '^PLAY PASS' "$log"; then
      echo "PASS  voice=$choice hint=$hint"
    else
      echo "FAIL  voice=$choice hint=$hint  $(grep -m1 '^PLAY FAIL' "$log" || echo "no result, see $log")"
      fail=1
    fi
  done
done
exit "$fail"
