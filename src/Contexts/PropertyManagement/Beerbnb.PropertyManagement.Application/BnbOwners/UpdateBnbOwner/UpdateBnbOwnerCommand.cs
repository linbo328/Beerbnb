using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.PropertyManagement.Application.BnbOwners.UpdateBnbOwner;

public sealed record UpdateBnbOwnerCommand(
    Guid UserId,
    string FirstName,
    string LastName) : ICommand;
