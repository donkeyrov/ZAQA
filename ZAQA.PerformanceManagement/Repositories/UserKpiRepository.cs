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

        public IEnumerable<UserKpi> GetAllComplate(string search)
        {
            var results = dbContext.Set<UserKpi>()
                .Include(p => p.KeyPerformanceIndicator)
                .Include(k => k.KeyPerformanceIndicatorActivities)
                .Include(u => u.User )
                .ThenInclude(p => p.Position)
                .Where(u => u.User.Firstname.Contains(search) || u.User.Surname.Contains(search) || u.User.ManNumber.Contains(search))
                .ToList();

           // var res = results.Where(u => u.User.ManNumber.Contains(search) || u.User.Firstname.Contains(search) || u.User.Surname.Contains(search));
            return results;
        }
    }
}
