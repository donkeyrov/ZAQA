using Microsoft.EntityFrameworkCore;
using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class UserKpi_ArchRepository: GenericRepository<UserKpi_Arch>, IUserKpi_ArchRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public UserKpi_ArchRepository(ApplicationDbContext db): base(db)
        {
            
        }

        public IEnumerable<UserKpi_Arch> GetAllComplate()
        {
            return dbContext.Set<UserKpi_Arch>()
                .Include(p => p.KeyPerformanceIndicator)
                .Include(k => k.KeyPerformanceIndicatorActivities)
                .Include(u => u.User)
                .ThenInclude(p => p.Position)
                .ToList();
        }

        public IEnumerable<UserKpi_Arch> GetAllComplate(string search)
        {
            var results = dbContext.Set<UserKpi_Arch>()
                .Include(p => p.KeyPerformanceIndicator)
                .Include(k => k.KeyPerformanceIndicatorActivities)
                .Include(u => u.User)
                .ThenInclude(p => p.Position)
                .Where(u => u.User.Firstname.Contains(search) || u.User.Surname.Contains(search) || u.User.ManNumber.Contains(search))
                .ToList();

            // var res = results.Where(u => u.User.ManNumber.Contains(search) || u.User.Firstname.Contains(search) || u.User.Surname.Contains(search));
            return results;
        }
    }
}
