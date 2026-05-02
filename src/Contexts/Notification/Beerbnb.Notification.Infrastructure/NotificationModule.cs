using System.Net.Mail;
using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Presentation.Endpoints;
using Beerbnb.Identity.Integration;
using Beerbnb.Reservation.Integration;
using Beerbnb.Notification.Application.Abstractions.Email;
using Beerbnb.Notification.Application.Abstractions.Notifications;
using Beerbnb.Notification.Infrastructure.Database;
using Beerbnb.Notification.Infrastructure.Email;
using Beerbnb.Notification.Infrastructure.Inbox;
using Beerbnb.Notification.Infrastructure.Notifications;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Beerbnb.Notification.Infrastructure;

public static class NotificationModule
{
    public static IServiceCollection AddNotificationModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddIntegrationEventHandlers();
        services.AddInfrastructure(configuration);
        services.AddEndpoints(Presentation.AssemblyReference.Assembly);

        return services;
    }

    public static void AddIntegrationEventConsumers(IRegistrationConfigurator configure)
    {
        configure.AddConsumer<IntegrationEventConsumer<UserRegisteredIntegrationEvent>>();
        configure.AddConsumer<IntegrationEventConsumer<ReservationConfirmedIntegrationEvent>>();
        configure.AddConsumer<IntegrationEventConsumer<ReservationCancelledIntegrationEvent>>();
        configure.AddConsumer<IntegrationEventConsumer<ReservationExpiredIntegrationEvent>>();
        configure.AddConsumer<IntegrationEventConsumer<PaymentFailedIntegrationEvent>>();
        configure.AddConsumer<IntegrationEventConsumer<RefundIssuedIntegrationEvent>>();
    }

    private static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        IConfigurationSection emailSection = configuration.GetSection("Notification:Email");

        services.Configure<EmailOptions>(emailSection);

        EmailOptions emailOptions = emailSection.Get<EmailOptions>() ?? new EmailOptions();

        services.AddDbContext<NotificationDbContext>(options =>
            options
                .UseSqlServer(
                    configuration.GetConnectionString("Database"),
                    sqlServerOptions => sqlServerOptions
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.Notification))
                .UseSnakeCaseNamingConvention());

        services
            .AddFluentEmail(emailOptions.FromEmail, emailOptions.FromName)
            .AddSmtpSender(() => new SmtpClient(emailOptions.Smtp.Host, emailOptions.Smtp.Port)
            {
                EnableSsl = emailOptions.Smtp.UseSsl,
                DeliveryMethod = SmtpDeliveryMethod.Network
            });

        services.AddScoped<IWelcomeEmailService, WelcomeEmailService>();
        services.AddScoped<INotificationAuditStore, NotificationAuditStore>();

        services.Configure<InboxOptions>(configuration.GetSection("Notification:Inbox"));
        services.ConfigureOptions<ConfigureProcessInboxJob>();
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
