using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public interface IPositionRepository: IGenericRepository<Position>
    {
        public IEnumerable<Position> GetAllComplete();
        public Position GetComplete(int Id);
    }
}
