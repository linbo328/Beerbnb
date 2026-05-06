using System.Data.Common;
using Beerbnb.Common.Application.Data;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.PropertyManagement.Domain.Sites;
using Dapper;

namespace Beerbnb.PropertyManagement.Application.Sites.GetSite;

internal sealed class GetSiteQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetSiteQuery, SiteResponse>
{
    public async Task<Result<SiteResponse>> Handle(GetSiteQuery request, CancellationToken cancellationToken)
    {
        await using DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();

        const string sql =
            $"""
             SELECT
                 id AS {nameof(SiteResponse.Id)},
                 bnb_owner_id AS {nameof(SiteResponse.BnbOwnerId)},
                 name AS {nameof(SiteResponse.Name)},
                 description AS {nameof(SiteResponse.Description)},
                 address_street AS {nameof(SiteResponse.Street)},
                 address_suburb AS {nameof(SiteResponse.Suburb)},
                 address_city AS {nameof(SiteResponse.City)},
                 address_state AS {nameof(SiteResponse.State)},
                 address_post_code AS {nameof(SiteResponse.PostCode)},
                 address_country AS {nameof(SiteResponse.Country)},
                 phone_number AS {nameof(SiteResponse.PhoneNumber)},
                 email AS {nameof(SiteResponse.Email)},
                 status AS {nameof(SiteResponse.Status)}
             FROM property_management.sites
             WHERE id = @SiteId
             """;

        SiteResponse? site = await connection.QuerySingleOrDefaultAsync<SiteResponse>(sql, request);

        if (site is null)
        {
            return Result.Failure<SiteResponse>(SiteErrors.NotFound(request.SiteId));
        }

        return site;
    }
}