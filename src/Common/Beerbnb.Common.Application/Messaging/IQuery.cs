using Beerbnb.Common.Domain;
using MediatR;

namespace Beerbnb.Common.Application.Messaging;

public interface IQuery<TResponse> : IRequest<Result<TResponse>>;
