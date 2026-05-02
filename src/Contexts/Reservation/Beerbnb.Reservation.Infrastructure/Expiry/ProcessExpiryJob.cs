using System.Data;
using System.Data.Common;
using Beerbnb.Common.Application.Clock;
using Beerbnb.Common.Application.Data;
using Beerbnb.Reservation.Application.Reservations.ExpireReservation;
using Dapper;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Quartz;

namespace Beerbnb.Reservation.Infrastructure.Expiry;

[DisallowConcurrentExecution]
internal sealed class ProcessExpiryJob(
    IDbConnectionFactory dbConnectionFactory,
    IDateTimeProvider dateTimeProvider,
    IOptions<ExpiryOptions> options,
    IServiceScopeFactory scopeFactory,
    ILogger<ProcessExpiryJob> logger) : IJob
{
    private const string ModuleName = "Reservation";

    public async Task Execute(IJobExecutionContext context)
    {
        DateTime threshold = dateTimeProvider.UtcNow.AddSeconds(-options.Value.PendingTimeoutInSeconds);

        await using DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();
        await using DbTransaction transaction = await connection.BeginTransactionAsync();

        const string sql =
            """
            SELECT TOP (@BatchSize) id
            FROM reservations.reservations WITH (UPDLOCK, READPAST, ROWLOCK)
            WHERE status IN ('Requested', 'Holding', 'PendingPayment')
              AND updated_on_utc < @Threshold
            ORDER BY updated_on_utc
            """;

        IReadOnlyList<Guid> ids = (await connection.QueryAsync<Guid>(
            sql,
            new { BatchSize = options.Value.BatchSize, Threshold = threshold },
            transaction: transaction)).AsList();

        await transaction.CommitAsync();

        if (ids.Count == 0)
        {
            return;
        }

        logger.LogInformation("{Module} - Expiring {Count} stale reservations", ModuleName, ids.Count);

        using IServiceScope scope = scopeFactory.CreateScope();
        ISender sender = scope.ServiceProvider.GetRequiredService<ISender>();

        foreach (Guid id in ids)
        {
            await sender.Send(new ExpireReservationCommand(id, "pending_timeout"), context.CancellationToken);
        }
    }
}
