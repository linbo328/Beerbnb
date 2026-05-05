namespace Beerbnb.BreweryOperations.Presentation;

internal static class Permissions
{
    internal const string GetBeer = "beers:read";
    internal const string AddBeer = "beers:add";
    internal const string UpdateBeer = "beers:update";
    internal const string ChangeBeerAvailability = "beers:availability:update";
    internal const string GetBrewery = "breweries:read";
    internal const string AddBrewery = "breweries:add";
    internal const string UpdateBrewery = "breweries:update";
    internal const string AddBeerToBrewery = "breweries:beers:add";
    internal const string RemoveBeerFromBrewery = "breweries:beers:remove";
    internal const string UpdatePourPrice = "breweries:pour-price:update";
}