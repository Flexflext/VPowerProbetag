using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using VPowerProbetag.Infrastructure;

namespace VPowerProbetag.Components.Pages.Vehicle.Popups
{
    public partial class PhoneUploadCode : ComponentBase, IDisposable
    {
        [Parameter] public bool Disabled { get; set; }
        [Parameter] public EventCallback<(byte[] Image, string ContentType)> OnPhoto { get; set; }

        [Inject] private PhoneUploadLinks Links { get; set; } = default!;
        [Inject] private NavigationManager NavManager { get; set; } = default!;
        [Inject] private IServer Server { get; set; } = default!;

        private string? token;
        private string? url;
        private bool isUnreachable;

        protected override void OnParametersSet()
        {
            // Läuft schon eine Auslese, soll kein zweites Foto dazwischenkommen.
            if (Disabled)
                Hide();
        }

        private void Show()
        {
            Hide();

            var serverAddresses = Server.Features.Get<IServerAddressesFeature>()?.Addresses ?? [];
            var address = PhoneAddress.Find(new Uri(NavManager.BaseUri), serverAddresses, PhoneAddress.GetNetworkIp());

            if (address is null)
            {
                isUnreachable = true;
                return;
            }

            token = Links.Create(ReceivePhoto);
            url = new Uri(address, $"foto/{token}").ToString();
        }

        private void Hide()
        {
            if (token is not null)
                Links.Remove(token);

            token = null;
            url = null;
            isUnreachable = false;
        }

        /// <summary>Wird aus der Anfrage des Handys aufgerufen, deshalb der Wechsel in die Sitzung des Dialogs.</summary>
        private void ReceivePhoto(byte[] image, string contentType)
        {
            _ = InvokeAsync(async () =>
            {
                try
                {
                    Hide();
                    await OnPhoto.InvokeAsync((image, contentType));
                }
                catch (Exception ex)
                {
                    await DispatchExceptionAsync(ex);
                }
            });
        }

        public void Dispose()
        {
            Hide();
        }
    }
}
