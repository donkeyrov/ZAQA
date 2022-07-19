using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class SystemLogRepository: GenericRepository<SystemLog>, ISystemLogRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public SystemLogRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
