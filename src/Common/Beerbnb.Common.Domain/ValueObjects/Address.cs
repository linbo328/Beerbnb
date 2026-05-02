namespace Beerbnb.Common.Domain.ValueObjects;

public sealed class Address : ValueObject
{
    public string Street { get; private set; } = string.Empty;
    public string? Suburb { get; private set; }
    public string City { get; private set; } = string.Empty;
    public string? State { get; private set; }
    public string PostCode { get; private set; } = string.Empty;
    public string Country { get; private set; } = string.Empty;

    private Address()
    {
    }

    private Address(string street, string? suburb, string city, string? state, string postCode, string country)
    {
        Street = street;
        Suburb = suburb;
        City = city;
        State = state;
        PostCode = postCode;
        Country = country;
    }

    public static Address Create(string street, string? suburb, string city, string? state, string postCode, string country)
    {
        var normalizedStreet = NormalizeRequired(street, nameof(street));
        var normalizedSuburb = NormalizeOptional(suburb);
        var normalizedCity = NormalizeRequired(city, nameof(city));
        var normalizedState = NormalizeOptional(state);
        var normalizedPostCode = NormalizeRequired(postCode, nameof(postCode));
        var normalizedCountry = NormalizeRequired(country, nameof(country));

        return new Address(
            normalizedStreet,
            normalizedSuburb,
            normalizedCity,
            normalizedState,
            normalizedPostCode,
            normalizedCountry);
    }

    private static string NormalizeRequired(string value, string propertyName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException($"{propertyName} is required.", propertyName);
        }

        return value.Trim();
    }

    private static string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Street;
        yield return Suburb;
        yield return City;
        yield return State;
        yield return PostCode;
        yield return Country;
    }

    public override string ToString()
    {
        string[] parts =
        [
            Street,
            Suburb ?? string.Empty,
            City,
            State ?? string.Empty,
            PostCode,
            Country
        ];

        return string.Join(", ", parts.Where(static p => !string.IsNullOrWhiteSpace(p)));
    }
}
