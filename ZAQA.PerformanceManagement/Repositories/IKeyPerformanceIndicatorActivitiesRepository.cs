using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public interface IKeyPerformanceIndicatorActivitiesRepository: IGenericRepository<KeyPerformanceIndicatorActivities>
    {
        public IEnumerable<KeyPerformanceIndicatorActivities> GetAllComplete();
    }
}
