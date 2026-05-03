using Beerbnb.Catalog.Infrastructure.Database;
using Beerbnb.Catalog.Infrastructure.Inbox;
using Beerbnb.Catalog.Infrastructure.Outbox;
using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Infrastructure.Outbox;
using Beerbnb.Common.Presentation.Endpoints;
using Beerbnb.Identity.Integration;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Beerbnb.Catalog.Infrastructure;

public static class CatalogModule
{
    public static IServiceCollection AddCatalogModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<CatalogDbContext>((sp, options) =>
            options
                .UseSqlServer(
                    configuration.GetConnectionString("Database"),
                    sqlServerOptions => sqlServerOptions
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.Catalog))
                .AddInterceptors(sp.GetRequiredService<InsertOutboxMessagesInterceptor>())
                .UseSnakeCaseNamingConvention());

        services.Configure<InboxOptions>(configuration.GetSection("Catalog:Inbox"));
        services.ConfigureOptions<ConfigureProcessInboxJob>();
        services.Configure<OutboxOptions>(configuration.GetSection("Catalog:Outbox"));
        services.ConfigureOptions<ConfigureProcessOutboxJob>();
        AddDomainEventHandlers(services);
        AddIntegrationEventHandlers(services);
        services.AddEndpoints(AssemblyReference.Assembly);

        return services;
    }

    private static void AddDomainEventHandlers(IServiceCollection services)
    {
        Type[] domainEventHandlers = AssemblyReference.Assembly
            .GetTypes()
            .Where(t => t.IsAssignableTo(typeof(IDomainEventHandler)) &&
                        !t.IsAbstract &&
                        !t.IsGenericTypeDefinition &&
                        t != typeof(IdempotentDomainEventHandler<>))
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

    public static void AddIntegrationEventConsumers(IRegistrationConfigurator configure)
    {
        configure.AddConsumer<IntegrationEventConsumer<UserRegisteredIntegrationEvent>>();
    }

    private static void AddIntegrationEventHandlers(IServiceCollection services)
    {
        Type[] integrationEventHandlers = AssemblyReference.Assembly
            .GetTypes()
            .Where(t => t.IsAssignableTo(typeof(IIntegrationEventHandler)) &&
                        !t.IsAbstract &&
                        !t.IsGenericTypeDefinition &&
                        t != typeof(IdempotentIntegrationEventHandler<>))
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
}
