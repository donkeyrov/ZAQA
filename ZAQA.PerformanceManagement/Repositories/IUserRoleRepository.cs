using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public interface IUserRoleRepository: IGenericRepository<UserRole>
    {
        public IEnumerable<UserRole> GetAllComplete();
    }
}
