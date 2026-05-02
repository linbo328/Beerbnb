using System.Data.Common;
using Beerbnb.Common.Application.Data;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Dapper;

namespace Beerbnb.Reservation.Application.Reservations.GetGuestReservations;

internal sealed class GetGuestReservationsQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetGuestReservationsQuery, IReadOnlyList<GuestReservationResponse>>
{
    public async Task<Result<IReadOnlyList<GuestReservationResponse>>> Handle(
        GetGuestReservationsQuery request,
        CancellationToken cancellationToken)
    {
        await using DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();

        int limit = Math.Clamp(request.Limit ?? 50, 1, 200);

        const string sql =
            """
            SELECT TOP (@Limit)
                id AS Id,
                listing_id AS ListingId,
                guest_id AS GuestId,
                check_in AS CheckIn,
                check_out AS CheckOut,
                guest_count AS GuestCount,
                amount AS Amount,
                status AS Status,
                brew_selection_required AS BrewSelectionRequired,
                created_on_utc AS CreatedOnUtc,
                updated_on_utc AS UpdatedOnUtc
            FROM reservations.reservations
            WHERE guest_id = @GuestId
              AND (@Status IS NULL OR status = @Status)
              AND (@From IS NULL OR check_in >= @From)
              AND (@To IS NULL OR check_out <= @To)
            ORDER BY created_on_utc DESC
            """;

        List<GuestReservationResponse> rows = (await connection.QueryAsync<GuestReservationResponse>(
            sql,
            new
            {
                request.GuestId,
                request.Status,
                request.From,
                request.To,
                Limit = limit
            })).AsList();

        return rows;
    }
}
