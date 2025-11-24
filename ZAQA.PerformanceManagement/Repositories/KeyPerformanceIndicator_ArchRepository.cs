using Microsoft.EntityFrameworkCore;
using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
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

        public IEnumerable<KeyPerformanceIndicator_Arch> GetAllComplete()
        {
            return dbContext.Set<KeyPerformanceIndicator_Arch>()
                .Include(b => b.Branch)
                .Include(d => d.Department)
                .Include(s => s.Section)
                .Include(p => p.Position)
                .ToList();
        }
    }
}
