using FluentValidation;
using VPowerProbetag.EntityFramework.Entities;
using VPowerProbetag.EntityFramework.UnitOfWorks;
using VPowerProbetag.Models;

namespace VPowerProbetag.Validation
{
    public class RoleEditValidator : AbstractValidator<RoleEditModel>
    {
        private readonly IUnitOfWorkFactory _uowFactory;

        public RoleEditValidator(IUnitOfWorkFactory uowFactory)
        {
            _uowFactory = uowFactory;

            RuleFor(r => r.RoleName)
                .NotEmpty().WithMessage("Rollenname ist erforderlich.")
                .MaximumLength(AccountLimits.RoleName).WithMessage("Höchstens {MaxLength} Zeichen erlaubt.");

            RuleSet(ValidationExtensions.DatabaseRules, () =>
                RuleFor(r => r.RoleName)
                    .MustAsync(BeUniqueAsync)
                    .WithMessage("Eine Rolle mit diesem Namen existiert bereits."));
        }

        private async Task<bool> BeUniqueAsync(RoleEditModel model, string? roleName, CancellationToken ct)
        {
            var normalized = roleName?.Trim();
            if (string.IsNullOrEmpty(normalized))
                return true;

            await using var uow = await _uowFactory.CreateAsync(ct);
            return !await uow.Repository<Role>().AnyAsync(r => r.RoleName == normalized && r.Id != model.Id, ct);
        }
    }
}
