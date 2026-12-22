using FluentValidation;
using VPowerProbetag.EntityFramework.Entities;
using VPowerProbetag.EntityFramework.UnitOfWorks;
using VPowerProbetag.Models;

namespace VPowerProbetag.Validation
{
    public class UserEditValidator : AbstractValidator<UserEditModel>
    {
        private readonly IUnitOfWorkFactory _uowFactory;

        public UserEditValidator(IUnitOfWorkFactory uowFactory)
        {
            _uowFactory = uowFactory;

            RuleFor(u => u.Login)
                .NotEmpty().WithMessage("Login ist erforderlich.")
                .MaximumLength(AccountLimits.Login).WithMessage("Höchstens {MaxLength} Zeichen erlaubt.");

            // Beim Bearbeiten bedeutet ein leeres Passwort: nicht ändern.
            RuleFor(u => u.Password)
                .NotEmpty().WithMessage("Passwort ist erforderlich.")
                .When(u => u.Id == 0);

            RuleFor(u => u.Password)
                .MinimumLength(AccountLimits.MinPassword)
                .WithMessage($"Das Passwort muss mindestens {AccountLimits.MinPassword} Zeichen haben.")
                .When(u => !string.IsNullOrEmpty(u.Password));

            RuleFor(u => u.PasswordConfirm)
                .Must((user, confirm) => (confirm ?? "") == (user.Password ?? ""))
                .WithMessage("Die Passwörter stimmen nicht überein.");

            RuleSet(ValidationExtensions.DatabaseRules, () =>
                RuleFor(u => u.Login)
                    .MustAsync(BeUniqueAsync)
                    .WithMessage("Dieser Login ist bereits vergeben."));
        }

        private async Task<bool> BeUniqueAsync(UserEditModel model, string? login, CancellationToken ct)
        {
            var normalized = login?.Trim();
            if (string.IsNullOrEmpty(normalized))
                return true;

            await using var uow = await _uowFactory.CreateAsync(ct);
            return !await uow.Repository<User>().AnyAsync(u => u.Login == normalized && u.Id != model.Id, ct);
        }
    }
}
