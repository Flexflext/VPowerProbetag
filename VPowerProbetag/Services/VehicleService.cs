using Microsoft.AspNetCore.Components.Authorization;
using Radzen;
using VPowerProbetag.Config;
using VPowerProbetag.EntityFramework.Repositories;
using VPowerProbetag.EntityFramework.UnitOfWorks;
using VPowerProbetag.Enums;
using VPowerProbetag.Models;

namespace VPowerProbetag.Services
{
    public class VehicleService : BaseService
    {
        private readonly AuthenticationStateProvider _authStateProvider;

        public VehicleService(IUnitOfWorkFactory uowFactory, AuthenticationStateProvider authStateProvider) : base(uowFactory)
        {
            _authStateProvider = authStateProvider;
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

        public async Task CreateVehicleAsync(VehicleDataModel model)
        {
            await EnsureRightAsync(RightTypes.CreateVehicle, "Sie haben keine Berechtigung, Fahrzeuge anzulegen.");

            await using var uow = await _uowFactory.CreateAsync();
            await uow.GetRepository<VehicleRepository>().CreateAsync(model);
            await uow.SaveChangesAsync();
        }

        public async Task UpdateVehicleAsync(int id, VehicleDataModel model)
        {
            await EnsureRightAsync(RightTypes.EditVehicle, "Sie haben keine Berechtigung, Fahrzeuge zu bearbeiten.");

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
