using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class SectionRepository: GenericRepository<Section>, ISectionRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public SectionRepository(ApplicationDbContext db):base(db)
        {
            
        }
    }
}
