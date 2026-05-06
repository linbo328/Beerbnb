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
using Beerbnb.Common.Presentation.Endpoints;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Wolverine;

namespace Beerbnb.BreweryOperations.Infrastructure;

public static class BreweryOperationsModule
{
    public static IServiceCollection AddBreweryOperationsModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDomainEventHandlers();

        services.AddIntegrationEventHandlers();

        services.AddInfrastructure(configuration);

        services.AddEndpoints(Presentation.AssemblyReference.Assembly);

        return services;
    }

    private static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<BreweryOperationsDbContext>((sp, options) =>
            options
                .UseSqlServer(
                    configuration.GetConnectionString("Database"),
                    sqlOptions => sqlOptions
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.BreweryOperations))
                .AddInterceptors(sp.GetRequiredService<InsertOutboxMessagesInterceptor>())
                .UseSnakeCaseNamingConvention());

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<BreweryOperationsDbContext>());

        services.AddScoped<IBeerRepository, BeerRepository>();
        services.AddScoped<IBreweryRepository, BreweryRepository>();

        services.Configure<OutboxOptions>(configuration.GetSection("BreweryOperations:Outbox"));

        services.ConfigureOptions<ConfigureProcessOutboxJob>();

        services.Configure<InboxOptions>(configuration.GetSection("BreweryOperations:Inbox"));

        services.ConfigureOptions<ConfigureProcessInboxJob>();

        services.AddScoped<InsertOutboxMessagesInterceptor>();
    }

    private static void AddDomainEventHandlers(this IServiceCollection services)
    {
        Type[] domainEventHandlers = Application.AssemblyReference.Assembly
            .GetTypes()
            .Where(t => t.IsAssignableTo(typeof(IDomainEventHandler)))
            .ToArray();

        foreach (Type domainEventHandler in domainEventHandlers)
        {
            services.TryAddScoped(domainEventHandler);

            Type domainEvent = domainEventHandler
                .GetInterfaces()
                .Single(i => i.IsGenericType)
                .GetGenericArguments()
                .Single();

            Type closedIdempotentHandler = typeof(IdempotentDomainEventHandler<>).MakeGenericType(domainEvent);

            services.Decorate(domainEventHandler, closedIdempotentHandler);
        }
    }

    private static void AddIntegrationEventHandlers(this IServiceCollection services)
    {
        Type[] integrationEventHandlers = Presentation.AssemblyReference.Assembly
            .GetTypes()
            .Where(t => t.IsAssignableTo(typeof(IIntegrationEventHandler)))
            .ToArray();

        foreach (Type integrationEventHandler in integrationEventHandlers)
        {
            services.TryAddScoped(integrationEventHandler);

            Type integrationEvent = integrationEventHandler
                .GetInterfaces()
                .Single(i => i.IsGenericType)
                .GetGenericArguments()
                .Single();

            Type closedIdempotentHandler =
                typeof(IdempotentIntegrationEventHandler<>).MakeGenericType(integrationEvent);

            services.Decorate(integrationEventHandler, closedIdempotentHandler);
        }
    }

    public static void ConfigureWolverine(WolverineOptions options)
    {
        options.Discovery.IncludeType<SiteCreatedIntegrationEventConsumer>();
    }
}