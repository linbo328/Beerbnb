using Beerbnb.Common.Domain;

namespace Beerbnb.PropertyManagement.Domain.Sites;

public static class SiteErrors
{
    public static Error NotFound(Guid siteId) =>
        Error.NotFound("Site.NotFound", $"The Site with the identifier {siteId} was not found");
    
}