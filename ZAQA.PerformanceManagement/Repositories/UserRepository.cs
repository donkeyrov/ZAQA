using Microsoft.EntityFrameworkCore;
using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class UserRepository: GenericRepository<User>, IUserRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public UserRepository(ApplicationDbContext db): base(db)
        {
            
        }

        public IEnumerable<User> GetAllComplete()
        {
            return dbContext.Set<User>()
                .Include(e => e.EmployeeType)
                .Include(b => b.Branch)
                .Include(d => d.Department)
                .Include(s => s.Section)
                .Include(p => p.Position)
                .ToList();
        }

        public User Login(string username, string password)
        {
            return dbContext.Set<User>()
                .Where(u => u.Username == username && u.Password == password)
                .Include(e => e.EmployeeType)
                .Include(b => b.Branch)
                .Include(d => d.Department)
                .Include(s => s.Section)
                .Include(p => p.Position)
                .FirstOrDefault();
        }
    }
}
