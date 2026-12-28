
using ProjectSetup.Shared.Modules.Common.Data.Factory.Interfaces;
using ProjectSetup.Shared.Modules.Common.Data.Repo.Implementations;
using ProjectSetup.Shared.Modules.Common.Data.Repo.Interfaces;
using ProjectSetup.Shared.Modules.Common.Domain.Models.Base;
using ProjectSetup.Shared.Modules.FileManagement.Data.DatabaseContext;

namespace ProjectSetup.Shared.Modules.FileManagement.Data.Factory
{
    // App API
    public class FileManagementAppGuidRepoFactory<T>(
        FileManagementAppDbContext db) : IGuidRepoFactory<T>
        where T : GuidEntity
    {
        public IGuidRepo<T> GetRepo() => new GuidRepo<T>(db);
    }

    // BackOffice API
    public class FileManagementBackOfficeGuidRepoFactory<T>(
        FileManagementBackOfficeDbContext db) : IGuidRepoFactory<T>
        where T : GuidEntity
    {
        public IGuidRepo<T> GetRepo() => new GuidRepo<T>(db);
    }
}
