using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public interface IUserKpi_ArchRepository: IGenericRepository<UserKpi_Arch>
    {
        public IEnumerable<UserKpi_Arch> GetAllComplate();

        public IEnumerable<UserKpi_Arch> GetAllComplate(string search);
    }
}
