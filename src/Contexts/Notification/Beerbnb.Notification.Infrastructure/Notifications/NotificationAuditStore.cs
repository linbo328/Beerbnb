using Beerbnb.Notification.Application.Abstractions.Notifications;
using Beerbnb.Notification.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.Notification.Infrastructure.Notifications;

internal sealed class NotificationAuditStore(NotificationDbContext dbContext) : INotificationAuditStore
{
    public async Task RecordAsync(
        Guid integrationEventId,
        Guid reservationId,
        string notificationType,
        string details,
        CancellationToken cancellationToken = default)
    {
        bool exists = await dbContext.NotificationAuditRecords
            .AnyAsync(x => x.IntegrationEventId == integrationEventId, cancellationToken);

        if (exists)
        {
            return;
        }

        dbContext.NotificationAuditRecords.Add(new NotificationAuditRecord
        {
            Id = Guid.NewGuid(),
            IntegrationEventId = integrationEventId,
            ReservationId = reservationId,
            NotificationType = notificationType,
            Details = details,
            CreatedOnUtc = DateTime.UtcNow
        });

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
