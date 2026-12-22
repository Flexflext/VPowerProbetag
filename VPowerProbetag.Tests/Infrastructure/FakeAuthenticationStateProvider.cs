using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;

namespace VPowerProbetag.Tests.Infrastructure
{
    /// <summary>Angemeldeter Benutzer. Seine Rechte stehen wie im echten Betrieb in der Datenbank.</summary>
    public class FakeAuthenticationStateProvider(int? userId) : AuthenticationStateProvider
    {
        public override Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            var identity = userId is null
                ? new ClaimsIdentity()
                : new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, userId.Value.ToString())], "Test");

            return Task.FromResult(new AuthenticationState(new ClaimsPrincipal(identity)));
        }
    }
}
