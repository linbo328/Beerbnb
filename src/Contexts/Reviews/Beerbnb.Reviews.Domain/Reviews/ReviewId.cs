using Beerbnb.Common.Domain;

namespace Beerbnb.Reviews.Domain.Reviews;

public sealed record ReviewId : TypedId
{
    public ReviewId(Guid value) : base(value)
    {
    }
}