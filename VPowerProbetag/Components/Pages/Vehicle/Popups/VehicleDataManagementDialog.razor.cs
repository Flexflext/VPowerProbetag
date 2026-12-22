using FluentValidation;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Radzen;
using VPowerProbetag.Components.Shared;
using VPowerProbetag.Models;
using VPowerProbetag.Services;
using VPowerProbetag.Validation;

namespace VPowerProbetag.Components.Pages.Vehicle.Popups
{
    public partial class VehicleDataManagementDialog : ComponentBase
    {
        [Parameter] public int? VehicleId { get; set; }
        [Inject] public DialogService DialogService { get; set; }
        [Inject] public VehicleService VehicleService { get; set; }
        [Inject] private NotificationService NotificationService { get; set; } = default!;
        [Inject] private IValidator<VehicleScanImage> ImageValidator { get; set; } = default!;

        private VehicleDataModel? model;
        private ModelValidator<VehicleDataModel> modelValidator = default!;
        private string? errorMessage;
        private bool isSaving;

        private VehicleScanResult? scanResult;
        private string? scanError;
        private string? previewUrl;
        private bool isScanning;
        private bool isScanChecked;
        private bool isZoomed;

        private bool IsNew => VehicleId is null;

        /// <summary>Ausgelesene Daten dürfen erst nach manueller Prüfung gespeichert werden.</summary>
        private bool NeedsCheck => scanResult is not null && !isScanChecked;

        protected override async Task OnInitializedAsync()
        {
            if (VehicleId is null)
            {
                model = new VehicleDataModel();
                return;
            }

            try
            {
                model = await VehicleService.GetVehicleAsync(VehicleId.Value);

                if (model is null)
                    DialogService.Close(false);
            }
            catch (InvalidOperationException ex)
            {
                NotificationService.Notify(NotificationSeverity.Error, "Laden nicht möglich", ex.Message);
                DialogService.Close(false);
            }
        }

        private async Task ScanFileAsync(InputFileChangeEventArgs args)
        {
            var file = args.File;

            scanError = null;

            var check = ImageValidator.Validate(new VehicleScanImage(file.ContentType, file.Size));
            if (!check.IsValid)
            {
                scanError = check.Errors[0].ErrorMessage;
                return;
            }

            isScanning = true;

            try
            {
                // Das Bild bleibt nur im Speicher und wird nicht abgelegt.
                using var buffer = new MemoryStream();
                await using (var stream = file.OpenReadStream(VehicleScanImageValidator.MaxSize))
                    await stream.CopyToAsync(buffer);

                await ScanAsync(buffer.ToArray(), file.ContentType);
            }
            catch (IOException)
            {
                scanError = "Das Bild konnte nicht gelesen werden. Bitte erneut auswählen.";
            }
            finally
            {
                isScanning = false;
            }
        }

        private async Task ScanAsync(byte[] image, string contentType)
        {
            scanError = null;
            isScanChecked = false;
            isScanning = true;

            try
            {
                var imageUrl = $"data:{contentType};base64,{Convert.ToBase64String(image)}";

                scanResult = await VehicleService.ScanDocumentAsync(image, contentType);
                scanResult.ApplyTo(model!);
                modelValidator.ShowErrors([]);

                // Erst nach Erfolg, damit die Vorschau immer zu den ausgelesenen Feldern passt.
                previewUrl = imageUrl;
            }
            catch (InvalidOperationException ex)
            {
                scanError = ex.Message;
            }
            finally
            {
                isScanning = false;
            }
        }

        private async Task SaveAsync()
        {
            if (isScanning || NeedsCheck)
                return;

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
            catch (ValidationException ex)
            {
                modelValidator.ShowErrors(ex.Errors);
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
                new DialogOptions { Width = vehicleId == null ? "min(1000px, 95vw)" : "560px" });

            return result is true;
        }
    }
}
