using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using ProjectSetup.Shared.Modules.Common.Domain.Models.Base;

namespace ProjectSetup.Shared.Modules.Common.Data.Repo.Interfaces
{
    public interface IGuidRepo<T> where T : GuidEntity
    {
        DbContext GetContext();
        T? Get(Guid id);
        /// <summary>Soft-deleted rows are hidden by the entity's query filter.</summary>
        IQueryable<T> GetAll();
        IQueryable<T> GetAllIncludingDeleted();
        IQueryable<T> Where(Expression<Func<T, bool>> predicate);
        T Insert(T o);
        void InsertRange(IEnumerable<T> o);
        void Save();
        Task SaveAsync(CancellationToken ct = default);
        /// <summary>Soft delete for <c>IDel</c> entities, hard delete otherwise. Call Save afterwards.</summary>
        void Delete(T o);
        void Restore(T o);
    }
}
