using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class StatusRepository: GenericRepository<Status>, IStatusRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public StatusRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
