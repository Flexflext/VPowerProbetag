using FluentValidation;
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
    public sealed class RoleServiceTests : IDisposable
    {
        private readonly TestDatabase _db = new();
        private readonly RoleService _service;
        private readonly RightsChangedNotifier _notifier = new();
        private readonly User _admin;
        private readonly Right _view = new() { RightName = "Ansehen", Type = RightTypes.ViewVehicle };
        private readonly Right _edit = new() { RightName = "Bearbeiten", Type = RightTypes.EditVehicle };
        private readonly User _user = new() { Login = "max" };

        public RoleServiceTests()
        {
            _db.Add(_view, _edit, _user);
            _admin = _db.AddUser("admin", RightTypes.AdminAccess);
            _service = CreateService(_admin.Id);
        }

        private RoleService CreateService(int userId) =>
            new(_db.UowFactory, new RoleEditValidator(_db.UowFactory), _db.RightService(userId), _notifier);

        public void Dispose() => _db.Dispose();

        private int RoleId(string name)
        {
            using var context = _db.CreateDbContext();
            return context.Roles.Single(r => r.RoleName == name).Id;
        }

        [Fact]
        public async Task Neue_Rolle_wird_mit_Rechten_und_Benutzern_gespeichert()
        {
            await _service.CreateRoleAsync(new RoleEditModel { RoleName = "Tester", RightIds = [_view.Id, _edit.Id], UserIds = [_user.Id] });

            var saved = await _service.GetRoleAsync(RoleId("Tester"));
            Assert.Equal(new[] { _view.Id, _edit.Id }.Order(), saved!.RightIds.Order());
            Assert.Equal([_user.Id], saved.UserIds);
        }

        [Fact]
        public async Task Bearbeiten_gleicht_Rechte_ab()
        {
            _db.Add(new Role { RoleName = "Tester", RoleToRightsNavigations = [new RoleToRight { RightId = _view.Id }] });
            var id = RoleId("Tester");

            await _service.UpdateRoleAsync(id, new RoleEditModel { RoleName = "Tester", RightIds = [_edit.Id] });

            Assert.Equal([_edit.Id], (await _service.GetRoleAsync(id))!.RightIds);
        }

        [Fact]
        public async Task Doppelter_Rollenname_wird_abgelehnt()
        {
            _db.Add(new Role { RoleName = "Tester" });

            await Assert.ThrowsAsync<ValidationException>(() => _service.CreateRoleAsync(new RoleEditModel { RoleName = "Tester" }));
        }

        [Fact]
        public async Task Ohne_Admin_Recht_ist_keine_Aenderung_moeglich()
        {
            var service = CreateService(_db.AddUser("editor", RightTypes.EditVehicle).Id);
            _db.Add(new Role { RoleName = "Tester" });
            var id = RoleId("Tester");

            await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateRoleAsync(new RoleEditModel { RoleName = "Neu" }));
            await Assert.ThrowsAsync<InvalidOperationException>(() => service.UpdateRoleAsync(id, new RoleEditModel { RoleName = "Neu" }));
            await Assert.ThrowsAsync<InvalidOperationException>(() => service.DeleteRoleAsync(id));

            Assert.Equal(id, RoleId("Tester"));
        }

        [Fact]
        public async Task Ohne_Admin_Recht_ist_kein_Lesen_moeglich()
        {
            var service = CreateService(_db.AddUser("viewer", RightTypes.ViewVehicle).Id);

            await Assert.ThrowsAsync<InvalidOperationException>(() => service.GetRolesAsync(new LoadDataArgs()));
            await Assert.ThrowsAsync<InvalidOperationException>(() => service.GetRoleAsync(RoleId("Rolle admin")));
            await Assert.ThrowsAsync<InvalidOperationException>(() => service.GetRightsAsync());
            await Assert.ThrowsAsync<InvalidOperationException>(() => service.GetUsersAsync());
        }

        [Fact]
        public async Task Loeschen_entfernt_Rolle_und_Verknuepfungen_aber_keine_Benutzer()
        {
            _db.Add(new Role
            {
                RoleName = "Tester",
                RoleToRightsNavigations = [new RoleToRight { RightId = _view.Id }],
                UserToRoleNavigations = [new UserToRole { UserId = _user.Id }]
            });

            await _service.DeleteRoleAsync(RoleId("Tester"));

            using var context = _db.CreateDbContext();
            Assert.DoesNotContain(context.Roles, r => r.RoleName == "Tester");
            Assert.DoesNotContain(context.UserToRole, ur => ur.UserId == _user.Id);
            Assert.Contains(context.User, u => u.Login == "max");
        }

        [Fact]
        public async Task Eigene_Admin_Rolle_kann_nicht_geloescht_werden()
        {
            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.DeleteRoleAsync(RoleId("Rolle admin")));

            Assert.Contains("Admin-Zugriff", ex.Message);
        }

        [Fact]
        public async Task Aenderungen_werden_an_offene_Sitzungen_gemeldet()
        {
            var calls = 0;
            _notifier.Changed += () => calls++;

            await _service.CreateRoleAsync(new RoleEditModel { RoleName = "Tester" });
            await _service.UpdateRoleAsync(RoleId("Tester"), new RoleEditModel { RoleName = "Tester 2" });
            await _service.DeleteRoleAsync(RoleId("Tester 2"));

            Assert.Equal(3, calls);
        }
    }
}
