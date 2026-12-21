using VPowerProbetag.EntityFramework.Entities;

namespace VPowerProbetag.EntityFramework.Repositories
{
    public class VehicleRepository : Repository<User>
    {
        public VehicleRepository(AppDbContext context) : base(context)
        {
        }
    }
}
