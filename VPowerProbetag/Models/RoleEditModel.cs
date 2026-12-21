namespace VPowerProbetag.Models
{
    public class RoleEditModel
    {
        public string RoleName { get; set; } = string.Empty;
        public IEnumerable<int> RightIds { get; set; } = [];
        public IEnumerable<int> UserIds { get; set; } = [];
    }
}
