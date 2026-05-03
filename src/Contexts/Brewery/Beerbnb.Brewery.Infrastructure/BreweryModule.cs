using Beerbnb.Brewery.Infrastructure.Database;
using Beerbnb.Brewery.Infrastructure.Inbox;
using Beerbnb.Brewery.Infrastructure.Outbox;
using Beerbnb.Brewery.Application.Abstraction.Data;
using Beerbnb.Brewery.Domain.BrewCapacityHolds;
using Beerbnb.Brewery.Infrastructure.BrewCapacityHolds;
using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Infrastructure.Outbox;
using Beerbnb.Reservation.Integration;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Beerbnb.Brewery.Infrastructure;

public static class BreweryModule
{
    public static IServiceCollection AddBreweryModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<BreweryDbContext>((sp, options) =>
            options
                .UseSqlServer(
                    configuration.GetConnectionString("Database"),
                    sqlServerOptions => sqlServerOptions
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.Brewery))
                .AddInterceptors(sp.GetRequiredService<InsertOutboxMessagesInterceptor>())
                .UseSnakeCaseNamingConvention());

        services.Configure<InboxOptions>(configuration.GetSection("Brewery:Inbox"));
        services.ConfigureOptions<ConfigureProcessInboxJob>();
        services.Configure<OutboxOptions>(configuration.GetSection("Brewery:Outbox"));
        services.ConfigureOptions<ConfigureProcessOutboxJob>();
        services.AddScoped<IBrewCapacityHoldRepository, BrewCapacityHoldRepository>();
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<BreweryDbContext>());

        AddDomainEventHandlers(services);
        AddIntegrationEventHandlers(services);

        return services;
    }

    private static void AddDomainEventHandlers(IServiceCollection services)
    {
        Type[] domainEventHandlers = Application.AssemblyReference.Assembly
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
        configure.AddConsumer<IntegrationEventConsumer<ReservationRequestedIntegrationEvent>>();
        configure.AddConsumer<IntegrationEventConsumer<ReservationConfirmedIntegrationEvent>>();
        configure.AddConsumer<IntegrationEventConsumer<ReservationCancelledIntegrationEvent>>();
        configure.AddConsumer<IntegrationEventConsumer<ReservationExpiredIntegrationEvent>>();
    }

    private static void AddIntegrationEventHandlers(IServiceCollection services)
    {
        Type[] integrationEventHandlers = Presentation.AssemblyReference.Assembly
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
