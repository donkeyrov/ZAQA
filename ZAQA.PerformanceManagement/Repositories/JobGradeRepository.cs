using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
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
