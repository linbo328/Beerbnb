using Beerbnb.Availability.Infrastructure.Database;
using Beerbnb.Availability.Infrastructure.InventoryHolds;
using Beerbnb.Common.Application.EventBus;
using Beerbnb.Reservation.Integration;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.Availability.Infrastructure.Consumers;

internal sealed class ReservationConfirmedIntegrationEventConsumer(
    AvailabilityDbContext dbContext,
    IEventBus eventBus)
    : IConsumer<ReservationConfirmedIntegrationEvent>
{
    public async Task Consume(ConsumeContext<ReservationConfirmedIntegrationEvent> context)
    {
        ReservationConfirmedIntegrationEvent message = context.Message;

        InventoryHold? hold = await dbContext.InventoryHolds
            .SingleOrDefaultAsync(x => x.ReservationId == message.ReservationId, context.CancellationToken);

        if (hold is null || hold.Status == InventoryHoldStatus.Committed)
        {
            return;
        }

        hold.Status = InventoryHoldStatus.Committed;
        hold.UpdatedOnUtc = DateTime.UtcNow;

        await dbContext.SaveChangesAsync(context.CancellationToken);

        await eventBus.PublishAsync(
            new InventoryCommittedIntegrationEvent(
                Guid.NewGuid(),
                DateTime.UtcNow,
                message.ReservationId,
                hold.Id),
            context.CancellationToken);
    }
}
