
using ProjectSetup.Shared.Modules.Common.Domain.ViewModels;
using ProjectSetup.Shared.Modules.Identity.Domain.Inputs;
using ProjectSetup.Shared.Modules.Identity.Domain.ViewModels;

namespace ProjectSetup.Shared.Modules.Identity.Services.Role
{
    public interface IRoleService
    {
        Task<RoleViewModel?> GetAsync(
            Guid id,
            CancellationToken ct = default);

        // BackOffice: Search by role name and description.
        Task<PagedResult<RoleViewModel>> SearchAsync(
            string? q,
            int page,
            int pageSize,
            CancellationToken ct = default);

        // App API: Search by role name only.
        Task<PagedResult<RoleViewModel>> SearchByNameAsync(
            string? q,
            int page,
            int pageSize,
            CancellationToken ct = default);

        Task<RoleViewModel> CreateAsync(
            RoleCreateInput input,
            CancellationToken ct = default);

        Task<RoleViewModel> UpdateAsync(
            Guid id,
            RoleUpdateInput input,
            CancellationToken ct = default);

        /// <summary>Soft-delete a role.</summary>
        Task DeleteAsync(
            Guid id,
            CancellationToken ct = default);

        /// <summary>
        /// Restore a soft-deleted role without automatically
        /// reactivating its user-role assignments.
        /// </summary>
        Task RestoreAsync(
            Guid id,
            CancellationToken ct = default);

        /// <summary>
        /// Get active users assigned to the specified role (by id or name).
        /// </summary>
        Task<PagedResult<UserViewModel>> GetUsersAsync(
            Guid? id,
            string? name,
            int page,
            int pageSize,
            CancellationToken ct = default);

        /// <summary>
        /// Assign one or more roles to one or more users.
        /// </summary>
        Task<UserRoleAssignmentResult> AssignAsync(
            UserRolesAssignmentInput input,
            CancellationToken ct = default);

        /// <summary>
        /// Deactivate one or more role assignments for one or more users.
        /// </summary>
        Task<UserRoleAssignmentResult> UnassignAsync(
            UserRolesAssignmentInput input,
            CancellationToken ct = default);
    }
}
