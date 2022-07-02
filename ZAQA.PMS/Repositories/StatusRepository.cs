using ZAQA.PMS.Data;
using ZAQA.SHARED;

namespace ZAQA.PMS.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class StatusRepository: GenericRepository<Status>, IStatusRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public StatusRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
