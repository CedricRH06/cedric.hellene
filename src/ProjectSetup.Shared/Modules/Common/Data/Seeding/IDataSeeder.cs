namespace ProjectSetup.Shared.Modules.Common.Data.Seeding
{
    /// <summary>
    /// Sample data of one module, inserted at start-up when "Database:SeedOnStartup" is true.
    /// Register implementations in the module's startup (services.AddScoped&lt;IDataSeeder, XSeeder&gt;()).
    /// Seeders must be idempotent: they run on every start and only add what is missing.
    /// </summary>
    public interface IDataSeeder
    {
        /// <summary>Lower runs first (Identity = 0: other modules reference users).</summary>
        int Order { get; }
        Task SeedAsync(CancellationToken ct = default);
    }
}
