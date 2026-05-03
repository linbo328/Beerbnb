using Beerbnb.Common.Application.EventBus;
using Beerbnb.Availability.Infrastructure.Database;
using Beerbnb.Availability.Infrastructure.InventoryHolds;
using Beerbnb.Availability.Infrastructure.Outbox;
using Beerbnb.Reservation.Integration;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.Availability.Infrastructure.Consumers;

internal sealed class ReservationRequestedIntegrationEventConsumer(
    AvailabilityDbContext dbContext,
    IIntegrationEventOutbox outbox)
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
            dbContext.InventoryHolds.Add(new InventoryHold
            {
                Id = Guid.NewGuid(),
                ReservationId = message.ReservationId,
                ListingId = message.ListingId,
                CheckIn = message.CheckIn,
                CheckOut = message.CheckOut,
                GuestCount = message.GuestCount,
                Status = InventoryHoldStatus.Rejected,
                RejectReason = "inventory_unavailable",
                CreatedOnUtc = DateTime.UtcNow,
                UpdatedOnUtc = DateTime.UtcNow
            });

            outbox.Add(
                new InventoryRejectedIntegrationEvent(
                    Guid.NewGuid(),
                    DateTime.UtcNow,
                    message.ReservationId,
                    "inventory_unavailable"));

            await dbContext.SaveChangesAsync(cancellationToken);

            return;
        }

        var hold = new InventoryHold
        {
            Id = Guid.NewGuid(),
            ReservationId = message.ReservationId,
            ListingId = message.ListingId,
            CheckIn = message.CheckIn,
            CheckOut = message.CheckOut,
            GuestCount = message.GuestCount,
            Status = InventoryHoldStatus.Held,
            CreatedOnUtc = DateTime.UtcNow,
            UpdatedOnUtc = DateTime.UtcNow
        };

        dbContext.InventoryHolds.Add(hold);
        outbox.Add(
            new InventoryHeldIntegrationEvent(
                Guid.NewGuid(),
                DateTime.UtcNow,
                message.ReservationId,
                hold.Id));

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
