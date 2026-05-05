using Beerbnb.Common.Application.EventBus;

namespace Beerbnb.PropertyManagement.Integration;

public sealed class SiteCreatedIntegrationEvent : IntegrationEvent
{
    public SiteCreatedIntegrationEvent(
        Guid id,
        DateTime occurredOnUtc,
        Guid siteId,
        Guid bnbOwnerId,
        string name,
        string street,
        string? suburb,
        string city,
        string? state,
        string postCode,
        string country)
        : base(id, occurredOnUtc)
    {
        SiteId = siteId;
        BnbOwnerId = bnbOwnerId;
        Name = name;
        Street = street;
        Suburb = suburb;
        City = city;
        State = state;
        PostCode = postCode;
        Country = country;
    }

    public Guid SiteId { get; init; }
    public Guid BnbOwnerId { get; init; }
    public string Name { get; init; }
    public string Street { get; init; }
    public string? Suburb { get; init; }
    public string City { get; init; }
    public string? State { get; init; }
    public string PostCode { get; init; }
    public string Country { get; init; }
}