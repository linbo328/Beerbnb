using Beerbnb.Common.Domain;

namespace Beerbnb.Common.Application.Exceptions;

public sealed class BeerbnbException : Exception
{
    public BeerbnbException(string requestName, Error? error = default, Exception? innerException = default)
        : base("Application exception", innerException)
    {
        RequestName = requestName;
        Error = error;
    }

    public string RequestName { get; }

    public Error? Error { get; }
}
