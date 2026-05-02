using Beerbnb.Catalog.Infrastructure.Database;
using Beerbnb.Common.Presentation.Endpoints;
using Beerbnb.Reservation.Application.Reservations.RequestReservation;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.Catalog.Infrastructure.Listings;

internal sealed class BookListing : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("listings/{id:guid}/book", async (
                Guid id,
                Request request,
                CatalogDbContext dbContext,
                ISender sender,
                CancellationToken cancellationToken) =>
            {
                Listing? listing = await dbContext.Listings
                    .AsNoTracking()
                    .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

                if (listing is null || !listing.IsActive)
                {
                    return Results.NotFound();
                }

                if (request.GuestCount <= 0 || request.GuestCount > listing.MaxGuests)
                {
                    return Results.BadRequest(new
                    {
                        error = "guest_count_out_of_range",
                        maxGuests = listing.MaxGuests
                    });
                }

                int nights = request.CheckOut.DayNumber - request.CheckIn.DayNumber;
                if (nights <= 0)
                {
                    return Results.BadRequest(new { error = "invalid_stay_range" });
                }

                decimal amount = listing.NightlyRate * nights;

                var command = new RequestReservationCommand(
                    id,
                    request.GuestId,
                    request.CheckIn,
                    request.CheckOut,
                    request.GuestCount,
                    amount,
                    request.BrewSelectionRequired);

                var result = await sender.Send(command, cancellationToken);
                if (result.IsFailure)
                {
                    return Results.BadRequest(new { error = result.Error.Code, message = result.Error.Description });
                }

                return Results.Ok(new Response(result.Value, amount, nights));
            })
            .AllowAnonymous()
            .WithTags(Tags.Listings);
    }

    internal sealed class Request
    {
        public Guid GuestId { get; init; }
        public DateOnly CheckIn { get; init; }
        public DateOnly CheckOut { get; init; }
        public int GuestCount { get; init; }
        public bool BrewSelectionRequired { get; init; } = true;
    }

    internal sealed record Response(Guid ReservationId, decimal Amount, int Nights);
}
