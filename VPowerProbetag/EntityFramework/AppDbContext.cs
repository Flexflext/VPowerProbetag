using Microsoft.EntityFrameworkCore;
using VPowerProbetag.EntityFramework.Entities;

namespace VPowerProbetag.EntityFramework
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> User => Set<User>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<Right> Rights => Set<Right>();
        public DbSet<RoleToRight> RoleToRights => Set<RoleToRight>();
        public DbSet<UserToRole> UserToRole => Set<UserToRole>();
        public DbSet<VehicleData> VehicleData => Set<VehicleData>();


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}

