using Microsoft.AspNetCore.Components;
using Radzen;

namespace VPowerProbetag.Components.Shared
{
    public static class DeleteAction
    {
        /// <param name="target">Bezeichnung mit Artikel im Akkusativ, z. B. "die Rolle Editor".</param>
        public static async Task<bool> RunAsync(
            DialogService dialogService,
            NotificationService notificationService,
            string target,
            Func<Task> deleteAsync)
        {
            // Als Text statt als Markup ausgeben, target enthält Benutzereingaben.
            RenderFragment message = builder => builder.AddContent(0,
                $"Möchten Sie {target} wirklich löschen? Das kann nicht rückgängig gemacht werden.");

            var confirmed = await dialogService.Confirm(
                message,
                "Löschen bestätigen",
                new ConfirmOptions { OkButtonText = "Löschen", CancelButtonText = "Abbrechen" });

            if (confirmed != true)
                return false;

            try
            {
                await deleteAsync();
                notificationService.Notify(NotificationSeverity.Success, "Löschen erfolgreich");
                return true;
            }
            catch (InvalidOperationException ex)
            {
                notificationService.Notify(NotificationSeverity.Error, "Löschen nicht möglich", ex.Message);
                return false;
            }
        }
    }
}
