namespace Beerbnb.Notification.Application.Abstractions.Email;

public interface IWelcomeEmailService
{
    Task SendWelcomeEmailAsync(
        string email,
        string firstName,
        string lastName,
        CancellationToken cancellationToken = default);
}
