namespace Beerbnb.PropertyManagement.Application.Sites.GetSite;

public sealed record SiteResponse(
    Guid Id,
    Guid BnbOwnerId, 
    string Name,
    string Description,
    string Street,
    string Suburb,
    string City,
    string State,
    string PostCode,
    string Country,
    string PhoneNumber,
    string Email,
    string Status );