
using Mapster;
using Microsoft.EntityFrameworkCore;
using ProjectSetup.Shared.Modules.Common.Data.Factory.Interfaces;
using ProjectSetup.Shared.Modules.Common.Data.Repo.Interfaces;
using ProjectSetup.Shared.Modules.Common.Domain.ViewModels;
using ProjectSetup.Shared.Modules.Common.Exceptions;
using ProjectSetup.Shared.Modules.Identity.Domain.Inputs;
using ProjectSetup.Shared.Modules.Identity.Domain.ViewModels;
using ProjectSetup.Shared.Modules.Identity.Services.User;

namespace ProjectSetup.Shared.Modules.Identity.Services.Role
{
    public class RoleService(
        IGuidRepoFactory<Domain.Models.Role> repoFactory,
        IGuidRepoFactory<Domain.Models.User> userRepoFactory,
        IGuidRepoFactory<Domain.Models.UserRole> userRoleRepoFactory,
        IProfilePictureStorage profilePictureStorage)
        : IRoleService
    {
        private readonly IGuidRepo<Domain.Models.Role> repo =
            repoFactory.GetRepo();

        private readonly IGuidRepo<Domain.Models.User> userRepo =
            userRepoFactory.GetRepo();

        private readonly IGuidRepo<Domain.Models.UserRole> userRoleRepo =
            userRoleRepoFactory.GetRepo();

        private static RoleViewModel Map(Domain.Models.Role r)
            => r.Adapt<RoleViewModel>();

        private UserViewModel MapUser(Domain.Models.User u)
        {
            var vm = u.Adapt<UserViewModel>();
            vm.ProfilePictureUrl = profilePictureStorage.BuildUrl(u.Id, u.ProfilePicture);
            return vm;
        }

        public async Task<RoleViewModel?> GetAsync(
            Guid id,
            CancellationToken ct = default)
        {
            var role = await repo.GetAll()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id, ct);

            return role is null ? null : Map(role);
        }

        // BackOffice: Search by role name and description.
        public async Task<PagedResult<RoleViewModel>> SearchAsync(
            string? q,
            int page,
            int pageSize,
            CancellationToken ct = default)
        {
            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 200);

            var query = repo.GetAll().AsNoTracking();

            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim().ToLower();

