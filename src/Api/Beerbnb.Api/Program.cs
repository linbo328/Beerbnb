using System.Reflection;
using Beerbnb.Api.Extensions;
using Beerbnb.Api.Middleware;
using Beerbnb.Api.OpenTelemetry;
using Beerbnb.Availability.Infrastructure;
using Beerbnb.Brewery.Infrastructure;
using Beerbnb.Catalog.Infrastructure;
using Beerbnb.Notification.Infrastructure;
using Beerbnb.Common.Application;
using Beerbnb.Common.Infrastructure;
using Beerbnb.Common.Infrastructure.Configuration;
using Beerbnb.Common.Presentation.Endpoints;
using Beerbnb.Identity.Infrastructure;
using Beerbnb.Payment.Infrastructure;
using Beerbnb.Reservation.Infrastructure;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Serilog;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, loggerConfig) => loggerConfig.ReadFrom.Configuration(context.Configuration));

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerDocumentation();

Assembly[] moduleApplicationAssemblies = [
    Beerbnb.Notification.Application.AssemblyReference.Assembly,
    Beerbnb.Identity.Application.AssemblyReference.Assembly,
    Beerbnb.Reservation.Application.AssemblyReference.Assembly,
    Beerbnb.Brewery.Application.AssemblyReference.Assembly
    ];

builder.Services.AddApplication(moduleApplicationAssemblies);

string databaseConnectionString = builder.Configuration.GetConnectionStringOrThrow("Database");
string redisConnectionString = builder.Configuration.GetConnectionStringOrThrow("Cache");

builder.Services.AddInfrastructure(
    DiagnosticsConfig.ServiceName,
    [
        NotificationModule.AddIntegrationEventConsumers,
        AvailabilityModule.AddIntegrationEventConsumers,
        BreweryModule.AddIntegrationEventConsumers,
        PaymentModule.AddIntegrationEventConsumers,
        ReservationModule.AddIntegrationEventConsumers,
        CatalogModule.AddIntegrationEventConsumers
    ],
    databaseConnectionString,
    redisConnectionString);

Uri keyCloakHealthUrl = builder.Configuration.GetKeyCloakHealthUrl();

builder.Services.AddHealthChecks()
    .AddSqlServer(databaseConnectionString)
    .AddRedis(redisConnectionString)
    .AddKeyCloak(keyCloakHealthUrl);

builder.Configuration.AddContexts(["identity", "notification", "reservation", "payment", "availability", "brewery", "catalog"]);

builder.Services.AddUsersModule(builder.Configuration);
builder.Services.AddNotificationModule(builder.Configuration);
builder.Services.AddReservationModule(builder.Configuration);
builder.Services.AddAvailabilityModule(builder.Configuration);
builder.Services.AddBreweryModule(builder.Configuration);
builder.Services.AddPaymentModule(builder.Configuration);
builder.Services.AddCatalogModule(builder.Configuration);

WebApplication app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    app.ApplyMigrations();
}

app.MapHealthChecks("health", new HealthCheckOptions
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});

app.UseLogContext();

app.UseSerilogRequestLogging();

app.UseExceptionHandler();

app.UseAuthentication();

app.UseAuthorization();

app.MapEndpoints();

app.Run();

namespace Beerbnb.Api
{
    public partial class Program;
}
