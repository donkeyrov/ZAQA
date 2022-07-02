using ZAQA.PMS.Data;
using ZAQA.SHARED;

namespace ZAQA.PMS.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class TemplateDetail_ArchRepository: GenericRepository<TemplateDetail_Arch>, ITemplateDetail_ArchRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public TemplateDetail_ArchRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