                query = query.Where(x =>
                    x.Name.ToLower().Contains(term) ||
                    (x.Description != null &&
                     x.Description.ToLower().Contains(term)));
            }

            var total = await query.CountAsync(ct);

            var items = await query
                .OrderBy(x => x.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return new PagedResult<RoleViewModel>
            {
                Items = items.Select(Map).ToList(),
                TotalCount = total,
                Page = page,
                PageSize = pageSize
            };
        }

        // App API: Search by role name only.
        public async Task<PagedResult<RoleViewModel>> SearchByNameAsync(
            string? q,
            int page,
            int pageSize,
            CancellationToken ct = default)
        {
            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 200);

            var query = repo.GetAll().AsNoTracking();

            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim().ToLower();

                query = query.Where(x =>
                    x.Name.ToLower().Contains(term));
            }

            var total = await query.CountAsync(ct);

            var items = await query
                .OrderBy(x => x.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return new PagedResult<RoleViewModel>
            {
                Items = items.Select(Map).ToList(),
                TotalCount = total,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<RoleViewModel> CreateAsync(
            RoleCreateInput input,
            CancellationToken ct = default)
        {
            var name = NormalizeName(input.Name);

            await EnsureNameIsFreeAsync(name, null, ct);

            var role = new Domain.Models.Role
            {
                Name = name,
                Description = NormalizeDescription(input.Description)
            };

            repo.Insert(role);

            return Map(role);
        }

        public async Task<RoleViewModel> UpdateAsync(
            Guid id,
            RoleUpdateInput input,
            CancellationToken ct = default)
        {
            var role = await FindAsync(id, ct);

            var name = NormalizeName(input.Name);

            await EnsureNameIsFreeAsync(name, id, ct);

            role.Name = name;
            role.Description = NormalizeDescription(input.Description);
            role.ModifiedDate = DateTime.UtcNow;

            await repo.SaveAsync(ct);

            return Map(role);
        }

        public async Task DeleteAsync(
            Guid id,
            CancellationToken ct = default)
        {
            var role = await FindAsync(id, ct);

            repo.Delete(role);

            await repo.SaveAsync(ct);
        }

        public async Task RestoreAsync(
            Guid id,
            CancellationToken ct = default)
        {
            var role = await repo.GetAllIncludingDeleted()
                .FirstOrDefaultAsync(x => x.Id == id, ct)
                ?? throw new NotFoundException(
                    $"Role {id} not found.");

            if (role.DeletedDate == null)
                throw new InvalidOperationException(
                    "This role is already active.");

            await EnsureNameIsFreeAsync(role.Name, id, ct);

            repo.Restore(role);
            role.ModifiedDate = DateTime.UtcNow;

            await repo.SaveAsync(ct);
        }

        public async Task<PagedResult<UserViewModel>> GetUsersAsync(
            Guid? id,
            string? name,
            int page,
            int pageSize,
            CancellationToken ct = default)
        {
            var role = await ResolveActiveRoleAsync(id, name, ct);

            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 200);

            var query = userRepo.GetAll()
                .AsNoTracking()
                .Where(u => u.UserRoles.Any(ur => ur.RoleId == role.Id && ur.IsActive));

            var total = await query.CountAsync(ct);

            var items = await query
                .OrderBy(u => u.Name)
                .ThenBy(u => u.Email)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return new PagedResult<UserViewModel>
            {
                Items = items.Select(MapUser).ToList(),
                TotalCount = total,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<UserRoleAssignmentResult> AssignAsync(
            UserRolesAssignmentInput input,
            CancellationToken ct = default)
        {
            var (userIds, roleIds) = await ValidateAssignmentTargetsAsync(input, ct);

            var existing = await userRoleRepo.GetAll()
                .Where(ur => userIds.Contains(ur.UserId) && roleIds.Contains(ur.RoleId))
                .ToListAsync(ct);

            var byPair = existing.ToDictionary(ur => (ur.UserId, ur.RoleId));
            var now = DateTime.UtcNow;
            var toInsert = new List<Domain.Models.UserRole>();
            var result = new UserRoleAssignmentResult();

            foreach (var userId in userIds)
            {
                foreach (var roleId in roleIds)
                {
                    if (byPair.TryGetValue((userId, roleId), out var link))
                    {
                        if (link.IsActive)
                        {
                            result.AlreadyActiveCount++;
                        }
                        else
                        {
                            link.IsActive = true;
                            link.AssignedDate = now;
                            link.ModifiedDate = now;
                            result.ReactivatedCount++;
                        }
                    }
                    else
                    {
                        toInsert.Add(new Domain.Models.UserRole
                        {
                            Id = Guid.NewGuid(),
                            UserId = userId,
                            RoleId = roleId,
                            AssignedDate = now,
                            IsActive = true,
                            CreatedDate = now,
                            ModifiedDate = now
                        });
                        result.AssignedCount++;
                    }
                }
            }

            if (toInsert.Count > 0)
                userRoleRepo.InsertRange(toInsert);

            if (toInsert.Count > 0 || result.ReactivatedCount > 0)
                await userRoleRepo.SaveAsync(ct);

            return result;
        }

        public async Task<UserRoleAssignmentResult> UnassignAsync(
            UserRolesAssignmentInput input,
            CancellationToken ct = default)
        {
            var (userIds, roleIds) = await ValidateAssignmentTargetsAsync(input, ct);

            var activeLinks = await userRoleRepo.GetAll()
                .Where(ur =>
                    userIds.Contains(ur.UserId) &&
                    roleIds.Contains(ur.RoleId) &&
                    ur.IsActive)
                .ToListAsync(ct);

            var now = DateTime.UtcNow;
            foreach (var link in activeLinks)
            {
                link.IsActive = false;
                link.ModifiedDate = now;
            }

            if (activeLinks.Count > 0)
                await userRoleRepo.SaveAsync(ct);

            return new UserRoleAssignmentResult
            {
                DeactivatedCount = activeLinks.Count
            };
        }

        private async Task<(List<Guid> UserIds, List<Guid> RoleIds)> ValidateAssignmentTargetsAsync(
            UserRolesAssignmentInput input,
            CancellationToken ct)
        {
            var userIds = input.UserIds.Where(x => x != Guid.Empty).Distinct().ToList();
            var roleIds = input.RoleIds.Where(x => x != Guid.Empty).Distinct().ToList();

            if (userIds.Count == 0 || roleIds.Count == 0)
                throw new ArgumentException(
                    "At least one valid user id and one valid role id must be provided.");

            var existingUsers = await userRepo.GetAll()
                .AsNoTracking()
                .Where(u => userIds.Contains(u.Id))
                .Select(u => u.Id)
                .ToListAsync(ct);

            var missingUsers = userIds.Except(existingUsers).ToList();
            if (missingUsers.Count > 0)
                throw new NotFoundException(
                    $"User(s) not found: {string.Join(", ", missingUsers)}.");

            var existingRoles = await repo.GetAll()
                .AsNoTracking()
                .Where(r => roleIds.Contains(r.Id))
                .Select(r => r.Id)
                .ToListAsync(ct);

            var missingRoles = roleIds.Except(existingRoles).ToList();
            if (missingRoles.Count > 0)
                throw new NotFoundException(
                    $"Role(s) not found: {string.Join(", ", missingRoles)}.");

            return (userIds, roleIds);
        }

        private async Task<Domain.Models.Role> ResolveActiveRoleAsync(
            Guid? id,
            string? name,
            CancellationToken ct)
        {
            var hasId = id is { } roleId && roleId != Guid.Empty;
            var hasName = !string.IsNullOrWhiteSpace(name);

            if (!hasId && !hasName)
                throw new ArgumentException(
                    "Either a role id or a role name must be provided.");

            if (hasId)
            {
                var role = await repo.GetAll()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == id!.Value, ct)
                    ?? throw new NotFoundException($"Role {id} not found.");

                if (hasName && !string.Equals(
                    role.Name,
                    NormalizeName(name!),
                    StringComparison.OrdinalIgnoreCase))
                {
                    throw new NotFoundException(
                        $"Role {id} with name '{NormalizeName(name!)}' not found.");
                }

                return role;
            }

            var normalizedName = NormalizeName(name!);
            var lowerName = normalizedName.ToLower();

            return await repo.GetAll()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Name.ToLower() == lowerName, ct)
                ?? throw new NotFoundException(
                    $"Role '{normalizedName}' not found.");
        }

        private async Task<Domain.Models.Role> FindAsync(
            Guid id,
            CancellationToken ct)
        {
            return await repo.GetAll()
                .FirstOrDefaultAsync(x => x.Id == id, ct)
                ?? throw new NotFoundException(
                    $"Role {id} not found.");
        }

        private async Task EnsureNameIsFreeAsync(
            string name,
            Guid? exceptId,
            CancellationToken ct)
        {
            if (await repo.GetAll().AnyAsync(
                x => x.Name == name && x.Id != exceptId, ct))
            {
                throw new InvalidOperationException(
                    "A role with this name already exists.");
            }
        }

        private static string NormalizeName(string name)
            => name.Trim();

        private static string? NormalizeDescription(string? description)
            => string.IsNullOrWhiteSpace(description)
                ? null
                : description.Trim();
    }
}
