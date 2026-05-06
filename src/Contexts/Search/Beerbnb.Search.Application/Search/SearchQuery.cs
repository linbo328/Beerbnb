using Beerbnb.Common.Application.Messaging;
using Beerbnb.Search.Application.Documents;

namespace Beerbnb.Search.Application.Search;

public sealed record SearchQuery(
    string? Q,
    string? City,
    string? Type,
    int Page = 1,
    int PageSize = 20) : IQuery<SearchResponse>;
