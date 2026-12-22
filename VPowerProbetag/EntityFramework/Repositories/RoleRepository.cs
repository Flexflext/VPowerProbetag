using Microsoft.EntityFrameworkCore;
using Radzen;
using VPowerProbetag.EntityFramework.Entities;
using VPowerProbetag.Enums;
using VPowerProbetag.Models;

namespace VPowerProbetag.EntityFramework.Repositories
{
    public class RoleRepository : Repository<Role>
    {
        public RoleRepository(AppDbContext context) : base(context)
        {
        }

        public Task<LoadDataModel<RoleModel>> GetRoleModelsAsync(LoadDataArgs args, CancellationToken ct = default)
        {
            return Query()
                .Select(r => new RoleModel
                {
                    Id = r.Id,
                    RoleName = r.RoleName,
                    RightCount = r.RoleToRightsNavigations.Count,
                    UserCount = r.UserToRoleNavigations.Count
                })
                .ToPagedAsync(args, defaultSort: nameof(RoleModel.RoleName), ct);
        }

        public Task<RoleEditModel?> GetEditModelAsync(int id, CancellationToken ct = default)
        {
            return Query()
                .Where(r => r.Id == id)
                .Select(r => new RoleEditModel
                {
                    Id = r.Id,
                    RoleName = r.RoleName,
                    RightIds = r.RoleToRightsNavigations.Select(rr => rr.RightId).ToList(),
                    UserIds = r.UserToRoleNavigations.Select(ur => ur.UserId).ToList()
                })
                .FirstOrDefaultAsync(ct);
        }

        public void Create(RoleEditModel model)
        {
            var role = new Role();
            Apply(role, model);
            Add(role);
        }

        public async Task UpdateAsync(int id, RoleEditModel model, CancellationToken ct = default)
        {
            var role = await Set
                .Include(r => r.RoleToRightsNavigations)
                .Include(r => r.UserToRoleNavigations)
                .FirstOrDefaultAsync(r => r.Id == id, ct)
                ?? throw new InvalidOperationException("Rolle wurde nicht gefunden.");

            Apply(role, model);
        }

        public Task<bool> HasRightWithoutRoleAsync(int userId, RightTypes right, int roleId, CancellationToken ct = default)
        {
            return AnyAsync(r => r.Id != roleId
                && r.UserToRoleNavigations.Any(ur => ur.UserId == userId)
                && r.RoleToRightsNavigations.Any(rr => rr.RightNavigation.Type == right), ct);
        }

        private static void Apply(Role role, RoleEditModel model)
        {
            role.RoleName = model.RoleName.Trim();

            SyncLinks(role.RoleToRightsNavigations, model.RightIds, link => link.RightId, id => new RoleToRight { RightId = id });
            SyncLinks(role.UserToRoleNavigations, model.UserIds, link => link.UserId, id => new UserToRole { UserId = id });
        }

        private static void SyncLinks<TLink>(
            ICollection<TLink> links,
            IEnumerable<int>? selectedIds,
            Func<TLink, int> getId,
            Func<int, TLink> create)
        {
            // Eine geleerte Auswahl liefert null.
            var selected = selectedIds?.ToHashSet() ?? [];
            var existing = links.Select(getId).ToHashSet();

            foreach (var link in links.Where(l => !selected.Contains(getId(l))).ToList())
                links.Remove(link);

            foreach (var id in selected.Except(existing))
                links.Add(create(id));
        }
    }
}
