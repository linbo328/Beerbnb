using Beerbnb.Common.Infrastructure.Inbox;
using Beerbnb.Notification.Infrastructure.Notifications;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.Notification.Infrastructure.Database;

public sealed class NotificationDbContext(DbContextOptions<NotificationDbContext> options) : DbContext(options)
{
    internal DbSet<NotificationAuditRecord> NotificationAuditRecords => Set<NotificationAuditRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.Notification);

        modelBuilder.ApplyConfiguration(new InboxMessageConfiguration());
        modelBuilder.ApplyConfiguration(new InboxMessageConsumerConfiguration());
        modelBuilder.ApplyConfiguration(new NotificationAuditRecordConfiguration());
    }
}
