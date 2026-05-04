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

public sealed class SiteUpdatedDomainEvent : DomainEvent
{
    public SiteUpdatedDomainEvent(Guid siteId)
    {
        SiteId = siteId;
    }

    public Guid SiteId { get; init; }
}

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