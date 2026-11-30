using ProjectSetup.Shared.Modules.Common.Data.Factory.Interfaces;
using ProjectSetup.Shared.Modules.Common.Data.Repo.Implementations;
using ProjectSetup.Shared.Modules.Common.Data.Repo.Interfaces;
using ProjectSetup.Shared.Modules.Common.Domain.Models.Base;
using ProjectSetup.Shared.Modules.Identity.Data.DatabaseContext;

namespace ProjectSetup.Shared.Modules.Identity.Data.Factory
{
    // App API
    public class IdentityAppGuidRepoFactory<T>(IdentityAppDbContext db) : IGuidRepoFactory<T> where T : GuidEntity
    {
        public IGuidRepo<T> GetRepo() => new GuidRepo<T>(db);
    }

    // BackOffice API
    public class IdentityBackOfficeGuidRepoFactory<T>(IdentityBackOfficeDbContext db) : IGuidRepoFactory<T> where T : GuidEntity
    {
        public IGuidRepo<T> GetRepo() => new GuidRepo<T>(db);
    }
}
