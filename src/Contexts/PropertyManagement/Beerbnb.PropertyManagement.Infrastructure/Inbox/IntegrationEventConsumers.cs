using Beerbnb.Common.Application.Data;
using Beerbnb.Identity.Integration;
// ReSharper disable ClassNeverInstantiated.Global

namespace Beerbnb.PropertyManagement.Infrastructure.Inbox;

// facade classes for Wolverine registration 

public sealed class UserRegisteredIntegrationEventConsumer(IDbConnectionFactory factory)
: IntegrationEventConsumer<UserRegisteredIntegrationEvent>(factory);

public sealed class UserProfileUpdatedIntegrationEventConsumer(IDbConnectionFactory factory)
: IntegrationEventConsumer<UserProfileUpdatedIntegrationEvent>(factory);