using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class AppraisalPeriod_ArchRepository: GenericRepository<AppraisalPeriod_Arch>, IAppraisalPeriod_ArchRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public AppraisalPeriod_ArchRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
