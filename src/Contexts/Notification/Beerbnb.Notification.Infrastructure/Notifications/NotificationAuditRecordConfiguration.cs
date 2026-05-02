using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Beerbnb.Notification.Infrastructure.Notifications;

internal sealed class NotificationAuditRecordConfiguration : IEntityTypeConfiguration<NotificationAuditRecord>
{
    public void Configure(EntityTypeBuilder<NotificationAuditRecord> builder)
    {
        builder.ToTable("notifications");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.NotificationType)
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(x => x.Details)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(x => x.CreatedOnUtc).IsRequired();

        builder.HasIndex(x => new { x.ReservationId, x.NotificationType });
        builder.HasIndex(x => x.IntegrationEventId).IsUnique();
    }
}
