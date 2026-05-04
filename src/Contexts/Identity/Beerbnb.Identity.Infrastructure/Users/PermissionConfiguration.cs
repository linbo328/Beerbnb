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
            Permission.UserRead,
            Permission.UserUpdate
        );

        builder
            .HasMany<Role>()
            .WithMany()
            .UsingEntity(joinBuilder =>
            {
                joinBuilder.ToTable("role_permissions");

                joinBuilder.HasData(
                    // BnbOwner permissions
                    CreateRolePermission(Role.BnbOwner, Permission.UserRead),
                    CreateRolePermission(Role.BnbOwner, Permission.UserUpdate),
                    // Customer permissions
                    CreateRolePermission(Role.Customer, Permission.UserRead),
                    CreateRolePermission(Role.Customer, Permission.UserUpdate)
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