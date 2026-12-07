#!/usr/bin/env bash
set -u

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$ROOT" || exit 1

echo "============================================================"
echo " AI PROJECT MEMORY — HOT CONTEXT"
echo "============================================================"

echo
echo_file() {
  local title="$1"
  local file="$2"
  echo
  echo "--- $title ---"
  if [ -f "$file" ]; then
    cat "$file"
  else
    echo "Missing: $file"
  fi
}

echo_file "STATE" ".ai/STATE.md"
echo_file "TASK" ".ai/TASK.md"

echo
if git rev-parse --is-inside-work-tree >/dev/null 2>&1; then
  echo "--- GIT STATUS ---"
  git status --short
  echo
  echo "--- RECENT COMMITS ---"
  git log --oneline -8 2>/dev/null || true
else
  echo "--- GIT ---"
  echo "Not a Git repository."
fi
