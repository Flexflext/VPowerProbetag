using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace VPowerProbetag.EntityFramework.Repositories
{
    /// <summary>Gemeinsamer Datenzugriff aller Entitäten. Gespeichert wird erst über <c>IUnitOfWork.SaveChangesAsync</c>.</summary>
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly AppDbContext Context;
        protected DbSet<T> Set => Context.Set<T>();

        public Repository(AppDbContext context)
        {
            Context = context;
        }

        public async Task<T?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await Set.FindAsync([id], ct);
        }

        public Task<bool> AnyAsync(Expression<Func<T, bool>> filter, CancellationToken ct = default)
        {
            return Set.AnyAsync(filter, ct);
        }

        public IQueryable<T> Query()
        {
            return Set.AsNoTracking();
        }

        public void Add(T entity)
        {
            Set.Add(entity);
        }

        public void Remove(T entity)
        {
            Set.Remove(entity);
        }
    }
}
