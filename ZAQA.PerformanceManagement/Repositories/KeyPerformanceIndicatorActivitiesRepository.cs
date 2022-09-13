using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class KeyPerformanceIndicatorActivitiesRepository: GenericRepository<KeyPerformanceIndicatorActivities>, IKeyPerformanceIndicatorActivitiesRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public KeyPerformanceIndicatorActivitiesRepository(ApplicationDbContext db):base(db)
        {
            
        }
    }
}
