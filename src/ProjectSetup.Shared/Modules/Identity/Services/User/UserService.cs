
using System.Net;
using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProjectSetup.Shared.Modules.Common.Data.Factory.Interfaces;
using ProjectSetup.Shared.Modules.Common.Data.Repo.Interfaces;
using ProjectSetup.Shared.Modules.Common.Domain.Inputs;
using ProjectSetup.Shared.Modules.Common.Domain.ViewModels;
using ProjectSetup.Shared.Modules.Common.Exceptions;
using ProjectSetup.Shared.Modules.Common.Services.Email;
using ProjectSetup.Shared.Modules.Identity.Domain.Inputs;
using ProjectSetup.Shared.Modules.Identity.Domain.ViewModels;

namespace ProjectSetup.Shared.Modules.Identity.Services.User
{
    public class UserService(
        IGuidRepoFactory<Domain.Models.User> repoFactory,
        IGuidRepoFactory<Domain.Models.Role> roleRepoFactory,
        IProfilePictureStorage profilePictureStorage,
        IEmailService emailService,
        ILogger<UserService> logger) : IUserService
    {
        private readonly IGuidRepo<Domain.Models.User> repo = repoFactory.GetRepo();
        private readonly IGuidRepo<Domain.Models.Role> roleRepo = roleRepoFactory.GetRepo();

        private UserViewModel Map(Domain.Models.User u)
        {
            var vm = u.Adapt<UserViewModel>();
            vm.ProfilePictureUrl = profilePictureStorage.BuildUrl(u.Id, u.ProfilePicture);
            return vm;
        }

        // Get one user.
        public async Task<UserViewModel?> GetAsync(
            Guid id,
            CancellationToken ct = default)
            => await repo.GetAll()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id, ct) is { } u
                    ? Map(u)
                    : null;

        // Get one user together with all their active roles.
        public async Task<UserWithRolesViewModel?> GetWithRolesAsync(
            Guid id,
            CancellationToken ct = default)
        {
            var user = await repo.GetAll()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id, ct);

            if (user == null)
                return null;

            var vm = user.Adapt<UserWithRolesViewModel>();

            vm.ProfilePictureUrl = profilePictureStorage.BuildUrl(
                user.Id,
                user.ProfilePicture);

            vm.Roles = await roleRepo.GetAll()
                .AsNoTracking()
                .Where(r => r.UserRoles.Any(
                    ur => ur.UserId == id && ur.IsActive))
                .OrderBy(r => r.Name)
                .Select(r => new RoleSummaryViewModel
                {
                    Id = r.Id,
                    Name = r.Name,
                    Description = r.Description
                })
                .ToListAsync(ct);

