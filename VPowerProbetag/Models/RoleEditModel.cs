namespace VPowerProbetag.Models
{
    public class RoleEditModel
    {
        /// <summary>0 bei einer neuen Rolle.</summary>
        public int Id { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public IEnumerable<int> RightIds { get; set; } = [];
        public IEnumerable<int> UserIds { get; set; } = [];
    }
}
