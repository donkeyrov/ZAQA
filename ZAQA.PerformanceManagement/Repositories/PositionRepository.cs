using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class PositionRepository: GenericRepository<Position>, IPositionRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public PositionRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
