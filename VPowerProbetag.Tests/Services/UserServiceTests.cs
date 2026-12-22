using Radzen;
using VPowerProbetag.EntityFramework.Entities;
using VPowerProbetag.Enums;
using VPowerProbetag.Infrastructure;
using VPowerProbetag.Models;
using VPowerProbetag.Services;
using VPowerProbetag.Tests.Infrastructure;
using VPowerProbetag.Validation;

namespace VPowerProbetag.Tests.Services
{
    public sealed class UserServiceTests : IDisposable
    {
        private readonly TestDatabase _db = new();
        private readonly PasswortService _passwords = new();
        private readonly UserService _service;
        private readonly User _admin;

        public UserServiceTests()
        {
            _admin = _db.AddUser("admin", RightTypes.AdminAccess);
            _service = CreateService(_admin.Id);
        }

        private UserService CreateService(int userId) =>
            new(_db.UowFactory, new UserEditValidator(_db.UowFactory), _passwords, _db.RightService(userId), new RightsChangedNotifier());

        public void Dispose() => _db.Dispose();

        private User SingleUser()
        {
            using var context = _db.CreateDbContext();
            return Assert.Single(context.User, u => u.Id != _admin.Id);
        }

        [Fact]
        public async Task Loeschen_entfernt_den_Benutzer()
        {
            var user = _db.AddUser("max", RightTypes.ViewVehicle);

            await _service.DeleteUserAsync(user.Id);

            using var context = _db.CreateDbContext();
            Assert.Equal("admin", Assert.Single(context.User).Login);
        }

        [Fact]
        public async Task Man_kann_sich_nicht_selbst_loeschen()
        {
            await Assert.ThrowsAsync<InvalidOperationException>(() => _service.DeleteUserAsync(_admin.Id));
        }

        [Fact]
        public async Task Ohne_Admin_Recht_ist_keine_Aenderung_moeglich()
        {
            var editor = _db.AddUser("editor", RightTypes.EditVehicle);
            var service = CreateService(editor.Id);
            var model = new UserEditModel { Login = "neu", Password = "geheim123", PasswordConfirm = "geheim123" };

            await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateUserAsync(model));
            await Assert.ThrowsAsync<InvalidOperationException>(() => service.UpdateUserAsync(_admin.Id, model));
            await Assert.ThrowsAsync<InvalidOperationException>(() => service.DeleteUserAsync(_admin.Id));

            using var context = _db.CreateDbContext();
            Assert.Equal(["admin", "editor"], context.User.Select(u => u.Login).ToList().Order());
        }

        [Fact]
        public async Task Ohne_Admin_Recht_ist_kein_Lesen_moeglich()
        {
            var service = CreateService(_db.AddUser("viewer", RightTypes.ViewVehicle).Id);

            await Assert.ThrowsAsync<InvalidOperationException>(() => service.GetUsersAsync(new LoadDataArgs()));
            await Assert.ThrowsAsync<InvalidOperationException>(() => service.GetUserAsync(_admin.Id));
        }

        [Fact]
        public async Task Neuer_Benutzer_wird_mit_gehashtem_Passwort_gespeichert()
        {
            await _service.CreateUserAsync(new UserEditModel { Login = " max ", Password = "geheim123", PasswordConfirm = "geheim123" });

            var user = SingleUser();
            Assert.Equal("max", user.Login);
            Assert.NotEqual("geheim123", user.PasswordHash);
            Assert.True(_passwords.Check(user, "geheim123"));
            Assert.False(_passwords.Check(user, "falsch123"));
        }

        [Fact]
        public async Task Leeres_Passwort_laesst_das_alte_bestehen()
        {
            await _service.CreateUserAsync(new UserEditModel { Login = "max", Password = "geheim123", PasswordConfirm = "geheim123" });

            await _service.UpdateUserAsync(SingleUser().Id, new UserEditModel { Login = "moritz" });

            var user = SingleUser();
            Assert.Equal("moritz", user.Login);
            Assert.True(_passwords.Check(user, "geheim123"));
        }
    }
}
