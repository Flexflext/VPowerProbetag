using Microsoft.EntityFrameworkCore;

namespace VPowerProbetag.EntityFramework.UnitOfWorks
{
    public class UnitOfWorkFactory : IUnitOfWorkFactory
    {
        private readonly IDbContextFactory<AppDbContext> _dbFactory;
        private readonly IServiceProvider _services;

        public UnitOfWorkFactory(IDbContextFactory<AppDbContext> dbFactory, IServiceProvider services)
        {
            _dbFactory = dbFactory;
            _services = services;
        }

        public async Task<IUnitOfWork> CreateAsync(CancellationToken ct = default)
        {
            return new UnitOfWork(await _dbFactory.CreateDbContextAsync(ct), _services);
        }
    }
}
