using Microsoft.EntityFrameworkCore;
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

        public IEnumerable<KeyPerformanceIndicatorActivities> GetAllComplete()
        {
            return dbContext.Set<KeyPerformanceIndicatorActivities>()
                .Include(k => k.KeyPerformanceIndicator)
                .Include(u => u.User).ThenInclude(p=>p.Position)
                .ToList();
        }
    }
}
