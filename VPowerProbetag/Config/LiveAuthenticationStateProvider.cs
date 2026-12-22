using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server;
using System.Security.Claims;
using VPowerProbetag.Infrastructure;
using VPowerProbetag.Services;

namespace VPowerProbetag.Config
{
    /// <summary>
    /// Aktualisiert offene Sitzungen, sobald Benutzer oder Rollen geändert werden.
    /// Menü, Seiten und Schaltflächen passen sich dadurch ohne neue Anmeldung an.
    /// </summary>
    public sealed class LiveAuthenticationStateProvider : ServerAuthenticationStateProvider, IDisposable
    {
        private readonly AuthService _authService;
        private readonly RightsChangedNotifier _notifier;
        private readonly ILogger<LiveAuthenticationStateProvider> _logger;

        public LiveAuthenticationStateProvider(
            AuthService authService,
            RightsChangedNotifier notifier,
            ILogger<LiveAuthenticationStateProvider> logger)
        {
            _authService = authService;
            _notifier = notifier;
            _logger = logger;
            _notifier.Changed += OnRightsChanged;
        }

        private async void OnRightsChanged()
        {
            try
            {
                var current = (await GetAuthenticationStateAsync()).User;
                if (current.Identity?.IsAuthenticated != true)
                    return;

                var updated = await _authService.RefreshPrincipalAsync(current);
                if (ReferenceEquals(updated, current))
                    return;

                var principal = updated ?? new ClaimsPrincipal(new ClaimsIdentity());
                SetAuthenticationState(Task.FromResult(new AuthenticationState(principal)));
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Rechte einer offenen Sitzung konnten nicht aktualisiert werden");
            }
        }

        public void Dispose()
        {
            _notifier.Changed -= OnRightsChanged;
        }
    }
}
