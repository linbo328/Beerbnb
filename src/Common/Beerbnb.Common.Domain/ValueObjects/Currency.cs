namespace Beerbnb.Common.Domain.ValueObjects;

public sealed class Currency : ValueObject
{
    internal static readonly Currency None = new("");
    public static readonly Currency Nzd = new("NZD");
    public static readonly Currency Aud = new("AUD");
    public static readonly Currency Usd = new("USD");

    private Currency(string code) => Code = code;

    public string Code { get; init; } = string.Empty;
    public static Currency FromCode(string code)
    {
        return All.FirstOrDefault(c => c.Code == code) ??
               throw new ApplicationException("The currency code is invalid");
    }

    public static readonly IReadOnlyCollection<Currency> All = new[]
    {
        Nzd,
        Aud,
        Usd
    };

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Code;
    }

    public override string ToString()
    {
        return Code;
    }
}
