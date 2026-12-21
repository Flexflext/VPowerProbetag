using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using VPowerProbetag.Models;
using VPowerProbetag.Services;

namespace VPowerProbetag.Components.Pages.Login
{
    [AllowAnonymous]
    [ExcludeFromInteractiveRouting]
    public partial class Login : ComponentBase
    {
        [CascadingParameter] private HttpContext HttpContext { get; set; } = default!;
        [SupplyParameterFromForm] private LoginModel Model { get; set; } = new();
        [SupplyParameterFromQuery] private string? ReturnUrl { get; set; }

        [Inject] private AuthService AuthService { get; set; } = default!;
        [Inject] private NavigationManager NavManager { get; set; } = default!;

        private string? errorMessage;

        private async Task LoginAsync()
        {
            if (!await AuthService.LoginAsync(HttpContext, Model.Login, Model.Password))
            {
                errorMessage = "Benutzername oder Passwort falsch.";
                return;
            }

            NavManager.NavigateTo(AuthService.GetSafeReturnUrl(ReturnUrl), forceLoad: true);
        }
    }
}