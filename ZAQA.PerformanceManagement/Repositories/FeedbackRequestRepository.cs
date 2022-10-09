using Microsoft.EntityFrameworkCore;
using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class FeedbackRequestRepository: GenericRepository<FeedbackRequest>, IFeedbackRepuestRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public FeedbackRequestRepository(ApplicationDbContext db): base(db)
        {
            
        }

        public IEnumerable<FeedbackRequest> GetAllComplate()
        {
            return dbContext.Set<FeedbackRequest>()
                .Include(u => u.User)
                .ThenInclude(p => p.Position)
                .ToList();
        }
    }
}
