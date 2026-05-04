using Beerbnb.Common.Domain;

namespace Beerbnb.PropertyManagement.Domain.BnbOwners;

public static class BnbOwnerErrors
{
    public static Error NotFound(Guid userId) =>
        Error.NotFound("BnbOwner.NotFound", $"The BnbOwner with the user identifier {userId} was not found");
}
