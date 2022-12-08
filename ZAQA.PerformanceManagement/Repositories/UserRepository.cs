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

        public bool HasAccess(int userID, string pageName)
        {
            pageName = pageName.Split('/')[0];

            bool found = false;

            try
            {
                //--------------- security check -----------------------------
                RoleModuleRepository roleModuleRepo = new RoleModuleRepository(dbContext);

                //get all users menus
                var myMenuList = roleModuleRepo.GetProfileMenusForUser(userID);

                foreach (var item in myMenuList)
                {
                    if (!string.IsNullOrEmpty(item.ModuleURL))
                    {
                        if (item.ModuleURL == pageName || item.ModuleURL.Contains( pageName))
                        {
                            found = true;
                            break;
                        }
                    }
                }

                if (found == false && pageName.ToUpper() != "HOME")
                {
                    found = false;
                }
                //-----------------------------------------------------------

            }
            catch
            {
                return false;
            }

            return found;
        }
    }
}
