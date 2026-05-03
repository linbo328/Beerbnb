using Beerbnb.Catalog.Infrastructure.Database;
using Beerbnb.Catalog.Infrastructure.Owners;
using Beerbnb.Common.Application.EventBus;
using Beerbnb.Identity.Integration;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.Catalog.Infrastructure;

internal sealed class UserRegisteredIntegrationEventConsumer(CatalogDbContext dbContext)
    : IntegrationEventHandler<UserRegisteredIntegrationEvent>
{
    public override async Task Handle(
        UserRegisteredIntegrationEvent message,
        CancellationToken cancellationToken = default)
    {
        if (!message.IsBnbOwner)
        {
            return;
        }

        bool alreadyExists = await dbContext.Owners
            .AnyAsync(x => x.IdentityUserId == message.UserId, cancellationToken);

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

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
