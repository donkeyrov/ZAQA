using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class KeyPerformanceArea_ArchRepository: GenericRepository<KeyPerformanceArea_Arch>,IKeyPerformanceArea_ArchRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public KeyPerformanceArea_ArchRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
