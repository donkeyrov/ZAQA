using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class FeedbackFormRepository : GenericRepository<FeedbackForm>, IFeedbackFormRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public FeedbackFormRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
