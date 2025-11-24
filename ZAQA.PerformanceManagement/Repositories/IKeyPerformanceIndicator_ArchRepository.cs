using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    ///</summary>
    public interface IKeyPerformanceIndicator_ArchRepository: IGenericRepository<KeyPerformanceIndicator_Arch>
    {
        public IEnumerable<KeyPerformanceIndicator_Arch> GetAllComplete();
    }
}
