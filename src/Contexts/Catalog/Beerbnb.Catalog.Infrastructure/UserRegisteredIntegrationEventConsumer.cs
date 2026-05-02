using Beerbnb.Catalog.Infrastructure.Database;
using Beerbnb.Catalog.Infrastructure.Owners;
using Beerbnb.Identity.Integration;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.Catalog.Infrastructure;

internal sealed class UserRegisteredIntegrationEventConsumer(CatalogDbContext dbContext)
    : IConsumer<UserRegisteredIntegrationEvent>
{
    public async Task Consume(ConsumeContext<UserRegisteredIntegrationEvent> context)
    {
        UserRegisteredIntegrationEvent message = context.Message;

        if (!message.IsBnbOwner)
        {
            return;
        }

        bool alreadyExists = await dbContext.Owners
            .AnyAsync(x => x.IdentityUserId == message.UserId, context.CancellationToken);

        if (alreadyExists)
        {
            return;
        }

        dbContext.Owners.Add(new Owner
        {
            Id = message.UserId,
            IdentityUserId = message.UserId,
            DisplayName = $"{message.FirstName} {message.LastName}".Trim(),
            Email = message.Email.ToLowerInvariant(),
            IsActive = true,
            CreatedOnUtc = DateTime.UtcNow,
            UpdatedOnUtc = DateTime.UtcNow
        });

        await dbContext.SaveChangesAsync(context.CancellationToken);
    }
}
