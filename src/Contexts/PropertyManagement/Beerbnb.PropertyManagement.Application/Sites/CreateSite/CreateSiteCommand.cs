using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.PropertyManagement.Application.Sites.CreateSite;

public sealed record CreateSiteCommand(
    Guid BnbOwnerId,
    string Name,
    string Description,
    string Street,
    string? Suburb,
    string City,
    string? State,
    string PostCode,
    string Country,
    string Phone,
    string Email) : ICommand;