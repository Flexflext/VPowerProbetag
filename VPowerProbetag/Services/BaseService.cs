using VPowerProbetag.EntityFramework.UnitOfWorks;

namespace VPowerProbetag.Services
{
    public class BaseService
    {
        protected IUnitOfWorkFactory _uowFactory { get; }

        public BaseService(IUnitOfWorkFactory uowFactory)
        {
            _uowFactory = uowFactory;
        }
    }
}
