using ZAQA.PMS.Data;
using ZAQA.SHARED;

namespace ZAQA.PMS.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class RoleRepository: GenericRepository<Role>, IRoleRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public RoleRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
