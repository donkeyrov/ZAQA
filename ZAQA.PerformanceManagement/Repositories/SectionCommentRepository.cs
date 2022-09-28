using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    public class SectionCommentRepository: GenericRepository<SectionComments>, ISectionCommentRepository
    {
        public SectionCommentRepository(ApplicationDbContext db): base(db)
        {
            
        }
    }
}
