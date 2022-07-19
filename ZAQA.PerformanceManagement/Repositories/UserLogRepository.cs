using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class UserLogRepository: GenericRepository<UserLog>, IUserLogRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public UserLogRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
