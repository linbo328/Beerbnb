using Beerbnb.Common.Presentation.Endpoints;
using Beerbnb.Common.Presentation.Results;
using Beerbnb.Reservation.Application.Reservations.GetGuestReservations;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Beerbnb.Reservation.Presentation.Reservations;

internal sealed class GetGuestReservations : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("guests/{guestId:guid}/reservations", async (
                Guid guestId,
                string? status,
                DateOnly? from,
                DateOnly? to,
                int? limit,
                ISender sender) =>
            {
                var result =
                    await sender.Send(new GetGuestReservationsQuery(guestId, status, from, to, limit));

                return result.Match(Results.Ok, ApiResults.Problem);
            })
            .AllowAnonymous()
            .WithTags(Tags.Reservations);
    }
}
