using FluentValidation;
using Radzen;
using VPowerProbetag.Enums;
using VPowerProbetag.Services;
using VPowerProbetag.Tests.Infrastructure;
using VPowerProbetag.Validation;

namespace VPowerProbetag.Tests.Services
{
    public sealed class VehicleServiceTests : IDisposable
    {
        private readonly TestDatabase _db = new();
        private readonly FakeVehicleDocumentScanner _scanner = new();

        public void Dispose() => _db.Dispose();

        private VehicleService CreateService(params RightTypes[] rights) => new(
            _db.UowFactory,
            _db.RightService(_db.AddUser("tester", rights).Id),
            _scanner,
            new VehicleDataValidator(_db.UowFactory),
            new VehicleScanImageValidator());

        [Fact]
        public async Task Lesen_mit_Recht_liefert_Fahrzeuge()
        {
            var vehicle = TestData.Vehicle();
            _db.Add(vehicle);
            var service = CreateService(RightTypes.ViewVehicle);

            Assert.Equal(1, (await service.GetVehiclesAsync(new LoadDataArgs())).Count);
            Assert.NotNull(await service.GetVehicleAsync(vehicle.Id));
        }

        [Fact]
        public async Task Lesen_ohne_Recht_wird_abgelehnt()
        {
            var vehicle = TestData.Vehicle();
            _db.Add(vehicle);
            var service = CreateService(RightTypes.AdminAccess);

            await Assert.ThrowsAsync<InvalidOperationException>(() => service.GetVehiclesAsync(new LoadDataArgs()));
            await Assert.ThrowsAsync<InvalidOperationException>(() => service.GetVehicleAsync(vehicle.Id));
        }

        [Fact]
        public async Task Anlegen_speichert_bereinigte_Werte()
        {
            var model = TestData.VehicleModel();
            model.Vin = TestData.Vin.ToLowerInvariant();
            model.Owner = "  Max Mustermann ";
            model.Model = null!;

            await CreateService(RightTypes.CreateVehicle).CreateVehicleAsync(model);

            using var context = _db.CreateDbContext();
            var saved = Assert.Single(context.VehicleData);
            Assert.Equal(TestData.Vin, saved.Vin);
            Assert.Equal("Max Mustermann", saved.Owner);
            Assert.Equal("", saved.Model);
        }

        [Fact]
        public async Task Anlegen_ohne_Recht_wird_abgelehnt()
        {
            var service = CreateService(RightTypes.ViewVehicle, RightTypes.EditVehicle);

            await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateVehicleAsync(TestData.VehicleModel()));

            using var context = _db.CreateDbContext();
            Assert.Empty(context.VehicleData);
        }

        [Fact]
        public async Task Ungueltiges_Fahrzeug_wird_nicht_gespeichert()
        {
            var model = TestData.VehicleModel();
            model.Vin = "ABC";

            await Assert.ThrowsAsync<ValidationException>(() => CreateService(RightTypes.CreateVehicle).CreateVehicleAsync(model));

            using var context = _db.CreateDbContext();
            Assert.Empty(context.VehicleData);
        }

        [Fact]
        public async Task Bearbeiten_aendert_das_Fahrzeug()
        {
            var vehicle = TestData.Vehicle();
            _db.Add(vehicle);
            var model = TestData.VehicleModel();
            model.LicensePlate = "DU-NEU 9";

            await CreateService(RightTypes.EditVehicle).UpdateVehicleAsync(vehicle.Id, model);

            using var context = _db.CreateDbContext();
            Assert.Equal("DU-NEU 9", Assert.Single(context.VehicleData).LicensePlate);
        }

        [Fact]
        public async Task Bearbeiten_ohne_Recht_wird_abgelehnt()
        {
            var vehicle = TestData.Vehicle();
            _db.Add(vehicle);
            var model = TestData.VehicleModel();
            model.LicensePlate = "DU-NEU 9";

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => CreateService(RightTypes.ViewVehicle, RightTypes.CreateVehicle).UpdateVehicleAsync(vehicle.Id, model));

            using var context = _db.CreateDbContext();
            Assert.Equal("DU-VP 1", Assert.Single(context.VehicleData).LicensePlate);
        }

        [Fact]
        public async Task Bearbeiten_eines_fehlenden_Fahrzeugs_meldet_Fehler()
        {
            var ex = await Assert.ThrowsAsync<InvalidOperationException>(
                () => CreateService(RightTypes.EditVehicle).UpdateVehicleAsync(99, TestData.VehicleModel()));

            Assert.Equal("Fahrzeug wurde nicht gefunden.", ex.Message);
        }

        [Fact]
        public async Task Loeschen_entfernt_das_Fahrzeug()
        {
            var vehicle = TestData.Vehicle();
            _db.Add(vehicle);

            await CreateService(RightTypes.DeleteVehicle).DeleteVehicleAsync(vehicle.Id);

            using var context = _db.CreateDbContext();
            Assert.Empty(context.VehicleData);
        }

        [Fact]
        public async Task Loeschen_ohne_Recht_wird_abgelehnt()
        {
            var vehicle = TestData.Vehicle();
            _db.Add(vehicle);
            var service = CreateService(RightTypes.ViewVehicle, RightTypes.CreateVehicle, RightTypes.EditVehicle);

            await Assert.ThrowsAsync<InvalidOperationException>(() => service.DeleteVehicleAsync(vehicle.Id));

            using var context = _db.CreateDbContext();
            Assert.Single(context.VehicleData);
        }

        [Fact]
        public async Task Auslesen_ohne_Recht_ruft_den_Dienst_nicht_auf()
        {
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => CreateService(RightTypes.ViewVehicle).ScanDocumentAsync([1], "image/png"));

            Assert.Equal(0, _scanner.Calls);
        }

        [Fact]
        public async Task Auslesen_mit_falschem_Dateityp_ruft_den_Dienst_nicht_auf()
        {
            await Assert.ThrowsAsync<ValidationException>(
                () => CreateService(RightTypes.CreateVehicle).ScanDocumentAsync([1], "text/plain"));

            Assert.Equal(0, _scanner.Calls);
        }
    }
}
