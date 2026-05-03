using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Reservation.Integration;

namespace Beerbnb.Payment.Infrastructure.Payments.PublishIntegrationEvents;

internal sealed class RefundIssuedDomainEventHandler(IEventBus eventBus)
    : DomainEventHandler<RefundIssuedDomainEvent>
{
    public override async Task Handle(RefundIssuedDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        await eventBus.PublishAsync(
            new RefundIssuedIntegrationEvent(
                domainEvent.Id,
                domainEvent.OccurredOnUtc,
                domainEvent.ReservationId,
                domainEvent.RefundId,
                domainEvent.Amount,
                domainEvent.Reason),
            cancellationToken);
    }
}
