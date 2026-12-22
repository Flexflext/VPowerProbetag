using VPowerProbetag.EntityFramework.Entities;
using VPowerProbetag.Models;

namespace VPowerProbetag.Tests.Infrastructure
{
    public static class TestData
    {
        public const string Vin = "WVWZZZ1JZ3W386752";

        public static VehicleDataModel VehicleModel() => new()
        {
            LicensePlate = "DU-VP 1",
            Vin = Vin,
            FirstRegistration = new DateTime(2020, 3, 15),
            Manufacturer = "VW",
            Owner = "Max Mustermann"
        };

        public static VehicleData Vehicle(string licensePlate = "DU-VP 1", string vin = Vin, string owner = "Max Mustermann") => new()
        {
            LicensePlate = licensePlate,
            Vin = vin,
            FirstRegistration = new DateTime(2020, 3, 15),
            Manufacturer = "VW",
            Owner = owner
        };
    }
}
