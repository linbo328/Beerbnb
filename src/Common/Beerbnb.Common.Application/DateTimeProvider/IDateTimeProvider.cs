namespace Beerbnb.Common.Application.DateTimeProvider;

public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
}
