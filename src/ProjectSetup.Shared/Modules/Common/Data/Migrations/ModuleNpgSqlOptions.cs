using Microsoft.EntityFrameworkCore;

namespace ProjectSetup.Shared.Modules.Common.Data.Migrations;

/// <summary>Per-module EF history tables. Must match <see cref="DesignTimeFactory{TContext}"/>.</summary>
public static class ModuleNpgSqlOptions
{
    public static string MigrationsHistoryTableName(string module)
        => $"__ef_migrations_{module.ToLowerInvariant()}";

    public static void UseNpgsqlWithModuleHistory(
        this DbContextOptionsBuilder builder,
        string? connectionString,
        string module)
    {
        builder.UseNpgsql(connectionString, npgsql =>
            npgsql.MigrationsHistoryTable(MigrationsHistoryTableName(module)));
    }
}
