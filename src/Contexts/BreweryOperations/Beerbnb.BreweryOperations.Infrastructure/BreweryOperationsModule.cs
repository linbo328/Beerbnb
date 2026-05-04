using Beerbnb.BreweryOperations.Application.Abstractions.Data;
using Beerbnb.BreweryOperations.Domain.Beers;
using Beerbnb.BreweryOperations.Domain.Breweries;
using Beerbnb.BreweryOperations.Infrastructure.Beers;
using Beerbnb.BreweryOperations.Infrastructure.Breweries;
using Beerbnb.BreweryOperations.Infrastructure.Database;
using Beerbnb.BreweryOperations.Infrastructure.Inbox;
using Beerbnb.BreweryOperations.Infrastructure.Outbox;
using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Infrastructure.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Beerbnb.BreweryOperations.Infrastructure;

public static class BreweryOperationsModule
{
    public static IServiceCollection AddBreweryOperationsModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<BreweryOperationsDbContext>((sp, options) =>
            options
                .UseSqlServer(
                    configuration.GetConnectionString("Database"),
                    sqlOptions => sqlOptions
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.BreweryOperations))
                .UseSnakeCaseNamingConvention());

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<BreweryOperationsDbContext>());

        services.AddScoped<IBeerRepository, BeerRepository>();
        services.AddScoped<IBreweryRepository, BreweryRepository>();

        AddOutbox(services);
        AddInbox(services);

        return services;
    }

    private static void AddOutbox(IServiceCollection services)
    {
        services.ConfigureOptions<ConfigureProcessOutboxJob>();

        services.TryDecorate(typeof(IDomainEventHandler<>), typeof(IdempotentDomainEventHandler<>));

        services.AddScoped<InsertOutboxMessagesInterceptor>();
    }

    private static void AddInbox(IServiceCollection services)
    {
        services.ConfigureOptions<ConfigureProcessInboxJob>();

        services.TryDecorate(typeof(IIntegrationEventHandler<>), typeof(IdempotentIntegrationEventHandler<>));
    }
}