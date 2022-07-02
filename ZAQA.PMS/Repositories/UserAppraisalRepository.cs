using ZAQA.PMS.Data;
using ZAQA.SHARED;

namespace ZAQA.PMS.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class UserAppraisalRepository: GenericRepository<UserAppraisal>, IUserAppraisalRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public UserAppraisalRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
