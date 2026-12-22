using VPowerProbetag.Models;
using VPowerProbetag.Validation;

namespace VPowerProbetag.Tests.Validation
{
    public class VehicleScanImageValidatorTests
    {
        [Theory]
        [InlineData("image/jpeg", 1, true)]
        [InlineData("image/png", VehicleScanImageValidator.MaxSize, true)]
        [InlineData("image/webp", 1000, true)]
        [InlineData("image/png", VehicleScanImageValidator.MaxSize + 1, false)]
        [InlineData("image/png", 0, false)]
        [InlineData("application/pdf", 1000, false)]
        public void Nur_passende_Bilder_werden_akzeptiert(string contentType, long size, bool expected)
        {
            Assert.Equal(expected, new VehicleScanImageValidator().Validate(new VehicleScanImage(contentType, size)).IsValid);
        }
    }
}
