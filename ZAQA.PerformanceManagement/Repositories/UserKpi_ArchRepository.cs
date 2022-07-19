using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class UserKpi_ArchRepository: GenericRepository<UserKpi_Arch>, IUserKpi_ArchRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public UserKpi_ArchRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
