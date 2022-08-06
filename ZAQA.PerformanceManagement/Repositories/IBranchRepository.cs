using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public interface IBranchRepository : IGenericRepository<Branch>
    {
        public IEnumerable<Branch> GetALlWithTowns();
    }
}
