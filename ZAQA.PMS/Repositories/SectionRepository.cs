using ZAQA.PMS.Data;
using ZAQA.SHARED;

namespace ZAQA.PMS.Repositories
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
