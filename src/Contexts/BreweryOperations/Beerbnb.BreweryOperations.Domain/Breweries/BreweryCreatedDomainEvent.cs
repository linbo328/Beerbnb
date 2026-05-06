using Beerbnb.Common.Domain;

namespace Beerbnb.BreweryOperations.Domain.Breweries;

public sealed class BreweryCreatedDomainEvent : DomainEvent
{
    public BreweryCreatedDomainEvent(Guid breweryId)
    {
        BreweryId = breweryId;
    }

    public Guid BreweryId { get; init; }
}