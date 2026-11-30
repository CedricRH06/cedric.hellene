
using Mapster;
using Microsoft.EntityFrameworkCore;
using ProjectSetup.Shared.Modules.Common.Data.Factory.Interfaces;
using ProjectSetup.Shared.Modules.Common.Data.Repo.Interfaces;
using ProjectSetup.Shared.Modules.Common.Domain.ViewModels;
using ProjectSetup.Shared.Modules.Common.Exceptions;
using ProjectSetup.Shared.Modules.Identity.Domain.Inputs;
using ProjectSetup.Shared.Modules.Identity.Domain.ViewModels;

namespace ProjectSetup.Shared.Modules.Identity.Services.Role
{
    public class RoleService(IGuidRepoFactory<Domain.Models.Role> repoFactory)
        : IRoleService
    {
        private readonly IGuidRepo<Domain.Models.Role> repo =
            repoFactory.GetRepo();

        private static RoleViewModel Map(Domain.Models.Role r)
            => r.Adapt<RoleViewModel>();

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
