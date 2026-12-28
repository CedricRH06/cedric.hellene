
using Microsoft.EntityFrameworkCore;
using ProjectSetup.Shared.Modules.Common.Data.DatabaseContext;
using ProjectSetup.Shared.Modules.FileManagement.Domain.Models;

namespace ProjectSetup.Shared.Modules.FileManagement.Data.DatabaseContext
{
    public class FileManagementAppDbContext : DbLocalContext
    {
        public FileManagementAppDbContext(
            DbContextOptions<FileManagementAppDbContext> options)
            : base(options)
        {
        }

        // Allows the BackOffice context to reuse this model.
        protected FileManagementAppDbContext(DbContextOptions options)
            : base(options)
        {
        }

        public DbSet<FileMetadata> Files => Set<FileMetadata>();

        public DbSet<FileAssociation> Associations => Set<FileAssociation>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new FileMetadataConfiguration());
            modelBuilder.ApplyConfiguration(new FileAssociationConfiguration());

            modelBuilder.ConfigureNpgsqlGuidColumns();
        }
    }

    /// <summary>
    /// Same File Management model, registered for the BackOffice API.
    /// </summary>
    public class FileManagementBackOfficeDbContext : FileManagementAppDbContext
    {
        public FileManagementBackOfficeDbContext(
            DbContextOptions<FileManagementBackOfficeDbContext> options)
            : base(options)
        {
        }
    }
}
