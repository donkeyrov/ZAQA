using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    public class FinalAppraisalRepository : GenericRepository<FinalAppraisal>, IFinalAppraisalRepository
    {
        public FinalAppraisalRepository(ApplicationDbContext db) : base(db)
        {
            
        }
    }
}
