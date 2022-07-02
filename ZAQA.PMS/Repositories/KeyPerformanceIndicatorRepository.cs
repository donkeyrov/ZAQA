using ZAQA.PMS.Data;
using ZAQA.SHARED;

namespace ZAQA.PMS.Repositories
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
