using Beerbnb.Common.Application.EventBus;

namespace Beerbnb.BreweryOperations.Integration;

public sealed class BeerAddedToBreweryIntegrationEvent : IntegrationEvent
{
    public BeerAddedToBreweryIntegrationEvent(
        Guid id,
        DateTime occurredOnUtc,
        Guid breweryId,
        Guid beerId,
        string beerName,
        string beerStyle,
        int pourSize,
        decimal amount,
        string currency)
        : base(id, occurredOnUtc)
    {
        BreweryId = breweryId;
        BeerId = beerId;
        BeerName = beerName;
        BeerStyle = beerStyle;
        PourSize = pourSize;
        Amount = amount;
        Currency = currency;
    }

    public Guid BreweryId { get; init; }
    public Guid BeerId { get; init; }
    public string BeerName { get; init; }
    public string BeerStyle { get; init; }
    public int PourSize { get; init; }
    public decimal Amount { get; init; }
    public string Currency { get; init; } = string.Empty;
}