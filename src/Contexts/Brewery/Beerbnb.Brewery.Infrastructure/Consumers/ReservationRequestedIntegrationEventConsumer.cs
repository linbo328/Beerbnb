using Beerbnb.Common.Application.EventBus;
using Beerbnb.Brewery.Infrastructure.BrewCapacityHolds;
using Beerbnb.Brewery.Infrastructure.Database;
using Beerbnb.Reservation.Integration;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.Brewery.Infrastructure.Consumers;

internal sealed class ReservationRequestedIntegrationEventConsumer(
    BreweryDbContext dbContext,
    IEventBus eventBus)
    : IConsumer<ReservationRequestedIntegrationEvent>
{
    public async Task Consume(ConsumeContext<ReservationRequestedIntegrationEvent> context)
    {
        ReservationRequestedIntegrationEvent message = context.Message;

        bool alreadyHandled = await dbContext.BrewCapacityHolds
            .AnyAsync(x => x.ReservationId == message.ReservationId, context.CancellationToken);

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

            await dbContext.SaveChangesAsync(context.CancellationToken);

            await eventBus.PublishAsync(
                new BrewCapacityRejectedIntegrationEvent(
                    Guid.NewGuid(),
                    DateTime.UtcNow,
                    message.ReservationId,
                    "brew_unavailable"),
                context.CancellationToken);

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
        await dbContext.SaveChangesAsync(context.CancellationToken);

        await eventBus.PublishAsync(
            new BrewCapacityHeldIntegrationEvent(
                Guid.NewGuid(),
                DateTime.UtcNow,
                message.ReservationId,
                hold.Id),
            context.CancellationToken);
    }
}
