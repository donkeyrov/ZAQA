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
    }
}
