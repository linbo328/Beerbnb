using Beerbnb.Catalog.Infrastructure.Database;
using Beerbnb.Common.Presentation.Endpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.Catalog.Infrastructure.Listings;

internal sealed class SearchListings : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("listings/search", async (
                string? city,
                int? guestCount,
                int? limit,
                CatalogDbContext dbContext,
                CancellationToken cancellationToken) =>
            {
                int boundedLimit = Math.Clamp(limit ?? 20, 1, 100);

                IQueryable<Listing> query = dbContext.Listings
                    .AsNoTracking()
                    .Where(x => x.IsActive);

                if (!string.IsNullOrWhiteSpace(city))
                {
                    string cityTerm = city.Trim().ToLower();
                    query = query.Where(x => x.City.ToLower() == cityTerm);
                }

                if (guestCount is > 0)
                {
                    query = query.Where(x => x.MaxGuests >= guestCount.Value);
                }

                List<Response> listings = await query
                    .OrderBy(x => x.City)
                    .ThenBy(x => x.NightlyRate)
                    .Take(boundedLimit)
                    .Select(x => new Response(
                        x.Id,
                        x.Name,
                        x.City,
                        x.Country,
                        x.BreweryName,
                        x.MaxGuests,
                        x.NightlyRate))
                    .ToListAsync(cancellationToken);

                return Results.Ok(listings);
            })
            .AllowAnonymous()
            .WithTags(Tags.Listings);
    }

    internal sealed record Response(
        Guid Id,
        string Name,
        string City,
        string Country,
        string BreweryName,
        int MaxGuests,
        decimal NightlyRate);
}
