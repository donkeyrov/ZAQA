using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class RoleModuleRepository: GenericRepository<RoleModule>, IRoleModuleRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public RoleModuleRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
