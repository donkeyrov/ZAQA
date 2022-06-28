using ZAQA.PMS.Data;
using ZAQA.SHARED;

namespace ZAQA.PMS.Repositories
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
    }
}
