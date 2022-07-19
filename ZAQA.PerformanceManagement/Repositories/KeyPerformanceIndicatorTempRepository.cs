using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class KeyPerformanceIndicatorTempRepository: GenericRepository<KeyPerformanceIndicatorTemp>, IKeyPerformanceIndicatorTempRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public KeyPerformanceIndicatorTempRepository(ApplicationDbContext db):base(db)
        {
            
        }
    }
}
