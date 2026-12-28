#!/usr/bin/env bash
# Replay Chapter 3 through the built-in headless verify mode.
# Exit 0 only when every listed case finishes with verify exit code 0.
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$ROOT"

GODOT_BIN="${GODOT_BIN:-}"
if [[ -z "$GODOT_BIN" ]]; then
  if command -v godot >/dev/null 2>&1; then
    GODOT_BIN="$(command -v godot)"
  elif command -v godot-mono >/dev/null 2>&1; then
    GODOT_BIN="$(command -v godot-mono)"
  else
    echo "Godot 4.8 .NET was not found. Set GODOT_BIN to the editor executable." >&2
    exit 1
  fi
fi

TIMEOUT_SECONDS="${UNBINDING_VERIFY_TIMEOUT:-180}"
OUTER_TIMEOUT="${UNBINDING_REGRESSION_OUTER_TIMEOUT:-$((TIMEOUT_SECONDS + 30))}"
LOG_DIR="${UNBINDING_REGRESSION_LOG_DIR:-$ROOT/build/regression-logs}"
mkdir -p "$LOG_DIR"

# Keep this matrix aligned with scripts/core/Chapter3RegressionCatalog.cs.
# Format: name|vesper_choice|hint
CASES=(
  "ch3-swashbuckler-nohint|0|0"
  "ch3-explorer-hint|1|1"
  "ch3-pragmatic-nohint|2|0"
  "ch3-explorer-nohint|1|0"
  "ch3-swashbuckler-hint|0|1"
  "ch3-pragmatic-hint|2|1"
)

pass=0
fail=0
failed_names=()

echo "The Unbinding Chapter 3 regression"
echo "Godot: $GODOT_BIN"
echo "Watchdog: ${TIMEOUT_SECONDS}s  outer timeout: ${OUTER_TIMEOUT}s"
echo "Cases: ${#CASES[@]}"
echo

for entry in "${CASES[@]}"; do
  IFS='|' read -r name choice hint <<<"$entry"
  log="$LOG_DIR/${name}.log"
  echo "==> $name  choice=${choice} hint=${hint}"

  set +e
  timeout --kill-after=10s "${OUTER_TIMEOUT}s" \
    env \
      "UNBINDING_VERIFY_CH3=1" \
      "UNBINDING_VERIFY_CH3_CHOICE=${choice}" \
      "UNBINDING_VERIFY_CH3_HINT=${hint}" \
      "UNBINDING_VERIFY_TIMEOUT=${TIMEOUT_SECONDS}" \
      "$GODOT_BIN" --headless --path "$ROOT" res://scenes/chapter_03/twilight_bazaar_greybox.tscn \
      >"$log" 2>&1
  code=$?
  set -e

  if [[ $code -eq 0 ]]; then
    echo "    PASS"
    pass=$((pass + 1))
  else
    echo "    FAIL exit=${code}  log=${log}"
    echo "    ---- last log lines ----"
    tail -n 30 "$log" | sed 's/^/    /'
    echo "    ------------------------"
    fail=$((fail + 1))
    failed_names+=("$name")
  fi
done

echo
echo "Regression summary: ${pass} passed, ${fail} failed, ${#CASES[@]} total"
if [[ $fail -ne 0 ]]; then
  echo "Failed cases: ${failed_names[*]}"
  exit 1
fi
