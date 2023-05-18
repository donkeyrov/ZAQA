using Microsoft.EntityFrameworkCore;
using Syncfusion.Linq;
using System.Linq;
using Syncfusion.Blazor.Data;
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
                .Include(d=>d.TemplateDetail)
                .ThenInclude(c=>c.TemplateCategory)
                .ToList();
        }

        public IEnumerable<AverageScore> AverageScore(int userID)
        {
            IEnumerable<AverageScore> scores = dbContext.Set<FeedbackForm>()
                .Where(f => f.UserId == userID && f.Score > 0)
                .Select(f => new AverageScore()
                    {
                        AppraisalId = f.AppraisalId, 
                        UserId = f.UserId, 
                        TemplateDetailId = f.TemplateDetailId, 
                        Score = f.Score
                    }
                );

            var avScores = scores
                .GroupBy(f => new { f.AppraisalId, f.TemplateDetailId, f.UserId })
                .Select(f => new AverageScore()
                    {
                        AppraisalId = f.Max(x => x.AppraisalId),
                        UserId = f.Max(x => x.UserId),
                        TemplateDetailId = f.Max(x=> x.TemplateDetailId),
                        Score = (int)f.Average(x=> x.Score)
                }
                );

            return avScores;

        }
    }
}
