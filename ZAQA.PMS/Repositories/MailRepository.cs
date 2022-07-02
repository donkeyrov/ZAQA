using ZAQA.PMS.Data;
using ZAQA.SHARED;

namespace ZAQA.PMS.Repositories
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
