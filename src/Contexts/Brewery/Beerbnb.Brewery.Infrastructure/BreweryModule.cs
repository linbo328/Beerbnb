using Beerbnb.Brewery.Infrastructure.Consumers;
using Beerbnb.Brewery.Infrastructure.Database;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Beerbnb.Brewery.Infrastructure;

public static class BreweryModule
{
    public static IServiceCollection AddBreweryModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<BreweryDbContext>(options =>
            options
                .UseSqlServer(
                    configuration.GetConnectionString("Database"),
                    sqlServerOptions => sqlServerOptions
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.Brewery))
                .UseSnakeCaseNamingConvention());

        return services;
    }

    public static void AddIntegrationEventConsumers(IRegistrationConfigurator configure)
    {
        configure.AddConsumer<ReservationRequestedIntegrationEventConsumer>();
        configure.AddConsumer<ReservationConfirmedIntegrationEventConsumer>();
        configure.AddConsumer<ReservationCancelledIntegrationEventConsumer>();
        configure.AddConsumer<ReservationExpiredIntegrationEventConsumer>();
    }
}
