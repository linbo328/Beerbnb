using System.Data.Common;
using Beerbnb.Common.Application.Data;
using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Infrastructure.Inbox;
using Beerbnb.Common.Infrastructure.Serialization;
using Dapper;
using MassTransit;
using Newtonsoft.Json;

namespace Beerbnb.PropertyManagement.Infrastructure.Inbox;

internal sealed class IntegrationEventConsumer<TIntegrationEvent>(IDbConnectionFactory dbConnectionFactory)
    : IConsumer<TIntegrationEvent>
    where TIntegrationEvent : IntegrationEvent
{
    public async Task Consume(ConsumeContext<TIntegrationEvent> context)
    {
        await using DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();

        TIntegrationEvent integrationEvent = context.Message;

        var inboxMessage = new InboxMessage
        {
            Id = integrationEvent.Id,
            Type = integrationEvent.GetType().Name,
            CorrelationId = context.CorrelationId,
            ConversationId = context.ConversationId,
            Content = JsonConvert.SerializeObject(integrationEvent, SerializerSettings.Instance),
            OccurredOnUtc = integrationEvent.OccurredOnUtc
        };

        const string sql =
            """
            INSERT INTO property_management.inbox_messages(id, type, correlation_id, conversation_id, content, occurred_on_utc)
            VALUES (@Id, @Type, @CorrelationId, @ConversationId, @Content, @OccurredOnUtc)
            """;

        await connection.ExecuteAsync(sql, inboxMessage);
    }
}
