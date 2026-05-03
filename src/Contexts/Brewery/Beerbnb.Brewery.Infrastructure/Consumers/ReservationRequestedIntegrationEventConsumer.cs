using Beerbnb.Common.Application.EventBus;
using Beerbnb.Brewery.Infrastructure.BrewCapacityHolds;
using Beerbnb.Brewery.Infrastructure.Database;
using Beerbnb.Brewery.Infrastructure.Outbox;
using Beerbnb.Reservation.Integration;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.Brewery.Infrastructure.Consumers;

internal sealed class ReservationRequestedIntegrationEventConsumer(
    BreweryDbContext dbContext,
    IIntegrationEventOutbox outbox)
    : IntegrationEventHandler<ReservationRequestedIntegrationEvent>
{
    public override async Task Handle(
        ReservationRequestedIntegrationEvent message,
        CancellationToken cancellationToken = default)
    {
        bool alreadyHandled = await dbContext.BrewCapacityHolds
            .AnyAsync(x => x.ReservationId == message.ReservationId, cancellationToken);

        if (alreadyHandled)
        {
            return;
        }

        if (!message.BrewSelectionRequired)
        {
            return;
        }

        if (message.Amount < 50)
        {
            dbContext.BrewCapacityHolds.Add(new BrewCapacityHold
            {
                Id = Guid.NewGuid(),
                ReservationId = message.ReservationId,
                ListingId = message.ListingId,
                CheckIn = message.CheckIn,
                CheckOut = message.CheckOut,
                Status = BrewCapacityHoldStatus.Rejected,
                RejectReason = "brew_unavailable",
                CreatedOnUtc = DateTime.UtcNow,
                UpdatedOnUtc = DateTime.UtcNow
            });

            outbox.Add(
                new BrewCapacityRejectedIntegrationEvent(
                    Guid.NewGuid(),
                    DateTime.UtcNow,
                    message.ReservationId,
                    "brew_unavailable"));

            await dbContext.SaveChangesAsync(cancellationToken);

            return;
        }

        var hold = new BrewCapacityHold
        {
            Id = Guid.NewGuid(),
            ReservationId = message.ReservationId,
            ListingId = message.ListingId,
            CheckIn = message.CheckIn,
            CheckOut = message.CheckOut,
            Status = BrewCapacityHoldStatus.Held,
            CreatedOnUtc = DateTime.UtcNow,
            UpdatedOnUtc = DateTime.UtcNow
        };

        dbContext.BrewCapacityHolds.Add(hold);
        outbox.Add(
            new BrewCapacityHeldIntegrationEvent(
                Guid.NewGuid(),
                DateTime.UtcNow,
                message.ReservationId,
                hold.Id));

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
