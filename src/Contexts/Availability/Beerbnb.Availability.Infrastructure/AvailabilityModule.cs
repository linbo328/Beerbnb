using Beerbnb.Availability.Infrastructure.Consumers;
using Beerbnb.Availability.Infrastructure.Database;
using Beerbnb.Availability.Infrastructure.Inbox;
using Beerbnb.Availability.Infrastructure.Outbox;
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

namespace Beerbnb.Availability.Infrastructure;

public static class AvailabilityModule
{
    public static IServiceCollection AddAvailabilityModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AvailabilityDbContext>((sp, options) =>
            options
                .UseSqlServer(
                    configuration.GetConnectionString("Database"),
                    sqlServerOptions => sqlServerOptions
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.Availability))
                .AddInterceptors(sp.GetRequiredService<InsertOutboxMessagesInterceptor>())
                .UseSnakeCaseNamingConvention());

        services.Configure<InboxOptions>(configuration.GetSection("Availability:Inbox"));
        services.ConfigureOptions<ConfigureProcessInboxJob>();
        services.Configure<OutboxOptions>(configuration.GetSection("Availability:Outbox"));
        services.ConfigureOptions<ConfigureProcessOutboxJob>();

        AddDomainEventHandlers(services);
        AddIntegrationEventHandlers(services);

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
        configure.AddConsumer<IntegrationEventConsumer<ReservationRequestedIntegrationEvent>>();
        configure.AddConsumer<IntegrationEventConsumer<ReservationConfirmedIntegrationEvent>>();
        configure.AddConsumer<IntegrationEventConsumer<ReservationCancelledIntegrationEvent>>();
        configure.AddConsumer<IntegrationEventConsumer<ReservationExpiredIntegrationEvent>>();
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
