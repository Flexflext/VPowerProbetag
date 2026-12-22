using FluentValidation;
using Microsoft.AspNetCore.Components;
using Radzen;
using VPowerProbetag.Components.Shared;
using VPowerProbetag.Models;

namespace VPowerProbetag.Components.Pages.Administration.Popups
{
    public partial class RoleManagementDialog : ComponentBase
    {
        [Parameter] public int? RoleId { get; set; }
        [Inject] private NotificationService NotificationService { get; set; } = default!;

        private bool IsNew => RoleId is null;

        private RoleEditModel? model;
        private ModelValidator<RoleEditModel> modelValidator = default!;
        private List<RightModel> rights;
        private List<UserModel> users = [];
        private string? errorMessage;
        private bool isSaving;

        public static async Task<bool> OpenAsync(DialogService dialogService, int? roleId)
        {
            var parameters = new Dictionary<string, object>();
            if (roleId is not null)
                parameters.Add(nameof(RoleId), roleId.Value);

            var result = await dialogService.OpenAsync<RoleManagementDialog>(
                roleId is null ? "Neue Rolle" : "Rolle bearbeiten",
                parameters,
                new DialogOptions { Width = "450px" });

            return result is true;
        }

        protected override async Task OnInitializedAsync()
        {
            try
            {
                rights = await RoleService.GetRightsAsync();
                users = await RoleService.GetUsersAsync();

                if (IsNew)
                {
                    model = new RoleEditModel();
                    return;
                }

                model = await RoleService.GetRoleAsync(RoleId!.Value);

                if (model is null)
                    DialogService.Close(false);
            }
            catch (InvalidOperationException ex)
            {
                NotificationService.Notify(NotificationSeverity.Error, "Laden nicht möglich", ex.Message);
                DialogService.Close(false);
            }
        }

        private async Task SaveAsync()
        {
            errorMessage = null;
            isSaving = true;

            try
            {
                if (IsNew)
                    await RoleService.CreateRoleAsync(model!);
                else
                    await RoleService.UpdateRoleAsync(RoleId!.Value, model!);

                DialogService.Close(true);
            }
            catch (ValidationException ex)
            {
                modelValidator.ShowErrors(ex.Errors);
            }
            catch (InvalidOperationException ex)
            {
                errorMessage = ex.Message;
            }
            finally
            {
                isSaving = false;
            }
        }
    }
}
