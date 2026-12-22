using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc.Razor.Internal;
using Radzen;
using Radzen.Blazor;
using VPowerProbetag.Components.Pages.Administration.Popups;
using VPowerProbetag.Components.Shared;
using VPowerProbetag.Models;
using VPowerProbetag.Services;

namespace VPowerProbetag.Components.Pages.Administration
{
    public partial class UserManagement : ComponentBase
    {
        [Inject] public UserService UserService {  get; set; }
        [Inject] public DialogService DialogService {  get; set; }
        [Inject] public NotificationService NotificationService {  get; set; }
        private List<UserModel> users;
        private int count;
        private bool isLoading = false;


        private RadzenDataGrid<UserModel> grid = default!;

        private async Task LoadData(LoadDataArgs args)
        {
            isLoading = true;

            try
            {
                LoadDataModel<UserModel> result = await UserService.GetUsersAsync(args);
                users = result.ListData;
                count = result.Count;
            }
            catch (InvalidOperationException ex)
            {
                users = [];
                count = 0;
                NotificationService.Notify(NotificationSeverity.Error, "Laden nicht möglich", ex.Message);
            }
            finally
            {
                isLoading = false;
            }
        }

        private async Task AddUser()
        {
            bool result = await UserManagementDialog.OpenAsync(DialogService, null);
            if (result == true)
            {
                NotificationService.Notify(NotificationSeverity.Success, "Neuer Benutzer Erfolgreich angelegt.");
                await grid.Reload();
            }
        }

        private async Task EditUser(int id)
        {
            bool result = await UserManagementDialog.OpenAsync(DialogService, id);
            if (result == true)
            {
                NotificationService.Notify(NotificationSeverity.Success, "Benutzer Erfolgreich aktualisiert.");
                await grid.Reload();
            }
        }

        private async Task DeleteUser(UserModel user)
        {
            if (await DeleteAction.RunAsync(DialogService, NotificationService,
                    $"den Benutzer {user.Login}", () => UserService.DeleteUserAsync(user.Id)))
                await grid.Reload();
        }
    }
}
