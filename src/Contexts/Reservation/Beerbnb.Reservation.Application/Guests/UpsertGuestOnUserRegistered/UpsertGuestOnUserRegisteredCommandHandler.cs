using System.Data.Common;
using Beerbnb.Common.Application.Data;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Dapper;

namespace Beerbnb.Reservation.Application.Guests.UpsertGuestOnUserRegistered;

internal sealed class UpsertGuestOnUserRegisteredCommandHandler(IDbConnectionFactory dbConnectionFactory)
    : ICommandHandler<UpsertGuestOnUserRegisteredCommand>
{
    public async Task<Result> Handle(UpsertGuestOnUserRegisteredCommand request, CancellationToken cancellationToken)
    {
        await using DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();

        const string sql =
            """
            MERGE reservations.guests AS target
            USING (SELECT @GuestId AS id) AS source
            ON target.id = source.id
            WHEN MATCHED THEN
                UPDATE SET
                    email = @Email,
                    first_name = @FirstName,
                    last_name = @LastName,
                    is_active = 1,
                    updated_on_utc = @NowUtc
            WHEN NOT MATCHED THEN
                INSERT (id, email, first_name, last_name, is_active, created_on_utc, updated_on_utc)
                VALUES (@GuestId, @Email, @FirstName, @LastName, 1, @NowUtc, @NowUtc);
            """;

        DateTime nowUtc = DateTime.UtcNow;

        await connection.ExecuteAsync(
            new CommandDefinition(
                sql,
                new
                {
                    request.GuestId,
                    request.Email,
                    request.FirstName,
                    request.LastName,
                    NowUtc = nowUtc
                },
                cancellationToken: cancellationToken));

        return Result.Success();
    }
}
