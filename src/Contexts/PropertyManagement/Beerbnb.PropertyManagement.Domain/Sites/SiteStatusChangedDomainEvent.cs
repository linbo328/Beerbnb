using Beerbnb.Common.Domain;

namespace Beerbnb.PropertyManagement.Domain.Sites;

public sealed class SiteStatusChangedDomainEvent : DomainEvent
{
    public SiteStatusChangedDomainEvent(Guid siteId, OperatingStatus status)
    {
        SiteId = siteId;
        Status = status;
    }

    public Guid SiteId { get; init; }
    public OperatingStatus Status { get; init; }
}