using ZAQA.PMS.Data;
using ZAQA.SHARED;

namespace ZAQA.PMS.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class TownRepository: GenericRepository<Town>, ITownRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public TownRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
