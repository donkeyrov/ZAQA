using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    public class TrainingAndDevelopmentRepository: GenericRepository<TrainingAndDevelopment>, ITrainingAndDevelopmentRepository
    {
        public TrainingAndDevelopmentRepository(ApplicationDbContext db):base(db)
        {
            
        }
    }
}
