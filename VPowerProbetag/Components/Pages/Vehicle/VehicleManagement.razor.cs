using Microsoft.AspNetCore.Components;
using Radzen;
using Radzen.Blazor;
using VPowerProbetag.Components.Pages.Administration.Popups;
using VPowerProbetag.Components.Pages.Vehicle.Popups;
using VPowerProbetag.Models;
using VPowerProbetag.Services;

namespace VPowerProbetag.Components.Pages.Vehicle
{
    public partial class VehicleManagement : ComponentBase
    {
        [Inject] public UserService UserService { get; set; }
        [Inject] public DialogService DialogService { get; set; }
        [Inject] public NotificationService NotificationService { get; set; }
        private List<VehicleDataModel> vehicleData;
        private int count;
        private bool isLoading = false;


        private RadzenDataGrid<VehicleDataModel> grid = default!;

        private async Task LoadData(LoadDataArgs args)
        {
            isLoading = true;

            //LoadDataModel<UserModel> result = await UserService.GetUsersAsync(args);
            //users = result.ListData;
            //count = result.Count;

            isLoading = false;
        }

        private async Task Add()
        {
            bool result = await VehicleDataManagementDialog.OpenAsync(DialogService, null);
            if (result == true)
            {
                NotificationService.Notify(NotificationSeverity.Success, "Neue Fahrzeugstammdaten Erfolgreich angelegt.");
                await grid.Reload();
            }
        }

        private async Task Edit(int id)
        {
            bool result = await VehicleDataManagementDialog.OpenAsync(DialogService, id);
            if (result == true)
            {
                NotificationService.Notify(NotificationSeverity.Success, "Fahrzeugstammdaten Erfolgreich aktualisiert.");
                await grid.Reload();
            }

        }
    }
}
