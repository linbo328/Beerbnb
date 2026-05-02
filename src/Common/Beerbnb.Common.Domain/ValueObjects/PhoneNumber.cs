using System.Text.RegularExpressions;

namespace Beerbnb.Common.Domain.ValueObjects;

public sealed class PhoneNumber : ValueObject
{
    private static readonly Regex ValidPhonePattern = new(@"^\+?\d{7,20}$", RegexOptions.Compiled);

    public string Value { get; private set; } = string.Empty;

    private PhoneNumber()
    {
    }

    private PhoneNumber(string value)
    {
        Value = value;
    }

    public static PhoneNumber Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("phoneNumber is required.", nameof(value));
        }

        var normalized = Normalize(value);

        if (!ValidPhonePattern.IsMatch(normalized))
        {
            throw new ArgumentException("phoneNumber is invalid.", nameof(value));
        }

        return new PhoneNumber(normalized);
    }

    private static string Normalize(string value)
    {
        return Regex.Replace(value.Trim(), @"[\s\-\(\)]", string.Empty);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString()
    {
        return Value;
    }
}
