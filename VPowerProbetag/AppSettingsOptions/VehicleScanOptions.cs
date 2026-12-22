namespace VPowerProbetag.AppSettingsOptions
{
    public class VehicleScanOptions
    {
        public const string SectionName = "VehicleScan";

        public string BaseUrl { get; set; } = "https://api.fahrzeugschein24.de/";

        /// <summary>Gehört in die User Secrets bzw. Umgebungsvariablen, nicht in appsettings.json.</summary>
        public string ApiKey { get; set; } = string.Empty;

        // Feldnamen aus der Antwort von Fahrzeugschein24. Mehrere Namen werden mit Leerzeichen verbunden.
        public string[] OwnerFields { get; set; } = [];
        public string[] ModelFields { get; set; } = [];
        public string[] TypeDesignationFields { get; set; } = [];
    }
}
