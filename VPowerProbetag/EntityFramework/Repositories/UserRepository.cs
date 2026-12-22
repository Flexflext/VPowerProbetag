using Microsoft.EntityFrameworkCore;
using Radzen;
using VPowerProbetag.EntityFramework.Entities;
using VPowerProbetag.Enums;
using VPowerProbetag.Models;

namespace VPowerProbetag.EntityFramework.Repositories
{
    public class UserRepository : Repository<User>
    {
        public UserRepository(AppDbContext context) : base(context)
        {
        }

        public Task<User?> GetByLoginAsync(string login, CancellationToken ct = default)
        {
            return Set.SingleOrDefaultAsync(u => u.Login == login, ct);
        }

        public Task<LoadDataModel<UserModel>> GetUserModelsAsync(LoadDataArgs args, CancellationToken ct = default)
        {
            return Query()
                .Select(u => new UserModel { Id = u.Id, Login = u.Login })
                .ToPagedAsync(args, defaultSort: nameof(UserModel.Login), ct);
        }

        public Task<List<RightTypes>> GetRightTypesAsync(int userId, CancellationToken ct = default)
        {
            return Context.RoleToRights
                .Where(rr => rr.RoleNavigation.UserToRoleNavigations.Any(ur => ur.UserId == userId))
                .Select(rr => rr.RightNavigation.Type)
                .Distinct()
                .ToListAsync(ct);
        }
    }
}
