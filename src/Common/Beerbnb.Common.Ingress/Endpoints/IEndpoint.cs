using Microsoft.AspNetCore.Routing;

namespace Beerbnb.Common.Ingress.Endpoints;

public interface IEndpoint
{
    void MapEndpoint(IEndpointRouteBuilder app);
}
