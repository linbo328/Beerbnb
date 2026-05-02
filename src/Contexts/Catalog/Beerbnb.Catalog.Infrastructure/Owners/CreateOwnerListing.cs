using Beerbnb.Catalog.Infrastructure.Database;
using Beerbnb.Catalog.Infrastructure.Listings;
using Beerbnb.Common.Presentation.Endpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.Catalog.Infrastructure.Owners;

internal sealed class CreateOwnerListing : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("hosts/{hostId:guid}/listings", async (
                Guid hostId,
                Request request,
                CatalogDbContext dbContext,
                CancellationToken cancellationToken) =>
            {
                Owner? owner = await dbContext.Owners
                    .SingleOrDefaultAsync(x => x.Id == hostId, cancellationToken);

                if (owner is null || !owner.IsActive)
                {
                    return Results.NotFound();
                }

                if (string.IsNullOrWhiteSpace(request.Name) ||
                    string.IsNullOrWhiteSpace(request.City) ||
                    string.IsNullOrWhiteSpace(request.Country) ||
                    string.IsNullOrWhiteSpace(request.BreweryName))
                {
                    return Results.BadRequest(new { error = "invalid_listing_values" });
                }

                if (request.MaxGuests <= 0 || request.NightlyRate <= 0)
                {
                    return Results.BadRequest(new { error = "invalid_listing_values" });
                }

                var listing = new Listing
                {
                    Id = Guid.NewGuid(),
                    HostId = hostId,
                    Name = request.Name.Trim(),
                    City = request.City.Trim(),
                    Country = request.Country.Trim(),
                    BreweryName = request.BreweryName.Trim(),
                    MaxGuests = request.MaxGuests,
                    NightlyRate = request.NightlyRate,
                    IsActive = true,
                    CreatedOnUtc = DateTime.UtcNow,
                    UpdatedOnUtc = DateTime.UtcNow
                };

                dbContext.Listings.Add(listing);
                await dbContext.SaveChangesAsync(cancellationToken);

                return Results.Ok(new Response(
                    listing.Id,
                    listing.HostId,
                    listing.Name,
                    listing.City,
                    listing.Country,
                    listing.BreweryName,
                    listing.MaxGuests,
                    listing.NightlyRate));
            })
            .AllowAnonymous()
            .WithTags(Tags.Hosts);
    }

    internal sealed class Request
    {
        public string Name { get; init; } = string.Empty;
        public string City { get; init; } = string.Empty;
        public string Country { get; init; } = string.Empty;
        public string BreweryName { get; init; } = string.Empty;
        public int MaxGuests { get; init; }
        public decimal NightlyRate { get; init; }
    }

    internal sealed record Response(
        Guid ListingId,
        Guid HostId,
        string Name,
        string City,
        string Country,
        string BreweryName,
        int MaxGuests,
        decimal NightlyRate);
}
