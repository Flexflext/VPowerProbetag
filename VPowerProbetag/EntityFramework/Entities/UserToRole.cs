namespace VPowerProbetag.EntityFramework.Entities
{
    public class UserToRole
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int RoleId { get; set; }

        public virtual User UserNavigation { get; set; }
        public virtual Role RoleNavigation { get; set; }
    }
}
