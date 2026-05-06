using Beerbnb.Booking.Infrastructure.Database;
using Beerbnb.BreweryOperations.Infrastructure.Database;
using Beerbnb.Identity.Infrastructure.Database;
using Beerbnb.Notification.Infrastructure.Database;
using Beerbnb.PropertyManagement.Infrastructure.Database;
using Beerbnb.Reviews.Infrastructure.Database;
using Beerbnb.Search.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.Api.Extensions;

public static class MigrationExtensions
{
    public static void ApplyMigrations(this IApplicationBuilder app)
    {
        using IServiceScope scope = app.ApplicationServices.CreateScope();

        ApplyMigration<IdentityDbContext>(scope);
        ApplyMigration<NotificationDbContext>(scope);
        ApplyMigration<BookingDbContext>(scope);
        ApplyMigration<BreweryOperationsDbContext>(scope);
        ApplyMigration<PropertyManagementDbContext>(scope);
        ApplyMigration<ReviewsDbContext>(scope);
        ApplyMigration<SearchDbContext>(scope);
    }

    private static void ApplyMigration<TDbContext>(IServiceScope scope)
        where TDbContext : DbContext
    {
        using TDbContext context = scope.ServiceProvider.GetRequiredService<TDbContext>();

        context.Database.Migrate();
    }
}
