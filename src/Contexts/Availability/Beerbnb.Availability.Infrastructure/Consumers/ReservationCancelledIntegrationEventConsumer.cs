using Beerbnb.Availability.Infrastructure.Database;
using Beerbnb.Availability.Infrastructure.InventoryHolds;
using Beerbnb.Common.Application.EventBus;
using Beerbnb.Reservation.Integration;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.Availability.Infrastructure.Consumers;

internal sealed class ReservationCancelledIntegrationEventConsumer(
    AvailabilityDbContext dbContext,
    IEventBus eventBus)
    : IConsumer<ReservationCancelledIntegrationEvent>
{
    public async Task Consume(ConsumeContext<ReservationCancelledIntegrationEvent> context)
    {
        ReservationCancelledIntegrationEvent message = context.Message;

        InventoryHold? hold = await dbContext.InventoryHolds
            .SingleOrDefaultAsync(x => x.ReservationId == message.ReservationId, context.CancellationToken);

        if (hold is null || hold.Status == InventoryHoldStatus.Released)
        {
            return;
        }

        hold.Status = InventoryHoldStatus.Released;
        hold.UpdatedOnUtc = DateTime.UtcNow;

        await dbContext.SaveChangesAsync(context.CancellationToken);

        await eventBus.PublishAsync(
            new InventoryReleasedIntegrationEvent(
                Guid.NewGuid(),
                DateTime.UtcNow,
                message.ReservationId,
                hold.Id),
            context.CancellationToken);
    }
}
