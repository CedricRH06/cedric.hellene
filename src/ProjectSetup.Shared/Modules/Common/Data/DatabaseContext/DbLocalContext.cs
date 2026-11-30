using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace ProjectSetup.Shared.Modules.Common.Data.DatabaseContext
{
    /// <summary>
    /// Base context of every module. Module contexts derive from it and add their own DbSets and configurations.
    /// </summary>
    public class DbLocalContext : DbContext
    {
        public DbLocalContext(DbContextOptions options)
            : base(options)
        {
        }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            NormalizeTimestampsToUtc(ChangeTracker);
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            NormalizeTimestampsToUtc(ChangeTracker);
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        /// <summary>Npgsql timestamptz requires UTC.</summary>
        private static void NormalizeTimestampsToUtc(ChangeTracker tracker)
        {
            foreach (var entry in tracker.Entries())
            {
                if (entry.State is not (EntityState.Added or EntityState.Modified)) continue;
                foreach (var prop in entry.Properties)
                {
                    if (prop.CurrentValue is DateTime dt)
                        prop.CurrentValue = ToUtc(dt);
                }
            }
        }

        private static DateTime ToUtc(DateTime dt) =>
            dt.Kind switch
            {
                DateTimeKind.Utc => dt,
                DateTimeKind.Local => dt.ToUniversalTime(),
                _ => DateTime.SpecifyKind(dt, DateTimeKind.Utc),
            };
    }
}
