using Radzen;
using VPowerProbetag.EntityFramework.Repositories;
using VPowerProbetag.EntityFramework.UnitOfWorks;
using VPowerProbetag.Models;

namespace VPowerProbetag.Services
{
    public class UserService : BaseService
    {
        public UserService(IUnitOfWorkFactory uowFactory) : base(uowFactory)
        {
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

        public async Task UpdateUserAsync(int id, string login, string? newPassword)
        {
            await using (var uow = await _uowFactory.CreateAsync())
            {
                await uow.GetRepository<UserRepo>().UpdateAsync(id, login.Trim(), newPassword);
                await uow.SaveChangesAsync();
            }
        }

        public async Task CreateUserAsync(string login, string password)
        {
            await using (var uow = await _uowFactory.CreateAsync())
            {
                await uow.GetRepository<UserRepo>().CreateAsync(login.Trim(), password);
                await uow.SaveChangesAsync();
            }
        }
    }
}
