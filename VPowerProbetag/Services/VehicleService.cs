using FluentValidation;
using Radzen;
using VPowerProbetag.EntityFramework.Repositories;
using VPowerProbetag.EntityFramework.UnitOfWorks;
using VPowerProbetag.Enums;
using VPowerProbetag.Infrastructure;
using VPowerProbetag.Models;
using VPowerProbetag.Validation;

namespace VPowerProbetag.Services
{
    public class VehicleService : BaseService
    {
        private const string NoViewRight = "Sie haben keine Berechtigung, Fahrzeuge anzusehen.";

        private readonly RightService _rightService;
        private readonly IVehicleDocumentScanner _scanner;
        private readonly IValidator<VehicleDataModel> _validator;
        private readonly IValidator<VehicleScanImage> _imageValidator;

        public VehicleService(
            IUnitOfWorkFactory uowFactory,
            RightService rightService,
            IVehicleDocumentScanner scanner,
            IValidator<VehicleDataModel> validator,
            IValidator<VehicleScanImage> imageValidator) : base(uowFactory)
        {
            _rightService = rightService;
            _scanner = scanner;
            _validator = validator;
            _imageValidator = imageValidator;
        }

        public async Task<LoadDataModel<VehicleDataModel>> GetVehiclesAsync(LoadDataArgs args)
        {
            await _rightService.EnsureRightAsync(RightTypes.ViewVehicle, NoViewRight);

            await using var uow = await _uowFactory.CreateAsync();
            return await uow.GetRepository<VehicleRepository>().GetVehicleModelsAsync(args);
        }

        public async Task<VehicleDataModel?> GetVehicleAsync(int id)
        {
            await _rightService.EnsureRightAsync(RightTypes.ViewVehicle, NoViewRight);

            await using var uow = await _uowFactory.CreateAsync();
            return await uow.GetRepository<VehicleRepository>().GetVehicleModelAsync(id);
        }

        public async Task<VehicleScanResult> ScanDocumentAsync(byte[] image, string contentType)
        {
            await _rightService.EnsureRightAsync(RightTypes.CreateVehicle, "Sie haben keine Berechtigung, Fahrzeuge anzulegen.");
            await _imageValidator.EnsureValidAsync(new VehicleScanImage(contentType, image.Length));

            return await _scanner.ScanAsync(image, contentType);
        }

        public async Task CreateVehicleAsync(VehicleDataModel model)
        {
            await _rightService.EnsureRightAsync(RightTypes.CreateVehicle, "Sie haben keine Berechtigung, Fahrzeuge anzulegen.");

            model.Id = 0;
            await _validator.EnsureValidAsync(model);

            await using var uow = await _uowFactory.CreateAsync();
            uow.GetRepository<VehicleRepository>().Create(model);
            await uow.SaveChangesAsync();
        }

        public async Task UpdateVehicleAsync(int id, VehicleDataModel model)
        {
            await _rightService.EnsureRightAsync(RightTypes.EditVehicle, "Sie haben keine Berechtigung, Fahrzeuge zu bearbeiten.");

            model.Id = id;
            await _validator.EnsureValidAsync(model);

            await using var uow = await _uowFactory.CreateAsync();
            await uow.GetRepository<VehicleRepository>().UpdateAsync(id, model);
            await uow.SaveChangesAsync();
        }

        public async Task DeleteVehicleAsync(int id)
        {
            await _rightService.EnsureRightAsync(RightTypes.DeleteVehicle, "Sie haben keine Berechtigung, Fahrzeuge zu löschen.");

            await using var uow = await _uowFactory.CreateAsync();
            var repository = uow.GetRepository<VehicleRepository>();
            var vehicle = await repository.GetByIdAsync(id)
                ?? throw new InvalidOperationException("Fahrzeug wurde nicht gefunden.");

            repository.Remove(vehicle);
            await uow.SaveChangesAsync();
        }
    }
}
