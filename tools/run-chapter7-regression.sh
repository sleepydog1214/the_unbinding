#!/usr/bin/env bash
# Replay Chapter 7 directly with each of Vane's three voices, with and without Orin's hint,
# plus the Chapter 6 Tollstone heading handoff.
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

# name|mode|choice|hint|expected choice name
CASES=(
  "ch7-swashbuckler-nohint|direct|0|0|DashingSwashbuckler"
  "ch7-explorer-hint|direct|1|1|CuriousExplorer"
  "ch7-pragmatic-nohint|direct|2|0|DirectPragmatic"
  "ch6-to-ch7-handoff|handoff|1|0|CuriousExplorer"
)

pass=0
fail=0
failed_names=()

echo "The Unbinding Chapter 7 regression"
echo "Godot: $GODOT_BIN"
echo "Watchdog: ${TIMEOUT_SECONDS}s  outer timeout: ${OUTER_TIMEOUT}s"
echo "Cases: ${#CASES[@]}"
echo

for entry in "${CASES[@]}"; do
  IFS='|' read -r name mode choice hint choice_name <<<"$entry"
  log="$LOG_DIR/${name}.log"
  echo "==> $name  mode=${mode} choice=${choice} hint=${hint}"

  set +e
  if [[ "$mode" == "handoff" ]]; then
    timeout --kill-after=10s "${OUTER_TIMEOUT}s" \
      env \
        "UNBINDING_VERIFY_CH6_TO_CH7=1" \
        "UNBINDING_VERIFY_CH7_CHOICE=${choice}" \
        "UNBINDING_VERIFY_CH7_HINT=${hint}" \
        "UNBINDING_VERIFY_TIMEOUT=${TIMEOUT_SECONDS}" \
        "$GODOT_BIN" --headless --path "$ROOT" res://scenes/chapter_06/mirror_coast_greybox.tscn \
        >"$log" 2>&1
  else
    timeout --kill-after=10s "${OUTER_TIMEOUT}s" \
      env \
        "UNBINDING_VERIFY_CH7=1" \
        "UNBINDING_VERIFY_CH7_CHOICE=${choice}" \
        "UNBINDING_VERIFY_CH7_HINT=${hint}" \
        "UNBINDING_VERIFY_TIMEOUT=${TIMEOUT_SECONDS}" \
        "$GODOT_BIN" --headless --path "$ROOT" res://scenes/chapter_07/tollstone_greybox.tscn \
        >"$log" 2>&1
  fi
  code=$?
  set -e

  failed=0
  expect() {
    local text="$1" why="$2"
    if ! awk -v needle="$text" 'index($0, needle) { found=1 } END { exit !found }' "$log"; then
      echo "    FAIL ${why}  log=${log}"
      failed=1
    fi
  }

  if [[ $code -ne 0 ]]; then
    echo "    FAIL exit=${code}  log=${log}"
    failed=1
  fi
  if awk '/ERROR:|SCRIPT ERROR:/ { found=1 } END { exit !found }' "$log"; then
    echo "    FAIL runtime error found  log=${log}"
    failed=1
  fi
  expect "The Unbinding: Chapter 7 verify finished after Vane’s hail, the repel, the lost Lantern, three drift anchors, the beacon, and all companions. choice=${choice_name}" \
    "expected Chapter 7 completion message not found"
  expect "The Unbinding: Chapter 7 choice — ${choice_name}." "expected Vane choice was not made"
  expect "The Unbinding: Chapter 7 heroic repel." "the boarders were not repelled"
  expect "The Unbinding: The Lantern is gone." "Vane did not take The Lantern"
  if [[ "$hint" == "1" ]]; then
    expect "Orin offered an optional Drift hint. Mechanism progress is unchanged." "expected optional hint was not used"
  fi
  if [[ "$mode" == "handoff" ]]; then
    expect "The Unbinding: Chapter 6 verify finished after the tide marker, mirror alignment, safe crossing, and all companions." \
      "Chapter 6 milestone was not verified before handoff"
    expect "The Unbinding: Chapter 6 Tollstone heading locked." "Chapter 6 heading was not locked before handoff"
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