            return vm;
        }

        // Search users without nested roles.
        public async Task<PagedResult<UserViewModel>> SearchAsync(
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
                var t = q.Trim().ToLower();

                query = query.Where(x =>
                    x.Email.ToLower().Contains(t) ||
                    x.Name.ToLower().Contains(t));
            }

            var total = await query.CountAsync(ct);

            var items = await query
                .OrderBy(x => x.Name)
                .ThenBy(x => x.Email)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return new PagedResult<UserViewModel>
            {
                Items = items.Select(Map).ToList(),
                TotalCount = total,
                Page = page,
                PageSize = pageSize
            };
        }

        // Search users and include all their active roles.
        public async Task<PagedResult<UserWithRolesViewModel>> SearchWithRolesAsync(
            string? q,
            int page,
            int pageSize,
            CancellationToken ct = default)
        {
            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 200);

            // 1. Build the users query.
            var query = repo.GetAll().AsNoTracking();

            // 2. Apply the optional search filter.
            if (!string.IsNullOrWhiteSpace(q))
            {
                var t = q.Trim().ToLower();

                query = query.Where(x =>
                    x.Email.ToLower().Contains(t) ||
                    x.Name.ToLower().Contains(t));
            }

            // 3. Count matching users before pagination.
            var total = await query.CountAsync(ct);

            // 4. Retrieve only the users for the requested page.
            var users = await query
                .OrderBy(x => x.Name)
                .ThenBy(x => x.Email)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            // 5. Collect the IDs of the users on this page.
            var userIds = users.Select(u => u.Id).ToList();

            // 6. Retrieve active role assignments for these users.
            var roleAssignments = await roleRepo.GetAll()
                .AsNoTracking()
                .Where(r => r.UserRoles.Any(
                    ur => userIds.Contains(ur.UserId) && ur.IsActive))
                .SelectMany(r => r.UserRoles
                    .Where(ur => userIds.Contains(ur.UserId) && ur.IsActive)
                    .Select(ur => new
                    {
                        ur.UserId,
                        RoleId = r.Id,
                        RoleName = r.Name,
                        RoleDescription = r.Description
                    }))
                .ToListAsync(ct);

            // 7. Group the roles by their user ID.
            var rolesByUser = roleAssignments
                .GroupBy(x => x.UserId)
                .ToDictionary(
                    g => g.Key,
                    g => g
                        .OrderBy(x => x.RoleName)
                        .Select(x => new RoleSummaryViewModel
                        {
                            Id = x.RoleId,
                            Name = x.RoleName,
                            Description = x.RoleDescription
                        })
                        .ToList());

            // 8. Build the final user ViewModels.
            var result = users.Select(user =>
            {
                var vm = user.Adapt<UserWithRolesViewModel>();

                vm.ProfilePictureUrl = profilePictureStorage.BuildUrl(
                    user.Id,
                    user.ProfilePicture);

                vm.Roles = rolesByUser.TryGetValue(user.Id, out var roles)
                    ? roles
                    : new List<RoleSummaryViewModel>();

                return vm;
            }).ToList();

            return new PagedResult<UserWithRolesViewModel>
            {
                Items = result,
                TotalCount = total,
                Page = page,
                PageSize = pageSize
            };
        }

        // Search users assigned to ANY of the selected roles.
        public async Task<PagedResult<UserWithRolesViewModel>> SearchByRoleIdsAsync(
            IReadOnlyCollection<Guid> roleIds,
            int page,
            int pageSize,
            CancellationToken ct = default)
        {
            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 200);

            // 1. Remove empty and duplicate role IDs.
            var selectedRoleIds = roleIds
                .Where(id => id != Guid.Empty)
                .Distinct()
                .ToList();

            // 2. Keep only roles that exist and are not soft-deleted.
            var validRoleIds = await roleRepo.GetAll()
                .AsNoTracking()
                .Where(r => selectedRoleIds.Contains(r.Id))
                .Select(r => r.Id)
                .ToListAsync(ct);

            // 3. Find users with at least one active assignment
            // matching one of the selected roles.
            var query = repo.GetAll()
                .AsNoTracking()
                .Where(u => u.UserRoles.Any(
                    ur => validRoleIds.Contains(ur.RoleId) && ur.IsActive));

            // 4. Count matching users before pagination.
            var total = await query.CountAsync(ct);

            // 5. Retrieve users for the requested page.
            var users = await query
                .OrderBy(u => u.Name)
                .ThenBy(u => u.Email)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            // 6. Collect the IDs of the matching users.
            var userIds = users.Select(u => u.Id).ToList();

            // 7. Retrieve ALL active roles for these users.
            var roleAssignments = await roleRepo.GetAll()
                .AsNoTracking()
                .Where(r => r.UserRoles.Any(
                    ur => userIds.Contains(ur.UserId) && ur.IsActive))
                .SelectMany(r => r.UserRoles
                    .Where(ur => userIds.Contains(ur.UserId) && ur.IsActive)
                    .Select(ur => new
                    {
                        ur.UserId,
                        RoleId = r.Id,
                        RoleName = r.Name,
                        RoleDescription = r.Description
                    }))
                .ToListAsync(ct);

            // 8. Group roles by user ID.
            var rolesByUser = roleAssignments
                .GroupBy(x => x.UserId)
                .ToDictionary(
                    g => g.Key,
                    g => g
                        .OrderBy(x => x.RoleName)
                        .Select(x => new RoleSummaryViewModel
                        {
                            Id = x.RoleId,
                            Name = x.RoleName,
                            Description = x.RoleDescription
                        })
                        .ToList());

            // 9. Build the final user ViewModels.
            var result = users.Select(user =>
            {
                var vm = user.Adapt<UserWithRolesViewModel>();

                vm.ProfilePictureUrl = profilePictureStorage.BuildUrl(
                    user.Id,
                    user.ProfilePicture);

                vm.Roles = rolesByUser.TryGetValue(user.Id, out var roles)
                    ? roles
                    : new List<RoleSummaryViewModel>();

                return vm;
            }).ToList();

            // 10. Return the paginated result.
            return new PagedResult<UserWithRolesViewModel>
            {
                Items = result,
                TotalCount = total,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<UserViewModel> CreateAsync(
            UserCreateInput input,
            CancellationToken ct = default)
        {
            var email = NormalizeEmail(input.Email);
            await EnsureEmailIsFreeAsync(email, null, ct);

            var u = new Domain.Models.User
            {
                Email = email,
                Name = input.Name.Trim()
            };

            repo.Insert(u);

            await SendWelcomeEmailAsync(u, ct);

            return Map(u);
        }

        private async Task SendWelcomeEmailAsync(
            Domain.Models.User user,
            CancellationToken ct)
        {
            var safeName = WebUtility.HtmlEncode(user.Name);

            var emailInput = new SendEmailInput
            {
                To = user.Email,
                Subject = "Welcome to ProjectSetup",
                Body = $"<p>Hello {safeName},</p><p>Your account has been created successfully.</p><p>Welcome aboard!</p>",
                IsHtml = true
            };

            try
            {
                await emailService.SendAsync(emailInput, ct);
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Failed to send welcome email to {Email} after user creation.",
                    user.Email);
            }
        }

        public async Task<UserViewModel> UpdateAsync(
            Guid id,
            UserUpdateInput input,
            CancellationToken ct = default)
        {
            var u = await FindAsync(id, ct);

            var email = NormalizeEmail(input.Email);
            await EnsureEmailIsFreeAsync(email, id, ct);

            u.Email = email;
            u.Name = input.Name.Trim();
            u.Disabled = input.Disabled;
            u.ModifiedDate = DateTime.UtcNow;

            await repo.SaveAsync(ct);

            return Map(u);
        }

        public async Task DeleteAsync(
            Guid id,
            CancellationToken ct = default)
        {
            var u = await FindAsync(id, ct);

            repo.Delete(u);

            await repo.SaveAsync(ct);
        }

        public async Task<IReadOnlyList<string>> GetRolesAsync(
            Guid id,
            CancellationToken ct = default)
        {
            var exists = await repo.GetAll()
                .AsNoTracking()
                .AnyAsync(x => x.Id == id, ct);

            if (!exists)
                throw new NotFoundException($"User {id} not found.");

            return await roleRepo.GetAll()
                .AsNoTracking()
                .Where(r => r.UserRoles.Any(
                    ur => ur.UserId == id && ur.IsActive))
                .OrderBy(r => r.Name)
                .Select(r => r.Name)
                .ToListAsync(ct);
        }

        public async Task<UserViewModel> UploadProfilePictureAsync(
            Guid id,
            IFormFile file,
            CancellationToken ct = default)
        {
            var u = await FindAsync(id, ct);

            u.ProfilePicture = await profilePictureStorage.SaveAsync(
                u.Id,
                file,
                u.ProfilePicture,
                ct);

            u.ModifiedDate = DateTime.UtcNow;

            await repo.SaveAsync(ct);

            return Map(u);
        }

        public async Task<(string FilePath, string ContentType)?> GetProfilePictureAsync(
            Guid id,
            CancellationToken ct = default)
        {
            var fileName = await repo.GetAll()
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Select(x => x.ProfilePicture)
                .FirstOrDefaultAsync(ct);

            return profilePictureStorage.ResolveFile(fileName);
        }

        private async Task<Domain.Models.User> FindAsync(
            Guid id,
            CancellationToken ct)
            => await repo.GetAll()
                .FirstOrDefaultAsync(x => x.Id == id, ct)
                ?? throw new NotFoundException($"User {id} not found.");

        private async Task EnsureEmailIsFreeAsync(
            string email,
            Guid? exceptId,
            CancellationToken ct)
        {
            if (await repo.GetAll().AnyAsync(
                x => x.Email == email && x.Id != exceptId, ct))
            {
                throw new InvalidOperationException(
                    "A user with this email already exists.");
            }
        }

        private static string NormalizeEmail(string email)
            => email.Trim().ToLowerInvariant();
    }
}
