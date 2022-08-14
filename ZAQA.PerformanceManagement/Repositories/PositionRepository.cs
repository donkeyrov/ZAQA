using Microsoft.EntityFrameworkCore;
using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class PositionRepository: GenericRepository<Position>, IPositionRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public PositionRepository(ApplicationDbContext db): base(db)
        {
            
        }

        public IEnumerable<Position> GetAllComplete()
        {
            return dbContext.Set<Position>().Include(j => j.JobGrade).Include(g => g.JobTitle).Include( s=> s.Status).ToList();
        }

        public Position GetComplete(int Id)
        {
            return dbContext.Set<Position>().Where(p=> p.PositionId == Id)
                .Include(j => j.JobGrade)
                .Include(g => g.JobTitle)
                .Include(s => s.Status)
                .FirstOrDefault();
        }
    }
}
