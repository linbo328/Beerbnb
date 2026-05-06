using Beerbnb.Booking.Application.Bookings.CompleteBooking;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Common.Ingress.Endpoints;
using Beerbnb.Common.Ingress.Results;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Beerbnb.Booking.Ingress.Bookings;

internal sealed class CompleteBooking : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("bookings/{bookingId:guid}/complete", async (
            Guid bookingId,
            ICommandHandler<CompleteBookingCommand> handler,
            CancellationToken cancellationToken) =>
        {
            Result result = await handler.Handle(new CompleteBookingCommand(bookingId), cancellationToken);

            return result.Match(Results.NoContent, ApiResults.Problem);
        })
        .RequireAuthorization(Permission.BookingsCompleteBooking.Code)
        .WithTags(Tags.Bookings);
    }
}