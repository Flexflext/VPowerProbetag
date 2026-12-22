using FluentValidation;
using VPowerProbetag.Models;
using VPowerProbetag.Tests.Infrastructure;
using VPowerProbetag.Validation;

namespace VPowerProbetag.Tests.Validation
{
    public sealed class VehicleDataValidatorTests : IDisposable
    {
        private readonly TestDatabase _db = new();
        private readonly VehicleDataValidator _validator;

        public VehicleDataValidatorTests() => _validator = new VehicleDataValidator(_db.UowFactory);

        public void Dispose() => _db.Dispose();

        [Fact]
        public void Leeres_Fahrzeug_meldet_alle_Pflichtfelder()
        {
            var result = _validator.Validate(new VehicleDataModel());

            Assert.Equal(
                ["FirstRegistration", "LicensePlate", "Manufacturer", "Owner", "Vin"],
                result.Errors.Select(e => e.PropertyName).Order());
        }

        [Theory]
        [InlineData("ABC123")]
        [InlineData("WVWZZZ1JZ3W3867521")]
        public void Fin_mit_falscher_Laenge_wird_abgelehnt(string vin)
        {
            var model = TestData.VehicleModel();
            model.Vin = vin;

            var error = Assert.Single(_validator.Validate(model).Errors);
            Assert.Equal("Die FIN muss genau 17 Zeichen haben.", error.ErrorMessage);
        }

        [Fact]
        public void Zu_lange_Texte_werden_abgelehnt()
        {
            var model = TestData.VehicleModel();
            model.LicensePlate = new string('x', VehicleLimits.LicensePlate + 1);
            model.Owner = new string('x', VehicleLimits.Owner + 1);
            model.ManufacturerCode = new string('x', VehicleLimits.ManufacturerCode + 1);
            model.TypeCode = new string('x', VehicleLimits.TypeCode + 1);

            var result = _validator.Validate(model);

            Assert.Equal(
                ["LicensePlate", "ManufacturerCode", "Owner", "TypeCode"],
                result.Errors.Select(e => e.PropertyName).Order());
        }

        [Fact]
        public async Task Doppelte_Fin_wird_unabhaengig_von_Schreibweise_erkannt()
        {
            _db.Add(TestData.Vehicle());
            var model = TestData.VehicleModel();
            model.Vin = TestData.Vin.ToLowerInvariant();

            var ex = await Assert.ThrowsAsync<ValidationException>(() => _validator.EnsureValidAsync(model));

            Assert.Equal("Vin", Assert.Single(ex.Errors).PropertyName);
        }

        [Fact]
        public async Task Eigene_Fin_ist_beim_Bearbeiten_erlaubt()
        {
            var vehicle = TestData.Vehicle();
            _db.Add(vehicle);
            var model = TestData.VehicleModel();
            model.Id = vehicle.Id;

            await _validator.EnsureValidAsync(model);
        }
    }
}
