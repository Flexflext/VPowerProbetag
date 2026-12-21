using VPowerProbetag.EntityFramework.Repositories;

namespace VPowerProbetag.EntityFramework.UnitOfWorks
{
    public interface IUnitOfWork : IAsyncDisposable
    {
        IRepository<TEntity> Repository<TEntity>() where TEntity : class;

        TRepository GetRepository<TRepository>() where TRepository : class;

        Task<int> SaveChangesAsync(CancellationToken ct = default);
    }
}

