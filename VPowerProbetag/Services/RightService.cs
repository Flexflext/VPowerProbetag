using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;
using VPowerProbetag.EntityFramework.Repositories;
using VPowerProbetag.EntityFramework.UnitOfWorks;
using VPowerProbetag.Enums;

namespace VPowerProbetag.Services
{
    /// <summary>
    /// Prüft Rechte des angemeldeten Benutzers direkt in der Datenbank,
    /// damit entzogene Rechte sofort gelten und nicht erst nach erneuter Anmeldung.
    /// </summary>
    public class RightService : BaseService
    {
        private readonly AuthenticationStateProvider _authStateProvider;

        public RightService(IUnitOfWorkFactory uowFactory, AuthenticationStateProvider authStateProvider) : base(uowFactory)
        {
            _authStateProvider = authStateProvider;
        }

        /// <returns>Id des angemeldeten Benutzers.</returns>
        public async Task<int> EnsureRightAsync(RightTypes right, string message)
        {
            var state = await _authStateProvider.GetAuthenticationStateAsync();

            if (!int.TryParse(state.User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
                throw new InvalidOperationException(message);

            await using var uow = await _uowFactory.CreateAsync();
            var rights = await uow.GetRepository<UserRepository>().GetRightTypesAsync(userId);

            return rights.Contains(right) ? userId : throw new InvalidOperationException(message);
        }
    }
}
