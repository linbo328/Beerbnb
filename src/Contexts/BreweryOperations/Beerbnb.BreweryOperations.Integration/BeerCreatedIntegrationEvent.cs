using Beerbnb.Common.Application.EventBus;

namespace Beerbnb.BreweryOperations.Integration;

public sealed class BeerCreatedIntegrationEvent : IntegrationEvent
{
    public BeerCreatedIntegrationEvent(
        Guid id,
        DateTime occurredOnUtc,
        Guid beerId,
        string name,
        int style)
        : base(id, occurredOnUtc)
    {
        BeerId = beerId;
        Name = name;
        Style = style;
    }

    public Guid BeerId { get; init; }
    public string Name { get; init; } = string.Empty;    public int Style { get; init; }
}