#!/usr/bin/env sh

YEAR=${2:-$(date "+%Y")}
DAY=${1:-$(date "+%-d")}

SESSION_FILE="$(dirname "$0")/.aoc-session"

if [ -f "$SESSION_FILE" ]; then
  AOC_SESSION=$(tr -d '[:space:]' < "$SESSION_FILE")
fi

if [ -z "$AOC_SESSION" ]; then
  echo "Missing session token: put it in $SESSION_FILE" >&2
  exit 1
fi

curl --fail --header "Cookie: session=$AOC_SESSION" \
  --output "./$YEAR/input/day$DAY.txt" \
  "https://adventofcode.com/$YEAR/day/$DAY/input"
