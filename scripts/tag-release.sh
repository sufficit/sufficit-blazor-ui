#!/usr/bin/env bash
# Purpose: Tag a Sufficit.Blazor.UI release only from a main commit whose push Build is green,
#          so a release is never started from a commit that CI already rejected.
# Usage:   scripts/tag-release.sh [--wait]
#          --wait  keep polling while the Build of HEAD is still queued or running.
# Last modified: 2026-12-09
set -euo pipefail

cd "$(git rev-parse --show-toplevel)"
wait_for_build=false
[[ "${1:-}" == "--wait" ]] && wait_for_build=true

git fetch --quiet origin main
branch=$(git rev-parse --abbrev-ref HEAD)
head=$(git rev-parse HEAD)
[[ "$branch" == "main" ]] || { echo "Release from main only (current: $branch)." >&2; exit 1; }
[[ -z "$(git status --porcelain --untracked-files=no)" ]] || { echo "Working tree has changes; commit or stash first." >&2; exit 1; }
[[ "$head" == "$(git rev-parse origin/main)" ]] || { echo "HEAD is not origin/main; push or pull first." >&2; exit 1; }

while true; do
  read -r status conclusion < <(gh run list --workflow build.yml --event push --commit "$head" --limit 1 \
    --json status,conclusion --jq '.[0] | "\(.status // "missing") \(.conclusion // "none")"' || echo "missing none")
  case "$status/$conclusion" in
    completed/success) break ;;
    completed/*) echo "Build of ${head:0:7} finished as '$conclusion'; fix main before releasing." >&2; exit 1 ;;
    *)
      if $wait_for_build; then echo "Build of ${head:0:7} is $status; waiting…"; sleep 60; continue; fi
      echo "Build of ${head:0:7} is $status; rerun with --wait or try again when it is green." >&2; exit 1 ;;
  esac
done

version=$(python3 scripts/release_version.py)
git tag -a "v$version" -m "Sufficit.Blazor.UI $version" "$head"
git push --quiet origin "v$version"
echo "Tagged v$version from ${head:0:7}; the Publish workflow takes it from here."
