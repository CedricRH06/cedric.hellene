using Mapster;
using Microsoft.EntityFrameworkCore;
using ProjectSetup.Shared.Modules.Common.Data.Factory.Interfaces;
using ProjectSetup.Shared.Modules.Common.Data.Repo.Interfaces;
using ProjectSetup.Shared.Modules.Common.Domain.ViewModels;
using ProjectSetup.Shared.Modules.Common.Exceptions;
using ProjectSetup.Shared.Modules.Identity.Domain.Inputs;
using ProjectSetup.Shared.Modules.Identity.Domain.ViewModels;

namespace ProjectSetup.Shared.Modules.Identity.Services.User
{
    public class UserService(IGuidRepoFactory<Domain.Models.User> repoFactory) : IUserService
    {
        private readonly IGuidRepo<Domain.Models.User> repo = repoFactory.GetRepo();

        private static UserViewModel Map(Domain.Models.User u) => u.Adapt<UserViewModel>();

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
            return Map(u);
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
