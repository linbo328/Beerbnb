#!/usr/bin/env bash
set -euo pipefail

BASE_URL="${1:-http://localhost:8080}"
DB_PASSWORD="${2:-Q2Ley4cD9R8TXjp9I2ChylvDJ03B2QFHmBcZFvbUNFEJyUnNUG0ThgIpAWV4J8eN}"

fail() {
  echo "FAIL: $1" >&2
  exit 1
}

extract_field() {
  local json="$1"
  local field="$2"
  echo "$json" | sed -n "s/.*\"$field\":\"\\([^\"]*\\)\".*/\\1/p"
}

wait_for_status() {
  local reservation_id="$1"
  local expected="$2"
  local max_attempts="${3:-40}"
  local sleep_seconds="${4:-2}"

  local body
  for _ in $(seq 1 "$max_attempts"); do
    body="$(curl -sS "$BASE_URL/reservations/$reservation_id")"
    local status
    status="$(extract_field "$body" "status")"
    if [[ "$status" == "$expected" ]]; then
      echo "$body"
      return 0
    fi
    sleep "$sleep_seconds"
  done

  fail "Reservation $reservation_id did not reach status $expected. Last payload: $body"
}

query_hold_status() {
  local schema="$1"
  local table="$2"
  local reservation_id="$3"

  docker compose -f compose.yaml exec -T beerbnb-db \
    /opt/mssql-tools18/bin/sqlcmd \
    -S localhost -U sa -P "$DB_PASSWORD" -C -d beerbnb -h -1 -W \
    -Q "SET NOCOUNT ON; SELECT status FROM ${schema}.${table} WHERE reservation_id = '${reservation_id}';" \
    | tr -d '\r' | sed '/^\s*$/d' | tail -n 1
}

wait_for_hold_status() {
  local schema="$1"
  local table="$2"
  local reservation_id="$3"
  local expected="$4"
  local max_attempts="${5:-40}"
  local sleep_seconds="${6:-2}"

  local value
  for _ in $(seq 1 "$max_attempts"); do
    value="$(query_hold_status "$schema" "$table" "$reservation_id")"
    if [[ "$value" == "$expected" ]]; then
      return 0
    fi
    sleep "$sleep_seconds"
  done

  fail "Expected ${schema}.${table} status ${expected} for reservation ${reservation_id}, got '${value:-<empty>}'"
}

wait_for_holds_created() {
  local reservation_id="$1"
  wait_for_hold_status "availability" "inventory_holds" "$reservation_id" "Held" 45 2
  wait_for_hold_status "brewery" "brew_capacity_holds" "$reservation_id" "Held" 45 2
}

notification_count() {
  local reservation_id="$1"
  local notification_type="$2"

  docker compose -f compose.yaml exec -T beerbnb-db \
    /opt/mssql-tools18/bin/sqlcmd \
    -S localhost -U sa -P "$DB_PASSWORD" -C -d beerbnb -h -1 -W \
    -Q "SET NOCOUNT ON; SELECT COUNT(1) FROM notification.notifications WHERE reservation_id = '${reservation_id}' AND notification_type = '${notification_type}';" \
    | tr -d '\r' | sed '/^\s*$/d' | tail -n 1
}

wait_for_notification() {
  local reservation_id="$1"
  local notification_type="$2"
  local max_attempts="${3:-40}"
  local sleep_seconds="${4:-2}"

  local count
  for _ in $(seq 1 "$max_attempts"); do
    count="$(notification_count "$reservation_id" "$notification_type")"
    if [[ -n "$count" && "$count" -ge 1 ]]; then
      return 0
    fi
    sleep "$sleep_seconds"
  done

  fail "Expected notification type ${notification_type} for reservation ${reservation_id}"
}

echo "Running reservation expiry harness against $BASE_URL"

LISTING_ID="$(uuidgen)"
GUEST_ID="$(uuidgen)"

RES_ID="$(curl -sS -X POST "$BASE_URL/reservations" \
  -H 'Content-Type: application/json' \
  -d "{\"listingId\":\"$LISTING_ID\",\"guestId\":\"$GUEST_ID\",\"checkIn\":\"2026-06-10\",\"checkOut\":\"2026-06-12\",\"guestCount\":2,\"amount\":220,\"brewSelectionRequired\":true}" | tr -d '"')"

[[ -n "$RES_ID" ]] || fail "Failed to create reservation"
echo "Created reservation: $RES_ID"

wait_for_holds_created "$RES_ID"
echo "Hold rows created in Availability and Brewery"

EXPIRE_RESPONSE="$(mktemp)"
EXPIRE_CODE="$(curl -sS -o "$EXPIRE_RESPONSE" -w "%{http_code}" -X POST "$BASE_URL/test/reservations/$RES_ID/expire" \
  -H 'Content-Type: application/json' \
  -d '{"reason":"integration_expiry_test"}')"

if [[ "$EXPIRE_CODE" != "202" ]]; then
  BODY="$(cat "$EXPIRE_RESPONSE")"
  rm -f "$EXPIRE_RESPONSE"
  fail "Expire endpoint returned HTTP $EXPIRE_CODE. Body: ${BODY:-<empty>}"
fi
rm -f "$EXPIRE_RESPONSE"

FINAL_BODY="$(wait_for_status "$RES_ID" "Expired" 45 2)"
echo "Reached Expired"

wait_for_hold_status "availability" "inventory_holds" "$RES_ID" "Released" 45 2
wait_for_hold_status "brewery" "brew_capacity_holds" "$RES_ID" "Released" 45 2
wait_for_notification "$RES_ID" "ReservationExpired" 45 2

echo "PASS: reservation expired and compensation releases completed"
echo "$FINAL_BODY"
