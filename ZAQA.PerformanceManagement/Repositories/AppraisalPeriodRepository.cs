using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class AppraisalPeriodRepository:GenericRepository<AppraisalPeriod>, IAppraisalPeriodRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public AppraisalPeriodRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
