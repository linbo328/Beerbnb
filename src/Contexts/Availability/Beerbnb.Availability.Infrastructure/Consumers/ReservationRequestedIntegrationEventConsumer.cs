using Beerbnb.Common.Application.EventBus;
using Beerbnb.Availability.Infrastructure.Database;
using Beerbnb.Availability.Infrastructure.InventoryHolds;
using Beerbnb.Reservation.Integration;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.Availability.Infrastructure.Consumers;

internal sealed class ReservationRequestedIntegrationEventConsumer(
    AvailabilityDbContext dbContext,
    IEventBus eventBus)
    : IConsumer<ReservationRequestedIntegrationEvent>
{
    public async Task Consume(ConsumeContext<ReservationRequestedIntegrationEvent> context)
    {
        ReservationRequestedIntegrationEvent message = context.Message;

        bool alreadyHandled = await dbContext.InventoryHolds
            .AnyAsync(x => x.ReservationId == message.ReservationId, context.CancellationToken);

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

            await dbContext.SaveChangesAsync(context.CancellationToken);

            await eventBus.PublishAsync(
                new InventoryRejectedIntegrationEvent(
                    Guid.NewGuid(),
                    DateTime.UtcNow,
                    message.ReservationId,
                    "inventory_unavailable"),
                context.CancellationToken);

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
        await dbContext.SaveChangesAsync(context.CancellationToken);

        await eventBus.PublishAsync(
            new InventoryHeldIntegrationEvent(
                Guid.NewGuid(),
                DateTime.UtcNow,
                message.ReservationId,
                hold.Id),
            context.CancellationToken);
    }
}
