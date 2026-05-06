using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Common.Ingress.Endpoints;
using Beerbnb.Common.Ingress.Results;
using Beerbnb.Search.Application.Search;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Beerbnb.Search.Ingress;

internal sealed class SearchEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("search", async (
            string? q,
            string? city,
            string? type,
            int? page,
            int? pageSize,
            IQueryHandler<SearchQuery, SearchResponse> handler,
            CancellationToken cancellationToken) =>
        {
            var query = new SearchQuery(q, city, type, page ?? 1, pageSize ?? 20);

            Result<SearchResponse> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, ApiResults.Problem);
        })
        .AllowAnonymous()
        .WithTags(Tags.Search);
    }
}
