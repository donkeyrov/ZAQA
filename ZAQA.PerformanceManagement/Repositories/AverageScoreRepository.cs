using ZAQA.PerformanceManagement.Data;
using ZAQA.PerformanceManagement.Repositories;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
	public class AverageScoreRepository: GenericRepository<AverageScore>, IAverageScoreRepository
	{
		public AverageScoreRepository(ApplicationDbContext db):base(db)
		{

		}
	}
}
