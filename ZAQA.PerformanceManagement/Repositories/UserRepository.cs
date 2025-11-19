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
        ILogger<UserRepository> logger;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public UserRepository(ApplicationDbContext db, ILogger<UserRepository> _logger) : base(db)
        {
            this.logger = _logger;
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
            logger.Log(LogLevel.Information, "Entered Login Method");
            User user = null;
            try
            {
                logger.Log(LogLevel.Information, "Before Querying the user table");
                user = dbContext.Set<User>()
                .Where(u => u.Username == username && u.Password == password && u.Active == true)
                .Include(e => e.EmployeeType)
                .Include(b => b.Branch)
                .Include(d => d.Department)
                .Include(s => s.Section)
                .Include(p => p.Position)
                .FirstOrDefault();

                logger.Log(LogLevel.Information, "After Querying the user table");
            }
            catch(Exception ex)
            {
                logger.LogError(ex.Message);
            }
            logger.Log(LogLevel.Information, "Just before returning the user object");
            return user;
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
