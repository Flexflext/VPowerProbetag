using FluentValidation;
using Radzen;
using VPowerProbetag.EntityFramework.Entities;
using VPowerProbetag.EntityFramework.Repositories;
using VPowerProbetag.EntityFramework.UnitOfWorks;
using VPowerProbetag.Enums;
using VPowerProbetag.Infrastructure;
using VPowerProbetag.Models;
using VPowerProbetag.Validation;

namespace VPowerProbetag.Services
{
    public class UserService : BaseService
    {
        private const string NoRight = "Sie haben keine Berechtigung, Benutzer zu verwalten.";
        private const string NotFound = "Benutzer wurde nicht gefunden.";

        private readonly IValidator<UserEditModel> _validator;
        private readonly PasswortService _passwordService;
        private readonly RightService _rightService;
        private readonly RightsChangedNotifier _notifier;

        public UserService(
            IUnitOfWorkFactory uowFactory,
            IValidator<UserEditModel> validator,
            PasswortService passwordService,
            RightService rightService,
            RightsChangedNotifier notifier) : base(uowFactory)
        {
            _validator = validator;
            _passwordService = passwordService;
            _rightService = rightService;
            _notifier = notifier;
        }

        public async Task<LoadDataModel<UserModel>> GetUsersAsync(LoadDataArgs args)
        {
            await _rightService.EnsureRightAsync(RightTypes.AdminAccess, NoRight);

            await using var uow = await _uowFactory.CreateAsync();
            return await uow.GetRepository<UserRepository>().GetUserModelsAsync(args);
        }

        public async Task<UserModel?> GetUserAsync(int id)
        {
            await _rightService.EnsureRightAsync(RightTypes.AdminAccess, NoRight);

            await using var uow = await _uowFactory.CreateAsync();
            var user = await uow.GetRepository<UserRepository>().GetByIdAsync(id);

            return user is null ? null : new UserModel { Id = user.Id, Login = user.Login };
        }

        public async Task CreateUserAsync(UserEditModel model)
        {
            await _rightService.EnsureRightAsync(RightTypes.AdminAccess, NoRight);

            model.Id = 0;
            await _validator.EnsureValidAsync(model);

            var user = new User { Login = model.Login.Trim() };
            user.PasswordHash = _passwordService.Hash(user, model.Password!);

            await using var uow = await _uowFactory.CreateAsync();
            uow.GetRepository<UserRepository>().Add(user);
            await uow.SaveChangesAsync();
        }

        public async Task UpdateUserAsync(int id, UserEditModel model)
        {
            await _rightService.EnsureRightAsync(RightTypes.AdminAccess, NoRight);

            model.Id = id;
            await _validator.EnsureValidAsync(model);

            await using var uow = await _uowFactory.CreateAsync();
            var user = await uow.GetRepository<UserRepository>().GetByIdAsync(id)
                ?? throw new InvalidOperationException(NotFound);

            user.Login = model.Login.Trim();

            // Ein leeres Passwort bedeutet: nicht ändern.
            if (!string.IsNullOrEmpty(model.Password))
                user.PasswordHash = _passwordService.Hash(user, model.Password);

            await uow.SaveChangesAsync();
            _notifier.Notify();
        }

        public async Task DeleteUserAsync(int id)
        {
            var currentUserId = await _rightService.EnsureRightAsync(RightTypes.AdminAccess, NoRight);

            if (id == currentUserId)
                throw new InvalidOperationException("Sie können sich nicht selbst löschen.");

            await using var uow = await _uowFactory.CreateAsync();
            var repository = uow.GetRepository<UserRepository>();
            var user = await repository.GetByIdAsync(id)
                ?? throw new InvalidOperationException(NotFound);

            repository.Remove(user);
            await uow.SaveChangesAsync();
            _notifier.Notify();
        }
    }
}
