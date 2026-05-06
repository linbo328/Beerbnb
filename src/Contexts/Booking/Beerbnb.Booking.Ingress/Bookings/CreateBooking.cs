using Beerbnb.Booking.Application.Bookings.CreateBooking;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Common.Domain.ValueObjects;
using Beerbnb.Common.Ingress.Endpoints;
using Beerbnb.Common.Ingress.Results;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Beerbnb.Booking.Ingress.Bookings;

internal sealed class CreateBooking : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("bookings", async (
            Request request,
            ICommandHandler<CreateBookingCommand, Guid> handler,
            CancellationToken cancellationToken) =>
        {
            var result = await handler.Handle(new CreateBookingCommand(
                request.CustomerId,
                request.ListingId,
                request.SiteId,
                request.GuestCount,
                new DateTimeRange(request.CheckIn, request.CheckOut),
                Money.Create(request.TotalPriceAmount, Currency.FromCode(request.Currency)),
                request.SecurityDepositAmount is not null
                    ? Money.Create(request.SecurityDepositAmount.Value, Currency.FromCode(request.Currency))
                    : null),
                cancellationToken);

            return result.Match(Results.Ok, ApiResults.Problem);
        })
        .RequireAuthorization(Permission.BookingsCreateBooking.Code)
        .WithTags(Tags.Bookings);
    }

    internal sealed class Request
    {
        public Guid CustomerId { get; init; }

        public Guid ListingId { get; init; }

        public Guid SiteId { get; init; }

        public int GuestCount { get; init; }

        public DateTime CheckIn { get; init; }

        public DateTime CheckOut { get; init; }

        public string Currency { get; init; } = string.Empty;
        public decimal TotalPriceAmount { get; init; }

        public decimal? SecurityDepositAmount { get; init; }
    }
}