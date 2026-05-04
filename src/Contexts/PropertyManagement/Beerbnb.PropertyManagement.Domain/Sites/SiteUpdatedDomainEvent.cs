using Beerbnb.Common.Domain;

namespace Beerbnb.PropertyManagement.Domain.Sites;

public sealed class SiteUpdatedDomainEvent : DomainEvent
{
    public SiteUpdatedDomainEvent(Guid siteId)
    {
        SiteId = siteId;
    }

    public Guid SiteId { get; init; }
}