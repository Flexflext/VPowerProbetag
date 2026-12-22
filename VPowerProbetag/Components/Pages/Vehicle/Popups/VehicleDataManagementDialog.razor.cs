using Microsoft.AspNetCore.Components;
using Radzen;
using VPowerProbetag.Models;
using VPowerProbetag.Services;

namespace VPowerProbetag.Components.Pages.Vehicle.Popups
{
    public partial class VehicleDataManagementDialog : ComponentBase
    {
        [Parameter] public int? VehicleId { get; set; }
        [Inject] public DialogService DialogService { get; set; }
        [Inject] public VehicleService VehicleService { get; set; }

        private VehicleDataModel? model;
        private string? errorMessage;
        private bool isSaving;

        protected override async Task OnInitializedAsync()
        {
            if (VehicleId != null)
            {
                model = await VehicleService.GetVehicleAsync(VehicleId.Value);

                if (model is null)
                    DialogService.Close(false);
            }
            else
            {
                model = new VehicleDataModel();
            }
        }

        private async Task SaveAsync()
        {
            errorMessage = null;
            isSaving = true;

            try
            {
                if (VehicleId != null)
                {
                    await VehicleService.UpdateVehicleAsync(VehicleId.Value, model!);
                }
                else
                {
                    await VehicleService.CreateVehicleAsync(model!);
                }

                DialogService.Close(true);
            }
            catch (InvalidOperationException ex)
            {
                errorMessage = ex.Message;
            }
            finally
            {
                isSaving = false;
            }
        }

        public static async Task<bool> OpenAsync(DialogService dialogService, int? vehicleId)
        {
            var result = await dialogService.OpenAsync<VehicleDataManagementDialog>(
                vehicleId == null ? "Fahrzeugstammdaten hinzufügen" : "Fahrzeugstammdaten bearbeiten",
                new Dictionary<string, object> { { nameof(VehicleId), vehicleId } },
                new DialogOptions { Width = "650px" });

            return result is true;
        }
    }
}
