using Beerbnb.Common.Domain;

namespace Beerbnb.BreweryOperations.Domain.Beers;

public static class BeerErrors
{
    public static Error NotFound(BeerId beerId) =>
        Error.NotFound("Beers.NotFound", $"The beer with the identifier {beerId.Value} was not found");

    public static Error NotFound(Guid beerId) =>
        Error.NotFound("Beers.NotFound", $"The beer with the identifier {beerId} was not found");
}