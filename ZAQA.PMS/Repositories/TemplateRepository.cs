using ZAQA.PMS.Data;
using ZAQA.SHARED;

namespace ZAQA.PMS.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class TemplateRepository: GenericRepository<Template>, ITemplateRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public TemplateRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
