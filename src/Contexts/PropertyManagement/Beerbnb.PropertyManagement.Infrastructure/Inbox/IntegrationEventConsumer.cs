using System.Data.Common;
using Beerbnb.Common.Application.Data;
using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Infrastructure.Inbox;
using Beerbnb.Common.Infrastructure.Serialization;
using Dapper;
using Newtonsoft.Json;

namespace Beerbnb.PropertyManagement.Infrastructure.Inbox;

public abstract class IntegrationEventConsumer<TIntegrationEvent>(IDbConnectionFactory dbConnectionFactory)
    where TIntegrationEvent : IntegrationEvent
{
    public async Task Handle(TIntegrationEvent integrationEvent)
    {
        await using DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();

        

        var inboxMessage = new InboxMessage
        {
            Id = integrationEvent.Id,
            Type = integrationEvent.GetType().Name,
            Content = JsonConvert.SerializeObject(integrationEvent, SerializerSettings.Instance),
            OccurredOnUtc = integrationEvent.OccurredOnUtc
        };

        const string sql =
            """
            INSERT INTO property_management.inbox_messages(id, type, content, occurred_on_utc)
            VALUES (@Id, @Type, @Content, @OccurredOnUtc)
            """;

        await connection.ExecuteAsync(sql, inboxMessage);
    }
}
