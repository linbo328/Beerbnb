using Beerbnb.Search.Application.Documents;
using Beerbnb.Search.Application.Search;
using MongoDB.Driver;

namespace Beerbnb.Search.Infrastructure;

internal sealed class SearchDocumentWriter(IMongoCollection<SearchDocument> collection) : ISearchDocumentWriter
{
    public async Task UpsertAsync(SearchDocument document, CancellationToken cancellationToken = default)
    {
        var filter = Builders<SearchDocument>.Filter.Eq(d => d.Id, document.Id);

        await collection.ReplaceOneAsync(
            filter,
            document,
            new ReplaceOptions { IsUpsert = true },
            cancellationToken);
    }

    public async Task UpdateFieldAsync(Guid documentId, Action<SearchDocument> update, CancellationToken cancellationToken = default)
    {
        var filter = Builders<SearchDocument>.Filter.Eq(d => d.Id, documentId);

        var existing = await collection.Find(filter).FirstOrDefaultAsync(cancellationToken);

        if (existing is not null)
        {
            update(existing);
            await collection.ReplaceOneAsync(filter, existing, cancellationToken: cancellationToken);
        }
    }
}
