using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class MailRepository: GenericRepository<Mail>, IMailRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public MailRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
