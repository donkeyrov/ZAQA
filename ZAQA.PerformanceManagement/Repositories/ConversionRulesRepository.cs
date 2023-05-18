using ZAQA.PerformanceManagement.Data;
using ZAQA.PerformanceManagement.Repositories;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
	public class ConversionRulesRepository: GenericRepository<ConversionRules>, IConversionRulesRepository
	{
		public ConversionRulesRepository(ApplicationDbContext db):base(db)
		{

		}
	}
}
