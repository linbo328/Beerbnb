using Beerbnb.Common.Application.Data;
using Beerbnb.Identity.Integration;
// ReSharper disable ClassNeverInstantiated.Global

namespace Beerbnb.Notification.Infrastructure.Inbox;

public sealed class UserRegisteredIntegrationEventConsumer(IDbConnectionFactory factory)
    : IntegrationEventConsumer<UserRegisteredIntegrationEvent>(factory);