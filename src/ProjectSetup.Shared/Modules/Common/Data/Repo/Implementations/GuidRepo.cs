using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using ProjectSetup.Shared.Modules.Common.Data.Repo.Interfaces;
using ProjectSetup.Shared.Modules.Common.Domain.Models.Base;
using ProjectSetup.Shared.Modules.Common.Domain.Models.Base.Interfaces;
using ProjectSetup.Shared.Modules.Common.Exceptions;

namespace ProjectSetup.Shared.Modules.Common.Data.Repo.Implementations
{
    public class GuidRepo<T> : IGuidRepo<T> where T : GuidEntity
    {
        private readonly DbContext context;
        private readonly DbSet<T> entities;

        public GuidRepo(DbContext context)
        {
            this.context = context;
            entities = context.Set<T>();
        }

        public DbContext GetContext() => context;

        public T? Get(Guid id) => entities.SingleOrDefault(s => s.Id == id);

        public IQueryable<T> GetAll() => entities.AsQueryable();

        public IQueryable<T> GetAllIncludingDeleted() => entities.IgnoreQueryFilters();

        public IQueryable<T> Where(Expression<Func<T, bool>> predicate) => entities.Where(predicate);

        public T Insert(T o)
        {
            ArgumentNullException.ThrowIfNull(o);
            if (o.Id == Guid.Empty) o.Id = Guid.NewGuid();
            o.CreatedDate = DateTime.UtcNow;
            o.ModifiedDate = DateTime.UtcNow;
            entities.Add(o);
            Save();
            return o;
        }

        public void InsertRange(IEnumerable<T> o) => entities.AddRange(o);

        public void Save()
        {
            try { context.SaveChanges(); }
            catch (DbUpdateException ex) { throw Translate(ex); }
        }

        public async Task SaveAsync(CancellationToken ct = default)
        {
            try { await context.SaveChangesAsync(ct); }
            catch (DbUpdateException ex) { throw Translate(ex); }
        }

        public virtual void Delete(T o)
        {
            if (o is IDel del)
            {
                del.DeletedDate = DateTime.UtcNow;
                o.ModifiedDate = DateTime.UtcNow;
            }
            else
                entities.Remove(o);
        }

        public void Restore(T o)
        {
            if (o is IDel del)
                del.DeletedDate = null;
        }

        private static Exception Translate(DbUpdateException ex) => ex.InnerException switch
        {
            PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } pg => new DuplicateEntryException(pg.MessageText, ex),
            { Message: { } message } => new CustomDbException(message, ex),
            _ => new RepositoryException("Database error occurred.", ex)
        };
    }
}
