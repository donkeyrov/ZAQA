using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class FeedbackRequest_ArchRepository: GenericRepository<FeedbackRequest_Arch>, IFeedbackRequest_ArchRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public FeedbackRequest_ArchRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
