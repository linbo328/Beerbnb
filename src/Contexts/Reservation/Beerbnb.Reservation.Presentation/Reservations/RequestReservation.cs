using Beerbnb.Common.Domain;
using Beerbnb.Common.Presentation.Endpoints;
using Beerbnb.Common.Presentation.Results;
using Beerbnb.Reservation.Application.Reservations.RequestReservation;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Beerbnb.Reservation.Presentation.Reservations;

internal sealed class RequestReservation : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("reservations", async (Request request, ISender sender) =>
        {
            Result<Guid> result = await sender.Send(new RequestReservationCommand(
                request.ListingId,
                request.GuestId,
                request.CheckIn,
                request.CheckOut,
                request.GuestCount,
                request.Amount,
                request.BrewSelectionRequired));

            return result.Match(Results.Ok, ApiResults.Problem);
        })
        .AllowAnonymous()
        .WithTags(Tags.Reservations);
    }

    internal sealed class Request
    {
        public Guid ListingId { get; init; }

        public Guid GuestId { get; init; }

        public DateOnly CheckIn { get; init; }

        public DateOnly CheckOut { get; init; }

        public int GuestCount { get; init; }

        public decimal Amount { get; init; }

        public bool BrewSelectionRequired { get; init; }
    }
}
