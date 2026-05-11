using Beerbnb.Common.Application.Messaging;
using Beerbnb.PropertyManagement.Domain.Sites;

namespace Beerbnb.PropertyManagement.Application.Sites.UpdateSite;

internal sealed class SiteUpdatedDomainEventHandler : DomainEventHandler<SiteUpdatedDomainEvent>
{
    public override async Task Handle(SiteUpdatedDomainEvent domainEvent, CancellationToken cancellationToken)
    {
        await Task.CompletedTask;
    }
}
