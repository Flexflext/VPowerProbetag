using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using VPowerProbetag.EntityFramework;
using VPowerProbetag.EntityFramework.Entities;
using VPowerProbetag.EntityFramework.UnitOfWorks;
using VPowerProbetag.Enums;
using VPowerProbetag.Services;

namespace VPowerProbetag.Tests.Infrastructure
{
    /// <summary>
    /// Eigene SQLite-Datenbank im Arbeitsspeicher pro Test. Es wird weder LocalDB noch die echte Datenbank berührt.
    /// </summary>
    public sealed class TestDatabase : IDbContextFactory<AppDbContext>, IDisposable
    {
        private readonly SqliteConnection _connection = new("Data Source=:memory:");
        private readonly DbContextOptions<AppDbContext> _options;

        public TestDatabase()
        {
            _connection.Open();
            _options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_connection).Options;

            using var context = CreateDbContext();
            context.Database.EnsureCreated();

            UowFactory = new UnitOfWorkFactory(this, new ServiceCollection().BuildServiceProvider());
        }

        public IUnitOfWorkFactory UowFactory { get; }

        public AppDbContext CreateDbContext() => new(_options);

        public void Add(params object[] entities)
        {
            using var context = CreateDbContext();
            context.AddRange(entities);
            context.SaveChanges();
        }

        public User AddUser(string login, params RightTypes[] rights)
        {
            var user = new User
            {
                Login = login,
                UserToRoleNavigations =
                [
                    new UserToRole
                    {
                        RoleNavigation = new Role
                        {
                            RoleName = $"Rolle {login}",
                            RoleToRightsNavigations = rights
                                .Select(r => new RoleToRight { RightNavigation = new Right { RightName = r.ToString(), Type = r } })
                                .ToList()
                        }
                    }
                ]
            };

            Add(user);
            return user;
        }

        public RightService RightService(int? userId) => new(UowFactory, new FakeAuthenticationStateProvider(userId));

        public void Dispose() => _connection.Dispose();
    }
}
