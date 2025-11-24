using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    public class FinalAppraisalArchRepository : GenericRepository<FinalAppraisal_Arch>, IFinalAppraisalArchRepository
    {
        public FinalAppraisalArchRepository(ApplicationDbContext db) : base(db)
        {
            
        }
    }
}
