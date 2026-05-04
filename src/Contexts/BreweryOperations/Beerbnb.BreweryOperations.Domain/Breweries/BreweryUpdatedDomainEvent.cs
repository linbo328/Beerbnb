using Beerbnb.Common.Domain;

namespace Beerbnb.BreweryOperations.Domain.Breweries;

public sealed class BreweryUpdatedDomainEvent : DomainEvent
{
    public BreweryUpdatedDomainEvent(Guid breweryId)
    {
        BreweryId = breweryId;
    }

    public Guid BreweryId { get; init; }
}