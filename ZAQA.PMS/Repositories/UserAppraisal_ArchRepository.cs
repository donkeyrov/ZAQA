using ZAQA.PMS.Data;
using ZAQA.SHARED;

namespace ZAQA.PMS.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class UserAppraisal_ArchRepository: GenericRepository<UserAppraisal_Arch>, IUserAppraisal_ArchRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public UserAppraisal_ArchRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
