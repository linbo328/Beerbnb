using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Infrastructure.Outbox;
using Beerbnb.Identity.Integration;
using Beerbnb.Common.Presentation.Endpoints;
using Beerbnb.Reservation.Application.Abstractions.Data;
using Beerbnb.Reservation.Domain.Reservations;
using Beerbnb.Reservation.Infrastructure.Database;
using Beerbnb.Reservation.Infrastructure.Expiry;
using Beerbnb.Reservation.Infrastructure.Inbox;
using Beerbnb.Reservation.Infrastructure.Outbox;
using Beerbnb.Reservation.Infrastructure.Reservations;
using Beerbnb.Reservation.Integration;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace Beerbnb.Reservation.Infrastructure;

public static class ReservationModule
{
    public static void AddIntegrationEventConsumers(IRegistrationConfigurator configure)
    {
        configure.AddConsumer<IntegrationEventConsumer<InventoryHeldIntegrationEvent>>();
        configure.AddConsumer<IntegrationEventConsumer<InventoryRejectedIntegrationEvent>>();
        configure.AddConsumer<IntegrationEventConsumer<BrewCapacityHeldIntegrationEvent>>();
        configure.AddConsumer<IntegrationEventConsumer<BrewCapacityRejectedIntegrationEvent>>();
        configure.AddConsumer<IntegrationEventConsumer<PaymentCapturedIntegrationEvent>>();
        configure.AddConsumer<IntegrationEventConsumer<PaymentFailedIntegrationEvent>>();
        configure.AddConsumer<IntegrationEventConsumer<RefundIssuedIntegrationEvent>>();
        configure.AddConsumer<IntegrationEventConsumer<UserRegisteredIntegrationEvent>>();
        configure.AddConsumer<IntegrationEventConsumer<UserProfileUpdatedIntegrationEvent>>();
    }

    public static IServiceCollection AddReservationModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDomainEventHandlers();
        services.AddIntegrationEventHandlers();
        services.AddInfrastructure(configuration);
        services.AddEndpoints(Presentation.AssemblyReference.Assembly);

        return services;
    }

    private static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ReservationDbContext>((sp, options) =>
            options
                .UseSqlServer(
                    configuration.GetConnectionString("Database"),
                    sqlServerOptions => sqlServerOptions
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.Reservations))
                .AddInterceptors(sp.GetRequiredService<InsertOutboxMessagesInterceptor>())
                .UseSnakeCaseNamingConvention());

        services.AddScoped<IReservationRepository, ReservationRepository>();
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<ReservationDbContext>());

        services.Configure<OutboxOptions>(configuration.GetSection("Reservation:Outbox"));
        services.ConfigureOptions<ConfigureProcessOutboxJob>();
        services.Configure<InboxOptions>(configuration.GetSection("Reservation:Inbox"));
        services.ConfigureOptions<ConfigureProcessInboxJob>();
        services.Configure<ExpiryOptions>(configuration.GetSection("Reservation:Expiry"));
        services.ConfigureOptions<ConfigureProcessExpiryJob>();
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
}
