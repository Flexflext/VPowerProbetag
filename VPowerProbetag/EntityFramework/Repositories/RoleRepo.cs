using Microsoft.EntityFrameworkCore;
using Radzen;
using System.Collections.ObjectModel;
using VPowerProbetag.EntityFramework;
using VPowerProbetag.EntityFramework.Entities;
using VPowerProbetag.EntityFramework.Repositories;
using VPowerProbetag.Models;

public class RoleRepository : Repository<Role>
{
    public RoleRepository(AppDbContext context) : base(context) { }

    public Task<LoadDataModel<RoleModel>> GetRoleModelsAsync(LoadDataArgs args, CancellationToken ct = default)
    {
        var query = Set
            .AsNoTracking()
            .Select(r => new RoleModel
            {
                Id = r.Id,
                RoleName = r.RoleName,
                RightCount = r.RoleToRightsNavigations.Count,
                UserCount = r.UserToRoleNavigations.Count
            });

        return ToPagedAsync(query, args, q => q.OrderBy(r => r.RoleName), ct);
    }

    public Task<RoleEditModel?> GetEditModelAsync(int id, CancellationToken ct = default) =>
        Set.AsNoTracking()
            .Where(r => r.Id == id)
            .Select(r => new RoleEditModel
            {
                Id = r.Id,
                RoleName = r.RoleName,
                RightIds = r.RoleToRightsNavigations.Select(rr => rr.RightId).ToList(),
                UserIds = r.UserToRoleNavigations.Select(ur => ur.UserId).ToList()
            })
            .FirstOrDefaultAsync(ct);

    // Fachliche Prüfungen liegen im RoleEditValidator und laufen vorher im Service.
    public Role Create(RoleEditModel model)
    {
        var role = new Role { RoleName = model.RoleName };
        ApplyLinks(role, model);

        Add(role);
        return role;
    }

    public async Task UpdateAsync(int id, RoleEditModel model, CancellationToken ct = default)
    {
        var role = await Set
            .Include(r => r.RoleToRightsNavigations)
            .Include(r => r.UserToRoleNavigations)
            .FirstOrDefaultAsync(r => r.Id == id, ct)
            ?? throw new InvalidOperationException("Rolle wurde nicht gefunden.");

        role.RoleName = model.RoleName;
        ApplyLinks(role, model);
    }

    private void ApplyLinks(Role role, RoleEditModel model)
    {
        SyncLinks(role.RoleToRightsNavigations, model.RightIds, rr => rr.RightId, id => new RoleToRight { RightId = id });
        SyncLinks(role.UserToRoleNavigations, model.UserIds, ur => ur.UserId, id => new UserToRole { UserId = id });
    }

    /// <summary>Gleicht eine Verknüpfungsliste mit den ausgewählten Ids ab (entfernen/hinzufügen).</summary>
    private void SyncLinks<TLink>(
        ICollection<TLink> links,
        IEnumerable<int> selectedIds,
        Func<TLink, int> getId,
        Func<int, TLink> create) where TLink : class
    {
        if (links == null)
        {
            links = new Collection<TLink>();
        }

        var selected = selectedIds != null ? selectedIds.ToHashSet() : [];
        var existing = links?.Select(getId).ToHashSet();

        foreach (var link in links.Where(l => !selected.Contains(getId(l))).ToList())
            Context.Set<TLink>().Remove(link);

        

        foreach (var id in selected.Where(id => !existing.Contains(id)))
            links?.Add(create(id));
    }
}