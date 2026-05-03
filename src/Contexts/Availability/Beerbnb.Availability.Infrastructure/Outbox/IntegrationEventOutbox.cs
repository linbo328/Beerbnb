using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Infrastructure.Outbox;
using Beerbnb.Common.Infrastructure.Serialization;
using Newtonsoft.Json;

namespace Beerbnb.Availability.Infrastructure.Outbox;

internal interface IIntegrationEventOutbox
{
    void Add(IntegrationEvent integrationEvent);
}

internal sealed class IntegrationEventOutbox(Database.AvailabilityDbContext dbContext) : IIntegrationEventOutbox
{
    public void Add(IntegrationEvent integrationEvent)
    {
        dbContext.Set<OutboxMessage>().Add(new OutboxMessage
        {
            Id = integrationEvent.Id,
            Type = integrationEvent.GetType().Name,
            Content = JsonConvert.SerializeObject(integrationEvent, SerializerSettings.Instance),
            OccurredOnUtc = integrationEvent.OccurredOnUtc
        });
    }
}
