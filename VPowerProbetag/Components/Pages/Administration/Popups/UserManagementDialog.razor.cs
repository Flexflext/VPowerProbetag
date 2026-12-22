using FluentValidation;
using Microsoft.AspNetCore.Components;
using Radzen;
using VPowerProbetag.Components.Shared;
using VPowerProbetag.Models;
using VPowerProbetag.Services;

namespace VPowerProbetag.Components.Pages.Administration.Popups
{
    public partial class UserManagementDialog : ComponentBase
    {
        [Parameter] public int? UserId { get; set; }
        [Inject] public DialogService DialogService { get; set; }
        [Inject] public UserService UserService { get; set; }

        private UserEditModel? model;
        private ModelValidator<UserEditModel> modelValidator = default!;
        private string? errorMessage;
        private bool isSaving;

        protected override async Task OnInitializedAsync()
        {
            if (UserId != null)
            {
                var user = await UserService.GetUserAsync(UserId.Value);

                if (user is null)
                {
                    DialogService.Close(false);
                    return;
                }

                model = new UserEditModel { Id = user.Id, Login = user.Login };
            }
            else
            {
                model = new UserEditModel { Login = string.Empty };
            }
        }

        private async Task SaveAsync()
        {
            errorMessage = null;
            isSaving = true;

            try
            {
                if (UserId != null)
                {
                    await UserService.UpdateUserAsync(UserId.Value, model!);
                }
                else
                {
                    await UserService.CreateUserAsync(model!);
                }

                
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

        public static async Task<bool> OpenAsync(DialogService dialogService, int? userId)
        {
            var result = await dialogService.OpenAsync<UserManagementDialog>(
                userId == null ? "Neuer Benutzer" : "Benutzer bearbeiten",
                new Dictionary<string, object> { { nameof(UserId), userId } },
                new DialogOptions { Width = "450px" });

            return result is true;
        }
    }
}
