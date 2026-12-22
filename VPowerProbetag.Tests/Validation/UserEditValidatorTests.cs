using FluentValidation;
using VPowerProbetag.EntityFramework.Entities;
using VPowerProbetag.Models;
using VPowerProbetag.Tests.Infrastructure;
using VPowerProbetag.Validation;

namespace VPowerProbetag.Tests.Validation
{
    public sealed class UserEditValidatorTests : IDisposable
    {
        private readonly TestDatabase _db = new();
        private readonly UserEditValidator _validator;

        public UserEditValidatorTests() => _validator = new UserEditValidator(_db.UowFactory);

        public void Dispose() => _db.Dispose();

        [Fact]
        public void Neuer_Benutzer_braucht_ein_Passwort()
        {
            var result = _validator.Validate(new UserEditModel { Login = "neu" });

            Assert.Equal("Passwort ist erforderlich.", Assert.Single(result.Errors).ErrorMessage);
        }

        [Fact]
        public void Beim_Bearbeiten_darf_das_Passwort_leer_bleiben()
        {
            Assert.True(_validator.Validate(new UserEditModel { Id = 1, Login = "admin" }).IsValid);
        }

        [Theory]
        [InlineData("1234567", false)]
        [InlineData("12345678", true)]
        public void Passwort_braucht_mindestens_acht_Zeichen(string password, bool expected)
        {
            var model = new UserEditModel { Login = "neu", Password = password, PasswordConfirm = password };

            Assert.Equal(expected, _validator.Validate(model).IsValid);
        }

        [Fact]
        public void Abweichende_Wiederholung_wird_abgelehnt()
        {
            var model = new UserEditModel { Login = "neu", Password = "12345678", PasswordConfirm = "87654321" };

            Assert.Equal("PasswordConfirm", Assert.Single(_validator.Validate(model).Errors).PropertyName);
        }

        [Fact]
        public async Task Vergebener_Login_wird_abgelehnt()
        {
            _db.Add(new User { Login = "admin" });
            var model = new UserEditModel { Login = " admin ", Password = "12345678", PasswordConfirm = "12345678" };

            var ex = await Assert.ThrowsAsync<ValidationException>(() => _validator.EnsureValidAsync(model));

            Assert.Equal("Dieser Login ist bereits vergeben.", Assert.Single(ex.Errors).ErrorMessage);
        }
    }
}
