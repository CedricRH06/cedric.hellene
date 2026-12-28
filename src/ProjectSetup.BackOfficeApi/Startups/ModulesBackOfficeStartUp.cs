
using Microsoft.EntityFrameworkCore;
using ProjectSetup.Shared.Modules.Common.Data.Factory.Interfaces;
using ProjectSetup.Shared.Modules.Common.Data.Migrations;
using ProjectSetup.Shared.Modules.Common.Startups.Base;
using ProjectSetup.Shared.Modules.Identity.Data.DatabaseContext;
using ProjectSetup.Shared.Modules.Identity.Data.Factory;
using ProjectSetup.Shared.Modules.Identity.Services.User;
using ProjectSetup.Shared.Modules.Identity.Services.Role;
using ProjectSetup.Shared.Modules.FileManagement.Data.DatabaseContext;
using ProjectSetup.Shared.Modules.FileManagement.Data.Factory;
using ProjectSetup.Shared.Modules.FileManagement.Domain.Models;
using ProjectSetup.Shared.Modules.FileManagement.Services.Options;
using ProjectSetup.Shared.Modules.FileManagement.Services.Storage;
using ProjectSetup.Shared.Modules.FileManagement.Services;

namespace ProjectSetup.BackOfficeApi.Startups
{
    // Identity registrations
    public class IdentityBackOfficeStartUp(IConfiguration configuration) : IBackOfficeStartup
    {
        public void ConfigureBackOfficeServices(IServiceCollection services)
        {
            services.AddDbContext<IdentityBackOfficeDbContext>(
                o => o.UseNpgsqlWithModuleHistory(
                    configuration.GetConnectionString("BackOffice"),
                    "Identity"),
                ServiceLifetime.Scoped);

            services.AddScoped<IdentityAppDbContext>(
                sp => sp.GetRequiredService<IdentityBackOfficeDbContext>());

            services.AddScoped(
                typeof(IGuidRepoFactory<>),
                typeof(IdentityBackOfficeGuidRepoFactory<>));

            services.AddScoped<IProfilePictureStorage, ProfilePictureStorage>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IRoleService, RoleService>();
        }

        public void ConfigureBackOffice(IApplicationBuilder app) { }
    }

    // File Management registrations
    public class FileManagementBackOfficeStartUp(IConfiguration configuration) : IBackOfficeStartup
    {
        public void ConfigureBackOfficeServices(IServiceCollection services)
        {
            // Use the same DbContext type declared in the File Management migration.
            // BackOffice still uses its own database connection string.
            services.AddDbContext<FileManagementAppDbContext>(
                o => o.UseNpgsqlWithModuleHistory(
                    configuration.GetConnectionString("BackOffice"),
                    "FileManagement"),
                ServiceLifetime.Scoped);

            // Register File Management repositories.
            services.AddScoped<
                IGuidRepoFactory<FileMetadata>,
                FileManagementAppGuidRepoFactory<FileMetadata>>();

            services.AddScoped<
                IGuidRepoFactory<FileAssociation>,
                FileManagementAppGuidRepoFactory<FileAssociation>>();

            // Register storage configuration.
            services.Configure<FileManagementStorageOptions>(
                configuration.GetSection(FileManagementStorageOptions.SectionName));

            // Register local file storage.
            services.AddScoped<IFileStorageService, LocalFileStorageService>();

            // Register File Management service.
            services.AddScoped<IFileManagementService, FileManagementService>();
        }

        public void ConfigureBackOffice(IApplicationBuilder app) { }
    }
}
