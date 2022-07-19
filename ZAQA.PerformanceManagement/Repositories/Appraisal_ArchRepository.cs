using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class Appraisal_ArchRepository : GenericRepository<Appraisal_Arch>, IAppraisal_ArchRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public Appraisal_ArchRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
