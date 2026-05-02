using Beerbnb.Brewery.Infrastructure.BrewCapacityHolds;
using Beerbnb.Brewery.Infrastructure.Database;
using Beerbnb.Common.Application.EventBus;
using Beerbnb.Reservation.Integration;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.Brewery.Infrastructure.Consumers;

internal sealed class ReservationExpiredIntegrationEventConsumer(
    BreweryDbContext dbContext,
    IEventBus eventBus)
    : IConsumer<ReservationExpiredIntegrationEvent>
{
    public async Task Consume(ConsumeContext<ReservationExpiredIntegrationEvent> context)
    {
        ReservationExpiredIntegrationEvent message = context.Message;

        BrewCapacityHold? hold = await dbContext.BrewCapacityHolds
            .SingleOrDefaultAsync(x => x.ReservationId == message.ReservationId, context.CancellationToken);

        if (hold is null || hold.Status == BrewCapacityHoldStatus.Released)
        {
            return;
        }

        hold.Status = BrewCapacityHoldStatus.Released;
        hold.UpdatedOnUtc = DateTime.UtcNow;

        await dbContext.SaveChangesAsync(context.CancellationToken);

        await eventBus.PublishAsync(
            new BrewCapacityReleasedIntegrationEvent(
                Guid.NewGuid(),
                DateTime.UtcNow,
                message.ReservationId,
                hold.Id),
            context.CancellationToken);
    }
}
