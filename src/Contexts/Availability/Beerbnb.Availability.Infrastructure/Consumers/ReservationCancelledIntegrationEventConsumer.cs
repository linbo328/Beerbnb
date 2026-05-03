using Beerbnb.Availability.Infrastructure.Database;
using Beerbnb.Availability.Infrastructure.InventoryHolds;
using Beerbnb.Common.Application.EventBus;
using Beerbnb.Reservation.Integration;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.Availability.Infrastructure.Consumers;

internal sealed class ReservationCancelledIntegrationEventConsumer(
    AvailabilityDbContext dbContext)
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

        hold.Release();

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
