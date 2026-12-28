
using Microsoft.EntityFrameworkCore;
using ProjectSetup.Shared.Modules.Common.Data.Migrations;
using ProjectSetup.Shared.Modules.FileManagement.Data.DatabaseContext;

namespace ProjectSetup.Shared.Modules.FileManagement.Data.Migrations
{
    public class FileManagementDbContextFactory
        : DesignTimeFactory<FileManagementAppDbContext>
    {
        protected override string Module => "FileManagement";

        protected override FileManagementAppDbContext Create(
            DbContextOptions<FileManagementAppDbContext> options)
            => new(options);
    }
}
