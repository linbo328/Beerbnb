using Beerbnb.Payment.Infrastructure.Consumers;
using Beerbnb.Payment.Infrastructure.Database;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Beerbnb.Payment.Infrastructure;

public static class PaymentModule
{
    public static IServiceCollection AddPaymentModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<PaymentDbContext>(options =>
            options
                .UseSqlServer(
                    configuration.GetConnectionString("Database"),
                    sqlServerOptions => sqlServerOptions
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.Payment))
                .UseSnakeCaseNamingConvention());

        services.Configure<PaymentProcessingOptions>(configuration.GetSection("Payment:Processing"));
        services.AddSingleton<IValidateOptions<PaymentProcessingOptions>, PaymentProcessingOptionsValidator>();

        return services;
    }

    public static void AddIntegrationEventConsumers(IRegistrationConfigurator configure)
    {
        configure.AddConsumer<ReservationPendingPaymentIntegrationEventConsumer>();
        configure.AddConsumer<ReservationCancelledIntegrationEventConsumer>();
    }
}
