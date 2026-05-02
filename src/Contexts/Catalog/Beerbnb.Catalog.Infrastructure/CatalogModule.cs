using Beerbnb.Catalog.Infrastructure.Database;
using Beerbnb.Common.Presentation.Endpoints;
using Beerbnb.Identity.Integration;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Beerbnb.Catalog.Infrastructure;

public static class CatalogModule
{
    public static IServiceCollection AddCatalogModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<CatalogDbContext>(options =>
            options
                .UseSqlServer(
                    configuration.GetConnectionString("Database"),
                    sqlServerOptions => sqlServerOptions
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.Catalog))
                .UseSnakeCaseNamingConvention());

        services.AddEndpoints(AssemblyReference.Assembly);

        return services;
    }

    public static void AddIntegrationEventConsumers(IRegistrationConfigurator configure)
    {
        configure.AddConsumer<UserRegisteredIntegrationEventConsumer>();
    }
}
