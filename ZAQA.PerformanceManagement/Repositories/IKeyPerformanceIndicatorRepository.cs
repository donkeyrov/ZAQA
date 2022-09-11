using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public interface IKeyPerformanceIndicatorRepository: IGenericRepository<KeyPerformanceIndicator>
    {
        public IEnumerable<KeyPerformanceIndicator> GetAllComplete();
    }
}
