using Microsoft.EntityFrameworkCore;
using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class UserKpiRepository: GenericRepository<UserKpi>, IUserKpiRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public UserKpiRepository(ApplicationDbContext db):base(db)
        {
            
        }

        public IEnumerable<UserKpi> GetAllComplate()
        {
            return dbContext.Set<UserKpi>()
                .Include(p => p.KeyPerformanceIndicator)
                .Include(k => k.KeyPerformanceIndicatorActivities)
                .Include(u=> u.User)
                .ThenInclude(p=>p.Position)
                .ToList();
        }
    }
}
