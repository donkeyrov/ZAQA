using ZAQA.PMS.Data;
using ZAQA.SHARED;

namespace ZAQA.PMS.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class Template_ArchRepository: GenericRepository<Template_Arch>, ITemplate_ArchRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public Template_ArchRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
