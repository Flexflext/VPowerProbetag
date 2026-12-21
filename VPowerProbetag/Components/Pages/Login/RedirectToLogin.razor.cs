using Microsoft.AspNetCore.Components;

namespace VPowerProbetag.Components.Login
{
    public partial class RedirectToLogin : ComponentBase
    {
        [Inject] private NavigationManager NavigationManager { get; set; }


        protected override void OnInitialized()
        {
            var returnUrl = "/" + NavigationManager.ToBaseRelativePath(NavigationManager.Uri);
            NavigationManager.NavigateTo($"login?returnUrl={Uri.EscapeDataString(returnUrl)}", forceLoad: true);
        }
    }
}
