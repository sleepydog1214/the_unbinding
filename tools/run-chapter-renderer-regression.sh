#!/usr/bin/env bash
# Check Chapter 2 and Chapter 3 with the real renderer, including companion joins.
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

TIMEOUT_BIN="$(command -v timeout || true)"
if [[ -z "$TIMEOUT_BIN" ]]; then
  echo "timeout was not found. Install coreutils or run the checks manually." >&2
  exit 1
fi

STARTUP_FRAMES="${UNBINDING_RENDERER_STARTUP_FRAMES:-300}"
VERIFY_TIMEOUT="${UNBINDING_RENDERER_VERIFY_TIMEOUT:-60}"
OUTER_TIMEOUT="${UNBINDING_RENDERER_OUTER_TIMEOUT:-$((VERIFY_TIMEOUT + 30))}"
LOG_DIR="${UNBINDING_RENDERER_LOG_DIR:-$ROOT/build/renderer-regression-logs}"
mkdir -p "$LOG_DIR"

run_case() {
  local name="$1"
  local scene="$2"
  local expected="$3"
  shift 3

  local -a env_args=()
  while [[ $# -gt 0 && "$1" != "--" ]]; do
    env_args+=("$1")
    shift
  done
  if [[ $# -gt 0 ]]; then
    shift
  fi
  local -a godot_args=("$@")
  if [[ ${#godot_args[@]} -eq 0 ]]; then
    godot_args=("--quit-after" "6000")
  fi

  local log="$LOG_DIR/${name}.log"
  local code=0
  local failed=0
  echo "==> $name"

  set +e
  if [[ ${#env_args[@]} -eq 0 ]]; then
    "$TIMEOUT_BIN" --kill-after=10s "${OUTER_TIMEOUT}s" \
      "$GODOT_BIN" --path "$ROOT" "$scene" "${godot_args[@]}" \
      >"$log" 2>&1
  else
    "$TIMEOUT_BIN" --kill-after=10s "${OUTER_TIMEOUT}s" \
      env "${env_args[@]}" \
        "$GODOT_BIN" --path "$ROOT" "$scene" "${godot_args[@]}" \
        >"$log" 2>&1
  fi
  code=$?
  set -e

  if [[ $code -ne 0 ]]; then
    echo "    FAIL exit=${code}  log=${log}"
    failed=1
  fi
  if awk '/ERROR:|Parameter "material" is null/ { found=1 } END { exit !found }' "$log"; then
    echo "    FAIL renderer error found  log=${log}"
    failed=1
  fi
  if ! awk -v expected="$expected" 'index($0, expected) { found=1 } END { exit !found }' "$log"; then
    echo "    FAIL expected completion message not found  log=${log}"
    failed=1
  fi

  if [[ $failed -ne 0 ]]; then
    echo "    ---- last log lines ----"
    tail -n 40 "$log" | sed 's/^/    /'
    echo "    ------------------------"
    return 1
  fi

  echo "    PASS"
}

echo "The Unbinding Chapter 2 and 3 renderer regression"
echo "Godot: $GODOT_BIN"
echo "Renderer: graphical (not headless)"
echo "Logs: $LOG_DIR"
echo

run_case \
  "ch2-startup" \
  "res://scenes/chapter_02/sunken_library_greybox.tscn" \
  "The Unbinding: Chapter 2 begins on the Sunken Library arrival dock." \
  -- "--quit-after" "$STARTUP_FRAMES"
run_case \
  "ch2-companion-join" \
  "res://scenes/chapter_02/sunken_library_greybox.tscn" \
  "The Unbinding: Chapter 2 verify finished after Orin, the lenses, and the join." \
  "UNBINDING_VERIFY_CH2=1" \
  "UNBINDING_VERIFY_CH2_CHOICE=1" \
  "UNBINDING_VERIFY_CH2_HINT=0" \
  "UNBINDING_VERIFY_TIMEOUT=$VERIFY_TIMEOUT" \
  --
run_case \
  "ch3-startup" \
  "res://scenes/chapter_03/twilight_bazaar_greybox.tscn" \
  "The Unbinding: Chapter 3 begins on the Twilight Bazaar arrival dock." \
  -- "--quit-after" "$STARTUP_FRAMES"
run_case \
  "ch3-companion-join" \
  "res://scenes/chapter_03/twilight_bazaar_greybox.tscn" \
  "The Unbinding: Chapter 3 verify finished after Vesper, the vault, and the join." \
  "UNBINDING_VERIFY_CH3=1" \
  "UNBINDING_VERIFY_CH3_CHOICE=1" \
  "UNBINDING_VERIFY_CH3_HINT=0" \
  "UNBINDING_VERIFY_TIMEOUT=$VERIFY_TIMEOUT" \
  --

echo
echo "Renderer regression passed: 4 cases"