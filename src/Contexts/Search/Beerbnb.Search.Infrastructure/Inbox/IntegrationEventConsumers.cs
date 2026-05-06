using Beerbnb.BreweryOperations.Integration;
using Beerbnb.Common.Application.Data;
using Beerbnb.PropertyManagement.Integration;

namespace Beerbnb.Search.Infrastructure.Inbox;

public sealed class BnbListingCreatedIntegrationEventConsumer(IDbConnectionFactory factory)
    : IntegrationEventConsumer<BnbListingCreatedIntegrationEvent>(factory);

public sealed class BnbListingUpdatedIntegrationEventConsumer(IDbConnectionFactory factory)
    : IntegrationEventConsumer<BnbListingUpdatedIntegrationEvent>(factory);

public sealed class BnbListingActivatedIntegrationEventConsumer(IDbConnectionFactory factory)
    : IntegrationEventConsumer<BnbListingActivatedIntegrationEvent>(factory);

public sealed class BnbListingDeactivatedIntegrationEventConsumer(IDbConnectionFactory factory)
    : IntegrationEventConsumer<BnbListingDeactivatedIntegrationEvent>(factory);

public sealed class BnbListingPriceChangedIntegrationEventConsumer(IDbConnectionFactory factory)
    : IntegrationEventConsumer<BnbListingPriceChangedIntegrationEvent>(factory);

public sealed class SiteCreatedIntegrationEventConsumer(IDbConnectionFactory factory)
    : IntegrationEventConsumer<SiteCreatedIntegrationEvent>(factory);

public sealed class BreweryCreatedIntegrationEventConsumer(IDbConnectionFactory factory)
    : IntegrationEventConsumer<BreweryCreatedIntegrationEvent>(factory);

public sealed class BeerAddedToBreweryIntegrationEventConsumer(IDbConnectionFactory factory)
    : IntegrationEventConsumer<BeerAddedToBreweryIntegrationEvent>(factory);

public sealed class BeerRemovedFromBreweryIntegrationEventConsumer(IDbConnectionFactory factory)
    : IntegrationEventConsumer<BeerRemovedFromBreweryIntegrationEvent>(factory);
