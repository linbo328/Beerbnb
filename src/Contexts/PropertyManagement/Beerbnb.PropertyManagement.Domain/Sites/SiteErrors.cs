using Beerbnb.Common.Domain;

namespace Beerbnb.PropertyManagement.Domain.Sites;

public static class SiteErrors
{
    public static Error NotFound(SiteId siteId) =>
        Error.NotFound("Site.NotFound", $"The Site with the identifier {siteId.Value} was not found");
    
}