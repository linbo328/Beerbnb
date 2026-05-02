using Beerbnb.Common.Domain;
using Beerbnb.Common.Presentation.Endpoints;
using Beerbnb.Common.Presentation.Results;
using Beerbnb.Reservation.Application.Reservations.CancelReservation;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Beerbnb.Reservation.Presentation.Reservations;

internal sealed class CancelReservation : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("reservations/{id:guid}/cancel", async (Guid id, Request request, ISender sender) =>
        {
            Result result = await sender.Send(new CancelReservationCommand(id, request.GuestId, request.Reason));

            return result.Match(Results.NoContent, ApiResults.Problem);
        })
        .AllowAnonymous()
        .WithTags(Tags.Reservations);
    }

    internal sealed class Request
    {
        public Guid GuestId { get; init; }
        public string Reason { get; init; } = "guest_requested";
    }
}
