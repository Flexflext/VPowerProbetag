using Microsoft.AspNetCore.Components;
using Radzen;
using VPowerProbetag.EntityFramework.Entities;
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

                model = new UserEditModel { Login = user.Login };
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
                    await UserService.UpdateUserAsync(UserId.Value, model!.Login, model.Password);
                }
                else
                {
                    await UserService.CreateUserAsync(model!.Login, model.Password!);
                }

                
                DialogService.Close(true);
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
                "Benutzer bearbeiten",
                new Dictionary<string, object> { { nameof(UserId), userId } },
                new DialogOptions { Width = "450px" });

            return result is true;
        }
    }
}
