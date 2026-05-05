using Beerbnb.Booking.Application.Bookings.CancelBooking;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Common.Presentation.Endpoints;
using Beerbnb.Common.Presentation.Results;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Beerbnb.Booking.Presentation.Bookings;

internal sealed class CancelBooking : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("bookings/{bookingId:guid}/cancel", async (
            Guid bookingId,
            ICommandHandler<CancelBookingCommand> handler,
            CancellationToken cancellationToken) =>
        {
            Result result = await handler.Handle(new CancelBookingCommand(bookingId), cancellationToken);

            return result.Match(Results.NoContent, ApiResults.Problem);
        })
        .RequireAuthorization(Permissions.CancelBooking)
        .WithTags(Tags.Bookings);
    }
}