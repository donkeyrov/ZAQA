using ZAQA.PMS.Data;
using ZAQA.SHARED;

namespace ZAQA.PMS.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class Appraisal_ArchRepository : GenericRepository<Appraisal_Arch>, IAppraisal_ArchRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public Appraisal_ArchRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
