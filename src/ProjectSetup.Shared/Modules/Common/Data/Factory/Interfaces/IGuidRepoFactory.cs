using ProjectSetup.Shared.Modules.Common.Data.Repo.Interfaces;
using ProjectSetup.Shared.Modules.Common.Domain.Models.Base;

namespace ProjectSetup.Shared.Modules.Common.Data.Factory.Interfaces
{
    public interface IGuidRepoFactory<T> where T : GuidEntity
    {
        IGuidRepo<T> GetRepo();
    }
}
