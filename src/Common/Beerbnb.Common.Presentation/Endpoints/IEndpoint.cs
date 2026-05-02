using Microsoft.AspNetCore.Routing;

namespace Beerbnb.Common.Presentation.Endpoints;

public interface IEndpoint
{
    void MapEndpoint(IEndpointRouteBuilder app);
}
