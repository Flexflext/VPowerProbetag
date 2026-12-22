using System.Linq.Expressions;

namespace VPowerProbetag.EntityFramework.Repositories
{
    public interface IRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<T, bool>> filter, CancellationToken ct = default);

        /// <summary>Lesende Abfrage. Geladene Einträge werden nicht auf Änderungen überwacht.</summary>
        IQueryable<T> Query();

        void Add(T entity);
        void Remove(T entity);
    }
}
