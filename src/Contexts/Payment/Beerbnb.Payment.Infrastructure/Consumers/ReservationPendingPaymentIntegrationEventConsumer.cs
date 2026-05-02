using Beerbnb.Common.Application.EventBus;
using Beerbnb.Payment.Infrastructure.Database;
using Beerbnb.Payment.Infrastructure.Payments;
using Beerbnb.Reservation.Integration;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Beerbnb.Payment.Infrastructure.Consumers;

internal sealed class ReservationPendingPaymentIntegrationEventConsumer(
    PaymentDbContext dbContext,
    IEventBus eventBus,
    IOptions<PaymentProcessingOptions> processingOptions)
    : IConsumer<ReservationPendingPaymentIntegrationEvent>
{
    public async Task Consume(ConsumeContext<ReservationPendingPaymentIntegrationEvent> context)
    {
        ReservationPendingPaymentIntegrationEvent message = context.Message;

        bool alreadyHandled = await dbContext.PaymentTransactions
            .AnyAsync(x => x.ReservationId == message.ReservationId, context.CancellationToken);

        if (alreadyHandled)
        {
            return;
        }

        if (processingOptions.Value.DelayInSeconds > 0)
        {
            await Task.Delay(TimeSpan.FromSeconds(processingOptions.Value.DelayInSeconds), context.CancellationToken);
        }

        if (message.Amount <= 0)
        {
            dbContext.PaymentTransactions.Add(new PaymentTransaction
            {
                Id = Guid.NewGuid(),
                ReservationId = message.ReservationId,
                ListingId = message.ListingId,
                GuestId = message.GuestId,
                Amount = message.Amount,
                Status = PaymentStatus.Failed,
                FailureReason = "payment_failed",
                CreatedOnUtc = DateTime.UtcNow,
                UpdatedOnUtc = DateTime.UtcNow
            });

            await dbContext.SaveChangesAsync(context.CancellationToken);

            await eventBus.PublishAsync(
                new PaymentFailedIntegrationEvent(
                    Guid.NewGuid(),
                    DateTime.UtcNow,
                    message.ReservationId,
                    "payment_failed"),
                context.CancellationToken);

            return;
        }

        var transaction = new PaymentTransaction
        {
            Id = Guid.NewGuid(),
            ReservationId = message.ReservationId,
            ListingId = message.ListingId,
            GuestId = message.GuestId,
            Amount = message.Amount,
            Status = PaymentStatus.Captured,
            CreatedOnUtc = DateTime.UtcNow,
            UpdatedOnUtc = DateTime.UtcNow
        };

        dbContext.PaymentTransactions.Add(transaction);
        await dbContext.SaveChangesAsync(context.CancellationToken);

        await eventBus.PublishAsync(
            new PaymentCapturedIntegrationEvent(
                Guid.NewGuid(),
                DateTime.UtcNow,
                message.ReservationId,
                transaction.Id,
                message.Amount),
            context.CancellationToken);
    }
}
