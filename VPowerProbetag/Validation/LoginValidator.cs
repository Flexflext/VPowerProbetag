using FluentValidation;
using VPowerProbetag.Models;

namespace VPowerProbetag.Validation
{
    public class LoginValidator : AbstractValidator<LoginModel>
    {
        public LoginValidator()
        {
            RuleFor(l => l.Login).NotEmpty().WithMessage("Login ist erforderlich.");
            RuleFor(l => l.Password).NotEmpty().WithMessage("Passwort ist erforderlich.");
        }
    }
}
