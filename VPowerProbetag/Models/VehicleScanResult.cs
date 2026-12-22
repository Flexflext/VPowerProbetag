namespace VPowerProbetag.Models
{
    /// <summary>Ausgelesene Werte eines Fahrzeugscheins. Nicht erkannte Felder sind null.</summary>
    public class VehicleScanResult
    {
        public string? Owner { get; set; }
        public string? Vin { get; set; }
        public string? LicensePlate { get; set; }
        public DateTime? FirstRegistration { get; set; }
        public DateTime? InspectionValidUntil { get; set; }
        public string? Manufacturer { get; set; }
        public string? Model { get; set; }
        public string? TypeDesignation { get; set; }
        public string? ManufacturerCode { get; set; }
        public string? TypeCode { get; set; }

        /// <summary>Hinweise für die manuelle Prüfung, z. B. unsicher gelesene Felder.</summary>
        public List<string> Hints { get; } = [];

        /// <summary>Übernimmt alle erkannten Werte, vorhandene Eingaben zu nicht erkannten Feldern bleiben stehen.</summary>
        public void ApplyTo(VehicleDataModel model)
        {
            model.Owner = Owner ?? model.Owner;
            model.Vin = Vin ?? model.Vin;
            model.LicensePlate = LicensePlate ?? model.LicensePlate;
            model.FirstRegistration = FirstRegistration ?? model.FirstRegistration;
            model.InspectionValidUntil = InspectionValidUntil ?? model.InspectionValidUntil;
            model.Manufacturer = Manufacturer ?? model.Manufacturer;
            model.Model = Model ?? model.Model;
            model.TypeDesignation = TypeDesignation ?? model.TypeDesignation;
            model.ManufacturerCode = ManufacturerCode ?? model.ManufacturerCode;
            model.TypeCode = TypeCode ?? model.TypeCode;
        }
    }
}
