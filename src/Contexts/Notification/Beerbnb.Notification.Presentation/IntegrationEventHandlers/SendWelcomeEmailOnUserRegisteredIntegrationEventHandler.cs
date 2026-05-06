using Beerbnb.Common.Application.EventBus;
using Beerbnb.Identity.Integration;
using Beerbnb.Notification.Application.Abstractions.Email;

namespace Beerbnb.Notification.Presentation.IntegrationEventHandlers;

internal sealed class SendWelcomeEmailOnUserRegisteredIntegrationEventHandler(
    IWelcomeEmailService welcomeEmailService)
    : IntegrationEventHandler<UserRegisteredIntegrationEvent>
{
    public override async Task Handle(
        UserRegisteredIntegrationEvent integrationEvent,
        CancellationToken cancellationToken = default)
    {
        await welcomeEmailService.SendWelcomeEmailAsync(
            integrationEvent.Email,
            integrationEvent.FirstName,
            integrationEvent.LastName,
            cancellationToken);
    }
}
