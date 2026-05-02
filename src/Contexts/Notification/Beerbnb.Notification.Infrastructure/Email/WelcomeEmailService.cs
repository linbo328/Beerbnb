using Beerbnb.Notification.Application.Abstractions.Email;
using FluentEmail.Core;
using Microsoft.Extensions.Logging;

namespace Beerbnb.Notification.Infrastructure.Email;

internal sealed class WelcomeEmailService(
    IFluentEmailFactory emailFactory,
    ILogger<WelcomeEmailService> logger) : IWelcomeEmailService
{
    public async Task SendWelcomeEmailAsync(
        string email,
        string firstName,
        string lastName,
        CancellationToken cancellationToken = default)
    {
        string displayName = string.Join(" ", new[] { firstName, lastName }.Where(x => !string.IsNullOrWhiteSpace(x))).Trim();
        string greetingName = string.IsNullOrWhiteSpace(displayName) ? "there" : displayName;

        var response = await emailFactory
            .Create()
            .To(email, displayName)
            .Subject("Welcome to Beerbnb")
            .Body($"""
                   Hi {greetingName},

                   Welcome to Beerbnb. Your account has been created successfully and you can now sign in and start using the platform.

                   Regards,
                   Beerbnb
                   """)
            .SendAsync(cancellationToken);

        if (!response.Successful)
        {
            string errors = string.Join("; ", response.ErrorMessages);
            logger.LogError("Failed to send welcome email to {Email}. Errors: {Errors}", email, errors);
            throw new InvalidOperationException($"Failed to send welcome email to {email}. {errors}");
        }
    }
}
