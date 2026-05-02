using Beerbnb.Availability.Infrastructure.Database;
using Beerbnb.Brewery.Infrastructure.Database;
using Beerbnb.Catalog.Infrastructure.Database;
using Beerbnb.Identity.Infrastructure.Database;
using Beerbnb.Notification.Infrastructure.Database;
using Beerbnb.Payment.Infrastructure.Database;
using Beerbnb.Reservation.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.Api.Extensions;

public static class MigrationExtensions
{
    public static void ApplyMigrations(this IApplicationBuilder app)
    {
        using IServiceScope scope = app.ApplicationServices.CreateScope();

        ApplyMigration<IdentityDbContext>(scope);
        ApplyMigration<NotificationDbContext>(scope);
        ApplyMigration<ReservationDbContext>(scope);
        ApplyMigration<AvailabilityDbContext>(scope);
        ApplyMigration<BreweryDbContext>(scope);
        ApplyMigration<PaymentDbContext>(scope);
        ApplyMigration<CatalogDbContext>(scope);
    }

    private static void ApplyMigration<TDbContext>(IServiceScope scope)
        where TDbContext : DbContext
    {
        using TDbContext context = scope.ServiceProvider.GetRequiredService<TDbContext>();

        context.Database.Migrate();
    }
}
