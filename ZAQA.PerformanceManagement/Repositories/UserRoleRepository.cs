using Microsoft.EntityFrameworkCore;
using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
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

        public IEnumerable<UserRole> GetAllComplete()
        {
            return dbContext.Set<UserRole>().Include(u => u.User).Include(r => r.Role).ToList();
        }
    }
}
