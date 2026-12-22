using Microsoft.AspNetCore.Components;
using Radzen;
using Radzen.Blazor;
using VPowerProbetag.Components.Pages.Administration.Popups;
using VPowerProbetag.Components.Shared;
using VPowerProbetag.Models;
using VPowerProbetag.Services;

namespace VPowerProbetag.Components.Pages.Administration
{
    public partial class RoleManagement : ComponentBase
    {
        [Inject] private RoleService RoleService { get; set; } = default!;
        [Inject] private DialogService DialogService { get; set; } = default!;
        [Inject] private NotificationService NotificationService { get; set; } = default!;

        private RadzenDataGrid<RoleModel> grid = default!;
        private IEnumerable<RoleModel> roles;
        private int count;
        private bool isLoading;

        private async Task LoadData(LoadDataArgs args)
        {
            isLoading = true;

            try
            {
                var result = await RoleService.GetRolesAsync(args);
                roles = result.ListData;
                count = result.Count;
            }
            catch (InvalidOperationException ex)
            {
                roles = [];
                count = 0;
                NotificationService.Notify(NotificationSeverity.Error, "Laden nicht möglich", ex.Message);
            }
            finally
            {
                isLoading = false;
            }
        }

        private async Task AddRole()
        {
            if (await RoleManagementDialog.OpenAsync(DialogService, null))
            {
                NotificationService.Notify(NotificationSeverity.Success, "Speichern erfolgreich", "Neue Rolle angelegt.");
                await grid.Reload();
            }
        }

        private async Task EditRole(int id)
        {
            if (await RoleManagementDialog.OpenAsync(DialogService, id))
            {
                NotificationService.Notify(NotificationSeverity.Success, "Speichern erfolgreich", "Rolle aktualisiert.");
                await grid.Reload();
            }
        }

        private async Task DeleteRole(RoleModel role)
        {
            if (await DeleteAction.RunAsync(DialogService, NotificationService,
                    $"die Rolle {role.RoleName}", () => RoleService.DeleteRoleAsync(role.Id)))
                await grid.Reload();
        }
    }
}