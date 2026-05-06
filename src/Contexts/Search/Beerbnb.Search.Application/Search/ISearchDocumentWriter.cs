using Beerbnb.Search.Application.Documents;

namespace Beerbnb.Search.Application.Search;

public interface ISearchDocumentWriter
{
    Task UpsertAsync(SearchDocument document, CancellationToken cancellationToken = default);
    Task UpdateFieldAsync(Guid documentId, Action<SearchDocument> update, CancellationToken cancellationToken = default);
}
