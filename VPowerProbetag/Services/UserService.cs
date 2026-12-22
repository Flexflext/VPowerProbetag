using FluentValidation;
using Radzen;
using VPowerProbetag.EntityFramework.Repositories;
using VPowerProbetag.EntityFramework.UnitOfWorks;
using VPowerProbetag.Models;
using VPowerProbetag.Validation;

namespace VPowerProbetag.Services
{
    public class UserService : BaseService
    {
        private readonly IValidator<UserEditModel> _validator;

        public UserService(IUnitOfWorkFactory uowFactory, IValidator<UserEditModel> validator) : base(uowFactory)
        {
            _validator = validator;
        }

        internal async Task<LoadDataModel<UserModel>> GetUsersAsync(LoadDataArgs args)
        {
            await using (var uow = await _uowFactory.CreateAsync())
            {
                return await uow.GetRepository<UserRepo>().GetUserModelsAsync(args);
            }
        }

        public async Task<UserModel?> GetUserAsync(int id)
        {
            await using (var uow = await _uowFactory.CreateAsync())
            {
                var user = await uow.GetRepository<UserRepo>().GetByIdAsync(id);

                return user is null ? null : new UserModel { Id = user.Id, Login = user.Login };
            }
        }

        public async Task UpdateUserAsync(int id, UserEditModel model)
        {
            model.Id = id;
            await _validator.EnsureValidAsync(model);

            await using (var uow = await _uowFactory.CreateAsync())
            {
                await uow.GetRepository<UserRepo>().UpdateAsync(id, model.Login.Trim(), model.Password);
                await uow.SaveChangesAsync();
            }
        }

        public async Task CreateUserAsync(UserEditModel model)
        {
            model.Id = 0;
            await _validator.EnsureValidAsync(model);

            await using (var uow = await _uowFactory.CreateAsync())
            {
                uow.GetRepository<UserRepo>().Create(model.Login.Trim(), model.Password!);
                await uow.SaveChangesAsync();
            }
        }
    }
}
