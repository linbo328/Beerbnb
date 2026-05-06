namespace Beerbnb.Search.Application.Documents;

public sealed class SearchDocument
{
    public Guid Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public SearchLocation? Location { get; set; }
    public string Status { get; set; } = string.Empty;
    public Guid SiteId { get; set; }
    public string? SiteName { get; set; }

    public int? MaxGuests { get; set; }
    public int? BedroomCount { get; set; }
    public int? BathroomCount { get; set; }
    public SearchPrice? BasePrice { get; set; }
    public SearchPrice? CleaningFee { get; set; }
    public string? CancellationPolicy { get; set; }

    public List<SearchBeer> Beers { get; set; } = [];
}

public sealed class SearchLocation
{
    public string City { get; set; } = string.Empty;
    public string? Suburb { get; set; }
    public string? State { get; set; }
    public string Country { get; set; } = string.Empty;
}

public sealed class SearchPrice
{
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
}

public sealed class SearchBeer
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Style { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}
