using ZAQA.PMS.Data;
using ZAQA.SHARED;

namespace ZAQA.PMS.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class TemplateDetailRepository: GenericRepository<TemplateDetail>, ITemplateDetailRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public TemplateDetailRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
