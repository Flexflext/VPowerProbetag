using VPowerProbetag.Infrastructure;
using VPowerProbetag.Models;

namespace VPowerProbetag.Tests.Infrastructure
{
    public class FakeVehicleDocumentScanner : IVehicleDocumentScanner
    {
        public int Calls { get; private set; }

        public Task<VehicleScanResult> ScanAsync(byte[] image, string contentType, CancellationToken ct = default)
        {
            Calls++;
            return Task.FromResult(new VehicleScanResult { Vin = TestData.Vin });
        }
    }
}
