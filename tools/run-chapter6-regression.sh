#!/usr/bin/env bash
# Replay Chapter 6 directly with and without Orin's hint, plus the Chapter 5 handoff.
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

CASES=(
  "ch6-nohint|direct|0"
  "ch6-with-hint|direct|1"
  "ch5-to-ch6-handoff|handoff|0"
)

pass=0
fail=0
failed_names=()

echo "The Unbinding Chapter 6 regression"
echo "Godot: $GODOT_BIN"
echo "Watchdog: ${TIMEOUT_SECONDS}s  outer timeout: ${OUTER_TIMEOUT}s"
echo "Cases: ${#CASES[@]}"
echo

for entry in "${CASES[@]}"; do
  IFS='|' read -r name mode hint <<<"$entry"
  log="$LOG_DIR/${name}.log"
  echo "==> $name  mode=${mode} hint=${hint}"

  set +e
  if [[ "$mode" == "handoff" ]]; then
    timeout --kill-after=10s "${OUTER_TIMEOUT}s" \
      env \
        "UNBINDING_VERIFY_CH5_TO_CH6=1" \
        "UNBINDING_VERIFY_CH6_HINT=${hint}" \
        "UNBINDING_VERIFY_TIMEOUT=${TIMEOUT_SECONDS}" \
        "$GODOT_BIN" --headless --path "$ROOT" res://scenes/chapter_05/clockwork_foundry_greybox.tscn \
        >"$log" 2>&1
  else
    timeout --kill-after=10s "${OUTER_TIMEOUT}s" \
      env \
        "UNBINDING_VERIFY_CH6=1" \
        "UNBINDING_VERIFY_CH6_HINT=${hint}" \
        "UNBINDING_VERIFY_TIMEOUT=${TIMEOUT_SECONDS}" \
        "$GODOT_BIN" --headless --path "$ROOT" res://scenes/chapter_06/mirror_coast_greybox.tscn \
        >"$log" 2>&1
  fi
  code=$?
  set -e

  failed=0
  if [[ $code -ne 0 ]]; then
    echo "    FAIL exit=${code}  log=${log}"
    failed=1
  fi
  if awk '/ERROR:|SCRIPT ERROR:/ { found=1 } END { exit !found }' "$log"; then
    echo "    FAIL runtime error found  log=${log}"
    failed=1
  fi
  if ! awk 'index($0, "The Unbinding: Chapter 6 verify finished after the tide marker, mirror alignment, safe crossing, and all companions.") { found=1 } END { exit !found }' "$log"; then
    echo "    FAIL expected Chapter 6 completion message not found  log=${log}"
    failed=1
  fi
  if [[ "$hint" == "1" ]] && ! awk 'index($0, "Orin offered an optional Mirror Coast hint. Mechanism progress is unchanged.") { found=1 } END { exit !found }' "$log"; then
    echo "    FAIL expected optional hint was not used  log=${log}"
    failed=1
  fi
  if [[ "$mode" == "handoff" ]]; then
    if ! awk 'index($0, "The Unbinding: Chapter 5 verify finished after the ledger, safe steam diversion, flywheel release, and all companions.") { found=1 } END { exit !found }' "$log"; then
      echo "    FAIL Chapter 5 milestone was not verified before handoff  log=${log}"
      failed=1
    fi
    if ! awk 'index($0, "The Unbinding: Chapter 5 Mirror Coast heading locked.") { found=1 } END { exit !found }' "$log"; then
      echo "    FAIL Chapter 5 heading was not locked before handoff  log=${log}"
      failed=1
    fi
  fi

  if [[ $failed -ne 0 ]]; then
    echo "    ---- last log lines ----"
    tail -n 40 "$log" | sed 's/^/    /'
    echo "    ------------------------"
    fail=$((fail + 1))
    failed_names+=("$name")
  else
    echo "    PASS"
    pass=$((pass + 1))
  fi
done

echo
echo "Regression summary: ${pass} passed, ${fail} failed, ${#CASES[@]} total"
if [[ $fail -ne 0 ]]; then
  echo "Failed cases: ${failed_names[*]}"
  exit 1
fi