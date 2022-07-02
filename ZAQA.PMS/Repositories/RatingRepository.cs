using Blazorise;
using ZAQA.PMS.Data;

namespace ZAQA.PMS.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class RatingRepository: GenericRepository<Rating>, IRatingRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public RatingRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
