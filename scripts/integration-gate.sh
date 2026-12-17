#!/usr/bin/env bash
# W1-BE-05 Integration gate.
# Run from the repository root (Git Bash on Windows, or any Linux/macOS shell):
#   ./scripts/integration-gate.sh
# Exit code 0 = gate passed, 1 = at least one check failed.

set -u

BASE_URL="http://localhost:5080"
API_PROJECT="backend/app/ACID.API"
SOLUTION="backend/ACID.Backend.slnx"
EXAMPLES="contracts/v1/examples"
LOG_FILE="$(mktemp)"

passed=0
failed=0
API_PID=""

ok()   { echo "  PASS  $1"; passed=$((passed + 1)); }
fail() { echo "  FAIL  $1"; failed=$((failed + 1)); }

cleanup() {
  if [ -n "$API_PID" ]; then
    kill "$API_PID" 2>/dev/null
    wait "$API_PID" 2>/dev/null
  fi
}
trap cleanup EXIT

# expect <name> <expected status> <method> <path> [json file]
expect() {
  local name="$1" expected="$2" method="$3" path="$4" body="${5:-}"
  local status
  if [ -n "$body" ]; then
    status=$(curl -s -o /dev/null -w "%{http_code}" -X "$method" "$BASE_URL$path" \
      -H "Content-Type: application/json" --data "@$body")
  else
    status=$(curl -s -o /dev/null -w "%{http_code}" -X "$method" "$BASE_URL$path")
  fi
  if [ "$status" = "$expected" ]; then ok "$name ($status)"; else fail "$name (expected $expected, got $status)"; fi
}

# expect_json <name> <expected status> <path> <json body string>
expect_json() {
  local name="$1" expected="$2" path="$3" body="$4"
  local status
  status=$(curl -s -o /dev/null -w "%{http_code}" -X POST "$BASE_URL$path" \
    -H "Content-Type: application/json" --data "$body")
  if [ "$status" = "$expected" ]; then ok "$name ($status)"; else fail "$name (expected $expected, got $status)"; fi
}

echo "== 1. Prerequisites"
command -v dotnet >/dev/null && ok "dotnet found ($(dotnet --version))" || { fail "dotnet not found"; exit 1; }
command -v curl   >/dev/null && ok "curl found" || { fail "curl not found"; exit 1; }

echo "== 2. Contract examples"
if command -v check-jsonschema >/dev/null; then
  for schema in contracts/v1/*.schema.json; do
    contract=$(basename "$schema" .schema.json)
    for f in "$EXAMPLES/$contract"/valid/*.json; do
      [ -e "$f" ] || continue
      check-jsonschema --schemafile "$schema" "$f" >/dev/null 2>&1 \
        && ok "valid   $contract/$(basename "$f")" || fail "valid   $contract/$(basename "$f") was rejected"
    done
    for f in "$EXAMPLES/$contract"/invalid/*.json; do
      [ -e "$f" ] || continue
      check-jsonschema --schemafile "$schema" "$f" >/dev/null 2>&1 \
        && fail "invalid $contract/$(basename "$f") was accepted" || ok "invalid $contract/$(basename "$f")"
    done
  done
else
  echo "  SKIP  check-jsonschema not installed (pip install check-jsonschema)"
fi

echo "== 3. Build"
if dotnet build "$SOLUTION" -nologo -v quiet >"$LOG_FILE" 2>&1; then
  ok "dotnet build"
else
  fail "dotnet build (see output below)"; cat "$LOG_FILE"; exit 1
fi

echo "== 4. Start API"
# --no-launch-profile: ignore any local launchSettings.json, so the port comes from appsettings.json.
dotnet run --project "$API_PROJECT" --no-build --no-launch-profile >"$LOG_FILE" 2>&1 &
API_PID=$!

for _ in $(seq 1 30); do
  curl -s -o /dev/null "$BASE_URL/health" && break
  sleep 1
done
expect "GET /health" 200 GET /health
if [ "$failed" -gt 0 ]; then echo "API did not start:"; cat "$LOG_FILE"; exit 1; fi

echo "== 5. Events"
expect "POST valid event"              201 POST /api/v1/events "$EXAMPLES/event/valid/connection.json"
expect "POST same event (replay)"      200 POST /api/v1/events "$EXAMPLES/event/valid/connection.json"
expect "POST ICMP event"               201 POST /api/v1/events "$EXAMPLES/event/valid/icmp.json"
expect "POST invalid event (port)"     400 POST /api/v1/events "$EXAMPLES/event/invalid/port-out-of-range.json"
expect "POST invalid event (no id)"    400 POST /api/v1/events "$EXAMPLES/event/invalid/missing-event-id.json"
expect "GET stored event"              200 GET  /api/v1/events/evt_3f2a9c1d7b4e8f60a1c2d3e4f5a6b7c8
expect "GET unknown event"             404 GET  /api/v1/events/evt_00000000000000000000000000000000

echo "== 6. Detections"
expect "POST detection, evidence missing" 404 POST /api/v1/detections "$EXAMPLES/detection/valid/ssh-bruteforce.json"
expect "POST evidence event"              201 POST /api/v1/events     "$EXAMPLES/event/valid/ssh-auth.json"
expect "POST detection"                   201 POST /api/v1/detections "$EXAMPLES/detection/valid/ssh-bruteforce.json"
expect "POST same detection (replay)"     200 POST /api/v1/detections "$EXAMPLES/detection/valid/ssh-bruteforce.json"
expect "POST invalid detection"           400 POST /api/v1/detections "$EXAMPLES/detection/invalid/unknown-type.json"

echo "== 7. Incidents"
expect "GET incidents"          200 GET /api/v1/incidents
expect "GET incident"           200 GET /api/v1/incidents/inc_1a2b3c4d5e6f708192a3b4c5d6e7f809
expect "GET incident evidence"  200 GET /api/v1/incidents/inc_1a2b3c4d5e6f708192a3b4c5d6e7f809/evidence
expect "GET incident timeline"  200 GET /api/v1/incidents/inc_1a2b3c4d5e6f708192a3b4c5d6e7f809/timeline
expect "GET unknown incident"   404 GET /api/v1/incidents/inc_00000000000000000000000000000000

echo "== 8. Mappings"
expect "POST valid mapping"     200 POST /api/v1/mappings/validate "$EXAMPLES/mapping/valid/port-scan.json"
expect "POST invalid mapping"   400 POST /api/v1/mappings/validate "$EXAMPLES/mapping/invalid/unknown-technique.json"

echo "== 9. Enrichment"
expect_json "POST enrich hit"      200 /api/v1/enrich '{"indicator":"10.10.10.20","indicator_type":"ipv4","incident_id":null}'
expect_json "POST enrich offline"  200 /api/v1/enrich '{"indicator":"192.0.2.99","indicator_type":"ipv4","incident_id":null}'
expect_json "POST enrich no-hit"   200 /api/v1/enrich '{"indicator":"8.8.8.8","indicator_type":"ipv4","incident_id":null}'
expect_json "POST enrich bad IP"   400 /api/v1/enrich '{"indicator":"not-an-ip","indicator_type":"ipv4","incident_id":null}'

echo
echo "== Result: $passed passed, $failed failed"
[ "$failed" -eq 0 ] && echo "GATE PASSED" || echo "GATE FAILED"
[ "$failed" -eq 0 ]
