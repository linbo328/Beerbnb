using Beerbnb.Availability.Infrastructure.Consumers;
using Beerbnb.Availability.Infrastructure.Database;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Beerbnb.Availability.Infrastructure;

public static class AvailabilityModule
{
    public static IServiceCollection AddAvailabilityModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AvailabilityDbContext>(options =>
            options
                .UseSqlServer(
                    configuration.GetConnectionString("Database"),
                    sqlServerOptions => sqlServerOptions
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.Availability))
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
