namespace Beerbnb.Search.Infrastructure;

internal sealed class MongoOptions
{
    public string ConnectionString { get; init; } = string.Empty;
    public string Database { get; init; } = string.Empty;
}
