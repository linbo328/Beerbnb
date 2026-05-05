namespace Beerbnb.Common.Application.Abstractions.Identity;

public interface IUserContext
{
    Guid UserId { get; }
    bool IsAuthenticated { get; }
}
