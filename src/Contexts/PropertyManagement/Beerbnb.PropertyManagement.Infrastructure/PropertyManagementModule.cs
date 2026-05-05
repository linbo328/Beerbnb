using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Infrastructure.Outbox;
using Beerbnb.Common.Presentation.Endpoints;
using Beerbnb.Identity.Integration;
using Beerbnb.PropertyManagement.Application.Abstractions.Data;
using Beerbnb.PropertyManagement.Domain.BnbOwners;
using Beerbnb.PropertyManagement.Domain.Listings;
using Beerbnb.PropertyManagement.Domain.Sites;
using Beerbnb.PropertyManagement.Infrastructure.BnbOwners;
using Beerbnb.PropertyManagement.Infrastructure.Database;
using Beerbnb.PropertyManagement.Infrastructure.Inbox;
using Beerbnb.PropertyManagement.Infrastructure.Listings;
using Beerbnb.PropertyManagement.Infrastructure.Outbox;
using Beerbnb.PropertyManagement.Infrastructure.Sites;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace Beerbnb.PropertyManagement.Infrastructure;

public static class PropertyManagementModule
{
    public static IServiceCollection AddPropertyManagementModule(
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
        services.AddDbContext<PropertyManagementDbContext>((sp, options) =>
            options
                .UseSqlServer(
                    configuration.GetConnectionString("Database"),
                    sqlServerOptions => sqlServerOptions
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.PropertyManagement))
                .AddInterceptors(sp.GetRequiredService<InsertOutboxMessagesInterceptor>())
                .UseSnakeCaseNamingConvention());

        services.AddScoped<IBnbListingRepository, BnbListingRepository>();

        services.AddScoped<ISiteRepository, SiteRepository>();

        services.AddScoped<IBnbOwnerRepository, BnbOwnerRepository>();

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<PropertyManagementDbContext>());

        services.Configure<OutboxOptions>(configuration.GetSection("PropertyManagement:Outbox"));

        services.ConfigureOptions<ConfigureProcessOutboxJob>();

        services.Configure<InboxOptions>(configuration.GetSection("PropertyManagement:Inbox"));

        services.ConfigureOptions<ConfigureProcessInboxJob>();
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

    public static void AddIntegrationEventConsumers(IRegistrationConfigurator configure)
    {
        configure.AddConsumer<IntegrationEventConsumer<UserRegisteredIntegrationEvent>>();
        configure.AddConsumer<IntegrationEventConsumer<UserProfileUpdatedIntegrationEvent>>();
    }
}
