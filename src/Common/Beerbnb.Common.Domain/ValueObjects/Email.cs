using System.Net.Mail;

namespace Beerbnb.Common.Domain.ValueObjects;

public sealed class Email : ValueObject
{
    public string Value { get; private set; } = string.Empty;

    private Email()
    {
    }

    private Email(string value)
    {
        Value = value;
    }

    public static Email Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("email is required.", nameof(value));
        }

        var normalized = value.Trim().ToLowerInvariant();

        try
        {
            var mailAddress = new MailAddress(normalized);
            if (!string.Equals(mailAddress.Address, normalized, StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("email is invalid.", nameof(value));
            }
        }
        catch (FormatException)
        {
            throw new ArgumentException("email is invalid.", nameof(value));
        }

        return new Email(normalized);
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
