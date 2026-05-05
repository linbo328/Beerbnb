using Beerbnb.Booking.Application.Bookings.ConfirmBooking;
using Beerbnb.Common.Domain;
using Beerbnb.Common.Presentation.Endpoints;
using Beerbnb.Common.Presentation.Results;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Beerbnb.Booking.Presentation.Bookings;

internal sealed class ConfirmBooking : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("bookings/{bookingId:guid}/confirm", async (Guid bookingId, ISender sender) =>
        {
            Result result = await sender.Send(new ConfirmBookingCommand(bookingId));

            return result.Match(Results.NoContent, ApiResults.Problem);
        })
        .RequireAuthorization(Permissions.ConfirmBooking)
        .WithTags(Tags.Bookings);
    }
}