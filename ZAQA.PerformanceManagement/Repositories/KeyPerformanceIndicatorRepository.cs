using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class KeyPerformanceIndicatorRepository: GenericRepository<KeyPerformanceIndicator>,IKeyPerformanceIndicatorRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public KeyPerformanceIndicatorRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
