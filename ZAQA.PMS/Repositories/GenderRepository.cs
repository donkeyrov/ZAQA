using ZAQA.PMS.Data;
using ZAQA.SHARED;

namespace ZAQA.PMS.Repositories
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
