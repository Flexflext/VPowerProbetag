using VPowerProbetag.EntityFramework;
using VPowerProbetag.Models;
using VPowerProbetag.Tests.Infrastructure;
using VPowerProbetag.Validation;

namespace VPowerProbetag.Tests.EntityFramework
{
    public sealed class DbSeederTests : IDisposable
    {
        private readonly TestDatabase _db = new();

        public void Dispose() => _db.Dispose();

        [Fact]
        public async Task Mehrfaches_Seeding_legt_nichts_doppelt_an()
        {
            using var context = _db.CreateDbContext();

            await DbSeeder.SeedAsync(context);
            await DbSeeder.SeedAsync(context);

            Assert.Equal(SeedData.Users().Count, context.User.Count());
            Assert.Equal(SeedData.Vehicles().Count, context.VehicleData.Count());
        }

        [Fact]
        public void Beispielfahrzeuge_erfuellen_die_Pruefregeln()
        {
            var validator = new VehicleDataValidator(_db.UowFactory);

            Assert.All(SeedData.Vehicles(), v => Assert.Empty(validator.Validate(new VehicleDataModel
            {
                LicensePlate = v.LicensePlate,
                Vin = v.Vin,
                Owner = v.Owner,
                FirstRegistration = v.FirstRegistration,
                Manufacturer = v.Manufacturer,
                Model = v.Model,
                TypeDesignation = v.TypeDesignation,
                ManufacturerCode = v.ManufacturerCode,
                TypeCode = v.TypeCode
            }).Errors));
        }
    }
}
