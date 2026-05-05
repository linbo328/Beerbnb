using Beerbnb.Booking.Application.Bookings.CompleteBooking;
using Beerbnb.Common.Domain;
using Beerbnb.Common.Presentation.Endpoints;
using Beerbnb.Common.Presentation.Results;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Beerbnb.Booking.Presentation.Bookings;

internal sealed class CompleteBooking : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("bookings/{bookingId:guid}/complete", async (Guid bookingId, ISender sender) =>
        {
            Result result = await sender.Send(new CompleteBookingCommand(bookingId));

            return result.Match(Results.NoContent, ApiResults.Problem);
        })
        .RequireAuthorization(Permissions.CompleteBooking)
        .WithTags(Tags.Bookings);
    }
}