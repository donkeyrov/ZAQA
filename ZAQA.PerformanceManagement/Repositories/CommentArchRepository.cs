using ZAQA.PerformanceManagement.Data;
using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public class CommentArchRepository: GenericRepository<Comment_Arch>, ICommentArchRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public CommentArchRepository(ApplicationDbContext db):base(db)
        {
            
        }
    }
}
