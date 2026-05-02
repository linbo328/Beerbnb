#!/usr/bin/env bash
set -euo pipefail

BASE_URL="${1:-http://localhost:8080}"
DB_PASSWORD="${2:-Q2Ley4cD9R8TXjp9I2ChylvDJ03B2QFHmBcZFvbUNFEJyUnNUG0ThgIpAWV4J8eN}"

fail() {
  echo "FAIL: $1" >&2
  exit 1
}

sql_scalar() {
  local sql="$1"
  docker compose -f compose.yaml exec -T beerbnb-db \
    /opt/mssql-tools18/bin/sqlcmd \
    -S localhost -U sa -P "$DB_PASSWORD" -C -d beerbnb -h -1 -W \
    -Q "SET NOCOUNT ON; ${sql}" \
    | tr -d '\r' | sed '/^\s*$/d' | tail -n 1
}

wait_for_sql_equals() {
  local sql="$1"
  local expected="$2"
  local max_attempts="${3:-45}"
  local sleep_seconds="${4:-2}"

  local value
  for _ in $(seq 1 "$max_attempts"); do
    value="$(sql_scalar "$sql")"
    if [[ "$value" == "$expected" ]]; then
      return 0
    fi
    sleep "$sleep_seconds"
  done

  fail "Expected SQL result '${expected}', got '${value:-<empty>}' for query: ${sql}"
}

echo "Running duplicate-event idempotency harness against $BASE_URL"

RESERVATION_ID="$(uuidgen)"
LISTING_ID="$(uuidgen)"
GUEST_ID="$(uuidgen)"
CHECK_IN="2026-07-01"
CHECK_OUT="2026-07-03"
AMOUNT="220"

REQUESTED_PAYLOAD="{\"reservationId\":\"$RESERVATION_ID\",\"listingId\":\"$LISTING_ID\",\"guestId\":\"$GUEST_ID\",\"checkIn\":\"$CHECK_IN\",\"checkOut\":\"$CHECK_OUT\",\"guestCount\":2,\"amount\":$AMOUNT,\"brewSelectionRequired\":true}"

curl -sS -X POST "$BASE_URL/test/events/reservation-requested" -H 'Content-Type: application/json' -d "$REQUESTED_PAYLOAD" >/dev/null
curl -sS -X POST "$BASE_URL/test/events/reservation-requested" -H 'Content-Type: application/json' -d "$REQUESTED_PAYLOAD" >/dev/null

wait_for_sql_equals "SELECT COUNT(1) FROM availability.inventory_holds WHERE reservation_id = '${RESERVATION_ID}';" "1"
wait_for_sql_equals "SELECT COUNT(1) FROM brewery.brew_capacity_holds WHERE reservation_id = '${RESERVATION_ID}';" "1"

wait_for_sql_equals "SELECT status FROM availability.inventory_holds WHERE reservation_id = '${RESERVATION_ID}';" "Held"
wait_for_sql_equals "SELECT status FROM brewery.brew_capacity_holds WHERE reservation_id = '${RESERVATION_ID}';" "Held"

PENDING_PAYLOAD="{\"reservationId\":\"$RESERVATION_ID\",\"listingId\":\"$LISTING_ID\",\"guestId\":\"$GUEST_ID\",\"amount\":$AMOUNT}"

curl -sS -X POST "$BASE_URL/test/events/reservation-pending-payment" -H 'Content-Type: application/json' -d "$PENDING_PAYLOAD" >/dev/null
curl -sS -X POST "$BASE_URL/test/events/reservation-pending-payment" -H 'Content-Type: application/json' -d "$PENDING_PAYLOAD" >/dev/null

wait_for_sql_equals "SELECT COUNT(1) FROM payment.payment_transactions WHERE reservation_id = '${RESERVATION_ID}';" "1" 60 2
wait_for_sql_equals "SELECT status FROM payment.payment_transactions WHERE reservation_id = '${RESERVATION_ID}';" "Captured" 60 2

CANCEL_PAYLOAD="{\"reservationId\":\"$RESERVATION_ID\",\"listingId\":\"$LISTING_ID\",\"guestId\":\"$GUEST_ID\",\"reason\":\"duplicate_cancel_test\"}"

curl -sS -X POST "$BASE_URL/test/events/reservation-cancelled" -H 'Content-Type: application/json' -d "$CANCEL_PAYLOAD" >/dev/null
curl -sS -X POST "$BASE_URL/test/events/reservation-cancelled" -H 'Content-Type: application/json' -d "$CANCEL_PAYLOAD" >/dev/null

wait_for_sql_equals "SELECT status FROM availability.inventory_holds WHERE reservation_id = '${RESERVATION_ID}';" "Released" 60 2
wait_for_sql_equals "SELECT status FROM brewery.brew_capacity_holds WHERE reservation_id = '${RESERVATION_ID}';" "Released" 60 2
wait_for_sql_equals "SELECT status FROM payment.payment_transactions WHERE reservation_id = '${RESERVATION_ID}';" "Refunded" 60 2

wait_for_sql_equals "SELECT COUNT(1) FROM payment.payment_transactions WHERE reservation_id = '${RESERVATION_ID}';" "1"

echo "PASS: duplicate integration events did not create duplicate writes or invalid transitions"
echo "ReservationId: $RESERVATION_ID"
