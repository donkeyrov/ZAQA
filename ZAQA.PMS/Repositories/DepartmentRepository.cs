using ZAQA.PMS.Data;
using ZAQA.SHARED;

namespace ZAQA.PMS.Repositories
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
    }
}
