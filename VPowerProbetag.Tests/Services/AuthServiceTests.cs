using VPowerProbetag.Services;

namespace VPowerProbetag.Tests.Services
{
    public class AuthServiceTests
    {
        [Theory]
        [InlineData("/vehicledata", "/vehicledata")]
        [InlineData(null, "/")]
        [InlineData("https://example.com", "/")]
        [InlineData("//example.com", "/")]
        public void Nach_dem_Login_wird_nur_innerhalb_der_App_weitergeleitet(string? returnUrl, string expected)
        {
            Assert.Equal(expected, AuthService.GetSafeReturnUrl(returnUrl));
        }
    }
}
