using System.Linq.Expressions;
namespace VPowerProbetag.EntityFramework.Repositories
{

    public interface IRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<List<T>> GetAllAsync(CancellationToken ct = default);
        Task<List<T>> WhereAsync(Expression<Func<T, bool>> filter, CancellationToken ct = default);
        Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> filter, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<T, bool>>? filter = null, CancellationToken ct = default);

        IQueryable<T> Query(bool tracking = false);

        void Add(T entity);
        void AddRange(IEnumerable<T> entities);
        void Remove(T entity);
    }
}
