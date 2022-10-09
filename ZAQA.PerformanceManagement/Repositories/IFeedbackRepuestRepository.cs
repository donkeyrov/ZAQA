using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public interface IFeedbackRepuestRepository: IGenericRepository<FeedbackRequest>
    {
        public IEnumerable<FeedbackRequest> GetAllComplate();
    }
}
