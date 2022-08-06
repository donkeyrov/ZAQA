using Microsoft.EntityFrameworkCore;
using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class SectionRepository: GenericRepository<Section>, ISectionRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public SectionRepository(ApplicationDbContext db):base(db)
        {
            
        }

        public IEnumerable<Section> GetallSectionsWithDepartments()
        {
            return dbContext.Set<Section>()
                .Include(d => d.Department)
                .ThenInclude(b => b.Branch)
                .ThenInclude(t => t.Town)
                .ToList();
        }
    }
}
