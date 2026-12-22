#!/usr/bin/env bash
# Replay Chapter 1 through the built-in headless verify modes.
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

# Keep this matrix aligned with scripts/core/RegressionCatalog.cs.
# Format: name|stop_scene|scene1_choice|route|scene4_choice|scene5_flavour
CASES=(
  "scene1-swashbuckler|1|0|trolley|0|0"
  "scene1-explorer|1|1|trolley|0|0"
  "scene1-pragmatic|1|2|trolley|0|0"
  "scene2-trolley|2|1|trolley|0|0"
  "scene2-drawbridge|2|1|drawbridge|0|0"
  "scene3-trolley-explorer|3|1|trolley|0|0"
  "scene3-drawbridge-pragmatic|3|2|drawbridge|0|0"
  "scene4-explorer|4|1|trolley|0|0"
  "scene4-swashbuckler|4|0|trolley|1|0"
  "scene5-explorer-chart|5|1|trolley|0|0"
  "scene5-pragmatic-beacon|5|2|drawbridge|1|1"
  "scene5-swash-read-then-lock|5|0|trolley|1|0"
  "scene5-explorer-lock|5|1|drawbridge|0|1"
  "scene5-pragmatic-chart|5|2|trolley|0|0"
)

pass=0
fail=0
failed_names=()

echo "The Unbinding Chapter 1 regression"
echo "Godot: $GODOT_BIN"
echo "Watchdog: ${TIMEOUT_SECONDS}s  outer timeout: ${OUTER_TIMEOUT}s"
echo "Cases: ${#CASES[@]}"
echo

for entry in "${CASES[@]}"; do
  IFS='|' read -r name stop choice route scene4 flavour <<<"$entry"
  log="$LOG_DIR/${name}.log"
  echo "==> $name  scene=${stop} choice=${choice} route=${route} scene4=${scene4} flavour=${flavour}"

  set +e
  timeout --kill-after=10s "${OUTER_TIMEOUT}s" \
    env \
      "UNBINDING_VERIFY_SCENE${stop}=1" \
      "UNBINDING_VERIFY_CHOICE=${choice}" \
      "UNBINDING_VERIFY_ROUTE=${route}" \
      "UNBINDING_VERIFY_SCENE4_CHOICE=${scene4}" \
      "UNBINDING_VERIFY_SCENE5_FLAVOUR=${flavour}" \
      "UNBINDING_VERIFY_TIMEOUT=${TIMEOUT_SECONDS}" \
      "$GODOT_BIN" --headless --path "$ROOT" \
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
