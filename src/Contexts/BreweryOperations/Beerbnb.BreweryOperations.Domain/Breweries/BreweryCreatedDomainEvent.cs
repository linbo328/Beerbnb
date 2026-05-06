using Beerbnb.Common.Domain;

namespace Beerbnb.BreweryOperations.Domain.Breweries;

public sealed class BreweryCreatedDomainEvent : DomainEvent
{
    public BreweryCreatedDomainEvent(Guid breweryId, string name, string description)
    {
        BreweryId = breweryId;
        Name = name;
        Description = description;
    }

    public Guid BreweryId { get; init; }
    public string Name { get; init; }
    public string Description { get; init; }
}