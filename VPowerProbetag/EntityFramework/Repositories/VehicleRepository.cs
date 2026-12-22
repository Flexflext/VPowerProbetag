using Microsoft.EntityFrameworkCore;
using Radzen;
using System.Linq.Expressions;
using VPowerProbetag.EntityFramework.Entities;
using VPowerProbetag.Models;

namespace VPowerProbetag.EntityFramework.Repositories
{
    public class VehicleRepository : Repository<VehicleData>
    {
        private static readonly Expression<Func<VehicleData, VehicleDataModel>> ToModel = v => new VehicleDataModel
        {
            Id = v.Id,
            Owner = v.Owner,
            Vin = v.Vin,
            LicensePlate = v.LicensePlate,
            FirstRegistration = v.FirstRegistration,
            InspectionValidUntil = v.InspectionValidUntil,
            Manufacturer = v.Manufacturer,
            Model = v.Model,
            TypeDesignation = v.TypeDesignation,
            ManufacturerCode = v.ManufacturerCode,
            TypeCode = v.TypeCode
        };

        public VehicleRepository(AppDbContext context) : base(context)
        {
        }

        public Task<LoadDataModel<VehicleDataModel>> GetVehicleModelsAsync(LoadDataArgs args, CancellationToken ct = default) =>
            ToPagedAsync(Set.AsNoTracking().Select(ToModel), args, q => q.OrderBy(v => v.LicensePlate), ct);

        public Task<VehicleDataModel?> GetVehicleModelAsync(int id, CancellationToken ct = default) =>
            Set.AsNoTracking()
                .Where(v => v.Id == id)
                .Select(ToModel)
                .FirstOrDefaultAsync(ct);

        // Fachliche Prüfungen liegen im VehicleDataValidator und laufen vorher im Service.
        public VehicleData Create(VehicleDataModel model)
        {
            var vehicle = new VehicleData();
            Apply(vehicle, model);

            Add(vehicle);
            return vehicle;
        }

        public async Task UpdateAsync(int id, VehicleDataModel model, CancellationToken ct = default)
        {
            var vehicle = await GetByIdAsync(id, ct)
                ?? throw new InvalidOperationException("Fahrzeug wurde nicht gefunden.");

            Apply(vehicle, model);
        }

        private static void Apply(VehicleData vehicle, VehicleDataModel model)
        {
            vehicle.Owner = Clean(model.Owner);
            vehicle.Vin = Clean(model.Vin).ToUpperInvariant();
            vehicle.LicensePlate = Clean(model.LicensePlate);
            vehicle.FirstRegistration = model.FirstRegistration!.Value;
            vehicle.InspectionValidUntil = model.InspectionValidUntil;
            vehicle.Manufacturer = Clean(model.Manufacturer);
            vehicle.Model = Clean(model.Model);
            vehicle.TypeDesignation = Clean(model.TypeDesignation);
            vehicle.ManufacturerCode = Clean(model.ManufacturerCode);
            vehicle.TypeCode = Clean(model.TypeCode).ToUpperInvariant();
        }

        // Geleerte Textfelder liefern null, die Spalten sind aber NOT NULL.
        private static string Clean(string? value) => value?.Trim() ?? string.Empty;
    }
}
