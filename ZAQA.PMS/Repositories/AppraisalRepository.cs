using ZAQA.PMS.Data;
using ZAQA.SHARED;

namespace ZAQA.PMS.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class AppraisalRepository: GenericRepository<Appraisal>, IAppraisalRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public AppraisalRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
