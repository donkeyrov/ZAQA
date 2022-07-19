using ZAQA.SHARED;
using ZAQA.PerformanceManagement.Data;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class RatingRepository: GenericRepository<Rating>, IRatingRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public RatingRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
