using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.Reservation.Application.Guests.UpsertGuestOnUserProfileUpdated;

public sealed record UpsertGuestOnUserProfileUpdatedCommand(
    Guid GuestId,
    string FirstName,
    string LastName) : ICommand;
