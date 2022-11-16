using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public interface IRoleModuleRepository: IGenericRepository<RoleModule>
    {
        List<Module> GetProfileMenusForUser(int userId);
        List<RoleModule> GetProfileMenus(int ProfileModuleId);
        public bool DeleteProfileModuleByProfileId(int profileId);
    }
}
