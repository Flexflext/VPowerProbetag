using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Logging.Abstractions;
using System.Security.Claims;
using VPowerProbetag.Config;
using VPowerProbetag.EntityFramework;
using VPowerProbetag.EntityFramework.Entities;
using VPowerProbetag.Enums;
using VPowerProbetag.Infrastructure;
using VPowerProbetag.Services;
using VPowerProbetag.Tests.Infrastructure;

namespace VPowerProbetag.Tests.Services
{
    public sealed class RightsRefreshTests : IDisposable
    {
        private readonly TestDatabase _db = new();
        private readonly AuthService _authService;

        public RightsRefreshTests() => _authService = new AuthService(_db.UowFactory, new PasswortService());

        public void Dispose() => _db.Dispose();

        private static ClaimsPrincipal Principal(User user, params RightTypes[] rights) => new(new ClaimsIdentity(
            [
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Login),
                .. rights.Select(r => new Claim(AppClaimTypes.Right, r.ToString()))
            ], "Test"));

        private void RemoveAllRights()
        {
            using var context = _db.CreateDbContext();
            context.RemoveRange(context.RoleToRights);
            context.SaveChanges();
        }

        private void RemoveUser(User user)
        {
            using var context = _db.CreateDbContext();
            context.Remove(context.User.Single(u => u.Id == user.Id));
            context.SaveChanges();
        }

        [Fact]
        public async Task Unveraenderte_Rechte_behalten_die_Anmeldung()
        {
            var principal = Principal(_db.AddUser("max", RightTypes.EditVehicle), RightTypes.EditVehicle);

            Assert.Same(principal, await _authService.RefreshPrincipalAsync(principal));
        }

        [Fact]
        public async Task Entzogene_Rechte_verschwinden_aus_der_Anmeldung()
        {
            var principal = Principal(_db.AddUser("max", RightTypes.EditVehicle), RightTypes.EditVehicle);
            RemoveAllRights();

            var updated = await _authService.RefreshPrincipalAsync(principal);

            Assert.False(updated!.HasRight(RightTypes.EditVehicle));
        }

        [Fact]
        public async Task Geloeschter_Benutzer_verliert_die_Anmeldung()
        {
            var user = _db.AddUser("max");
            RemoveUser(user);

            Assert.Null(await _authService.RefreshPrincipalAsync(Principal(user)));
        }

        [Fact]
        public async Task Speichern_prueft_die_Datenbank_und_nicht_die_Anmeldung()
        {
            var user = _db.AddUser("max", RightTypes.EditVehicle);
            var service = _db.RightService(user.Id);
            Assert.Equal(user.Id, await service.EnsureRightAsync(RightTypes.EditVehicle, "nein"));

            RemoveAllRights();

            await Assert.ThrowsAsync<InvalidOperationException>(() => service.EnsureRightAsync(RightTypes.EditVehicle, "nein"));
        }

        [Fact]
        public async Task Ohne_Anmeldung_gibt_es_keine_Rechte()
        {
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _db.RightService(null).EnsureRightAsync(RightTypes.ViewVehicle, "nein"));
        }

        [Fact]
        public async Task Offene_Sitzung_wird_bei_Aenderungen_aktualisiert()
        {
            var notifier = new RightsChangedNotifier();
            using var provider = new LiveAuthenticationStateProvider(
                _authService, notifier, NullLogger<LiveAuthenticationStateProvider>.Instance);
            var user = _db.AddUser("max", RightTypes.EditVehicle);
            provider.SetAuthenticationState(Task.FromResult(new AuthenticationState(Principal(user, RightTypes.EditVehicle))));

            var changed = new TaskCompletionSource<Task<AuthenticationState>>();
            provider.AuthenticationStateChanged += changed.SetResult;
            RemoveAllRights();
            notifier.Notify();

            var state = await (await changed.Task.WaitAsync(TimeSpan.FromSeconds(5)));
            Assert.True(state.User.Identity!.IsAuthenticated);
            Assert.False(state.User.HasRight(RightTypes.EditVehicle));
        }
    }
}
