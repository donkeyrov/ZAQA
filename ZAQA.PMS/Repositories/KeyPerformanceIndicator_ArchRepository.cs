using ZAQA.PMS.Data;
using ZAQA.SHARED;

namespace ZAQA.PMS.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class KeyPerformanceIndicator_ArchRepository: GenericRepository<KeyPerformanceIndicator_Arch>, IKeyPerformanceIndicator_ArchRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public KeyPerformanceIndicator_ArchRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
