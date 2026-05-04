using Beerbnb.Common.Domain;

namespace Beerbnb.BreweryOperations.Domain.Breweries;

public static class BreweryErrors
{
    public static Error NotFound(BreweryId breweryId) =>
        Error.NotFound("Breweries.NotFound", $"The brewery with the identifier {breweryId.Value} was not found");

    public static Error NotFound(Guid breweryId) =>
        Error.NotFound("Breweries.NotFound", $"The brewery with the identifier {breweryId} was not found");
}