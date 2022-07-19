using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class KeyPerformanceAreaRepository: GenericRepository<KeyPerformanceArea>, IKeyPerformanceAreaRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public KeyPerformanceAreaRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
