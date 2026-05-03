using Beerbnb.Common.Application.EventBus;
using Beerbnb.Availability.Infrastructure.Database;
using Beerbnb.Availability.Infrastructure.InventoryHolds;
using Beerbnb.Reservation.Integration;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.Availability.Infrastructure.Consumers;

internal sealed class ReservationRequestedIntegrationEventConsumer(
    AvailabilityDbContext dbContext)
    : IntegrationEventHandler<ReservationRequestedIntegrationEvent>
{
    public override async Task Handle(
        ReservationRequestedIntegrationEvent message,
        CancellationToken cancellationToken = default)
    {
        bool alreadyHandled = await dbContext.InventoryHolds
            .AnyAsync(x => x.ReservationId == message.ReservationId, cancellationToken);

        if (alreadyHandled)
        {
            return;
        }

        if (message.GuestCount > 10)
        {
            dbContext.InventoryHolds.Add(InventoryHold.CreateRejected(
                message.ReservationId,
                message.ListingId,
                message.CheckIn,
                message.CheckOut,
                message.GuestCount,
                "inventory_unavailable"));

            await dbContext.SaveChangesAsync(cancellationToken);

            return;
        }

        dbContext.InventoryHolds.Add(InventoryHold.CreateHeld(
            message.ReservationId,
            message.ListingId,
            message.CheckIn,
            message.CheckOut,
            message.GuestCount));

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
