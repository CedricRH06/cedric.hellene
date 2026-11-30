using Microsoft.EntityFrameworkCore;

namespace ProjectSetup.Shared.Modules.Common.Data.DatabaseContext;

public static class ModelBuilderNpgsqlGuidExtensions
{
    /// <summary>Maps every Guid property to PostgreSQL <c>uuid</c>.</summary>
    public static void ConfigureNpgsqlGuidColumns(this ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entityType.GetProperties())
            {
                if (property.ClrType != typeof(Guid) && property.ClrType != typeof(Guid?))
                    continue;
                property.SetColumnType("uuid");
            }
        }
    }
}
