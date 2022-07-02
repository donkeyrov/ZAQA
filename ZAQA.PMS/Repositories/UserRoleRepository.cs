using ZAQA.PMS.Data;
using ZAQA.SHARED;

namespace ZAQA.PMS.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class UserRoleRepository: GenericRepository<UserRole>, IUserRoleRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public UserRoleRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
