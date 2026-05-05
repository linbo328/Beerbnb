namespace Beerbnb.BreweryOperations.Domain.Beers;

public enum BeerStyle
{
    Ale = 0,
    Lager = 1,
    Stout = 2,
    Porter = 3,
    Ipa = 4,
    Wheat = 5,
    Sour = 6,
    Pilsner = 7,
    Saison = 8,
    Other = 9
}

public enum BeerOrigin
{
    LocalBrew = 0,
    Imported = 1
}

public enum AvailabilityStatus
{
    Available = 0,
    SoldOut = 1,
    Seasonal = 2,
    Discontinued = 3
}

public enum PourSize
{
    Taster = 0,
    HalfPint = 1,
    Pint = 2,
    Flight = 3
}