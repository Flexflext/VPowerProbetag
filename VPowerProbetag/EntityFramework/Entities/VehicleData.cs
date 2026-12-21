namespace VPowerProbetag.EntityFramework.Entities
{
    public class VehicleData
    {
        public int Id { get; set; }
        public string Owner { get; set; } = string.Empty;
        public string Vin { get; set; } = string.Empty;
        public string LicensePlate { get; set; } = string.Empty;
        public DateTime FirstRegistration { get; set; }
        public DateTime? InspectionValidUntil { get; set; }
        public string Manufacturer { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string TypeDesignation { get; set; } = string.Empty;
        public string ManufacturerCode { get; set; } = string.Empty;
        public string TypeCode { get; set; } = string.Empty;
    }
}
