namespace VPowerProbetag.AppSettingsOptions
{
    public class SeedingOptions
    {
        public const string SectionName = "Seeding";
        public bool Enabled { get; set; }
        public bool RecreateOnStartup { get; set; }
    }
}
