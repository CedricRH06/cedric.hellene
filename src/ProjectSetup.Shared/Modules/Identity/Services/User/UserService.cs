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

        public async Task<UserViewModel?> GetAsync(Guid id, CancellationToken ct = default)
            => await repo.GetAll().AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct) is { } u ? Map(u) : null;

        public async Task<PagedResult<UserViewModel>> SearchAsync(string? q, int page, int pageSize, CancellationToken ct = default)
        {
            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 200);

            var query = repo.GetAll().AsNoTracking();
            if (!string.IsNullOrWhiteSpace(q))
            {
                var t = q.Trim().ToLower();
                query = query.Where(x => x.Email.ToLower().Contains(t) || x.Name.ToLower().Contains(t));
            }

            var total = await query.CountAsync(ct);
            var items = await query
                .OrderBy(x => x.Name).ThenBy(x => x.Email)
                .Skip((page - 1) * pageSize).Take(pageSize)
                .ToListAsync(ct);

            return new PagedResult<UserViewModel> { Items = items.Select(Map).ToList(), TotalCount = total, Page = page, PageSize = pageSize };
        }

        public async Task<UserViewModel> CreateAsync(UserCreateInput input, CancellationToken ct = default)
        {
            var email = NormalizeEmail(input.Email);
            await EnsureEmailIsFreeAsync(email, null, ct);

            var u = new Domain.Models.User { Email = email, Name = input.Name.Trim() };
            repo.Insert(u);

            await SendWelcomeEmailAsync(u, ct);

            return Map(u);
        }

        private async Task SendWelcomeEmailAsync(Domain.Models.User user, CancellationToken ct)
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
                logger.LogError(ex, "Failed to send welcome email to {Email} after user creation.", user.Email);
            }
        }

        public async Task<UserViewModel> UpdateAsync(Guid id, UserUpdateInput input, CancellationToken ct = default)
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

        public async Task DeleteAsync(Guid id, CancellationToken ct = default)
        {
            var u = await FindAsync(id, ct);
            repo.Delete(u);
            await repo.SaveAsync(ct);
        }

        public async Task<IReadOnlyList<string>> GetRolesAsync(Guid id, CancellationToken ct = default)
        {
            var exists = await repo.GetAll().AsNoTracking().AnyAsync(x => x.Id == id, ct);
            if (!exists)
                throw new NotFoundException($"User {id} not found.");

            return await roleRepo.GetAll()
                .AsNoTracking()
                .Where(r => r.UserRoles.Any(ur => ur.UserId == id && ur.IsActive))
                .OrderBy(r => r.Name)
                .Select(r => r.Name)
                .ToListAsync(ct);
        }

        public async Task<UserViewModel> UploadProfilePictureAsync(Guid id, IFormFile file, CancellationToken ct = default)
        {
            var u = await FindAsync(id, ct);
            u.ProfilePicture = await profilePictureStorage.SaveAsync(u.Id, file, u.ProfilePicture, ct);
            u.ModifiedDate = DateTime.UtcNow;
            await repo.SaveAsync(ct);
            return Map(u);
        }

        public async Task<(string FilePath, string ContentType)?> GetProfilePictureAsync(Guid id, CancellationToken ct = default)
        {
            var fileName = await repo.GetAll()
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Select(x => x.ProfilePicture)
                .FirstOrDefaultAsync(ct);

            return profilePictureStorage.ResolveFile(fileName);
        }

        private async Task<Domain.Models.User> FindAsync(Guid id, CancellationToken ct)
            => await repo.GetAll().FirstOrDefaultAsync(x => x.Id == id, ct)
               ?? throw new NotFoundException($"User {id} not found.");

        private async Task EnsureEmailIsFreeAsync(string email, Guid? exceptId, CancellationToken ct)
        {
            if (await repo.GetAll().AnyAsync(x => x.Email == email && x.Id != exceptId, ct))
                throw new InvalidOperationException("A user with this email already exists.");
        }

        private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();
    }
}
