using Beerbnb.Common.Domain;
using Beerbnb.Identity.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Beerbnb.Identity.Infrastructure.Users;

internal sealed class PermissionConfiguration : IEntityTypeConfiguration<Permission>
{
    public void Configure(EntityTypeBuilder<Permission> builder)
    {
        builder.ToTable("permissions");

        builder.HasKey(p => p.Code);

        builder.Property(p => p.Code).HasMaxLength(100);

        builder.HasData(
            Permission.BookingsCancelBooking,
            Permission.BookingsCompleteBooking,
            Permission.BookingsConfirmBooking,
            Permission.BookingsCreateBooking,
            Permission.BookingsUpdateBooking,
            Permission.BreweryOperationsAddBeerToBrewery,
            Permission.BreweryOperationsChangeBeerAvailability,
            Permission.BreweryOperationsCreateBeer,
            Permission.BreweryOperationsCreateBrewery,
            Permission.BreweryOperationsRemoveBeerFromBrewery,
            Permission.BreweryOperationsUpdateBeer,
            Permission.BreweryOperationsUpdateBrewery,
            Permission.BreweryOperationsUpdatePourPriceForBeer,
            Permission.IdentityGetUser,
            Permission.IdentityUpdateUser,
            Permission.PropertyManagementActivateBnbListing,
            Permission.PropertyManagementChangeBnbListingPrice,
            Permission.PropertyManagementCreateBnbListing,
            Permission.PropertyManagementCreateSite,
            Permission.PropertyManagementDeactivateBnbListing,
            Permission.PropertyManagementGetSite,
            Permission.PropertyManagementUpdateBnbListing,
            Permission.PropertyManagementUpdateBnbOwner,
            Permission.PropertyManagementUpdateSite
        );

        builder
            .HasMany<Role>()
            .WithMany()
            .UsingEntity(joinBuilder =>
            {
                joinBuilder.ToTable("role_permissions");

                joinBuilder.HasData(
                    // Customer permissions
                    CreateRolePermission(Role.Customer, Permission.IdentityGetUser),
                    CreateRolePermission(Role.Customer, Permission.IdentityUpdateUser),

                    // BnbOwner permissions (all permissions)
                    CreateRolePermission(Role.BnbOwner, Permission.BookingsCancelBooking),
                    CreateRolePermission(Role.BnbOwner, Permission.BookingsCompleteBooking),
                    CreateRolePermission(Role.BnbOwner, Permission.BookingsConfirmBooking),
                    CreateRolePermission(Role.BnbOwner, Permission.BookingsCreateBooking),
                    CreateRolePermission(Role.BnbOwner, Permission.BookingsUpdateBooking),
                    CreateRolePermission(Role.BnbOwner, Permission.BreweryOperationsAddBeerToBrewery),
                    CreateRolePermission(Role.BnbOwner, Permission.BreweryOperationsChangeBeerAvailability),
                    CreateRolePermission(Role.BnbOwner, Permission.BreweryOperationsCreateBeer),
                    CreateRolePermission(Role.BnbOwner, Permission.BreweryOperationsCreateBrewery),
                    CreateRolePermission(Role.BnbOwner, Permission.BreweryOperationsRemoveBeerFromBrewery),
                    CreateRolePermission(Role.BnbOwner, Permission.BreweryOperationsUpdateBeer),
                    CreateRolePermission(Role.BnbOwner, Permission.BreweryOperationsUpdateBrewery),
                    CreateRolePermission(Role.BnbOwner, Permission.BreweryOperationsUpdatePourPriceForBeer),
                    CreateRolePermission(Role.BnbOwner, Permission.IdentityGetUser),
                    CreateRolePermission(Role.BnbOwner, Permission.IdentityUpdateUser),
                    CreateRolePermission(Role.BnbOwner, Permission.PropertyManagementActivateBnbListing),
                    CreateRolePermission(Role.BnbOwner, Permission.PropertyManagementChangeBnbListingPrice),
                    CreateRolePermission(Role.BnbOwner, Permission.PropertyManagementCreateBnbListing),
                    CreateRolePermission(Role.BnbOwner, Permission.PropertyManagementCreateSite),
                    CreateRolePermission(Role.BnbOwner, Permission.PropertyManagementDeactivateBnbListing),
                    CreateRolePermission(Role.BnbOwner, Permission.PropertyManagementGetSite),
                    CreateRolePermission(Role.BnbOwner, Permission.PropertyManagementUpdateBnbListing),
                    CreateRolePermission(Role.BnbOwner, Permission.PropertyManagementUpdateBnbOwner),
                    CreateRolePermission(Role.BnbOwner, Permission.PropertyManagementUpdateSite)
                );
            });
    }

    private static object CreateRolePermission(Role role, Permission permission)
    {
        return new
        {
            RoleName = role.Name,
            PermissionCode = permission.Code
        };
    }
}
