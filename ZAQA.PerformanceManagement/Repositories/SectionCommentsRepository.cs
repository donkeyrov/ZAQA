using ZAQA.PerformanceManagement.Data;
using ZAQA.PerformanceManagement.Repositories;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
	public class SectionCommentsRepository: GenericRepository<SectionComments>, ISectionCommentsRepository
	{
		public SectionCommentsRepository(ApplicationDbContext db):base(db)
		{

		}
	}
}
