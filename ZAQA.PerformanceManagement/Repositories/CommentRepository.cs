using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class CommentRepository: GenericRepository<Comment>, ICommentRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public CommentRepository(ApplicationDbContext db):base(db)
        {
            
        }
    }
}
