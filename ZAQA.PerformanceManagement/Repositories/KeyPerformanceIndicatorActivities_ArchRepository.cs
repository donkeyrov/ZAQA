using ZAQA.PerformanceManagement.Data;
using ZAQA.PerformanceManagement.Repositories;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
	public class KeyPerformanceIndicatorActivities_ArchRepository: GenericRepository<KeyPerformanceIndicatorActivities_Arch>, IKeyPerformanceIndicatorActivities_ArchRepository
	{
		public KeyPerformanceIndicatorActivities_ArchRepository(ApplicationDbContext db):base(db)
		{

		}
	}
}
