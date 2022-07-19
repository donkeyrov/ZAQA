using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class Mail_ArchRepository: GenericRepository<Mail_Arch>, IMail_ArchRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public Mail_ArchRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
