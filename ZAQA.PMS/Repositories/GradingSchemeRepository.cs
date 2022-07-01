using ZAQA.PMS.Data;
using ZAQA.SHARED;

namespace ZAQA.PMS.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class GradingSchemeRepository: GenericRepository<GradingScheme>, IGradingSchemeRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public GradingSchemeRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
