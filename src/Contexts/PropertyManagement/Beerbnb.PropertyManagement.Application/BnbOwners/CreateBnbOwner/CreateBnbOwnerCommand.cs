using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.PropertyManagement.Application.BnbOwners.CreateBnbOwner;

public sealed record CreateBnbOwnerCommand(
    Guid UserId,
    string Email,
    string FirstName,
    string LastName) : ICommand;
