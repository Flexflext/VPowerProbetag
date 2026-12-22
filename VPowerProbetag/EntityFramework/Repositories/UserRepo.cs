using Microsoft.EntityFrameworkCore;
using Radzen;
using VPowerProbetag.EntityFramework.Entities;
using VPowerProbetag.Enums;
using VPowerProbetag.Models;
using VPowerProbetag.Services;

namespace VPowerProbetag.EntityFramework.Repositories
{
    public class UserRepo : Repository<User>
    {
        private readonly PasswortService _passwordService;
        public UserRepo(AppDbContext context, PasswortService passwordService) : base(context)
        {
            _passwordService = passwordService;
        }


        public Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default) =>
            Set.SingleOrDefaultAsync(u => u.Login == username, ct);

        public async Task<User?> ValidateCredentialsAsync(string username, string password, CancellationToken ct = default)
        {
            var user = await GetByUsernameAsync(username, ct);
            return user != null && _passwordService.Check(user, password) ? user : null;
        }

        // Fachliche Prüfungen liegen im UserEditValidator und laufen vorher im Service.
        public User Create(string username, string password)
        {
            var user = new User { Login = username };
            user.PasswordHash = _passwordService.Hash(user, password);
            Add(user);
            return user;
        }

        public Task<LoadDataModel<UserModel>> GetUserModelsAsync(LoadDataArgs args, CancellationToken ct = default)
        {
            var query = Set
                .AsNoTracking()
                .Select(u => new UserModel
                {
                    Id = u.Id,
                    Login = u.Login
                });

            return ToPagedAsync(query, args, q => q.OrderBy(u => u.Login), ct);
        }

        public async Task UpdateAsync(int id, string login, string? newPassword, CancellationToken ct = default)
        {
            var user = await GetByIdAsync(id, ct)
                ?? throw new InvalidOperationException("Benutzer wurde nicht gefunden.");

            user.Login = login;

            if (!string.IsNullOrEmpty(newPassword))
                user.PasswordHash = _passwordService.Hash(user, newPassword);
        }

        public Task<List<RightTypes>> GetRightTypesAsync(int userId, CancellationToken ct = default)
        {
            return Context.Set<UserToRole>()
                .Where(ur => ur.UserId == userId)
                .Join(Context.Set<RoleToRight>(),
                      ur => ur.RoleId,
                      rr => rr.RoleId,
                      (ur, rr) => rr.RightId)
                .Join(Context.Set<Right>(),
                      rightId => rightId,
                      r => r.Id,
                      (rightId, r) => r.Type)
                .Distinct()
                .ToListAsync(ct);
        }
    }
}
