using Microsoft.Extensions.DependencyInjection;
using VPowerProbetag.EntityFramework.Repositories;

namespace VPowerProbetag.EntityFramework.UnitOfWorks
{
    public sealed class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private readonly IServiceProvider _services;
        private readonly Dictionary<Type, object> _repositories = [];

        public UnitOfWork(AppDbContext context, IServiceProvider services)
        {
            _context = context;
            _services = services;
        }

        public IRepository<TEntity> Repository<TEntity>() where TEntity : class =>
            GetOrCreate<Repository<TEntity>>();

        public TRepository GetRepository<TRepository>() where TRepository : class =>
            GetOrCreate<TRepository>();

        private TRepo GetOrCreate<TRepo>() where TRepo : class
        {
            if (!_repositories.TryGetValue(typeof(TRepo), out var repo))
            {
                repo = ActivatorUtilities.CreateInstance<TRepo>(_services, _context);
                _repositories[typeof(TRepo)] = repo;
            }
            return (TRepo)repo;
        }

        public Task<int> SaveChangesAsync(CancellationToken ct = default) =>
            _context.SaveChangesAsync(ct);

        public ValueTask DisposeAsync() => _context.DisposeAsync();
    }
}
