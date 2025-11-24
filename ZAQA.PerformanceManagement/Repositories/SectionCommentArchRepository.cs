using ZAQA.PerformanceManagement.Data;
using ZAQA.PerformanceManagement.Repositories;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
	public class SectionCommentArchRepository: GenericRepository<SectionComments_Arch>, ISectionCommentArchRepository
	{
		public SectionCommentArchRepository(ApplicationDbContext db):base(db)
		{

		}
	}
}
