using Beerbnb.Common.Domain;

namespace Beerbnb.PropertyManagement.Domain.Sites;

public sealed class SiteCreatedDomainEvent : DomainEvent
{
    public SiteCreatedDomainEvent(Guid siteId)
    {
        SiteId = siteId;
    }

    public Guid SiteId { get; init; }
}