using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using VPowerProbetag.Infrastructure;
using VPowerProbetag.Models;

namespace VPowerProbetag.Components.Pages.PhoneUpload
{
    /// <summary>
    /// Bewusst ohne dauerhafte Verbindung, weil das Handy sie beim Wechsel in die Kamera trennen kann.
    /// </summary>
    [AllowAnonymous]
    [ExcludeFromInteractiveRouting]
    public partial class PhoneUpload : ComponentBase
    {
        [Parameter] public string Token { get; set; } = string.Empty;
        [SupplyParameterFromForm] private IFormFile? Photo { get; set; }

        [Inject] private PhoneUploadLinks Links { get; set; } = default!;
        [Inject] private IValidator<VehicleScanImage> ImageValidator { get; set; } = default!;

        private bool isSent;
        private string? errorMessage;

        private async Task SendAsync()
        {
            if (!Links.IsValid(Token))
                return;

            if (Photo is null)
            {
                errorMessage = "Bitte ein Foto aufnehmen.";
                return;
            }

            var check = ImageValidator.Validate(new VehicleScanImage(Photo.ContentType, Photo.Length));
            if (!check.IsValid)
            {
                errorMessage = check.Errors[0].ErrorMessage;
                return;
            }

            // Das Bild bleibt nur im Speicher und wird nicht abgelegt.
            using var buffer = new MemoryStream();
            await Photo.CopyToAsync(buffer);

            isSent = Links.TrySend(Token, buffer.ToArray(), Photo.ContentType);
        }
    }
}
