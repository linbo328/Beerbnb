using Beerbnb.Payment.Infrastructure.Consumers;
using Beerbnb.Payment.Infrastructure.Database;
using Beerbnb.Payment.Infrastructure.Inbox;
using Beerbnb.Payment.Infrastructure.Outbox;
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
using Microsoft.Extensions.Options;

namespace Beerbnb.Payment.Infrastructure;

public static class PaymentModule
{
    public static IServiceCollection AddPaymentModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<PaymentDbContext>((sp, options) =>
            options
                .UseSqlServer(
                    configuration.GetConnectionString("Database"),
                    sqlServerOptions => sqlServerOptions
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.Payment))
                .AddInterceptors(sp.GetRequiredService<InsertOutboxMessagesInterceptor>())
                .UseSnakeCaseNamingConvention());

        services.Configure<PaymentProcessingOptions>(configuration.GetSection("Payment:Processing"));
        services.AddSingleton<IValidateOptions<PaymentProcessingOptions>, PaymentProcessingOptionsValidator>();
        services.Configure<InboxOptions>(configuration.GetSection("Payment:Inbox"));
        services.ConfigureOptions<ConfigureProcessInboxJob>();
        services.Configure<OutboxOptions>(configuration.GetSection("Payment:Outbox"));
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
        configure.AddConsumer<IntegrationEventConsumer<ReservationPendingPaymentIntegrationEvent>>();
        configure.AddConsumer<IntegrationEventConsumer<ReservationCancelledIntegrationEvent>>();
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
