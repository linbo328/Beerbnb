using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Ingress.Endpoints;
using Beerbnb.Search.Application.Documents;
using Beerbnb.Search.Application.Search;
using Beerbnb.Search.Infrastructure.Database;
using Beerbnb.Search.Infrastructure.Inbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;
using Wolverine;

namespace Beerbnb.Search.Infrastructure;

public static class SearchModule
{
    public static IServiceCollection AddSearchModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddIntegrationEventHandlers();

        services.AddInfrastructure(configuration);

        services.AddEndpoints(Beerbnb.Search.Ingress.AssemblyReference.Assembly);

        services.AddScoped<ISearchDocumentWriter, SearchDocumentWriter>();

        return services;
    }

    public static void ConfigureWolverine(WolverineOptions options)
    {
        options.Discovery.IncludeType<BnbListingCreatedIntegrationEventConsumer>();
        options.Discovery.IncludeType<BnbListingUpdatedIntegrationEventConsumer>();
        options.Discovery.IncludeType<BnbListingActivatedIntegrationEventConsumer>();
        options.Discovery.IncludeType<BnbListingDeactivatedIntegrationEventConsumer>();
        options.Discovery.IncludeType<BnbListingPriceChangedIntegrationEventConsumer>();
        options.Discovery.IncludeType<SiteCreatedIntegrationEventConsumer>();
        options.Discovery.IncludeType<BreweryCreatedIntegrationEventConsumer>();
        options.Discovery.IncludeType<BeerAddedToBreweryIntegrationEventConsumer>();
        options.Discovery.IncludeType<BeerRemovedFromBreweryIntegrationEventConsumer>();
    }

    private static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<SearchDbContext>(options =>
            options
                .UseSqlServer(
                    configuration.GetConnectionString("Database"),
                    sqlServerOptions => sqlServerOptions
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.Search))
                .UseSnakeCaseNamingConvention());

        services.Configure<InboxOptions>(configuration.GetSection("Search:Inbox"));

        services.ConfigureOptions<ConfigureProcessInboxJob>();

        services.Configure<MongoOptions>(configuration.GetSection("Search:Mongo"));

        services.AddSingleton<IMongoClient>(sp =>
        {
            var options = sp.GetRequiredService<IOptions<MongoOptions>>().Value;
            BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));
            return new MongoClient(options.ConnectionString);
        });

        services.AddSingleton(sp =>
        {
            var options = sp.GetRequiredService<IOptions<MongoOptions>>().Value;
            var client = sp.GetRequiredService<IMongoClient>();
            var database = client.GetDatabase(options.Database);

            var collection = database.GetCollection<SearchDocument>("search_documents");

            var indexBuilder = Builders<SearchDocument>.IndexKeys;
            collection.Indexes.CreateOne(
                new CreateIndexModel<SearchDocument>(
                    indexBuilder.Combine(
                        indexBuilder.Ascending(d => d.Location!.City),
                        indexBuilder.Ascending(d => d.Type))));
            collection.Indexes.CreateOne(
                new CreateIndexModel<SearchDocument>(
                    indexBuilder.Text(d => d.Name).Text(d => d.Description)));

            return collection;
        });
    }

    private static void AddIntegrationEventHandlers(this IServiceCollection services)
    {
        Type[] integrationEventHandlers = Beerbnb.Search.Ingress.AssemblyReference.Assembly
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
