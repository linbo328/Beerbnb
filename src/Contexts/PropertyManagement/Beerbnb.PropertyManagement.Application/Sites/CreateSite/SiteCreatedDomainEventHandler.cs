using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.PropertyManagement.Domain.Sites;

namespace Beerbnb.PropertyManagement.Application.Sites.CreateSite;

internal sealed class SiteCreatedDomainEventHandler(IEventBus eventBus)
    : DomainEventHandler<SiteCreatedDomainEvent>
{
    public override async Task Handle(SiteCreatedDomainEvent domainEvent, CancellationToken cancellationToken)
    {
        // maybe send an integration event
        await Task.CompletedTask;
    }
}