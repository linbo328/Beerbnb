using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.Reservation.Application.Reservations.MarkRefundIssued;

public sealed record MarkRefundIssuedCommand(Guid ReservationId, decimal Amount) : ICommand;
