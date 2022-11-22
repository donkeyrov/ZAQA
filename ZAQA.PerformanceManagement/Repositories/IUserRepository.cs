using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public interface IUserRepository: IGenericRepository<User>
    {
        public IEnumerable<User> GetAllComplete();
        public User Login(string username, string password);
        public bool HasAccess(int userID, string pageName);
    }
}
