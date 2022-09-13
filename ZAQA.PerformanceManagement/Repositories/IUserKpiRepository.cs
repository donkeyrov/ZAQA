using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public interface IUserKpiRepository: IGenericRepository<UserKpi>
    {
        public IEnumerable<UserKpi> GetAllComplate();
    }
}
