using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.Reservation.Application.Guests.UpsertGuestOnUserRegistered;

public sealed record UpsertGuestOnUserRegisteredCommand(
    Guid GuestId,
    string Email,
    string FirstName,
    string LastName) : ICommand;
