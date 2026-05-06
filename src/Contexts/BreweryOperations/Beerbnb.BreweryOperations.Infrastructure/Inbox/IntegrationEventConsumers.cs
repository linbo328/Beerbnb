using Beerbnb.Common.Application.Data;
using Beerbnb.PropertyManagement.Integration;

// ReSharper disable ClassNeverInstantiated.Global

namespace Beerbnb.BreweryOperations.Infrastructure.Inbox;

// facade classes for Wolverine registration 

public sealed class SiteCreatedIntegrationEventConsumer(IDbConnectionFactory factory)
: IntegrationEventConsumer<SiteCreatedIntegrationEvent>(factory);