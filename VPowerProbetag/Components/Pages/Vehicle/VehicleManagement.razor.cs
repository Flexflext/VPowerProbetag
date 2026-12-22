using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Radzen;
using Radzen.Blazor;
using VPowerProbetag.Components.Pages.Vehicle.Popups;
using VPowerProbetag.Components.Shared;
using VPowerProbetag.Config;
using VPowerProbetag.Enums;
using VPowerProbetag.Models;
using VPowerProbetag.Services;

namespace VPowerProbetag.Components.Pages.Vehicle
{
    public partial class VehicleManagement : ComponentBase
    {
        [CascadingParameter] private Task<AuthenticationState> AuthState { get; set; } = default!;
        [Inject] public VehicleService VehicleService { get; set; }
        [Inject] public DialogService DialogService { get; set; }
        [Inject] public NotificationService NotificationService { get; set; }
        private List<VehicleDataModel> vehicleData;
        private int count;
        private bool isLoading = false;
        private bool canCreate;
        private bool canEdit;
        private bool canDelete;


        private RadzenDataGrid<VehicleDataModel> grid = default!;

        // Läuft auch, wenn sich die Rechte während der Sitzung ändern.
        protected override async Task OnParametersSetAsync()
        {
            var user = (await AuthState).User;
            canCreate = user.HasRight(RightTypes.CreateVehicle);
            canEdit = user.HasRight(RightTypes.EditVehicle);
            canDelete = user.HasRight(RightTypes.DeleteVehicle);
        }

        private async Task LoadData(LoadDataArgs args)
        {
            isLoading = true;

            try
            {
                var result = await VehicleService.GetVehiclesAsync(args);
                vehicleData = result.ListData;
                count = result.Count;
            }
            catch (InvalidOperationException ex)
            {
                vehicleData = [];
                count = 0;
                NotificationService.Notify(NotificationSeverity.Error, "Laden nicht möglich", ex.Message);
            }
            finally
            {
                isLoading = false;
            }
        }

        private async Task Add()
        {
            if (!canCreate)
                return;

            bool result = await VehicleDataManagementDialog.OpenAsync(DialogService, null);
            if (result == true)
            {
                NotificationService.Notify(NotificationSeverity.Success, "Speichern erfolgreich", "Neue Fahrzeugstammdaten angelegt.");
                await grid.Reload();
            }
        }

        private async Task Edit(int id)
        {
            if (!canEdit)
                return;

            bool result = await VehicleDataManagementDialog.OpenAsync(DialogService, id);
            if (result == true)
            {
                NotificationService.Notify(NotificationSeverity.Success, "Speichern erfolgreich", "Fahrzeugstammdaten aktualisiert.");
                await grid.Reload();
            }

        }

        private async Task Delete(VehicleDataModel vehicle)
        {
            if (await DeleteAction.RunAsync(DialogService, NotificationService,
                    $"das Fahrzeug {vehicle.LicensePlate}", () => VehicleService.DeleteVehicleAsync(vehicle.Id)))
                await grid.Reload();
        }
    }
}
