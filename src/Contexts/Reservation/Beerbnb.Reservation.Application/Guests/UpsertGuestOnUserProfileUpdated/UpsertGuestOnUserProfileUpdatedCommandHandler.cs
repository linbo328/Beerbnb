using System.Data.Common;
using Beerbnb.Common.Application.Data;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Dapper;

namespace Beerbnb.Reservation.Application.Guests.UpsertGuestOnUserProfileUpdated;

internal sealed class UpsertGuestOnUserProfileUpdatedCommandHandler(IDbConnectionFactory dbConnectionFactory)
    : ICommandHandler<UpsertGuestOnUserProfileUpdatedCommand>
{
    public async Task<Result> Handle(UpsertGuestOnUserProfileUpdatedCommand request, CancellationToken cancellationToken)
    {
        await using DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();

        const string sql =
            """
            UPDATE reservations.guests
            SET first_name = @FirstName,
                last_name = @LastName,
                updated_on_utc = @NowUtc
            WHERE id = @GuestId;
            """;

        await connection.ExecuteAsync(
            new CommandDefinition(
                sql,
                new
                {
                    request.GuestId,
                    request.FirstName,
                    request.LastName,
                    NowUtc = DateTime.UtcNow
                },
                cancellationToken: cancellationToken));

        return Result.Success();
    }
}
