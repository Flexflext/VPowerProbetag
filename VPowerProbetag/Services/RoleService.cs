using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Radzen;
using VPowerProbetag.EntityFramework.Entities;
using VPowerProbetag.EntityFramework.Repositories;
using VPowerProbetag.EntityFramework.UnitOfWorks;
using VPowerProbetag.Enums;
using VPowerProbetag.Infrastructure;
using VPowerProbetag.Models;
using VPowerProbetag.Validation;

namespace VPowerProbetag.Services;

public class RoleService : BaseService
{
    private const string NoRight = "Sie haben keine Berechtigung, Rollen zu verwalten.";

    private readonly IValidator<RoleEditModel> _validator;
    private readonly RightService _rightService;
    private readonly RightsChangedNotifier _notifier;

    public RoleService(
        IUnitOfWorkFactory uowFactory,
        IValidator<RoleEditModel> validator,
        RightService rightService,
        RightsChangedNotifier notifier) : base(uowFactory)
    {
        _validator = validator;
        _rightService = rightService;
        _notifier = notifier;
    }

    public async Task<LoadDataModel<RoleModel>> GetRolesAsync(LoadDataArgs args)
    {
        await _rightService.EnsureRightAsync(RightTypes.AdminAccess, NoRight);

        await using var uow = await _uowFactory.CreateAsync();
        return await uow.GetRepository<RoleRepository>().GetRoleModelsAsync(args);
    }

    public async Task<RoleEditModel?> GetRoleAsync(int id)
    {
        await _rightService.EnsureRightAsync(RightTypes.AdminAccess, NoRight);

        await using var uow = await _uowFactory.CreateAsync();
        return await uow.GetRepository<RoleRepository>().GetEditModelAsync(id);
    }

    public async Task<List<RightModel>> GetRightsAsync()
    {
        await _rightService.EnsureRightAsync(RightTypes.AdminAccess, NoRight);

        await using var uow = await _uowFactory.CreateAsync();
        return await uow.Repository<Right>()
            .Query()
            .OrderBy(r => r.RightName)
            .Select(r => new RightModel { Id = r.Id, RightName = r.RightName })
            .ToListAsync();
    }

    public async Task<List<UserModel>> GetUsersAsync()
    {
        await _rightService.EnsureRightAsync(RightTypes.AdminAccess, NoRight);

        await using var uow = await _uowFactory.CreateAsync();
        return await uow.Repository<User>()
            .Query()
            .OrderBy(u => u.Login)
            .Select(u => new UserModel { Id = u.Id, Login = u.Login })
            .ToListAsync();
    }

    public async Task CreateRoleAsync(RoleEditModel model)
    {
        await _rightService.EnsureRightAsync(RightTypes.AdminAccess, NoRight);

        model.Id = 0;
        await _validator.EnsureValidAsync(model);

        await using var uow = await _uowFactory.CreateAsync();
        uow.GetRepository<RoleRepository>().Create(model);
        await uow.SaveChangesAsync();

        _notifier.Notify();
    }

    public async Task UpdateRoleAsync(int id, RoleEditModel model)
    {
        await _rightService.EnsureRightAsync(RightTypes.AdminAccess, NoRight);

        model.Id = id;
        await _validator.EnsureValidAsync(model);

        await using var uow = await _uowFactory.CreateAsync();
        await uow.GetRepository<RoleRepository>().UpdateAsync(id, model);
        await uow.SaveChangesAsync();

        _notifier.Notify();
    }

    public async Task DeleteRoleAsync(int id)
    {
        var currentUserId = await _rightService.EnsureRightAsync(RightTypes.AdminAccess, NoRight);

        await using var uow = await _uowFactory.CreateAsync();
        var repository = uow.GetRepository<RoleRepository>();
        var role = await repository.GetByIdAsync(id)
            ?? throw new InvalidOperationException("Rolle wurde nicht gefunden.");

        // Sonst könnte am Ende niemand mehr Benutzer und Rollen verwalten.
        if (!await repository.HasRightWithoutRoleAsync(currentUserId, RightTypes.AdminAccess, id))
            throw new InvalidOperationException("Diese Rolle gibt Ihnen selbst den Admin-Zugriff und kann daher nicht gelöscht werden.");

        repository.Remove(role);
        await uow.SaveChangesAsync();

        _notifier.Notify();
    }
}