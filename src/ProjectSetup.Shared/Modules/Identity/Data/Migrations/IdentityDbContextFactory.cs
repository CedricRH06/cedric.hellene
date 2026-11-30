using Microsoft.EntityFrameworkCore;
using ProjectSetup.Shared.Modules.Common.Data.Migrations;
using ProjectSetup.Shared.Modules.Identity.Data.DatabaseContext;

namespace ProjectSetup.Shared.Modules.Identity.Data.Migrations
{
    /// <summary>`dotnet ef` factory for the Identity module (see MigrationCommand.txt).</summary>
    public class IdentityDbContextFactory : DesignTimeFactory<IdentityAppDbContext>
    {
        protected override string Module => "Identity";
        protected override IdentityAppDbContext Create(DbContextOptions<IdentityAppDbContext> options) => new(options);
    }
}
