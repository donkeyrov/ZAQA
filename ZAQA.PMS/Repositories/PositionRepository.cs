using ZAQA.PMS.Data;
using ZAQA.SHARED;

namespace ZAQA.PMS.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class PositionRepository: GenericRepository<Position>, IPositionRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public PositionRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
