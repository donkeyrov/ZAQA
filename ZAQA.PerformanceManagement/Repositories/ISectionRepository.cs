using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public interface ISectionRepository: IGenericRepository<Section>
    {
        public IEnumerable<Section> GetallSectionsWithDepartments();
    }
}
