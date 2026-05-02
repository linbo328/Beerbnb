using Beerbnb.Availability.Infrastructure.Consumers;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;

namespace Beerbnb.Availability.Infrastructure;

public static class AvailabilityModule
{
    public static IServiceCollection AddAvailabilityModule(this IServiceCollection services)
    {
        return services;
    }

    public static void AddIntegrationEventConsumers(IRegistrationConfigurator configure)
    {
        configure.AddConsumer<ReservationRequestedIntegrationEventConsumer>();
    }
}
