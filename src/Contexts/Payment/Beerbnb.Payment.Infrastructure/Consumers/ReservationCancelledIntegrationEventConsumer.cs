using Beerbnb.Common.Application.EventBus;
using Beerbnb.Payment.Infrastructure.Database;
using Beerbnb.Payment.Infrastructure.Payments;
using Beerbnb.Reservation.Integration;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.Payment.Infrastructure.Consumers;

internal sealed class ReservationCancelledIntegrationEventConsumer(
    PaymentDbContext dbContext,
    IEventBus eventBus)
    : IConsumer<ReservationCancelledIntegrationEvent>
{
    public async Task Consume(ConsumeContext<ReservationCancelledIntegrationEvent> context)
    {
        ReservationCancelledIntegrationEvent message = context.Message;

        PaymentTransaction? transaction = await dbContext.PaymentTransactions
            .SingleOrDefaultAsync(x => x.ReservationId == message.ReservationId, context.CancellationToken);

        if (transaction is null || transaction.Status != PaymentStatus.Captured)
        {
            return;
        }

        transaction.Status = PaymentStatus.Refunded;
        transaction.UpdatedOnUtc = DateTime.UtcNow;

        await dbContext.SaveChangesAsync(context.CancellationToken);

        await eventBus.PublishAsync(
            new RefundIssuedIntegrationEvent(
                Guid.NewGuid(),
                DateTime.UtcNow,
                message.ReservationId,
                Guid.NewGuid(),
                transaction.Amount,
                "reservation_cancelled"),
            context.CancellationToken);
    }
}
