using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class TownRepository: GenericRepository<Town>, ITownRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public TownRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
