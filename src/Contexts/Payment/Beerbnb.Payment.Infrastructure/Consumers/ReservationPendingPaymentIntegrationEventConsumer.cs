using Beerbnb.Common.Application.EventBus;
using Beerbnb.Payment.Infrastructure.Database;
using Beerbnb.Payment.Infrastructure.Payments;
using Beerbnb.Reservation.Integration;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Beerbnb.Payment.Infrastructure.Consumers;

internal sealed class ReservationPendingPaymentIntegrationEventConsumer(
    PaymentDbContext dbContext,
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
            dbContext.PaymentTransactions.Add(PaymentTransaction.CreateFailed(
                message.ReservationId,
                message.ListingId,
                message.GuestId,
                message.Amount,
                "payment_failed"));

            await dbContext.SaveChangesAsync(cancellationToken);

            return;
        }

        dbContext.PaymentTransactions.Add(PaymentTransaction.CreateCaptured(
            message.ReservationId,
            message.ListingId,
            message.GuestId,
            message.Amount));

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
