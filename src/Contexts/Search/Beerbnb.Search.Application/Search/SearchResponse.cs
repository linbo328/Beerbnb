using Beerbnb.Search.Application.Documents;

namespace Beerbnb.Search.Application.Search;

public sealed record SearchResponse(
    IReadOnlyCollection<SearchDocument> Items,
    int Total,
    int Page,
    int PageSize);
