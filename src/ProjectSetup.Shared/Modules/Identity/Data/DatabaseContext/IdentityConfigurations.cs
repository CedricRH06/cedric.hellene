
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectSetup.Shared.Modules.Identity.Domain.Models;

namespace ProjectSetup.Shared.Modules.Identity.Data.DatabaseContext;

// Fluent EF configuration (convention: no [Table]/[Column] annotations on entities;
// tables prefixed by module).

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> b)
    {
        b.ToTable("identity_users");

        b.HasKey(e => e.Id);

        b.Property(e => e.Email)
            .HasMaxLength(254)
            .IsRequired();

        b.HasIndex(e => e.Email)
            .IsUnique()
            .HasFilter("\"DeletedDate\" IS NULL");

        b.Property(e => e.Name)
            .HasMaxLength(120)
            .IsRequired();

        b.Property(e => e.ProfilePicture)
            .HasMaxLength(260);

        b.HasQueryFilter(e => e.DeletedDate == null);
    }
}

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> b)
    {
        b.ToTable("identity_roles");

        b.HasKey(e => e.Id);

        b.Property(e => e.Name)
            .HasMaxLength(120)
            .IsRequired();

        b.HasIndex(e => e.Name)
            .IsUnique()
            .HasFilter("\"DeletedDate\" IS NULL");

        b.Property(e => e.Description);

        b.HasQueryFilter(e => e.DeletedDate == null);
    }
}

public class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
{
    public void Configure(EntityTypeBuilder<UserRole> b)
    {
        b.ToTable("identity_user_roles");

        b.HasKey(e => e.Id);

        // Prevent the same role from being assigned to a user more than once.
        b.HasIndex(e => new { e.UserId, e.RoleId })
            .IsUnique();

        b.HasOne(e => e.User)
            .WithMany(e => e.UserRoles)
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(e => e.Role)
            .WithMany(e => e.UserRoles)
            .HasForeignKey(e => e.RoleId)
            .OnDelete(DeleteBehavior.Restrict);

        b.Property(e => e.AssignedDate)
            .IsRequired();

        b.Property(e => e.IsActive)
            .IsRequired();
    }
}
