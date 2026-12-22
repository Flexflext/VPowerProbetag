using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Radzen;
using VPowerProbetag.EntityFramework.Entities;
using VPowerProbetag.EntityFramework.UnitOfWorks;
using VPowerProbetag.Models;
using VPowerProbetag.Validation;

namespace VPowerProbetag.Services;

public class RoleService : BaseService
{
    private readonly IValidator<RoleEditModel> _validator;

    public RoleService(IUnitOfWorkFactory uowFactory, IValidator<RoleEditModel> validator) : base(uowFactory)
    {
        _validator = validator;
    }

    public async Task<LoadDataModel<RoleModel>> GetRolesAsync(LoadDataArgs args)
    {
        await using var uow = await _uowFactory.CreateAsync();
        return await uow.GetRepository<RoleRepository>().GetRoleModelsAsync(args);
    }

    public async Task<RoleEditModel?> GetRoleAsync(int id)
    {
        await using var uow = await _uowFactory.CreateAsync();
        return await uow.GetRepository<RoleRepository>().GetEditModelAsync(id);
    }

    public async Task<List<RightModel>> GetRightsAsync()
    {
        await using var uow = await _uowFactory.CreateAsync();
        return await uow.Repository<Right>()
            .Query()
            .OrderBy(r => r.RightName)
            .Select(r => new RightModel { Id = r.Id, RightName = r.RightName })
            .ToListAsync();
    }

    public async Task<List<UserModel>> GetUsersAsync()
    {
        await using var uow = await _uowFactory.CreateAsync();
        return await uow.Repository<User>()
            .Query()
            .OrderBy(u => u.Login)
            .Select(u => new UserModel { Id = u.Id, Login = u.Login })
            .ToListAsync();
    }

    public async Task CreateRoleAsync(RoleEditModel model)
    {
        model.Id = 0;
        await _validator.EnsureValidAsync(model);
        model.RoleName = model.RoleName.Trim();

        await using var uow = await _uowFactory.CreateAsync();
        uow.GetRepository<RoleRepository>().Create(model);
        await uow.SaveChangesAsync();
    }

    public async Task UpdateRoleAsync(int id, RoleEditModel model)
    {
        model.Id = id;
        await _validator.EnsureValidAsync(model);
        model.RoleName = model.RoleName.Trim();

        await using var uow = await _uowFactory.CreateAsync();
        await uow.GetRepository<RoleRepository>().UpdateAsync(id, model);
        await uow.SaveChangesAsync();
    }
}