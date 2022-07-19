using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class BranchRepository: GenericRepository<Branch>, IBranchRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public BranchRepository(ApplicationDbContext db):base(db)
        {
            
        }
    }
}
