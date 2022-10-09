using Microsoft.EntityFrameworkCore;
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

        public IEnumerable<FeedbackForm> GetAllComplete()
        {
            return dbContext.Set<FeedbackForm>()
                .Include(u => u.User)
                .ThenInclude(p => p.Position)
                .Include(u=> u.UserFeedback)
                .ThenInclude(p=> p.Position)
                .ToList();
        }
    }
}
