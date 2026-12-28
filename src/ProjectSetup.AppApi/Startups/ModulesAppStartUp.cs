
using Microsoft.EntityFrameworkCore;
using ProjectSetup.Shared.Modules.Common.Data.Factory.Interfaces;
using ProjectSetup.Shared.Modules.Common.Data.Migrations;
using ProjectSetup.Shared.Modules.Common.Data.Seeding;
using ProjectSetup.Shared.Modules.Identity.Data.Seeding;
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

namespace ProjectSetup.AppApi.Startups
{
    // One startup per module (IdentityAppStartUp, FileManagementAppStartUp...).

    public class IdentityAppStartUp(IConfiguration configuration) : IAppStartup
    {
        public void ConfigureAppServices(IServiceCollection services)
        {
            services.AddDbContext<IdentityAppDbContext>(
                o => o.UseNpgsqlWithModuleHistory(
                    configuration.GetConnectionString("App"),
                    "Identity"),
                ServiceLifetime.Scoped);

            services.AddScoped(typeof(IGuidRepoFactory<>), typeof(IdentityAppGuidRepoFactory<>));
            services.AddScoped<IProfilePictureStorage, ProfilePictureStorage>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IRoleService, RoleService>();
            services.AddScoped<IDataSeeder, IdentitySeeder>();
        }

        public void ConfigureApp(IApplicationBuilder app) { }
    }

    public class FileManagementAppStartUp(IConfiguration configuration) : IAppStartup
    {
        public void ConfigureAppServices(IServiceCollection services)
        {
            // Register the File Management database context.
            services.AddDbContext<FileManagementAppDbContext>(
                o => o.UseNpgsqlWithModuleHistory(
                    configuration.GetConnectionString("App"),
                    "FileManagement"),
                ServiceLifetime.Scoped);

            // Register repositories for File Management entities only.
            services.AddScoped<
                IGuidRepoFactory<FileMetadata>,
                FileManagementAppGuidRepoFactory<FileMetadata>>();

            services.AddScoped<
                IGuidRepoFactory<FileAssociation>,
                FileManagementAppGuidRepoFactory<FileAssociation>>();

            // Register File Management storage configuration.
            services.Configure<FileManagementStorageOptions>(
                configuration.GetSection(FileManagementStorageOptions.SectionName));

            // Register the local file storage service.
            services.AddScoped<IFileStorageService, LocalFileStorageService>();

            // Register the main File Management service.
            services.AddScoped<IFileManagementService, FileManagementService>();
        }

        public void ConfigureApp(IApplicationBuilder app)
        {
        }
    }
}
