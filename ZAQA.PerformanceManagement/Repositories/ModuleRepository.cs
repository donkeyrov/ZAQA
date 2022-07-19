using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class ModuleRepository: GenericRepository<Module>, IModuleRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public ModuleRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
