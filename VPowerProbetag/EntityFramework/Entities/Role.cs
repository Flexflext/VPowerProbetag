namespace VPowerProbetag.EntityFramework.Entities
{
    public class Role
    {
        public int Id { get; set; }
        public string RoleName { get; set; }

        public ICollection<RoleToRight> RoleToRightsNavigations { get; set; } = [];
        public ICollection<UserToRole> UserToRoleNavigations { get; set; } = [];
    }
}
