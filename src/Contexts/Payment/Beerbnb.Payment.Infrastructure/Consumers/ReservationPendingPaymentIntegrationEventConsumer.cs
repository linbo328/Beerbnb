using Beerbnb.Common.Application.EventBus;
using Beerbnb.Payment.Infrastructure.Database;
using Beerbnb.Payment.Infrastructure.Outbox;
using Beerbnb.Payment.Infrastructure.Payments;
using Beerbnb.Reservation.Integration;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Beerbnb.Payment.Infrastructure.Consumers;

internal sealed class ReservationPendingPaymentIntegrationEventConsumer(
    PaymentDbContext dbContext,
    IIntegrationEventOutbox outbox,
    IOptions<PaymentProcessingOptions> processingOptions)
    : IntegrationEventHandler<ReservationPendingPaymentIntegrationEvent>
{
    public override async Task Handle(
        ReservationPendingPaymentIntegrationEvent message,
        CancellationToken cancellationToken = default)
    {
        bool alreadyHandled = await dbContext.PaymentTransactions
            .AnyAsync(x => x.ReservationId == message.ReservationId, cancellationToken);

        if (alreadyHandled)
        {
            return;
        }

        if (processingOptions.Value.DelayInSeconds > 0)
        {
            await Task.Delay(TimeSpan.FromSeconds(processingOptions.Value.DelayInSeconds), cancellationToken);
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

            outbox.Add(
                new PaymentFailedIntegrationEvent(
                    Guid.NewGuid(),
                    DateTime.UtcNow,
                    message.ReservationId,
                    "payment_failed"));

            await dbContext.SaveChangesAsync(cancellationToken);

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
        outbox.Add(
            new PaymentCapturedIntegrationEvent(
                Guid.NewGuid(),
                DateTime.UtcNow,
                message.ReservationId,
                transaction.Id,
                message.Amount));

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
