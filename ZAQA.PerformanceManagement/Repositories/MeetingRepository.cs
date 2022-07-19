using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class MeetingRepository: GenericRepository<Meeting>, IMeetingRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public MeetingRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
