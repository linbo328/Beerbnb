using System.Diagnostics.CodeAnalysis;

namespace Beerbnb.Common.Application.Messaging;

[SuppressMessage("Major Code Smell", "S2326:Unused type parameters should be removed")]
public interface IQuery<TResponse>;
