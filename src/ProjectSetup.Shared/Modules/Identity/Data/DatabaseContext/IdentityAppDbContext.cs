
using Microsoft.EntityFrameworkCore;
using ProjectSetup.Shared.Modules.Common.Data.DatabaseContext;
using ProjectSetup.Shared.Modules.Identity.Domain.Models;

namespace ProjectSetup.Shared.Modules.Identity.Data.DatabaseContext
{
    public class IdentityAppDbContext : DbLocalContext
    {
        public IdentityAppDbContext(DbContextOptions<IdentityAppDbContext> options)
            : base(options)
        {
        }

        protected IdentityAppDbContext(DbContextOptions options)
            : base(options)
        {
        }

        // User entity
        public DbSet<User> Users => Set<User>();

        // Role entity
        public DbSet<Role> Roles => Set<Role>();

        // User-Role junction entity
        public DbSet<UserRole> UserRoles => Set<UserRole>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new UserConfiguration());
            modelBuilder.ApplyConfiguration(new RoleConfiguration());
            modelBuilder.ApplyConfiguration(new UserRoleConfiguration());

            modelBuilder.ConfigureNpgsqlGuidColumns();
        }
    }

    /// <summary>
    /// Same model, registered for the BackOffice API
    /// (own connection string and lifetime).
    /// </summary>
    public class IdentityBackOfficeDbContext : IdentityAppDbContext
    {
        public IdentityBackOfficeDbContext(
            DbContextOptions<IdentityBackOfficeDbContext> options)
            : base(options)
        {
        }
    }
}
