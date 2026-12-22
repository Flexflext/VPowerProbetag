using VPowerProbetag.Models;

namespace VPowerProbetag.Services
{
    public interface IVehicleDocumentScanner
    {
        /// <summary>Liest einen Fahrzeugschein aus.</summary>
        /// <exception cref="InvalidOperationException">Mit einer Meldung, die dem Benutzer angezeigt werden kann.</exception>
        Task<VehicleScanResult> ScanAsync(byte[] image, string contentType, CancellationToken ct = default);
    }
}
