using Beerbnb.Common.Application.EventBus;
using Beerbnb.Payment.Infrastructure.Database;
using Beerbnb.Payment.Infrastructure.Payments;
using Beerbnb.Reservation.Integration;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.Payment.Infrastructure.Consumers;

internal sealed class ReservationCancelledIntegrationEventConsumer(
    PaymentDbContext dbContext)
    : IntegrationEventHandler<ReservationCancelledIntegrationEvent>
{
    public override async Task Handle(
        ReservationCancelledIntegrationEvent message,
        CancellationToken cancellationToken = default)
    {
        PaymentTransaction? transaction = await dbContext.PaymentTransactions
            .SingleOrDefaultAsync(x => x.ReservationId == message.ReservationId, cancellationToken);

        if (transaction is null || transaction.Status != PaymentStatus.Captured)
        {
            return;
        }

        transaction.Refund("reservation_cancelled");

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
