using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public interface IDepartmentRepository: IGenericRepository<Department>
    {
        public IEnumerable<Department> GetAllWithBranches();
    }
}
