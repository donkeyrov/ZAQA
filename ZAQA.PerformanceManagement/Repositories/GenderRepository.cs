using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class GenderRepository: GenericRepository<Gender>, IGenderRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public GenderRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
