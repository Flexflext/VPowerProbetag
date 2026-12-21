using VPowerProbetag.Enums;

namespace VPowerProbetag.EntityFramework.Entities
{
    public class Right
    {
        public int Id { get; set; }
        public string RightName { get; set; }
        public RightTypes Type { get; set; }

        public ICollection<RoleToRight> RoleToRightsNavigations { get; set; }
    }
}
