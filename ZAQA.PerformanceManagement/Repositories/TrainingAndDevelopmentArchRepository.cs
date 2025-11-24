using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    public class TrainingAndDevelopmentArchRepository: GenericRepository<TrainingAndDevelopment_Arch>, ITrainingAndDevelopmentArchRepository
    {
        public TrainingAndDevelopmentArchRepository(ApplicationDbContext db):base(db)
        {
            
        }
    }
}
