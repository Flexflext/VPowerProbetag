using VPowerProbetag.Models;

namespace VPowerProbetag.Infrastructure
{
    public interface IVehicleDocumentScanner
    {
        /// <exception cref="InvalidOperationException">Mit einer Meldung, die dem Benutzer angezeigt werden kann.</exception>
        Task<VehicleScanResult> ScanAsync(byte[] image, string contentType, CancellationToken ct = default);
    }
}
