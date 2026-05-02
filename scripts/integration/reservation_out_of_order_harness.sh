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

extract_number_field() {
  local json="$1"
  local field="$2"
  echo "$json" | sed -n "s/.*\"$field\":\\([0-9.]*\\).*/\\1/p"
}

wait_for_status() {
  local reservation_id="$1"
  local expected="$2"
  local max_attempts="${3:-30}"
  local sleep_seconds="${4:-3}"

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

  fail "Reservation $reservation_id did not reach status $expected"
}

wait_for_refunded_amount() {
  local reservation_id="$1"
  local max_attempts="${2:-30}"
  local sleep_seconds="${3:-3}"

  local body
  for _ in $(seq 1 "$max_attempts"); do
    body="$(curl -sS "$BASE_URL/reservations/$reservation_id")"
    local refunded_amount
    refunded_amount="$(extract_number_field "$body" "refundedAmount")"
    if [[ -n "$refunded_amount" && "$refunded_amount" != "0" && "$refunded_amount" != "0.0" && "$refunded_amount" != "0.00" ]]; then
      echo "$body"
      return 0
    fi
    sleep "$sleep_seconds"
  done

  fail "Reservation $reservation_id did not report refundedAmount > 0"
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

echo "Running out-of-order reservation harness against $BASE_URL"

LISTING_ID="$(uuidgen)"
GUEST_ID="$(uuidgen)"

RES_ID="$(curl -sS -X POST "$BASE_URL/reservations" \
  -H 'Content-Type: application/json' \
  -d "{\"listingId\":\"$LISTING_ID\",\"guestId\":\"$GUEST_ID\",\"checkIn\":\"2026-06-05\",\"checkOut\":\"2026-06-07\",\"guestCount\":2,\"amount\":220,\"brewSelectionRequired\":true}" | tr -d '"')"

[[ -n "$RES_ID" ]] || fail "Failed to create reservation"
echo "Created reservation: $RES_ID"

CONFIRMED_BODY="$(wait_for_status "$RES_ID" "Confirmed" 40 3)"
echo "Reached Confirmed"

curl -sS -X POST "$BASE_URL/reservations/$RES_ID/cancel" \
  -H 'Content-Type: application/json' \
  -d '{"reason":"guest_requested"}' >/dev/null

CANCELLED_BODY="$(wait_for_status "$RES_ID" "Cancelled" 30 3)"
echo "Reached Cancelled"

curl -sS -X POST "$BASE_URL/test/events/payment-captured" \
  -H 'Content-Type: application/json' \
  -d "{\"reservationId\":\"$RES_ID\",\"capturedAmount\":220}" >/dev/null

curl -sS -X POST "$BASE_URL/test/events/inventory-held" \
  -H 'Content-Type: application/json' \
  -d "{\"reservationId\":\"$RES_ID\"}" >/dev/null

FINAL_BODY="$(wait_for_refunded_amount "$RES_ID" 40 3)"
FINAL_STATUS="$(extract_field "$FINAL_BODY" "status")"
[[ "$FINAL_STATUS" == "Cancelled" ]] || fail "Expected status Cancelled after late events, got $FINAL_STATUS"

wait_for_notification "$RES_ID" "RefundIssued" 45 2

echo "PASS: out-of-order events were ignored safely"
echo "$FINAL_BODY"
