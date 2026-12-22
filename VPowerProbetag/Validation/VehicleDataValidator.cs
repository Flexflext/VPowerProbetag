using FluentValidation;
using VPowerProbetag.EntityFramework.Entities;
using VPowerProbetag.EntityFramework.UnitOfWorks;
using VPowerProbetag.Models;

namespace VPowerProbetag.Validation
{
    public class VehicleDataValidator : AbstractValidator<VehicleDataModel>
    {
        private const string TooLong = "Höchstens {MaxLength} Zeichen erlaubt.";

        private readonly IUnitOfWorkFactory _uowFactory;

        public VehicleDataValidator(IUnitOfWorkFactory uowFactory)
        {
            _uowFactory = uowFactory;

            RuleFor(v => v.LicensePlate).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Kennzeichen ist erforderlich.")
                .MaximumLength(VehicleLimits.LicensePlate).WithMessage(TooLong);

            RuleFor(v => v.Vin).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("FIN ist erforderlich.")
                .Must(vin => vin.Trim().Length == VehicleLimits.Vin)
                .WithMessage($"Die FIN muss genau {VehicleLimits.Vin} Zeichen haben.");

            RuleFor(v => v.FirstRegistration)
                .NotEmpty().WithMessage("Erstzulassung ist erforderlich.");

            RuleFor(v => v.Manufacturer).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Hersteller ist erforderlich.")
                .MaximumLength(VehicleLimits.Manufacturer).WithMessage(TooLong);

            RuleFor(v => v.Owner).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Halter ist erforderlich.")
                .MaximumLength(VehicleLimits.Owner).WithMessage(TooLong);

            RuleFor(v => v.Model).MaximumLength(VehicleLimits.Model).WithMessage(TooLong);
            RuleFor(v => v.TypeDesignation).MaximumLength(VehicleLimits.TypeDesignation).WithMessage(TooLong);
            RuleFor(v => v.ManufacturerCode).MaximumLength(VehicleLimits.ManufacturerCode).WithMessage(TooLong);
            RuleFor(v => v.TypeCode).MaximumLength(VehicleLimits.TypeCode).WithMessage(TooLong);

            RuleSet(ValidationExtensions.DatabaseRules, () =>
                RuleFor(v => v.Vin)
                    .MustAsync(BeUniqueAsync)
                    .WithMessage("Ein Fahrzeug mit dieser FIN existiert bereits."));
        }

        private async Task<bool> BeUniqueAsync(VehicleDataModel model, string? vin, CancellationToken ct)
        {
            var normalized = vin?.Trim().ToUpperInvariant();
            if (string.IsNullOrEmpty(normalized))
                return true;

            await using var uow = await _uowFactory.CreateAsync(ct);
            return !await uow.Repository<VehicleData>().AnyAsync(v => v.Vin == normalized && v.Id != model.Id, ct);
        }
    }
}
