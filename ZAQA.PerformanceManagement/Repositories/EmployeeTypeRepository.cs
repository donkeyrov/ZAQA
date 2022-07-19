using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class EmployeeTypeRepository: GenericRepository<EmployeeType>, IEmployeeTypeRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public EmployeeTypeRepository(ApplicationDbContext db): base(db)
        {
                
        }
    }
}
