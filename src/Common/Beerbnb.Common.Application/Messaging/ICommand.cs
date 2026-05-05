
using System.Diagnostics.CodeAnalysis;

namespace Beerbnb.Common.Application.Messaging;

public interface ICommand;

[SuppressMessage("Major Code Smell", "S2326:Unused type parameters should be removed")]
public interface ICommand<TResponse>;


