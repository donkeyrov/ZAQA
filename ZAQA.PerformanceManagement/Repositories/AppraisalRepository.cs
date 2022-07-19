using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class AppraisalRepository: GenericRepository<Appraisal>, IAppraisalRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public AppraisalRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
