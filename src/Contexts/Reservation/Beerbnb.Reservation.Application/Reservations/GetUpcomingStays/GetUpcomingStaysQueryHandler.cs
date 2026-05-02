using System.Data.Common;
using Beerbnb.Common.Application.Data;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Dapper;

namespace Beerbnb.Reservation.Application.Reservations.GetUpcomingStays;

internal sealed class GetUpcomingStaysQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetUpcomingStaysQuery, IReadOnlyList<UpcomingStayResponse>>
{
    public async Task<Result<IReadOnlyList<UpcomingStayResponse>>> Handle(
        GetUpcomingStaysQuery request,
        CancellationToken cancellationToken)
    {
        await using DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();

        int limit = Math.Clamp(request.Limit ?? 20, 1, 100);
        DateOnly from = request.From ?? DateOnly.FromDateTime(DateTime.UtcNow);

        const string sql =
            """
            SELECT TOP (@Limit)
                id AS ReservationId,
                listing_id AS ListingId,
                check_in AS CheckIn,
                check_out AS CheckOut,
                guest_count AS GuestCount,
                amount AS Amount,
                status AS Status
            FROM reservations.reservations
            WHERE guest_id = @GuestId
              AND check_in >= @From
              AND status IN ('Requested', 'Holding', 'PendingPayment', 'Confirmed')
            ORDER BY check_in ASC
            """;

        List<UpcomingStayResponse> rows = (await connection.QueryAsync<UpcomingStayResponse>(
            sql,
            new
            {
                request.GuestId,
                From = from,
                Limit = limit
            })).AsList();

        return rows;
    }
}
