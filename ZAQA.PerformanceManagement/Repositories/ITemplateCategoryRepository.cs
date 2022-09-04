using ZAQA.SHARED;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    public interface ITemplateCategoryRepository: IGenericRepository<TemplateCategory>
    {
        public IEnumerable<TemplateCategory> GetAllComplate();
    }
}
