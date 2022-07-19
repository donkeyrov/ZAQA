using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class UserAppraisal_ArchRepository: GenericRepository<UserAppraisal_Arch>, IUserAppraisal_ArchRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public UserAppraisal_ArchRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
