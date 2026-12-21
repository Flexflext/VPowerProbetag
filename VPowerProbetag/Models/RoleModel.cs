namespace VPowerProbetag.Models
{
    public class RoleModel
    {
        public int Id { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public int RightCount { get; set; }
        public int UserCount { get; set; }
    }
}
