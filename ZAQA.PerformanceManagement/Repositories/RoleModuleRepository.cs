using Microsoft.EntityFrameworkCore;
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

        public List<RoleModule> GetProfileMenus(int ProfileId)
        {
            try
            {
                return dbContext.RoleModules
                    .Where(p => p.RoleId == ProfileId)
                    .Include(s => s.Module)
                    .Include(d => d.Role)
                    .ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<RoleModule> GetAllProfileModules()
        {
            try
            {
                return dbContext.RoleModules.Include(s => s.Module).Include(d => d.Role).ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<Module> GetProfileMenusForUser(int userId)
        {
            try
            {
                List<Module> menus = new List<Module>();
                var userProfiles = dbContext.UserRoles
                    .Include(u => u.Role)
                    .Include(u => u.User)
                    .Where(u => u.UserId == userId).ToList();

                foreach (var userProfile in userProfiles)
                {
                    var profielModules = dbContext.RoleModules
                        .Include(s => s.Module)
                        .Include(d => d.Role)
                        .Where(u => u.RoleId == userProfile.RoleId)
                        .ToList();

                    foreach (var item in profielModules)
                    {
                        if (!menus.Contains(item.Module))
                        {
                            menus.Add(item.Module);
                        }
                    }
                }

                return menus;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public bool DeleteProfileModuleByProfileId(int profileId)
        {
            try
            {
                var profileModules = dbContext.RoleModules.Where(p => p.RoleId == profileId);
                dbContext.RoleModules.RemoveRange(profileModules);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}
