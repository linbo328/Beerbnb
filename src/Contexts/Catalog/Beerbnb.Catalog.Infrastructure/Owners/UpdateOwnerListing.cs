using Beerbnb.Catalog.Infrastructure.Database;
using Beerbnb.Catalog.Infrastructure.Listings;
using Beerbnb.Common.Presentation.Endpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.Catalog.Infrastructure.Owners;

internal sealed class UpdateOwnerListing : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPatch("hosts/{hostId:guid}/listings/{listingId:guid}", async (
                Guid hostId,
                Guid listingId,
                Request request,
                CatalogDbContext dbContext,
                CancellationToken cancellationToken) =>
            {
                Listing? listing = await dbContext.Listings
                    .SingleOrDefaultAsync(x => x.Id == listingId, cancellationToken);

                if (listing is null || listing.HostId != hostId)
                {
                    return Results.NotFound();
                }

                if (request.MaxGuests is <= 0 || request.NightlyRate is <= 0)
                {
                    return Results.BadRequest(new { error = "invalid_listing_values" });
                }

                if (!string.IsNullOrWhiteSpace(request.Name))
                {
                    listing.Name = request.Name.Trim();
                }

                if (!string.IsNullOrWhiteSpace(request.City))
                {
                    listing.City = request.City.Trim();
                }

                if (!string.IsNullOrWhiteSpace(request.Country))
                {
                    listing.Country = request.Country.Trim();
                }

                if (!string.IsNullOrWhiteSpace(request.BreweryName))
                {
                    listing.BreweryName = request.BreweryName.Trim();
                }

                if (request.MaxGuests is > 0)
                {
                    listing.MaxGuests = request.MaxGuests.Value;
                }

                if (request.NightlyRate is > 0)
                {
                    listing.NightlyRate = request.NightlyRate.Value;
                }

                if (request.IsActive.HasValue)
                {
                    listing.IsActive = request.IsActive.Value;
                }

                listing.UpdatedOnUtc = DateTime.UtcNow;

                await dbContext.SaveChangesAsync(cancellationToken);

                return Results.Ok(new Response(
                    listing.Id,
                    listing.HostId,
                    listing.Name,
                    listing.City,
                    listing.Country,
                    listing.BreweryName,
                    listing.MaxGuests,
                    listing.NightlyRate,
                    listing.IsActive));
            })
            .AllowAnonymous()
            .WithTags(Tags.Hosts);
    }

    internal sealed class Request
    {
        public string? Name { get; init; }
        public string? City { get; init; }
        public string? Country { get; init; }
        public string? BreweryName { get; init; }
        public int? MaxGuests { get; init; }
        public decimal? NightlyRate { get; init; }
        public bool? IsActive { get; init; }
    }

    internal sealed record Response(
        Guid ListingId,
        Guid HostId,
        string Name,
        string City,
        string Country,
        string BreweryName,
        int MaxGuests,
        decimal NightlyRate,
        bool IsActive);
}
