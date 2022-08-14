using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public interface IUserRepository: IGenericRepository<User>
    {
        public IEnumerable<User> GetAllComplete();
    }
}
