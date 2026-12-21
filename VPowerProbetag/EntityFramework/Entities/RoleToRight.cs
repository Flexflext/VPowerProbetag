namespace VPowerProbetag.EntityFramework.Entities
{
    public class RoleToRight
    {
        public int Id { get; set; }

        public int RightId { get; set; }
        public int RoleId { get; set; }

        public virtual Right RightNavigation { get; set; }
        public virtual Role RoleNavigation { get; set; }
    }
}
