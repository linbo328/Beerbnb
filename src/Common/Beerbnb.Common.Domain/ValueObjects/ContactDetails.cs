namespace Beerbnb.Common.Domain.ValueObjects;

public sealed class ContactDetails : ValueObject
{
    public PhoneNumber PhoneNumber { get; private set; } = null!;
    public Email Email { get; private set; } = null!;

    private ContactDetails()
    {
    }

    private ContactDetails(PhoneNumber phoneNumber, Email email)
    {
        PhoneNumber = phoneNumber;
        Email = email;
    }

    public static ContactDetails Create(PhoneNumber phoneNumber, Email email)
    {
        ArgumentNullException.ThrowIfNull(phoneNumber);
        ArgumentNullException.ThrowIfNull(email);

        return new ContactDetails(phoneNumber, email);
    }

    public static ContactDetails Create(string phoneNumber, string email)
    {
        return new ContactDetails(PhoneNumber.Create(phoneNumber), Email.Create(email));
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return PhoneNumber;
        yield return Email;
    }

    public override string ToString()
    {
        return $"{PhoneNumber}, {Email}";
    }
}
