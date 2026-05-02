using Beerbnb.Common.Presentation.Endpoints;
using Beerbnb.Common.Presentation.Results;
using Beerbnb.Reservation.Application.Reservations.GetUpcomingStays;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Beerbnb.Reservation.Presentation.Reservations;

internal sealed class GetUpcomingStays : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("guests/{guestId:guid}/upcoming-stays", async (
                Guid guestId,
                DateOnly? from,
                int? limit,
                ISender sender) =>
            {
                var result =
                    await sender.Send(new GetUpcomingStaysQuery(guestId, from, limit));

                return result.Match(Results.Ok, ApiResults.Problem);
            })
            .AllowAnonymous()
            .WithTags(Tags.Reservations);
    }
}
