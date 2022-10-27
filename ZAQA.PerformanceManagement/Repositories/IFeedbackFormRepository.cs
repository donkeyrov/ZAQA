using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public interface IFeedbackFormRepository : IGenericRepository<FeedbackForm>
    {
        public IEnumerable<FeedbackForm> GetAllComplete();
        public IEnumerable<AverageScore> AverageScore(int userID);
    }
}
