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
using Beerbnb.Common.Ingress.Endpoints;
using Beerbnb.Identity.Infrastructure;
using Beerbnb.PropertyManagement.Infrastructure;
using Beerbnb.Reviews.Infrastructure;
using Beerbnb.Search.Infrastructure;
using HealthChecks.UI.Client;
using JasperFx.Resources;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Serilog;
using Wolverine;
using Wolverine.RabbitMQ;
using Wolverine.SqlServer;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, loggerConfig) => loggerConfig.ReadFrom.Configuration(context.Configuration));

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

Assembly[] moduleApplicationAssemblies = [
    Beerbnb.Booking.Application.AssemblyReference.Assembly,
    Beerbnb.BreweryOperations.Application.AssemblyReference.Assembly,
    Beerbnb.Notification.Application.AssemblyReference.Assembly,
    Beerbnb.Identity.Application.AssemblyReference.Assembly,
    Beerbnb.PropertyManagement.Application.AssemblyReference.Assembly,
    Beerbnb.Reviews.Application.AssemblyReference.Assembly,
    Beerbnb.Search.Application.AssemblyReference.Assembly
    ];

builder.Services.AddApplication(moduleApplicationAssemblies);

string databaseConnectionString = builder.Configuration.GetConnectionStringOrThrow("Database");
string redisConnectionString = builder.Configuration.GetConnectionStringOrThrow("Cache");
string rabbitMqConnectionString = builder.Configuration.GetConnectionStringOrThrow("Queue");

builder.Services.AddInfrastructure(
    DiagnosticsConfig.ServiceName,
    databaseConnectionString,
    redisConnectionString,
    rabbitMqConnectionString);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerDocumentation();

builder.Host.UseWolverine(options =>
{
    options.PersistMessagesWithSqlServer(databaseConnectionString);

    options.UseRabbitMq(rabbitMqConnectionString)
        .AutoProvision()
        .UseConventionalRouting();

    options.Services.AddResourceSetupOnStartup();
    
    options.Policies.DisableConventionalLocalRouting();

    options.MultipleHandlerBehavior = MultipleHandlerBehavior.Separated;
    
    options.Durability.MessageIdentity = MessageIdentity.IdAndDestination;
    options.Durability.Mode = DurabilityMode.Solo;

    NotificationModule.ConfigureWolverine(options);
    BreweryOperationsModule.ConfigureWolverine(options);
    PropertyManagementModule.ConfigureWolverine(options);
    SearchModule.ConfigureWolverine(options);
});

Uri keyCloakHealthUrl = builder.Configuration.GetKeyCloakHealthUrl();

builder.Services.AddHealthChecks()
    .AddSqlServer(databaseConnectionString)
    .AddRedis(redisConnectionString)
    .AddKeyCloak(keyCloakHealthUrl);

builder.Configuration.AddContexts(["identity", "notification", "booking", "propertymanagement", "reviews", "breweryoperations", "search"]);

builder.Services.AddUsersModule(builder.Configuration);
builder.Services.AddNotificationModule(builder.Configuration);
builder.Services.AddBookingsModule(builder.Configuration);
builder.Services.AddPropertyManagementModule(builder.Configuration);
builder.Services.AddReviewsModule(builder.Configuration);
builder.Services.AddBreweryOperationsModule(builder.Configuration);
builder.Services.AddSearchModule(builder.Configuration);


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
