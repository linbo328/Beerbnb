using Beerbnb.Brewery.Infrastructure.BrewCapacityHolds;
using Beerbnb.Brewery.Infrastructure.Database;
using Beerbnb.Brewery.Infrastructure.Outbox;
using Beerbnb.Common.Application.EventBus;
using Beerbnb.Reservation.Integration;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.Brewery.Infrastructure.Consumers;

internal sealed class ReservationConfirmedIntegrationEventConsumer(
    BreweryDbContext dbContext,
    IIntegrationEventOutbox outbox)
    : IntegrationEventHandler<ReservationConfirmedIntegrationEvent>
{
    public override async Task Handle(
        ReservationConfirmedIntegrationEvent message,
        CancellationToken cancellationToken = default)
    {
        BrewCapacityHold? hold = await dbContext.BrewCapacityHolds
            .SingleOrDefaultAsync(x => x.ReservationId == message.ReservationId, cancellationToken);

        if (hold is null || hold.Status == BrewCapacityHoldStatus.Committed)
        {
            return;
        }

        hold.Status = BrewCapacityHoldStatus.Committed;
        hold.UpdatedOnUtc = DateTime.UtcNow;

        outbox.Add(
            new BrewCapacityCommittedIntegrationEvent(
                Guid.NewGuid(),
                DateTime.UtcNow,
                message.ReservationId,
                hold.Id));

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
