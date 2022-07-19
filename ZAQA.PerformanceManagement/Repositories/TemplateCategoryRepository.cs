using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class TemplateCategoryRepository: GenericRepository<TemplateCategory>, ITemplateCategoryRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public TemplateCategoryRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
