using System.Reflection;
using Beerbnb.Api.Extensions;
using Beerbnb.Api.Middleware;
using Beerbnb.Api.OpenTelemetry;
using Beerbnb.Booking.Infrastructure;
using Beerbnb.BreweryOperations.Infrastructure;
using Beerbnb.Notification.Infrastructure;
using Beerbnb.Common.Application;
using Beerbnb.Common.Infrastructure;
using Beerbnb.Common.Infrastructure.Configuration;
using Beerbnb.Common.Presentation.Endpoints;
using Beerbnb.Identity.Infrastructure;
using Beerbnb.PropertyManagement.Infrastructure;
using Beerbnb.Reviews.Infrastructure;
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
    Beerbnb.Booking.Application.AssemblyReference.Assembly,
    Beerbnb.BreweryOperations.Application.AssemblyReference.Assembly,
    Beerbnb.Notification.Application.AssemblyReference.Assembly,
    Beerbnb.Identity.Application.AssemblyReference.Assembly,
    Beerbnb.PropertyManagement.Application.AssemblyReference.Assembly,
    Beerbnb.Reviews.Application.AssemblyReference.Assembly
    ];

builder.Services.AddApplication(moduleApplicationAssemblies);

string databaseConnectionString = builder.Configuration.GetConnectionStringOrThrow("Database");
string redisConnectionString = builder.Configuration.GetConnectionStringOrThrow("Cache");
string rabbitMqConnectionString = builder.Configuration.GetConnectionStringOrThrow("Queue");

builder.Services.AddInfrastructure(
    DiagnosticsConfig.ServiceName,
    [
        NotificationModule.AddIntegrationEventConsumers,
        PropertyManagementModule.AddIntegrationEventConsumers
    ],
    databaseConnectionString,
    redisConnectionString,
    rabbitMqConnectionString);

Uri keyCloakHealthUrl = builder.Configuration.GetKeyCloakHealthUrl();

builder.Services.AddHealthChecks()
    .AddSqlServer(databaseConnectionString)
    .AddRedis(redisConnectionString)
    .AddKeyCloak(keyCloakHealthUrl);

builder.Configuration.AddContexts(["identity", "notification", "booking", "propertymanagement", "reviews", "breweryoperations"]);

builder.Services.AddUsersModule(builder.Configuration);
builder.Services.AddNotificationModule(builder.Configuration);
builder.Services.AddBookingsModule(builder.Configuration);
builder.Services.AddPropertyManagementModule(builder.Configuration);
builder.Services.AddReviewsModule(builder.Configuration);
builder.Services.AddBreweryOperationsModule(builder.Configuration);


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

if (app.Environment.IsDevelopment())
{
    app.MapDevSeedEndpoint();
}

app.Run();

namespace Beerbnb.Api
{
    public partial class Program;
}
