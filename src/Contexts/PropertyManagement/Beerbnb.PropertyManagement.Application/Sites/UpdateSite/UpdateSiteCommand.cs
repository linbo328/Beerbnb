using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.PropertyManagement.Application.Sites.UpdateSite;

public sealed record UpdateSiteCommand(
    Guid SiteId,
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