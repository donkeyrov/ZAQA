using ZAQA.PMS.Data;
using ZAQA.SHARED;

namespace ZAQA.PMS.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class JobGradeRepository: GenericRepository<JobGrade>,IJobGradeRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public JobGradeRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
