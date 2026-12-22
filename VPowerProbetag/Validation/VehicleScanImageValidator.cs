using FluentValidation;
using VPowerProbetag.Models;

namespace VPowerProbetag.Validation
{
    public class VehicleScanImageValidator : AbstractValidator<VehicleScanImage>
    {
        public const long MaxSize = 10 * 1024 * 1024;

        private static readonly string[] AllowedTypes = ["image/jpeg", "image/png", "image/webp"];

        public VehicleScanImageValidator()
        {
            RuleFor(i => i.ContentType)
                .Must(type => AllowedTypes.Contains(type))
                .WithMessage("Bitte ein Bild im Format JPG, PNG oder WebP auswählen.");

            RuleFor(i => i.Size)
                .GreaterThan(0).WithMessage("Das Bild ist leer.")
                .LessThanOrEqualTo(MaxSize).WithMessage("Das Bild ist größer als 10 MB.");
        }
    }
}
