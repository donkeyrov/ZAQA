using Microsoft.EntityFrameworkCore;
using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class DepartmentRepository: GenericRepository<Department>, IDepartmentRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public DepartmentRepository(ApplicationDbContext db): base(db)
        {
            
        }

        public IEnumerable<Department> GetAllWithBranches()
        {
            return dbContext.Set<Department>().Include(b => b.Branch).ThenInclude(t => t.Town).ToList();
        }
    }
}
