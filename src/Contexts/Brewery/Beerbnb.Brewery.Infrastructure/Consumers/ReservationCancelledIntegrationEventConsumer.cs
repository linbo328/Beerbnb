using Beerbnb.Brewery.Infrastructure.BrewCapacityHolds;
using Beerbnb.Brewery.Infrastructure.Database;
using Beerbnb.Brewery.Infrastructure.Outbox;
using Beerbnb.Common.Application.EventBus;
using Beerbnb.Reservation.Integration;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.Brewery.Infrastructure.Consumers;

internal sealed class ReservationCancelledIntegrationEventConsumer(
    BreweryDbContext dbContext,
    IIntegrationEventOutbox outbox)
    : IntegrationEventHandler<ReservationCancelledIntegrationEvent>
{
    public override async Task Handle(
        ReservationCancelledIntegrationEvent message,
        CancellationToken cancellationToken = default)
    {
        BrewCapacityHold? hold = await dbContext.BrewCapacityHolds
            .SingleOrDefaultAsync(x => x.ReservationId == message.ReservationId, cancellationToken);

        if (hold is null || hold.Status == BrewCapacityHoldStatus.Released)
        {
            return;
        }

        hold.Status = BrewCapacityHoldStatus.Released;
        hold.UpdatedOnUtc = DateTime.UtcNow;

        outbox.Add(
            new BrewCapacityReleasedIntegrationEvent(
                Guid.NewGuid(),
                DateTime.UtcNow,
                message.ReservationId,
                hold.Id));

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
