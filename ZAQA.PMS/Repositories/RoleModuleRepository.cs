using ZAQA.PMS.Data;
using ZAQA.SHARED;

namespace ZAQA.PMS.Repositories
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
