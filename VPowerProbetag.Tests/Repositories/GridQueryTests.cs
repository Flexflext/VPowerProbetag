using Microsoft.EntityFrameworkCore;
using Radzen;
using VPowerProbetag.EntityFramework.Entities;
using VPowerProbetag.EntityFramework.Repositories;
using VPowerProbetag.Enums;
using VPowerProbetag.Models;
using VPowerProbetag.Tests.Infrastructure;

namespace VPowerProbetag.Tests.Repositories
{
    public sealed class GridQueryTests : IDisposable
    {
        private readonly TestDatabase _db = new();

        public void Dispose() => _db.Dispose();

        private void AddVehicles(int count)
        {
            // Einzeln speichern, damit die Ids sicher der Reihenfolge entsprechen.
            for (var n = 1; n <= count; n++)
                _db.Add(TestData.Vehicle($"DU-VP {n:00}", $"TESTVIN{n:0000000000}", n % 2 == 0 ? "Anna" : "Bernd"));
        }

        private async Task<LoadDataModel<VehicleDataModel>> LoadVehiclesAsync(LoadDataArgs args)
        {
            await using var uow = await _db.UowFactory.CreateAsync();
            return await uow.GetRepository<VehicleRepository>().GetVehicleModelsAsync(args);
        }

        [Fact]
        public async Task Blaettern_liefert_Ausschnitt_und_Gesamtzahl()
        {
            AddVehicles(12);

            var result = await LoadVehiclesAsync(new LoadDataArgs { Skip = 10, Top = 5 });

            Assert.Equal(12, result.Count);
            Assert.Equal(["DU-VP 11", "DU-VP 12"], result.ListData.Select(v => v.LicensePlate));
        }

        [Fact]
        public async Task Sortierung_wird_uebernommen()
        {
            AddVehicles(3);

            var result = await LoadVehiclesAsync(new LoadDataArgs
            {
                Sorts = [new SortDescriptor { Property = nameof(VehicleDataModel.LicensePlate), SortOrder = SortOrder.Descending }]
            });

            Assert.Equal(["DU-VP 03", "DU-VP 02", "DU-VP 01"], result.ListData.Select(v => v.LicensePlate));
        }

        [Fact]
        public async Task Gleiche_Werte_werden_beim_Blaettern_eindeutig_sortiert()
        {
            AddVehicles(6);
            var byManufacturer = new SortDescriptor { Property = nameof(VehicleDataModel.Manufacturer), SortOrder = SortOrder.Descending };

            var firstPage = await LoadVehiclesAsync(new LoadDataArgs { Sorts = [byManufacturer], Skip = 0, Top = 3 });
            var secondPage = await LoadVehiclesAsync(new LoadDataArgs { Sorts = [byManufacturer], Skip = 3, Top = 3 });

            Assert.Equal([1, 2, 3, 4, 5, 6], firstPage.ListData.Concat(secondPage.ListData).Select(v => v.Id));
        }

        [Fact]
        public void Login_und_Rollenname_sind_in_der_Datenbank_eindeutig()
        {
            _db.Add(new User { Login = "max" }, new Role { RoleName = "Tester" });

            Assert.Throws<DbUpdateException>(() => _db.Add(new User { Login = "max" }));
            Assert.Throws<DbUpdateException>(() => _db.Add(new Role { RoleName = "Tester" }));
        }

        [Fact]
        public async Task Textfilter_findet_Teiltext_ohne_Gross_und_Kleinschreibung()
        {
            AddVehicles(5);

            var result = await LoadVehiclesAsync(new LoadDataArgs
            {
                Filters = [new FilterDescriptor { Property = nameof(VehicleDataModel.Owner), FilterValue = "NNA", FilterOperator = FilterOperator.Contains }]
            });

            Assert.Equal(2, result.Count);
            Assert.All(result.ListData, v => Assert.Equal("Anna", v.Owner));
        }

        [Fact]
        public async Task Zahlenfilter_sucht_mit_Enthaelt_und_laesst_sich_kombinieren()
        {
            AddVehicles(12);

            var result = await LoadVehiclesAsync(new LoadDataArgs
            {
                Filters =
                [
                    new FilterDescriptor { Property = nameof(VehicleDataModel.Id), FilterValue = 1, FilterOperator = FilterOperator.Custom },
                    new FilterDescriptor { Property = nameof(VehicleDataModel.Owner), FilterValue = "Anna", FilterOperator = FilterOperator.Contains }
                ]
            });

            Assert.Equal([10, 12], result.ListData.Select(v => v.Id).Order());
        }

        [Fact]
        public async Task Rollen_lassen_sich_nach_Anzahl_der_Rechte_filtern()
        {
            var right = new Right { RightName = "Ansehen", Type = RightTypes.ViewVehicle };
            _db.Add(right);
            _db.Add(
                new Role { RoleName = "Mit Recht", RoleToRightsNavigations = [new RoleToRight { RightId = right.Id }] },
                new Role { RoleName = "Ohne Recht" });

            await using var uow = await _db.UowFactory.CreateAsync();
            var result = await uow.GetRepository<RoleRepository>().GetRoleModelsAsync(new LoadDataArgs
            {
                Filters = [new FilterDescriptor { Property = nameof(RoleModel.RightCount), FilterValue = 1, FilterOperator = FilterOperator.Custom }]
            });

            Assert.Equal("Mit Recht", Assert.Single(result.ListData).RoleName);
        }
    }
}
