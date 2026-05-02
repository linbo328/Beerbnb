using Beerbnb.Brewery.Infrastructure.BrewCapacityHolds;
using Beerbnb.Brewery.Infrastructure.Database;
using Beerbnb.Common.Application.EventBus;
using Beerbnb.Reservation.Integration;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.Brewery.Infrastructure.Consumers;

internal sealed class ReservationConfirmedIntegrationEventConsumer(
    BreweryDbContext dbContext,
    IEventBus eventBus)
    : IConsumer<ReservationConfirmedIntegrationEvent>
{
    public async Task Consume(ConsumeContext<ReservationConfirmedIntegrationEvent> context)
    {
        ReservationConfirmedIntegrationEvent message = context.Message;

        BrewCapacityHold? hold = await dbContext.BrewCapacityHolds
            .SingleOrDefaultAsync(x => x.ReservationId == message.ReservationId, context.CancellationToken);

        if (hold is null || hold.Status == BrewCapacityHoldStatus.Committed)
        {
            return;
        }

        hold.Status = BrewCapacityHoldStatus.Committed;
        hold.UpdatedOnUtc = DateTime.UtcNow;

        await dbContext.SaveChangesAsync(context.CancellationToken);

        await eventBus.PublishAsync(
            new BrewCapacityCommittedIntegrationEvent(
                Guid.NewGuid(),
                DateTime.UtcNow,
                message.ReservationId,
                hold.Id),
            context.CancellationToken);
    }
}
