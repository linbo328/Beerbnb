using Beerbnb.Availability.Infrastructure.Database;
using Beerbnb.Availability.Infrastructure.InventoryHolds;
using Beerbnb.Common.Application.EventBus;
using Beerbnb.Availability.Infrastructure.Outbox;
using Beerbnb.Reservation.Integration;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.Availability.Infrastructure.Consumers;

internal sealed class ReservationCancelledIntegrationEventConsumer(
    AvailabilityDbContext dbContext,
    IIntegrationEventOutbox outbox)
    : IntegrationEventHandler<ReservationCancelledIntegrationEvent>
{
    public override async Task Handle(
        ReservationCancelledIntegrationEvent message,
        CancellationToken cancellationToken = default)
    {
        InventoryHold? hold = await dbContext.InventoryHolds
            .SingleOrDefaultAsync(x => x.ReservationId == message.ReservationId, cancellationToken);

        if (hold is null || hold.Status == InventoryHoldStatus.Released)
        {
            return;
        }

        hold.Status = InventoryHoldStatus.Released;
        hold.UpdatedOnUtc = DateTime.UtcNow;

        outbox.Add(
            new InventoryReleasedIntegrationEvent(
                Guid.NewGuid(),
                DateTime.UtcNow,
                message.ReservationId,
                hold.Id));

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
