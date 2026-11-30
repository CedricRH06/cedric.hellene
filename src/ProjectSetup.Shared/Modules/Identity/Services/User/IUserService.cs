using ProjectSetup.Shared.Modules.Common.Domain.ViewModels;
using ProjectSetup.Shared.Modules.Identity.Domain.Inputs;
using ProjectSetup.Shared.Modules.Identity.Domain.ViewModels;

namespace ProjectSetup.Shared.Modules.Identity.Services.User
{
    public interface IUserService
    {
        Task<UserViewModel?> GetAsync(Guid id, CancellationToken ct = default);
        Task<PagedResult<UserViewModel>> SearchAsync(string? q, int page, int pageSize, CancellationToken ct = default);
        Task<UserViewModel> CreateAsync(UserCreateInput input, CancellationToken ct = default);
        Task<UserViewModel> UpdateAsync(Guid id, UserUpdateInput input, CancellationToken ct = default);
        /// <summary>Soft delete.</summary>
        Task DeleteAsync(Guid id, CancellationToken ct = default);
    }
}
