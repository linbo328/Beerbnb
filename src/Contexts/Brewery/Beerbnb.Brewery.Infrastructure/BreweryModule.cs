using Beerbnb.Brewery.Infrastructure.Consumers;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;

namespace Beerbnb.Brewery.Infrastructure;

public static class BreweryModule
{
    public static IServiceCollection AddBreweryModule(this IServiceCollection services)
    {
        return services;
    }

    public static void AddIntegrationEventConsumers(IRegistrationConfigurator configure)
    {
        configure.AddConsumer<ReservationRequestedIntegrationEventConsumer>();
    }
}
