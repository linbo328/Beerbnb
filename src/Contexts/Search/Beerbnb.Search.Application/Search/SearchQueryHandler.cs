using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Search.Application.Documents;
using MongoDB.Driver;

namespace Beerbnb.Search.Application.Search;

internal sealed class SearchQueryHandler(IMongoCollection<SearchDocument> collection)
    : IQueryHandler<SearchQuery, SearchResponse>
{
    public async Task<Result<SearchResponse>> Handle(SearchQuery query, CancellationToken cancellationToken)
    {
        var filter = BuildFilter(query);

        long total = await collection.CountDocumentsAsync(filter, cancellationToken: cancellationToken);

        int page = Math.Max(1, query.Page);
        int pageSize = Math.Clamp(query.PageSize, 1, 50);
        int skip = (page - 1) * pageSize;

        var items = await collection.Find(filter)
            .SortByDescending(d => d.Id)
            .Skip(skip)
            .Limit(pageSize)
            .ToListAsync(cancellationToken);

        return new SearchResponse(items, (int)total, page, pageSize);
    }

    private static FilterDefinition<SearchDocument> BuildFilter(SearchQuery query)
    {
        var filters = new List<FilterDefinition<SearchDocument>>();

        if (!string.IsNullOrWhiteSpace(query.Type))
        {
            filters.Add(Builders<SearchDocument>.Filter.Eq(d => d.Type, query.Type));
        }

        filters.Add(Builders<SearchDocument>.Filter.Eq(d => d.Status, "Active"));

        if (!string.IsNullOrWhiteSpace(query.City))
        {
            filters.Add(
                Builders<SearchDocument>.Filter.Eq(d => d.Location!.City, query.City));
        }

        var baseFilter = Builders<SearchDocument>.Filter.And(filters);

        if (!string.IsNullOrWhiteSpace(query.Q))
        {
            var textFilter = Builders<SearchDocument>.Filter.Or(
                Builders<SearchDocument>.Filter.Regex(d => d.Name, new MongoDB.Bson.BsonRegularExpression(query.Q, "i")),
                Builders<SearchDocument>.Filter.Regex(d => d.Description, new MongoDB.Bson.BsonRegularExpression(query.Q, "i")),
                Builders<SearchDocument>.Filter.ElemMatch(d => d.Beers,
                    Builders<SearchBeer>.Filter.Regex(b => b.Name, new MongoDB.Bson.BsonRegularExpression(query.Q, "i")))
            );

            return Builders<SearchDocument>.Filter.And(baseFilter, textFilter);
        }

        return baseFilter;
    }
}
