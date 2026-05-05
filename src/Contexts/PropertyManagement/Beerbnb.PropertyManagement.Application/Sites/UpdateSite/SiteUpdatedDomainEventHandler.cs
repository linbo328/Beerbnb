using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.PropertyManagement.Domain.Sites;
using Beerbnb.PropertyManagement.Integration;

namespace Beerbnb.PropertyManagement.Application.Sites.UpdateSite;

internal sealed class SiteUpdatedDomainEventHandler(IEventBus eventBus)
    : DomainEventHandler<SiteUpdatedDomainEvent>
{
    public override async Task Handle(SiteUpdatedDomainEvent domainEvent, CancellationToken cancellationToken)
    {
        await Task.CompletedTask;
    }
}