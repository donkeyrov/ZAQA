using Microsoft.EntityFrameworkCore;
using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class KeyPerformanceIndicatorRepository: GenericRepository<KeyPerformanceIndicator>,IKeyPerformanceIndicatorRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public KeyPerformanceIndicatorRepository(ApplicationDbContext db): base(db)
        {
            
        }

        public IEnumerable<KeyPerformanceIndicator> GetAllComplete()
        {
            return dbContext.Set<KeyPerformanceIndicator>()
                .Include(b => b.Branch)
                .Include(d => d.Department)
                .Include(s => s.Section)
                .Include(p => p.Position)
                .Include(k => k.KeyPerformanceArea)
                .ToList();
        }
    }
}
