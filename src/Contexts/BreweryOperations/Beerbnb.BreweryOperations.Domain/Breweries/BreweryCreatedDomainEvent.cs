using Beerbnb.Common.Domain;

namespace Beerbnb.BreweryOperations.Domain.Breweries;

public sealed class BreweryCreatedDomainEvent : DomainEvent
{
    public BreweryCreatedDomainEvent(Guid breweryId, Guid siteId)
    {
        BreweryId = breweryId;
        SiteId = siteId;
    }

    public Guid BreweryId { get; init; }
    public Guid SiteId { get; init; }
}