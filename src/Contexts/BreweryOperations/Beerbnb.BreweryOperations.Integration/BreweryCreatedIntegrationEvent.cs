using Beerbnb.Common.Application.EventBus;

namespace Beerbnb.BreweryOperations.Integration;

public sealed class BreweryCreatedIntegrationEvent : IntegrationEvent
{
    public BreweryCreatedIntegrationEvent(
        Guid id,
        DateTime occurredOnUtc,
        Guid breweryId,
        string name,
        string description)
        : base(id, occurredOnUtc)
    {
        BreweryId = breweryId;
        Name = name;
        Description = description;
    }

    public Guid BreweryId { get; init; }
    public string Name { get; init; }
    public string Description { get; init; }
}