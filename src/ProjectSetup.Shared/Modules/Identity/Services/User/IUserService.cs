
using Microsoft.AspNetCore.Http;
using ProjectSetup.Shared.Modules.Common.Domain.ViewModels;
using ProjectSetup.Shared.Modules.Identity.Domain.Inputs;
using ProjectSetup.Shared.Modules.Identity.Domain.ViewModels;

namespace ProjectSetup.Shared.Modules.Identity.Services.User
{
    public interface IUserService
    {
        Task<UserViewModel?> GetAsync(
            Guid id,
            CancellationToken ct = default);

        // Get one user together with their active roles.
        Task<UserWithRolesViewModel?> GetWithRolesAsync(
            Guid id,
            CancellationToken ct = default);

        Task<PagedResult<UserViewModel>> SearchAsync(
            string? q,
            int page,
            int pageSize,
            CancellationToken ct = default);

        // Search users and include their active roles.
        Task<PagedResult<UserWithRolesViewModel>> SearchWithRolesAsync(
            string? q,
            int page,
            int pageSize,
            CancellationToken ct = default);

        // Search users assigned to any of the selected roles.
        Task<PagedResult<UserWithRolesViewModel>> SearchByRoleIdsAsync(
            IReadOnlyCollection<Guid> roleIds,
            int page,
            int pageSize,
            CancellationToken ct = default);

        Task<UserViewModel> CreateAsync(
            UserCreateInput input,
            CancellationToken ct = default);

        Task<UserViewModel> UpdateAsync(
            Guid id,
            UserUpdateInput input,
            CancellationToken ct = default);

        /// <summary>Soft delete.</summary>
        Task DeleteAsync(
            Guid id,
            CancellationToken ct = default);

        /// <summary>Get active role names assigned to the specified user.</summary>
        Task<IReadOnlyList<string>> GetRolesAsync(
            Guid id,
            CancellationToken ct = default);

        /// <summary>Upload or replace a user's profile picture.</summary>
        Task<UserViewModel> UploadProfilePictureAsync(
            Guid id,
            IFormFile file,
            CancellationToken ct = default);

        /// <summary>Resolve the stored profile picture file path and content type for a user.</summary>
        Task<(string FilePath, string ContentType)?> GetProfilePictureAsync(
            Guid id,
            CancellationToken ct = default);
    }
}
