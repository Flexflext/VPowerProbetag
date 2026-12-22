    using Microsoft.EntityFrameworkCore;
using VPowerProbetag.EntityFramework.Entities;
namespace VPowerProbetag.EntityFramework
{

    public static class DbSeeder
    {
        public static async Task SeedAsync(DbContext context, CancellationToken ct = default)
        {
            if (!await context.Set<User>().AnyAsync(ct))
            {
                context.Set<User>().AddRange(SeedData.Users());
                await context.SaveChangesAsync(ct);
            }

            if (!await context.Set<Role>().AnyAsync(ct))
            {
                context.Set<Role>().AddRange(SeedData.Roles());
                await context.SaveChangesAsync(ct);
            }

            if (!await context.Set<Right>().AnyAsync(ct))
            {
                context.Set<Right>().AddRange(SeedData.Rights());
                await context.SaveChangesAsync(ct);
            }

            if (!await context.Set<RoleToRight>().AnyAsync(ct))
            {
                var roleIds = await context.Set<Role>().ToDictionaryAsync(r => r.RoleName, r => r.Id, ct);
                var rightIds = await context.Set<Right>().ToDictionaryAsync(r => r.Type, r => r.Id, ct);

                context.Set<RoleToRight>().AddRange(SeedData.RoleToRights(roleIds, rightIds));
                await context.SaveChangesAsync(ct);
            }

            if (!await context.Set<UserToRole>().AnyAsync(ct))
            {
                var roleIds = await context.Set<Role>().ToDictionaryAsync(r => r.RoleName, r => r.Id, ct);
                var userIds = await context.Set<User>().ToDictionaryAsync(r => r.Login, r => r.Id, ct);

                context.Set<UserToRole>().AddRange(SeedData.UserToRoles(roleIds, userIds));
                await context.SaveChangesAsync(ct);
            }

            if (!await context.Set<VehicleData>().AnyAsync(ct))
            {
                context.Set<VehicleData>().AddRange(SeedData.Vehicles());
                await context.SaveChangesAsync(ct);
            }
        }

        public static void Seed(DbContext context)
        {
            SeedAsync(context).GetAwaiter().GetResult();
        }
    }
}
