using ZAQA.PMS.Data;
using ZAQA.SHARED;

namespace ZAQA.PMS.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class JobTitleRepository: GenericRepository<JobTitle>, IJobTitleRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public JobTitleRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
