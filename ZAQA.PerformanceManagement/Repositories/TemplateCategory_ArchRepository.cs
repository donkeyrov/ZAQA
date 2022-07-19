using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class TemplateCategory_ArchRepository:GenericRepository<TemplateCategory_Arch>, ITemplateCategory_ArchRepository
    {
        public TemplateCategory_ArchRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
