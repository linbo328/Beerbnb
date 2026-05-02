using Beerbnb.Catalog.Infrastructure.Database;
using Beerbnb.Catalog.Infrastructure.Listings;
using Beerbnb.Common.Presentation.Endpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.Catalog.Infrastructure.Owners;

internal sealed class DeactivateOwnerListing : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("hosts/{hostId:guid}/listings/{listingId:guid}/deactivate", async (
                Guid hostId,
                Guid listingId,
                CatalogDbContext dbContext,
                CancellationToken cancellationToken) =>
            {
                Listing? listing = await dbContext.Listings
                    .SingleOrDefaultAsync(x => x.Id == listingId, cancellationToken);

                if (listing is null || listing.HostId != hostId)
                {
                    return Results.NotFound();
                }

                listing.IsActive = false;
                listing.UpdatedOnUtc = DateTime.UtcNow;

                await dbContext.SaveChangesAsync(cancellationToken);

                return Results.NoContent();
            })
            .AllowAnonymous()
            .WithTags(Tags.Hosts);
    }
}
