using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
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

        public IRepository<TEntity> Repository<TEntity>() where TEntity : class
        {
            return GetOrCreate<Repository<TEntity>>();
        }

        public TRepository GetRepository<TRepository>() where TRepository : class
        {
            return GetOrCreate<TRepository>();
        }

        private TRepo GetOrCreate<TRepo>() where TRepo : class
        {
            if (!_repositories.TryGetValue(typeof(TRepo), out var repo))
            {
                repo = ActivatorUtilities.CreateInstance<TRepo>(_services, _context);
                _repositories[typeof(TRepo)] = repo;
            }
            return (TRepo)repo;
        }

        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            try
            {
                return await _context.SaveChangesAsync(ct);
            }
            // 2601 und 2627: eindeutiger Index verletzt. Der Validator prüft das vorher, zwei Benutzer
            // können denselben Wert aber gleichzeitig speichern.
            catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
            {
                throw new InvalidOperationException("Dieser Eintrag wurde gerade bereits von jemand anderem angelegt.", ex);
            }
        }

        public ValueTask DisposeAsync()
        {
            return _context.DisposeAsync();
        }
    }
}
