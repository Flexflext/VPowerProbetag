using FluentValidation;
using Microsoft.AspNetCore.Components.Authorization;
using Radzen;
using VPowerProbetag.Config;
using VPowerProbetag.EntityFramework.Repositories;
using VPowerProbetag.EntityFramework.UnitOfWorks;
using VPowerProbetag.Enums;
using VPowerProbetag.Models;
using VPowerProbetag.Validation;

namespace VPowerProbetag.Services
{
    public class VehicleService : BaseService
    {
        private readonly AuthenticationStateProvider _authStateProvider;
        private readonly IVehicleDocumentScanner _scanner;
        private readonly IValidator<VehicleDataModel> _validator;
        private readonly IValidator<VehicleScanImage> _imageValidator;

        public VehicleService(
            IUnitOfWorkFactory uowFactory,
            AuthenticationStateProvider authStateProvider,
            IVehicleDocumentScanner scanner,
            IValidator<VehicleDataModel> validator,
            IValidator<VehicleScanImage> imageValidator) : base(uowFactory)
        {
            _authStateProvider = authStateProvider;
            _scanner = scanner;
            _validator = validator;
            _imageValidator = imageValidator;
        }

        public async Task<LoadDataModel<VehicleDataModel>> GetVehiclesAsync(LoadDataArgs args)
        {
            await using var uow = await _uowFactory.CreateAsync();
            return await uow.GetRepository<VehicleRepository>().GetVehicleModelsAsync(args);
        }

        public async Task<VehicleDataModel?> GetVehicleAsync(int id)
        {
            await using var uow = await _uowFactory.CreateAsync();
            return await uow.GetRepository<VehicleRepository>().GetVehicleModelAsync(id);
        }

        public async Task<VehicleScanResult> ScanDocumentAsync(byte[] image, string contentType)
        {
            await EnsureRightAsync(RightTypes.CreateVehicle, "Sie haben keine Berechtigung, Fahrzeuge anzulegen.");
            await _imageValidator.EnsureValidAsync(new VehicleScanImage(contentType, image.Length));

            return await _scanner.ScanAsync(image, contentType);
        }

        public async Task CreateVehicleAsync(VehicleDataModel model)
        {
            await EnsureRightAsync(RightTypes.CreateVehicle, "Sie haben keine Berechtigung, Fahrzeuge anzulegen.");

            model.Id = 0;
            await _validator.EnsureValidAsync(model);

            await using var uow = await _uowFactory.CreateAsync();
            uow.GetRepository<VehicleRepository>().Create(model);
            await uow.SaveChangesAsync();
        }

        public async Task UpdateVehicleAsync(int id, VehicleDataModel model)
        {
            await EnsureRightAsync(RightTypes.EditVehicle, "Sie haben keine Berechtigung, Fahrzeuge zu bearbeiten.");

            model.Id = id;
            await _validator.EnsureValidAsync(model);

            await using var uow = await _uowFactory.CreateAsync();
            await uow.GetRepository<VehicleRepository>().UpdateAsync(id, model);
            await uow.SaveChangesAsync();
        }

        private async Task EnsureRightAsync(RightTypes right, string message)
        {
            var state = await _authStateProvider.GetAuthenticationStateAsync();

            if (!state.User.HasRight(right))
                throw new InvalidOperationException(message);
        }
    }
}
