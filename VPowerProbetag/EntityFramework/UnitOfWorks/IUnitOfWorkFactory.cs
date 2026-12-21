namespace VPowerProbetag.EntityFramework.UnitOfWorks
{
    public interface IUnitOfWorkFactory
    {
        Task<IUnitOfWork> CreateAsync(CancellationToken ct = default);
    }
}
