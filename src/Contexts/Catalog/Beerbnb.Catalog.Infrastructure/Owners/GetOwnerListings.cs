using Beerbnb.Catalog.Infrastructure.Database;
using Beerbnb.Common.Presentation.Endpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.Catalog.Infrastructure.Owners;

internal sealed class GetOwnerListings : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("hosts/{hostId:guid}/listings", async (
                Guid hostId,
                CatalogDbContext dbContext,
                CancellationToken cancellationToken) =>
            {
                bool ownerExists = await dbContext.Owners
                    .AnyAsync(x => x.Id == hostId && x.IsActive, cancellationToken);

                if (!ownerExists)
                {
                    return Results.NotFound();
                }

                List<Response> listings = await dbContext.Listings
                    .AsNoTracking()
                    .Where(x => x.HostId == hostId)
                    .OrderByDescending(x => x.UpdatedOnUtc)
                    .Select(x => new Response(
                        x.Id,
                        x.Name,
                        x.City,
                        x.Country,
                        x.BreweryName,
                        x.MaxGuests,
                        x.NightlyRate,
                        x.IsActive))
                    .ToListAsync(cancellationToken);

                return Results.Ok(listings);
            })
            .AllowAnonymous()
            .WithTags(Tags.Hosts);
    }

    internal sealed record Response(
        Guid ListingId,
        string Name,
        string City,
        string Country,
        string BreweryName,
        int MaxGuests,
        decimal NightlyRate,
        bool IsActive);
}
