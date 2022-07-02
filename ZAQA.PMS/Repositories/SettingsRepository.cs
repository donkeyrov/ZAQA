using ZAQA.PMS.Data;
using ZAQA.SHARED;

namespace ZAQA.PMS.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class SettingsRepository: GenericRepository<Settings>, ISettingsRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public SettingsRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
