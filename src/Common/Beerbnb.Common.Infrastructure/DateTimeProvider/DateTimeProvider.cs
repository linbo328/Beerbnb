using Beerbnb.Common.Application.DateTimeProvider;

namespace Beerbnb.Common.Infrastructure.DateTimeProvider;

internal sealed class DateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}
